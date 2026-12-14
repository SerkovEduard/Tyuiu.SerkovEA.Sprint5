using Microsoft.VisualStudio.TestTools.UnitTesting;
using Tyuiu.SerkovEA.Sprint5.Task5.V29.Lib;
using System;
using System.IO;

namespace Tyuiu.SerkovEA.Sprint5.Task5.V29.Test
{
    [TestClass]
    public class DataServiceTest
    {
        [TestMethod]
        public void ValidExpression()
        {
            DataService ds = new DataService();
            string tmp = Path.GetTempFileName();
            File.WriteAllText(tmp, "5 12 105 33 7");
            double res = ds.LoadFromDataFile(tmp);
            File.Delete(tmp);
            Assert.AreEqual(12, res);
        }
    }
}
