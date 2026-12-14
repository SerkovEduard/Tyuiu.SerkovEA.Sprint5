using Microsoft.VisualStudio.TestTools.UnitTesting;
using Tyuiu.SerkovEA.Sprint5.Task6.V11.Lib;
using System;
using System.IO;

namespace Tyuiu.SerkovEA.Sprint5.Task6.V11.Test
{
    [TestClass]
    public class DataServiceTest
    {
        [TestMethod]
        public void ValidExpression()
        {
            DataService ds = new DataService();
            string tmp = Path.GetTempFileName();
            File.WriteAllText(tmp, "Кошка Собака Слон Жираф Бегемот Игуана Ягуар");
            int res = ds.LoadFromDataFile(tmp);
            File.Delete(tmp);
            Assert.AreEqual(2, res);
        }
    }
}

