import { Component } from '@angular/core';

import { CommonModule } from '@angular/common';

import { Auth } from '../../services/auth';


@Component({

    selector: 'app-employee-dashboard',

    standalone: true,

    imports: [CommonModule],

    templateUrl: './employee-dashboard.html',

    styleUrl: './employee-dashboard.css'

})

export class EmployeeDashboard {

    user: any = null;

    tasks = [

        {
            id: 1,
            title: 'Develop Login Page',
            status: 'Completed'
        },

        {
            id: 2,
            title: 'Design Employee Dashboard',
            status: 'In Progress'
        },

        {
            id: 3,
            title: 'Complete Angular Routing',
            status: 'Pending'
        },

        {
            id: 4,
            title: 'Test Application',
            status: 'Pending'
        }

    ];

    constructor(private auth: Auth) {

        this.user = this.auth.getUser();

    }

}