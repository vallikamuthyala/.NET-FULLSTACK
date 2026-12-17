export interface Student {

  id: number;
  name: string;
  rollNumber: string;
  department: string;
  email: string;
  phone: string;
  image: string;
  address: string;

}

export const STUDENTS: Student[] = [

  {
    id: 101,
    name: 'Rahul',
    rollNumber: '101',
    department: 'CSE',
    email: 'rahul@gmail.com',
    phone: '9876543210',
    image: 'https://i.pravatar.cc/300?img=12',
    address: 'Vijayawada'
  },

  {
    id: 102,
    name: 'Priya',
    rollNumber: '102',
    department: 'ECE',
    email: 'priya@gmail.com',
    phone: '9876543211',
    image: 'https://i.pravatar.cc/300?img=47',
    address: 'Guntur'
  },

  {
    id: 103,
    name: 'Kiran',
    rollNumber: '103',
    department: 'IT',
    email: 'kiran@gmail.com',
    phone: '9876543212',
    image: 'https://i.pravatar.cc/300?img=13',
    address: 'Hyderabad'
  },

  {
    id: 104,
    name: 'Sneha',
    rollNumber: '104',
    department: 'CSE',
    email: 'sneha@gmail.com',
    phone: '9876543213',
    image: 'https://i.pravatar.cc/300?img=44',
    address: 'Machilipatnam'
  },

  {
    id: 105,
    name: 'Arjun',
    rollNumber: '105',
    department: 'ECE',
    email: 'arjun@gmail.com',
    phone: '9876543214',
    image: 'https://i.pravatar.cc/300?img=15',
    address: 'Gudivada'
  },

  {
    id: 106,
    name: 'Divya',
    rollNumber: '106',
    department: 'IT',
    email: 'divya@gmail.com',
    phone: '9876543215',
    image: 'https://i.pravatar.cc/300?img=45',
    address: 'Gudlavalleru'
  }

];