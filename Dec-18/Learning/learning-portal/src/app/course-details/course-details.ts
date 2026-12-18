
import { Component, OnInit } from '@angular/core';
import { ActivatedRoute, RouterLink } from '@angular/router';
import { courses } from '../course-data';

@Component({
  selector: 'app-course-details',
  standalone: true,
  imports: [RouterLink],
  templateUrl: './course-details.html'
})
export class CourseDetails implements OnInit {

  course: any;

  constructor(private route: ActivatedRoute) {}

  ngOnInit() {

    this.route.paramMap.subscribe(params => {

      const id = Number(params.get('id'));

      this.course = courses.find(c => c.id === id);

    });

  }

}
