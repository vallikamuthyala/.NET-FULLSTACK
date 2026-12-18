import Employee, { EmployeeRole } from "./Employee";


export class Manager extends Employee {

    teamSize: number;

    constructor(
        id: number,
        name: string,
        email: string,
        salary: number,
        skills: string[],
        teamSize: number
    ) {

        super(
            id,
            name,
            email,
            salary,
            "Manager",
            skills
        );

        this.teamSize = teamSize;

    }


    displayManager(): void {

        console.log("\nManager Information");

        this.displayEmployee();

        console.log("Team Size:", this.teamSize);

    }

}

export default Manager;