import { Component } from '@angular/core';
import { FormsModule } from '@angular/forms';

@Component({
  imports: [FormsModule],
  selector: 'app-employee',

  styleUrl: './employee.css',
  templateUrl: './employee.html',
})
//export class Employee {
  // employeeId = 101;
  // employeeName = 'Rahul Sharma';
  // designation = 'Software Engineer';
  // experience = 5; 
  // salary = 75000;
  // department = 'IT';

  // isDisabled = true;
  // website = 'https://www.angular.dev';

  // salary = 85000;
  // increaseSalary(){
  //   this.salary=this.salary+5000;
  // }
  // decreaseSalary(){
  //   this.salary=this.salary-5000;
  // }
  // resetSalary(){
  //   this.salary=85000;
  // }
//}
export class Employee {
  //one way data binding -- Interpolation
  //two way data binding -- ngModel
  employeeId = 101;
  employeeName = 'Rahul Sharma';
  designation = 'Software Engineer';
  experience = 5; 
  salary = 75000;
  department = 'IT';
  //after getting data from front end
  updateEmployeeDetails(){
    console.log('Employee details updated successfully');
  }
}
