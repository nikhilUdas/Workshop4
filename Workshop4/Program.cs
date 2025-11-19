using System;

namespace CSharpTasks
{
    internal class Program
    {
        static void Main(string[] args)
        {
            // ---------------- Task 1 ----------------
            Console.WriteLine("----- Task 1: Class, Object & Fields -----");

            Student student1 = new Student();
            Student student2 = new Student();

            // Assign instance fields
            student1.Name = "Nikhil Udas";
            student1.Age = 21;
            student1.Email = "nikhil@example.com";

            student2.Name = "Himanshu";
            student2.Age = 20;
            student2.Email = "himanshu@example.com";

            // Display instance fields
            Console.WriteLine($"Student 1: {student1.Name}, {student1.Age}, {student1.Email}");
            Console.WriteLine($"Student 2: {student2.Name}, {student2.Age}, {student2.Email}");

            // Display static field
            Console.WriteLine($"College Name: {Student.CollegeName}");

            // ---------------- Task 2 ----------------
            Console.WriteLine("\n----- Task 2: Methods & Return Types -----");
            Calculator calc = new Calculator();
            calc.PrintWelcome();

            int sum = calc.Add(10, 20);
            Console.WriteLine($"Addition: {sum}");

            int product1 = calc.Multiply(5, 4);
            int product2 = calc.Multiply(6); // uses default value
            Console.WriteLine($"Multiplication 1: {product1}");
            Console.WriteLine($"Multiplication 2 (default param): {product2}");

            // ---------------- Task 3 ----------------
            Console.WriteLine("\n----- Task 3: Parameter Types -----");
            ParameterDemo demo = new ParameterDemo();

            int number = 15;
            demo.Increase(ref number);
            Console.WriteLine($"After Increase (ref): {number}");

            demo.GetFullName(out string fullname);
            Console.WriteLine($"Full Name (out): {fullname}");

            int totalSum = demo.SumAll(1, 2, 3, 4, 5);
            Console.WriteLine($"Sum All (params): {totalSum}");

            // ---------------- Task 4 ----------------
            Console.WriteLine("\n----- Task 4: Constructors -----");
            Player player1 = new Player(); // Default constructor
            Player player2 = new Player("Lionel", 5, 100); // Parameterized constructor

            // Display player2 fields
            Console.WriteLine($"Player 2: {player2.PlayerName}, {player2.Level}, {player2.Health}");

            // ---------------- Task 5 ----------------
            Console.WriteLine("\n----- Task 5: Enums and Records -----");
            Console.Write("Enter a day: ");
            string inputDay = Console.ReadLine() ?? ""; // Handle possible null

            DayType dayType = (inputDay.ToLower() == "friday" || inputDay.ToLower() == "saturday") 
                ? DayType.Weekend 
                : DayType.Weekday;
            Console.WriteLine($"It is: {dayType}");

            Book book1 = new Book("C# Basics", "Author A", 250);
            Book book2 = book1 with { title = "Advanced C#", price = 300 };

            Console.WriteLine($"Book1: {book1}");
            var (title, author, price) = book2;
            Console.WriteLine($"Book2 Deconstructed: Title={title}, Author={author}, Price={price}");

            // ---------------- Task 6 ----------------
            Console.WriteLine("\n----- Task 6: Debugging -----");
            Console.Write("Enter marks: ");
            string marksInput = Console.ReadLine() ?? "";
            Console.Write("Enter total: ");
            string totalInput = Console.ReadLine() ?? "";

            // TryParse to prevent errors
            bool isMarksValid = int.TryParse(marksInput, out int marks);
            bool isTotalValid = int.TryParse(totalInput, out int total);

            if (!isMarksValid || !isTotalValid || total == 0)
            {
                Console.WriteLine("Invalid input! Total cannot be zero and inputs must be integers.");
            }
            else
            {
                // Breakpoint 1: before calculation
                double percentage = (double)marks / total * 100; // Correct calculation
                // Breakpoint 2: after calculation
                Console.WriteLine($"Percentage: {percentage}%");
                
                /*
  My Observations:
  1. When I first ran the program without casting, the output was wrong. For example, if marks = 45 and total = 50,
     it showed 0 instead of 90. This happened because both 'marks' and 'total' were integers, and integer division
     removes the decimal part.
  2. I fixed it by casting 'marks' to double: (double)marks / total * 100. After this, the program gave the correct percentage.
  3. Setting breakpoints before and after the calculation helped me see the values of 'marks', 'total', and 'percentage',
     which made it easier to understand why the first output was incorrect.
  4. Using TryParse was important because it prevented the program from crashing when the user entered invalid data.
  5. Overall, I learned that I must always consider data types and possible null or invalid inputs when doing calculations.
  */
                /*
                 
                 
Task 7: Research Activity

Part 1: Constructors in Software Development
--------------------------------------------------
From my research, I found that constructors are special functions inside a class 
that run automatically when an object is created. Their main purpose is to set up 
the object correctly by giving initial values to its fields. This makes programs 
more reliable because it avoids problems caused by using objects that are not 
properly initialized. It also makes the code easier to maintain since all the setup 
work is handled in one place.

Real-world examples:

1. Bank Account System:
   A constructor can set up details like account number, account holder information, and starting balance as soon as a new account object is created.

2. E-Commerce Product Object:
   A Product class can use a constructor to assign the product name, price, and stock level, ensuring no product is created with missing information.

3. Smart Home Devices:
   For devices like a smart thermostat, a constructor can initialize the device ID, default temperature, and connection status during object creation.

Resources:
  Microsoft : https://learn.microsoft.com/en-us/dotnet/csharp/programming-guide/classes-and-structs/constructors
  GeeksforGeeks: https://www.geeksforgeeks.org/c-sharp/constructors-c-sharp/


Part 2: OOP Principle - Encapsulation
--------------------------------------------------
Encapsulation means keeping the inner workings of a class hidden while allowing access only through
public methods or properties. This helps protect an object’s data and makes the code more secure and
easier to maintain.

Classes and Objects:

A class acts as a template that defines attributes, functions, and behaviors.

An object is created from a class and contains its own set of data and actions.
Example: A Car class describes general car features, while a myCar object stores actual values like model and color.

Examples of Encapsulation:

1.Bank Account System:
   The account balance is kept private, and only the Deposit() and Withdraw() methods can change it. This ensures the balance cannot be modified in unsafe ways.

2. Student Management System:
   Student grades are stored privately. Methods like UpdateGrade() and GetGrade() provide safe and controlled access to the grade information.

Resources:
  Microsoft : https://learn.microsoft.com/en-us/dotnet/csharp/fundamentals/tutorials/oop
  GeeksforGeeks: https://www.geeksforgeeks.org/c-sharp/encapsulation-in-c-sharp/
*/

            }
        }
    }
}
