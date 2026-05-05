import { computed, inject, Injectable, signal } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { catchError, map, Observable, of, tap } from 'rxjs';

import { AppUser, LoginRequest, RegisterRequest, TokenResponse } from '../models/api.models';

@Injectable({ providedIn: 'root' })
export class AuthService {
  private readonly http = inject(HttpClient);
  private readonly storageKey = 'northwind.accessToken';

  private readonly tokenState = signal<string | null>(
    localStorage.getItem(this.storageKey)
  );

  private readonly currentUserState = signal<AppUser | null>(null);

  readonly token = computed(() => this.tokenState());
  readonly isAuthenticated = computed(() => !!this.tokenState());
  readonly currentUser = computed(() => this.currentUserState());
  readonly userId = computed(() => this.currentUserState()?.id ?? '');

  readonly userName = computed(
    () => this.readClaim('unique_name') ?? this.readClaim('name') ?? ''
  );

  readonly fullName = computed(() =>
    this.currentUserState()?.firstName && this.currentUserState()?.lastName
      ? `${this.currentUserState()?.firstName} ${this.currentUserState()?.lastName}`
      : this.readClaim('FullName') ??
        this.readClaim('full_name') ??
        this.readClaim('given_name') ??
        this.userName()
  );

  readonly roles = computed(() =>
    this.currentUserState() ? [this.currentUserState()!.role] : []
  );

  readonly isAdmin = computed(() => {
    const role = this.currentUserState()?.role;
    return role === 'Administrador' || role === 'Administrator';
  });

  constructor() {
    if (this.tokenState()) {
      this.refreshCurrentUser().subscribe();
    }
  }

  login(request: LoginRequest): Observable<void> {
    return this.http.post<TokenResponse>('/user/Login', request).pipe(
      tap((response) => this.persistToken(response.accessToken)),
      map(() => void 0)
    );
  }

  register(request: RegisterRequest): Observable<void> {
    return this.http.post<void>('/user/Register', request);
  }

  logout(): void {
    localStorage.removeItem(this.storageKey);
    this.tokenState.set(null);
    this.currentUserState.set(null);
  }

  getAccessToken(): string | null {
    return this.tokenState();
  }

  private persistToken(token: string): void {
    localStorage.setItem(this.storageKey, token);
    this.tokenState.set(token);
  }

  refreshCurrentUser(): Observable<AppUser | null> {
    if (!this.tokenState()) {
      this.currentUserState.set(null);
      return of(null);
    }

    return this.http.get<AppUser>('/users/me').pipe(
      tap((user) => this.currentUserState.set(user)),
      map((user) => user),
      catchError(() => {
        this.logout();
        return of(null);
      })
    );
  }

  private readClaim(claim: string): string | null {
    const parsed = this.readPayload();
    if (!parsed) return null;

    const value = parsed[claim];
    return typeof value === 'string' ? value : null;
  }

  private readPayload(): Record<string, unknown> | null {
    const token = this.tokenState();
    if (!token) return null;

    try {
      const payload = token.split('.')[1];

      const normalized = payload
        .replace(/-/g, '+')
        .replace(/_/g, '/');

      const decoded = atob(
        normalized.padEnd(Math.ceil(normalized.length / 4) * 4, '=')
      );

      return JSON.parse(decoded) as Record<string, unknown>;
    } catch {
      return null;
    }
  }
}
