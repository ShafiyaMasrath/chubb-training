import { Component, signal } from '@angular/core';
import { RouterOutlet } from '@angular/router';
import { PostManagement } from './post-management/post-management';
import { Users } from './users/users';
import { UserSearch } from './user-search/user-search';

@Component({
  imports: [RouterOutlet, PostManagement, Users, UserSearch],
  selector: 'app-root',
  styleUrls: ['app.css'],
  templateUrl: './app.html',
})
export class App {

  protected readonly title = signal('http-demo');

  users = signal<any[]>([]);

  searchUser(id: number) {

    // Add your API call here to fetch the selected user.

  }
}