import { Component, inject } from '@angular/core';
import { Router, RouterLink, RouterOutlet } from '@angular/router';
import { Auth } from './auth';
import { Login } from './login/login';
import { AccessDenied } from './access-denied/access-denied';
import { Admin } from './admin/admin';
import { Reports } from './reports/reports';
import { Payroll } from './payroll/payroll';
@Component({
  selector: 'app-root',
  imports: [RouterLink, RouterOutlet, Login, AccessDenied, Admin, Reports, Payroll],
  templateUrl: './app.html',
  styleUrl: './app.css'
})
export class App {

  auth = inject(Auth);
  router = inject(Router);

  logout() {

    this.auth.logout();

    this.router.navigate(['/login']);

  }

}