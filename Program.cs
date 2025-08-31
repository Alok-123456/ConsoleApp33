using System;

public class Calculator
{
   
    public int Add(int a, int b)
    {
        return a + b;
    }

    
    public int Add(int a, int b, int c)
    {
        return a + b + c;
    }

   
    public float Add(float a, float b)
    {
        return a + b;
    }

    
    public double Add(double a, double b)
    {
        return a + b;
    }

    
    public double Add(int a, double b)
    {
        return a + b;
    }

    public float Add(float a, int b)
    {
        return a + b;
    }
}

public class Program
{
    public static void Main()
    {
        Calculator calc = new Calculator();

        Console.WriteLine("Testing Add() Overloads:");
        Console.WriteLine("Add(int, int): " + calc.Add(10, 20));
        Console.WriteLine("Add(int, int, int): " + calc.Add(5, 10, 15));
        Console.WriteLine("Add(float, float): " + calc.Add(3.5f, 2.5f));
        Console.WriteLine("Add(double, double): " + calc.Add(4.7, 5.3));
        Console.WriteLine("Add(int, double): " + calc.Add(10, 2.5));
        Console.WriteLine("Add(float, int): " + calc.Add(7.5f, 3));
    }
}

