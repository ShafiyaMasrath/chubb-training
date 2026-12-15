import { Component } from '@angular/core';
import{interval, Subscription} from 'rxjs';  
@Component({
  imports: [],
  selector: 'app-countdown',
  styleUrl: './countdown.css',
  templateUrl: './countdown.html',
})
export class Countdown {
  seconds = 10;

  status = 'Ready to start';

  timerSubscription?: Subscription;

  startTimer() {

    if (this.timerSubscription || this.seconds === 0) {
      return;
    }

    this.status = 'Timer is running';

    this.timerSubscription = interval(1000).subscribe(() => {

      this.seconds--;

      if (this.seconds === 0) {

        this.stopTimer();

        this.status = 'Time is up!';

      }

    });

  }

  stopTimer() {

    this.timerSubscription?.unsubscribe();

    this.timerSubscription = undefined;

    if (this.seconds > 0) {
      this.status = 'Timer stopped';
    }

  }

  resetTimer() {

    this.stopTimer();

    this.seconds = 10;

    this.status = 'Ready to start';

  }

  get formattedTime() {

    const minutes = Math.floor(this.seconds / 60);

    const remainingSeconds = this.seconds % 60;

    return `${String(minutes).padStart(2, '0')}:${String(remainingSeconds).padStart(2, '0')}`;

  }

}
