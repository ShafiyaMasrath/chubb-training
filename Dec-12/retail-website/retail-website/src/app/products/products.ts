import { Component } from '@angular/core';
import { ActivatedRoute } from '@angular/router';
import { CartService } from '../services/cart.service';
import { Product, ProductService } from '../services/product.service';

@Component({
  selector: 'app-products',
  template: `
    <h2 class="title">
      {{ query ? 'Search results for "' + query + '"' : 'All Products' }}
    </h2>

    @if (products.length === 0) {
      <p class="title">No products found.</p>
    }

    @for (p of products; track p.id) {
      <div class="row">
        <div class="icon">{{ p.icon }}</div>
        <div class="info">
          <h3>{{ p.name }}</h3>
          <small>{{ p.category }}</small>
          <p class="price">₹{{ p.price }}</p>
          <button (click)="cart.add(p)">Add to Cart</button>
        </div>
      </div>
    }
  `,
  styles: `
    .title { margin: 20px; }
    .row { display: flex; gap: 20px; background: white; margin: 10px 20px; padding: 16px; border-radius: 6px; box-shadow: 0 1px 4px #ccc; }
    .icon { font-size: 60px; }
    .price { font-size: 20px; font-weight: bold; margin: 6px 0; }
    button { background: #ffd814; border: none; padding: 8px 14px; border-radius: 20px; cursor: pointer; }
  `,
})
export class Products {
  products: Product[] = [];
  query = '';

  constructor(route: ActivatedRoute, productService: ProductService, public cart: CartService) {
    route.queryParams.subscribe((params) => {
      this.query = params['q'] || '';
      this.products = this.query ? productService.search(this.query) : productService.getAll();
    });
  }
}
