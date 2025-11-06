# Assignment 10 – Animal Kingdom Polymorphism (C#)

A C# console application that demonstrates **inheritance**, **abstraction**, and **polymorphism** through an `Animal` base class and multiple derived classes (`Bird`, `Mammal`, and `Reptile`).  
This assignment showcases how abstract and virtual methods allow derived classes to implement specialized behaviors while maintaining a shared interface.

---

## Description
The program defines an abstract base class `Animal` that includes:
- A public `Name` property.
- An abstract method `MakeSound()` implemented differently by each subclass.
- A virtual method `Eat()` that can be overridden for customized eating habits.

Three subclasses (`Bird`, `Mammal`, and `Reptile`) override these methods to produce unique output.  
The `Main()` method uses **polymorphism** by storing all animal objects in a single `List<Animal>` and iterating through it to call `MakeSound()` and `Eat()` dynamically.

---

## Features
- Demonstrates object-oriented programming principles:
  - **Abstraction** – via the abstract base class `Animal`.  
  - **Inheritance** – `Bird`, `Mammal`, and `Reptile` derive from `Animal`.  
  - **Polymorphism** – base-class references call subclass implementations.
- Uses a strongly-typed list to manage multiple object types.
- Encapsulates unique sounds and eating habits for each animal type.
- Outputs formatted results including animal name, sound, and diet.

---

## Core Logic
1. Define an abstract base class `Animal` with:
   - `Name` property (nullable string).
   - `abstract void MakeSound()` – implemented differently in each subclass.
   - `virtual void Eat()` – provides a default message, overridden as needed.
2. Create derived classes:
   - **Bird:** “Chirp, Chirp!” / “This bird eats seeds.”
   - **Mammal:** “Grooowwwwwwllll!” / “This mammal eats meat.”
   - **Reptile:** “Growl, or HSSS!” / “This reptile eats meat.”
3. Instantiate multiple objects from each subclass.
4. Store all instances in a single `List<Animal>`.
5. Use a `foreach` loop to call `MakeSound()` and `Eat()` on each object polymorphically.

---

## Input & Output
- No user input required.  
- Outputs each animal’s name, sound, and eating habit sequentially.

---

## Build & Run

### Requirements
- .NET 6.0 SDK or newer

### Execution
Run from Visual Studio or the command line:
```bash
dotnet run
