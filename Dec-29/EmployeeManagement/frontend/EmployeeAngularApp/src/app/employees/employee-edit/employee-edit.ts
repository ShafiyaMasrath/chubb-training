import {Component,OnInit,inject} from '@angular/core';
import {FormBuilder,ReactiveFormsModule,Validators} from '@angular/forms';
import {ActivatedRoute,Router,RouterLink} from '@angular/router';
import {EmployeeService} from '../../services/employee.service';
import {Employee} from '../../models/employee';
@Component({selector:'app-employee-edit',standalone:true,imports:[ReactiveFormsModule,RouterLink],templateUrl:'./employee-edit.html',styleUrl:'./employee-edit.css'})
export class EmployeeEdit implements OnInit{
 private fb=inject(FormBuilder);private service=inject(EmployeeService);private route=inject(ActivatedRoute);private router=inject(Router);
 id=Number(this.route.snapshot.paramMap.get('id'));errorMessage='';
 employeeForm=this.fb.nonNullable.group({name:['',Validators.required],email:['',[Validators.required,Validators.email]],department:['',Validators.required],salary:[0,[Validators.required,Validators.min(0)] ]});
 ngOnInit():void{this.service.getEmployee(this.id).subscribe({next:e=>this.employeeForm.patchValue(e),error:err=>{console.error(err);this.errorMessage='Unable to load employee.';}});}
 submit():void{if(this.employeeForm.invalid){this.employeeForm.markAllAsTouched();return;}const employee:Employee={id:this.id,...this.employeeForm.getRawValue()};this.service.updateEmployee(this.id,employee).subscribe({next:()=>this.router.navigate(['/employees']),error:err=>{console.error(err);this.errorMessage='Unable to update employee.';}});}
}
