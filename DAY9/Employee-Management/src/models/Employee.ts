import { LogClass } from "../decorators/LogClass";

import { LogMethod } from "../decorators/LogMethod";

import {
    Required,
    validateRequiredProperties
} from "../decorators/Required";


// Interface

export interface EmployeeDetails {

    id: number;

    name: string;

    email: string;

    salary: number;

}


// Type Alias

export type EmployeeStatus = "Active" | "Inactive";


// Union Type

export type EmployeeRole = "Developer" | "Tester" | "HR" | "Manager";


// Class Decorator

@LogClass
export class Employee {

    // Property Decorators

    @Required
    id: number;

    @Required
    name: string;

    @Required
    email: string;

    // Primitive Types

    salary: number;

    isActive: boolean;

    // Array

    skills: string[];

    // Union Type

    role: EmployeeRole;

    // Type Alias

    status: EmployeeStatus;

    // Optional Property

    phone?: string;


    constructor(
        id: number,
        name: string,
        email: string,
        salary: number,
        role: EmployeeRole,
        skills: string[],
        phone?: string
    ) {

        this.id = id;

        this.name = name;

        this.email = email;

        this.salary = salary;

        this.role = role;

        this.skills = skills;

        this.isActive = true;

        this.status = "Active";

        this.phone = phone;

        validateRequiredProperties(this);

    }


    // Method Decorator

    @LogMethod
    displayEmployee(): void {

        console.log("\nEmployee Details");

        console.log("ID:", this.id);

        console.log("Name:", this.name);

        console.log("Email:", this.email);

        console.log("Salary:", this.salary);

        console.log("Role:", this.role);

        console.log("Skills:", this.skills.join(", "));

        console.log("Status:", this.status);

        console.log("Active:", this.isActive);

        console.log("Phone:", this.phone ?? "Not Provided");

    }


    @LogMethod
    updateSalary(newSalary: number): void {

        if (newSalary <= 0) {

            console.log("Invalid Salary!");

            return;

        }

        this.salary = newSalary;

        console.log("Salary Updated Successfully!");

        console.log("New Salary:", this.salary);

    }


    // Function Return Type

    getEmployeeDetails(): EmployeeDetails {

        return {

            id: this.id,

            name: this.name,

            email: this.email,

            salary: this.salary

        };

    }

}

export default Employee;