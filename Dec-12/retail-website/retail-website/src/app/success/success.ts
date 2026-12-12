import { Component } from '@angular/core';
import { RouterLink } from '@angular/router';

@Component({
  selector: 'app-success',
  imports: [RouterLink],
  template: `
    <div class="box">
      <h1>✅ ORDER PLACED SUCCESSFULLY</h1>
      <p>Thank you for shopping with us.</p>
      <a routerLink="/">Back to Home</a>
    </div>
  `,
  styles: `
    .box { background: white; margin: 40px auto; padding: 30px; max-width: 500px; text-align: center; border-radius: 6px; }
    h1 { color: green; font-size: 26px; }
  `,
})
export class Success {}
