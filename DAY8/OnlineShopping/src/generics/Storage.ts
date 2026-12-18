export class Storage<T> {

    private items: T[];

    constructor() {

        this.items = [];

    }

    // Add item
    public addItem(item: T): void {

        this.items.push(item);

    }

    // Get item using index
    public getItem(index: number): T {

        if (index < 0 || index >= this.items.length) {

            throw new Error("Invalid storage index!");

        }

        return this.items[index];

    }

    // Get all items
    public getAllItems(): T[] {

        return [...this.items];

    }

}