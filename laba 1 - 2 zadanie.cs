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
        static void Main()
        {
            Console.WriteLine("Заполнение матрицы C(4,4):");
            int[,] C = InputMatrix(4, 4, "C");

            Console.WriteLine("\nЗаполнение матрицы D(3,3):");
            int[,] D = InputMatrix(3, 3, "D");

            Console.WriteLine("\nМатрица C:");
            PrintMatrix(C);
            FindMaxAboveDiagonal(C, "C");

            Console.WriteLine("\nМатрица D:");
            PrintMatrix(D);
            FindMaxAboveDiagonal(D, "D");

            Console.ReadKey();
        }

        static int[,] InputMatrix(int rows, int cols, string matrixName)
        {
            int[,] matrix = new int[rows, cols];

            for (int i = 0; i < rows; i++)
            {
                for (int j = 0; j < cols; j++)
                {
                    Console.Write($"Введите элемент [{i},{j}] для матрицы {matrixName}: ");
                    while (!int.TryParse(Console.ReadLine(), out matrix[i, j]))
                    {
                        Console.Write("Ошибка! Введите целое число: ");
                    }
                }
            }

            return matrix;
        }

        static void PrintMatrix(int[,] matrix)
        {
            int rows = matrix.GetLength(0);
            int cols = matrix.GetLength(1);

            for (int i = 0; i < rows; i++)
            {
                for (int j = 0; j < cols; j++)
                {
                    Console.Write($"{matrix[i, j],4}");
                }
                Console.WriteLine();
            }
        }

        static void FindMaxAboveDiagonal(int[,] matrix, string matrixName)
        {
            int rows = matrix.GetLength(0);
            int cols = matrix.GetLength(1);

            if (rows != cols)
            {
                Console.WriteLine($"Матрица {matrixName} не является квадратной!");
                return;
            }

            int maxElement = int.MinValue;
            int maxI = -1;
            int maxJ = -1;
            bool found = false;

            for (int i = 0; i < rows; i++)
            {
                for (int j = i + 1; j < cols; j++)
                {
                    if (!found || matrix[i, j] > maxElement)
                    {
                        maxElement = matrix[i, j];
                        maxI = i;
                        maxJ = j;
                        found = true;
                    }
                }
            }

            if (found)
            {
                Console.WriteLine($"Матрица {matrixName}:");
                Console.WriteLine($"Максимальный элемент выше главной диагонали: {maxElement}");
                Console.WriteLine($"Индексы: [{maxI}, {maxJ}]");
            }
            else
            {
                Console.WriteLine($"В матрице {matrixName} нет элементов выше главной диагонали.");
            }
        }
    }
}
