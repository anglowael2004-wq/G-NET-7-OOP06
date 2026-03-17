using System.Collections.Generic;

namespace ConsoleApp4
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region question1
            //What is abstraction in OOP? How is it different from encapsulation?
            //Abstraction in OOP is the concept of hiding the complex implementation details of a system and exposing only the necessary features to the user. It allows developers to focus on what an object does rather than how it does it. Abstraction is achieved through abstract classes and interfaces.
            //Encapsulation, on the other hand, is the concept of bundling data and methods that operate on that data within a single unit, such as a class. It restricts direct access to some of an object's components, which can prevent the accidental modification of data. Encapsulation is achieved through access modifiers like private, protected, and public.
            #endregion
            #region question2
            //What is the difference between an abstract class and an interface? Give at least four differences.When would you choose one over the other?
            //1. An abstract class can have both abstract and non-abstract methods, while an interface can only have abstract methods (until C# 8.0, which introduced default implementations in interfaces).
            //2. An abstract class can have fields and constructors, while an interface cannot have fields or constructors.
            //3. A class can inherit
            //4. An abstract class can provide a common base for related classes, while an interface is more suitable for defining a contract that multiple unrelated classes can implement

            #endregion
            #region question3
            // NO
            #endregion
            #region question4
            //1_a) What is a partial class? Why would a developer split Calculator into two files
            //Partial classes in C# allow a class definition to be split across multiple files. This can be useful for organizing code, especially when working on large projects or when multiple developers are collaborating on the same class. By splitting the Calculator class into two files, developers can work on different aspects of the class without interfering with each other's code. For example, one file could contain the implementation of basic arithmetic operations, while another file could contain more complex functions or utility methods related to the Calculator class.
            //2_What is a partial method? What happens if the OnCalculated() implementation in Calculator.Logging.cs is deleted — will the code still compile? Why?
            //A partial method is a method that is declared in one part of a partial class and can be implemented in another part of the same class. If the implementation of the OnCalculated() method in Calculator.Logging.cs is deleted, the code will still compile because partial methods are optional. If a partial method is declared but not implemented, it will simply be ignored by the compiler, and any calls to that method will have no effect. This allows developers to define hooks or extension points in their code without requiring an implementation, which can be useful for scenarios like logging or event handling where the implementation may not always be necessary.
            //3_What is an extension method? What are the three rules for writing one?
            //An extension method is a static method that allows you to add new functionality to existing types without modifying their source code. The three rules for writing an extension method are:
            //4_20
            #endregion
            #region PART two
            //Standerticke s= new Standerticke("ahmed",50000m,"A1");
            //Vipticket v = new Vipticket("mohamed", 100000m, true ,5000);
            //Imaxticket i = new Imaxticket("anglo", 555555m, false);
            //s.book();
            //v.book();
            //i.book();
            //Cinema c= new Cinema();
            //c.open();
            //c.AddTicket(s);
            //c.AddTicket(v);
            //c.AddTicket(i);
            //c.printTickets();
            //Ticket[] ARR = { s, v, i };
            //foreach (var t in ARR)
            //{
            //    Console.WriteLine(t.calculatePrice());
            //    Console.WriteLine(t.GetTicketInfo());
            //}
            //c.close();
            #endregion
        }
    }
} 