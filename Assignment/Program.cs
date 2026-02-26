namespace Assignment
{
    //class PersonClass{ public string Name; }
    //struct PersonStruct{ public string Name; }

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
        }
    }
}
