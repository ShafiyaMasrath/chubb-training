import { Routes } from '@angular/router';
import { EmployeeList } from './employees/employee-list/employee-list';
import { EmployeeAdd } from './employees/employee-add/employee-add';
import { EmployeeEdit } from './employees/employee-edit/employee-edit';
import { EmployeeDetails } from './employees/employee-details/employee-details';
export const routes: Routes = [
 {path:'',redirectTo:'employees',pathMatch:'full'},
 {path:'employees',component:EmployeeList},
 {path:'employees/add',component:EmployeeAdd},
 {path:'employees/edit/:id',component:EmployeeEdit},
 {path:'employees/:id',component:EmployeeDetails},
 {path:'**',redirectTo:'employees'}
];
