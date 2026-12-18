export function LogClass(target: Function): void {

    console.log("================================");

    console.log("Class Decorator Executed!");

    console.log("Class Name:", target.name);

    console.log("================================");

}