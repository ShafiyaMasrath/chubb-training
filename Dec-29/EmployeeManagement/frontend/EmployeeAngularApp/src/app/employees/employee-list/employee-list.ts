import { Component, OnInit, inject } from '@angular/core';
import { RouterLink } from '@angular/router';
import { CurrencyPipe } from '@angular/common';
import { EmployeeService } from '../../services/employee.service';
import { Employee } from '../../models/employee';
@Component({selector:'app-employee-list',standalone:true,imports:[RouterLink,CurrencyPipe],templateUrl:'./employee-list.html',styleUrl:'./employee-list.css'})
export class EmployeeList implements OnInit {
 private service=inject(EmployeeService); employees:Employee[]=[]; errorMessage=''; loading=true;
 ngOnInit():void{this.loadEmployees();}
 loadEmployees():void{this.loading=true;this.service.getEmployees().subscribe({next:data=>{this.employees=data;this.loading=false;},error:err=>{console.error(err);this.errorMessage='Unable to load employees. Check that the API is running.';this.loading=false;}});}
 deleteEmployee(id:number):void{if(!confirm('Are you sure you want to delete this employee?'))return;this.service.deleteEmployee(id).subscribe({next:()=>this.loadEmployees(),error:err=>{console.error(err);this.errorMessage='Could not delete employee.';}});}
}
