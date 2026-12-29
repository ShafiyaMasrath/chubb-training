import {Component,inject} from '@angular/core';
import {FormBuilder,ReactiveFormsModule,Validators} from '@angular/forms';
import {Router,RouterLink} from '@angular/router';
import {EmployeeService} from '../../services/employee.service';
@Component({selector:'app-employee-add',standalone:true,imports:[ReactiveFormsModule,RouterLink],templateUrl:'./employee-add.html',styleUrl:'./employee-add.css'})
export class EmployeeAdd{
 private fb=inject(FormBuilder);private service=inject(EmployeeService);private router=inject(Router);errorMessage='';
 employeeForm=this.fb.nonNullable.group({name:['',[Validators.required,Validators.maxLength(100)]],email:['',[Validators.required,Validators.email]],department:['',Validators.required],salary:[0,[Validators.required,Validators.min(0)]]});
 submit():void{if(this.employeeForm.invalid){this.employeeForm.markAllAsTouched();return;}this.service.addEmployee(this.employeeForm.getRawValue()).subscribe({next:()=>this.router.navigate(['/employees']),error:err=>{console.error(err);this.errorMessage='Unable to save employee.';}});}
}
