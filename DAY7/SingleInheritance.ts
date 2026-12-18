// Parent Class
class Animal {

    name: string;

    constructor(name: string) {
        this.name = name;
    }

    eat(): void {
        console.log(this.name + " is eating");
    }
}

// Child Class
class Dog extends Animal {

    breed: string;

    constructor(name: string, breed: string) {
        super(name);
        this.breed = breed;
    }

    bark(): void {
        console.log(this.name + " is barking");
    }

    display(): void {
        console.log("Animal Name: " + this.name);
        console.log("Breed: " + this.breed);
    }
}

// Creating Object
let dog1 = new Dog("Tommy", "Labrador");

// Calling Methods
dog1.display();
dog1.eat();
dog1.bark();