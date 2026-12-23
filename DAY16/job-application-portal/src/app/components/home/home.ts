import { Component } from '@angular/core';

import { RouterLink } from '@angular/router';

@Component({

  selector: 'app-home',

  standalone: true,

  imports: [RouterLink],

  template: `

    <div class="container mt-5">

      <div class="p-5 bg-light rounded-3">

        <h1 class="display-5 fw-bold">

          Welcome to CareerConnect

        </h1>

        <p class="lead">

          Find your dream job and build your career with us.

        </p>

        <p>

          Apply for your preferred job role by submitting
          your professional profile.

        </p>

        <a routerLink="/apply"
           class="btn btn-primary btn-lg">

          Apply Now

        </a>

      </div>

    </div>

  `

})

export class HomeComponent {}
