import { Service } from '@angular/core';

@Service()
export class Employee {
  getEmployee(){
    return ['Rahul','Anjali','Vikram']
  }
}
