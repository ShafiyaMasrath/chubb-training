import { Component } from '@angular/core';
import { FormsModule } from '@angular/forms';

@Component({
  selector: 'app-contact',
  imports: [FormsModule],
  template: `
    <div class="box">
      <h2>Contact Us</h2>
      <p>📍 12 Main Street, Hyderabad &nbsp; 📞 +91 98765 43210 &nbsp; ✉️ support&#64;retailshop.com</p>

      @if (submitted) {
        <p class="ok">✅ Thanks {{ form.name }}! We will contact you soon.</p>
      }

      <form #f="ngForm" (ngSubmit)="submit(f)">
        <label>Name</label>
        <input name="name" [(ngModel)]="form.name" required />

        <label>Email</label>
        <input name="email" type="email" [(ngModel)]="form.email" required email />

        <label>Message</label>
        <textarea name="message" rows="4" [(ngModel)]="form.message" required></textarea>

        <button type="submit" [disabled]="f.invalid">Submit</button>
      </form>
    </div>
  `,
  styles: `
    .box { background: white; margin: 20px auto; padding: 20px; max-width: 500px; border-radius: 6px; }
    label { display: block; margin-top: 12px; font-weight: 600; }
    input, textarea { width: 100%; padding: 8px; box-sizing: border-box; }
    button { margin-top: 16px; background: #ffd814; border: none; padding: 10px 20px; border-radius: 20px; cursor: pointer; }
    button:disabled { opacity: 0.5; cursor: not-allowed; }
    .ok { color: green; font-weight: bold; }
  `,
})
export class Contact {
  form = { name: '', email: '', message: '' };
  submitted = false;

  submit(f: any) {
    console.log('Contact form submitted:', this.form);
    this.submitted = true;
    f.resetForm();
  }
}
