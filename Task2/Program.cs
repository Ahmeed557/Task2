using System;
using System.Collections.Generic;

class Program
{
    static void Main()
    {
        List<int> numbers = new List<int>();
        string choice;

        do
        {
            PrintMenu();
            choice = Console.ReadLine().ToUpper();

            switch (choice)
            {
                case "P": PrintList(numbers); 
                    break;
                case "A": AddNumber(numbers); 
                    break;
                case "M": ShowMean(numbers);
                    break;
                case "S": ShowSmallest(numbers); 
                    break;
                case "L": ShowLargest(numbers); 
                    break;
                case "F": SearchNumber(numbers); 
                    break;
                case "C": numbers.Clear(); Console.WriteLine("List cleared"); 
                    break;
                case "D": DeleteNumber(numbers);
                    break;
                case "R": PrintReversed(numbers); 
                    break;
                case "Q": Console.WriteLine("Goodbye"); 
                    break;
                default: Console.WriteLine("Unknown selection, please try again");
                    break;
            }

        } while (choice != "Q");
    }

    static void PrintMenu()
    {
        Console.WriteLine("P - Print numbers");
        Console.WriteLine("A - Add a number");
        Console.WriteLine("M - Display mean of the numbers");
        Console.WriteLine("S - Display the smallest number");
        Console.WriteLine("L - Display the largest number");
        Console.WriteLine("F - Find a number");
        Console.WriteLine("C - Clear the list");
        Console.WriteLine("D - Delete a number");
        Console.WriteLine("R - Print reversed");
        Console.WriteLine("Q - Quit");
        Console.Write("Enter your choice: ");
    }
    static int IndexOf(List<int> list, int value)
    {
        for (int i = 0; i < list.Count; i++)
        {
            if (list[i] == value)
            {
                return i;
            }
        }
        return -1;
    }

    static void PrintList(List<int> list)
    {
        if (list.Count == 0)
        {
            Console.WriteLine("[] - the list is empty");
            return;
        }

        Console.Write("[ ");
        for (int i = 0; i < list.Count; i++)
        {
            Console.Write(list[i] + " ");
        }
        Console.WriteLine("]");
    }

    static void AddNumber(List<int> list)
    {
        Console.Write("Enter an integer to add: ");
        int number = Convert.ToInt32(Console.ReadLine());

        if (IndexOf(list, number) != -1)
        {
            Console.WriteLine(number + " already exists, not added");
        }
        else
        {
            list.Add(number);
            Console.WriteLine(number + " added");
        }
    }

    static void ShowMean(List<int> list)
    {
        if (list.Count == 0)
        {
            Console.WriteLine("Unable to calculate the mean - no data");
            return;
        }

        int sum = 0;
        for (int i = 0; i < list.Count; i++)
        {
            sum += list[i];
        }
        Console.WriteLine("The mean is " + (double)sum / list.Count);
    }

    static void ShowSmallest(List<int> list)
    {
        if (list.Count == 0)
        {
            Console.WriteLine("Unable to determine the smallest number - list is empty");
            return;
        }

        int smallest = list[0];
        for (int i = 1; i < list.Count; i++)
        {
            if (list[i] < smallest)
            {
                smallest = list[i];
            }
        }
        Console.WriteLine("The smallest number is " + smallest);
    }

    static void ShowLargest(List<int> list)
    {
        if (list.Count == 0)
        {
            Console.WriteLine("Unable to determine the largest number - list is empty");
            return;
        }

        int largest = list[0];
        for (int i = 1; i < list.Count; i++)
        {
            if (list[i] > largest)
            {
                largest = list[i];
            }
        }
        Console.WriteLine("The largest number is " + largest);
    }

    static void SearchNumber(List<int> list)
    {
        Console.Write("Enter a number to find: ");
        int number = Convert.ToInt32(Console.ReadLine());

        int index = IndexOf(list, number);
        if (index == -1)
        {
            Console.WriteLine(number + " not found");
        }
        else
        {
            Console.WriteLine(number + " found at index " + index);
        }
    }

    static void DeleteNumber(List<int> list)
    {
        Console.Write("Enter a number to delete: ");
        int number = Convert.ToInt32(Console.ReadLine());

        if (IndexOf(list, number) == -1)
        {
            Console.WriteLine(number + " not found");
            return;
        }

        List<int> remaining = new List<int>();
        for (int i = 0; i < list.Count; i++)
        {
            if (list[i] != number)
            {
                remaining.Add(list[i]);
            }
        }

        
        list.Clear();
        for (int i = 0; i < remaining.Count; i++)
        {
            list.Add(remaining[i]);
        }

        Console.WriteLine(number + " deleted");
    }

    static void PrintReversed(List<int> list)
    {
        if (list.Count == 0)
        {
            Console.WriteLine("[] - the list is empty");
            return;
        }

        Console.Write("[ ");
        for (int i = list.Count - 1; i >= 0; i--)
        {
            Console.Write(list[i] + " ");
        }
        Console.WriteLine("]");
    }

  
    
}