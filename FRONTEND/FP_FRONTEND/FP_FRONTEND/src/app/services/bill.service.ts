import { Injectable } from '@angular/core';
import { HttpClient, HttpHeaders } from '@angular/common/http';
import { Observable } from 'rxjs';
import { AuthService } from './auth.service';
import {
  BillDto,
  CreateBillRequest,
  CreateBillResponse,
  FinalizeBillResponse,
  UpdateBillRequest,
  UpdateBillResponse
} from '../models/bill.models';

@Injectable({
  providedIn: 'root'
})
export class BillService {
  private readonly API_URL = 'http://localhost:5268/api/bill';

  constructor(private http: HttpClient, private authService: AuthService) {}

  private getHeaders(): HttpHeaders {
    const token = this.authService.getToken();
    return new HttpHeaders({
      Authorization: `Bearer ${token}`,
      'Content-Type': 'application/json'
    });
  }

  createBill(request: CreateBillRequest): Observable<CreateBillResponse> {
    return this.http.post<CreateBillResponse>(`${this.API_URL}/create`, request, {
      headers: this.getHeaders()
    });
  }

  updateBill(request: UpdateBillRequest): Observable<UpdateBillResponse> {
    return this.http.put<UpdateBillResponse>(`${this.API_URL}/update`, request, {
      headers: this.getHeaders()
    });
  }

  finalizeBill(billId: number): Observable<FinalizeBillResponse> {
    return this.http.put<FinalizeBillResponse>(`${this.API_URL}/finalize/${billId}`, {}, {
      headers: this.getHeaders()
    });
  }

  getBillByVisitId(visitId: number): Observable<BillDto | null> {
    return this.http.get<BillDto>(`${this.API_URL}/by-visit/${visitId}`, {
      headers: this.getHeaders()
    });
  }

  getAllBills(): Observable<BillDto[]> {
    return this.http.get<BillDto[]>(`${this.API_URL}/all`, { headers: this.getHeaders() });
  }
}
