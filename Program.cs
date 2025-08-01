using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lab.Act11
{
    internal class Program
    {
        static void Main(string[] args)
        {
            string correctPin = "0624";
            int maxAttempts = 3;
            int attempt = 0;
            bool isAccessGranted = false;

            while (attempt < maxAttempts)
            {
                Console.Write("Enter your 4-digit PIN: ");
                string inputPin = Console.ReadLine();

                if (inputPin == correctPin)
                {
                    Console.WriteLine("Access granted");
                    isAccessGranted = true;
                    break;
                }
                else
                {
                    attempt++;
                    if (attempt < maxAttempts)
                    {
                        Console.WriteLine("Incorrect PIN. Try again.");
                    }
                }
            }

            if (!isAccessGranted)
            {
                Console.WriteLine("Access denied");

            }
        }
    }
}