# Dice Rolling Simulator

A .NET console application that simulates rolling two 6-sided dice and displays the results as a histogram.

## Description

This application simulates rolling two 6-sided dice a user-specified number of times. It tracks how many times each possible sum (2 through 12) appears and displays the results as a percentage-based histogram using asterisks.

## Features

- Simulates two 6-sided dice (not one 12-sided die)
- User can specify any number of rolls
- Tracks results in an array
- Displays results as a histogram where each `*` represents 1% of total rolls
- Input validation for user entries

## Project Structure

- **Program.cs**: Main class that handles user interaction and displays the histogram
- **DiceRoller.cs**: Second class that performs the actual dice rolling simulation
- **DiceRollingSimulator.csproj**: Project configuration file

## How to Run

### Prerequisites
- .NET 6.0 SDK or later

### Running the Application

1. Clone the repository
2. Navigate to the project directory
3. Run the application using the .NET CLI:

```bash
dotnet run
```

Or build and run separately:

```bash
dotnet build
dotnet run
```

## Sample Output

```
Welcome to the dice throwing simulator!

How many dice rolls would you like to simulate? 1000

DICE ROLLING SIMULATION RESULTS
Each "*" represents 1% of the total number of rolls.
Total number of rolls = 1000.

 2: ***
 3: ***
 4: ***********
 5: ***********
 6: ********
 7: ******************
 8: ****************
 9: **********
10: *************
11: *****
12: **

Thank you for using the dice throwing simulator. Goodbye!
```

## Implementation Details

- The `Program` class handles all user interaction and output
- The `DiceRoller` class contains the `RollDice()` method that simulates the dice rolls
- Results are stored in an array where indices 2-12 represent the possible sums
- Each die generates a random number between 1 and 6
- Percentages are rounded to the nearest whole number for histogram display

## Assignment Requirements

This project fulfills the IS 413 Mission #2 requirements:
- ✅ Uses two 6-sided dice (not one 12-sided die)
- ✅ Uses an array to track combinations
- ✅ Allows user to choose number of rolls
- ✅ Uses a second class with a method to simulate rolls
- ✅ Returns array from second class to first class
- ✅ Displays histogram using * character
- ✅ Each * represents 1% of total rolls

## Notes

Due to rounding and the inability to print partial asterisks, the total number of asterisks may not equal exactly 100.

## Author

IS 413 Student - Hilton
