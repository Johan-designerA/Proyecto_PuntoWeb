import { inject, Injectable } from '@angular/core';
import { HttpClient, HttpParams } from '@angular/common/http';
import { Observable } from 'rxjs';

import { PagedResult, SaleDetail, SaleSummary } from '../models/api.models';

@Injectable({ providedIn: 'root' })
export class SalesService {
  private readonly http = inject(HttpClient);

  getSales(
    pageNumber: number,
    pageSize: number,
    searchParam = ''
  ): Observable<PagedResult<SaleSummary>> {

    let params = new HttpParams()
      .set('pageNumber', pageNumber)
      .set('pageSize', pageSize);

    if (searchParam && searchParam.trim() !== '') {
      params = params.set('search', searchParam.trim());
    }

    return this.http.get<PagedResult<SaleSummary>>('/sales', { params });
  }

  getSaleDetail(saleId: number, detailPageNumber: number, detailPageSize: number): Observable<SaleDetail> {
    const params = new HttpParams()
      .set('detailPageNumber', detailPageNumber)
      .set('detailPageSize', detailPageSize);

    return this.http.get<SaleDetail>(`/sales/${saleId}`, { params });
  }
}
