import { Component } from '@angular/core';

import { RouterLink, RouterLinkActive } from '@angular/router';

@Component({

  selector: 'app-header',

  standalone: true,

  imports: [RouterLink, RouterLinkActive],

  template: `

    <nav class="navbar navbar-expand-lg navbar-dark bg-primary">

      <div class="container">

        <a class="navbar-brand fw-bold" routerLink="/home">

          CareerConnect

        </a>

        <div class="navbar-nav ms-auto">

          <a class="nav-link"
             routerLink="/home"
             routerLinkActive="active">

            Home

          </a>

          <a class="nav-link"
             routerLink="/apply"
             routerLinkActive="active">

            Apply Now

          </a>

          <a class="nav-link"
             routerLink="/applications"
             routerLinkActive="active">

            Applications

          </a>

        </div>

      </div>

    </nav>

  `

})

export class HeaderComponent {}
