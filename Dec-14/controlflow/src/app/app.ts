import { Component, signal } from '@angular/core';
import { RouterOutlet } from '@angular/router';
import { Student } from './student/student'; 
import { Products } from './products/products'; 
import { Week } from './week/week';
import { Cities } from './cities/cities'; 
@Component({
  imports: [RouterOutlet, Student, Products, Week, Cities],
  selector: 'app-root',
  styleUrl: './app.css',
  templateUrl: './app.html',
})
export class App {
  protected readonly title = signal('controlflow');
}
