import { Routes } from '@angular/router';

import { HomeComponent } from './components/home/home';

import { ApplyComponent } from './components/apply/apply';

import { ApplicationsComponent } from './components/applications/applications';

import { DetailsComponent } from './components/details/details';


export const routes: Routes = [

  {
    path: '',
    redirectTo: 'home',
    pathMatch: 'full'
  },

  {
    path: 'home',
    component: HomeComponent
  },

  {
    path: 'apply',
    component: ApplyComponent
  },

  {
    path: 'applications',
    component: ApplicationsComponent
  },

  {
    path: 'applications/:id',
    component: DetailsComponent
  },

  {
    path: '**',
    redirectTo: 'home'
  }

];