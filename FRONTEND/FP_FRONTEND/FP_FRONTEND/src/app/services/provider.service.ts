import { Injectable } from '@angular/core';
import { BehaviorSubject, Observable } from 'rxjs';
import { HttpClient, HttpHeaders } from '@angular/common/http';
import { 
  CreateProviderRequest,
  CreateProviderResponse,
  UpdateProviderRequest,
  UpdateProviderResponse,
  ProviderDto,
  DeleteProviderResponse,
  SearchProviderRequest

} from '../models/provider.models';
import { AuthService } from './auth.service';

@Injectable({
  providedIn: 'root'
})
export class ProviderService {
  private readonly API_URL = 'http://localhost:5268/api/provider';
  private providersSubject = new BehaviorSubject<ProviderDto[]>([]);
  public providers$ = this.providersSubject.asObservable();

  constructor(
    private http: HttpClient,
    private authService: AuthService
  ) {}

  private getHeaders(): HttpHeaders {
    const token = this.authService.getToken();
    console.log('Provider service token:', token);
    return new HttpHeaders({
      'Authorization': `Bearer ${token}`,
      'Content-Type': 'application/json'
    });
  }

  createProvider(request: CreateProviderRequest): Observable<CreateProviderResponse> {
    return this.http.post<CreateProviderResponse>(`${this.API_URL}/create`, request, {
      headers: this.getHeaders()
    });
  }

  updateProvider(request: UpdateProviderRequest): Observable<UpdateProviderResponse> {
    return this.http.put<UpdateProviderResponse>(`${this.API_URL}/update`, request, {
      headers: this.getHeaders()
    });
  }

  deleteProvider(id: number): Observable<DeleteProviderResponse> {
    return this.http.delete<DeleteProviderResponse>(`${this.API_URL}/delete/${id}`, {
      headers: this.getHeaders()
    });
  }

  getAllProviders(): Observable<ProviderDto[]> {
    return this.http.get<ProviderDto[]>(`${this.API_URL}/all`, {
      headers: this.getHeaders()
    });
  }

 

  getProviderById(id: number): Observable<ProviderDto> {
    return this.http.get<ProviderDto>(`${this.API_URL}/${id}`, {
      headers: this.getHeaders()
    });
  }


  getProviderByFullName(request: SearchProviderRequest): Observable<ProviderDto[]> {
    return this.http.post<ProviderDto[]>(`${this.API_URL}/search`, request, {
      headers: this.getHeaders()
    });
  }
  
  setProviders(providers: ProviderDto[]): void {
    this.providersSubject.next(providers);
  }

  addProvider(provider: ProviderDto): void {
    const currentProviders = this.providersSubject.value;
    this.providersSubject.next([...currentProviders, provider]);
  }

  updateProviderInList(updatedProvider: ProviderDto): void {
    const currentProviders = this.providersSubject.value;
    const index = currentProviders.findIndex(p => p.ProviderId === updatedProvider.ProviderId);
    if (index !== -1) {
      currentProviders[index] = updatedProvider;
      this.providersSubject.next([...currentProviders]);
    }
  }

  removeProviderFromList(providerId: number): void {
    const currentProviders = this.providersSubject.value;
    this.providersSubject.next(currentProviders.filter(p => p.ProviderId !== providerId));
  }

  getCurrentProviders(): ProviderDto[] {
    return this.providersSubject.value;
  }
}
