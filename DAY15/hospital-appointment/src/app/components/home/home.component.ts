import { Component } from '@angular/core';

import { Router } from '@angular/router';

@Component({

  selector: 'app-home',

  standalone: true,

  templateUrl: './home.component.html'

})

export class HomeComponent {

  constructor(private router: Router) {}

  hospitalName = 'LifeCare Hospital';

  description = 'Your Health, Our Priority';

  hospitalImage =
    'https://images.unsplash.com/photo-1586773860418-d37222d8fce3?w=1200';

  bookAppointment() {

    this.router.navigate(['/appointments']);

  }

}