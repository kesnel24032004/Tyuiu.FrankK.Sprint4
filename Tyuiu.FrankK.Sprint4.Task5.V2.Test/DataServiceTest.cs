using Microsoft.VisualStudio.TestTools.UnitTesting;
using Tyuiu.FrankK.Sprint4.Task5.V2.Lib;

namespace Tyuiu.FrankK.Sprint4.Task5.V2.Test
{
    [TestClass]
    public class DataServiceTest
    {
        [TestMethod]
        public void CheckNegativeNumbersCount()
        {
            DataService ds = new DataService();

            int[,] matrix =
            {
                { -1,  2, -3 },
                {  4, -5,  6 },
                { -7,  0,  5 }
            };

            int result = ds.Calculate(matrix);

            int expected = 4;

            Assert.AreEqual(expected, result);
        }
    }
}