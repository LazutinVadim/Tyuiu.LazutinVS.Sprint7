using Tyuiu.LazutinVS.Sprint7.Project.V2.Lib;

namespace Tyuiu.LazutinVS.Sprint7.Project.V2.Test
{
    [TestClass]
    public sealed class DataServiceTest
    {
        [TestMethod]
        public void ValidCalcTotalCost()
        {
            DataService ds = new DataService();
            // Имитация данных: Заголовок + 2 строки данных
            // Формат: ID; Magazin; Adres; Postavshik; Cena
            string[,] data = new string[3, 5]
            {
                { "ID", "Name", "Addr", "Supp", "Cost" },
                { "1", "Shop1", "A1", "S1", "100" },
                { "2", "Shop2", "A2", "S2", "200" }
            };

            double res = ds.GetTotalSupplyCost(data);
            double wait = 300;

            Assert.AreEqual(wait, res);
        }
    }
}
