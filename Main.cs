using System;
using System.Collections.Generic;
using System.Text;

namespace Calculator
{
    public class Start
    {
        static void Main(string[] args)
        {
            Console.Title = "Super Mega Calculator";
            bool isRun = true;

            while (isRun)
            {
                Console.WriteLine("You can choose 4 operations: \n1. Sum - сложение" +
                            "\n2. Subtraction - вычитание\n3. Multiplication - умножение\n4. Division - деление\n\n0. Exit\n");
                string choice = Console.ReadLine();


                Operations operations = new Operations();


                
                switch (choice)
                {
                    case "0":
                        isRun = false;
                        break;
                    case "1":
                        operations.Sum();
                        break;
                    case "2":
                        operations.Subtraction();
                        break;
                    case "3":
                        operations.Multiplication();
                        break;
                    case "4":
                        operations.Division();
                        break;
                    default:
                        Console.WriteLine("Invalid command. Please try again");
                        Console.ReadKey();
                        break;
                    
                }
                Console.Clear();
            } 
        }
    }
}