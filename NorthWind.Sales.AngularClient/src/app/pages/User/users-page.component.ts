import { CommonModule } from '@angular/common';
import { Component, inject, OnInit } from '@angular/core';
import { FormBuilder, ReactiveFormsModule, Validators } from '@angular/forms';
import { debounceTime, distinctUntilChanged } from 'rxjs';
import { AppUser, CreateUserRequest, UpdateUserRequest } from '../../core/models/api.models';
import { UsersService } from '../../core/services/users.service';
import { extractApiErrors } from '../../core/utils/api-error';
import { PaginationComponent } from '../../shared/pagination/pagination.component';
import {
  digitValidator,
  getFieldErrors,
  hasFieldError,
  lowercaseValidator,
  specialCharacterValidator,
  uppercaseValidator,
} from '../../shared/validation/validation.helpers';

@Component({
  selector: 'app-users-page',
  imports: [CommonModule, ReactiveFormsModule, PaginationComponent],
  templateUrl: './users-page.component.html',
  styleUrl: './users-page.component.scss',
})
export class UsersPageComponent implements OnInit {
  private readonly fb = inject(FormBuilder);
  private readonly usersService = inject(UsersService);

  protected readonly searchForm = this.fb.nonNullable.group({
    field: ['firstName'], // 👈 nuevo
    value: ['']           // 👈 antes era search
  });


  protected readonly form = this.fb.nonNullable.group({
    id: [''],
    firstName: [
      '',
      [
        Validators.required,
        Validators.maxLength(60),
        Validators.pattern(/^[A-Za-zÁÉÍÓÚáéíóúÑñ\s]+$/)
      ]
    ],
    lastName: [
      '',
      [
        Validators.required,
        Validators.maxLength(60),
        Validators.pattern(/^[A-Za-zÁÉÍÓÚáéíóúÑñ\s]+$/)
      ]
    ],
    email: ['', [Validators.required, Validators.email, Validators.maxLength(256), Validators.pattern(/^\S+$/)]],
    password: [''],
    confirmPassword: [''],
    role: ['Empleado' as 'Empleado' | 'Administrador' | 'Cliente', [Validators.required]],
    status: ['Activo' as 'Activo' | 'Bloqueado', [Validators.required]] // 🔥 NUEVO
  });

  protected readonly statusOptions: Array<'Activo' | 'Bloqueado'> = ['Activo', 'Bloqueado'];

  protected readonly roleOptions: Array<'Empleado' | 'Administrador' | 'Cliente'> = ['Empleado', 'Administrador', 'Cliente'];
  protected users: AppUser[] = [];
  protected pageNumber = 1;
  protected pageSize = 5;
  protected totalPages = 0;
  protected totalCount = 0;
  protected loading = false;
  protected submitting = false;
  protected editing = false;
  protected errors: string[] = [];
  protected infoMessage = '';
  protected readonly validationMessages = {
    firstName: {
      required: 'El nombre es obligatorio.',
      maxlength: 'El nombre no puede exceder 60 caracteres.',
    },
    lastName: {
      required: 'El apellido es obligatorio.',
      maxlength: 'El apellido no puede exceder 60 caracteres.',
    },
    email: {
      required: 'El correo es obligatorio.',
      email: 'Debe ingresar un correo valido.',
      maxlength: 'El correo no puede exceder 256 caracteres.',
      emailTaken: 'Este correo ya está en uso.'
    },
    password: {
      required: 'La contrasena es obligatoria.',
      minlength: 'La contrasena debe tener al menos 6 caracteres.',
      lowercase: 'La contrasena debe incluir una letra minuscula.',
      uppercase: 'La contrasena debe incluir una letra mayuscula.',
      digit: 'La contrasena debe incluir un numero.',
      specialCharacter: 'La contrasena debe incluir un caracter especial.',
    },
    role: {
      required: 'Debe seleccionar un rol.',
    },
    status: {
      required: 'Debe seleccionar un estado.',
    },
  };

  ngOnInit(): void {
    this.startCreate();
    this.loadUsers();

    this.searchForm.valueChanges
      .pipe(
        debounceTime(400),
        distinctUntilChanged()
      )
      .subscribe(() => {
        this.loadUsers(1);
      });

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

  onlyLetters(event: KeyboardEvent): void {
    const regex = /^[A-Za-zÁÉÍÓÚáéíóúÑñ\s]$/;
    if (!regex.test(event.key)) {
      event.preventDefault();
    }
  }

  // MODAL Dinamico
  protected showFormModal = false; // Control del modal

  openCreateModal(): void {
    this.startCreate();
    this.showFormModal = true;
  }

  closeFormModal(): void {
    this.showFormModal = false;
    this.errors = [];
    this.infoMessage = '';
  }

  private infoTimer: any; // Para limpiar el temporizador si se genera otro mensaje rápido
  private showMessage(msg: string): void {
    if (this.infoTimer) clearTimeout(this.infoTimer); // Limpia si había uno pendiente
    
    this.infoMessage = msg;

    this.infoTimer = setTimeout(() => {
      this.infoMessage = '';
    }, 3500); // 3,5 segundos
  }

  loadUsers(page: number = 1): void {
    if (page < 1) return;
    if (this.totalPages && page > this.totalPages) return;

    this.loading = true;
    this.errors = [];

    this.pageNumber = page;

    const field = this.searchForm.controls.field.value ?? 'firstName';
    const value = (this.searchForm.controls.value.value ?? '').trim();

    this.usersService.getUsers(page, this.pageSize, field, value).subscribe({
      next: (response) => {
        this.loading = false;

        this.users = response.items;
        this.totalCount = response.totalCount;
        this.totalPages = Math.ceil(this.totalCount / this.pageSize);
      },

      error: (error) => {
        this.loading = false;
        this.errors = extractApiErrors(error);
      }
    });
  }


  startCreate(): void {
    this.editing = false;
    this.setPasswordValidators(true);
    this.clearMessages();
    this.form.reset();

    this.form.patchValue({
      id: '',
      firstName: '',
      lastName: '',
      email: '',
      password: '',
      role: 'Empleado',
      status: 'Activo'
    });

    this.form.markAsPristine();
    this.form.markAsUntouched();
  }

  startEdit(user: AppUser): void {
    this.editing = true;
    this.showFormModal = true;
    this.setPasswordValidators(false);
    this.clearMessages();
    this.form.reset({
      id: user.id,
      firstName: user.firstName,
      lastName: user.lastName,
      email: user.email,
      password: '',
      role: user.role === 'Administrador' || user.role === 'Administrator'
        ? 'Administrador'
        : user.role === 'Cliente'
          ? 'Cliente'
          : 'Empleado',
      status: user.emailConfirmed ? 'Activo' : 'Bloqueado'
    });
  }

  submit(): void {
    if (!this.passwordsMatch()) {
      this.errors = ['Las contraseñas no coinciden'];
      return;
    }
    if (this.form.invalid || this.submitting) {
      this.form.markAllAsTouched();
      return;
    }

    this.submitting = true;
    this.errors = [];
    this.infoMessage = '';

    const raw = this.form.getRawValue();

    // 🔥 estado -> backend
    const emailConfirmed = raw.status === 'Activo';

    const payload: CreateUserRequest & { emailConfirmed: boolean } = {
      email: raw.email.trim().toLowerCase(),
      password: raw.password,
      firstName: raw.firstName.trim(),
      lastName: raw.lastName.trim(),
      role: raw.role,
      emailConfirmed
    };

    const request = this.editing
      ? this.usersService.updateUser(raw.id, {
        email: payload.email,
        password: raw.password?.trim() ? raw.password : null,
        firstName: payload.firstName,
        lastName: payload.lastName,
        role: payload.role,
        emailConfirmed
      })
      : this.usersService.createUser(payload);

    request.subscribe({
      next: () => {
        this.submitting = false;
        this.showMessage(this.editing
          ? 'Usuario actualizado correctamente.'
          : 'Usuario creado correctamente.');
        this.showFormModal = false;
        this.startCreate();
        this.loadUsers(this.pageNumber);
      },

      error: (error) => {
        this.submitting = false;
        this.errors = [];

        const apiError = error?.error;

        // 🔥 Detectar error de email duplicado
        const emailDuplicado =
          // caso 1: errors.Email (ASP.NET típico)
          Array.isArray(apiError?.errors?.Email) && apiError.errors.Email.length > 0 ||

          // caso 2: lista de errores con PropertyName
          (Array.isArray(apiError?.errors) &&
            apiError.errors.some((e: any) =>
              e.PropertyName === 'Email' ||
              e.propertyName === 'Email'
            )
          ) ||

          // caso 3: mensaje plano
          apiError?.message?.toLowerCase?.().includes('email') ||

          // caso 4: texto completo
          JSON.stringify(apiError).toLowerCase().includes('email');

        if (emailDuplicado) {
  this.form.get('email')?.setErrors({ emailTaken: true });

  this.errors = [
    'Ya existe un usuario registrado con este correo.'
  ];

  return;
}

        // 🔥 otros errores
        this.errors = extractApiErrors(error).map((e: any) =>
          typeof e === 'string'
            ? e
            : e?.Message || e?.message || 'Error inesperado'
        );
      }
    });
}

  remove(user: AppUser): void {
    if (!confirm(`Eliminar al usuario ${user.email}?`)) {
      return;
    }

    this.usersService.deleteUser(user.id).subscribe({
      next: () => {
        this.infoMessage = 'Usuario eliminado correctamente.';
        this.loadUsers(this.pageNumber);
      },
      error: (error) => {
        this.errors = extractApiErrors(error);
      },
    });
  }
  private clearMessages(): void {
    this.errors = [];
    this.infoMessage = '';
  }

  fieldErrors(
    fieldName: 'firstName' | 'lastName' | 'email' | 'password' | 'role' | 'status'
  ): string[] {
    return getFieldErrors(this.form.get(fieldName), this.validationMessages[fieldName]);
  }

  isFieldInvalid(fieldName: 'firstName' | 'lastName' | 'email' | 'password' | 'role' | 'status'): boolean {
    return hasFieldError(this.form.get(fieldName));
  }

  private setPasswordValidators(required: boolean): void {
    const validators = [
      Validators.maxLength(20),
      Validators.pattern(/^\S+$/), // sin espacios
      Validators.maxLength(20),
      Validators.pattern(/^\S+$/), // 🔥 sin espacios
      lowercaseValidator(),
      uppercaseValidator(),
      digitValidator(),
      specialCharacterValidator(),
    ];

    if (required) {
      validators.unshift(Validators.required);
    }

    this.form.controls.password.setValidators(validators);
    this.form.controls.password.updateValueAndValidity({ emitEvent: false });

    // 🔥 confirm password obligatorio SOLO si hay password
    this.form.controls.confirmPassword.setValidators([
      Validators.maxLength(20),
      Validators.pattern(/^\S+$/),
      required ? Validators.required : Validators.nullValidator
    ]);

    this.form.controls.confirmPassword.updateValueAndValidity({ emitEvent: false });
  }
  protected showPassword = false;
  protected showConfirmPassword = false;

  togglePassword(): void {
    this.showPassword = !this.showPassword;
  }

  toggleConfirmPassword(): void {
    this.showConfirmPassword = !this.showConfirmPassword;
  }


  public passwordsMatch(): boolean {
    const p1 = this.form.get('password')?.value;
    const p2 = this.form.get('confirmPassword')?.value;

    return p1 === p2;
  }


  blockSpaces(event: Event, controlName: string): void {
    const input = event.target as HTMLInputElement;

    const cleaned = input.value.replace(/\s/g, '');

    if (input.value !== cleaned) {
      input.value = cleaned;

      this.form.get(controlName)?.setValue(cleaned, {
        emitEvent: false
      });
    }
  }


  trimField(event: any, controlName: string): void {
    const value = this.form.get(controlName)?.value;

    if (value) {
      this.form.get(controlName)?.setValue(value.trim().replace(/\s+/g, ''), {
        emitEvent: false,
      });
    }
  }

  blockEmailSpaces(event: KeyboardEvent): void {
    if (event.code === 'Space') {
      event.preventDefault();
    }
  }

  blockEmailPaste(event: ClipboardEvent): void {
    event.preventDefault();

    const pasted = event.clipboardData?.getData('text') ?? '';
    const cleaned = pasted.replace(/\s/g, '');

    const control = this.form.get('email');
    control?.setValue(cleaned, { emitEvent: false });
  }

  get pages(): number[] {
    return Array.from({ length: this.totalPages }, (_, i) => i + 1);
  }
}
