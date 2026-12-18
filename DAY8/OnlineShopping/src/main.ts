// Import classes
import { Admin } from "./models/Admin";

import { Customer, Order } from "./models/Customer";

import { Product } from "./models/Product";

import { Storage } from "./generics/Storage";

import { ShoppingUtils } from "./utils/ShoppingUtils";


// ========================================
// 1. CREATE ADMIN
// ========================================

console.log("\n========== ADMIN DETAILS ==========");

const admin = new Admin(
    1,
    "Vallika",
    "vallika@gmail.com"
);

admin.login();

admin.displayRole();


// ========================================
// 2. CREATE PRODUCTS
// ========================================

console.log("\n========== PRODUCT MANAGEMENT ==========");

const laptop = new Product(
    101,
    "Laptop",
    50000
);

const mobile = new Product(
    102,
    "Mobile",
    20000
);

const headphones = new Product(
    103,
    "Headphones",
    2000
);


// ========================================
// 3. ADMIN ADD PRODUCTS
// ========================================

admin.addProduct(laptop);

admin.addProduct(mobile);

admin.addProduct(headphones);


// ========================================
// 4. VIEW PRODUCTS
// ========================================

const availableProducts = admin.getProducts();

availableProducts.forEach(product => {

    product.displayProduct();

});


// ========================================
// 5. UPDATE PRODUCT
// ========================================

console.log("\n========== UPDATE PRODUCT ==========");

admin.updateProduct(
    102,
    "Smartphone",
    25000
);


// ========================================
// 6. DELETE PRODUCT
// ========================================

console.log("\n========== DELETE PRODUCT ==========");

admin.deleteProduct(103);


// ========================================
// 7. CREATE CUSTOMER
// ========================================

console.log("\n========== CUSTOMER DETAILS ==========");

const customer = new Customer(
    2,
    "Vamsi",
    "vamsi@gmail.com"
);

customer.login();

customer.displayRole();


// ========================================
// 8. CUSTOMER VIEW PRODUCTS
// ========================================

console.log("\n========== CUSTOMER VIEW PRODUCTS ==========");

customer.viewProducts(admin.getProducts());


// ========================================
// 9. CUSTOMER PLACE ORDERS
// ========================================

console.log("\n========== PLACE ORDERS ==========");

// Method Overloading - Example 1

const order1 = customer.placeOrder("Laptop");


// Method Overloading - Example 2

const order2 = customer.placeOrder(
    "Mobile",
    2
);


// Method Overloading - Example 3

const order3 = customer.placeOrder(
    "Headphones",
    2,
    "SAVE10"
);


// ========================================
// 10. GENERIC STORAGE
// ========================================

console.log("\n========== GENERIC STORAGE ==========");


// Product Storage

const productStorage = new Storage<Product>();

admin.getProducts().forEach(product => {

    productStorage.addItem(product);

});

console.log("\nStored Products:");

productStorage.getAllItems().forEach(product => {

    console.log(product.getProductName());

});


// Customer Storage

const customerStorage = new Storage<Customer>();

customerStorage.addItem(customer);

console.log("\nStored Customers:");

customerStorage.getAllItems().forEach(customer => {

    console.log(customer.name);

});


// Order Storage

const orderStorage = new Storage<Order>();

orderStorage.addItem(order1);

orderStorage.addItem(order2);

orderStorage.addItem(order3);

console.log("\nStored Orders:");

orderStorage.getAllItems().forEach(order => {

    console.log(order.orderId);

});


// ========================================
// 11. NAMESPACE UTILITIES
// ========================================

console.log("\n========== SHOPPING UTILITIES ==========");

const total = ShoppingUtils.calculateTotal(
    1000,
    3
);

console.log("Total Amount: ₹" + total);


const discount = ShoppingUtils.calculateDiscount(
    total,
    10
);

console.log("Discount: ₹" + discount);


console.log(
    "Final Amount: ₹" + (total - discount)
);


console.log(
    "Generated Order ID: " +
    ShoppingUtils.generateOrderId()
);


// ========================================
// 12. ORDER HISTORY
// ========================================

console.log("\n========== CUSTOMER ORDER HISTORY ==========");

customer.viewOrders().forEach(order => {

    console.log(
        `${order.orderId} | ${order.productName} | ₹${order.totalAmount}`
    );

});


console.log("\n========== APPLICATION COMPLETED ==========");