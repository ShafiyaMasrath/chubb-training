import { Component } from '@angular/core';

@Component({
  selector: 'app-policies',
  standalone: false,
  templateUrl: './policies.html',
  styleUrl: './policies.css'
})
export class Policies {
  policies = [
    { id: 1, name: 'Health Shield', premium: 5000 },
    { id: 2, name: 'Drive Secure', premium: 3200 },
    { id: 3, name: 'Life Guard', premium: 8000 }
  ];
}