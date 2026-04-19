# C# Console Calculator

A simple console calculator written in C#.

## Features

* Basic operations: `+`, `-`, `*`, `/`, `%`, `^`
* Error handling (e.g. division by zero)
* Exit command (`exit`)
* Dynamic operation system using `Dictionary` and lambda expressions

## Technologies Used

* C#
* .NET
* Dictionary
* Lambda expressions (`Func<>`)
* Exception handling (`try/catch`)

## How It Works

The calculator uses a dictionary to store operations:

```csharp
Dictionary<string, Func<double, double, double>>
```

Each operator (like `+`, `-`, `*`) is mapped to a function.

## How to Run

1. Open the project in Visual Studio
2. Press `F5` to run

## Example

```
Available operations: + - * / % ^ (type exit to quit)

Enter operation: +
Enter first number: 5
Enter second number: 3

Result: 8
```

## Project Structure

* `CalculatorLogic` — handles calculations
* `CalculatorUI` — handles user input/output
* `Program` — entry point

## Author

Beginner C# project for learning purposes
