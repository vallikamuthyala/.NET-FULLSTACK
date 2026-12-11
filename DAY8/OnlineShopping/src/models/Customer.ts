import { User } from "./User";

import { Product } from "./Product";

import { ShoppingUtils } from "../utils/ShoppingUtils";


export interface Order {

    orderId: string;

    productName: string;

    quantity: number;

    totalAmount: number;

    couponCode?: string;

}


export class Customer extends User {

    private orders: Order[];

    constructor(
        userId: number,
        name: string,
        email: string
    ) {

        super(userId, name, email);

        this.orders = [];

    }

    // Implement abstract method
    public displayRole(): void {

        console.log("User Role: Customer");

    }

    // View available products
    public viewProducts(products: Product[]): void {

        console.log("\n===== AVAILABLE PRODUCTS =====");

        products.forEach(product => {

            product.displayProduct();

        });

    }

    // Method Overloading - Signature 1
    public placeOrder(productName: string): Order;

    // Method Overloading - Signature 2
    public placeOrder(
        productName: string,
        quantity: number
    ): Order;

    // Method Overloading - Signature 3
    public placeOrder(
        productName: string,
        quantity: number,
        couponCode: string
    ): Order;


    // Actual implementation
    public placeOrder(
        productName: string,
        quantity: number = 1,
        couponCode?: string
    ): Order {

        if (quantity <= 0 || !Number.isInteger(quantity)) {

            throw new Error("Quantity must be a positive integer!");

        }

        const priceList: Record<string, number> = {

            "Laptop": 50000,

            "Mobile": 20000,

            "Headphones": 2000

        };

        const price = priceList[productName];

        if (price === undefined) {

            throw new Error("Product not available!");

        }

        const orderId = ShoppingUtils.generateOrderId();

        let totalAmount = ShoppingUtils.calculateTotal(
            price,
            quantity
        );

        if (couponCode) {

            const discount = ShoppingUtils.calculateDiscount(
                totalAmount,
                10
            );

            totalAmount -= discount;

        }

        const order: Order = {

            orderId,

            productName,

            quantity,

            totalAmount,

            couponCode

        };

        this.orders.push(order);

        console.log("\n===== ORDER PLACED SUCCESSFULLY =====");

        console.log(`Order ID     : ${order.orderId}`);

        console.log(`Product      : ${order.productName}`);

        console.log(`Quantity     : ${order.quantity}`);

        console.log(`Total Amount : ₹${order.totalAmount}`);

        if (couponCode) {

            console.log(`Coupon Code  : ${couponCode}`);

            console.log("Discount     : 10%");

        }

        console.log("====================================");

        return order;

    }

    // Display order history
    public viewOrders(): Order[] {

        return [...this.orders];

    }

}