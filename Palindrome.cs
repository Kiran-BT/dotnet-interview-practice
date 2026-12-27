using System;

class Palindrome
{
    static void Main()
    {
        string name = "racecar";
        string reverse = "";

        for (int i = name.Length - 1; i >= 0; i--)
        {
            reverse = reverse + name[i];
        }

        if (name == reverse)
        {
            Console.WriteLine("Palindrome");
        }
        else
        {
            Console.WriteLine("Not Palindrome");
        }
    }
}
