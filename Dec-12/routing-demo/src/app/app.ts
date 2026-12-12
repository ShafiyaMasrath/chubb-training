import { Component } from '@angular/core';
import { RouterLink, RouterOutlet } from '@angular/router';
import{Products} from './product/product';
import { ProductDetails } from './product-details/product-details';

@Component({
  selector: 'app-root',
  imports: [RouterLink, RouterOutlet, Products, ProductDetails],
  templateUrl: './app.html',
  styleUrl: './app.css'
})
export class App {

}