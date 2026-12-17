import { Component, OnInit } from '@angular/core';
import { ActivatedRoute } from '@angular/router';

@Component({
  selector: 'app-policy-details',
  standalone: false,
  templateUrl: './policy-details.html',
  styleUrl: './policy-details.css'
})
export class PolicyDetails implements OnInit {
  policies = [
    { id: 1, name: 'Health Shield', premium: 5000, details: 'Covers hospital expenses.' },
    { id: 2, name: 'Drive Secure', premium: 3200, details: 'Covers car damage and theft.' },
    { id: 3, name: 'Life Guard', premium: 8000, details: 'Protects your family financially.' }
  ];
  policy: any;

  constructor(private route: ActivatedRoute) {}

  ngOnInit() {
    const id = Number(this.route.snapshot.paramMap.get('id'));
    this.policy = this.policies.find(p => p.id === id);
  }
}