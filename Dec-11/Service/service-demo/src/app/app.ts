import { Component, inject, signal } from '@angular/core';
import{Employee} from './employee';

@Component({
  imports: [],
  selector: 'app-root',
  styleUrl: './app.css',
  templateUrl: './app.html',
})
export class App {
  employeeService=inject(Employee); //new Employee dependency injection object
  employees=this.employeeService.getEmployee();
}
//Employee empolyeeService //refernce objectt
//Employee employeeService=new Employee() //tightly coupling
