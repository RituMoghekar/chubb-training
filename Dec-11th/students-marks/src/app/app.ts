
import { Component } from '@angular/core';
import { Student } from './student/student';

@Component({
  imports: [Student],
  selector: 'app-root',
  styleUrl: './app.css',
  templateUrl: './app.html',
})
export class App {

  studentName = 'Arjun Kumar';
  mathematics = 75;
  science = 80;
  english = 85;

  totalMarks = 240;

  updateMarks(marks: any) {
    this.mathematics = marks.mathematics;
    this.science = marks.science;
    this.english = marks.english;

    this.totalMarks = this.mathematics + this.science + this.english;
  }

  get result() {
  return this.totalMarks >= 150 ? 'Pass' : 'Fail';
}

resetMarks() {
  this.mathematics = 75;
  this.science = 80;
  this.english = 85;

  this.totalMarks = 240;
}

}
