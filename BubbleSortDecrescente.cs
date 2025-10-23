﻿using System;

class Program
{
    static void Main()
    {
        string[] nomes = { "Mestre Splinter", "Donatello", "Leonardo", "Raphael", "Michelangelo" };
        int n = nomes.Length;

        for (int i = 0; i < n - 1; i++)
        {
            for (int j = 0; j < n - 1 - i; j++)
            {
                if (string.Compare(nomes[j], nomes[j + 1]) < 0)
                {
                    string temp = nomes[j];
                    nomes[j] = nomes[j + 1];
                    nomes[j + 1] = temp;
                }
            }
        }

        Console.WriteLine("BoobleSort (decrescente):");
        foreach (string nome in nomes)
        {
            Console.WriteLine(nome);
        }
    }
}
