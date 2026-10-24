namespace Fundamentos;

class Program
{
    static void Main(string[] args)
    {
        ShowMenu();
    }

    static void ShowMenu()
    {
        Console.WriteLine("=== .NET Fundamentals Exercises ===\n");
        Console.WriteLine("Select an exercise:");
        Console.WriteLine("1. FizzBuzz");
        Console.WriteLine("2. Vowel Counter");
        Console.WriteLine("3. String Compression");
        Console.WriteLine("4. Palindrome");
        Console.WriteLine("5. Factorial");
        Console.WriteLine("0. Exit");
        Console.Write("\nEnter your choice: ");

        string? choice = Console.ReadLine();
        Console.WriteLine();

        switch (choice)
        {
            case "1":
                RunFizzBuzz();
                break;
            case "2":
                RunVowelCounter();
                break;
            case "3":
                RunStringCompression();
                break;
            case "4":
                RunPalindrome();
                break;
            case "5":
                RunFactorial();
                break;
            case "0":
                Console.WriteLine("Goodbye!");
                return;
            default:
                Console.WriteLine("Invalid choice. Please try again.");
                break;
        }

        Console.WriteLine("\nPress any key to return to menu...");
        Console.ReadKey();
        Console.Clear();
        ShowMenu();
    }

    static void RunFizzBuzz()
    {
        Console.WriteLine("=== FizzBuzz Tests ===\n");

        // Test cases
        TestCase(1, "1");
        TestCase(2, "2");
        TestCase(3, "Fizz");
        TestCase(4, "4");
        TestCase(5, "Buzz");
        TestCase(6, "Fizz");
        TestCase(7, "7");
        TestCase(8, "8");
        TestCase(9, "Fizz");
        TestCase(10, "Buzz");
        TestCase(11, "11");
        TestCase(12, "Fizz");
        TestCase(13, "13");
        TestCase(14, "14");
        TestCase(15, "FizzBuzz");
        TestCase(30, "FizzBuzz");
        TestCase(100, "Buzz");

        Console.WriteLine("\n=== Running from 1 to 100 ===");
        for (int i = 1; i <= 100; i++)
        {
            Console.WriteLine(FizzBuzzSolution.GetFizzBuzz(i));
        }
    }

    static void TestCase(int number, string expected)
    {
        string result = FizzBuzzSolution.GetFizzBuzz(number);
        string status = result == expected ? "✓" : "✗";
        Console.WriteLine($"{status} {number} -> Expected: '{expected}', Got: '{result}'");
    }

    static void RunVowelCounter()
    {
        Console.WriteLine("=== Vowel Counter Tests ===\n");

        // Test cases
        TestCaseVowel("Hello", 2);
        TestCaseVowel("World", 1);
        TestCaseVowel("Hello World", 3);
        TestCaseVowel("aeiou", 5);
        TestCaseVowel("AEIOU", 5);
        TestCaseVowel("bcdfg", 0);
        TestCaseVowel("", 0);
        TestCaseVowel("Programming", 3);
        TestCaseVowel("C# is great", 3);
        TestCaseVowel("123456", 0);
        TestCaseVowel("a e i o u", 5);

        Console.WriteLine("\n=== Interactive Test ===");
        Console.Write("Enter a phrase: ");
        string? text = Console.ReadLine();
        if (!string.IsNullOrEmpty(text))
        {
            int count = VowelCounterSolution.CountVowels(text);
            Console.WriteLine($"The text '{text}' has {count} vowel(s)");
        }
    }

    static void TestCaseVowel(string text, int expected)
    {
        int result = VowelCounterSolution.CountVowels(text);
        string status = result == expected ? "✓" : "✗";
        Console.WriteLine($"{status} '{text}' -> Expected: {expected}, Got: {result}");
    }

    static void RunStringCompression()
    {
        Console.WriteLine("=== String Compression Tests ===\n");

        // Test cases
        TestCaseCompression("aaabbbcc", "a3b3c2");
        TestCaseCompression("abc", "abc");
        TestCaseCompression("aabbcc", "a2b2c2");
        TestCaseCompression("a", "a");
        TestCaseCompression("aa", "a2");
        TestCaseCompression("aaa", "a3");
        TestCaseCompression("", "");
        TestCaseCompression("abcdef", "abcdef");
        TestCaseCompression("aabbaa", "a2b2a2");
        TestCaseCompression("111222333", "132333");
        TestCaseCompression("Hello", "Hel2o");
        TestCaseCompression("Mississippi", "Mis2is2ip2i");

        Console.WriteLine("\n=== Interactive Test ===");
        Console.Write("Enter a string: ");
        string? text = Console.ReadLine();
        if (!string.IsNullOrEmpty(text))
        {
            string result = StringCompressionSolution.Compress(text);
            Console.WriteLine($"Original: {text}");
            Console.WriteLine($"Compressed: {result}");
        }
    }

    static void TestCaseCompression(string input, string expected)
    {
        string result = StringCompressionSolution.Compress(input);
        string status = result == expected ? "✓" : "✗";
        Console.WriteLine($"{status} '{input}' -> Expected: '{expected}', Got: '{result}'");
    }

    static void RunPalindrome()
    {
        Console.WriteLine("Palindrome exercise not yet implemented.");
        Console.WriteLine("Follow the instructions in 04-palindromo.md");
    }

    static void RunFactorial()
    {
        Console.WriteLine("Factorial exercise not yet implemented.");
        Console.WriteLine("Follow the instructions in 05-factorial.md");
    }
}