import Employee from "../models/Employee";

import { LogMethod } from "../decorators/LogMethod";


export class EmployeeService {

    private employees: Employee[] = [];


    // Add Employee

    @LogMethod
    addEmployee(employee: Employee): void {

        const exists = this.employees.some(
            emp => emp.id === employee.id
        );

        if (exists) {

            console.log("Employee ID already exists!");

            return;

        }

        this.employees.push(employee);

        console.log("Employee Added Successfully!");

    }


    // Display Employees

    @LogMethod
    displayEmployees(): void {

        if (this.employees.length === 0) {

            console.log("No Employees Available!");

            return;

        }

        console.log("\n========== EMPLOYEE LIST ==========");

        this.employees.forEach(employee => {

            employee.displayEmployee();

        });

    }


    // Search Employee

    @LogMethod
    searchEmployee(id: number): Employee | undefined {

        const employee = this.employees.find(
            emp => emp.id === id
        );

        if (employee) {

            console.log("Employee Found!");

            employee.displayEmployee();

        } else {

            console.log("Employee Not Found!");

        }

        return employee;

    }


    // Update Salary

    @LogMethod
    updateEmployeeSalary(
        id: number,
        salary: number
    ): void {

        const employee = this.employees.find(
            emp => emp.id === id
        );

        if (employee) {

            employee.updateSalary(salary);

        } else {

            console.log("Employee Not Found!");

        }

    }


    // Delete Employee

    @LogMethod
    deleteEmployee(id: number): void {

        const index = this.employees.findIndex(
            emp => emp.id === id
        );

        if (index !== -1) {

            this.employees.splice(index, 1);

            console.log("Employee Deleted Successfully!");

        } else {

            console.log("Employee Not Found!");

        }

    }

}

export default EmployeeService;