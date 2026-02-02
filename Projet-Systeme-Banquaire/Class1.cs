using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Projet_Systeme_Banquaire
{
    public class Class1
    {
        public string AffichageChange(double rate, double amount, string fromCurrency, string toCurrency)
        {
            double convertedAmount = amount * rate;
            return $"{amount} {fromCurrency} = {convertedAmount:F2} {toCurrency}";
        }
    }
}
