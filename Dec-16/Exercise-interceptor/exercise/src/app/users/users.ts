
import { Component, inject } from '@angular/core';
import { HttpClient } from '@angular/common/http';

@Component({
  selector: 'app-users',
  template: `
    <button (click)="getUsers()">Get Users</button>

    <button (click)="getSingleUser()">Get Single User</button>

    <button (click)="createUser()">Create User</button>
  `
})
export class Users {

  http = inject(HttpClient);

  // 1. GET all users
  getUsers() {
    this.http.get('https://jsonplaceholder.typicode.com/users')
      .subscribe();
  }

  // 2. GET a single user
  getSingleUser() {
    this.http.get('https://jsonplaceholder.typicode.com/users/1')
      .subscribe();
  }

  // 3. POST a new user
  createUser() {
    this.http.post('https://jsonplaceholder.typicode.com/users', {
      name: 'Rahul',
      email: 'rahul@gmail.com'
    }).subscribe();
  }
}
