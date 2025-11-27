using System;
using System.Collections.Generic;

class Program
{
    static void Main()
    {
        string[] array1 = { "1", "2", "1" };
        string[] array2 = { "3", "2" };

        string[] result = CombineArraysWithoutDuplicates(array1, array2);

        Console.WriteLine("Результат: {" + string.Join(", ", result) + "}");
    }

    static string[] CombineArraysWithoutDuplicates(string[] array1, string[] array2)
    {
        List<string> uniqueItems = new List<string>();

        foreach (string item in array1)
        {
            if (!Contains(uniqueItems, item))
            {
                uniqueItems.Add(item);
            }
        }

        foreach (string item in array2)
        {
            if (!Contains(uniqueItems, item))
            {
                uniqueItems.Add(item);
            }
        }

        return uniqueItems.ToArray();
    }

    static bool Contains(List<string> list, string item)
    {
        foreach (string listItem in list)
        {
            if (listItem == item)
            {
                return true;
            }
        }
        return false;
    }
}