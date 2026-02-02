using Microsoft.VisualStudio.TestTools.UnitTesting;
using Projet_Systeme_Banquaire;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Convertisseur;

namespace Projet_Systeme_Banquaire.Tests
{
    [TestClass()]
    public class ConvertisseurTests
    {
        [TestMethod()]
        public void AffichageChangeTest()
        {
            double rate = 1;
            double amount = 3;
            string FromCurrency = "Euros";
            string ToCurrency = "Dollars";

            string ResultatAttendues = "3 Euros = 3 Dollars";
            Assert.AreEqual(ResultatAttendues, AffichageChange(amount, rate, FromCurrency, ToCurrency) );

        }
    }
}