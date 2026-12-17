import { Component, OnInit } from '@angular/core';

import { ActivatedRoute, RouterLink } from '@angular/router';

import { StudentCard } from '../student-card/student-card';

import { STUDENTS, Student } from '../../data/students';

@Component({

  selector: 'app-students',

  standalone: true,

  imports: [
    StudentCard,
    RouterLink
  ],

  templateUrl: './students.html',

  styleUrl: './students.css'

})

export class Students implements OnInit {

  students: Student[] = STUDENTS;

  filteredStudents: Student[] = STUDENTS;

  selectedDepartment: string = 'ALL';

  constructor(private route: ActivatedRoute) {}

  ngOnInit(): void {

    this.route.queryParamMap.subscribe(params => {

      const department = params.get('department');

      if (department) {

        this.selectedDepartment = department.toUpperCase();

        this.filteredStudents = this.students.filter(
          (student: Student) =>
            student.department === this.selectedDepartment
        );

      } else {

        this.selectedDepartment = 'ALL';

        this.filteredStudents = this.students;

      }

    });

  }

}
