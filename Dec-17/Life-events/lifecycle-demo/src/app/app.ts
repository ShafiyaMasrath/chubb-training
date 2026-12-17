import { Component } from '@angular/core';
import { MaskPipe } from './mask-pipe';
import { DiscountPipe } from './discount-pipe';
import {
  UpperCasePipe,
  LowerCasePipe,
  TitleCasePipe,
  CurrencyPipe,
  DatePipe,
  DecimalPipe,
  PercentPipe,
  JsonPipe,
  SlicePipe
} from '@angular/common';
import { GradePipe } from './grade-pipe';
import { FileSizePipe } from './file-size-pipe';
import { Card } from './card/card'; 

@Component({
  selector: 'app-root',
  imports: [
    UpperCasePipe,
    LowerCasePipe,
    TitleCasePipe,
    CurrencyPipe,
    DatePipe,
    DecimalPipe,
    PercentPipe,
    JsonPipe,
    SlicePipe,
    MaskPipe,
    GradePipe,
    FileSizePipe,
    DiscountPipe,
    Card  
  ],
  templateUrl: './app.html',
  styleUrl: './app.css'
})
export class App {

  policyNumber = '1234567890';
  accountNumber='98765432198';
  mobileNumber = '9876543210';
  grade=85;
  price=1000;
  discount=10;
}