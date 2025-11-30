// вариант 6: вычисление чисел Фибоначчи

using System;
using System.Diagnostics;
using System.Collections.Generic;

class Program
{
    static Dictionary<int, long> memo = new Dictionary<int, long>();

    static long Fibonacci(int n)
    {
        if (n <= 1) return n;
        if (memo.ContainsKey(n)) return memo[n];
        memo[n] = Fibonacci(n - 1) + Fibonacci(n - 2);
        return memo[n];
    }

    static void Main()
    {
        int n = 35;
        Stopwatch sw = Stopwatch.StartNew();
        long result = Fibonacci(n);
        sw.Stop();
        Console.WriteLine($"Fibonacci({n}) = {result}");
        Console.WriteLine("Время: " + sw.ElapsedMilliseconds + " мс");
    }
}
