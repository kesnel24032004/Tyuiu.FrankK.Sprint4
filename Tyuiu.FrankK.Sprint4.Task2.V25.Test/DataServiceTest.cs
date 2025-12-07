using Microsoft.VisualStudio.TestTools.UnitTesting;
using Tyuiu.FrankK.Sprint4.Task2.V25.Lib;

namespace Tyuiu.FrankK.Sprint4.Task2.V25.Test
{
    [TestClass]
    public class DataServiceTest
    {
        [TestMethod]
        public void CheckProductEvenNumbers()
        {
            DataService ds = new DataService();

            int[] array = { 4, 6, 3, 8, 5, 9, 4, 7, 8, 3, 6 };
            int result = ds.Calculate(array);

            // Чётные: 4, 6, 8, 4, 8, 6
            // Произведение: 4 * 6 * 8 * 4 * 8 * 6 = 
            // 4 * 6 = 24
            // 24 * 8 = 192
            // 192 * 4 = 768
            // 768 * 8 = 6144
            // 6144 * 6 = 36864
            int expected = 36864;

            Assert.AreEqual(expected, result);
        }
    }
}