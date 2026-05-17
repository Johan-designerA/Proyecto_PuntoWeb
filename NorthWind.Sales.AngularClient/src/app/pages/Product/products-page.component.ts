import { CommonModule } from '@angular/common';
import { Component, inject, OnInit } from '@angular/core';
import { FormBuilder, ReactiveFormsModule, Validators } from '@angular/forms';
import { debounceTime, distinctUntilChanged } from 'rxjs';
import { Product, SaveProductRequest } from '../../core/models/api.models';
import { ProductsService } from '../../core/services/products.service';
import { extractApiErrors } from '../../core/utils/api-error';
import { PaginationComponent } from '../../shared/pagination/pagination.component';
import { getFieldErrors, nonNegativeNumberValidator } from '../../shared/validation/validation.helpers';

@Component({
  selector: 'app-products-page',
  imports: [CommonModule, ReactiveFormsModule, PaginationComponent],
  templateUrl: './products-page.component.html',
  styleUrl: './products-page.component.scss',
})
export class ProductsPageComponent implements OnInit {
  private readonly fb = inject(FormBuilder);
  private readonly productsService = inject(ProductsService);

  protected readonly searchForm = this.fb.nonNullable.group({
    field: ['name'],
    value: [''],
  });

 protected readonly form = this.fb.nonNullable.group({
  id: [0],
  name: ['', [Validators.required, Validators.maxLength(40)]],
  unitsInStock: [null as number | null, [Validators.required, nonNegativeNumberValidator()]],
  unitPrice: [null as number | null, [Validators.required, Validators.min(0.01)]],
  estado: [true],
  iva: [0],
  imagen: [''],
});

  protected products: Product[] = [];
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
    name: {
      required: 'El nombre del producto es obligatorio.',
      maxlength: 'El nombre del producto no puede exceder 40 caracteres.',
    },
    unitsInStock: {
      required: 'El stock es obligatorio.',
      nonNegative: 'Las unidades en stock no pueden ser negativas.',
    },
    unitPrice: {
      required: 'El precio unitario es obligatorio.',
      min: 'El precio unitario debe ser mayor que cero.',
    },
    estado: {
      required: 'Debe seleccionar un estado.',
    },
    iva: { required: 'Debes seleccionar un porcentaje de IVA.' },
  };

  protected readonly statusOptions = [
    { value: true, label: 'Activo' },
    { value: false, label: 'Bloqueado' },
  ];

    protected readonly ivaOptions = [
    { value: 0.0, label: '0 %' },
    { value: 0.15, label: '15 %' },
  ];

  protected imageFileName = ''; 
  protected imagePreview: string | null = null; // Variable para manejar preview de IMG


  ngOnInit(): void {
    this.startCreate();

    this.searchForm.valueChanges
      .pipe(
        debounceTime(300),
        distinctUntilChanged((a, b) =>
          a.field === b.field && a.value === b.value
        )
      )
      .subscribe(({ field, value }) => {

        const cleanValue = (value ?? '').toString().trim();

        // 🚨 CLAVE: NO LLAMES SI ESTÁ VACÍO
        if (cleanValue === '') {
          this.loadProducts(1); // o quita esto si no quieres recargar todo
          return;
        }

        this.loadProducts(1);
      });

    // 🔥 IMPORTANTE: NO DISPARAR EVENTO
    this.searchForm.controls.field.valueChanges.subscribe(() => {
      this.searchForm.controls.value.setValue('', { emitEvent: false });
    });

    this.loadProducts();
  }

  blockNegativeAndInvalid(event: KeyboardEvent): void {
    const blockedKeys = ['-', '+', 'e', 'E'];

    if (blockedKeys.includes(event.key)) {
      event.preventDefault();
    }
  }

private formatMoney(value: number): string {
  return new Intl.NumberFormat('en-US', {
    minimumFractionDigits: 2,
    maximumFractionDigits: 2,
  }).format(value || 0);
}

unformatUnitPrice(event: Event): void {
  const input = event.target as HTMLInputElement;
  const value = this.form.get('unitPrice')?.value;

  input.value = value != null ? String(value) : '0.00';
}



onlyNumbers(event: Event, controlName: string): void {
  const input = event.target as HTMLInputElement;

  let value = input.value.replace(/[^0-9]/g, '');

  // máximo 5 dígitos
  value = value.substring(0, 5);

  input.value = value;

  this.form.get(controlName)?.setValue(
    value === '' ? 0 : Number(value),
    { emitEvent: false }
  );
}



onlyDecimal(event: Event, controlName: string): void {
  const input = event.target as HTMLInputElement;

  let value = input.value;

  // 🔥 permitir solo números y punto
  value = value.replace(/[^0-9.]/g, '');

  // 🔥 permitir escribir SOLO 1 punto sin romper escritura
  const firstDot = value.indexOf('.');
  if (firstDot !== -1) {
    value =
      value.substring(0, firstDot + 1) +
      value.substring(firstDot + 1).replace(/\./g, '');
  }

  let [intPart, decimalPart] = value.split('.');

  if (!intPart) intPart = '0';

  if (decimalPart !== undefined) {
    decimalPart = decimalPart.substring(0, 2);
  }

  const cleanValue =
    decimalPart !== undefined ? `${intPart}.${decimalPart}` : intPart;

  // 🔥 SOLO input, NO FORM CONTROL
  input.value = cleanValue;

  // ❌ ELIMINADO A PROPÓSITO:
  // this.form.get(controlName)?.setValue(...)
}



  onlyLettersUppercase(event: Event, controlName: string): void {
    const input = event.target as HTMLInputElement;

    let value = input.value;

    // quitar TODO lo que no sea letra o espacio
   value = value.replace(/[^a-zA-ZñÑáéíóúÁÉÍÓÚ\s]/g, '');

    // convertir a mayúsculas
    value = value.toUpperCase();

    input.value = value;

    this.form.get(controlName)?.setValue(value, {
      emitEvent: false,
    });
  }

  onImageSelected(event: Event): void {
    const input = event.target as HTMLInputElement;
    const file = input.files?.[0];

    if (!file) {
      this.clearImage(); // Usa clearImage para limpiar todo
      return;
    }

    if (!file.type.startsWith('image/')) {
      this.errors = ['Debe seleccionar un archivo de imagen valido.'];
      input.value = '';
      return;
    }

    const reader = new FileReader();
    reader.onload = () => {
      const result = reader.result?.toString() ?? '';
      this.imagePreview = result; // 🔥 Mostrar vista previa local
      const base64 = result.includes(',') ? result.split(',')[1] : result;
      this.form.controls.imagen.setValue(base64);
      this.imageFileName = file.name;
    };
    reader.readAsDataURL(file);
  }

  clearImage(): void {
    this.form.controls.imagen.setValue('');
    this.imageFileName = '';
    this.imagePreview = null; // 🔥 Limpiar vista previa
  }

  getProductImage(product: Product): string | null {
    return product.imagen ? `data:image/*;base64,${product.imagen}` : null;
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
    }, 3500); // 3500ms = 3,5 segundos
  }

  loadProducts(page = this.pageNumber): void {
    this.loading = true;
    this.errors = [];
    this.pageNumber = page;

    const formValue = this.searchForm.getRawValue();

    const field = formValue.field;
    const value = formValue.value;

    const cleanValue = (value ?? '').toString().trim();

    let request$;

    if (cleanValue !== '') {
      const searchValue = field === 'estado'
        ? this.toStatusSearchValue(cleanValue)
        : cleanValue;

      if (field === 'estado' && searchValue === null) {
        this.loading = false;
        this.products = [];
        this.totalPages = 0;
        this.totalCount = 0;
        return;
      }

      request$ = this.productsService.getProducts(
        page,
        this.pageSize,
        field,
        searchValue ?? cleanValue
      );
    } else {
      request$ = this.productsService.getProducts(
        page,
        this.pageSize
      );
    }

    request$.subscribe({
      next: (response) => {
        this.loading = false;
        this.products = response.items;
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
  this.imagePreview = null; // 🔥 Limpiar al crear nuevo

  this.form.reset({
    id: 0,
    name: '',
    unitsInStock: null,
    unitPrice: null,
    estado: true,
    iva: 0,
    imagen: '',
  });
  this.imageFileName = '';

  setTimeout(() => {
    const input = document.querySelector(
      'input[formControlName="unitPrice"]'
    ) as HTMLInputElement;

    if (input) input.value = '';
  });
}

  startEdit(product: Product): void {
  this.editing = true;
  this.showFormModal = true; // 🔥 Abrir modal al editar

  this.form.reset({
    ...product,
    unitPrice: Number(product.unitPrice), // mantener number
    estado: product.estado ?? true,
    iva: product.iva ?? 0,
    imagen: product.imagen ?? '',
  });
  this.imageFileName = product.imagen ? 'Imagen actual' : '';

  // 🔥 NUEVO: Setea la vista previa con la imagen que viene del producto
  this.imagePreview = product.imagen ? `data:image/*;base64,${product.imagen}` : null;

  // 🔥 FORZAR formato visual 2 decimales
  setTimeout(() => {
    const input = document.querySelector(
      'input[formControlName="unitPrice"]'
    ) as HTMLInputElement;

    if (input && product.unitPrice != null) {
      input.value = Number(product.unitPrice).toFixed(2);
    }
  });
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
    const payload: SaveProductRequest = {
      name: raw.name.trim().toUpperCase(),
      unitsInStock: Number(raw.unitsInStock),
     unitPrice: raw.unitPrice ? parseFloat(Number(raw.unitPrice).toFixed(2)) : 0,
      estado: raw.estado,
      iva: raw.iva ?? 0,
      imagen: raw.imagen || null,
    };

    const request = this.editing
      ? this.productsService.updateProduct(raw.id, payload)
      : this.productsService.createProduct(payload);

    request.subscribe({
      next: () => {
        this.submitting = false;
        this.showMessage(this.editing ? 'Producto actualizado correctamente.' : 'Producto creado correctamente.');

        this.showFormModal = false;
        this.startCreate();
        this.loadProducts(this.pageNumber);
      },
      error: (error) => {
        this.submitting = false;
        this.errors = extractApiErrors(error);
      },
    });
  }

remove(product: Product): void {
  this.productsService.deleteProduct(product.id).subscribe({
    next: () => {
      this.showMessage('Producto eliminado correctamente.');
      this.loadProducts(this.pageNumber);
    },
    error: (error) => {

      // 🔥 mensaje directo del backend (ajusta según tu API)
      const backendMessage =
        error?.error?.message ||
        error?.error ||
        'No se pudo eliminar el producto.';

      this.deleteModalMessage = `No se puede eliminar el producto "${product.name}" porque ya existen ventas asociadas.`;

      this.showDeleteModal = true;
    },
  });
}
  fieldErrors(fieldName: 'name' | 'unitsInStock' | 'unitPrice' | 'estado' | 'iva'): string[] {
    return getFieldErrors(this.form.get(fieldName), this.validationMessages[fieldName]);
  }

  protected readonly filterOptions = [
    { value: 'id', label: 'ID' },
    { value: 'name', label: 'Nombre' },
    { value: 'unitsInStock', label: 'Stock' },
    { value: 'unitPrice', label: 'Precio' },
    { value: 'estado', label: 'Estado' },
  ];

private toStatusSearchValue(value: string): string | null {
  const lowerValue = value.toLowerCase();

  if ('activo'.includes(lowerValue)) {
    return 'true';
  }

  if ('bloqueado'.includes(lowerValue)) {
    return 'false';
  }

  return null;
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

  // ✔ letras incluyendo ñ y vocales con tilde
  const regex = /^[a-zA-ZñÑáéíóúÁÉÍÓÚ\s]$/;

  if (!regex.test(event.key)) {
    event.preventDefault();
  }
}




formatUnitPriceOnFocus(event: Event): void {
  const input = event.target as HTMLInputElement;

  const value = this.form.get('unitPrice')?.value;

  // mostrar crudo (sin formateo)
  input.value = value != null ? String(value) : '';
}

formatUnitPriceOnBlur(event: Event): void {
  const input = event.target as HTMLInputElement;

  const num = Number(input.value);

  if (isNaN(num)) {
    input.value = '';
    this.form.get('unitPrice')?.setValue(null);
    return;
  }

  const fixed = Number(num.toFixed(2));

  input.value = fixed.toFixed(2);

  this.form.get('unitPrice')?.setValue(fixed);
}
protected showDeleteModal = false;
protected deleteModalMessage = '';
  
blockSpace(event: KeyboardEvent): void {
  if (event.key === ' ') {
    event.preventDefault();
  }
}


removeSpaces(controlName: string, event: Event): void {
  const input = event.target as HTMLInputElement;

  const clean = input.value.replace(/\s+/g, '');

  input.value = clean;

  this.form.get(controlName)?.setValue(clean, { emitEvent: false });
}
}
