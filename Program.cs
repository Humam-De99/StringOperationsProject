using System;
using System.Linq;

class Program
{
    static void Main()
    {
        Console.Write("Please enter the text: ");
        string text = Console.ReadLine();
        bool running = true;

        while (running)
        {
            Console.WriteLine("\n--- Menu Options ---");
            Console.WriteLine("1. Exit");
            Console.WriteLine("2. Change input text");
            Console.WriteLine("3. Count Vowels");
            Console.WriteLine("4. Count Upper Letters");
            Console.WriteLine("5. Count Lower Letters");
            Console.WriteLine("6. Transform text to Upper");
            Console.WriteLine("7. Transform text to Lower");
            Console.WriteLine("8. First occurrence of a character");
            Console.WriteLine("9. Character frequency (Count)");
            Console.WriteLine("10. Check if Palindrome (Level)");
            Console.Write("Choose an option (1-10): ");

            string choice = Console.ReadLine();

            switch (choice)
            {
                case "1":
                    running = false;
                    Console.WriteLine("Exiting program...");
                    break;

                case "2":
                    Console.Write("Enter the new text: ");
                    text = Console.ReadLine();
                    break;

                case "3":
                    int vowels = text.Count(c => "aeiouAEIOU".Contains(c));
                    Console.WriteLine($"Vowels count: {vowels}");
                    break;

                case "4":
                    int upperCount = text.Count(char.IsUpper);
                    Console.WriteLine($"Upper case letters count: {upperCount}");
                    break;

                case "5":
                    int lowerCount = text.Count(char.IsLower);
                    Console.WriteLine($"Lower case letters count: {lowerCount}");
                    break;

                case "6":
                    text = text.ToUpper();
                    Console.WriteLine($"Updated text: {text}");
                    break;

                case "7":
                    text = text.ToLower();
                    Console.WriteLine($"Updated text: {text}");
                    break;

                case "8":
                    Console.Write("Enter character to find: ");
                    char searchChar8 = Console.ReadKey().KeyChar;
                    int index = text.IndexOf(searchChar8);
                    Console.WriteLine(index != -1 ? $"\nFirst occurrence at index: {index}" : "\nCharacter not found.");
                    break;

                case "9":
                    Console.Write("Enter character to count: ");
                    char searchChar9 = Console.ReadKey().KeyChar;
                    int count = text.Count(c => c == searchChar9);
                    Console.WriteLine($"\nThe character '{searchChar9}' appears {count} times.");
                    break;

                case "10":
                    string cleanText = text.Replace(" ", "").ToLower();
                    string reversed = new string(cleanText.ToCharArray().Reverse().ToArray());

                    if (cleanText == reversed && !string.IsNullOrEmpty(cleanText))
                        Console.WriteLine("Result: Yes, it is a Palindrome.");
                    else
                        Console.WriteLine("Result: No, it is NOT a Palindrome.");
                    break;

                default:
                    Console.WriteLine("Invalid choice! Please try again.");
                    break;
            }
        }
    }
}