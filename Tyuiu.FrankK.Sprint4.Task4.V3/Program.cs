using System;
using Tyuiu.FrankK.Sprint4.Task4.V3.Lib;

Console.Title = "Спринт #4 | Выполнил: Анафак Тсанг Франк Кеснель | АСОиУб-25-1";
Console.WriteLine("***************************************************************************");
Console.WriteLine("* Спринт #4                                                               *");
Console.WriteLine("* Тема: Двумерные массивы (ввод с клавиатуры)                             *");
Console.WriteLine("* Задание #4                                                              *");
Console.WriteLine("* Вариант #3                                                              *");
Console.WriteLine("* Выполнил: Анафак Тсанг Франк Кеснель | АСОиУб-25-1                      *");
Console.WriteLine("***************************************************************************");
Console.WriteLine("* УСЛОВИЕ:                                                                *");
Console.WriteLine("* Дан двумерный целочисленный массив 5x5, заполненный значениями          *");
Console.WriteLine("* с клавиатуры в диапазоне от 4 до 9. Найдите сумму нечётных элементов.   *");
Console.WriteLine("***************************************************************************");
Console.WriteLine("* ИСХОДНЫЕ ДАННЫЕ:                                                        *");
Console.WriteLine("***************************************************************************");

int[,] matrix = new int[5, 5];

Console.WriteLine("Введите элементы матрицы 5x5 (значения от 4 до 9):");
for (int i = 0; i < 5; i++)
{
    for (int j = 0; j < 5; j++)
    {
        Console.Write($"Элемент [{i + 1},{j + 1}] = ");
        matrix[i, j] = Convert.ToInt32(Console.ReadLine());
    }
}

Console.WriteLine("\nВведённая матрица:");
for (int i = 0; i < 5; i++)
{
    for (int j = 0; j < 5; j++)
    {
        Console.Write(matrix[i, j] + "\t");
    }
    Console.WriteLine();
}

Console.WriteLine("***************************************************************************");
Console.WriteLine("* РЕЗУЛЬТАТ:                                                              *");
Console.WriteLine("***************************************************************************");

DataService ds = new DataService();
int result = ds.Calculate(matrix);

Console.WriteLine($"Сумма нечётных элементов массива = {result}");
Console.ReadLine();