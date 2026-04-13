using Microsoft.VisualStudio.TestTools.UnitTesting;
using GLS_CLI;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Diagnostics.CodeAnalysis;

namespace GLS_CLI.Tests
{

    [TestClass()]
    public class ProgramTests
    {

        [TestMethod()]
        [DataRow(10, 100, 10)]
        [DataRow(16, 200, 8)]
        [DataRow(0, 0, 0)]

        public void AtlagosNapiFogyasztasKiszamitasTest(double liter, double kilometer, double elvart)
        {

            double eredmeny = Program.AtlagosNapiFogyasztasKiszamitas(liter, kilometer);

            Assert.AreEqual(elvart, eredmeny);

        }
    }
}