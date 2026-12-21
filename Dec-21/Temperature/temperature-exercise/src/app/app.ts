import { Component, signal } from '@angular/core';
import { RouterOutlet } from '@angular/router';
import { Tmeperature } from './tmeperature/tmeperature';
@Component({
  imports: [RouterOutlet, Tmeperature],
  selector: 'app-root',
  styleUrl: './app.css',
  templateUrl: './app.html',
})
export class App {
  protected readonly title = signal('temperature-exercise');
}
