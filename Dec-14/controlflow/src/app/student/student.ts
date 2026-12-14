import { Component } from '@angular/core';

@Component({
  imports: [],
  selector: 'app-student',
  styleUrl: './student.css',
  templateUrl: './student.html',
})
export class Student {
  students=[
    {name:'Rahul',marks:85},
    {name:'Anjali',marks:92},
    {name:'Vikram',marks:78},
    {name:'Sneha',marks:88}
  ];
}
