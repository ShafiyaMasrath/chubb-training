import { Component, inject } from '@angular/core';
import { Discount } from '../discount';

@Component({
  selector: 'app-product',
  imports: [],
  templateUrl: './product.html',
  styleUrl: './product.css'
})
export class Product {

  productPrice = 2000;
  finalPrice: number | null = null;

  discountService = inject(Discount);

  calculateFinalPrice() {

    const discount = this.discountService.getDiscountPercentage();

    this.finalPrice =
      this.productPrice - (this.productPrice * discount / 100);

  }

}