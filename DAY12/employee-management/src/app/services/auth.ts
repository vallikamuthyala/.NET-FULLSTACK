import { Injectable } from '@angular/core';

export interface User {
    email: string;
    role: string;
    name: string;
}

@Injectable({
    providedIn: 'root'
})

export class Auth {

    private users = [
        {
            email: 'admin@gmail.com',
            password: 'Admin@123',
            role: 'ADMIN',
            name: 'Admin'
        },

        {
            email: 'employee@gmail.com',
            password: 'Employee@123',
            role: 'EMPLOYEE',
            name: 'Employee'
        }
    ];

    login(email: string, password: string): boolean {

        const user = this.users.find(
            u => u.email === email && u.password === password
        );

        if (user) {

            const loggedInUser: User = {
                email: user.email,
                role: user.role,
                name: user.name
            };

            localStorage.setItem(
                'currentUser',
                JSON.stringify(loggedInUser)
            );

            return true;
        }

        return false;
    }

    logout(): void {

        localStorage.removeItem('currentUser');

    }

    getUser(): User | null {

        const user = localStorage.getItem('currentUser');

        return user ? JSON.parse(user) : null;

    }

    isLoggedIn(): boolean {

        return this.getUser() !== null;

    }

    getRole(): string | null {

        return this.getUser()?.role ?? null;

    }

    hasRole(role: string): boolean {

        return this.getRole() === role;

    }

}