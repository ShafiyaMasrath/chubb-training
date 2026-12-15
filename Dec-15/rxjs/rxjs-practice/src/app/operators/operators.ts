import { Component, ChangeDetectorRef } from '@angular/core';
import { of, map, filter, interval, take } from 'rxjs';
import { NgFor } from '@angular/common';

@Component({
  imports: [NgFor],
  selector: 'app-operators',
  styleUrl: './operators.css',
  templateUrl: './operators.html',
})
export class Operators {
 

  // Question 1: Square of five numbers
  question1() {

    

    of(1, 2, 3, 4, 5)
      .pipe(
        map(num => num * num)
      )
      .subscribe(value => {
        console.log(value);
      });

  }

  // Question 2: Salaries greater than 50000
  question2() {

   

    of(25000, 45000, 60000, 75000, 40000, 90000)
      .pipe(
        filter(salary => salary > 50000)
      )
      .subscribe(value => {
        console.log(value);
      });

  }

  // Question 3: Generate ten numbers
  question3() {

    

    interval(1000)
      .pipe(
        take(10)
      )
      .subscribe(value => {
        console.log(value);
      });

  }

  // Question 4: Multiples of 5
  question4() {

    

    interval(1000)
      .pipe(
        map(num => (num + 1) * 5),
        take(10)
      )
      .subscribe(value => {
        console.log(value);
      });

  }

  // Question 5: Even numbers and their squares
  question5() {

   

    interval(1000)
      .pipe(
        filter(num => num % 2 === 0),
        map(num => num * num),
        take(5)
      )
      .subscribe(value => {
        console.log(value);
      });

  }

}



