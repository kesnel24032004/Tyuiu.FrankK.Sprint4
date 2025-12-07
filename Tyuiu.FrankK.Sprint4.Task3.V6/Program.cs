using System;
using Tyuiu.FrankK.Sprint4.Task3.V6.Lib;

Console.Title = "Спринт #4 | Выполнил: Анафак Тсанг Франк Кеснель | АСОиУб-25-1";
Console.WriteLine("***************************************************************************");
Console.WriteLine("* Спринт #4                                                               *");
Console.WriteLine("* Тема: Двумерные массивы (статические данные)                            *");
Console.WriteLine("* Задание #3                                                              *");
Console.WriteLine("* Вариант #6                                                              *");
Console.WriteLine("* Выполнил: Анафак Тсанг Франк Кеснель | АСОиУб-25-1                      *");
Console.WriteLine("***************************************************************************");
Console.WriteLine("* УСЛОВИЕ:                                                                *");
Console.WriteLine("* Дан двумерный целочисленный массив 5x5, заполненный статическими        *");
Console.WriteLine("* значениями в диапазоне от 3 до 8. Найти максимальный элемент во второй  *");
Console.WriteLine("* строке массива.                                                         *");
Console.WriteLine("***************************************************************************");
Console.WriteLine("* ИСХОДНЫЕ ДАННЫЕ:                                                        *");
Console.WriteLine("***************************************************************************");

int[,] array =
{
    { 8, 8, 3, 4, 5 },
    { 8, 6, 6, 4, 6 },
    { 3, 6, 5, 3, 4 },
    { 5, 6, 3, 7, 5 },
    { 7, 8, 5, 6, 6 }
};

Console.WriteLine("Исходный массив:");
for (int i = 0; i < array.GetLength(0); i++)
{
    for (int j = 0; j < array.GetLength(1); j++)
    {
        Console.Write(array[i, j] + "\t");
    }
    Console.WriteLine();
}

Console.WriteLine("***************************************************************************");
Console.WriteLine("* РЕЗУЛЬТАТ:                                                              *");
Console.WriteLine("***************************************************************************");

DataService ds = new DataService();
int result = ds.Calculate(array);

Console.WriteLine($"Максимальный элемент во второй строке = {result}");
Console.ReadLine();