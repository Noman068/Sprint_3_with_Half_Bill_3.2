import { Injectable } from '@angular/core';
import { HttpClient, HttpHeaders } from '@angular/common/http';
import { Observable, BehaviorSubject } from 'rxjs';
import { AuthService } from './auth.service';
import {
  VisitDto,
  CreateVisitRequest,
  CreateVisitResponse,
  UpdateVisitRequest,
  UpdateVisitResponse,
  FinalizeVisitResponse
} from '../models/visit.models';

@Injectable({
  providedIn: 'root'
})
export class VisitService {
  private readonly API_URL = 'http://localhost:5268/api/visit';
  private visitsSubject = new BehaviorSubject<VisitDto[]>([]);
  public visits$ = this.visitsSubject.asObservable();

  constructor(private http: HttpClient, private authService: AuthService) {}

  private getHeaders(): HttpHeaders {
    const token = this.authService.getToken();
    return new HttpHeaders({
      'Authorization': `Bearer ${token}`,
      'Content-Type': 'application/json'
    });
  }

  getAllVisits(): Observable<VisitDto[]> {
    return this.http.get<VisitDto[]>(`${this.API_URL}/all`, { headers: this.getHeaders() });
  }

  getVisitByAppointmentId(appointmentId: number): Observable<VisitDto> {
    return this.http.get<VisitDto>(`${this.API_URL}/by-appointment/${appointmentId}`, { headers: this.getHeaders() });
  }

  createVisit(request: CreateVisitRequest): Observable<CreateVisitResponse> {
    return this.http.post<CreateVisitResponse>(`${this.API_URL}/create`, request, { headers: this.getHeaders() });
  }

  updateVisit(request: UpdateVisitRequest): Observable<UpdateVisitResponse> {
    return this.http.put<UpdateVisitResponse>(`${this.API_URL}/update`, request, { headers: this.getHeaders() });
  }

  finalizeVisit(visitId: number): Observable<FinalizeVisitResponse> {
    return this.http.put<FinalizeVisitResponse>(`${this.API_URL}/finalize/${visitId}`, {}, { headers: this.getHeaders() });
  }

  setVisits(visits: VisitDto[]): void {
    this.visitsSubject.next(visits);
  }
}
