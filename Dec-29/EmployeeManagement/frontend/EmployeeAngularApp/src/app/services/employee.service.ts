import { Injectable, inject } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';
import { Employee } from '../models/employee';
@Injectable({providedIn:'root'})
export class EmployeeService {
 private http=inject(HttpClient);
 private apiUrl='http://localhost:5288/api/Employees';
 getEmployees():Observable<Employee[]>{return this.http.get<Employee[]>(this.apiUrl);}
 getEmployee(id:number):Observable<Employee>{return this.http.get<Employee>(`${this.apiUrl}/${id}`);}
 addEmployee(employee:Omit<Employee,'id'>):Observable<Employee>{return this.http.post<Employee>(this.apiUrl,employee);}
 updateEmployee(id:number,employee:Employee):Observable<void>{return this.http.put<void>(`${this.apiUrl}/${id}`,employee);}
 deleteEmployee(id:number):Observable<void>{return this.http.delete<void>(`${this.apiUrl}/${id}`);}
}
