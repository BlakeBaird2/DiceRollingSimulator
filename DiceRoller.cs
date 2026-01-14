using System;

namespace DiceRollingSimulator
{
    class DiceRoller
    {
        private Random random;
        
        public DiceRoller()
        {
            random = new Random();
        }
        
        /// <summary>
        /// Simulates rolling two 6-sided dice for the specified number of times
        /// </summary>
        /// <param name="numberOfRolls">Number of times to roll the dice</param>
        /// <returns>Array containing count of each sum (index 2-12)</returns>
        public int[] RollDice(int numberOfRolls)
        {
            // Array to store results, indices 0-1 won't be used
            // Indices 2-12 will store counts for each possible sum
            int[] rollCounts = new int[13];
            
            // Roll the dice the specified number of times
            for (int i = 0; i < numberOfRolls; i++)
            {
                // Roll two 6-sided dice
                int die1 = random.Next(1, 7); // 1-6
                int die2 = random.Next(1, 7); // 1-6
                
                // Calculate sum and increment count
                int sum = die1 + die2;
                rollCounts[sum]++;
            }
            
            return rollCounts;
        }
    }
}
