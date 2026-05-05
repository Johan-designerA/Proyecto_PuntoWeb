import { inject, Injectable } from '@angular/core';
import { HttpClient, HttpParams } from '@angular/common/http';
import { Observable } from 'rxjs';

import { PagedResult, Product, SaveProductRequest } from '../models/api.models';

@Injectable({ providedIn: 'root' })
export class ProductsService {
  private readonly http = inject(HttpClient);

 getProducts(
  pageNumber: number,
  pageSize: number,
  field?: string,
  value?: string
): Observable<PagedResult<Product>> {

  let params = new HttpParams()
    .set('pageNumber', pageNumber)
    .set('pageSize', pageSize);

  if (field && value) {
    const search = `${field}:${value}`;
    params = params.set('search', search);
  }

  return this.http.get<PagedResult<Product>>('/products', { params });
}

  createProduct(request: SaveProductRequest): Observable<Product> {
    return this.http.post<Product>('/products', request);
  }

  updateProduct(productId: number, request: SaveProductRequest): Observable<Product> {
    return this.http.put<Product>(`/products/${productId}`, request);
  }

  deleteProduct(productId: number): Observable<void> {
    return this.http.delete<void>(`/products/${productId}`);
  }
}
