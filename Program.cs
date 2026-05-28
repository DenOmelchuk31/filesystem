using System;
using System.IO;

class WordReplacer
{
    static void Main()
    {
        string filePath = "text.txt";

        if (!File.Exists(filePath))
        {
            Console.WriteLine("File text.txt not found.");
            return;
        }

        Console.Write("Word search: ");
        string searchWord = Console.ReadLine();

        Console.Write("Word replace: ");
        string replaceWord = Console.ReadLine();

        string content = File.ReadAllText(filePath);

        int count = 0;
        int index = 0;
        while ((index = content.IndexOf(searchWord, index, StringComparison.OrdinalIgnoreCase)) != -1)
        {
            count++;
            index += searchWord.Length;
        }

        if (count == 0)
        {
            Console.WriteLine($"Word [{searchWord}] not found in file.");
            return;
        }

        string newWord = content.Replace(searchWord, replaceWord, StringComparison.OrdinalIgnoreCase);
        File.WriteAllText(filePath, newWord);

        Console.WriteLine("\n--- Stats ---");
        Console.WriteLine($"Searched:          {searchWord}");
        Console.WriteLine($"Replaced with:     {replaceWord}");
        Console.WriteLine($"Replacements:      {count}");
    }
}