import { Routes } from '@angular/router';

import { adminGuard } from './core/guards/admin.guard';
import { authGuard } from './core/guards/auth.guard';
import { AppShellComponent } from './layout/app-shell.component';
import { CreateSalePageComponent } from './pages/Sales/create-sale-page.component';
import { CustomersPageComponent } from './pages/Customer/customers-page.component';
import { LoginPageComponent } from './pages/Login/login-page.component';
import { LogsPageComponent } from './pages/Logs/logs-page.component';
import { ProductsPageComponent } from './pages/Product/products-page.component';
import { RegisterPageComponent } from './pages/Register/register-page.component';
import { SalesPageComponent } from './pages/View Sales/sales-page.component';
import { UsersPageComponent } from './pages/User/users-page.component';

export const routes: Routes = [
  { path: '', pathMatch: 'full', redirectTo: 'login' },
  { path: 'login', component: LoginPageComponent },
  { path: 'register', component: RegisterPageComponent },
  {
    path: 'app',
    component: AppShellComponent,
    canActivate: [authGuard],
    children: [
      { path: '', pathMatch: 'full', redirectTo: 'sales' },
      { path: 'sales', component: SalesPageComponent },
      { path: 'create-sale', component: CreateSalePageComponent },
      { path: 'customers', component: CustomersPageComponent },
      { path: 'products', component: ProductsPageComponent },
      { path: 'users', component: UsersPageComponent, canActivate: [adminGuard] },
      { path: 'logs', component: LogsPageComponent, canActivate: [adminGuard] },
    ],
  },
  { path: '**', redirectTo: 'login' },
];
