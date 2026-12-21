import { Component, Input, Output, EventEmitter } from '@angular/core';

import { FormsModule } from '@angular/forms';

import { Appointment } from '../../models/appointment';

import { AppointmentCardComponent } from '../appointment-card/appointment-card.component';

@Component({

  selector: 'app-appointment-list',

  standalone: true,

  imports: [

    FormsModule,

    AppointmentCardComponent

  ],

  templateUrl: './appointment-list.component.html'

})

export class AppointmentListComponent {

  @Input() appointments: Appointment[] = [];

  @Output() cancellationRequested = new EventEmitter<number>();

  searchText = '';

  selectedDepartment = '';

  get filteredAppointments() {

    return this.appointments.filter(appointment => {

      const matchesName = appointment.patientName

        .toLowerCase()

        .includes(this.searchText.toLowerCase());

      const matchesDepartment =

        this.selectedDepartment === '' ||

        appointment.department === this.selectedDepartment;

      return matchesName && matchesDepartment;

    });

  }

  cancelAppointment(id: number) {

    this.cancellationRequested.emit(id);

  }

}