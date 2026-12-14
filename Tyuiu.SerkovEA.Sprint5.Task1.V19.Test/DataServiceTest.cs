using Microsoft.VisualStudio.TestTools.UnitTesting;
using Tyuiu.SerkovEA.Sprint5.Task1.V19.Lib;
using System;
using System.IO;

namespace Tyuiu.SerkovEA.Sprint5.Task1.V19.Test
{
    [TestClass]
    public class DataServiceTest
    {
        [TestMethod]
        public void ValidExpression()
        {
            DataService ds = new DataService();
            string path = ds.SaveToFileTextData(-5, 5);
            Assert.IsTrue(File.Exists(path));
        }
    }
}
