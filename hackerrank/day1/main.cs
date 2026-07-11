using System;

class Solution
{
    static void Main(string[] args)
    {
        int i = 4;
        double d = 4.0;
        string s = "HackerRank ";

        // Leer las entradas
        int intInput = Convert.ToInt32(Console.ReadLine());
        double doubleInput = Convert.ToDouble(Console.ReadLine());
        string stringInput = Console.ReadLine();

        // Imprimir resultados
        Console.WriteLine(i + intInput);
        Console.WriteLine((d + doubleInput).ToString("0.0"));
        Console.WriteLine(s + stringInput);
    }
}