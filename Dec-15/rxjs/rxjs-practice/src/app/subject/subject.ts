import { Component, OnDestroy } from '@angular/core';
import { $locationShim } from '@angular/common/upgrade';
import { BehaviorSubject } from 'rxjs';

@Component({
  imports: [],
  selector: 'app-subject',
  styleUrl: './subject.css',
  templateUrl: './subject.html',
})
export class Subject { 

  startObservable() {

    let subject = new BehaviorSubject<number>(0);

    subject.subscribe(value => {
      console.log('Subscriber 1:', value);
    });

    subject.next(10);
    subject.next(20);

    subject.subscribe(value => {
      console.log('Subscriber 2:', value);
    });

    subject.next(30);
    subject.next(40);

    subject.complete();

  }

}