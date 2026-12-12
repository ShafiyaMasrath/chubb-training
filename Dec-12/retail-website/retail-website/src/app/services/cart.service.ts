import { Injectable } from '@angular/core';
import { Product } from './product.service';

export interface CartItem {
  product: Product;
  qty: number;
}

@Injectable({ providedIn: 'root' })
export class CartService {
  items: CartItem[] = [];

  add(product: Product) {
    const found = this.items.find((i) => i.product.id === product.id);
    if (found) found.qty++;
    else this.items.push({ product, qty: 1 });
  }

  remove(id: number) {
    this.items = this.items.filter((i) => i.product.id !== id);
  }

  clear() {
    this.items = [];
  }

  get count(): number {
    return this.items.reduce((sum, i) => sum + i.qty, 0);
  }

  get total(): number {
    return this.items.reduce((sum, i) => sum + i.qty * i.product.price, 0);
  }
}
