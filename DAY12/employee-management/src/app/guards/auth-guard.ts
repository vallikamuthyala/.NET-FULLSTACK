import { inject } from '@angular/core';

import {
    CanActivateFn,
    Router
} from '@angular/router';

import { Auth } from '../services/auth';


export const authGuard: CanActivateFn = (route, state) => {

    const auth = inject(Auth);

    const router = inject(Router);

    const user = auth.getUser();

    const requiredRole = route.data['role'];

    // Check whether user is logged in

    if (!user) {

        router.navigate(['/login']);

        return false;

    }

    // Check whether user has required role

    if (requiredRole && user.role !== requiredRole) {

        router.navigate(['/unauthorized']);

        return false;

    }

    return true;

};