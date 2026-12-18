
import { Injectable, signal } from '@angular/core';

@Injectable({
  providedIn: 'root'
})
export class Auth {

  isLoggedIn = signal(false);

  login(username: string, password: string) {

    if (username === 'emilys' && password === '123456') {

      this.isLoggedIn.set(true);
      return true;

    }

    return false;
  }

  logout() {
    this.isLoggedIn.set(false);
  }

}
