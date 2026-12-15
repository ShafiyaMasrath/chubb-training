import { Component } from '@angular/core';
import { BehaviorSubject, Subscription } from 'rxjs';

@Component({
  imports: [],
  selector: 'app-behavioural-subject',
  styleUrl: './behavioural-subject.css',
  templateUrl: './behavioural-subject.html',
})
export class BehaviouralSubject {
  // BehaviorSubject with initial value 0
  cartCount = new BehaviorSubject<number>(0);

  count = 0;

  subscriber1 = false;
  subscriber2 = false;

  sub1: Subscription | undefined;
  sub2: Subscription | undefined;

  output: string[] = [];

  constructor() {
    // Display current cart count
    this.cartCount.subscribe(value => {
      this.count = value;
    });
  }

  addProduct() {
    this.cartCount.next(this.cartCount.value + 1);
  }

  removeProduct() {
    if (this.cartCount.value > 0) {
      this.cartCount.next(this.cartCount.value - 1);
    }
  }

  subscribe1() {

    if (!this.sub1 || this.sub1.closed) {

      this.sub1 = this.cartCount.subscribe(value => {
        this.output.unshift('Subscriber 1 received: ' + value);
      });

      this.subscriber1 = true;
    }
  }

  subscribe2() {

    if (!this.sub2 || this.sub2.closed) {

      this.sub2 = this.cartCount.subscribe(value => {
        this.output.unshift('Subscriber 2 received: ' + value);
      });

      this.subscriber2 = true;
    }
  }

  unsubscribe1() {
    this.sub1?.unsubscribe();
    this.subscriber1 = false;
    this.output.unshift('Subscriber 1 unsubscribed');
  }

  unsubscribe2() {
    this.sub2?.unsubscribe();
    this.subscriber2 = false;
    this.output.unshift('Subscriber 2 unsubscribed');
  }

  reset() {

    this.sub1?.unsubscribe();
    this.sub2?.unsubscribe();

    this.subscriber1 = false;
    this.subscriber2 = false;

    this.cartCount.next(0);
    this.output = ['Demo reset. Cart count: 0'];
  }
}
