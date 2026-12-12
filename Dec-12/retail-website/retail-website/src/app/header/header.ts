import { Component } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { Router, RouterLink, RouterLinkActive } from '@angular/router';
import { CartService } from '../services/cart.service';

@Component({
  selector: 'app-header',
  imports: [RouterLink, RouterLinkActive, FormsModule],
  template: `
    <nav class="navbar">
      <a routerLink="/" class="logo">🛒 RetailShop</a>

      <a routerLink="/" routerLinkActive="active" [routerLinkActiveOptions]="{ exact: true }">Home</a>
      <a routerLink="/products" routerLinkActive="active">Products</a>
      <a routerLink="/about" routerLinkActive="active">About Us</a>
      <a routerLink="/contact" routerLinkActive="active">Contact Us</a>

      <input class="search" placeholder="Search Box" [(ngModel)]="searchText" (keyup.enter)="search()" />
      <button (click)="search()">Search</button>

      <a routerLink="/cart" class="cart">🛍️ Cart ({{ cart.count }})</a>
    </nav>
  `,
  styles: `
    .navbar { display: flex; align-items: center; gap: 20px; background: #232f3e; padding: 12px 24px; }
    .navbar a { color: white; text-decoration: none; font-weight: 600; }
    .navbar a.active { color: #febd69; }
    .logo { font-size: 20px; margin-right: 10px; }
    .search { margin-left: auto; padding: 8px; width: 240px; border-radius: 4px; border: none; }
    button { background: #febd69; border: none; padding: 8px 14px; border-radius: 4px; cursor: pointer; }
  `,
})
export class Header {
  searchText = '';

  constructor(private router: Router, public cart: CartService) {}

  search() {
    this.router.navigate(['/products'], { queryParams: { q: this.searchText } });
  }
}
