
import { Component, input, output } from '@angular/core';

@Component({
  selector: 'app-student',
  imports: [],
  templateUrl: './student.html',
  styleUrl: './student.css'
})
export class Student {

  mathematics = input<number>(75);
  science = input<number>(80);
  english = input<number>(85);

  marksChanged = output<any>();

  increaseMarks(subject: string) {
    let newMarks;

    if (subject === 'maths') newMarks = this.mathematics() + 1;
    else if (subject === 'science') newMarks = this.science() + 1;
    else if (subject === 'english') newMarks = this.english() + 1;
    else return;

    this.marksChanged.emit({
      mathematics: subject === 'maths' ? newMarks : this.mathematics(),
      science: subject === 'science' ? newMarks : this.science(),
      english: subject === 'english' ? newMarks : this.english()
    });
  }

  decreaseMarks(subject: string) {
    let newMarks;

    if (subject === 'maths') newMarks = this.mathematics() - 1;
    else if (subject === 'science') newMarks = this.science() - 1;
    else if (subject === 'english') newMarks = this.english() - 1;
    else return;

    if (newMarks < 0) return;

    this.marksChanged.emit({
      mathematics: subject === 'maths' ? newMarks : this.mathematics(),
      science: subject === 'science' ? newMarks : this.science(),
      english: subject === 'english' ? newMarks : this.english()
    });
  }

}
