import { Component } from '@angular/core';

@Component({

  selector: 'app-footer',

  standalone: true,

  templateUrl: './footer.component.html'

})

export class FooterComponent {

  hospitalName = 'LifeCare Hospital';

  contact = '9876543210';

  email = 'lifecare@gmail.com';

}
