import { Component, signal, OnDestroy } from '@angular/core';
import { of, from, Subscription, timer, map, filter, interval, take, Subject } from 'rxjs';
import { NgFor } from '@angular/common';
@Component({
  selector: 'app-rxjs',
  imports: [],
  templateUrl: './rxjs.html',
  styleUrl: './rxjs.css'
})
export class Rxjs  {

          startObservable() {

    let subject = new Subject<number>();

    subject.subscribe(value => {
      console.log('Subscriber 1:', value);
    });

    subject.subscribe(value => {
      console.log('Subscriber 2:', value);
    });

    subject.next(10);
    subject.next(20);
    subject.next(30);

    subject.complete();

  }

}