import { inject, Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';

import { CreateOrderRequest, CreateOrderRequestPostgresql } from '../models/api.models';

@Injectable({ providedIn: 'root' })
export class OrdersService {
  private readonly http = inject(HttpClient);

  createOrder(request: CreateOrderRequest): Observable<number> {
    return this.http.post<number>('/CreateOrder', request);
  }

  createOrderPostgresql(request: CreateOrderRequestPostgresql): Observable<number> {
    return this.http.post<number>('/CreateOrderPostgres', request);
  }
}
