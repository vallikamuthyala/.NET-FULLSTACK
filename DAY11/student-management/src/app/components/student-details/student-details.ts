import { Component, OnInit } from '@angular/core';

import { ActivatedRoute, RouterLink } from '@angular/router';

import { STUDENTS, Student } from '../../data/students';

@Component({

  selector: 'app-student-details',

  standalone: true,

  imports: [RouterLink],

  templateUrl: './student-details.html',

  styleUrl: './student-details.css'

})

export class StudentDetails implements OnInit {

  student?: Student;

  constructor(private route: ActivatedRoute) {}

  ngOnInit(): void {

    this.route.paramMap.subscribe(params => {

      const id = Number(params.get('id'));

      this.student = STUDENTS.find(
        (student: Student) => student.id === id
      );

    });

  }

}