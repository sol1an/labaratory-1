using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using System.Runtime.Serialization.Formatters;
using System.Text;
using System.Threading.Tasks;

namespace laba_1___2_semestr
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int m;
            Console.Write("Введите значение M = ");
            m = int.Parse(Console.ReadLine());
            int[,] arrayM = new int[m, m];
            Random rnd = new Random();
            Console.WriteLine("Исходный двумерный массив:");
            for (int i = 0; i < m; i++)
            {
                for (int j = 0; j < m; j++)
                {
                    arrayM[i, j] = rnd.Next(-100, 101);
                    Console.Write($"{arrayM[i, j],5}");
                }
                Console.WriteLine();
            }

            int[] diagonalArray = new int[m];
            for (int i = 0; i < m; i++)
            {
                diagonalArray[i] = arrayM[i, i];
            }
            Console.WriteLine("Элементы диагонали:");
            for (int i = 0; i < m; i++)
            {
                Console.Write($"{diagonalArray[i]} ");
            }
            Console.ReadKey();
        }
    }
}
