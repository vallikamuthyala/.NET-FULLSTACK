// Parent Class
class Person {

    name: string;

    constructor(name: string) {
        this.name = name;
    }

    showName(): void {
        console.log("Student Name: " + this.name);
    }
}

// Child Class
class Student extends Person {

    rollNumber: number;

    constructor(name: string, rollNumber: number) {
        super(name);
        this.rollNumber = rollNumber;
    }

    showRollNumber(): void {
        console.log("Roll Number: " + this.rollNumber);
    }
}

// First Interface
interface Academic {

    marks: number;

    showMarks(): void;
}

// Second Interface
interface Sports {

    sportsScore: number;

    showSportsScore(): void;
}

// Final Child Class
class Result extends Student implements Academic, Sports {

    marks: number;
    sportsScore: number;

    constructor(
        name: string,
        rollNumber: number,
        marks: number,
        sportsScore: number
    ) {

        // Calling Student constructor
        super(name, rollNumber);

        this.marks = marks;
        this.sportsScore = sportsScore;
    }

    showMarks(): void {
        console.log("Academic Marks: " + this.marks);
    }

    showSportsScore(): void {
        console.log("Sports Score: " + this.sportsScore);
    }

    showResult(): void {
        console.log("Total Score: " + (this.marks + this.sportsScore));
    }
}

// Creating Object
let student1 = new Result("Vallika", 101, 90, 85);

// Calling Methods
console.log("----- STUDENT RESULT -----");

student1.showName();
student1.showRollNumber();
student1.showMarks();
student1.showSportsScore();
student1.showResult();
