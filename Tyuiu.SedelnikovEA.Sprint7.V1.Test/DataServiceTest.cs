using Microsoft.VisualStudio.TestTools.UnitTesting;
using Tyuiu.SedelnikovEA.Sprint7.V1.Lib;

namespace Tyuiu.SedelnikovEA.Sprint7.V1.Test
{
    [TestClass]
    public class DataServiceTest
    {
        [TestMethod]
        public void ValidGetStats()
        {
            DataService ds = new DataService();

            string[,] testData = new string[,]
            {
                { "1001", "Иванов И.И.", "Тюмень", "89001112233", "М-01", "Петров П.П.", "5 разряд", "А123АА72", "Toyota", "150", "Белый", "АвтоМир" },
                { "1002", "Сидоров С.С.", "Тюмень", "89004445566", "М-02", "Смирнов А.А.", "6 разряд", "В456ВВ72", "BMW", "250", "Чёрный", "АвтоМир" }
            };

            Assert.AreEqual(2, ds.GetCount(testData));
            Assert.AreEqual(400, ds.GetSum(testData, 9));
            Assert.AreEqual(200, ds.GetAverage(testData, 9));
            Assert.AreEqual(150, ds.GetMin(testData, 9));
            Assert.AreEqual(250, ds.GetMax(testData, 9));
        }

        [TestMethod]
        public void ValidSortByColumn()
        {
            DataService ds = new DataService();

            string[,] testData = new string[,]
            {
                { "1001", "Иванов И.И.", "Тюмень", "89001112233", "М-01", "Петров П.П.", "5 разряд", "А123АА72", "Toyota", "150", "Белый", "АвтоМир" },
                { "1002", "Сидоров С.С.", "Тюмень", "89004445566", "М-02", "Смирнов А.А.", "6 разряд", "В456ВВ72", "BMW", "250", "Чёрный", "АвтоМир" }
            };

            string[,] sortedDesc = ds.SortByColumn(testData, 9, false);
            Assert.AreEqual("250", sortedDesc[0, 9]);
        }
    }
}
