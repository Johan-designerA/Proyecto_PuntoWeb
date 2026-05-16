import { inject, Injectable } from '@angular/core';
import { HttpClient, HttpParams } from '@angular/common/http';
import { Observable } from 'rxjs';

import { AppUser, CreateUserRequest, PagedResult, UpdateProfilePhotoRequest, UpdateUserRequest } from '../models/api.models';

@Injectable({ providedIn: 'root' })
export class UsersService {
  private readonly http = inject(HttpClient);
  private readonly baseUrl = '/users';

  getUsers(
  pageNumber: number,
  pageSize: number,
  field: string = '',
  value: string = ''
): Observable<PagedResult<AppUser>> {

  let params = new HttpParams()
    .set('pageNumber', pageNumber)
    .set('pageSize', pageSize);

  if (field) {
    params = params.set('field', field);
  }

  if (value) {
    params = params.set('value', value);
  }

  return this.http.get<PagedResult<AppUser>>(this.baseUrl, { params });
}

  getUser(userId: string): Observable<AppUser> {
    return this.http.get<AppUser>(`${this.baseUrl}/${userId}`);
  }

  getCurrentUser(): Observable<AppUser> {
    return this.http.get<AppUser>(`${this.baseUrl}/me`);
  }

  createUser(request: CreateUserRequest): Observable<AppUser> {
    return this.http.post<AppUser>(this.baseUrl, request);
  }

  updateUser(userId: string, request: UpdateUserRequest): Observable<AppUser> {
    return this.http.put<AppUser>(`${this.baseUrl}/${userId}`, request);
  }

  updateCurrentUserProfilePhoto(request: UpdateProfilePhotoRequest): Observable<AppUser> {
    return this.http.put<AppUser>(`${this.baseUrl}/me/foto-perfil`, request);
  }

  deleteUser(userId: string): Observable<void> {
    return this.http.delete<void>(`${this.baseUrl}/${userId}`);
  }
}
