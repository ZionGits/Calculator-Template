using System;

namespace Calculator
{
    class Program
    {

        static void Main(string[] args)
        {

            while (true)
            {
                Console.WriteLine("choose a calc method \n Simple: 1 \n Linear Table: 2 \n Quadratic Table: 3 \n dice: 4");
                switch (Console.ReadLine())
                {
                    case "1":
                        CAlC1();
                        break;
                    case "2":
                        CAlC2();
                        break;
                    case "3":
                        CAlC3();
                        break;
                    case "4":
                        CAlC4();
                        break;
                    default:
                        Console.WriteLine("Invalid selection");
                        break;
                }
            }
        }


        private static void CAlC1()
        {
            Console.WriteLine("Mode1 SimpleCALC");

            string varStringA = Console.ReadLine();
            double varA = Convert.ToDouble(varStringA);

            string opperation = Console.ReadLine();

            string varStringB = Console.ReadLine();
            double varB = Convert.ToDouble(varStringB);

            switch (opperation)
            {
                case "+":
                    Console.WriteLine(varA + varB);
                    break;
                case "-":
                    Console.WriteLine(varA - varB);
                    break;
                case "*":
                    Console.WriteLine(varA * varB);
                    break;
                case "/":
                    Console.WriteLine(varA / varB);
                    break;
                default:
                    Console.WriteLine("Invalid operation");
                    break;
            }
            Console.WriteLine("\n  \n  \n  \n");
        }

        private static void CAlC2()
        {
            Console.WriteLine("Mode2 Linear Table CALC \n f(x)= Bx+Q \n x∈[-30;30] \n \n Enter VarB");

            // this is the gradient represented by B
            string varStringA = Console.ReadLine();
            double varA = Convert.ToDouble(varStringA);

            Console.WriteLine("Enter VarQ");
            // this is the y-intercept represented by Q
            string varStringB = Console.ReadLine();
            double varB = Convert.ToDouble(varStringB);

            for (double x = -30; x <= 30; x++)
            {
                double f_x = varA * x + varB;
                Console.WriteLine($"f({x}) = {f_x}");
            }
            Console.WriteLine("\n  \n  \n  \n");
        }

        private static void CAlC3()
        {
            Console.WriteLine("Mode3 Quadratic Table CALC \n f(x)= Ax^2+Bx+Q \n x∈[-10;10] \n \n Enter VarA");

            // this is the quadratic coefficient represented by A
            string varStringA = Console.ReadLine();
            double varA = Convert.ToDouble(varStringA);

            Console.WriteLine("Enter VarB");
            // this is the linear coefficient represented by B
            string varStringB = Console.ReadLine();
            double varB = Convert.ToDouble(varStringB);

            Console.WriteLine("Enter VarQ");
            // this is the constant term represented by Q
            string varStringC = Console.ReadLine();
            double varC = Convert.ToDouble(varStringC);

            for (double x = -10; x <= 10; x++)
            {
                double f_x = varA * x * x + varB * x + varC;
                Console.WriteLine($"f({x}) = {f_x}");
            }
            Console.WriteLine("\n  \n  \n  \n");
        }

        private static void CAlC4()
        {
            Random rand = new Random();
            int length = rand.Next(1, 7);
            Console.WriteLine("Result: " + length);
            Console.WriteLine("\n  \n  \n  \n");
        }


    }
}

