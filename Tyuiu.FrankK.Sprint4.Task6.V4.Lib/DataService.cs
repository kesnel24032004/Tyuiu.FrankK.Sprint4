using System;
using tyuiu.cources.programming.interfaces.Sprint4;

namespace Tyuiu.FrankK.Sprint4.Task6.V4.Lib
{
    public class DataService : ISprint4Task6V4
    {
        public string[] Calculate(string[] array)
        {
            return Array.FindAll(array, word => word.Length < 7);
        }
    }
}