import { inject, Injectable } from '@angular/core';
import { HttpClient, HttpParams } from '@angular/common/http';
import { Observable } from 'rxjs';

import { DomainLog, PagedResult } from '../models/api.models';

@Injectable({ providedIn: 'root' })
export class LogsService {
  private readonly http = inject(HttpClient);
  private readonly baseUrl = '/logs';

  getLogs(
    pageNumber: number,
    pageSize: number,
    field?: string,
    value?: string
  ): Observable<PagedResult<DomainLog>> {
    let params = new HttpParams()
      .set('pageNumber', pageNumber)
      .set('pageSize', pageSize);

    if (field && value) {
      params = params.set('search', `${field}:${value}`);
    }

    return this.http.get<PagedResult<DomainLog>>(this.baseUrl, { params });
  }
}
