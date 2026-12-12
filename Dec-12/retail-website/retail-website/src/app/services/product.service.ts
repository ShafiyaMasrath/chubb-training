import { Injectable } from '@angular/core';

export interface Product {
  id: number;
  name: string;
  price: number;
  category: string;
  icon: string;
}

@Injectable({ providedIn: 'root' })
export class ProductService {
  private products: Product[] = [
    { id: 1, name: 'Smartphone', price: 14999, category: 'Electronics', icon: '📱' },
    { id: 2, name: 'Laptop', price: 49999, category: 'Electronics', icon: '💻' },
    { id: 3, name: 'Headphones', price: 1999, category: 'Electronics', icon: '🎧' },
    { id: 4, name: 'T-Shirt', price: 499, category: 'Fashion', icon: '👕' },
    { id: 5, name: 'Sneakers', price: 2499, category: 'Fashion', icon: '👟' },
    { id: 6, name: 'Backpack', price: 1299, category: 'Fashion', icon: '🎒' },
    { id: 7, name: 'Coffee Mug', price: 299, category: 'Home', icon: '☕' },
    { id: 8, name: 'Table Lamp', price: 899, category: 'Home', icon: '💡' },
  ];

  getAll(): Product[] {
    return this.products;
  }

  search(text: string): Product[] {
    const t = text.toLowerCase();
    return this.products.filter(
      (p) => p.name.toLowerCase().includes(t) || p.category.toLowerCase().includes(t)
    );
  }
}
