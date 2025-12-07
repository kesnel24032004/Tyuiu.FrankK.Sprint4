using System;
using tyuiu.cources.programming.interfaces.Sprint4;

namespace Tyuiu.FrankK.Sprint4.Task7.V9.Lib
{
    public class DataService : ISprint4Task7V9
    {
        public int Calculate(int n, int m, string value)
        {
            int count = 0;

            for (int i = 0; i < value.Length; i++)
            {
                int digit = int.Parse(value[i].ToString());

                if (digit % 2 == 0)
                {
                    count++;
                }
            }

            return count;
        }
    }
}