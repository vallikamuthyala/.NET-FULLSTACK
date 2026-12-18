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
// Child Class 1
class Dog extends Animal {
    bark() {
        console.log(this.name + " is barking");
    }
}
// Child Class 2
class Cat extends Animal {
    meow() {
        console.log(this.name + " is meowing");
    }
}
// Creating Objects
let dog1 = new Dog("Tommy");
let cat1 = new Cat("Kitty");
// Dog Methods
console.log("---- DOG DETAILS ----");
dog1.eat();
dog1.bark();
// Cat Methods
console.log("---- CAT DETAILS ----");
cat1.eat();
cat1.meow();
