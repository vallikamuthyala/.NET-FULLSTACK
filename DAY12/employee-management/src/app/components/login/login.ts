import { Component } from '@angular/core';

import { CommonModule } from '@angular/common';

import { FormsModule } from '@angular/forms';

import { Router } from '@angular/router';

import { Auth } from '../../services/auth';


@Component({

    selector: 'app-login',

    standalone: true,

    imports: [CommonModule, FormsModule],

    templateUrl: './login.html',

    styleUrl: './login.css'

})

export class Login {

    email: string = '';

    password: string = '';

    errorMessage: string = '';

    constructor(
        private auth: Auth,
        private router: Router
    ) {}

    login(): void {

        const success = this.auth.login(
            this.email,
            this.password
        );

        if (success) {

            const role = this.auth.getRole();

            if (role === 'ADMIN') {

                this.router.navigate(['/admin/dashboard']);

            }

            else if (role === 'EMPLOYEE') {

                this.router.navigate(['/employee/dashboard']);

            }

        }

        else {

            this.errorMessage = 'Invalid Email or Password!';

        }

    }

}