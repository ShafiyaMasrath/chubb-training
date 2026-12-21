import { Service } from '@angular/core';

@Service()
export class Library {

  private bookCount: number = 50;

  // Get the available books
  getAvailableBooks(): number {
    return this.bookCount;
  }

  // Add books
  addBooks(quantity: number): void {
    if (quantity <= 0) {
      throw new Error('Invalid quantity');
    }

    this.bookCount += quantity;
  }

  // Borrow books
  borrowBooks(quantity: number): void {
    if (quantity <= 0) {
      throw new Error('Invalid quantity');
    }

    if (quantity > this.bookCount) {
      throw new Error('Not enough books available');
    }

    this.bookCount -= quantity;
  }

  // Return books
  returnBooks(quantity: number): void {
    if (quantity <= 0) {
      throw new Error('Invalid quantity');
    }

    this.bookCount += quantity;
  }

  // Check availability
  isAvailable(quantity: number): boolean {
    return quantity > 0 && quantity <= this.bookCount;
  }
}


