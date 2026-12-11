"use strict";
// Parent Class
class Animal {
    name;
    constructor(name) {
        this.name = name;
    }
    eat() {
        console.log(this.name + " is eating");
    }
}
// Child Class
class Dog extends Animal {
    breed;
    constructor(name, breed) {
        super(name);
        this.breed = breed;
    }
    bark() {
        console.log(this.name + " is barking");
    }
    display() {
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
