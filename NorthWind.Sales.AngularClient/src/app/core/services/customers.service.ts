import { inject, Injectable } from '@angular/core';
import { HttpClient, HttpParams } from '@angular/common/http';
import { Observable } from 'rxjs';

import { PagedResult, Customer, SaveCustomerRequest } from '../models/api.models';

@Injectable({ providedIn: 'root' })
export class CustomersService {
  private readonly http = inject(HttpClient);

  // 🔥 IGUAL QUE PRODUCTS
  getCustomers(
    pageNumber: number,
    pageSize: number,
    search?: string
  ): Observable<PagedResult<Customer>> {

    let params = new HttpParams()
      .set('pageNumber', pageNumber)
      .set('pageSize', pageSize);

    // 🔥 SOLO SI HAY SEARCH
    if (search && search.trim() !== '') {
      params = params.set('search', search);
    }

    return this.http.get<PagedResult<Customer>>('/customers', { params });
  }

  createCustomer(request: SaveCustomerRequest): Observable<Customer> {
    return this.http.post<Customer>('/customers', request);
  }

  updateCustomer(request: SaveCustomerRequest): Observable<Customer> {
    return this.http.put<Customer>(`/customers/${request.id}`, request);
  }

  deleteCustomer(customerId: string): Observable<void> {
    return this.http.delete<void>(`/customers/${customerId}`);
  }
}