import { Component, OnDestroy, inject } from '@angular/core';

import { CommonModule } from '@angular/common';

import {
  FormBuilder,
  FormArray,
  ReactiveFormsModule,
  Validators
} from '@angular/forms';

import { Subscription } from 'rxjs';

import { Router } from '@angular/router';

import { ApplicationService } from '../../services/application.service';

import {
  nameValidator,
  emailDomainValidator,
  passwordStrengthValidator,
  passwordMatchValidator,
  minimumAgeValidator,
  usernameValidator,
  uniqueSkillValidator
} from '../../validators/custom-validators';


@Component({

  selector: 'app-apply',

  standalone: true,

  imports: [
    CommonModule,
    ReactiveFormsModule
  ],

  templateUrl: './apply.html'

})


export class ApplyComponent implements OnDestroy {

  private fb = inject(FormBuilder);

  private service = inject(ApplicationService);

  private router = inject(Router);

  private expSub!: Subscription;

  submitted = false;

  success = '';

  years = new Date().getFullYear();


  qualifications = [
    'B.Tech',
    'B.E',
    'B.Sc',
    'BCA',
    'MCA',
    'M.Tech',
    'MBA'
  ];


  roles = [
    'Frontend Developer',
    'Backend Developer',
    'Full Stack Developer',
    'Software Tester',
    'Data Analyst',
    'UI/UX Designer'
  ];


  // MAIN REACTIVE FORM

  form = this.fb.group({

    // PERSONAL INFORMATION

    personalInformation: this.fb.group({

      fullName: [
        '',
        [
          Validators.required,
          Validators.minLength(3),
          nameValidator()
        ]
      ],

      email: [
        '',
        [
          Validators.required,
          Validators.email,
          emailDomainValidator([
            'gmail.com',
            'outlook.com',
            'yahoo.com'
          ])
        ]
      ],

      phone: [
        '',
        [
          Validators.required,
          Validators.maxLength(10),
          Validators.pattern(/^[0-9]{10}$/)
        ]
      ],

      dob: [
        '',
        [
          Validators.required,
          minimumAgeValidator(18)
        ]
      ],

      gender: [
        '',
        Validators.required
      ],

      address: [
        '',
        [
          Validators.required,
          Validators.minLength(10)
        ]
      ],

      city: [
        '',
        Validators.required
      ],

      pinCode: [
        '',
        [
          Validators.required,
          Validators.maxLength(6),
          Validators.pattern(/^[0-9]{6}$/)
        ]
      ]

    }),


    // EDUCATIONAL INFORMATION

    educationalInformation: this.fb.group({

      qualification: [
        '',
        Validators.required
      ],

      specialization: [
        '',
        Validators.required
      ],

      collegeName: [
        '',
        Validators.required
      ],

      graduationYear: [
        null as number | null,
        [
          Validators.required,
          Validators.min(1950),
          Validators.max(this.years)
        ]
      ],

      percentage: [
        null as number | null,
        [
          Validators.required,
          Validators.min(0),
          Validators.max(100)
        ]
      ]

    }),


    // PROFESSIONAL INFORMATION

    professionalInformation: this.fb.group({

      jobRole: [
        '',
        Validators.required
      ],

      experienceType: [
        'Fresher',
        Validators.required
      ],

      yearsExperience: [
        null as number | null
      ],

      previousCompany: [
        ''
      ],

      expectedSalary: [
        15000,
        [
          Validators.required,
          Validators.min(15000)
        ]
      ],

      preferredLocation: [
        '',
        Validators.required
      ],

      noticePeriod: [
        ''
      ]

    }),


    // SKILLS FORM ARRAY

    skills: this.fb.array(
      [this.createSkill()],
      {
        validators: [uniqueSkillValidator()]
      }
    ),


    // PROJECTS FORM ARRAY

    projects: this.fb.array([]),


    // ACCOUNT INFORMATION

    accountInformation: this.fb.group({

      username: [
        '',
        [
          Validators.required,
          Validators.minLength(5),
          usernameValidator()
        ]
      ],

      password: [
        '',
        [
          Validators.required,
          passwordStrengthValidator()
        ]
      ],

      confirmPassword: [
        '',
        Validators.required
      ],

      terms: [
        false,
        Validators.requiredTrue
      ]

    },
    {
      validators: [passwordMatchValidator()]
    })

  });


  constructor() {

    this.expSub =
      this.professional.get('experienceType')!
        .valueChanges
        .subscribe(value => {

          this.updateExperienceValidators(value);

        });

    this.updateExperienceValidators(
      this.professional.get('experienceType')!.value
    );

  }


  ngOnDestroy(): void {

    this.expSub.unsubscribe();

  }


  // GETTERS

  get personal() {

    return this.form.controls.personalInformation;

  }


  get education() {

    return this.form.controls.educationalInformation;

  }


  get professional() {

    return this.form.controls.professionalInformation;

  }


  get account() {

    return this.form.controls.accountInformation;

  }


  get skills(): FormArray {

    return this.form.controls.skills;

  }


  get projects(): FormArray {

    return this.form.controls.projects;

  }


  // CHECK VALIDATION ERRORS

  showError(path: string): boolean {

    const control = this.form.get(path);

    return !!control &&
      control.invalid &&
      (control.touched || control.dirty);

  }


  // CREATE SKILL

  createSkill() {

    return this.fb.group({

      name: [
        '',
        Validators.required
      ],

      proficiency: [
        'Beginner',
        Validators.required
      ]

    });

  }


  // CREATE PROJECT

  createProject() {

    return this.fb.group({

      title: [
        '',
        Validators.required
      ],

      technologies: [
        '',
        Validators.required
      ],

      description: [
        '',
        [
          Validators.required,
          Validators.minLength(20)
        ]
      ],

      githubUrl: [
        '',
        Validators.pattern(/^https?:\/\/.+/)
      ]

    });

  }


  // ADD SKILL

  addSkill(): void {

    if (this.skills.length < 10) {

      this.skills.push(this.createSkill());

    }

  }


  // REMOVE SKILL

  removeSkill(index: number): void {

    if (this.skills.length > 1) {

      this.skills.removeAt(index);

    }

  }


  // ADD PROJECT

  addProject(): void {

    this.projects.push(this.createProject());

  }


  // REMOVE PROJECT

  removeProject(index: number): void {

    this.projects.removeAt(index);

  }


  // CONDITIONAL VALIDATION

  updateExperienceValidators(type: string | null): void {

    const company =
      this.professional.get('previousCompany')!;

    const experience =
      this.professional.get('yearsExperience')!;

    const notice =
      this.professional.get('noticePeriod')!;


    if (type === 'Experienced') {

      company.setValidators([
        Validators.required
      ]);

      experience.setValidators([
        Validators.required,
        Validators.min(0.1)
      ]);

      notice.setValidators([
        Validators.required
      ]);

    }

    else {

      company.clearValidators();

      experience.clearValidators();

      notice.clearValidators();

      company.reset('');

      experience.reset(null);

      notice.reset('');

    }


    company.updateValueAndValidity();

    experience.updateValueAndValidity();

    notice.updateValueAndValidity();

  }


  // SETVALUE AND PATCHVALUE DEMONSTRATION

  loadSample(): void {

    this.projects.clear();

    this.projects.push(this.createProject());


    this.form.setValue({

      personalInformation: {

        fullName: 'Vallika Devi',

        email: 'vallika@gmail.com',

        phone: '9876543210',

        dob: '2002-05-12',

        gender: 'Female',

        address: 'Vijayawada, Andhra Pradesh',

        city: 'Vijayawada',

        pinCode: '520001'

      },


      educationalInformation: {

        qualification: 'B.Tech',

        specialization: 'AI & DS',

        collegeName: 'ABC Engineering College',

        graduationYear: this.years,

        percentage: 85

      },


      professionalInformation: {

        jobRole: 'Frontend Developer',

        experienceType: 'Fresher',

        yearsExperience: null,

        previousCompany: '',

        expectedSalary: 25000,

        preferredLocation: 'Hyderabad',

        noticePeriod: ''

      },


      skills: [

        {
          name: 'Angular',
          proficiency: 'Intermediate'
        }

      ],


      projects: [

        {
          title: 'Student Portal',

          technologies: 'Angular, TypeScript, Bootstrap',

          description: 'A responsive student portal built as a training project.',

          githubUrl: 'https://github.com/example/student-portal'

        }

      ],


      accountInformation: {

        username: 'vallika01',

        password: 'Job@123',

        confirmPassword: 'Job@123',

        terms: true

      }

    });


    this.form.patchValue({

      personalInformation: {

        city: 'Vijayawada'

      }

    });

  }


  // RESET FORM

  resetForm(): void {

    this.form.reset();

    this.skills.clear();

    this.skills.push(this.createSkill());

    this.projects.clear();

    this.professional.patchValue({

      experienceType: 'Fresher',

      expectedSalary: 15000

    });

    this.updateExperienceValidators('Fresher');

    this.success = '';

    this.submitted = false;

  }


  // SUBMIT APPLICATION

  submit(): void {

    this.submitted = true;

    this.success = '';

    if (this.form.invalid) {

      this.form.markAllAsTouched();

      return;

    }


    const raw = this.form.getRawValue();

    const {
      password,
      confirmPassword,
      terms,
      ...accountInformation
    } = raw.accountInformation;


    const application = {

      personalInformation: raw.personalInformation,

      educationalInformation: raw.educationalInformation,

      professionalInformation: raw.professionalInformation,

      skills: raw.skills,

      projects: raw.projects,

      accountInformation

    };


    this.service.addApplication(
      application as any
    );


    this.success = 'Application submitted successfully!';

  }

}
