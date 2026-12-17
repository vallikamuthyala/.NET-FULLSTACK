import { Component } from '@angular/core';

import { CommonModule } from '@angular/common';

import { employees } from '../../data/employees';

import { EmployeeList } from '../employee-list/employee-list';

import { Auth } from '../../services/auth';


@Component({

    selector: 'app-admin-dashboard',

    standalone: true,

    imports: [CommonModule, EmployeeList],

    templateUrl: './admin-dashboard.html',

    styleUrl: './admin-dashboard.css'

})

export class AdminDashboard {

    employees = employees;

    constructor(public auth: Auth) {}

}
