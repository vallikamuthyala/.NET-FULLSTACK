import { Component, Input } from '@angular/core';

import { Appointment } from '../../models/appointment';

@Component({

  selector: 'app-appointment-summary',

  standalone: true,

  templateUrl: './appointment-summary.component.html'

})

export class AppointmentSummaryComponent {

  @Input() appointments: Appointment[] = [];

  get totalAppointments() {

    return this.appointments.length;

  }

  get confirmedAppointments() {

    return this.appointments.filter(

      appointment => appointment.status === 'Confirmed'

    ).length;

  }

  get cancelledAppointments() {

    return this.appointments.filter(

      appointment => appointment.status === 'Cancelled'

    ).length;

  }

}