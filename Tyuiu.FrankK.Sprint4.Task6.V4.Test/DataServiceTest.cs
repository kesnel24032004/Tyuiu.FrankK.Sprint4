using Microsoft.VisualStudio.TestTools.UnitTesting;
using Tyuiu.FrankK.Sprint4.Task6.V4.Lib;

namespace Tyuiu.FrankK.Sprint4.Task6.V4.Test
{
    [TestClass]
    public class DataServiceTest
    {
        [TestMethod]
        public void CheckFilteredArray()
        {
            DataService ds = new DataService();

            string[] array = { "Москва", "Санкт Петербург", "Новосибирск", "Екатеринбург", "Нижний Новгород", "Казахстан", "Самара" };
            string[] result = ds.Calculate(array);

            // Длина < 7: Москва (6), Самара (6)
            string[] expected = { "Москва", "Самара" };

            CollectionAssert.AreEqual(expected, result);
        }
    }
}