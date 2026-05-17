import { CommonModule, CurrencyPipe, DatePipe } from '@angular/common';
import { Component, inject, OnInit } from '@angular/core';
import { FormBuilder, ReactiveFormsModule } from '@angular/forms';

import { SaleDetail, SaleSummary } from '../../core/models/api.models';
import { SalesService } from '../../core/services/sales.service';
import { extractApiErrors } from '../../core/utils/api-error';
import { PaginationComponent } from '../../shared/pagination/pagination.component';
import { debounceTime, distinctUntilChanged } from 'rxjs';
@Component({
  selector: 'app-sales-page',
  imports: [CommonModule, ReactiveFormsModule, PaginationComponent, DatePipe, CurrencyPipe],
  templateUrl: './sales-page.component.html',
  styleUrl: './sales-page.component.scss',
})
export class SalesPageComponent implements OnInit {
  private readonly fb = inject(FormBuilder);
  private readonly salesService = inject(SalesService);

  protected readonly searchForm = this.fb.nonNullable.group({
    field: ['id'],
    value: [''],
  });



  protected sales: SaleSummary[] = [];
  protected selectedSale: SaleDetail | null = null;
  protected selectedSaleId: number | null = null;
  protected salesPageNumber = 1;
  protected salesPageSize = 3;
  protected salesTotalPages = 0;
  protected salesTotalCount = 0;
  protected detailPageNumber = 1;
  protected detailPageSize = 6;
  protected loadingSales = false;
  protected loadingDetail = false;
  protected errors: string[] = [];

  ngOnInit(): void {
    this.loadSales(1);

    this.searchForm.valueChanges
      .pipe(
        debounceTime(300),
        distinctUntilChanged((a, b) =>
          a.field === b.field && a.value === b.value
        )
      )
      
      .subscribe(() => {
        this.loadSales(1);
      });

      this.searchForm.get('field')?.valueChanges.subscribe(() => {
  this.searchForm.get('value')?.setValue('');
});
  }

  protected readonly filterOptions = [
    { value: 'id', label: 'Id Venta' },
    { value: 'customerName', label: 'Nombre' },
    { value: 'customerLastName', label: 'Apellido' },
    { value: 'shipCountry', label: 'País' },
    { value: 'shipCity', label: 'Ciudad' },
    { value: 'orderDate', label: 'Fecha' },
  ];

  private buildSearchParam(field: string, value: string): string {

    let clean = (value ?? '').toString().trim();

    if (clean === '') return '';

    // 🔥 ID (número)
    if (field === 'id') {
      const num = Number(clean);
      if (isNaN(num)) return '__INVALID__';
      return `${field}:${num}`;
    }

    // 🔥 FECHA (puedes ajustar formato según backend)
    if (field === 'orderDate') {
      return `${field}:${clean}`;
    }

    // 🔥 TEXTO
    clean = clean.toUpperCase();

    return `${field}:${clean}`;
  }

  loadSales(page = this.salesPageNumber): void {

    this.loadingSales = true;
    this.errors = [];
    this.salesPageNumber = page;

    const { field, value } = this.searchForm.getRawValue();

    const searchParam = this.buildSearchParam(field, value);

    // 🔴 inválido (ej: letras en ID)
    if (searchParam === '__INVALID__') {
      this.sales = [];
      this.loadingSales = false;
      return;
    }

    // 🔥 CASO ESPECIAL: buscar por ID exacto
    if (field === 'id' && searchParam) {

      const id = Number(value);

      this.salesService.getSaleDetail(id, 1, 100).subscribe({
        next: (sale) => {

          this.loadingSales = false;

          const summary: SaleSummary = {
            id: sale.id,
            customerId: sale.customerId,
            customerName: sale.customerName,
            customerLastName: sale.customerLastName,
            orderDate: sale.orderDate,
            shipAddress: sale.shipAddress,
            shipCity: sale.shipCity,
            shipCountry: sale.shipCountry,
            shipPostalCode: sale.shipPostalCode,
            totalAmount: sale.totalAmount,
            totalItems: sale.totalItems,
            totalProducts: sale.details?.items?.length ?? 0
          };

          this.sales = [summary];
          this.salesTotalPages = 1;
          this.salesTotalCount = 1;

          this.selectSale(sale.id, false);
        },
        error: (error) => {
          this.loadingSales = false;
          this.sales = [];
          this.selectedSale = null;
          this.selectedSaleId = null;
          this.errors = extractApiErrors(error);
        }
      });

      return;
    }

    // 🔥 CASO NORMAL (field:value)
    this.salesService.getSales(
      page,
      this.salesPageSize,
      searchParam
    ).subscribe({
      next: (response) => {

        this.loadingSales = false;

        this.sales = response.items;
        this.salesTotalPages = response.totalPages;
        this.salesTotalCount = response.totalCount;

        if (this.sales.length === 0) {
          this.selectedSale = null;
          this.selectedSaleId = null;
          return;
        }

        const nextSale = this.selectedSaleId
          ? this.sales.find(s => s.id === this.selectedSaleId) ?? this.sales[0]
          : this.sales[0];

        this.selectSale(nextSale.id, false);
      },
      error: (error) => {
        this.loadingSales = false;
        this.errors = extractApiErrors(error);
      }
    });
  }

  selectSale(saleId: number, resetPage = true): void {
    this.selectedSaleId = saleId;
    if (resetPage) {
      this.detailPageNumber = 1;
    }

    this.loadingDetail = true;
    this.salesService.getSaleDetail(saleId, this.detailPageNumber, this.detailPageSize).subscribe({
      next: (sale) => {
        this.loadingDetail = false;
        this.selectedSale = sale;
      },
      error: (error) => {
        this.loadingDetail = false;
        this.errors = extractApiErrors(error);
      },
    });
  }

  loadDetailPage(page: number): void {
    if (!this.selectedSaleId) {
      return;
    }

    this.detailPageNumber = page;
    this.selectSale(this.selectedSaleId, false);
  }

 get isDateField(): boolean {
  return this.searchForm.get('field')?.value === 'orderDate';
}

printInvoiceFromSale(): void {
  if (!this.selectedSale) return;

  // 🔥 Pon esto para espiar el detalle real en la consola de desarrollador:
  console.log('REVISANDO EL DETALLE:', this.selectedSale.details.items[0]);
  
  const data = {
    orderNumber: this.selectedSale.id,
    date: this.formatDate(this.selectedSale.orderDate),

    customer: {
      name: this.selectedSale.customerName,
      lastName: this.selectedSale.customerLastName
    },

    address: {
      shipAddress: this.selectedSale.shipAddress,
      shipCity: this.selectedSale.shipCity,
      shipCountry: this.selectedSale.shipCountry,
      shipPostalCode: this.selectedSale.shipPostalCode
    },

    details: this.selectedSale.details.items.map(d => ({
      productId: d.productId,
      productName: d.productName,
      unitPrice: d.unitPrice,
      quantity: d.quantity,
      iva: d.iva // 🔥 CAPTURAMOS EL IVA POR PRODUCTO DESDE EL HISTORIAL
    })),

    total: this.selectedSale.totalAmount
  };

  this.printInvoice(data);
}

private formatDate(date: string | Date): string {
  const d = new Date(date);

  const formattedDate = d.toLocaleDateString('es-EC');

  const formattedTime = d.toLocaleTimeString('es-EC', {
    hour: '2-digit',
    minute: '2-digit',
    hour12: false
  });

  return `${formattedDate} ${formattedTime}`;
}

printInvoice(data: any): void {
  const win = window.open('', '_blank', 'width=900,height=700');

  if (!win) return;

  const safe = (value: any) => (value ?? '').toString();

  // Acumuladores dinámicos para el bloque inferior
  let totalSubtotalBase = 0;
  let totalIvaAcumulado = 0;

  const tableRowsHtml = data.details.map((d: any) => {
    const price = Number(d.unitPrice) || 0;
    const qty = Number(d.quantity) || 0;
    const ivaPercent = Number(d.iva) || 0; // Porcentaje en decimal (ej: 0.12 o 0.15)

    const baseRowSubtotal = price * qty;
    const ivaRowValue = baseRowSubtotal * ivaPercent;
    const finalRowSubtotal = baseRowSubtotal + ivaRowValue;

    totalSubtotalBase += baseRowSubtotal;
    totalIvaAcumulado += ivaRowValue;

    return `
      <tr>
        <td>${safe(d.productId)}</td>
        <td>${safe(d.productName)}</td>
        <td class="right">$${price.toFixed(2)}</td>
        <td class="right">${(ivaPercent * 100).toFixed(0)}%</td> <td class="right">${qty}</td>
        <td class="right">$${finalRowSubtotal.toFixed(2)}</td>
      </tr>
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

    /* NUEVO CONTENEDOR DE TOTALES DESGLOSADOS */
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

    .footer {
      margin-top: 40px;
      text-align: center;
      font-size: 12px;
      color: #777;
    }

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
          <th class="right">Precio</th>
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
    win.onafterprint = () => win.close();
  };
  console.log(data)
}



}
