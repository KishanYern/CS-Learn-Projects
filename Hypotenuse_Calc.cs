using System;

namespace CS_Learn_Projects
{
    class Program
    {
        static void OldMain(string[] args)
        {
            Console.WriteLine("Enter Side 1:");
            int side1 = Convert.ToInt32(Console.ReadLine());
            Console.WriteLine("Enter Side 2:");
            int side2 = Convert.ToInt32(Console.ReadLine());

            double hypotenuse = Math.Sqrt(Math.Pow(side1, 2) + Math.Pow(side2, 2));
            Console.WriteLine("The hypotenuse is: " + hypotenuse);
            Console.ReadKey();
        }
    }
}