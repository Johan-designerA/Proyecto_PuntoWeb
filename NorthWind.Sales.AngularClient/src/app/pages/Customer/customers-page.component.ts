import { CommonModule } from '@angular/common';
import { Component, inject, OnInit } from '@angular/core';
import { FormBuilder, ReactiveFormsModule, Validators } from '@angular/forms';
import { debounceTime, distinctUntilChanged } from 'rxjs';

import { Customer, SaveCustomerRequest } from '../../core/models/api.models';
import { CustomersService } from '../../core/services/customers.service';
import { extractApiErrors } from '../../core/utils/api-error';
import { PaginationComponent } from '../../shared/pagination/pagination.component';
import { getFieldErrors, nonNegativeNumberValidator } from '../../shared/validation/validation.helpers';

@Component({
  selector: 'app-customers-page',
  imports: [CommonModule, ReactiveFormsModule, PaginationComponent],
  templateUrl: './customers-page.component.html',
  styleUrl: './customers-page.component.scss',
})
export class CustomersPageComponent implements OnInit {
  private readonly fb = inject(FormBuilder);
  private readonly customersService = inject(CustomersService);

  // 🔥 SEARCH FORM TIPO PRODUCTS
  protected readonly searchForm = this.fb.nonNullable.group({
    field: ['id'],
    value: [''],
  });

  protected readonly form = this.fb.nonNullable.group({
    id: [
      '',
      [
        Validators.required,
        Validators.maxLength(5),
        Validators.pattern(/^\S+$/) 
      ]
    ],
    name: [
      '',
      [
        Validators.required,
        Validators.maxLength(40),
        Validators.pattern(/^\S.*\S$/) 
      ]
    ],
    lastName: [
      '',
      [
        Validators.required,
        Validators.maxLength(40),
        Validators.pattern(/^\S.*\S$/)
      ]
    ],
    currentBalance: [
      null as number | null,
      [
        Validators.required,
        Validators.min(0)
      ]
    ],
    estado: [true],
  });

  protected customers: Customer[] = [];
  protected pageNumber = 1;
  protected pageSize = 5;
  protected totalPages = 0;
  protected totalCount = 0;

  protected loading = false;
  protected submitting = false;
  protected editing = false;

  protected errors: string[] = [];
  protected infoMessage = '';

  // 🔥 IGUAL QUE PRODUCTS
  protected readonly filterOptions = [
    { value: 'id', label: 'Código' },
    { value: 'name', label: 'Nombre' },
    { value: 'lastname', label: 'Apellido' }, // 👈
    { value: 'currentBalance', label: 'Saldo' },
    { value: 'estado', label: 'Estado' },
  ];

  protected readonly statusOptions = [
    { value: true, label: 'Activo' },
    { value: false, label: 'Bloqueado' },
  ];

  protected readonly validationMessages = {
    id: {
      required: 'El código del cliente es obligatorio.',
      minlength: 'Debe tener 5 caracteres.',
      maxlength: 'Debe tener 5 caracteres.',
    },
    name: {
      required: 'El nombre del cliente es obligatorio.',
      maxlength: 'No puede exceder 40 caracteres.',
    },
    lastName: { // 👈
      required: 'El apellido es obligatorio.',
      maxlength: 'No puede exceder 40 caracteres.',
    },
    currentBalance: {
      required: 'El saldo es obligatorio.',
      nonNegative: 'No puede ser negativo.',
    },
    estado: {
      required: 'Debe seleccionar un estado.',
    },
  };

  ngOnInit(): void {
    this.startCreate();

    this.loadCustomers(1); // 🔥 ESTO FALTABA

    this.searchForm.valueChanges
      .pipe(
        debounceTime(300),
        distinctUntilChanged((a, b) =>
          a.field === b.field && a.value === b.value
        )
      )
      .subscribe(({ field, value }) => {

        const cleanValue = (value ?? '').toString().trim();

        if (cleanValue === '') {
          this.loadCustomers(1);
          return;
        }

        this.loadCustomers(1);
      });
  }

 onlyLettersUppercase(event: Event, controlName: string): void {
  const input = event.target as HTMLInputElement;

  let value = input.value;

  // ✅ permite ñ, Ñ y tildes
  value = value.replace(/[^a-zA-ZñÑáéíóúÁÉÍÓÚ\s]/g, '');

  value = value.toUpperCase();

  input.value = value;

  this.form.get(controlName)?.setValue(value, {
    emitEvent: false,
  });
}

  onlyDecimal(event: Event, controlName: string): void {
    const input = event.target as HTMLInputElement;

    let value = input.value;

    // solo números y punto
    value = value.replace(/[^0-9.]/g, '');

    // solo un punto
    const parts = value.split('.');
    if (parts.length > 2) {
      value = parts[0] + '.' + parts.slice(1).join('');
    }

    let [intPart, decimalPart] = value.split('.');

    if (value === '') {
      this.form.get(controlName)?.setValue(null, { emitEvent: false });
      input.value = '';
      this.syncEstadoFromBalance(null);
      return;
    }

    if (!intPart) intPart = '';

    if (decimalPart !== undefined) {
      decimalPart = decimalPart.substring(0, 2);
    }

    const cleanValue =
      decimalPart !== undefined ? `${intPart}.${decimalPart}` : intPart;

    input.value = cleanValue;

    this.form.get(controlName)?.setValue(cleanValue, {
      emitEvent: false,
    });

    this.syncEstadoFromBalance(cleanValue);
  }

  private syncEstadoFromBalance(value: string | number | null): void {
    const balance = Number(value ?? 0);
    const estado = balance <= 0;

    this.form.controls.estado.setValue(estado, {
      emitEvent: false,
    });
  }

  blockNegativeAndInvalid(event: KeyboardEvent): void {
    const blockedKeys = ['-', '+', 'e', 'E'];

    if (blockedKeys.includes(event.key)) {
      event.preventDefault();
    }
  }

  blockNameInvalidKeys(event: KeyboardEvent): void {
  const allowedControlKeys = [
    'Backspace',
    'Tab',
    'ArrowLeft',
    'ArrowRight',
    'Delete',
  ];

  if (allowedControlKeys.includes(event.key)) {
    return;
  }

  const regex = /^[a-zA-ZñÑáéíóúÁÉÍÓÚ\s]$/;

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
    }, 3500);
  }

  loadCustomers(page = this.pageNumber): void {
    this.loading = true;
    this.errors = [];
    this.pageNumber = page;

    const { field, value } = this.searchForm.getRawValue();
    const cleanValue = (value ?? '').toString().trim();

    let searchParam = '';

    if (cleanValue !== '') {

      if (field === 'estado') {
        const lowerValue = cleanValue.toLowerCase();
        if ('activo'.includes(lowerValue)) {
          searchParam = `${field}:true`;
        } else if ('bloqueado'.includes(lowerValue)) {
          searchParam = `${field}:false`;
        }
      } else if (field === 'currentBalance') {
        const numeric = Number(cleanValue);

        if (!isNaN(numeric)) {
          searchParam = `${field}:${numeric}`;
        }
      } else {
        searchParam = `${field}:${cleanValue}`;
      }
    }

    this.customersService.getCustomers(
      page,
      this.pageSize,
      searchParam
    ).subscribe({
      next: (response) => {
        this.loading = false;
        this.customers = response.items;
        this.totalPages = response.totalPages;
        this.totalCount = response.totalCount;
      },
      error: (error) => {
        this.loading = false;
        this.errors = extractApiErrors(error);
      },
    });
  }

  startCreate(): void {
    this.editing = false;
    this.form.reset({ id: '', name: '', lastName: '', currentBalance: 0, estado: true });
    this.form.controls.id.enable();
  }

  startEdit(customer: Customer): void {
    this.editing = true;
    this.showFormModal = true; // 🔥 Abrir modal al editar

    this.form.reset({
      ...customer,
      currentBalance: this.formatBalance(customer.currentBalance) as any,
      estado: Number(customer.currentBalance) <= 0
    });

    this.form.controls.id.disable();
  }

  protected getCustomerEstado(customer: Customer): boolean {
    return  customer.estado == true;
  }

  private toBooleanEstado(value: unknown): boolean {
    return value === true || value === 'true';
  }

  private formatBalance(value: number | null): string {
    if (value === null || value === undefined) return '0.00';
    return Number(value).toFixed(2);
  }

  submit(): void {
    if (this.form.invalid || this.submitting) {
      this.form.markAllAsTouched();
      return;
    }

    this.submitting = true;
    this.errors = [];
    this.infoMessage = '';

    const raw = this.form.getRawValue();

    const payload: SaveCustomerRequest = {
      id: raw.id.trim().toUpperCase(),
      name: raw.name.trim(),
      lastName: raw.lastName.trim(),
      currentBalance: Number(raw.currentBalance),
      //estado: this.toBooleanEstado(raw.estado),
      estado: Number(raw.currentBalance) <= 0
    };

    const request = this.editing
      ? this.customersService.updateCustomer(payload)
      : this.customersService.createCustomer(payload);

    request.subscribe({
      next: () => {
        this.submitting = false;
        // 🔥 Usamos el nuevo método con temporizador
        this.showMessage(this.editing ? 'Cliente actualizado correctamente.' : 'Cliente creado correctamente.');
        this.showFormModal = false;
        this.startCreate();
        this.loadCustomers(this.pageNumber);
      },
      error: (error) => {
        this.submitting = false;
        this.errors = extractApiErrors(error);
      },
    });
  }

  remove(customer: Customer): void {
    if (!confirm(`¿Eliminar al cliente ${customer.id}?`)) {
      return;
    }

    this.customersService.deleteCustomer(customer.id).subscribe({
      next: () => {
        this.showMessage('Cliente eliminado correctamente.'); // 🔥 Usamos el nuevo método con temporizador
        this.loadCustomers(this.pageNumber);
      },
      error: (error) => {

        const backendMessage =
          error?.error?.errors?.[0]?.Message ||
          error?.error?.detail ||
          'No se puede eliminar el cliente porque tiene ventas registradas.';

        this.deleteErrorMessage = backendMessage;
        this.showDeleteErrorModal = true;
      },
    });
  }

  fieldErrors(fieldName: 'id' | 'name' | 'lastName' | 'currentBalance' | 'estado'): string[] {
    return getFieldErrors(this.form.get(fieldName), this.validationMessages[fieldName]);
  }

  protected showDeleteErrorModal = false;
  protected deleteErrorMessage = '';

  closeDeleteErrorModal(): void {
    this.showDeleteErrorModal = false;
    this.deleteErrorMessage = '';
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

}
