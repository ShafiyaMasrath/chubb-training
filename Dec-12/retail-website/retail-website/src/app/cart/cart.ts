import { Component } from '@angular/core';
import { RouterLink } from '@angular/router';
import { CartService } from '../services/cart.service';

@Component({
  selector: 'app-cart',
  imports: [RouterLink],
  template: `
    <div class="box">
      <h2>Your Cart</h2>

      @if (cart.items.length === 0) {
        <p>Cart is empty. <a routerLink="/products">Go shopping</a></p>
      } @else {
        @for (item of cart.items; track item.product.id) {
          <div class="row">
            <span>{{ item.product.icon }} {{ item.product.name }}</span>
            <span>{{ item.qty }} × ₹{{ item.product.price }}</span>
            <button (click)="cart.remove(item.product.id)">Remove</button>
          </div>
        }
        <h3>Total: ₹{{ cart.total }}</h3>
        <a routerLink="/checkout" class="pay">Proceed to Payment</a>
      }
    </div>
  `,
  styles: `
    .box { background: white; margin: 20px auto; padding: 20px; max-width: 600px; border-radius: 6px; }
    .row { display: flex; justify-content: space-between; align-items: center; padding: 10px 0; border-bottom: 1px solid #eee; }
    button { background: #e74c3c; color: white; border: none; padding: 6px 12px; border-radius: 4px; cursor: pointer; }
    .pay { background: #ffd814; padding: 10px 20px; text-decoration: none; color: black; border-radius: 20px; }
  `,
})
export class Cart {
  constructor(public cart: CartService) {}
}
