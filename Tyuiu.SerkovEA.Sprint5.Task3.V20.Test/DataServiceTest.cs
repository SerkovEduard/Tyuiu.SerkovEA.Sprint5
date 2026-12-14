using Microsoft.VisualStudio.TestTools.UnitTesting;
using Tyuiu.SerkovEA.Sprint5.Task3.V20.Lib;
using System;
using System.IO;

namespace Tyuiu.SerkovEA.Sprint5.Task3.V20.Test
{
    [TestClass]
    public class DataServiceTest
    {
        [TestMethod]
        public void ValidExpression()
        {
            DataService ds = new DataService();
            string path = ds.SaveToFileTextData(3);
            Assert.IsTrue(File.Exists(path));
        }
    }
}
