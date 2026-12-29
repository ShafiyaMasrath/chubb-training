import {Component,OnInit,inject} from '@angular/core';
import {CurrencyPipe} from '@angular/common';
import {ActivatedRoute,RouterLink} from '@angular/router';
import {EmployeeService} from '../../services/employee.service';
import {Employee} from '../../models/employee';
@Component({selector:'app-employee-details',standalone:true,imports:[RouterLink,CurrencyPipe],templateUrl:'./employee-details.html',styleUrl:'./employee-details.css'})
export class EmployeeDetails implements OnInit{
 private service=inject(EmployeeService);private route=inject(ActivatedRoute);employee?:Employee;errorMessage='';
 ngOnInit():void{const id=Number(this.route.snapshot.paramMap.get('id'));this.service.getEmployee(id).subscribe({next:data=>this.employee=data,error:err=>{console.error(err);this.errorMessage='Employee not found or could not be loaded.';}});}
}
