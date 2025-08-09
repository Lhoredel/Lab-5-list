using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lab_5_list
{
    internal class Program
    {
        static void Main(string[] args)
        {
            List<int> grades = new List<int>();
            int[] counts = new int[5];

            Console.WriteLine("Enter 7 student grades (0–100):");
            while (grades.Count < 7)
            {
                if (int.TryParse(Console.ReadLine(), out int grade) && grade >= 0 && grade <= 100)
                {
                    grades.Add(grade);
                    switch (grade)
                    {
                        case 90:
                            counts[0]++;
                            break;
                        case 80:
                            counts[1]++;
                            break;
                        case 70:
                            counts[2]++;
                            break;
                        case 60:
                            counts[3]++;
                            break;
                        default:
                            counts[4]++;
                            break;
                    }
                }
                else Console.WriteLine("Invalid grade.");
            }

            Console.WriteLine("Grade Summary:");
            Console.WriteLine($"A: {counts[0]}, B: {counts[1]}, C: {counts[2]}, D: {counts[3]}, F: {counts[4]}");
        }

    }
}

