import {
  Component,
  Input,
  Output,
  EventEmitter
} from '@angular/core';

import { CommonModule } from '@angular/common';

import { Appointment } from '../../models/appointment';

@Component({

  selector: 'app-appointment-card',

  standalone: true,

  imports: [CommonModule],

  templateUrl: './appointment-card.component.html'

})

export class AppointmentCardComponent {

  @Input() appointment!: Appointment;

  @Output() cancelAppointment = new EventEmitter<number>();

  cancel() {

    this.cancelAppointment.emit(this.appointment.id);

  }

}
