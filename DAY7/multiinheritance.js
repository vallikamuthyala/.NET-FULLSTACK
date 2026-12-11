"use strict";
// Grandparent Class
class Animal {
    name;
    constructor(name) {
        this.name = name;
    }
    eat() {
        console.log(this.name + " is eating");
    }
}
// Parent Class
class Dog extends Animal {
    breed;
    constructor(name, breed) {
        super(name);
        this.breed = breed;
    }
    bark() {
        console.log(this.name + " is barking");
    }
}
// Child Class
class Puppy extends Dog {
    age;
    constructor(name, breed, age) {
        super(name, breed);
        this.age = age;
    }
    play() {
        console.log(this.name + " is playing");
    }
    display() {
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
