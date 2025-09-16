import { Injectable } from '@angular/core';
import { HttpClient, HttpHeaders } from '@angular/common/http';
import { Observable, BehaviorSubject } from 'rxjs';
import { AuthService } from './auth.service';
import { AppointmentDto, CreateAppointmentDto, CreateAppointmentResponse , UpdateAppointmentStatusDto, UpdateAppointmentStatusResponse} from '../models/appointment.models';

@Injectable({
  providedIn: 'root'
})
export class AppointmentService {
  private readonly API_URL = 'http://localhost:5268/api/appointment';
  private appointmentsSubject = new BehaviorSubject<AppointmentDto[]>([]);
  public appointments$ = this.appointmentsSubject.asObservable();

  constructor(private http: HttpClient, private authService: AuthService) {}

  private getHeaders(): HttpHeaders {
    const token = this.authService.getToken();
    return new HttpHeaders({
      'Authorization': `Bearer ${token}`,
      'Content-Type': 'application/json'
    });
  }

  getAllAppointments(): Observable<AppointmentDto[]> {
    return this.http.get<AppointmentDto[]>(`${this.API_URL}/all`, { headers: this.getHeaders() });
  }

  createAppointment(request: CreateAppointmentDto): Observable<CreateAppointmentResponse> {
    return this.http.post<CreateAppointmentResponse>(`${this.API_URL}/create`, request, { headers: this.getHeaders() });
  }

  updateAppointmentStatus(request: UpdateAppointmentStatusDto) {
  return this.http.put<UpdateAppointmentStatusResponse>(
    `${this.API_URL}/update`,
    request,
    { headers: this.getHeaders() }
  );
}

  setAppointments(appointments: AppointmentDto[]): void {
    this.appointmentsSubject.next(appointments);
  }
}
