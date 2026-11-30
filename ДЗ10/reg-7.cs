using System;
using System.Collections.Generic;

public class Program
{
    
    public static List<int> Filter(
        List<int> numbers,
        Predicate<int> condition)
    {
        List<int> result = new List<int>();

        foreach (int number in numbers)
        {
            if (condition(number))
            {
                result.Add(number);
            }
        }

        return result;
    }

    public static void Main()
    {
        List<int> numbers = new List<int>
        {
            1, 2, 3, 4, 5, 6, 7, 8, 9, 10
        };

        
        List<int> evenNumbers = Filter(
            numbers,
            x => x % 2 == 0
        );

        
        List<int> greaterThanFive = Filter(
            numbers,
            x => x > 5
        );

        Console.WriteLine(
            "Чётные числа: " + string.Join(", ", evenNumbers)
        );

        Console.WriteLine(
            "Числа больше 5: " + string.Join(", ", greaterThanFive)
        );
    }
}
