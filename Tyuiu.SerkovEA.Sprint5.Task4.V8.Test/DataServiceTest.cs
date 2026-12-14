using Microsoft.VisualStudio.TestTools.UnitTesting;
using Tyuiu.SerkovEA.Sprint5.Task4.V8.Lib;
using System;
using System.IO;

namespace Tyuiu.SerkovEA.Sprint5.Task4.V8.Test
{
    [TestClass]
    public class DataServiceTest
    {
        [TestMethod]
        public void ValidExpression()
        {
            DataService ds = new DataService();
            string tmp = Path.GetTempFileName();
            File.WriteAllText(tmp, "2,5");
            double res = ds.LoadFromDataFile(tmp);
            File.Delete(tmp);
            Assert.IsTrue(res != 0);
        }
    }
}
