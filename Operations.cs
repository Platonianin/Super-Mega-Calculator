using System;

namespace Calculator
{
    public class Operations
    {
        public void Sum()
        {
            Console.WriteLine("How much numbers?");
            int countSum = Convert.ToInt32(Console.ReadLine());
            double resultSum = 0;
            if (countSum > 2)
            {
                double[] numberSum = new double[countSum];
                for (int i = 0; i < countSum; i++)
                {
                    Console.Write($"Enter number {i + 1}: ");
                    numberSum[i] = Convert.ToInt32(Console.ReadLine());
                    resultSum += numberSum[i];
                }
            }
            else if (countSum == 2)
            {
                Console.Write("Enter first term: ");
                double term1 = Convert.ToDouble(Console.ReadLine());
                Console.Write("Enter second term: ");
                double num2 = Convert.ToDouble(Console.ReadLine());
                resultSum = term1 + num2;
            }
            else if (countSum < 2)
            {
                Console.WriteLine("You must enter at least two term");
            }
            Console.WriteLine($"The result is {resultSum}");
            Console.ReadKey();

        }

        public void Subtraction()
        {
            Console.Write("Entar your minuend: ");
            double minuend = Convert.ToDouble(Console.ReadLine());
            Console.WriteLine("How much subtrahends?");
            int countSub = Convert.ToInt32(Console.ReadLine());
            double resultSub = minuend;

            if (countSub > 1)
            {
                double[] numberDiv = new double[countSub];
                for (int i = 0; i < numberDiv.Length; i++)
                {
                    Console.WriteLine($"Enter number{i + 1}: ");
                    numberDiv[i] = Convert.ToDouble(Console.ReadLine());
                    resultSub = resultSub - numberDiv[i];
                }
            }
            else if (countSub == 1)
            {
                Console.Write("Enter your subtrahend: ");
                double subtrahend = Convert.ToDouble(Console.ReadLine());
                resultSub = resultSub - subtrahend;
            }

            else if (countSub < 1)
            {
                Console.WriteLine("You must enter at least one subtrahend");
            }
            Console.WriteLine($"The result is {resultSub}");
            Console.ReadKey();

        }

        public void Multiplication()
        {
            Console.WriteLine("How much numbers?");
            int countMulti = Convert.ToInt32(Console.ReadLine());
            double result = 1;

            if (countMulti > 2)
            {
                double[] numbersMulti = new double[countMulti];
                for (int i = 0; i < countMulti; i++)
                {
                    Console.Write($"Enter number {i + 1}: ");
                    numbersMulti[i] = Convert.ToDouble(Console.ReadLine());
                    result *= numbersMulti[i];
                }
                
            }
            else if (countMulti == 2)
            {
                Console.WriteLine("Enter first multiplier: ");
                double multiplier1 = Convert.ToDouble(Console.ReadLine());
                Console.WriteLine("Enter second multiplier: ");
                double multiplier2 = Convert.ToDouble(Console.ReadLine());
                result = multiplier1 * multiplier2;
                
            }
            else if (countMulti < 2)
            {
                Console.WriteLine("You must enter at least two multiplier");
            }
            Console.WriteLine($"The result is {result}");
            Console.ReadKey();


        }
        
        public void Division()
        {
            Console.Write("Enter your Dividend: ");
            double dividend = Convert.ToDouble(Console.ReadLine());
            Console.WriteLine("How much divisors do you want?");
            int countDiv = Convert.ToInt32(Console.ReadLine());
            double resultDiv = dividend;
           
            if(countDiv > 1)
            {
                double[] numbersDiv = new double[countDiv];
                for (int i = 0; i < countDiv; i++)
                {
                    Console.Write($"Enter divisor {i+1}: ");
                    numbersDiv[i] = Convert.ToDouble(Console.ReadLine());
                    if (numbersDiv[i] == 0)
                    {
                        Console.WriteLine("You can't divide by zero");
                        Console.ReadKey();
                        return;

                    }
                    resultDiv /= numbersDiv[i];
                }
                Console.WriteLine($"The result is {resultDiv}");
            }
            else if(countDiv == 1)
            {

                Console.Write("Enter your divisor: ");
                double divisor = Convert.ToDouble(Console.ReadLine());
                if (divisor == 0)
                {
                    Console.WriteLine("You can't divide by zero");
                    Console.ReadKey();
                    return;
                    
                }
                resultDiv /= divisor;
                Console.WriteLine($"The result is {resultDiv}");
            }
            else if (countDiv < 1)
            {
                Console.WriteLine("You must enter at least one divisor");
            }
            Console.ReadKey();
        }
    }
}