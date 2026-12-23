import { Component } from '@angular/core';

import { CommonModule } from '@angular/common';

import { RouterLink } from '@angular/router';

import { ApplicationService } from '../../services/application.service';


@Component({

  selector: 'app-applications',

  standalone: true,

  imports: [
    CommonModule,
    RouterLink
  ],

  template: `

    <div class="container">

      <h2 class="mb-4">
        Submitted Applications
      </h2>


      <div class="row mb-3">

        <div class="col-md-6">

          <input
            type="text"
            class="form-control"
            placeholder="Search applicant name"
            (input)="search = $any($event.target).value">

        </div>


        <div class="col-md-6">

          <select
            class="form-select"
            (change)="role = $any($event.target).value">

            <option value="">
              All Job Roles
            </option>

            <option *ngFor="let r of roles">
              {{ r }}
            </option>

          </select>

        </div>

      </div>


      <div
        *ngIf="filtered.length === 0"
        class="alert alert-info">

        No Applications Found

      </div>


      <div
        class="table-responsive"
        *ngIf="filtered.length > 0">


        <table class="table table-striped table-hover">

          <thead class="table-dark">

            <tr>

              <th>Applicant Name</th>

              <th>Email</th>

              <th>Qualification</th>

              <th>Job Role</th>

              <th>Experience</th>

              <th>Skills</th>

              <th>Expected Salary</th>

              <th>Actions</th>

            </tr>

          </thead>


          <tbody>

            <tr *ngFor="let app of filtered">

              <td>
                {{ app.personalInformation.fullName }}
              </td>

              <td>
                {{ app.personalInformation.email }}
              </td>

              <td>
                {{ app.educationalInformation.qualification }}
              </td>

              <td>
                {{ app.professionalInformation.jobRole }}
              </td>

              <td>
                {{ app.professionalInformation.experienceType }}
              </td>

              <td>
                {{ app.skills.length }}
              </td>

              <td>
                ₹{{ app.professionalInformation.expectedSalary }}
              </td>


              <td>

                <a
                  [routerLink]="['/applications', app.id]"
                  class="btn btn-primary btn-sm me-2">

                  View

                </a>


                <button
                  class="btn btn-danger btn-sm"
                  (click)="deleteApplication(app.id)">

                  Delete

                </button>

              </td>

            </tr>

          </tbody>

        </table>

      </div>

    </div>

  `

})


export class ApplicationsComponent {

  search = '';

  role = '';


  roles = [

    'Frontend Developer',

    'Backend Developer',

    'Full Stack Developer',

    'Software Tester',

    'Data Analyst',

    'UI/UX Designer'

  ];


  constructor(
    private service: ApplicationService
  ) {}


  get filtered() {

    return this.service.getAllApplications().filter(app =>

      app.personalInformation.fullName
        .toLowerCase()
        .includes(this.search.toLowerCase())

      &&

      (!this.role ||
        app.professionalInformation.jobRole === this.role)

    );

  }


  deleteApplication(id: string) {

    this.service.deleteApplication(id);

  }

}
