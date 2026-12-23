import {
  AbstractControl,
  ValidationErrors,
  ValidatorFn
} from '@angular/forms';


// 1. Name Validator

export function nameValidator(): ValidatorFn {

  return (control: AbstractControl): ValidationErrors | null => {

    const value = control.value;

    if (!value) return null;

    const pattern = /^[A-Za-z]+(?:\s+[A-Za-z]+)*$/;

    return pattern.test(value)
      ? null
      : { invalidName: true };

  };

}


// 2. Email Domain Validator

export function emailDomainValidator(domains: string[]): ValidatorFn {

  return (control: AbstractControl): ValidationErrors | null => {

    const email = control.value;

    if (!email || !email.includes('@')) return null;

    const domain = email.split('@')[1].toLowerCase();

    return domains.includes(domain)
      ? null
      : { emailDomain: true };

  };

}


// 3. Password Strength Validator

export function passwordStrengthValidator(): ValidatorFn {

  return (control: AbstractControl): ValidationErrors | null => {

    const password = control.value;

    if (!password) return null;

    const errors: any = {};

    if (password.length < 6)
      errors.minLength = true;

    if (!/[A-Z]/.test(password))
      errors.uppercase = true;

    if (!/[a-z]/.test(password))
      errors.lowercase = true;

    if (!/[0-9]/.test(password))
      errors.number = true;

    if (!/[^A-Za-z0-9]/.test(password))
      errors.special = true;

    if (/\s/.test(password))
      errors.whitespace = true;

    return Object.keys(errors).length
      ? { passwordStrength: errors }
      : null;

  };

}


// 4. Password Match Validator

export function passwordMatchValidator(): ValidatorFn {

  return (group: AbstractControl): ValidationErrors | null => {

    const password = group.get('password')?.value;

    const confirmPassword = group.get('confirmPassword')?.value;

    if (!password || !confirmPassword)
      return null;

    return password === confirmPassword
      ? null
      : { passwordMismatch: true };

  };

}


// 5. Minimum Age Validator

export function minimumAgeValidator(minimumAge: number): ValidatorFn {

  return (control: AbstractControl): ValidationErrors | null => {

    if (!control.value) return null;

    const dob = new Date(control.value);

    const today = new Date();

    if (isNaN(dob.getTime()) || dob > today)
      return { futureDate: true };

    let age = today.getFullYear() - dob.getFullYear();

    const beforeBirthday =
      today.getMonth() < dob.getMonth() ||
      (today.getMonth() === dob.getMonth() &&
       today.getDate() < dob.getDate());

    if (beforeBirthday) age--;

    return age >= minimumAge
      ? null
      : { minimumAge: true };

  };

}


// 6. Username Validator

export function usernameValidator(): ValidatorFn {

  return (control: AbstractControl): ValidationErrors | null => {

    const username = control.value;

    if (!username) return null;

    const pattern = /^[A-Za-z][A-Za-z0-9_]*$/;

    return pattern.test(username)
      ? null
      : { invalidUsername: true };

  };

}


// 7. Duplicate Skills Validator

export function uniqueSkillValidator(): ValidatorFn {

  return (control: AbstractControl): ValidationErrors | null => {

    const skills = control.value || [];

    const names = skills
      .map((skill: any) => skill.name.trim().toLowerCase())
      .filter((name: string) => name !== '');

    return new Set(names).size === names.length
      ? null
      : { duplicateSkills: true };

  };

}