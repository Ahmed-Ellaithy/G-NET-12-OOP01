namespace Assignment
{
    //class PersonClass{ public string Name; }
    //struct PersonStruct{ public string Name; }


    //part1 : Q2
    //class Car
    //{
    //    public string Model;   // accessible
    //    private double Price;  // not accessible outside
    //    public void SetPrice(double p){ Price = p; }
    //    public void Print(){ Console.WriteLine(Model + " - " + Price); }
    //}






    //part2 : Movie Ticket Booking System
    //enum TicketType { Standard, VIP, IMAX }
    //struct Seat
    //{
    //    public char Row;
    //    public int Number;
    //    public Seat(char row, int number)
    //    {
    //        Row = row;
    //        Number = number;
    //    }
    //    public override string ToString()
    //    {
    //        return Row.ToString() + Number;
    //    }
    //}
    //class Ticket
    //{
    //    public string MovieName;
    //    public TicketType Type;
    //    public Seat Seat;
    //    private double Price;
    //    public Ticket(string movieName, TicketType type, Seat seat, double price)
    //    {
    //        MovieName = movieName;
    //        Type = type;
    //        Seat = seat;
    //        Price = price;
    //    }
    //    public Ticket(string movieName)
    //        : this(movieName, TicketType.Standard, new Seat('A', 1), 50)
    //    {
    //    }
    //    public double CalcTotal(double taxPercent)
    //    {
    //        return Price + (Price * taxPercent / 100);
    //    }
    //    public void ApplyDiscount(ref double discountAmount)
    //    {
    //        if (discountAmount > 0 && discountAmount <= Price)
    //        {
    //            Price -= discountAmount;
    //            discountAmount = 0;
    //        }
    //    }
    //    public void PrintTicket()
    //    {
    //        Console.WriteLine("Movie    : " + MovieName);
    //        Console.WriteLine("Type     : " + Type);
    //        Console.WriteLine("Seat     : " + Seat);
    //        Console.WriteLine("Price    : " + Price.ToString("F2"));
    //    }
    //}



    internal class Program
    {
        static void Main(string[] args)
        {
            //  Console.WriteLine("Hello, World!");

            //Part 1
            #region Q1 
            /// Q1 : Explain with code example how class and struct behave differently 

            // class is reference type and struct is value type
            // class stored in heap and struct stored in stack
            // class support inheritance and struct does not support inheritance
            //ex-with code
            //PersonClass p1 = new PersonClass();
            //p1.Name = "Ahmed";
            //PersonClass p2 = p1; // Reference
            //p2.Name = "Ali";
            //Console.WriteLine(p1.Name); // Output: Ali --same reference
            //PersonStruct s1;
            //s1.Name = "Ahmed";

            //PersonStruct s2 = s1;  // value
            //s2.Name = "Ali";
            //Console.WriteLine(s1.Name); // Output: Ahmed  --different value

            #endregion


            #region Q2
            //Q2 : Explain the difference between public and private access modifiers with an example
            // public : accessible from anywhere in the code
            // private : accessible only inside the same class or struct
            // Car c = new Car();
            // c.Model = "BMW"; // accessible
            //// c.Price = 1000; // Error: Price is private and cannot be accessed outside the class
            // c.SetPrice(1000);
            // c.Print();
            #endregion


            #region Q3
            // Q3 : Describe the steps to create and use a class library in Visual Studio.

            // Create New Project , select Class Library template, give it a name and click Create.
            // Add your class and methods , build the project to generate the DLL file.
            // In your main project, right-click on References, select Add Reference, and browse to the DLL file of your class library.
            // Use it with using LibraryNamespace; and create an instance of the class to call its methods.

            #endregion


            #region Q4
            //Q4 : What is a class library? Why do we use class libraries?

            // class library is a project that contains reusable classes and methods that can be used in multiple applications
            // why to use it : code reuse , better organization , separation of concerns , easier maintenance 
            #endregion



            //part2 : Movie Ticket Booking System

            //1-ticket type : enums are better **fixed set of related constants / better readability / type safety**
            //2-seat location : struct is better **small data / represent a value / better performance **

            //Console.Write("Enter Movie Name: ");
            //string movie = Console.ReadLine();
            //Console.Write("Enter Ticket Type (0 = Standard , 1 = VIP , 2 = IMAX ): ");
            //TicketType type = (TicketType)int.Parse(Console.ReadLine());
            //Console.Write("Enter Seat Row (A, B, C...): ");
            //char row = char.Parse(Console.ReadLine());
            //Console.Write("Enter Seat Number: ");
            //int number = int.Parse(Console.ReadLine());
            //Console.Write("Enter Price: ");
            //double price = double.Parse(Console.ReadLine());
            //Console.Write("Enter Discount Amount: ");
            //double discount = double.Parse(Console.ReadLine());
            //Seat seat = new Seat(row, number);
            //Ticket ticket = new Ticket(movie, type, seat, price);
            //Console.WriteLine("\n===== Ticket Info =====");
            //ticket.PrintTicket();
            //Console.WriteLine("Total (14% tax) : " + ticket.CalcTotal(14).ToString("F2"));
            //Console.WriteLine("\n===== After Discount =====");
            //Console.WriteLine("Discount Before : " + discount.ToString("F2"));
            //ticket.ApplyDiscount(ref discount);
            //Console.WriteLine("Discount After  : " + discount.ToString("F2"));
            //ticket.PrintTicket(); 

        }
    }
}
