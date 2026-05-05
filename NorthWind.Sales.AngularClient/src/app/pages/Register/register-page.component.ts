import { CommonModule } from '@angular/common';
import { Component, inject } from '@angular/core';
import { FormBuilder, ReactiveFormsModule, Validators } from '@angular/forms';
import { Router, RouterLink } from '@angular/router';
import { OnInit } from '@angular/core';
import { AuthService } from '../../core/services/auth.service';
import { extractApiErrors } from '../../core/utils/api-error';
import { AbstractControl, AsyncValidatorFn, ValidationErrors } from '@angular/forms';
import { debounceTime, map, switchMap, catchError, of } from 'rxjs';
import { UsersService } from '../../core/services/users.service';
import {
  digitValidator,
  getFieldErrors,
  lowercaseValidator,
  specialCharacterValidator,
  uppercaseValidator,
} from '../../shared/validation/validation.helpers';

@Component({
  selector: 'app-register-page',
  imports: [CommonModule, ReactiveFormsModule, RouterLink],
  templateUrl: './register-page.component.html',
  styleUrl: './register-page.component.scss',
})
export class RegisterPageComponent  implements OnInit {
  private readonly fb = inject(FormBuilder);
  private readonly authService = inject(AuthService);
  private readonly router = inject(Router);



protected readonly form = this.fb.nonNullable.group({
  firstName: [
    '',
    [
      Validators.required,
      Validators.pattern(/^[A-Za-zÁÉÍÓÚáéíóúÑñ\s]+$/)
    ]
  ],
  lastName: [
    '',
    [
      Validators.required,
      Validators.pattern(/^[A-Za-zÁÉÍÓÚáéíóúÑñ\s]+$/)
    ]
  ],
  email: [
    '',
    [Validators.required, Validators.email],
    [this.emailExistsValidator()] // 🔥 AQUÍ VA
  ],
  password: [
    '',
    [
      Validators.required,
      Validators.minLength(6),
      lowercaseValidator(),
      uppercaseValidator(),
      digitValidator(),
      specialCharacterValidator(),
    ],
  ],
});

onlyLetters(event: KeyboardEvent): void {
  const char = event.key;
  const regex = /^[A-Za-zÁÉÍÓÚáéíóúÑñ\s]$/;

  if (!regex.test(char)) {
    event.preventDefault();
  }
}

  protected loading = false;
  protected errors: string[] = [];
  protected readonly validationMessages = {
    firstName: {
      required: 'Los nombres son obligatorios.',
    },
    lastName: {
      required: 'Los apellidos son obligatorios.',
    },
   email: {
  required: 'El correo es obligatorio.',
  email: 'Ingresa un correo valido.',
  emailTaken: 'Este correo ya está en uso.' 
},
    password: {
      required: 'La contrasena es obligatoria.',
      minlength: 'La contrasena debe tener al menos 6 caracteres.',
      lowercase: 'La contrasena debe incluir al menos una letra minúscula.',
      uppercase: 'La contrasena debe incluir al menos una letra mayúscula.',
      digit: 'La contrasena debe incluir al menos un número.',
      specialCharacter: 'La contrasena debe incluir al menos un caracter especial.',
    },
  };

  submit(): void {
    if (this.form.invalid || this.loading) {
      this.form.markAllAsTouched();
      return;
    }

    this.loading = true;
    this.errors = [];

    this.authService.register(this.form.getRawValue()).subscribe({
      next: () => {
        this.loading = false;
        void this.router.navigateByUrl('/login');
      },
      error: (error) => {
        this.loading = false;
        this.errors = extractApiErrors(error);
      },
    });
  }

  fieldErrors(fieldName: 'firstName' | 'lastName' | 'email' | 'password'): string[] {
    return getFieldErrors(this.form.get(fieldName), this.validationMessages[fieldName]);
  }

  ngOnInit(): void {

  this.form.reset({
    firstName: '',
    lastName: '',
    email: '',
    password: ''
  });

  this.errors = [];

  // 🔥 Convertir automáticamente a MAYÚSCULAS
  this.form.get('firstName')?.valueChanges.subscribe(value => {
    if (value) {
      this.form.get('firstName')?.setValue(value.toUpperCase(), { emitEvent: false });
    }
  });

  this.form.get('lastName')?.valueChanges.subscribe(value => {
    if (value) {
      this.form.get('lastName')?.setValue(value.toUpperCase(), { emitEvent: false });
    }
  });
}

private emailExistsValidator(): AsyncValidatorFn {
  const userService = inject(UsersService);

  return (control: AbstractControl) => {
    if (!control.value) return of(null);

    return of(control.value).pipe(
      debounceTime(400), // evita llamadas por cada tecla
      switchMap(email =>
        userService.getUsers(1, 1, email).pipe(
          map(response => {
            const exists = response.items?.some(u => u.email === email);
            return exists ? { emailTaken: true } : null;
          }),
          catchError(() => of(null))
        )
      )
    );
  };
}

}
