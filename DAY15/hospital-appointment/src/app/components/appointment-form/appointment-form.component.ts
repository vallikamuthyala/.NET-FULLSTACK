import { Component, Output, EventEmitter, ViewChild, ElementRef } from '@angular/core';

import { FormsModule, NgForm } from '@angular/forms';

import { Appointment } from '../../models/appointment';

@Component({

  selector: 'app-appointment-form',

  standalone: true,

  imports: [FormsModule],

  templateUrl: './appointment-form.component.html'

})

export class AppointmentFormComponent {

  @Output() appointmentBooked = new EventEmitter<Appointment>();

  @ViewChild('appointmentForm') appointmentForm!: NgForm;

  @ViewChild('patientInput') patientInput!: ElementRef;

  today = new Date().toLocaleDateString('en-CA');

  patient = {

    patientName: '',

    email: '',

    phone: '',

    age: null as number | null,

    gender: '',

    department: '',

    doctor: '',

    date: '',

    time: '',

    reason: '',

    terms: false

  };

  departments = [

    'General Medicine',

    'Cardiology',

    'Dermatology',

    'Orthopedics',

    'Neurology'

  ];

  doctors: { [key: string]: string[] } = {

    'General Medicine': ['Dr. Arun', 'Dr. Priya'],

    'Cardiology': ['Dr. Ramesh', 'Dr. Suresh'],

    'Dermatology': ['Dr. Kavya', 'Dr. Meena'],

    'Orthopedics': ['Dr. Kumar', 'Dr. Raj'],

    'Neurology': ['Dr. Anil', 'Dr. Swathi']

  };

  availableDoctors: string[] = [];

  onDepartmentChange() {

    this.availableDoctors =
      this.doctors[this.patient.department] || [];

    this.patient.doctor = '';

  }

  submitAppointment(form: NgForm) {

    if (form.invalid || !this.patient.age) {

      return;

    }

    const newAppointment: Appointment = {

      id: Date.now(),

      patientName: this.patient.patientName,

      email: this.patient.email,

      phone: this.patient.phone,

      age: this.patient.age,

      gender: this.patient.gender,

      department: this.patient.department,

      doctor: this.patient.doctor,

      date: this.patient.date,

      time: this.patient.time,

      reason: this.patient.reason,

      status: 'Confirmed'

    };

    this.appointmentBooked.emit(newAppointment);

    this.resetAppointmentForm();

  }

  resetAppointmentForm() {

    this.patient = {

      patientName: '',

      email: '',

      phone: '',

      age: null,

      gender: '',

      department: '',

      doctor: '',

      date: '',

      time: '',

      reason: '',

      terms: false

    };

    this.availableDoctors = [];

    this.appointmentForm.resetForm(this.patient);

  }

  focusPatientName() {

    this.patientInput.nativeElement.focus();

  }

}