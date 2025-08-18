# C# Program Structure - A Beginner's Guide

I Tiffany Welcome you to learning C#(Drum roll🥁🥁)😂😂😂! 
This guide will walk you through the basic structure of a C# program, starting with the simplest example and building up your understanding step by step.

## What is a C# Program?

A program is a set of instructions written in a specific programming language that tells the computer what to do. Every C# program follows a specific structure that makes it organized and easy to understand.

## Your First C# Program: Hello World

Let's start with the most famous programming example - "Hello World"

```csharp
using System;

namespace HelloWorldApp 
{
   class HelloWorld 
   {
      static void Main(string[] args) 
      {
         Console.WriteLine("Hello World");
         Console.ReadKey();
      }
   }
}
```

**Output:**
```
Hello World
```

Don't worry if this looks confusing at first! Let's break it down piece by piece😌😌.

## Breaking Down our Hello World Program

### 1. Using Statements
```csharp
using System;
```
- **What it does:** Tells the program to include the `System` namespace
- **Why we need it:** Gives us access to built-in functions like `Console.WriteLine()`
- **Think of it as:** Importing a toolbox that contains useful tools we want to use

### 2. Namespace Declaration
```csharp
namespace HelloWorldApp 
{
   // Code goes here
}
```
- **What it does:** Creates a container to organize our code
- **Why we need it:** Helps keep related classes grouped together
- **Think of it as:** A folder that holds related files

### 3. Class Declaration
```csharp
class HelloWorld 
{
   // Methods go here
}
```
- **What it does:** Defines a blueprint for our program
- **Why we need it:** C# requires all code to be inside a class
- **Think of it as:** A recipe that contains the instructions (methods)

### 4. Main Method
```csharp
static void Main(string[] args) 
{
   // Program instructions go here
}
```
- **What it does:** This is where your program starts running
- **Why we need it:** Every C# program needs an entry point
- **Think of it as:** The "start here" sign for your program

### 5. Program Statements
```csharp
Console.WriteLine("Hello World");
Console.ReadKey();
```
- `Console.WriteLine()` displays text on the screen
- `Console.ReadKey()` waits for the user to press a key before closing

## The Essential Components of Any C# Program

### 1. Using Directives
```csharp
using System;  // Import the System namespace
using System.Collections.Generic;  // Import collections
```
- Always place these at the top of your file
- They import namespaces containing useful classes and methods

### 2. Namespace (Optional but Recommended)
```csharp
namespace MyFirstApp
{
    // Your classes go here
}
```
- Groups related classes together
- Helps avoid naming conflicts

### 3. Class Declaration (Required)
```csharp
class Program
{
    // Your methods go here
}
```
- Every C# program must have at least one class
- Contains the data and methods your program uses

### 4. Main Method (Required)
```csharp
static void Main(string[] args)
{
    // Your program code goes here
}
```
- The entry point where execution begins
- Must be inside a class
- Program statements are executed line by line from top to bottom

## More Examples to Practice

### Example 1: Simple Calculation
```csharp
using System;

namespace CalculatorApp
{
    class Calculator
    {
        static void Main(string[] args)
        {
            int number1 = 10;
            int number2 = 5;
            int sum = number1 + number2;
            
            Console.WriteLine("The sum is: " + sum);
            Console.ReadKey();
        }
    }
}
```

### Example 2: Getting User Input
```csharp
using System;

namespace UserInputApp
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.Write("What's your name? ");
            string name = Console.ReadLine();
            
            Console.WriteLine("Hello, " + name + "!");
            Console.ReadKey();
        }
    }
}
```

## Important Rules to Remember

### Syntax Rules
- **Case Sensitive:** `Main` is different from `main`
- **Semicolons:** Every statement must end with a semicolon (`;`)
- **Curly Braces:** Use `{` and `}` to group code blocks
- **Indentation:** Use proper indentation to make code readable

### Naming Conventions
- **Classes:** Use PascalCase (e.g., `HelloWorld`, `Calculator`)
- **Methods:** Use PascalCase (e.g., `Main`, `GetUserName`)
- **Variables:** Use camelCase (e.g., `userName`, `totalSum`)
## Official C# Naming Conventions

C# uses specific naming styles to keep code clear and consistent:

- **PascalCase** for type names, namespaces, and all public members.
- **camelCase** for method parameters and local variables.

**Summary of C# Conventions:**

- **Classes/Methods:** `MyClass`, `GetUserName()` (PascalCase)
- **Variables/Parameters:** `userName`, `totalCount` (camelCase)
- **Private fields:** `_userName` (underscore + camelCase)
- **Constants:** `MaxValue` (PascalCase)

> **Note:** Bottom line: Stick with PascalCase and camelCase for C# - it's what the entire C# ecosystem expects! 🙂

## Access Modifiers

Access modifiers control who can see and use your code:

```csharp
class Example
{
    private int secretNumber = 42;    // Only this class can access
    public string publicMessage;      // Anyone can access
    
    public void DisplayMessage()      // Anyone can call this method
    {
        Console.WriteLine("Secret number: " + secretNumber);
    }
}
```

## How to Run Your C# Program

### Using Visual Studio
1. Open Visual Studio
2. Create a new project: **File → New → Project**
3. Choose **Console Application** under **Visual C#**
4. Write your code in the editor
5. Press **F5** or click the **Run** button

### Using Command Line
1. Save your code as `program.cs`
2. Open Command Prompt/Terminal **Ctrl + `*** (Ctrl + backtick)
3. Navigate to your file's location
4. Type: `csc program.cs` (this compiles your code)
5. Type: `program.exe` (this runs your program)

## Best Practices for Beginners

1. **Start Simple:** Begin with basic programs like Hello World
2. **Use Meaningful Names:** Choose clear names for classes and variables
3. **Indent Your Code:** Make it easy to read with proper spacing
4. **Comment Your Code:** Add explanations for complex parts
5. **Practice Regularly:** The more you code, the more natural it becomes

## What's Next?

Now that you understand the basic structure, you're ready to learn about:
- Variables and data types
- Conditional statements (if/else)
- Loops (for, while)
- Methods and functions
- Object-oriented programming concepts

Remember, every programmer started with "Hello World" - you're on the right path😌😌!
