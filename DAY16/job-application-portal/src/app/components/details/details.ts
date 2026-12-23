import { Component } from '@angular/core';

import {
  CommonModule,
  DatePipe,
  TitleCasePipe,
  UpperCasePipe
} from '@angular/common';

import {
  ActivatedRoute,
  RouterLink
} from '@angular/router';

import { ApplicationService } from '../../services/application.service';

import { JobApplication } from '../../models/application.model';


@Component({

  selector: 'app-details',

  standalone: true,

  imports: [

    CommonModule,
    RouterLink,
    DatePipe,
    TitleCasePipe,
    UpperCasePipe

  ],

  template: `


    <div *ngIf="application; else notFound">

      <h2 class="mb-4">
        Applicant Details
      </h2>


      <!-- PERSONAL DETAILS -->

      <div class="card mb-3">

        <div class="card-header">
          Personal Information
        </div>

        <div class="card-body">

          <h4>
            {{ application.personalInformation.fullName | titlecase }}
          </h4>

          <p>
            {{ application.personalInformation.email }}
          </p>

          <p>
            {{ application.personalInformation.phone }}
          </p>

          <p>
            {{ application.personalInformation.address }}
          </p>

          <p>
            {{ application.personalInformation.city }}
          </p>

          <p>
            Date of Birth:
            {{ application.personalInformation.dob | date:'longDate' }}
          </p>

        </div>

      </div>



      <!-- EDUCATION -->

      <div class="card mb-3">

        <div class="card-header">
          Educational Information
        </div>

        <div class="card-body">

          <p>
            Qualification:
            {{ application.educationalInformation.qualification }}
          </p>

          <p>
            Specialization:
            {{ application.educationalInformation.specialization }}
          </p>

          <p>
            College:
            {{ application.educationalInformation.collegeName }}
          </p>

          <p>
            Graduation Year:
            {{ application.educationalInformation.graduationYear }}
          </p>

          <p>
            Percentage:
            {{ application.educationalInformation.percentage }}%
          </p>

        </div>

      </div>



      <!-- PROFESSIONAL -->

      <div class="card mb-3">

        <div class="card-header">
          Professional Information
        </div>

        <div class="card-body">

          <p>
            Job Role:
            {{ application.professionalInformation.jobRole | uppercase }}
          </p>

          <p>
            Experience:
            {{ application.professionalInformation.experienceType }}
          </p>

          <p>
            Expected Salary:
            ₹{{ application.professionalInformation.expectedSalary }}
          </p>

          <p>
            Preferred Location:
            {{ application.professionalInformation.preferredLocation }}
          </p>

          <p *ngIf="application.professionalInformation.previousCompany">

            Previous Company:
            {{ application.professionalInformation.previousCompany }}

          </p>

        </div>

      </div>



      <!-- SKILLS -->

      <div class="card mb-3">

        <div class="card-header">
          Technical Skills
        </div>

        <div class="card-body">

          <span
            *ngFor="let skill of application.skills"
            class="badge bg-primary me-2">

            {{ skill.name }} - {{ skill.proficiency }}

          </span>

        </div>

      </div>



      <!-- PROJECTS -->

      <div class="card mb-3">

        <div class="card-header">
          Projects
        </div>

        <div class="card-body">

          <div *ngFor="let project of application.projects">

            <h5>
              {{ project.title }}
            </h5>

            <p>
              {{ project.technologies }}
            </p>

            <p>
              {{ project.description }}
            </p>

            <a
              *ngIf="project.githubUrl"
              [href]="project.githubUrl"
              target="_blank"
              rel="noopener">

              GitHub Repository

            </a>

            <hr>

          </div>


          <p *ngIf="application.projects.length === 0">

            No projects added.

          </p>

        </div>

      </div>



      <a
        routerLink="/applications"
        class="btn btn-secondary">

        Back to Applications

      </a>


    </div>



    <ng-template #notFound>

      <div class="alert alert-warning">

        Application not found.

        <a routerLink="/applications">
          Go Back
        </a>

      </div>

    </ng-template>


  `

})


export class DetailsComponent {

  application?: JobApplication;


  constructor(

    private route: ActivatedRoute,

    private service: ApplicationService

  ) {

    const id =
      this.route.snapshot.paramMap.get('id')!;

    this.application =
      this.service.getApplicationById(id);

  }

}