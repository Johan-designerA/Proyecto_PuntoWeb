export interface PagedResult<T> {
  items: T[];
  pageNumber: number;
  pageSize: number;
  totalCount: number;
  totalPages: number;
}

export interface LoginRequest {
  email: string;
  password: string;
}

export interface RegisterRequest {
  email: string;
  password: string;
  firstName: string;
  lastName: string;
}

export interface TokenResponse {
  accessToken: string;
}

export interface AppUser {
  id: string;
  email: string;
  firstName: string;
  lastName: string;
  fotoPerfil?: string | null;
  role: 'Empleado' | 'Administrador' | 'Cliente' | 'Employee' | 'Administrator';
  emailConfirmed: boolean;
}

export interface CreateUserRequest {
  email: string;
  password: string;
  firstName: string;
  lastName: string;
  fotoPerfil?: string | null;
  role: 'Empleado' | 'Administrador' | 'Cliente';
  emailConfirmed: boolean;
}

export interface UpdateUserRequest {
  email: string;
  password?: string | null;
  firstName: string;
  lastName: string;
  fotoPerfil?: string | null;
  role: 'Empleado' | 'Administrador' | 'Cliente';
  emailConfirmed: boolean;
}

export interface UpdateProfilePhotoRequest {
  fotoPerfil?: string | null;
}

export interface Customer {
  id: string;
  name: string;
  lastName: string; // 👈 NUEVO
  currentBalance: number;
  estado: boolean;
}

export interface SaveCustomerRequest {
  id: string;
  name: string;
  lastName: string; // 👈 NUEVO
  currentBalance: number;
  estado: boolean;
}

export interface Product {
  id: number;
  name: string;
  unitsInStock: number;
  unitPrice: number;
  estado: boolean;
  iva?: number;
  imagen?: string | null;
}

export interface SaveProductRequest {
  name: string;
  unitsInStock: number;
  unitPrice: number;
  estado?: boolean;
  iva?: number;
  imagen?: string | null;
}

export interface DomainLog {
  id: number;
  createdDate: string;
  information: string;
  userName: string;
  lugar?: string | null;
  clase?: string | null;
  linea: number;
  hora: string;
  accion?: string | null;
  error?: string | null;
  usuario?: string | null;
  evento?: string | null;
}

export interface SaleSummary {
  id: number;
  customerId: string;
  customerName: string;
  customerLastName: string; 
  orderDate: string;
  shipAddress: string;
  shipCity: string;
  shipCountry: string;
  shipPostalCode: string;
  totalAmount: number;
  totalItems: number;
  totalProducts: number;
}

export interface SaleDetailLine {
  productId: number;
  productName: string;
  unitPrice: number;
  iva: number;
  quantity: number;
  lineTotal: number;
}

export interface SaleDetail {
  id: number;
  customerId: string;
  customerName: string;
  customerLastName: string;
  orderDate: string;
  shipAddress: string;
  shipCity: string;
  shipCountry: string;
  shipPostalCode: string;
  totalAmount: number;
  totalItems: number;
  details: PagedResult<SaleDetailLine>;
}

export interface CreateOrderDetailRequest {
  productId: number;
  unitPrice: number;
  quantity: number;
}

export interface CreateOrderRequest {
  customerId: string;
  shipAddress: string;
  shipCity: string;
  shipCountry: string;
  shipPostalCode: string;
  orderDetails: CreateOrderDetailRequest[];
}


export interface CreateOrderRequestPostgresql {
  subtotal: number;
  totaldeliva: number;
  totalventa: number;
  usuario: string;
}

export interface ProblemDetails {
  title?: string;
  detail?: string;
  errors?: Record<string, string[]> | Array<{ propertyName?: string; message?: string }>;
  code?: string;
  message?: string;
  attemptNumber?: number;
}
