using Microsoft.VisualStudio.TestTools.UnitTesting;
using Tyuiu.FrankK.Sprint4.Task3.V6.Lib;

namespace Tyuiu.FrankK.Sprint4.Task3.V6.Test
{
    [TestClass]
    public class DataServiceTest
    {
        [TestMethod]
        public void CheckMaxInSecondRow()
        {
            DataService ds = new DataService();

            int[,] array =
            {
                { 8, 8, 3, 4, 5 },
                { 8, 6, 6, 4, 6 },
                { 3, 6, 5, 3, 4 },
                { 5, 6, 3, 7, 5 },
                { 7, 8, 5, 6, 6 }
            };

            int result = ds.Calculate(array);

            // Вторая строка: 8, 6, 6, 4, 6 → максимум = 8
            int expected = 8;

            Assert.AreEqual(expected, result);
        }
    }
}