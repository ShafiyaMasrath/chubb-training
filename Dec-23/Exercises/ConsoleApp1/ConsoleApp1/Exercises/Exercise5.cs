using System;
using System.Linq;

namespace ConsoleApp1.Exercises
{
    static class StringExtensions
    {
        public static int WordCount(this string text)
        {
            return text.Split(' ', StringSplitOptions.RemoveEmptyEntries).Length;
        }

        public static string ReverseText(this string text)
        {
            return new string(text.Reverse().ToArray());
        }

        public static bool IsPalindrome(this string text)
        {
            string reverse = text.ReverseText();

            return text.Equals(reverse, StringComparison.OrdinalIgnoreCase);
        }

        public static string RemoveSpaces(this string text)
        {
            return text.Replace(" ", "");
        }
    }

    internal class Exercise5
    {
        public void Run()
        {
            string text = "Welcome to C Sharp";
            string word = "madam";

            Console.WriteLine("Original Text: " + text);

            Console.WriteLine("Word Count: " + text.WordCount());

            Console.WriteLine("Reverse Text: " + text.ReverseText());

            Console.WriteLine("Palindrome: " + word.IsPalindrome());

            Console.WriteLine("Remove Spaces: " + text.RemoveSpaces());
        }
    }
}