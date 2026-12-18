"use strict";
// Child Class
class Child {
    fatherName;
    motherName;
    childName;
    constructor(fatherName, motherName, childName) {
        this.fatherName = fatherName;
        this.motherName = motherName;
        this.childName = childName;
    }
    showFather() {
        console.log("Father Name: " + this.fatherName);
    }
    showMother() {
        console.log("Mother Name: " + this.motherName);
    }
    showChild() {
        console.log("Child Name: " + this.childName);
    }
}
// Creating Object
let child1 = new Child("Ramesh", "Sita", "Rahul");
// Calling Methods
child1.showFather();
child1.showMother();
child1.showChild();
