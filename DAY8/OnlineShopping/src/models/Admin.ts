import { User } from "./User";

import { Product } from "./Product";

import { ProductOperations } from "../interfaces/ProductOperations";


export class Admin extends User implements ProductOperations {

    private products: Product[];

    constructor(
        userId: number,
        name: string,
        email: string
    ) {

        super(userId, name, email);

        this.products = [];

    }

    // Implementing abstract method
    public displayRole(): void {

        console.log("User Role: Administrator");

    }

    // Add product
    public addProduct(product: Product): void {

        this.products.push(product);

        console.log(
            `${product.getProductName()} added successfully!`
        );

    }

    // Update product
    public updateProduct(
        productId: number,
        productName: string,
        price: number
    ): void {

        const product = this.products.find(
            p => p.getProductId() === productId
        );

        if (product) {

            product.setProductName(productName);

            product.setPrice(price);

            console.log("Product updated successfully!");

        } else {

            console.log("Product not found!");

        }

    }

    // Delete product
    public deleteProduct(productId: number): void {

        const index = this.products.findIndex(
            p => p.getProductId() === productId
        );

        if (index !== -1) {

            const deletedProduct = this.products.splice(index, 1);

            console.log(
                `${deletedProduct[0].getProductName()} deleted successfully!`
            );

        } else {

            console.log("Product not found!");

        }

    }

    // Return products
    public getProducts(): Product[] {

        return [...this.products];

    }

    // Demonstrate protected access
    protected adminMessage(): void {

        console.log("Admin has full product management access.");

    }

}