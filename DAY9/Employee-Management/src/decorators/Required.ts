const requiredProperties = new WeakMap<object, string[]>();

export function Required(target: any, propertyKey: string): void {

    const properties = requiredProperties.get(target) || [];

    properties.push(propertyKey);

    requiredProperties.set(target, properties);

    console.log(`Required decorator applied to: ${propertyKey}`);

}

export function validateRequiredProperties(
    instance: object
): boolean {

    const properties = requiredProperties.get(
        Object.getPrototypeOf(instance)
    ) || [];

    let isValid = true;

    for (const property of properties) {

        const value = (instance as any)[property];

        if (
            value === undefined ||
            value === null ||
            (typeof value === "string" && value.trim() === "")
        ) {

            console.log(`Validation Failed: ${property} is required`);

            isValid = false;

        } else {

            console.log(`Validation Passed: ${property}`);

        }

    }

    return isValid;

}