import { Component, signal } from '@angular/core';
import { RouterOutlet } from '@angular/router';
import {Rxjs} from './rxjs/rxjs'; 
import { Countdown } from './countdown/countdown';
import { Operators } from './operators/operators'; 
import { Subject } from './subject/subject'; 
import { BehaviouralSubject } from './behavioural-subject/behavioural-subject';
@Component({
  imports: [RouterOutlet, Rxjs, Countdown, Operators, Subject, BehaviouralSubject],
  selector: 'app-root',
  styleUrl: './app.css',
  templateUrl: './app.html',
})
export class App {
  protected readonly title = signal('rxjs-practice');
}
