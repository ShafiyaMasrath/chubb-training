
import { Pipe, PipeTransform } from '@angular/core';

@Pipe({
  name: 'discount'
})
export class DiscountPipe implements PipeTransform {

  transform(price: number, discount: number = 10): number {

    const discountAmount = (price * discount) / 100;

    return price - discountAmount;
  }
}
