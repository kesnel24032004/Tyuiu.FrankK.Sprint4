using System;
using tyuiu.cources.programming.interfaces.Sprint4;

namespace Tyuiu.FrankK.Sprint4.Task3.V6.Lib
{
    public class DataService : ISprint4Task3V6
    {
        public int Calculate(int[,] array)
        {
            int rowIndex = 1; // Вторая строка (индекс 1)
            int max = array[rowIndex, 0];

            for (int j = 0; j < array.GetLength(1); j++)
            {
                if (array[rowIndex, j] > max)
                {
                    max = array[rowIndex, j];
                }
            }

            return max;
        }
    }
}