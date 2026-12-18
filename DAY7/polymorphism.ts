// Parent Class
class Animal {

    sound(): void {
        console.log("Animals make different sounds");
    }
}

// Child Class 1
class Dog extends Animal {

    sound(): void {
        console.log("Dog barks: Woof Woof");
    }
}

// Child Class 2
class Cat extends Animal {

    sound(): void {
        console.log("Cat says: Meow Meow");
    }
}

// Child Class 3
class Cow extends Animal {

    sound(): void {
        console.log("Cow says: Moo Moo");
    }
}

// Creating Objects
let animal1: Animal;

animal1 = new Dog();
animal1.sound();

animal1 = new Cat();
animal1.sound();

animal1 = new Cow();
animal1.sound();