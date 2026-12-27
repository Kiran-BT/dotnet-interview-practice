using System;

class Program
{
    static void Main()
    {
        string name = "Bangalore";
        char[] chars = name.ToCharArray();
        Array.Reverse(chars);
        Console.WriteLine(new string(chars));
    }
}
