import { Component, signal } from '@angular/core';
import { PolicyDetails } from './policy-details/policy-details';  
import { Policies } from './policies/policies'; 
import { Home} from './home/home';
import { PageNotFound } from './page-not-found/page-not-found';
import { About } from './about/about';
@Component({
  selector: 'app-root',
  standalone: false,
  styleUrl: './app.css',
  templateUrl: './app.html',
})
export class App {
  protected readonly title = signal('insurance-app');
}
