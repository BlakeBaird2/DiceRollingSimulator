using System;

namespace DiceRollingSimulator
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Welcome to the dice throwing simulator!");
            Console.WriteLine();
            
            // Get number of rolls from user
            int numberOfRolls = GetNumberOfRolls();
            
            // Create instance of DiceRoller and get results
            DiceRoller roller = new DiceRoller();
            int[] results = roller.RollDice(numberOfRolls);
            
            // Display the histogram
            DisplayHistogram(results, numberOfRolls);
            
            Console.WriteLine();
            Console.WriteLine("Thank you for using the dice throwing simulator. Goodbye!");
        }
        
        static int GetNumberOfRolls()
        {
            int rolls = 0;
            bool validInput = false;
            
            while (!validInput)
            {
                Console.Write("How many dice rolls would you like to simulate? ");
                string input = Console.ReadLine();
                
                if (int.TryParse(input, out rolls) && rolls > 0)
                {
                    validInput = true;
                }
                else
                {
                    Console.WriteLine("Please enter a valid positive number.");
                }
            }
            
            return rolls;
        }
        
        static void DisplayHistogram(int[] results, int totalRolls)
        {
            Console.WriteLine();
            Console.WriteLine("DICE ROLLING SIMULATION RESULTS");
            Console.WriteLine("Each \"*\" represents 1% of the total number of rolls.");
            Console.WriteLine($"Total number of rolls = {totalRolls}.");
            Console.WriteLine();
            
            // Display results for each possible sum (2-12)
            for (int i = 2; i <= 12; i++)
            {
                // Calculate percentage
                double percentage = (results[i] / (double)totalRolls) * 100;
                int asterisks = (int)Math.Round(percentage);
                
                // Display the sum and asterisks
                Console.Write($"{i,2}: ");
                for (int j = 0; j < asterisks; j++)
                {
                    Console.Write("*");
                }
                Console.WriteLine();
            }
        }
    }
}
