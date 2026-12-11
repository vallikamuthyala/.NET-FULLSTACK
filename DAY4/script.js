// =============================================
// STUDENT INFORMATION MANAGEMENT APPLICATION
// =============================================

// Helper function for displaying output
const outputElement = document.getElementById("output");
const studentInfoElement = document.getElementById("studentInfo");

let outputText = "";

function log(message = "") {
    console.log(message);
    outputText += String(message) + "\n";
}

function section(title) {
    log("\n========== " + title + " ==========");
}


// =============================================
// 1. JAVASCRIPT INTRODUCTION AND TOKENS
// =============================================

function demonstrateTokens() {

    section("1. JAVASCRIPT TOKENS");

    // Identifier
    const studentName = "Ananya";

    // Keyword
    const studentAge = 20;

    // Literal
    const isEnrolled = true;

    // Operator
    let totalMarks = 80 + 15;

    // Separators
    // ; ( ) { } , are examples of separators.

    // Single-line comment

    /*
       Multi-line comment
       JavaScript ignores comments during execution.
    */

    log("Student Name: " + studentName);

    log("Student Age: " + studentAge);

    log("Enrollment Status: " + isEnrolled);

    log("Total Marks: " + totalMarks);

    log("Keywords: const, let, var, function");

    log("Operators: +, -, *, /, =");

    log("Separators: ; ( ) { } ,");
}


// =============================================
// 2. VARIABLES - VAR, LET AND CONST
// =============================================

function demonstrateVariables() {

    section("2. VARIABLES");

    // VAR
    var department = "Computer Science";

    department = "Artificial Intelligence";

    // Redeclaration is allowed with var.
    var department = "AI & DS";

    log("VAR Department: " + department);


    // LET
    let semester = 7;

    semester = 8;

    log("LET Semester: " + semester);


    // CONST
    const college = "ABC Engineering College";

    log("CONST College: " + college);


    // Updating object property declared with const
    const student = {
        name: "Ananya",
        city: "Vijayawada"
    };

    student.city = "Gudlavalleru";

    log("Updated Student City: " + student.city);

    log("var: Can be reassigned and redeclared.");

    log("let: Can be reassigned but not redeclared in the same scope.");

    log("const: Cannot be reassigned or redeclared.");
}


// =============================================
// 3. HOISTING
// =============================================

function demonstrateHoisting() {

    section("3. HOISTING");


    // VAR HOISTING

    log("Var before assignment: " + hoistedVar);

    var hoistedVar = "Hello JavaScript";

    log("Var after assignment: " + hoistedVar);


    // LET HOISTING

    try {

        log(hoistedLet);

    } catch (error) {

        log("LET Error: " + error.name);

    }

    let hoistedLet = "LET initialized successfully";

    log("LET after declaration: " + hoistedLet);


    // CONST HOISTING

    try {

        log(hoistedConst);

    } catch (error) {

        log("CONST Error: " + error.name);

    }

    const hoistedConst = "CONST initialized successfully";

    log("CONST after declaration: " + hoistedConst);

}


// =============================================
// 4. JAVASCRIPT DATA TYPES
// =============================================

function demonstrateDataTypes() {

    section("4. DATA TYPES");


    // Number
    const numberValue = 20;

    // String
    const stringValue = "Ananya";

    // Boolean
    const booleanValue = true;

    // Undefined
    let undefinedValue;

    // Null
    const nullValue = null;

    // BigInt
    const bigIntValue = 9007199254740993n;

    // Symbol
    const symbolValue = Symbol("studentKey");

    // Object
    const objectValue = {
        name: "Ananya",
        course: "B.Tech AI & DS"
    };


    log("Number: " + numberValue +
        " | Type: " + typeof numberValue);

    log("String: " + stringValue +
        " | Type: " + typeof stringValue);

    log("Boolean: " + booleanValue +
        " | Type: " + typeof booleanValue);

    log("Undefined: " + undefinedValue +
        " | Type: " + typeof undefinedValue);

    log("Null: " + nullValue +
        " | Type: " + typeof nullValue);

    log("BigInt: " + bigIntValue +
        " | Type: " + typeof bigIntValue);

    log("Symbol: " + symbolValue.toString() +
        " | Type: " + typeof symbolValue);

    log("Object: " + JSON.stringify(objectValue) +
        " | Type: " + typeof objectValue);

    log('Note: typeof null returns "object" in JavaScript.');

}


// =============================================
// 5. ARRAYS AND BUILT-IN FUNCTIONS
// =============================================

function demonstrateArrays() {

    section("5. ARRAY BUILT-IN FUNCTIONS");


    // Array containing 10 student names

    const students = [
        "Ananya",
        "Rahul",
        "Priya",
        "Kiran",
        "Sneha",
        "Arjun",
        "Divya",
        "Manoj",
        "Keerthi",
        "Vamsi"
    ];

    let names;

    log("Original Array: " + JSON.stringify(students));


    // 1. PUSH()

    names = students.slice();

    names.push("Sanjay");

    log("Push: " + JSON.stringify(names));


    // 2. POP()

    names = students.slice();

    let removedLast = names.pop();

    log("Pop Removed: " + removedLast);

    log("After Pop: " + JSON.stringify(names));


    // 3. SHIFT()

    names = students.slice();

    let removedFirst = names.shift();

    log("Shift Removed: " + removedFirst);

    log("After Shift: " + JSON.stringify(names));


    // 4. UNSHIFT()

    names = students.slice();

    names.unshift("Akhila");

    log("Unshift: " + JSON.stringify(names));


    // 5. SLICE()

    let slicedNames = students.slice(2, 5);

    log("Slice: " + JSON.stringify(slicedNames));

    log("Original After Slice: " + JSON.stringify(students));


    // 6. SPLICE()

    names = students.slice();

    let removedNames = names.splice(2, 2, "Pooja", "Teja");

    log("Splice Removed: " + JSON.stringify(removedNames));

    log("After Splice: " + JSON.stringify(names));


    // 7. INDEXOF()

    log("Index Of Sneha: " + students.indexOf("Sneha"));


    // 8. INCLUDES()

    log("Includes Arjun: " + students.includes("Arjun"));


    // 9. JOIN()

    log("Join: " + students.join(" | "));


    // 10. CONCAT()

    let newStudents = students.concat(["Pooja", "Teja"]);

    log("Concat: " + JSON.stringify(newStudents));


    // 11. REVERSE()

    names = students.slice();

    names.reverse();

    log("Reverse: " + JSON.stringify(names));


    // 12. SORT()

    names = students.slice();

    names.sort();

    log("Sort: " + JSON.stringify(names));


    // 13. FOREACH()

    log("ForEach Student List:");

    students.forEach(function(name, index) {

        log((index + 1) + ". " + name);

    });


    // 14. MAP()

    let uppercaseNames = students.map(function(name) {

        return name.toUpperCase();

    });

    log("Map: " + JSON.stringify(uppercaseNames));


    // 15. FILTER()

    let filteredNames = students.filter(function(name) {

        return name.toLowerCase().includes("a");

    });

    log("Filter: " + JSON.stringify(filteredNames));


    // 16. FIND()

    let foundStudent = students.find(function(name) {

        return name.length > 5;

    });

    log("Find: " + foundStudent);

}


// =============================================
// STUDENT INFORMATION DISPLAY
// =============================================

function displayStudentInformation() {

    const student = {

        name: "Ananya",

        rollNumber: "AI&DS-027",

        course: "B.Tech AI & DS",

        year: "Final Year",

        email: "ananya@example.com"

    };


    studentInfoElement.innerHTML = `

        <div class="student-item">

            <strong>Name:</strong><br>

            ${student.name}

        </div>


        <div class="student-item">

            <strong>Roll Number:</strong><br>

            ${student.rollNumber}

        </div>


        <div class="student-item">

            <strong>Course:</strong><br>

            ${student.course}

        </div>


        <div class="student-item">

            <strong>Year:</strong><br>

            ${student.year}

        </div>


        <div class="student-item">

            <strong>Email:</strong><br>

            ${student.email}

        </div>

    `;

}


// =============================================
// RUN ALL JAVASCRIPT DEMONSTRATIONS
// =============================================

function runAllDemonstrations() {

    outputText = "";

    demonstrateTokens();

    demonstrateVariables();

    demonstrateHoisting();

    demonstrateDataTypes();

    demonstrateArrays();

    outputElement.textContent = outputText;

    console.log("\nAll demonstrations completed.");

}


// Display student details
displayStudentInformation();


// Button click event
document.getElementById("runButton")
    .addEventListener("click", runAllDemonstrations);


// Execute automatically
runAllDemonstrations();