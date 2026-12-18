
import { Component, inject } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { Router } from '@angular/router';
import { Auth } from '../auth';

@Component({
  selector: 'app-login',
  standalone: true,
  imports: [FormsModule],
  templateUrl: './login.html'
})
export class Login {

  username = '';
  password = '';
  error = '';

  auth = inject(Auth);
  router = inject(Router);

  login() {

    const result = this.auth.login(
      this.username,
      this.password
    );

    if (result) {

      this.router.navigate(['/dashboard']);

    } else {

      this.error = 'Invalid username or password';

    }

  }

}
