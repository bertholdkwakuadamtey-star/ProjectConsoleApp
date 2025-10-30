// See https://aka.ms/new-console-template for more information
using System;
using System.Drawing;
using Pastel;

public class Program
{
    public static void Main(string[] args)
    {
        Console.WriteLine("Hello, .net!".Pastel(Color.LawnGreen));

        var cal = new Calculator();
        Console.WriteLine(cal);

        int number1 = 6;
        int number2 = 7;

        int answer = Calculator.Add(number1, number2);

        Console.WriteLine($"your answer is...{answer}");
    }
}

public class Calculator
{
    public override string ToString() => "Calculator instance";

    public static int Add(int number1, int number2)
    {
        return number1 + number2;
    }
}
