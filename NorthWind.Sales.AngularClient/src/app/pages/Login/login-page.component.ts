import { CommonModule } from '@angular/common';
import { HttpErrorResponse } from '@angular/common/http';
import { Component, inject } from '@angular/core';
import { FormBuilder, ReactiveFormsModule, Validators } from '@angular/forms';
import { Router } from '@angular/router';
import { switchMap } from 'rxjs';

import { AuthService } from '../../core/services/auth.service';
import { extractApiErrors } from '../../core/utils/api-error';
import { getFieldErrors } from '../../shared/validation/validation.helpers';

@Component({
  selector: 'app-login-page',
  imports: [CommonModule, ReactiveFormsModule],
  templateUrl: './login-page.component.html',
  styleUrl: './login-page.component.scss',
})
export class LoginPageComponent {
  private readonly fb = inject(FormBuilder);
  private readonly authService = inject(AuthService);
  private readonly router = inject(Router);

  protected readonly form = this.fb.nonNullable.group({
    email: [
      '',
      [
        Validators.required,
        Validators.maxLength(30),
        Validators.pattern(/^[a-zA-Z0-9._%+-]+@[a-zA-Z0-9.-]+\.[a-zA-Z]{2,}$/),
      ],
    ],
    password: [
      '',
      [
        Validators.required,
        Validators.maxLength(30),
        Validators.pattern(/^\S+$/),
      ],
    ],
  });

  protected loading = false;
  protected errors: string[] = [];
  protected readonly validationMessages = {
    email: {
      required: 'El correo es obligatorio.',
      email: 'Ingresa un correo valido.',
    },
    password: {
      required: 'La contrasena es obligatoria.',
    },
  };

  submit(): void {
    if (this.form.invalid || this.loading) {
      this.form.markAllAsTouched();
      return;
    }

    this.loading = true;
    this.errors = [];

    this.authService.login(this.form.getRawValue()).pipe(
      switchMap(() => this.authService.refreshCurrentUser()),
    ).subscribe({
      next: () => {
        this.loading = false;
        void this.router.navigateByUrl('/app/sales');
      },
      error: (error) => {
        this.loading = false;
        this.errors = this.resolveLoginErrors(error);
      },
    });
  }

  fieldErrors(fieldName: 'email' | 'password'): string[] {
    return getFieldErrors(this.form.get(fieldName), this.validationMessages[fieldName]);
  }

  blockSpace(event: KeyboardEvent): void {
    if (event.key === ' ') {
      event.preventDefault();
    }
  }

  removeSpaces(controlName: string, event: Event): void {
    const input = event.target as HTMLInputElement;
    const clean = input.value.replace(/\s+/g, '');

    input.value = clean;
    this.form.get(controlName)?.setValue(clean, {
      emitEvent: false,
    });
  }

  private resolveLoginErrors(error: unknown): string[] {
    if (error instanceof HttpErrorResponse) {
      const errorCode = error.error?.code;
      const attemptNumber = Number(error.error?.attemptNumber);

      if (error.status === 403 || errorCode === 'USER_BLOCKED') {
        return ['Usuario bloqueado por intentos fallidos.'];
      }

      if (error.status === 401) {
        const messages = ['Credenciales incorrectas.'];

        if (Number.isFinite(attemptNumber) && attemptNumber > 0) {
          messages.push(`Intento ${attemptNumber} de 3.`);
        }

        return messages;
      }
    }

    return extractApiErrors(error);
  }
}
