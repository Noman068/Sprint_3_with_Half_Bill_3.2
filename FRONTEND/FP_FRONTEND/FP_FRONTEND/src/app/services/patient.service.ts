import { Injectable } from '@angular/core';
import { BehaviorSubject, Observable, tap } from 'rxjs';
import { HttpClient, HttpHeaders } from '@angular/common/http';
import { 
  CreatePatientRequest, 
  CreatePatientResponse, 
  UpdatePatientRequest, 
  UpdatePatientResponse, 
  PatientDto, 
  DeletePatientResponse, 
  SearchPatientRequest 
} from '../models/patient.models';
import { AuthService } from './auth.service';

@Injectable({
  providedIn: 'root'
})
export class PatientService {
  private readonly API_URL = 'http://localhost:5268/api/patient';
  private patientsSubject = new BehaviorSubject<PatientDto[]>([]);
  public patients$ = this.patientsSubject.asObservable();

  constructor(
    private http: HttpClient,
    private authService: AuthService
  ) {}

  private getHeaders(): HttpHeaders {
    const token = this.authService.getToken();
    console.log('Patient service token:', token); 
    return new HttpHeaders({
      'Authorization': `Bearer ${token}`,
      'Content-Type': 'application/json'
    });
  }

  createPatient(request: CreatePatientRequest): Observable<CreatePatientResponse> {
    return this.http.post<CreatePatientResponse>(`${this.API_URL}/create`, request, {
      headers: this.getHeaders()
    });
  }

  updatePatient(request: UpdatePatientRequest): Observable<UpdatePatientResponse> {
    return this.http.put<UpdatePatientResponse>(`${this.API_URL}/update`, request, {
      headers: this.getHeaders()
    });
  }

  deletePatient(id: number): Observable<DeletePatientResponse> {
    return this.http.delete<DeletePatientResponse>(`${this.API_URL}/delete/${id}`, {
      headers: this.getHeaders()
    });
  }

  getAllPatients(): Observable<PatientDto[]> {
    return this.http.get<PatientDto[]>(`${this.API_URL}/all`, {
      headers: this.getHeaders()
    }).pipe(
      tap(patients => {
        this.setPatients(patients);
      })
    );
  }

  searchPatient(request: SearchPatientRequest): Observable<PatientDto[]> {
    return this.http.post<PatientDto[]>(`${this.API_URL}/search`, request, {
      headers: this.getHeaders()
    });
  }

  
  setPatients(patients: PatientDto[]): void {
    this.patientsSubject.next(patients);
  }

  addPatient(patient: PatientDto): void {
    const currentPatients = this.patientsSubject.value;
    this.patientsSubject.next([...currentPatients, patient]);
  }

  updatePatientInList(updatedPatient: PatientDto): void {
    const currentPatients = this.patientsSubject.value;
    const index = currentPatients.findIndex(p => p.PatientId === updatedPatient.PatientId);
    if (index !== -1) {
      currentPatients[index] = updatedPatient;
      this.patientsSubject.next([...currentPatients]);
    }
  }

  removePatientFromList(patientId: number): void {
    const currentPatients = this.patientsSubject.value;
    this.patientsSubject.next(currentPatients.filter(p => p.PatientId !== patientId));
  }

  getCurrentPatients(): PatientDto[] {
    return this.patientsSubject.value;
  }
}
