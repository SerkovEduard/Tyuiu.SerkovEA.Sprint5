using Microsoft.VisualStudio.TestTools.UnitTesting;
using Tyuiu.SerkovEA.Sprint5.Task0.V14.Lib;
using System.IO;

namespace Tyuiu.SerkovEA.Sprint5.Task0.V14.Test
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
            Assert.AreEqual("4.154", File.ReadAllText(path).Trim());
        }
    }
}
