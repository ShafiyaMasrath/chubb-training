
import { Component, OnInit } from '@angular/core';
import { ActivatedRoute, RouterLink } from '@angular/router';
import { courses } from '../course-data';

@Component({
  selector: 'app-courses',
  standalone: true,
  imports: [RouterLink],
  templateUrl: './courses.html'
})
export class Courses implements OnInit {

  allCourses = courses;

  selectedCategory = 'All';

  constructor(private route: ActivatedRoute) {}

  ngOnInit() {

    this.route.queryParamMap.subscribe(params => {

      this.selectedCategory =
        params.get('category') || 'All';

    });

  }

  get filteredCourses() {

    if (this.selectedCategory === 'All') {
      return this.allCourses;
    }

    return this.allCourses.filter(course =>
      course.category === this.selectedCategory
    );

  }

}
