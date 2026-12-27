using System;

class Program
{
    static void Main()
    {
        string name = "Kiran";
        char[] chars = name.ToCharArray();
        Array.Reverse(chars);
        Console.WriteLine(new string(chars));
    }
}
