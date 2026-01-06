import { Component, OnInit } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { Employee } from '../models/employee';
import { EmployeeService } from '../employee.service';
import { ActivatedRoute, Router } from '@angular/router';
import { CommonModule } from '@angular/common';
import { HttpErrorResponse } from '@angular/common/http';

@Component({
  selector: 'app-employee-form',
  standalone: true,
  imports: [FormsModule, CommonModule],
  templateUrl: './employee-form.component.html',
  styleUrl: './employee-form.component.css'
})
export class EmployeeFormComponent implements OnInit {
  employee: Employee = {
    id: 0,
    firstName: '',
    lastName: '',
    phone: '',
    email: '',
    position: ''
  }

  isEditing: boolean = false;
  errorMsg: string = "";

  constructor(
    private employeeService: EmployeeService, 
    private router: Router,
    private route: ActivatedRoute
    ){}

  ngOnInit(): void {
    this.route.paramMap.subscribe((result) => {
      const id = result.get('id');
      if(id){ // editing
        this.isEditing = true;
        console.log("editing");
        this.employeeService.getEmployeeById(Number(id)).subscribe({
          next: (result) => this.employee = result,
          error: (err: HttpErrorResponse) => console.error("Error during loading", err)
        });
      } else{ // creating new
        console.log("creating new");
      }
    });
  }

  onSubmit(): void{
    if(this.isEditing){ // editing
      console.log(this.employee);
    this.employeeService.editEmployee(this.employee)
    .subscribe({
      next: (response) =>{
        this.router.navigate(['/']);
      },
      error: (err: HttpErrorResponse) =>{
        console.error(err);
        this.errorMsg = `Error during updating: ${err.status}`;
      }
    });
    } else{ // creating new
      console.log(this.employee);
    this.employeeService.createEmployee(this.employee)
    .subscribe({
      next: (response) =>{
        this.router.navigate(['/']);
      },
      error: (err) =>{
        console.error(err);
        this.errorMsg = `Error during creating: ${err.status}`;
      }
    });
    }
    
  }

}
