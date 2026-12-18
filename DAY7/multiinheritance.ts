// Grandparent Class
class Animal {

    name: string;

    constructor(name: string) {
        this.name = name;
    }

    eat(): void {
        console.log(this.name + " is eating");
    }
}

// Parent Class
class Dog extends Animal {

    breed: string;

    constructor(name: string, breed: string) {
        super(name);
        this.breed = breed;
    }

    bark(): void {
        console.log(this.name + " is barking");
    }
}

// Child Class
class Puppy extends Dog {

    age: number;

    constructor(name: string, breed: string, age: number) {
        super(name, breed);
        this.age = age;
    }

    play(): void {
        console.log(this.name + " is playing");
    }

    display(): void {
        console.log("Name: " + this.name);
        console.log("Breed: " + this.breed);
        console.log("Age: " + this.age);
    }
}

// Creating Object
let puppy1 = new Puppy("Rocky", "German Shepherd", 2);

// Calling Methods
puppy1.display();
puppy1.eat();
puppy1.bark();
puppy1.play();