using Microsoft.VisualStudio.TestTools.UnitTesting;
using Tyuiu.FrankK.Sprint4.Task1.V9.Lib;

namespace Tyuiu.FrankK.Sprint4.Task1.V9.Test
{
    [TestClass]
    public class DataServiceTest
    {
        [TestMethod]
        public void CheckProductEvenNumbers()
        {
            DataService ds = new DataService();

            int[] array = { 6, 3, 3, 7, 7, 7, 7, 3, 3, 6, 4, 4, 8 };
            int result = ds.Calculate(array);

            // Чётные: 6, 6, 4, 4, 8
            // Произведение: 6 * 6 * 4 * 4 * 8 = 36 * 16 * 8 = 576 * 8 = 4608
            int expected = 4608;

            Assert.AreEqual(expected, result);
        }
    }
}