import { Component } from '@angular/core';
import { RouterLink } from '@angular/router';
import { CartService } from '../services/cart.service';
import { Product, ProductService } from '../services/product.service';

@Component({
  selector: 'app-home',
  imports: [RouterLink],
  template: `
    <div class="banner">
      <h1>Big Sale is Live! 🎉</h1>
      <p>Up to 50% off on Electronics, Fashion and Home</p>
      <a routerLink="/products">Shop Now</a>
    </div>

    <h2 class="title">Top Deals</h2>
    <div class="grid">
      @for (p of deals; track p.id) {
        <div class="card">
          <div class="icon">{{ p.icon }}</div>
          <h3>{{ p.name }}</h3>
          <p>₹{{ p.price }}</p>
          <button (click)="cart.add(p)">Add to Cart</button>
        </div>
      }
    </div>
  `,
  styles: `
    .banner { background: linear-gradient(90deg, #131921, #37475a); color: white; text-align: center; padding: 50px 20px; }
    .banner a { background: #febd69; color: black; padding: 10px 20px; text-decoration: none; border-radius: 4px; }
    .title { margin: 20px; }
    .grid { display: grid; grid-template-columns: repeat(auto-fill, minmax(200px, 1fr)); gap: 16px; padding: 0 20px 20px; }
    .card { background: white; padding: 16px; text-align: center; border-radius: 6px; box-shadow: 0 1px 4px #ccc; }
    .icon { font-size: 50px; }
    button { background: #ffd814; border: none; padding: 8px 14px; border-radius: 20px; cursor: pointer; }
  `,
})
export class Home {
  deals: Product[];

  constructor(productService: ProductService, public cart: CartService) {
    this.deals = productService.getAll().slice(0, 4);
  }
}
