using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Newtonsoft.Json; // Ajoute Newtonsoft.Json via NuGet pour parser JSON
using System.Net.Http;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace Projet_Systeme_Banquaire
{
    public partial class Convertisseur : Form
    {
        private const string API_KEY = "c1e7df0b11eaf3e72e356f2c"; // Remplace par ta clé API
        private const string BASE_URL = "https://v6.exchangerate-api.com/v6/";
        public Convertisseur()
        {
            InitializeComponent();
            LoadCurrencies();
        }

        private async void LoadCurrencies()
        {
            try
            {
                string url = $"{BASE_URL}{API_KEY}/latest/USD"; // Récupère les taux depuis USD
                using (HttpClient client = new HttpClient())
                {
                    string response = await client.GetStringAsync(url);
                    dynamic data = JsonConvert.DeserializeObject(response);

                    foreach (var currency in data.conversion_rates)
                    {
                        comboBoxFrom.Items.Add(currency.Name);
                        comboBoxTo.Items.Add(currency.Name);
                    }

                    comboBoxFrom.SelectedItem = "EUR"; // Devise par défaut
                    comboBoxTo.SelectedItem = "USD";
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erreur de connexion à l'API : " + ex.Message);
            }
        }

        private async void buttonConvert_Click(object sender, EventArgs e)
        {
            if (comboBoxFrom.SelectedItem == null || comboBoxTo.SelectedItem == null || textBoxAmount.Text == "")
            {
                MessageBox.Show("Remplissez tous les champs !");
                return;
            }

            string fromCurrency = comboBoxFrom.SelectedItem.ToString();
            string toCurrency = comboBoxTo.SelectedItem.ToString();
            double amount;

            if (!double.TryParse(textBoxAmount.Text, out amount))
            {
                MessageBox.Show("Veuillez entrer un montant valide.");
                return;
            }

            double rate = await GetExchangeRate(fromCurrency, toCurrency);

            labelResult.Text = AffichageChange(rate, amount,fromCurrency, toCurrency );
        }

        public string AffichageChange(double rate, double amount, string fromCurrency, string toCurrency)
        {
            double convertedAmount = amount * rate;
            return $"{amount} {fromCurrency} = {convertedAmount:F2} {toCurrency}";
        }


        private async Task<double> GetExchangeRate(string from, string to)
        {
            try
            {
                string url = $"{BASE_URL}{API_KEY}/pair/{from}/{to}";
                using (HttpClient client = new HttpClient())
                {
                    string response = await client.GetStringAsync(url);
                    dynamic data = JsonConvert.DeserializeObject(response);
                    return (double)data.conversion_rate;
                }
            }
            catch (Exception)
            {
                MessageBox.Show("Impossible d'obtenir le taux de change.");
                return 0;
            }
        }

        private void textBoxAmount_MouseDown(object sender, MouseEventArgs e)
        {
            textBoxAmount.SelectAll();
        }

        private void Convertisseur_Load(object sender, EventArgs e)
        {

        }
    }

}
