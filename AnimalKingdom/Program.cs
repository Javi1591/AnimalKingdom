/*
Student Name: Xavier Nazario
COP2360 - Assignment 10
Collaboration Statement: I used the material provided and the Microsoft Learn website.
I used the materials in order to really understand the material. I was having trouble
understanding the textbook this module. I also copy and pasted instructions for my
understanding, hope that is okay. I also left more of my comments in to final submission
for possible feedback please.
https://learn.microsoft.com/en-us/dotnet/csharp/
*/

using System;
using System.Collections.Generic;

        // **** Assignment uses specific instructions ****

namespace AnimalKingdom;

    // STEP 1
    // Base Class
    //  Define Animal abstract base include
    //   A property Name of type string
    //   An abstract method MakeSound() that returns void. This method will be overridden in derived classes to print the sound the animal makes
    //   A virtual method Eat() that prints a general message about eating habits, e.g., "This animal eats food."
    abstract class Animal
    {
        // Use public for all
        // Use virtual void Eat() method
        // Made this nullable to remove an exception CS8618
        public string? Name { get; set; }

        // MakeSound() method
        public abstract void MakeSound();

        // Eat() method
        public virtual void Eat()
        {
            Console.WriteLine("This animal eats food.");
        }
    }

    // STEP 2
    // Derived Classes
    // 3 classes inherited from Animal: Bird, Mammal, Reptile
    //  Override MakeSound()  For example to print a bird-specific sound, e.g., "Chirp".
    //  Optionally, override Eat() to print a bird-specific eating habit, e.g., "This bird eats seeds."
    class Bird : Animal
    {
        // MakeSound() override
        public override void MakeSound()
        {
            Console.WriteLine("Chirp, Chirp!");
        }

        // Eat() override
        public override void Eat()
        {
            Console.WriteLine("This bird eats seeds.");
        }
    }

    class Mammal : Animal
    {
        // MakeSound() override
        public override void MakeSound()
        {
            Console.WriteLine("Grooowwwwwwllll!");
        }

        // Eat() override
        public override void Eat()
        {
            Console.WriteLine("This mammal eats meat.");
        }
    }

    class Reptile : Animal
    {
        // MakeSound() override
        public override void MakeSound()
        {
            Console.WriteLine("Growl, or HSSS!");
        }

        // Eat() override
        public override void Eat()
        {
            Console.WriteLine("This reptile eats meat.");
        }
    }

    // Main method
    //  Use polymorphism here
    class Program
    {
        static void Main(string[] args)
        {
            // STEP 3
            // Define Animal list zoo and instances for Bird, Mammal, Reptile derived classes
            List<Animal> zoo = new List<Animal>
            {
                // Bird instances
                new Bird { Name = "Sparrow" },
                new Bird { Name = "Robin"},
                new Bird { Name = "Parakeet"},

                // Mammal instances
                new Mammal { Name = "Dog" },
                new Mammal { Name = "Bear"},
                new Mammal { Name = "Wolf"},

                // Reptile instances
                new Reptile { Name = "Alligator" },
                new Reptile { Name = "Snake"},
                new Reptile { Name = "Lizard"}
            };

            // Iterate over the collection
            // Use MakeSound() and Eat() on each Animal object
            //  foreach loop
            //  Format accordingly
            foreach (Animal animal in zoo)
            {
                Console.WriteLine($"Animal: {animal.Name}");
                animal.MakeSound();
                animal.Eat();
                Console.WriteLine();
            }
        }
    }


