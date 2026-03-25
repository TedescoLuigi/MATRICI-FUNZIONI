Mini - Kit Matrici C#
Funzioni principali per lavorare con matrici, stampare, calcolare somma, media, minimo, massimo, copia e trasposta.

using System;

namespace MatriciKit
{
    internal class Program
    {
        // Funzione per stampare una matrice
        static void Stampa(int[,] m)
        {
            for (int i = 0; i < m.GetLength(0); i++)
            {
                for (int j = 0; j < m.GetLength(1); j++)
                    Console.Write(m[i, j] + "\t");
                Console.WriteLine();
            }
        }

        // Somma di tutti gli elementi
        static int Somma(int[,] m)
        {
            int somma = 0;
            for (int i = 0; i < m.GetLength(0); i++)
                for (int j = 0; j < m.GetLength(1); j++)
                    somma += m[i, j]; // somma tutti gli elementi
            return somma;
        }

        // Media della matrice
        static float Media(int[,] m)
        {
            int somma = Somma(m);
            return (float)somma / (m.GetLength(0) * m.GetLength(1));
        }

        // Minimo e massimo
        static int Minimo(int[,] m)
        {
            int min = m[0, 0];
            for (int i = 0; i < m.GetLength(0); i++)
                for (int j = 0; j < m.GetLength(1); j++)
                    if (m[i, j] < min)
                        min = m[i, j];
            return min;
        }

        static int Massimo(int[,] m)
        {
            int max = m[0, 0];
            for (int i = 0; i < m.GetLength(0); i++)
                for (int j = 0; j < m.GetLength(1); j++)
                    if (m[i, j] > max)
                        max = m[i, j];
            return max;
        }

        // Trasposta di una matrice
        static int[,] Trasposta(int[,] m)
        {
            int righe = m.GetLength(0);
            int colonne = m.GetLength(1);
            int[,] t = new int[colonne, righe];

            for (int i = 0; i < righe; i++)
                for (int j = 0; j < colonne; j++)
                    t[j, i] = m[i, j];

            return t;
        }

        // Copiare una matrice
        static int[,] Copia(int[,] m)
        {
            int[,] copia = new int[m.GetLength(0), m.GetLength(1)];
            for (int i = 0; i < m.GetLength(0); i++)
                for (int j = 0; j < m.GetLength(1); j++)
                    copia[i, j] = m[i, j];
            return copia;
        }

        static void Main(string[] args)
        {
            int[,] matrice = { { 5, 3 }, { 2, 4 }, { 7, 4 } };

            Console.WriteLine("Matrice originale:");
            Stampa(matrice);

            Console.WriteLine("\nSomma: " + Somma(matrice));
            Console.WriteLine("Media: " + Media(matrice));
            Console.WriteLine("Minimo: " + Minimo(matrice));
            Console.WriteLine("Massimo: " + Massimo(matrice));

            Console.WriteLine("\nCopia della matrice:");
            int[,] copia = Copia(matrice);
            Stampa(copia);

            Console.WriteLine("\nTrasposta della matrice:");
            int[,] trasposta = Trasposta(matrice);
            Stampa(trasposta);
        }
    }
}