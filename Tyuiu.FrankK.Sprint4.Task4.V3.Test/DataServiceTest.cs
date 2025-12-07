using Microsoft.VisualStudio.TestTools.UnitTesting;
using Tyuiu.FrankK.Sprint4.Task4.V3.Lib;

namespace Tyuiu.FrankK.Sprint4.Task4.V3.Test
{
    [TestClass]
    public class DataServiceTest
    {
        [TestMethod]
        public void CheckSumOddNumbers()
        {
            DataService ds = new DataService();

            int[,] matrix =
            {
                { 7, 9, 7, 8, 6 },
                { 4, 4, 4, 8, 6 },
                { 7, 9, 6, 7, 6 },
                { 7, 5, 4, 9, 8 },
                { 9, 6, 4, 9, 8 }
            };

            int result = ds.Calculate(matrix);

            // Нечётные: 7+9+7 +7+9+7 +7+5+9 +9+9 = 
            // Строка 0: 7+9+7 = 23
            // Строка 1: нет нечётных
            // Строка 2: 7+9+7 = 23
            // Строка 3: 7+5+9 = 21
            // Строка 4: 9+9 = 18
            // Итого: 23 + 23 + 21 + 18 = 85
            int expected = 85;

            Assert.AreEqual(expected, result);
        }
    }
}