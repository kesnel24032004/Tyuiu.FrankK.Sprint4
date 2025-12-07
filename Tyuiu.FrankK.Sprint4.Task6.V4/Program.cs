using System;
using Tyuiu.FrankK.Sprint4.Task6.V4.Lib;

Console.Title = "Спринт #4 | Выполнил: Анафак Тсанг Франк Кеснель | АСОиУб-25-1";
Console.WriteLine("***************************************************************************");
Console.WriteLine("* Спринт #4                                                               *");
Console.WriteLine("* Тема: Одномерные массивы строк                                          *");
Console.WriteLine("* Задание #6                                                              *");
Console.WriteLine("* Вариант #4                                                              *");
Console.WriteLine("* Выполнил: Анафак Тсанг Франк Кеснель | АСОиУб-25-1                      *");
Console.WriteLine("***************************************************************************");
Console.WriteLine("* УСЛОВИЕ:                                                                *");
Console.WriteLine("* Дан строковый массив данных. Используя класс Array, выведите элементы   *");
Console.WriteLine("* массива, длина которых меньше 7 символов.                               *");
Console.WriteLine("***************************************************************************");
Console.WriteLine("* ИСХОДНЫЕ ДАННЫЕ:                                                        *");
Console.WriteLine("***************************************************************************");

string[] array = { "Москва", "Санкт Петербург", "Новосибирск", "Екатеринбург", "Нижний Новгород", "Казахстан", "Самара" };

Console.WriteLine("Исходный массив строк:");
foreach (string item in array)
{
    Console.WriteLine($"\"{item}\" (длина: {item.Length})");
}

Console.WriteLine("***************************************************************************");
Console.WriteLine("* РЕЗУЛЬТАТ:                                                              *");
Console.WriteLine("***************************************************************************");

DataService ds = new DataService();
string[] result = ds.Calculate(array);

Console.WriteLine("Элементы массива, длина которых меньше 7 символов:");
if (result.Length > 0)
{
    foreach (string item in result)
    {
        Console.WriteLine($"\"{item}\"");
    }
}
else
{
    Console.WriteLine("Таких элементов нет.");
}

Console.WriteLine("***************************************************************************");
Console.WriteLine("Нажмите Enter для завершения...");
Console.ReadLine();