
using System;
using System.Security.Cryptography;

internal class Program
{
    static void Main()
    {
        Random random = new Random();
        int number = random.Next(1, 101);
        int guess = 0;

        Console.WriteLine("OK, Start game! Guess the number now: ");


        while (guess != number)
        {
            guess = int.Parse(Console.ReadLine());

            if (guess == number)
            {
                Console.WriteLine("Congratulations! You win!");
            }
            else
            {
                Console.WriteLine("Wrong number! Try again");

                if (guess < number)
                {
                    Console.WriteLine("Larger number");
                }
                if (guess > number)
                {
                    Console.WriteLine("Smaller number");
                }

            }
        }



    }
}
