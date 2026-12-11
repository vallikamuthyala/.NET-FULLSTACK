export class Product {

    private productId: number;
    private productName: string;
    private price: number = 0;

    constructor(
        productId: number,
        productName: string,
        price: number
    ) {

        this.productId = productId;
        this.productName = productName;

        this.setPrice(price);

    }

    // Getter for product ID
    public getProductId(): number {

        return this.productId;

    }

    // Getter for product name
    public getProductName(): string {

        return this.productName;

    }

    // Setter for product name
    public setProductName(productName: string): void {

        this.productName = productName;

    }

    // Getter for price
    public getPrice(): number {

        return this.price;

    }

    // Setter for price with validation
    public setPrice(price: number): void {

        if (price < 0) {

            throw new Error("Product price cannot be negative!");

        }

        this.price = price;

    }

    // Display product details
    public displayProduct(): void {

        console.log("--------------------------------");

        console.log(`Product ID   : ${this.productId}`);

        console.log(`Product Name : ${this.productName}`);

        console.log(`Price        : ₹${this.price}`);

        console.log("--------------------------------");

    }

}