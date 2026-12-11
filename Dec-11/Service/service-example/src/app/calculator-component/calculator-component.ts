
import { Component, inject } from '@angular/core';
import { CalculatorService } from '../calculator';

@Component({
  selector: 'app-calculator-component',
  imports: [],
  templateUrl: './calculator-component.html',
  styleUrl: './calculator-component.css'
})
export class CalculatorComponent {

  calc = inject(CalculatorService);

  addition = 0;
  subtraction = 0;
  multiplication = 0;
  division = 0;

  add() {
    this.addition = this.calc.add(5, 3);
  }

  subtract() {
    this.subtraction = this.calc.subtract(5, 3);
  }

  multiply() {
    this.multiplication = this.calc.multiply(5, 3);
  }

  divide() {
    this.division = this.calc.divide(5, 3);
  }
}
