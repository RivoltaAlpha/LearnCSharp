# Introduction to C#

C# (pronounced "C-Sharp") is a simple, modern, general-purpose, object-oriented programming language developed by Microsoft within its .NET initiative led by Anders Hejlsberg.

## Key Characteristics of C#

C# offers a range of features that make it a robust and versatile programming language:

- **Object-Oriented**: Supports classes, inheritance, polymorphism, and encapsulation for modular and reusable code.
- **Type-Safe**: Prevents unsafe memory operations, ensuring secure and reliable applications.
- **Cross-Platform**: Runs on Windows, Linux, and macOS via .NET Core, enabling broad deployment options.
- **Scalable & Maintainable**: Ideal for building large, complex, and maintainable software solutions.
- **Rich Library Support**: Includes extensive built-in libraries for UI, database access, networking, and more.
- **High Performance**: Compiles to Intermediate Language (IL) and executes efficiently on the Common Language Runtime (CLR).

## Who Uses C#?

- **Software & Web Developers**: Ideal for .NET, ASP.NET, and full-stack development
- **Game Developers**: Primary language for Unity 3D
- **Mobile Developers**: Build cross-platform apps with Xamarin
- **AI & Machine Learning**: C# supports ML.NET for AI applications

## Why Learn C#?

- **Versatile**: Used in Web, Mobile, and Game Development
- **Easy to Learn**: Similar to Java & C++
- **Powerful & Secure**: Type-safe and managed by the .NET runtime

## Getting Started with C#

To run C# programs, you need the following tools:

- **.NET SDK**: [Download from dotnet.microsoft.com](https://dotnet.microsoft.com/en-us/)
- **A Code Editor**: VS Code, Visual Studio, or any online compiler

> **Note**: You can use Either code editors 
> Compilation: The written code is converted into Intermediate Language (IL) by the compiler.
> Execution: The IL code runs on the Common Language Runtime (CLR), which executes the program.

## C# Syntax & Basics

Your first code:

```csharp
using System; // Imports System namespace for basic functions

class FirstProgram // Defines a class named Program
{
    static void Main(string[] args) // Entry point of the program
    {
        // Print text hello world to the console
        Console.WriteLine("Hello World!");
    }
}
```

C# programs follow a structured format unlike JS or Python:

```javascript
console.log("hello world");
```

```python
print('hello world')
```

### Comments in C#

```csharp
// This is a single-line comment

/*
 * This is a multi-line comment
 */
```

## C# Variables & Data Types

```csharp
using System;

class DataTypes
{
    static void Main()
    {
        int age = 25;
        string name = "Tiffany";

        Console.WriteLine("Name: " + name);
        Console.WriteLine("Age: " + age);
    }
}
```

### Data Types in C#

| Type   | Size    | Example                |
| ------ | ------- | ---------------------- |
| int    | 4 bytes | `int x = 100;`         |
| double | 8 bytes | `double pi = 3.14;`    |
| char   | 2 bytes | `char letter = 'A';`   |
| string | Varies  | `string name = "C#";`  |
| bool   | 1 byte  | `bool isAlive = true;` |

```csharp
using System;

class Program
{
    static void Main()
    {
        double price = 99.99;
        bool isAvailable = true;

        Console.WriteLine("Price: $" + price);
        Console.WriteLine("In Stock: " + isAvailable);
    }
}
```

## Loops in C#

C# supports various loops:

| Loop Type     | Usage                           |
| ------------- | ------------------------------- |
| for loop      | Known number of iterations      |
| while loop    | Repeats while condition is true |
| do-while loop | Runs at least once              |

```csharp
using System;

class Program
{
    static void Main()
    {
        for (int i = 1; i <= 5; i++)
        {
            Console.WriteLine("Iteration: " + i);
        }
    }
}
```

## C# Functions & Methods

Functions allow reusability

```csharp
using System;

class WritingFunctions
{
    static void Greetings(string name)
    {
        Console.WriteLine("Hello " + name + ", how are you doing??");
    }

    static void Main()
    {
        Greetings("Tiffany");
        Greetings("Mwaniki");
    }
}
```

## OOP in C# (Classes & Objects)

```csharp
class Car
{
    public string Brand;
    public void ShowCarBrand()
    {
        Console.WriteLine("Car Brand: " + Brand);
    }
}

class UseCar
{
    static void Main()
    {
        Car mycar = new Car();
        mycar.Brand = "Audi";
        mycar.ShowCarBrand();
    }
}
```

## C# File Handling (Read & Write)

This will create a file called test.txt in your local directory.

```csharp
using System;
using System.IO;

class Program
{
    static void Main()
    {
        File.WriteAllText("test.txt", "Hello, C#!");
        string content = File.ReadAllText("test.txt");
        Console.WriteLine("File Content: " + content);
    }
}
```
