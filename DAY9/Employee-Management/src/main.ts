// Default Imports

import Employee from "./models/Employee";

import Department from "./models/Department";

import Manager from "./models/Manager";
import EmployeeService from "./services/EmployeeService";


// Named Imports

import {
    EmployeeDetails,
    EmployeeRole
} from "./models/Employee";


// Create Employee Service Object

const employeeService = new EmployeeService();


// Create Employee Objects

const employee1 = new Employee(
    101,
    "Vallika",
    "vallika@gmail.com",
    35000,
    "Developer",
    ["HTML", "CSS", "JavaScript", "TypeScript"],
    "9876543210"
);


const employee2 = new Employee(
    102,
    "Vamsi",
    "vamsi@gmail.com",
    40000,
    "Tester",
    ["Java", "Selenium", "SQL"]
);


// Add Employees

console.log("\n========== ADD EMPLOYEES ==========");

employeeService.addEmployee(employee1);

employeeService.addEmployee(employee2);


// Display Employees

console.log("\n========== DISPLAY EMPLOYEES ==========");

employeeService.displayEmployees();


// Search Employee

console.log("\n========== SEARCH EMPLOYEE ==========");

employeeService.searchEmployee(101);


// Update Salary

console.log("\n========== UPDATE SALARY ==========");

employeeService.updateEmployeeSalary(101, 50000);


// Display Updated Employee

console.log("\n========== UPDATED EMPLOYEE ==========");

employeeService.searchEmployee(101);


// Delete Employee

console.log("\n========== DELETE EMPLOYEE ==========");

employeeService.deleteEmployee(102);


// Display Remaining Employees

console.log("\n========== FINAL EMPLOYEE LIST ==========");

employeeService.displayEmployees();


// Create Department Object

console.log("\n========== DEPARTMENT ==========");

const department = new Department(
    201,
    "Artificial Intelligence",
    "Hyderabad"
);

department.displayDepartment();


// Create Manager Object

console.log("\n========== MANAGER ==========");

const manager = new Manager(
    103,
    "Rahul",
    "rahul@gmail.com",
    75000,
    ["Leadership", "Java", "Project Management"],
    10
);

manager.displayManager();


// Interface Example

console.log("\n========== INTERFACE EXAMPLE ==========");

const employeeDetails: EmployeeDetails = {

    id: 104,

    name: "Priya",

    email: "priya@gmail.com",

    salary: 45000

};

console.log(employeeDetails);


// Union Type Example

const employeeRole: EmployeeRole = "HR";

console.log("Employee Role:", employeeRole);