import { Component } from '@angular/core';
import { RouterLink, RouterOutlet } from '@angular/router';

@Component({
  selector: 'app-root',
  imports: [RouterLink, RouterOutlet],
  template: `
    <header class="topbar">
      <a class="brand" routerLink="/products">Product Catalog</a>
      <nav><a routerLink="/products">Products</a><a routerLink="/products/new">Add Product</a></nav>
    </header>
    <main class="container"><router-outlet /></main>
  `
})
export class App {}
