import { Injectable } from '@angular/core';
import { HttpClient, HttpHeaders } from '@angular/common/http';
import { Observable } from 'rxjs';
import { AuthService } from './auth.service';
import {
  BillLineItemDto,
  CreateBillLineItemRequest,
  CreateBillLineItemResponse,
  UpdateBillLineItemRequest,
  UpdateBillLineItemResponse
} from '../models/bill.models';

@Injectable({
  providedIn: 'root'
})
export class BillLineItemService {
  private readonly API_URL = 'http://localhost:5268/api/billlineitem';

  constructor(private http: HttpClient, private authService: AuthService) {}

  private getHeaders(): HttpHeaders {
    const token = this.authService.getToken();
    return new HttpHeaders({
      Authorization: `Bearer ${token}`,
      'Content-Type': 'application/json'
    });
  }

  createLineItem(request: CreateBillLineItemRequest): Observable<CreateBillLineItemResponse> {
    return this.http.post<CreateBillLineItemResponse>(`${this.API_URL}/create`, request, {
      headers: this.getHeaders()
    });
  }

  updateLineItem(request: UpdateBillLineItemRequest): Observable<UpdateBillLineItemResponse> {
    return this.http.put<UpdateBillLineItemResponse>(`${this.API_URL}/update`, request, {
      headers: this.getHeaders()
    });
  }

  getLineItemsByBillId(billId: number): Observable<BillLineItemDto[]> {
    return this.http.get<BillLineItemDto[]>(`${this.API_URL}/by-bill/${billId}`, {
      headers: this.getHeaders()
    });
  }
}
