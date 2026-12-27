using System;
class EvenOdd {
    static void Main() {
        Console.Write("Enter number: ");
        int n = int.Parse(Console.ReadLine());
        if (n % 2 == 0)
            Console.WriteLine(n + " is Even");
        else
            Console.WriteLine(n + " is Odd");
    }
}
