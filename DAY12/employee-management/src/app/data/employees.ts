export interface Employee {
    id: number;
    name: string;
    email: string;
    department: string;
    designation: string;
    salary: number;
}

export const employees: Employee[] = [

    {
        id: 1,
        name: 'Rahul Kumar',
        email: 'rahul@gmail.com',
        department: 'IT',
        designation: 'Frontend Developer',
        salary: 35000
    },

    {
        id: 2,
        name: 'Priya Sharma',
        email: 'priya@gmail.com',
        department: 'HR',
        designation: 'HR Manager',
        salary: 45000
    },

    {
        id: 3,
        name: 'Arjun Reddy',
        email: 'arjun@gmail.com',
        department: 'IT',
        designation: 'Backend Developer',
        salary: 40000
    },

    {
        id: 4,
        name: 'Sneha Patel',
        email: 'sneha@gmail.com',
        department: 'Finance',
        designation: 'Accountant',
        salary: 38000
    },

    {
        id: 5,
        name: 'Kiran Kumar',
        email: 'kiran@gmail.com',
        department: 'Marketing',
        designation: 'Marketing Executive',
        salary: 32000
    }

];