using System;
using Tyuiu.FrankK.Sprint4.Task7.V9.Lib;

Console.Title = "Спринт #4 | Выполнил: Анафак Тсанг Франк Кеснель | АСОиУб-25-1";
Console.WriteLine("***************************************************************************");
Console.WriteLine("* Спринт #4                                                               *");
Console.WriteLine("* Тема: Двумерные массивы и строкы                                        *");
Console.WriteLine("* Задание #7                                                              *");
Console.WriteLine("* Вариант #9                                                              *");
Console.WriteLine("* Выполнил: Анафак Тсанг Франк Кеснель | АСОиУб-25-1                      *");
Console.WriteLine("***************************************************************************");
Console.WriteLine("* УСЛОВИЕ:                                                                *");
Console.WriteLine("* Дана строка из одноразрядных цифр '864299753'.                          *");
Console.WriteLine("* Преобразуйте ее в матрицу 3 на 3 и подсчитайте количество четных чисел. *");
Console.WriteLine("***************************************************************************");
Console.WriteLine("* ИСХОДНЫЕ ДАННЫЕ:                                                        *");
Console.WriteLine("***************************************************************************");

int n = 3;
int m = 3;
string value = "864299753";

Console.WriteLine("Строка цифр: " + value);
Console.WriteLine($"Размер матрицы: {n} x {m}");

// Преобразование строки в матрицу и вывод
Console.WriteLine("\nМатрица:");
int index = 0;
for (int i = 0; i < n; i++)
{
    for (int j = 0; j < m; j++)
    {
        Console.Write(value[index] + "\t");
        index++;
    }
    Console.WriteLine();
}

Console.WriteLine("***************************************************************************");
Console.WriteLine("* РЕЗУЛЬТАТ:                                                              *");
Console.WriteLine("***************************************************************************");

DataService ds = new DataService();
int result = ds.Calculate(n, m, value);

Console.WriteLine($"Количество четных чисел в матрице = {result}");
Console.ReadLine();