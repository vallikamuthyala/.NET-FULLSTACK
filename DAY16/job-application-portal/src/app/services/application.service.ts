import { Injectable } from '@angular/core';

import { JobApplication } from '../models/application.model';

@Injectable({
  providedIn: 'root'
})

export class ApplicationService {

  private applications: JobApplication[] = [];

  // Add Application

  addApplication(application: Omit<JobApplication, 'id'>) {

    const newApplication: JobApplication = {

      ...application,

      id: crypto.randomUUID()

    };

    this.applications.push(newApplication);

    return newApplication;

  }


  // Get All Applications

  getAllApplications() {

    return this.applications;

  }


  // Get Application By ID

  getApplicationById(id: string) {

    return this.applications.find(app => app.id === id);

  }


  // Delete Application

  deleteApplication(id: string) {

    this.applications = this.applications.filter(
      app => app.id !== id
    );

  }

}