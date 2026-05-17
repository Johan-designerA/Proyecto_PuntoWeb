import { CommonModule } from '@angular/common';
import { Component, inject, OnInit } from '@angular/core'
import {
  AbstractControl,
  FormArray,
  FormBuilder,
  ReactiveFormsModule,
  Validators,
  FormsModule,
  FormControl
} from '@angular/forms';

import {
  CreateOrderRequest,CreateOrderRequestPostgresql,
  Product
} from '../../core/models/api.models';
import { Customer } from '../../core/models/api.models';
import { CustomersService } from '../../core/services/customers.service';
import { OrdersService } from '../../core/services/orders.service';
import { ProductsService } from '../../core/services/products.service';
import { debounceTime, distinctUntilChanged } from 'rxjs/operators';

import { extractApiErrors } from '../../core/utils/api-error';
import { getFieldErrors } from '../../shared/validation/validation.helpers';
import { SalesService } from '../../core/services/sales.service';

import { PaginationComponent } from '../../shared/pagination/pagination.component';


type DraftOrder = {
  customerId: string;
  customer?: Customer;
  shipAddress: string;
  shipCity: string;
  shipCountry: string;
  shipPostalCode: string;
  details: any[];
  total: number;
  taxRate: number; // 🔥 NUEVO
  createdAt: Date;
};

@Component({
  selector: 'app-create-sale-page',
  standalone: true,
  imports: [CommonModule, ReactiveFormsModule, FormsModule, PaginationComponent],
  templateUrl: './create-sale-page.component.html',
  styleUrl: './create-sale-page.component.scss',
})

export class CreateSalePageComponent implements OnInit {
  protected nextOrderNumber: number = 1;
  protected currentDateTime: string = '';
  private readonly salesService = inject(SalesService);

  protected drafts: DraftOrder[] = [];
  private readonly fb = inject(FormBuilder);
  private readonly ordersService = inject(OrdersService);
  private readonly productsService = inject(ProductsService);

  // ================= FORM =================
 protected readonly form = this.fb.nonNullable.group({
  customerId: [{ value: '', disabled: true }, [
    Validators.required,
    Validators.minLength(5),
    Validators.maxLength(5)
  ]],
  shipAddress: ['', [Validators.required, Validators.maxLength(60)]],
  shipCity: ['', [Validators.required, Validators.minLength(3), Validators.maxLength(15)]],
  shipCountry: ['', [Validators.required, Validators.minLength(3), Validators.maxLength(15)]],
  shipPostalCode: ['', [Validators.required, Validators.pattern(/^[0-9]{5}$/)]],

  orderDetails: this.fb.array([]),

  // 🔥 AÑADE ESTO
  taxRate: [0.15]
});
get selectedTaxRate(): number {
  return Number(this.form.get('taxRate')?.value ?? 0);
}

protected productPageNumber = 1;
protected productPageSize = 5;
protected productTotalPages = 0;
protected productTotalCount =0; // variable para ver cantidad (registros) de productos


  protected submitting = false;
  protected errors: string[] = [];
  protected createdOrderId: number | null = null;
  protected submitted = false;

  // ================= MODAL =================
  protected showProductModal = false;
  protected products: Product[] = [];

  protected showCustomerModal = false;
  protected customers: Customer[] = [];

  protected customerSearchField = 'id';
  protected customerSearchValue = '';

  protected productSearchField = 'name';
  protected productSearchValue = '';

  protected selectedCustomer: Customer | null = null;

  private readonly customersService = inject(CustomersService);

  // ================= PRODUCTO =================
  protected selectedProduct: Product | null = null;

  protected quantityControl = new FormControl<number | null>(null, {
    validators: [Validators.required, Validators.min(1)]
  });

  protected quantityError = '';

  // ================= GETTER =================
  get orderDetails(): FormArray {
    return this.form.get('orderDetails') as FormArray;
  }

  // ================= CREAR DETALLE =================
  private createDetailGroup(product: Product, quantity: number) {
    return this.fb.group({
      productId: [{ value: product.id, disabled: true }],
      productName: [{ value: product.name, disabled: true }],
      unitPrice: [{ value: product.unitPrice, disabled: true }],
      quantity: [{ value: quantity, disabled: true }],

      // 🔥 AGREGA ESTO
        unitsInStock: [{ value: product.unitsInStock, disabled: true }],
        estado: [{ value: product.estado ?? true, disabled: true }],
        iva: [{ value: product.iva ?? 0, disabled: true }],
        imagen: [{ value: product.imagen ?? null, disabled: true }]
    });
  }

  // ================= PRODUCTOS =================
  loadProducts(): void {
    this.productsService.getProducts(1, 50).subscribe({
      next: r => {
          this.products = (r.items ?? []).filter(p => p.unitsInStock > 0 && p.estado);
        this.filteredProducts = [...this.products];
      },
      error: () => {
        this.products = [];
        this.filteredProducts = [];
      }
    });
  }



  filterProducts(): void {
    const search = this.productSearch.toLowerCase().trim();

    if (!search) {
      this.filteredProducts = [...this.products];
      return;
    }

    this.filteredProducts = this.products.filter(p =>
      p.name.toLowerCase().includes(search)
    );
  }

  openProductModal(): void {
    this.showProductModal = true;
    document.body.style.overflow = 'hidden';

    this.productSearchForm.reset({
      field: 'name',
      value: ''
    });

    this.loadProductsModal(1);
  }

  closeProductModal(): void {
    this.showProductModal = false;
    document.body.style.overflow = 'auto';
  }

  addProductToOrder(product: Product): void {
    this.selectedProduct = product;
    this.quantityControl.setValue(null);
    this.closeProductModal();
  }

  //-------------------------ABRIR / CERRAR MODAL ----------//
  openCustomerModal(): void {
    this.showCustomerModal = true;
    document.body.style.overflow = 'hidden';
    this.loadCustomersModal(1);
  }


  protected editingIndex: number | null = null;
  closeCustomerModal(): void {
    this.showCustomerModal = false;
    document.body.style.overflow = 'auto';
  }

  searchCustomers(): void {
    let value = this.customerSearchValue.trim();
    const field = this.customerSearchField;

    // 1. Validaciones de entrada
    if (value !== '') {
      if (field === 'currentBalance') {
        if (isNaN(Number(value))) {
          this.customers = [];
          this.customersTotalCount = 0;
          this.customerTotalPages = 0;
          return;
        }
      } else if (field === 'id') {
        value = value.toUpperCase();
      }
    }

    // 2. Sincronizamos el Formulario Reactivo con lo que el usuario escribió
    // Esto es vital para que loadCustomersModal sepa qué buscar al cambiar de página
    this.customerSearchForm.patchValue({
      field: field,
      value: value
    });

    // 3. Reiniciamos a la página 1
    this.loadCustomersModal(1);
  }
  
  selectCustomer(customer: Customer): void {

    this.form.patchValue({
      customerId: customer.id
    });

    this.selectedCustomer = customer;

    this.closeCustomerModal();
  }

  protected readonly customerSearchForm = this.fb.nonNullable.group({
    field: ['id'],
    value: [''],
  });


  protected customerPageNumber = 1;
  protected customerPageSize = 5;
  protected customerTotalPages = 0;
  protected customersTotalCount =0; // variable para ver cantidad (registros) de clientes

  loadCustomersModal(page = this.customerPageNumber): void {
    this.customerPageNumber = page;

    const { field, value } = this.customerSearchForm.getRawValue();
    let cleanValue = (value ?? '').toString().trim();
    
    let searchParam = '';

    if (cleanValue !== '') {
      // Validaciones de formato para la API
      if (field === 'currentBalance') {
        const numeric = Number(cleanValue);
        if (!isNaN(numeric)) {
          searchParam = `${field}:${numeric}`;
        }
      } else {
        if (field === 'id') cleanValue = cleanValue.toUpperCase();
        searchParam = `${field}:${cleanValue}`;
      }
    }

    this.customersService.getCustomers(
      page,
      this.customerPageSize,
      searchParam
    ).subscribe({
      next: (response) => {
        // 1. Filtrar solo los activos
        const activeCustomers = response.items.filter(c => c.estado === true);
        this.customers = activeCustomers;
        // 2. Lógica de Paginación Inteligente
        if (activeCustomers.length > 0 || response.totalCount > 0) {
          this.customerTotalPages = response.totalPages;
          // this.customersTotalCount = activeCustomers.length;
          this.customersTotalCount = response.totalCount;
        } else {
          this.customerTotalPages = 0;
          this.customersTotalCount = 0;
        }
      },
      error: () => {
        this.customers = [];
        this.customerTotalPages = 0;
        this.customersTotalCount = 0;
      }
    });
  }

  ngOnInit(): void {
    const saved = localStorage.getItem('drafts');
    if (saved) {
      this.drafts = JSON.parse(saved);
    }

    this.loadNextOrderNumber();
    this.updateCurrentDateTime();

    setInterval(() => {
      this.updateCurrentDateTime();
    }, 60000);

    this.productSearchForm.valueChanges
      .pipe(
        debounceTime(300),
        distinctUntilChanged((a, b) =>
          a.field === b.field && a.value === b.value
        )
      )
      .subscribe(({ field, value }) => {

        let cleanValue = (value ?? '').toString().trim();

        // 🔥 MISMA LÓGICA QUE PRODUCTS
        if (cleanValue === '') {
          this.loadProductsModal(1);
          return;
        }

        this.loadProductsModal(1);
      });

    // 🔥 RESET VALUE CUANDO CAMBIA EL CAMPO
    this.productSearchForm.controls.field.valueChanges.subscribe(() => {
      this.productSearchForm.controls.value.setValue('', { emitEvent: false });
    });
  }


  // ================= CONFIRMAR PRODUCTO =================
  confirmAddProduct(): void {

    this.quantityError = '';

    const quantity = this.quantityControl.value;

    if (!this.selectedProduct) {
      this.quantityError = 'Debe seleccionar un producto.';
      return;
    }

    if (!quantity || quantity <= 0) {
      this.quantityError = 'Cantidad inválida.';
      return;
    }

    const productId = this.selectedProduct.id;

    // 🔥 cantidad ya en la orden
    const currentInOrder = this.orderDetails.controls
      .filter(c => Number(c.getRawValue().productId) === productId)
      .reduce((acc, c) => acc + Number(c.getRawValue().quantity || 0), 0);

    // 🔥 si estás editando, restamos la cantidad actual de esa fila
    let currentEditingQty = 0;

    if (this.editingIndex !== null) {
      const editingControl = this.orderDetails.at(this.editingIndex);
      currentEditingQty = Number(editingControl.getRawValue().quantity || 0);
    }

    // 🔥 total después del cambio
    const totalAfterChange = currentInOrder - currentEditingQty + quantity;

    // 🔥 VALIDACIÓN REAL DE STOCK
    if (totalAfterChange > this.selectedProduct.unitsInStock) {
      this.quantityError = `Stock insuficiente. Disponible: ${this.selectedProduct.unitsInStock}`;
      return;
    }

    // =========================
    // 🔥 MODO EDICIÓN
    // =========================
    if (this.editingIndex !== null) {

      const control = this.orderDetails.at(this.editingIndex);

      control.patchValue({
        quantity: quantity
      });

    } else {

      // =========================
      // 🔥 MODO NORMAL
      // =========================
      const index = this.orderDetails.controls.findIndex(
        x => Number(x.getRawValue().productId) === productId
      );

      if (index !== -1) {

        const control = this.orderDetails.at(index);

        const currentQty = Number(control.getRawValue().quantity || 0);

        control.patchValue({
          quantity: currentQty + quantity
        });

      } else {

        this.orderDetails.push(
          this.createDetailGroup(this.selectedProduct, quantity)
        );
      }
    }

    // 🔥 limpiar estado
    this.clearSelectedProduct();
  }
  clearSelectedProduct(): void {
    this.selectedProduct = null;
    this.quantityControl.setValue(null);
    this.editingIndex = null; // 🔥 IMPORTANTE
  }

  removeDetail(index: number): void {
    this.orderDetails.removeAt(index);
  }

  // ================= SUBMIT (ARREGLADO) =================
 submit(): void {

  this.submitted = true;
  this.errors = [];
  this.successMessage = '';

  // ================================
  // 🔴 VALIDACIONES
  // ================================
  if (this.form.invalid) {
    this.form.markAllAsTouched();
    return;
  }

  if (this.orderDetails.length === 0) {
    this.errors = ['Debe agregar al menos un producto'];
    return;
  }

  let details: any[] = [];

  try {
    details = this.orderDetails.controls.map(c => {

      const raw = c.getRawValue();

      const productId = Number(raw.productId);
      const unitPrice = Number(raw.unitPrice);
      const quantity = Number(raw.quantity);

      if (!productId || productId <= 0 ||
          !unitPrice || unitPrice <= 0 ||
          !quantity || quantity <= 0) {

        throw new Error('Detalle inválido en la orden');
      }

      return { productId, unitPrice, quantity };
    });

  } catch (e) {
    this.errors = ['Hay un detalle inválido en la orden'];
    return;
  }

  const raw = this.form.getRawValue();

  const payload: CreateOrderRequest = {
    customerId: raw.customerId.trim().toUpperCase(),
    shipAddress: raw.shipAddress.trim(),
    shipCity: raw.shipCity.trim(),
    shipCountry: raw.shipCountry.trim(),
    shipPostalCode: raw.shipPostalCode?.trim() || '',
    orderDetails: details
  };

const payloadPostgres: CreateOrderRequestPostgresql = {
  subtotal: this.subtotal,
  totaldeliva: this.iva,
  totalventa: this.totalAmount,
  usuario: raw.customerId.trim().toUpperCase()
};

  

  // 🔥 GUARDAMOS snapshot para factura ANTES del reset
  const invoiceData = {
    orderNumber: this.nextOrderNumber,
    date: this.currentDateTime,
    customer: this.selectedCustomer,
    address: raw,
    details: this.orderDetails.controls.map(c => c.getRawValue()),
    total: this.totalAmount
  };

  console.log('PAYLOAD FINAL:', payload);

  this.submitting = true;

  // ================================
  // 🟢 CREAR ORDEN
  // ================================
  this.ordersService.createOrder(payload).subscribe({

    next: (orderId) => {

      this.createdOrderId = orderId;
      this.nextOrderNumber = orderId + 1;
      this.updateCurrentDateTime();

      // ================================
      // 🧾 GENERAR FACTURA
      // ================================
      this.printInvoice({
        ...invoiceData,
        orderNumber: orderId // 🔥 usar id real
      });

      // ================================
      // 📦 ACTUALIZAR STOCK
      // ================================
      this.orderDetails.controls.forEach(control => {

        const rawDetail = control.getRawValue();

        const productId = Number(rawDetail.productId);
        const quantity = Number(rawDetail.quantity);
        const currentStock = Number(rawDetail.unitsInStock);

        const newStock = currentStock - quantity;

        this.productsService.updateProduct(productId, {
          name: rawDetail.productName,
          unitPrice: rawDetail.unitPrice,
          unitsInStock: newStock < 0 ? 0 : newStock,
          estado: rawDetail.estado ?? true,
          iva: rawDetail.iva ?? 0,
          imagen: rawDetail.imagen ?? null
        }).subscribe({
          error: err => console.error('Error actualizando stock', err)
        });

      });

      // ================================
      // 🧹 RESET LIMPIO
      // ================================
      this.successMessage = `Orden #${orderId} creada exitosamente`;

      this.form.reset();
      this.orderDetails.clear();

      this.selectedProduct = null;
      this.selectedCustomer = null;
      this.quantityControl.setValue(null);

      this.submitted = false;
      this.submitting = false;
      this.errors = [];
    },

    error: (error) => {

      this.submitting = false;

      const backendMessage =
        error?.error?.errors?.[0]?.Message ||
        error?.error?.detail ||
        'Error desconocido';

      this.errorModalMessage = backendMessage;
      this.showErrorModal = true;
    }
  });


  this.ordersService.createOrderPostgresql(payloadPostgres)
  .subscribe({
    next: () => console.log('Postgres guardado'),
    error: err => console.error('Error Postgres', err)
  });
}


  // ================= VALIDACIÓN =================
  isInvalid(control: AbstractControl | null): boolean {
    return !!control && control.invalid && (control.touched || control.dirty || this.submitted);
  }

  fieldErrors(field: string): string[] {
    const control = this.form.get(field);
    if (!control || !control.errors) return [];

    const errors: string[] = [];

    if (control.errors['required']) {
      errors.push('Este campo es obligatorio');
    }

    if (control.errors['minlength']) {
      const required = control.errors['minlength'].requiredLength;
      errors.push(`Mínimo ${required} caracteres`);
    }

    if (control.errors['maxlength']) {
      const required = control.errors['maxlength'].requiredLength;
      errors.push(`Máximo ${required} caracteres`);
    }
    if (control.errors['pattern']) {
      errors.push('Debe contener exactamente 5 dígitos numéricos');
    }

    return errors;
  }

  detailFieldErrors(index: number, field: any): string[] {
    return [];
  }
  protected successMessage: string = '';
  validationSummary(): string[] {
    return [];
  }

  // SOLO LETRAS (sin números ni símbolos)
  onlyLetters(event: KeyboardEvent): void {
    const char = event.key;

    const regex = /^[a-zA-ZáéíóúÁÉÍÓÚñÑ\s]$/;

    if (!regex.test(char)) {
      event.preventDefault();
    }
  }

  // SOLO NÚMEROS
  onlyNumbers(event: KeyboardEvent): void {
    const char = event.key;

    if (!/^[0-9]$/.test(char)) {
      event.preventDefault();
    }
  }

  // DIRECCIÓN: letras + números + espacio + guion
  onlyAddress(event: KeyboardEvent): void {
    const char = event.key;

    const regex = /^[a-zA-Z0-9áéíóúÁÉÍÓÚñÑ\s\-]$/;

    if (!regex.test(char)) {
      event.preventDefault();
    }
  }

  protected filteredProducts: Product[] = [];
  protected productSearch: string = '';


 get subtotal(): number {
  return this.orderDetails.controls.reduce((acc, control) => {
    const price = Number(control.get('unitPrice')?.value || 0);
    const qty = Number(control.get('quantity')?.value || 0);
    return acc + (price * qty);
  }, 0);
}

get iva(): number {
  return this.subtotal * this.selectedIva;
}

get totalAmount(): number {
  return this.subtotal + this.iva;
}

  protected showErrorModal = false;
  protected errorModalMessage = '';

  /////////////MODAL ////////////////////
  closeErrorModal(): void {
    this.showErrorModal = false;
    this.errorModalMessage = '';
  }


  selectProduct(product: Product): void {
    if (product.unitsInStock === 0 || !product.estado) return;

    this.selectedProduct = product;
    this.quantityControl.setValue(null);

    this.closeProductModal();
  }

  protected readonly productSearchForm = this.fb.nonNullable.group({
    field: ['name'], // Asegúrate de que los nombres coincidan: 'field'
    value: [''],     // y 'value'
  });

  searchProducts(): void {
  let value = this.productSearchValue.trim();
  const field = this.productSearchField;

  // Validaciones existentes
  if (value !== '') {
    if (field === 'unitPrice' || field === 'unitsInStock') {
      if (isNaN(Number(value))) {
        this.filteredProducts = [];
        this.productTotalCount = 0;
        this.productTotalPages = 0;
        return;
      }
    } else if (field === 'name') {
      value = value.toUpperCase(); // 🔥 mismo patrón que backend
    }
  }

  // Sincronizamos con el Formulario Reactivo
  this.productSearchForm.patchValue({
    field: field,
    value: value
  });

  // Delegamos a loadProductsModal en la página 1
  this.loadProductsModal(1);
  }

loadProductsModal(page = 1): void {
  this.productPageNumber = page;

  const { field, value } = this.productSearchForm.getRawValue();
  let cleanValue = (value ?? '').toString().trim();
  let request$;

  // Construcción de la petición con validaciones
  if (cleanValue !== '') {
    if (field === 'unitPrice' || field === 'unitsInStock') {
      const numeric = Number(cleanValue);
      if (isNaN(numeric)) {
        this.filteredProducts = [];
        return;
      }

      request$ = this.productsService.getProducts(
        page, 
        this.productPageSize, 
        field, 
        numeric.toString()
      );
    } else {
      if (field === 'name') cleanValue = cleanValue.toUpperCase();
      request$ = this.productsService.getProducts(
        page, 
        this.productPageSize, 
        field, 
        cleanValue
      );
    }
  } else {
    request$ = this.productsService.getProducts(
      page,
      this.productPageSize
    );
  }

  request$.subscribe({
    next: (res) => {
      this.filteredProducts = (res.items ?? []).filter(p => p.unitsInStock > 0 && p.estado); // Filtro de existencias y estado activo para la venta
      if (this.filteredProducts.length > 0 || res.totalCount > 0) {
        this.productTotalPages = res.totalPages;
        this.productTotalCount = res.totalCount;
      } else {
        this.productTotalPages = 0;
        this.productTotalCount = 0;
      }
    },
    error: () => {
      this.filteredProducts = [];
      this.productTotalPages = 0;
      this.productTotalCount = 0;
    }
  });
}

  formatQuantity(event: Event): void {
    const input = event.target as HTMLInputElement;

    // eliminar todo lo que no sea número
    input.value = input.value.replace(/[^0-9]/g, '');

    // sincronizar con reactive form
    this.quantityControl.setValue(Number(input.value || 0));
  }

  formatPrice(value: number | null | undefined): string {
    if (value === null || value === undefined) return '0.00';

    return Number(value)
      .toFixed(2)   // 🔥 fuerza 2 decimales
      .replace(',', '.'); // 🔥 asegura punto
  }


  editDetail(index: number): void {

    const control = this.orderDetails.at(index);
    const raw = control.getRawValue();

    // 🔥 ya no dependes de this.products
    this.selectedProduct = {
      id: raw.productId,
      name: raw.productName,
      unitPrice: raw.unitPrice,
      unitsInStock: raw.unitsInStock,
      estado: raw.estado ?? true,
      iva: raw.iva ?? 0,
      imagen: raw.imagen ?? null
    } as Product;

    this.quantityControl.setValue(raw.quantity);
    this.editingIndex = index;
  }

  // 1. Suma de los precios base puros (Precio * Cantidad)
  get totalSubtotal(): number {
    return this.orderDetails.controls.reduce((acc, control) => {
      const price = control.get('unitPrice')?.value || 0;
      const qty = control.get('quantity')?.value || 0;
      return acc + (price * qty);
    }, 0);
  }

  // 2. Suma acumulada de los valores de IVA por producto (Precio * %IVA * Cantidad)
  get totalIva(): number {
    return this.orderDetails.controls.reduce((acc, control) => {
      const price = control.get('unitPrice')?.value || 0;
      const ivaPercent = control.get('iva')?.value || 0;
      const qty = control.get('quantity')?.value || 0;
      return acc + (price * ivaPercent * qty);
    }, 0);
  }

  // 3. Gran Total (Subtotal neto sin impuestos + Impuestos acumulados)
  get totalInvoiceAmount(): number {
    return this.totalSubtotal + this.totalIva;
  }

  private getCurrentQuantityInOrder(productId: number): number {
    return this.orderDetails.controls
      .filter(c => Number(c.getRawValue().productId) === productId)
      .reduce((acc, c) => acc + Number(c.getRawValue().quantity || 0), 0);
  }

  toUppercase(event: Event, controlName: string): void {
    const input = event.target as HTMLInputElement;

    let value = input.value;

    value = value.toUpperCase();

    input.value = value;

    this.form.get(controlName)?.setValue(value, {
      emitEvent: false,
    });
  }

  //----------GUARDADO COMO BORRADOR-----------//
 saveDraft(): void {

  const raw = this.form.getRawValue();

  const draft: DraftOrder = {
    customerId: raw.customerId,
    customer: this.selectedCustomer ?? undefined,
    shipAddress: raw.shipAddress,
    shipCity: raw.shipCity,
    shipCountry: raw.shipCountry,
    shipPostalCode: raw.shipPostalCode,
    details: this.orderDetails.controls.map(c => c.getRawValue()),
    total: this.totalAmount,

    taxRate: raw.taxRate, // 🔥 GUARDAR IVA

    createdAt: new Date()
  };

  this.drafts.push(draft);

  localStorage.setItem('drafts', JSON.stringify(this.drafts));
}

  protected showCancelModal = false;

  openCancelModal() {
    this.showCancelModal = true;
  }

  closeCancelModal() {
    this.showCancelModal = false;
  }

  handleSaveDraft() {

    const raw = this.form.getRawValue();

    const hasCustomer = raw.customerId && raw.customerId.trim() !== '';
    const hasAddress =
      raw.shipAddress.trim() !== '' ||
      raw.shipCity.trim() !== '' ||
      raw.shipCountry.trim() !== '' ||
      raw.shipPostalCode.trim() !== '';

    const hasDetails = this.orderDetails.length > 0;

    // 🔥 SI NO HAY NADA → mostrar modal y salir
    if (!hasCustomer && !hasAddress && !hasDetails) {

      this.errorModalMessage = 'No hay datos para guardar, saliendo...';
      this.showErrorModal = true;
      this.closeCancelModal();

      return;
    }

    // ✅ SI HAY DATOS → guardar normal
    this.saveDraft();
    this.resetForm();
    this.closeCancelModal();
  }
  discardSale() {
    this.resetForm();
    this.closeCancelModal();
  }

 resetForm(): void {

  this.form.reset({
    customerId: '',
    shipAddress: '',
    shipCity: '',
    shipCountry: '',
    shipPostalCode: '',
    taxRate: 0.15 
  });

  this.orderDetails.clear();

  this.selectedCustomer = null;
  this.selectedProduct = null;

  this.quantityControl.setValue(null);

  this.submitted = false;
  this.errors = [];
}

  protected showDraftsModal = false;

  openDraftsModal() {
    this.showDraftsModal = true;
  }

  closeDraftsModal() {
    this.showDraftsModal = false;
  }

 loadDraft(index: number): void {

  const draft = this.drafts[index];

  if (!draft) return;

  this.resetForm();

  // ================= FORM =================
 this.form.patchValue({
  customerId: draft.customerId,
  shipAddress: draft.shipAddress,
  shipCity: draft.shipCity,
  shipCountry: draft.shipCountry,
  shipPostalCode: draft.shipPostalCode,
  taxRate: Number(draft.taxRate ?? 0.15)
});

  // ================= CUSTOMER =================
  this.selectedCustomer = draft.customer ?? null;

  // ================= DETAILS =================
  draft.details.forEach(d => {

    this.orderDetails.push(
      this.fb.group({
        productId: [{ value: d.productId, disabled: true }],
        productName: [{ value: d.productName, disabled: true }],
        unitPrice: [{ value: d.unitPrice, disabled: true }],
        quantity: [{ value: d.quantity, disabled: true }],
        unitsInStock: [{ value: d.unitsInStock, disabled: true }],
        estado: [{ value: d.estado ?? true, disabled: true }],
        iva: [{ value: d.iva ?? 0, disabled: true }],
        imagen: [{ value: d.imagen ?? null, disabled: true }]
      })
    );

  });

  this.closeDraftsModal();
}

  protected showConfirmDiscardModal = false;
  openConfirmDiscardModal() {
    this.showCancelModal = false; // ocultas el modal actual
    this.showConfirmDiscardModal = true;
  }

  closeConfirmDiscardModal() {
    this.showConfirmDiscardModal = false;
    this.showCancelModal = true; // regresa al anterior
  }

  confirmDiscard() {
    this.resetForm();
    this.showConfirmDiscardModal = false;
  }

  //-----obtener ultimo id de la venta---//
  private loadNextOrderNumber(): void {

    this.salesService.getSales(1, 1).subscribe({
      next: (res) => {

        if (res.items.length > 0) {
          const lastSale = res.items[0]; // 🔥 porque viene DESC
          this.nextOrderNumber = lastSale.id + 1;
        } else {
          this.nextOrderNumber = 1;
        }

      },
      error: () => {
        this.nextOrderNumber = 1;
      }
    });
  }

  private updateCurrentDateTime(): void {

    const now = new Date();

    const date = now.toLocaleDateString('es-EC');

    const time = now.toLocaleTimeString('es-EC', {
      hour: '2-digit',
      minute: '2-digit',
      hour12: false // 🔥 FORMATO 24H
    });

    this.currentDateTime = `${date} ${time}`;
  }

  protected showInvoiceModal = false;
protected invoiceData: any = null;


printInvoice(data: any): void {
  const win = window.open('', '_blank', 'width=900,height=700');

  if (!win) {
    this.invoiceData = data;
    this.showInvoiceModal = true;
    return;
  }

  const safe = (value: any) => (value ?? '').toString();

  // variables para acumular los totales generales durante el mapeo de la tabla
  let totalSubtotalBase = 0;
  let totalIvaAcumulado = 0;

  const tableRowsHtml = data.details.map((d: any) => {
    const price = Number(d.unitPrice) || 0;
    const qty = Number(d.quantity) || 0;
    const ivaPercent = Number(d.iva) || 0; // Capturamos el decimal del IVA (ej: 0.12 o 0.15)

    // Cálculos por fila
    const baseRowSubtotal = price * qty;
    const ivaRowValue = baseRowSubtotal * ivaPercent;
    const finalRowSubtotal = baseRowSubtotal + ivaRowValue; // Precio + IVA multiplicado por cantidad

    // Acumuladores para el bloque de resumen inferior
    totalSubtotalBase += baseRowSubtotal;
    totalIvaAcumulado += ivaRowValue;

    return `
      <tr>
        <td>${safe(d.productId)}</td>
        <td>${safe(d.productName)}</td>
        <td class="right">$${price.toFixed(2)}</td>
        <td class="right">${(ivaPercent * 100).toFixed(0)}%</td> <td class="right">${qty}</td>
        <td class="right">$${finalRowSubtotal.toFixed(2)}</td> </tr>
    `;
  }).join('');

  const grandTotal = totalSubtotalBase + totalIvaAcumulado;

  const html = `
<html>
<head>
  <title>Factura ${safe(data.orderNumber)}</title>

  <style>
    body {
      font-family: 'Segoe UI', Arial, sans-serif;
      padding: 30px;
      color: #333;
    }

    .invoice-box {
      max-width: 900px;
      margin: auto;
      border: 1px solid #eee;
      padding: 25px;
      border-radius: 10px;
    }

    /* HEADER */
    .header {
      display: flex;
      justify-content: space-between;
      align-items: center;
      border-bottom: 2px solid #2e7d5b;
      padding-bottom: 10px;
      margin-bottom: 20px;
    }

    .company {
      font-size: 22px;
      font-weight: bold;
      color: #2e7d5b;
    }

    .invoice-title {
      text-align: right;
    }

    .invoice-title h1 {
      margin: 0;
      font-size: 28px;
    }

    .invoice-title span {
      font-size: 14px;
      color: #666;
    }

    /* INFO */
    .info {
      display: flex;
      justify-content: space-between;
      margin-bottom: 20px;
    }

    .block {
      width: 48%;
    }

    .block h4 {
      margin-bottom: 6px;
      color: #2e7d5b;
    }

    .block div {
      font-size: 14px;
      margin-bottom: 3px;
    }

    /* TABLE */
    table {
      width: 100%;
      border-collapse: collapse;
      margin-top: 15px;
    }

    th {
      background: #2e7d5b;
      color: white;
      padding: 10px;
      font-size: 13px;
      text-align: left;
    }

    td {
      padding: 10px;
      border-bottom: 1px solid #eee;
      font-size: 13px;
    }

    td.right, th.right {
      text-align: right;
    }

    /* TOTAL BOX OPTIMIZADO */
    .total-container {
      margin-top: 20px;
      display: flex;
      justify-content: flex-end;
    }

    .total-box {
      width: 280px;
      font-size: 14px;
    }

    .total-row {
      display: flex;
      justify-content: space-between;
      padding: 4px 0;
    }

    .grand-total-row {
      display: flex;
      justify-content: space-between;
      border-top: 2px solid #2e7d5b;
      padding-top: 8px;
      margin-top: 6px;
      font-size: 18px;
      font-weight: bold;
      color: #2e7d5b;
    }

    /* FOOTER */
    .footer {
      margin-top: 40px;
      text-align: center;
      font-size: 12px;
      color: #777;
    }

    /* Estilos nativos para forzar la impresión limpia */
    @media print {
      body { padding: 0; }
      .invoice-box { border: none; padding: 0; }
    }
  </style>
</head>

<body>

  <div class="invoice-box">

    <div class="header">
      <div class="company">
        Mi Empresa S.A.
      </div>

      <div class="invoice-title">
        <h1>FACTURA</h1>
        <span># ${safe(data.orderNumber)}</span><br>
        <span>${safe(data.date)}</span>
      </div>
    </div>

    <div class="info">
      <div class="block">
        <h4>Cliente</h4>
        <div>${safe(data.customer?.name)} ${safe(data.customer?.lastName)}</div>
      </div>

      <div class="block">
        <h4>Dirección de envío</h4>
        <div>${safe(data.address?.shipAddress)}</div>
        <div>${safe(data.address?.shipCity)}, ${safe(data.address?.shipCountry)}</div>
        <div>CP: ${safe(data.address?.shipPostalCode)}</div>
      </div>
    </div>

    <table>
      <thead>
        <tr>
          <th>ID</th>
          <th>Producto</th>
          <th class="right">Precio Base</th>
          <th class="right">IVA</th> <th class="right">Cantidad</th>
          <th class="right">Subtotal</th>
        </tr>
      </thead>
      <tbody>
        ${tableRowsHtml}
      </tbody>
    </table>

    <div class="total-container">
      <div class="total-box">
        <div class="total-row">
          <span>Subtotal Neto:</span>
          <span>$${totalSubtotalBase.toFixed(2)}</span>
        </div>
        <div class="total-row">
          <span>Subtotal IVA:</span>
          <span>$${totalIvaAcumulado.toFixed(2)}</span>
        </div>
        <div class="grand-total-row">
          <span>TOTAL:</span>
          <span>$${grandTotal.toFixed(2)}</span>
        </div>
      </div>
    </div>

    <div class="footer">
      Gracias por su compra
    </div>

  </div>

</body>
</html>
`;

  win.document.open();
  win.document.write(html);
  win.document.close();

  win.onload = () => {
    win.focus();
    win.print();
    win.onafterprint = () => {
      win.close();
    };
  };
}

closeInvoice(): void {
  this.showInvoiceModal = false;
  this.invoiceData = null;
}

get selectedIva(): number {
  return Number(this.form.get('taxRate')?.value ?? 0);
}


}
