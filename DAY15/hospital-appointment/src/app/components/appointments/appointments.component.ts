import {
  Component,
  ViewChild
} from '@angular/core';

import { Appointment } from '../../models/appointment';

import { AppointmentFormComponent } from '../appointment-form/appointment-form.component';

import { AppointmentListComponent } from '../appointment-list/appointment-list.component';

import { AppointmentSummaryComponent } from '../appointment-summary/appointment-summary.component';

@Component({

  selector: 'app-appointments',

  standalone: true,

  imports: [

    AppointmentFormComponent,

    AppointmentListComponent,

    AppointmentSummaryComponent

  ],

  templateUrl: './appointments.component.html'

})

export class AppointmentsComponent {

  @ViewChild(AppointmentFormComponent)

  appointmentFormComponent!: AppointmentFormComponent;

  appointments: Appointment[] = [];

  addAppointment(appointment: Appointment) {

    this.appointments = [

      ...this.appointments,

      appointment

    ];

  }

  cancelAppointment(id: number) {

    this.appointments = this.appointments.map(appointment => {

      if (appointment.id === id) {

        return {

          ...appointment,

          status: 'Cancelled'

        };

      }

      return appointment;

    });

  }

  clearForm() {

    this.appointmentFormComponent.resetAppointmentForm();

  }

  focusPatient() {

    this.appointmentFormComponent.focusPatientName();

  }

}
