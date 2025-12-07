using System;
using Tyuiu.FrankK.Sprint4.Task1.V9.Lib;

Console.Title = "Спринт #4 | Выполнил: Анафак Тсанг Франк Кеснель | АСОиУб-25-1";
Console.WriteLine("***************************************************************************");
Console.WriteLine("* Спринт #4                                                               *");
Console.WriteLine("* Тема: Одномерные массивы (ввод с клавиатуры)                            *");
Console.WriteLine("* Задание #1                                                              *");
Console.WriteLine("* Вариант #9                                                              *");
Console.WriteLine("* Выполнил: Анафак Тсанг Франк Кеснель | АСОиУб-25-1                      *");
Console.WriteLine("***************************************************************************");
Console.WriteLine("* УСЛОВИЕ:                                                                *");
Console.WriteLine("* Дан одномерный целочисленный массив на 13 элементов, заполненный        *");
Console.WriteLine("* значениями с клавиатуры в диапазоне от 3 до 8.                          *");
Console.WriteLine("* Подсчитать произведение чётных элементов массива.                       *");
Console.WriteLine("***************************************************************************");
Console.WriteLine("* ИСХОДНЫЕ ДАННЫЕ:                                                        *");
Console.WriteLine("***************************************************************************");

int[] array = new int[13];

Console.WriteLine("Введите 13 целых чисел (от 3 до 8):");

for (int i = 0; i < array.Length; i++)
{
    Console.Write($"Элемент [{i + 1}] = ");
    array[i] = Convert.ToInt32(Console.ReadLine());
}

Console.WriteLine("\nВведённый массив:");
for (int i = 0; i < array.Length; i++)
{
    Console.Write(array[i] + " ");
}
Console.WriteLine();

Console.WriteLine("***************************************************************************");
Console.WriteLine("* РЕЗУЛЬТАТ:                                                              *");
Console.WriteLine("***************************************************************************");

DataService ds = new DataService();
int result = ds.Calculate(array);

Console.WriteLine($"Произведение чётных элементов массива = {result}");
Console.ReadLine();