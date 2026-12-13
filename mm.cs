
using System;
using System.Net.NetworkInformation;

namespace ConsoleApp1
{
    internal class mm
    {
        static void Main(string[] args)
        {
            // void cout(object? value) => Console.Write(value);
            // string? cin() => Console.ReadLine();
            Console.Write("It's easy to win forgiveness for being wrong; \nbeing right is what gets you into real trouble. \nBjarne Stroustrup\n");
            int num1 = 0;
            int num2 = 0;
            int num3 = 0;
            int num4 = 0;
            int num5 = 0;
            int su8mma = 0;
            num1 = int.Parse(Console.ReadLine()!);
            num2 = int.Parse(Console.ReadLine()!);
            num3 = int.Parse(Console.ReadLine()!);
            num4 = int.Parse(Console.ReadLine()!);
            num5 = int.Parse(Console.ReadLine()!);
            su8mma = num1 + num2 + num3 + num4 + num5;
            Console.WriteLine(su8mma);
            if (num1 < num2 && num1 < num3 && num1 < num4 && num1 < num5)
            {
                Console.WriteLine($"{num1} - the smallest it is");
            }
            else if (num2 < num1 && num2 < num3 && num2 < num4 && num2 < num5)
            {
                Console.WriteLine($"{num2} - the smallest it is");
            }
            else if (num3 < num1 && num3 < num2 && num3 < num4 && num3 < num5)
            {
                Console.WriteLine($"{num3} - the smallest it is");
            }
            else if (num4 < num1 && num4 < num2 && num4 < num3 && num4 < num5)
            {
                Console.WriteLine($"{num4} - the smallest it is");
            }
            else if (num5 < num1 && num5 < num2 && num5 < num3 && num5 < num4)
            {
                Console.WriteLine($"{num5} - the smallest it is");
            }
            if (num1 > num2 && num1 > num3 && num1 > num4 && num1 > num5)
            {
                Console.WriteLine($"{num1} - the largest it is");
            }
            else if (num2 > num1 && num2 > num3 && num2 > num4 && num2 > num5)
            {
                Console.WriteLine($"{num2} - the largest it is");
            }
            else if (num3 > num1 && num3 > num2 && num3 > num4 && num3 > num5)
            {
                Console.WriteLine($"{num3} - the largest it is");
            }
            else if (num4 > num1 && num4 > num2 && num4 > num3 && num4 > num5)
            {
                Console.WriteLine($"{num4} - the largest it is");
            }
            else if (num5 > num1 && num5 > num2 && num5 > num3 && num5 > num4)
            {
                Console.WriteLine($"{num5} - the largest it is");
            }
            int product = num1 * num2 * num3 * num4 * num5;
            Console.WriteLine(product);
            /*Користувач з клавіатури вводить шестизначне число.
Необхідно перевернути число і відобразити результат.
Наприклад, якщо введено 341256, результат 652143.*/
            Console.WriteLine("Enter a six-digit number:");
            int inputNumber = int.Parse(Console.ReadLine()!);
            int firstDigit = inputNumber / 100000;
            int secondDigit = (inputNumber / 10000) % 10;
            int thirdDigit = (inputNumber / 1000) % 10;
            int fourthDigit = (inputNumber / 100) % 10;
            int fifthDigit = ((inputNumber / 10) % 10);
            int sixthDigit = inputNumber % 10;
            int reversedNumber = sixthDigit * 100000 + fifthDigit * 10000 + fourthDigit * 1000 + thirdDigit * 100 + secondDigit * 10 + firstDigit;
            Console.WriteLine($"Reversed number: {reversedNumber}");
        }
    }
}
