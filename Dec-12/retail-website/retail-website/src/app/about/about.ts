import { Component } from '@angular/core';

@Component({
  selector: 'app-about',
  template: `
    <div class="box">
      <h2>About Us</h2>
      <p>
        RetailShop is a simple online store started in 2026. We sell electronics, fashion and home
        products at great prices with fast delivery.
      </p>
      <h3>Our Mission</h3>
      <p>Make online shopping easy and affordable for everyone.</p>
      <h3>Our Team</h3>
      <p>A team of 50+ people across engineering, support and logistics.</p>
    </div>
  `,
  styles: `.box { background: white; margin: 20px; padding: 20px; border-radius: 6px; }`,
})
export class About {}
