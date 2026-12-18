import { Component, inject } from '@angular/core';
import { Router, RouterLink, RouterOutlet } from '@angular/router';
import { Auth } from './auth';
import { Reports } from './reports/reports';
import { Login } from './login/login';

@Component({
  selector: 'app-root',
  imports: [RouterLink, RouterOutlet, Reports, Login],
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