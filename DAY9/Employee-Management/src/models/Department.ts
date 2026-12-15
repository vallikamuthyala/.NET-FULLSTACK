export class Department {

    departmentId: number;

    departmentName: string;

    location: string;

    constructor(
        departmentId: number,
        departmentName: string,
        location: string
    ) {

        this.departmentId = departmentId;

        this.departmentName = departmentName;

        this.location = location;

    }


    displayDepartment(): void {

        console.log("\nDepartment Details");

        console.log("Department ID:", this.departmentId);

        console.log("Department Name:", this.departmentName);

        console.log("Location:", this.location);

    }

}

export default Department;