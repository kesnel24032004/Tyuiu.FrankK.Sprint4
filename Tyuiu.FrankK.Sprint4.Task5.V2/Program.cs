using System;
using Tyuiu.FrankK.Sprint4.Task5.V2.Lib;

Console.Title = "Спринт #4 | Выполнил: Анафак Тсанг Франк Кеснель | АСОиУб-25-1";
Console.WriteLine("***************************************************************************");
Console.WriteLine("* Спринт #4                                                               *");
Console.WriteLine("* Тема: Двумерные массивы (генерация случайных чисел)                     *");
Console.WriteLine("* Задание #5                                                              *");
Console.WriteLine("* Вариант #2                                                              *");
Console.WriteLine("* Выполнил: Анафак Тсанг Франк Кеснель | АСОиУб-25-1                      *");
Console.WriteLine("***************************************************************************");
Console.WriteLine("* УСЛОВИЕ:                                                                *");
Console.WriteLine("* Дан двумерный целочисленный массив 5x5, заполненный случайными значениями*");
Console.WriteLine("* в диапазоне от -7 до 5. Найти количество отрицательных элементов.       *");
Console.WriteLine("***************************************************************************");
Console.WriteLine("* ИСХОДНЫЕ ДАННЫЕ:                                                        *");
Console.WriteLine("***************************************************************************");

int rows = 5;
int cols = 5;
int[,] matrix = new int[rows, cols];

Random rand = new Random();

Console.WriteLine("Исходный массив:");
for (int i = 0; i < rows; i++)
{
    for (int j = 0; j < cols; j++)
    {
        matrix[i, j] = rand.Next(-7, 6); // от -7 до 5 включительно
        Console.Write(matrix[i, j].ToString().PadLeft(4));
    }
    Console.WriteLine();
}

Console.WriteLine("***************************************************************************");
Console.WriteLine("* РЕЗУЛЬТАТ:                                                              *");
Console.WriteLine("***************************************************************************");

DataService ds = new DataService();
int result = ds.Calculate(matrix);

Console.WriteLine($"Количество отрицательных элементов = {result}");
Console.ReadLine();