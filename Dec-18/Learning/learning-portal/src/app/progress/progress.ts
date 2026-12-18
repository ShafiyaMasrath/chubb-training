
import { Component } from '@angular/core';

@Component({
  selector: 'app-progress',
  standalone: true,
  imports: [],
  templateUrl: './progress.html'
})
export class Progress {

  completedCourses = 3;
  totalCourses = 6;

}
