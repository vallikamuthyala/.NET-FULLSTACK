export function LogMethod(
    target: any,
    propertyKey: string,
    descriptor: PropertyDescriptor
): void {

    const originalMethod = descriptor.value;

    descriptor.value = function (...args: any[]) {

        console.log("--------------------------------");

        console.log(`Method Executed: ${propertyKey}`);

        const result = originalMethod.apply(this, args);

        console.log(`Method ${propertyKey} completed`);

        console.log("--------------------------------");

        return result;

    };

}