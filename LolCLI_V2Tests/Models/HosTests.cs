using Microsoft.VisualStudio.TestTools.UnitTesting;
using LolCLI_V2.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LolCLI_V2.Models.Tests
{
    [TestClass()]
    public class HosTests
    {
        [DataRow(10, 1400)]
        [DataRow(1, 500)]
        [DataRow(5, 900)]
        [DataRow(18, 2200)]
        [TestMethod()]
        public void HpErtekTest(int szint, double elvart)
        {
            Hos hos = new Hos("Parzival;a mágányos Hős;Fighter;A cél a kulcs! A cél a tojás!;500;100");
            Assert.AreEqual(elvart, hos.HpErtek(szint));
        }
    }
}