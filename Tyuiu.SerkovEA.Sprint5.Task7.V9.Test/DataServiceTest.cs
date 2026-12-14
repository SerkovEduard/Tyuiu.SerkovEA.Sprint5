using Microsoft.VisualStudio.TestTools.UnitTesting;
using Tyuiu.SerkovEA.Sprint5.Task7.V9.Lib;
using System;
using System.IO;

namespace Tyuiu.SerkovEA.Sprint5.Task7.V9.Test
{
    [TestClass]
    public class DataServiceTest
    {
        [TestMethod]
        public void ValidExpression()
        {
            DataService ds = new DataService();
            string tmp = Path.GetTempFileName();
            File.WriteAllText(tmp, "HelloWorld123");
            string resPath = ds.LoadDataAndSave(tmp);
            File.Delete(tmp);
            Assert.IsTrue(File.Exists(resPath));
        }
    }
}
