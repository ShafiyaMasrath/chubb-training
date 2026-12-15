import { Component } from '@angular/core';
import { BehaviorSubject, Subscription } from 'rxjs';
@Component({
  imports: [],
  selector: 'app-score',
  styleUrl: './score.css',
  templateUrl: './score.html',
})
export class Score {
  // Create BehaviorSubject with initial score 0
  score = new BehaviorSubject<number>(0);

  currentScore = 0;

  sub1: Subscription | undefined;
  sub2: Subscription | undefined;

  subscriber1 = false;
  subscriber2 = false;

  // Add runs
  addRuns(runs: number) {
    this.score.next(this.score.value + runs);
  }

  // Reset score
  resetScore() {
    this.score.next(0);
  }

  // First subscriber
  subscribe1() {

    if (!this.sub1 || this.sub1.closed) {

      this.sub1 = this.score.subscribe(value => {
        this.currentScore = value;
      });

      this.subscriber1 = true;
    }
  }

  // Second subscriber
  subscribe2() {

    if (!this.sub2 || this.sub2.closed) {

      this.sub2 = this.score.subscribe(value => {
        this.currentScore2 = value;
      });

      this.subscriber2 = true;
    }
  }

  currentScore2 = 0;

  // Unsubscribe first subscriber
  unsubscribe1() {
    this.sub1?.unsubscribe();
    this.subscriber1 = false;
  }

  // Unsubscribe second subscriber
  unsubscribe2() {
    this.sub2?.unsubscribe();
    this.subscriber2 = false;
  }

}
