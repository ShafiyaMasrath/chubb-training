import { Routes } from '@angular/router';
import { Home } from './home/home';
import { Products } from './products/products';
import { About } from './about/about';
import { Contact } from './contact/contact';
import { Cart } from './cart/cart';
import { Checkout } from './checkout/checkout';
import { Success } from './success/success';

export const routes: Routes = [
  { path: '', component: Home },
  { path: 'products', component: Products },
  { path: 'about', component: About },
  { path: 'contact', component: Contact },
  { path: 'cart', component: Cart },
  { path: 'checkout', component: Checkout },
  { path: 'success', component: Success },
  { path: '**', redirectTo: '' },
];
