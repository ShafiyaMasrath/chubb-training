
import { Component } from '@angular/core';
import { Student } from './student-details/student-details';

@Component({
  selector: 'app-root',
  imports: [Student],
  templateUrl: './app.html',
  styleUrl: './app.css'
})
export class App {

  studentName = 'Arjun Kumar';

  maths = 75;
  science = 80;
  english = 85;

  get totalMarks() {
    return this.maths + this.science + this.english;
  }

  get percentage() {
    return (this.totalMarks / 300) * 100;
  }

  get result() {
    return this.percentage >= 40 ? 'PASS' : 'FAIL';
  }

  updateMarks(marks: any) {
    this.maths = marks.maths;
    this.science = marks.science;
    this.english = marks.english;
  }
}
