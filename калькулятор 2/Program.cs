
using System;

class Program
{
    static void Main()
    {
        while (true)
        {
            Console.WriteLine("\nКАЛЬКУЛЯТОР");
            Console.WriteLine("+ Сложение");
            Console.WriteLine("- Вычитание");
            Console.WriteLine("* Умножение");
            Console.WriteLine("/ Деление");
            Console.WriteLine("% Проценты");
            Console.WriteLine("^ Степень");
            Console.WriteLine("& Корень");

            string s = Console.ReadLine();

            if (s.Contains("&"))
            {
                double a = Convert.ToDouble(s.Substring(1));
                Console.WriteLine(Math.Sqrt(a));
            }
            else
            {
                string[] n = s.Split(
                    new char[] { '+', '-', '*', '/', '%', '^' });

                double a = Convert.ToDouble(n[0]);
                double b = Convert.ToDouble(n[1]);

                if (s.Contains("+"))
                    Console.WriteLine(a + b);

                else if (s.Contains("-"))
                    Console.WriteLine(a - b);

                else if (s.Contains("*"))
                    Console.WriteLine(a * b);

                else if (s.Contains("/"))
                {
                    if (b == 0)
                        continue;

                    Console.WriteLine(a / b);
                }

                else if (s.Contains("%"))
                    Console.WriteLine(a * b / 100);

                else if (s.Contains("^"))
                    Console.WriteLine(Math.Pow(a, b));
            }
        }
    }
}
