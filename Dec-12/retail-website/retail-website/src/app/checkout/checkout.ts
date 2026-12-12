import { Component } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { Router } from '@angular/router';
import { CartService } from '../services/cart.service';

@Component({
  selector: 'app-checkout',
  imports: [FormsModule],
  template: `
    <div class="box">
      <h2>Payment (Mock)</h2>
      <p>Amount to pay: <b>₹{{ cart.total }}</b></p>

      <form #f="ngForm" (ngSubmit)="pay()">
        <label>Name on Card</label>
        <input name="name" ngModel required />

        <label>Card Number</label>
        <input name="card" ngModel required minlength="16" maxlength="16" placeholder="16 digits" />

        <label>Expiry</label>
        <input name="expiry" ngModel required placeholder="MM/YY" />

        <button type="submit" [disabled]="f.invalid || cart.items.length === 0">Pay Now</button>
      </form>
    </div>
  `,
  styles: `
    .box { background: white; margin: 20px auto; padding: 20px; max-width: 400px; border-radius: 6px; }
    label { display: block; margin-top: 12px; font-weight: 600; }
    input { width: 100%; padding: 8px; box-sizing: border-box; }
    button { margin-top: 16px; background: #ffd814; border: none; padding: 10px 20px; border-radius: 20px; cursor: pointer; }
    button:disabled { opacity: 0.5; cursor: not-allowed; }
  `,
})
export class Checkout {
  constructor(public cart: CartService, private router: Router) {}

  pay() {
    // Mock payment: no real payment happens
    this.cart.clear();
    this.router.navigate(['/success']);
  }
}
