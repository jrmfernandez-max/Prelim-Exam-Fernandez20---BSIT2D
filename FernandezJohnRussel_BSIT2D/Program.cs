using System;

class Program
{
    static void Main(string[] args)
    {
        int averageScore = 0;

        
        Console.WriteLine("Enter the student's average score (0-100):");
        string input = Console.ReadLine();

        if (int.TryParse(input, out averageScore) && averageScore >= 0 && averageScore <= 100)
        {
           
            string letterGrade = "";

            if (averageScore >= 90)
            {
                letterGrade = "A";
            }
            else if (averageScore >= 80)
            {
                letterGrade = "B";
            }
            else if (averageScore >= 70)
            {
                letterGrade = "C";
            }
            else if (averageScore >= 60)
            {
                letterGrade = "D";
            }
            else
            {
                letterGrade = "F";
            }

           
            Console.WriteLine("Enter Score: " + averageScore);
            Console.WriteLine("Grade: " + letterGrade);
        }
        else
        {
            Console.WriteLine("Invalid input. Please enter a number between 0 and 100.");

            Console.ReadKey();
        }
    }
}
