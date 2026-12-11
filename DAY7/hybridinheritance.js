"use strict";
// Parent Class
class Person {
    name;
    constructor(name) {
        this.name = name;
    }
    showName() {
        console.log("Student Name: " + this.name);
    }
}
// Child Class
class Student extends Person {
    rollNumber;
    constructor(name, rollNumber) {
        super(name);
        this.rollNumber = rollNumber;
    }
    showRollNumber() {
        console.log("Roll Number: " + this.rollNumber);
    }
}
// Final Child Class
class Result extends Student {
    marks;
    sportsScore;
    constructor(name, rollNumber, marks, sportsScore) {
        // Calling Student constructor
        super(name, rollNumber);
        this.marks = marks;
        this.sportsScore = sportsScore;
    }
    showMarks() {
        console.log("Academic Marks: " + this.marks);
    }
    showSportsScore() {
        console.log("Sports Score: " + this.sportsScore);
    }
    showResult() {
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
