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
        }
    }
}
