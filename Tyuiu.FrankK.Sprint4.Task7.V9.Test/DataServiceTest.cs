using Microsoft.VisualStudio.TestTools.UnitTesting;
using Tyuiu.FrankK.Sprint4.Task7.V9.Lib;

namespace Tyuiu.FrankK.Sprint4.Task7.V9.Test
{
    [TestClass]
    public class DataServiceTest
    {
        [TestMethod]
        public void CheckEvenDigitsCount()
        {
            DataService ds = new DataService();

            string value = "864299753";
            int n = 3;
            int m = 3;

            int result = ds.Calculate(n, m, value);

            // Цифры: 8,6,4,2,9,9,7,5,3
            // Чётные: 8,6,4,2 → 4 штуки
            int expected = 4;

            Assert.AreEqual(expected, result);
        }
    }
}