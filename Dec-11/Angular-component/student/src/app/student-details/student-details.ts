
import { Component, Input, Output, EventEmitter } from '@angular/core';

@Component({
  selector: 'app-student',
  standalone: true,
  templateUrl: './student-details.html',
  styleUrl: './student-details.css'
})
export class Student {

  @Input() maths = 0;
  @Input() science = 0;
  @Input() english = 0;

  @Output() marksChanged = new EventEmitter<any>();

  increase(subject: string) {
    if (subject === 'maths' && this.maths < 100) {
      this.maths++;
    }
    else if (subject === 'science' && this.science < 100) {
      this.science++;
    }
    else if (subject === 'english' && this.english < 100) {
      this.english++;
    }

    this.sendMarks();
  }

  decrease(subject: string) {
    if (subject === 'maths' && this.maths > 0) {
      this.maths--;
    }
    else if (subject === 'science' && this.science > 0) {
      this.science--;
    }
    else if (subject === 'english' && this.english > 0) {
      this.english--;
    }

    this.sendMarks();
  }

  resetMarks() {
    this.maths = 75;
    this.science = 80;
    this.english = 85;

    this.sendMarks();
  }

  sendMarks() {
    this.marksChanged.emit({
      maths: this.maths,
      science: this.science,
      english: this.english
    });
  }
}
