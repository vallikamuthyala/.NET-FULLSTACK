// First Interface
interface Father {

    fatherName: string;

    showFather(): void;
}

// Second Interface
interface Mother {

    motherName: string;

    showMother(): void;
}

// Child Class
class Child implements Father, Mother {

    fatherName: string;
    motherName: string;
    childName: string;

    constructor(
        fatherName: string,
        motherName: string,
        childName: string
    ) {

        this.fatherName = fatherName;
        this.motherName = motherName;
        this.childName = childName;
    }

    showFather(): void {
        console.log("Father Name: " + this.fatherName);
    }

    showMother(): void {
        console.log("Mother Name: " + this.motherName);
    }

    showChild(): void {
        console.log("Child Name: " + this.childName);
    }
}

// Creating Object
let child1 = new Child("Ramesh", "Sita", "Rahul");

// Calling Methods
child1.showFather();
child1.showMother();
child1.showChild();