using System;
using System.Collections.Generic;
using System.Diagnostics.Eventing.Reader;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace netlab4
{
    internal class Program
    {
        static void Main(string[] args)
        {
            while (true)
            {
                Console.WriteLine("Выберите функцию (0 для выхода):\n1)Сформировать массив по правилу" +
                    "\n2)Подсчёт отрицательных элементов в массиве" + "\n3)Массив среднее арифметических чисел" +
                    "\n4)Сортировка простым выбором");
                if (!int.TryParse(Console.ReadLine(), out int choice))
                {
                    Console.WriteLine("Вводите только числа");
                }
                switch (choice)
                {
                    case 1:
                        Task11();
                        break;
                    case 2:
                        Task12();
                        break;
                    case 3:
                        Task13();
                        break;
                    case 4:
                        Task14();
                        break;
                    case 5:
                        Task2();
                        break;
                    default:
                        Console.WriteLine("Нет такой функции!");
                        break;
                }
            }
        }
        static void Task11()
        {
            while (true)
            {
                Console.WriteLine("Выберите массив, который хотите создать ('0' для выхода):\n1) Одномерный\n2)Двумерный\n");
                if (!int.TryParse(Console.ReadLine(), out int choice))
                {
                    Console.WriteLine("Неправильный ввод! (только цифры)");
                }
                switch (choice)
                {
                    case 1:
                        Task11_OneArr();
                        break;
                    case 2:
                        Task11_TwoArr();
                        break;
                    case 0:
                        return;
                    default:
                        Console.WriteLine("Нет такого варианта!");
                        break;
                }
            }
        }
        static void Task11_OneArr()
        {
            Random rnd = new Random();
            while (true)
            {
                double k = rnd.NextDouble();
                Console.Write("Введите размер массива: ");
                if (!int.TryParse(Console.ReadLine(), out int n))
                {
                    Console.WriteLine("Неправильный ввод данных");
                    continue;
                }
                double[] massiv = new double[n];
                for (int i = 0; i < n; i++)
                {
                    massiv[i] = 1.0 / Math.Sqrt(Math.Pow((2 * i - 1), k));
                }
                foreach (double i in massiv)
                {
                    Console.WriteLine($"{i}");
                }
                Console.WriteLine($"Случайное число k = {k}");
                return;
            }
        }
        static void Task11_TwoArr()
        {
            Random rnd = new Random();
            while (true)
            {
                Console.WriteLine("Введите размеры для двумерного массива: ");
                try
                {
                    double k = rnd.NextDouble();
                    int n = Convert.ToInt32(Console.ReadLine());
                    int m = Convert.ToInt32(Console.ReadLine());
                    double[,] massiv = new double[n, m];
                    for (int i = 0; i < n; i++)
                    {
                        for (int j = 0; j < m; j++)
                        {
                           
                            massiv[i, j] = 1.0 / Math.Sqrt(Math.Pow((2 * (i+j+1) - 1), k));
                        }
                    }
                    for (int i = 0; i < n; i++)
                    {
                        for (int j = 0; j < m; j++)
                        {
                            Console.Write($"{massiv[i, j]} ");
                        }
                        Console.WriteLine("\n");
                    }
                    Console.WriteLine($"Случайное число k = {k}");
                    return;
                }
                catch (Exception ex)
                {
                    Console.WriteLine("Неправильный ввод данных");
                }
            }
        }
        static void Task12()
        {
            while (true)
            {
                try
                {
                    Console.WriteLine("Введите размер массива A: ");
                    if (!int.TryParse(Console.ReadLine(), out int sizeA) || sizeA <= 0)
                    {
                        Console.WriteLine("Введите натуральное число!");
                        continue;
                    }

                    double[] arrA = new double[sizeA];
                    bool inputAValid = false;
                    while (!inputAValid)
                    {
                        try
                        {
                            for (int i = 0; i < sizeA; i++)
                            {
                                Console.Write($"Введите элемент {i + 1} массива A: ");
                                arrA[i] = Convert.ToInt32(Console.ReadLine());
                            }
                            inputAValid = true;
                        }
                        catch
                        {
                            Console.WriteLine("Неправильный ввод данных в массиве A! Повторите ввод элементов.");
                        }
                    }
                    int sizeB;
                    while (true)
                    {
                        Console.WriteLine("Введите размер массива B: ");
                        if (!int.TryParse(Console.ReadLine(), out sizeB) || sizeB <= 0)
                        {
                            Console.WriteLine("Введите натуральное число!");
                            continue;
                        }
                        break;
                    }
                    double[] arrB = new double[sizeB];
                    bool inputBValid = false;
                    while (!inputBValid)
                    {
                        try
                        {
                            for (int i = 0; i < sizeB; i++)
                            {
                                Console.Write($"Введите элемент {i + 1} массива B: ");
                                arrB[i] = Convert.ToInt32(Console.ReadLine());
                            }
                            inputBValid = true;
                        }
                        catch
                        {
                            Console.WriteLine("Неправильный ввод данных в массиве B! Повторите ввод элементов.");
                        }
                    }
                    int negNumA = 0;
                    int negNumB = 0;
                    for (int i = 0; i < sizeA; i++)
                    {
                        if (arrA[i] < 0)
                        {
                            negNumA++;
                        }
                    }
                    for (int i = 0; i < sizeB; i++)
                    {
                        if (arrB[i] < 0)
                        {
                            negNumB++;
                        }
                    }
                    if (negNumA > negNumB)
                    {
                        foreach (double d in arrA)
                        {
                            Console.Write(d);
                        }
                        Console.WriteLine($"Количество отрицательных элементов: {negNumA}");
                    }
                    else if (negNumA == negNumB)
                    {
                        foreach (double d in arrA)
                        {
                            Console.WriteLine(d);
                        }
                        Console.WriteLine($"Количество отрицательных элементов: {negNumA}");

                        foreach (double d in arrB)
                        {
                            Console.WriteLine(d);
                        }
                        Console.WriteLine($"Количество отрицательных элементов: {negNumB}");
                    }
                    else
                    {
                        foreach (double d in arrB)
                        {
                            Console.WriteLine(d);
                        }
                        Console.WriteLine($"Количество отрицательных элементов: {negNumB}");
                    }
                    break;
                }
                catch
                {
                    Console.WriteLine("Неправильный ввод данных при вводе размера массива A! Перезапуск ввода массива A...");
                }
            }
        }
        static void Task13()
        {
            while (true)
            {
                int n = 0;
                double[,] matrix = null;

                while (true)
                {
                    Console.Write("Введите размер матрицы n (натуральное число): ");
                    string input = Console.ReadLine();

                    if (int.TryParse(input, out n) && n > 0)
                        break;

                    Console.WriteLine("Ошибка: введите натуральное число.");
                }

                matrix = new double[n, n];

                for (int i = 0; i < n; i++)
                {
                    for (int j = 0; j < n; j++)
                    {
                        bool success = false;
                        do
                        {
                            Console.Write($"Элемент [{i + 1},{j + 1}]: ");
                            string elementInput = Console.ReadLine();

                            if (double.TryParse(elementInput, out double value))
                            {
                                matrix[i, j] = value;
                                success = true;
                            }
                            else
                            {
                                Console.WriteLine("Ошибка: введите корректное число (можно с десятичной точкой).");
                            }
                        } while (!success);
                    }
                }

                double sum = 0;
                for (int i = 0; i < n; i++)
                {
                    for (int j = 0; j < n; j++)
                    {
                        sum += matrix[i, j];
                    }
                }
                double average = sum / (n * n);

                if (Math.Abs(average) < 1e-10)
                {
                    Console.WriteLine("Среднее арифметическое равно 0. Деление невозможно.");
                }
                else
                {
                    double[,] transformedMatrix = new double[n, n];
                    for (int i = 0; i < n; i++)
                    {
                        for (int j = 0; j < n; j++)
                        {
                            transformedMatrix[i, j] = matrix[i, j] / average;
                        }
                    }

                    Console.WriteLine($"Исходная матрица {n}x{n}:");
                    PrintMatrix(matrix);

                    Console.WriteLine($"Преобразованная матрица (элементы / среднее = {average:F4}):");
                    PrintMatrix(transformedMatrix);
                }

                Console.WriteLine("Хотите ввести новую матрицу? (1 - да, 0 - нет): ");
                string choice = Console.ReadLine()?.Trim();

                if (choice != "1")
                {
                    Console.WriteLine("Программа завершена. Спасибо за использование!");
                    break;
                }

                Console.Clear();
            }
        }
        static void PrintMatrix(double[,] matrix)
        {
            int n = matrix.GetLength(0);
            for (int i = 0; i < n; i++)
            {
                for (int j = 0; j < n; j++)
                {
                    Console.Write(matrix[i, j].ToString("F4") + "\t");
                }
                Console.WriteLine();
            }
        }
        static void Task14()
        {
            while (true)
            {
                int n = 0;
                double[] array = null;

                while (true)
                {
                    Console.Write("Введите размер массива (натуральное число): ");
                    string input = Console.ReadLine();

                    if (int.TryParse(input, out n) && n > 0)
                        break;

                    Console.WriteLine("Ошибка: введите натуральное число.");
                }

                array = new double[n];

                for (int i = 0; i < n; i++)
                {
                    bool success = false;
                    do
                    {
                        Console.Write($"Элемент {i + 1}: ");
                        string elementInput = Console.ReadLine();

                        if (double.TryParse(elementInput, out double value))
                        {
                            array[i] = value;
                            success = true;
                        }
                        else
                        {
                            Console.WriteLine("Ошибка: введите корректное число (можно с десятичной точкой).");
                        }
                    } while (!success);
                }

                double[] sortedArray = (double[])array.Clone();
                SimpleSelectionSort(sortedArray);

                Console.WriteLine("\nИсходный массив:");
                PrintArray(array);

                Console.WriteLine("\nОтсортированный массив (по возрастанию):");
                PrintArray(sortedArray);

                Console.WriteLine("\nХотите отсортировать новый массив? (1 - да, 0 - нет): ");
                string choice = Console.ReadLine()?.Trim();

                if (choice != "1")
                {
                    Console.WriteLine("Программа завершена. Спасибо за использование!");
                    break;
                }
            }
        }
        static void SimpleSelectionSort(double[] arr)
        {
            int n = arr.Length;
            for (int i = 0; i < n - 1; i++)
            {
                int minIndex = i;
                for (int j = i + 1; j < n; j++)
                {
                    if (arr[j] < arr[minIndex])
                        minIndex = j;
                }
                if (minIndex != i)
                {
                    double temp = arr[i];
                    arr[i] = arr[minIndex];
                    arr[minIndex] = temp;
                }
            }
        }
        static void PrintArray(double[] arr)
        {
            Console.WriteLine(string.Join(", ", arr.Select(x => x.ToString("F2"))));
        }
        static void Task2()
        {
            Form1 Task2 = new Form1();
            Task2.FormClosed += (s, args) => { };
            Task2.ShowDialog();
        }
    }
}
