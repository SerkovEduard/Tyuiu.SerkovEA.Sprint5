using Microsoft.VisualStudio.TestTools.UnitTesting;
using Tyuiu.SerkovEA.Sprint5.Task2.V20.Lib;
using System;
using System.IO;

namespace Tyuiu.SerkovEA.Sprint5.Task2.V20.Test
{
    [TestClass]
    public class DataServiceTest
    {
        [TestMethod]
        public void ValidExpression()
        {
            DataService ds = new DataService();
            int[,] m = { { 5, -5, -1 }, { -4, 2, -4 }, { -7, 1, 4 } };
            string path = ds.SaveToFileTextData(m);
            Assert.IsTrue(File.Exists(path));
        }
    }
}
