
import { Component, inject } from '@angular/core';
import { Calc } from './calc';

@Component({
  selector: 'app-calculator',
  imports: [],
  templateUrl: './calculator.html',
  styleUrl: './calculator.css'
})
export class Calculator {

  calcService = inject(Calc);

  result: number = 0;

  add() {
    this.result = this.calcService.add(3, 4);
  }

  sub() {
    this.result = this.calcService.sub(3, 4);
  }

  mul() {
    this.result = this.calcService.mul(3, 4);
  }

  div() {
    this.result = this.calcService.div(3, 4);
  }

}
