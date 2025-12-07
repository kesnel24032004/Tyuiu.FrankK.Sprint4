using System;
using tyuiu.cources.programming.interfaces.Sprint4;

namespace Tyuiu.FrankK.Sprint4.Task1.V9.Lib
{
    public class DataService : ISprint4Task1V9
    {
        public int Calculate(int[] array)
        {
            int product = 1; // Начинаем с 1, потому что умножение
            bool hasEven = false;

            for (int i = 0; i < array.Length; i++)
            {
                if (array[i] % 2 == 0)
                {
                    product *= array[i];
                    hasEven = true;
                }
            }

            return hasEven ? product : 0;
        }
    }
}