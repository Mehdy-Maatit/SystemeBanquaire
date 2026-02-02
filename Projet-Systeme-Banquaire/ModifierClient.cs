using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Data.SqlClient;
using System.Text.RegularExpressions;

namespace Projet_Systeme_Banquaire
{
    public partial class ModifierClient : Form
    {
        private GestionnaireClient parentForm;
        private int clientId;
        private string connectionString = "Data Source=(LocalDB)\\MSSQLLocalDB;AttachDbFilename=C:\\Users\\mehdy\\Desktop\\Projet-Systeme-Banquaire\\Projet-Systeme-Banquaire\\Database1.mdf;Integrated Security=True"; 

        // Constructeur
        public ModifierClient(GestionnaireClient parent, int id)
        {
            InitializeComponent();
            this.parentForm = parent;
            this.clientId = id;
            ChargerInformationsClient();
        }

       

        // Charger les informations du client dans les champs
        private void ChargerInformationsClient()
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();
                string query = "SELECT prenom, nom, mail, telephone, solde FROM Clients WHERE Id = @Id";

                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@Id", clientId);
                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            txtPrenom.Text = reader["prenom"].ToString();
                            txtNom.Text = reader["nom"].ToString();
                            txtMail.Text = reader["mail"].ToString();
                            txtTelephone.Text = reader["telephone"].ToString();
                            txtSolde.Text = reader["solde"].ToString();
                        }
                    }
                }
            }
        }

        public ModifierClient()
        {
            InitializeComponent();
        }

        public void button1_Click(object sender, EventArgs e)
        {
            string email = txtMail.Text.Trim();

            // Vérification du format d'e-mail avec Regex
            Regex regexEmail = new Regex(@"^[^@\s]+@[^@\s]+\.[^@\s]+$");
            if (!regexEmail.IsMatch(email))
            {
                MessageBox.Show("Veuillez entrer une adresse e-mail valide.", "E-mail invalide", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();

                // Vérifier si un autre client a déjà ce mail
                string checkQuery = "SELECT COUNT(*) FROM Clients WHERE mail = @Mail AND Id != @Id";
                using (SqlCommand checkCmd = new SqlCommand(checkQuery, conn))
                {
                    checkCmd.Parameters.AddWithValue("@Mail", email);
                    checkCmd.Parameters.AddWithValue("@Id", clientId);
                    int count = (int)checkCmd.ExecuteScalar();
                    if (count > 0)
                    {
                        MessageBox.Show("Cette adresse e-mail est déjà utilisée par un autre client.", "Doublon e-mail", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return;
                    }
                }

                // Mise à jour du client
                string query = "UPDATE Clients SET prenom = @Prenom, nom = @Nom, mail = @Mail, telephone = @Telephone, solde = @Solde, adresse = @Adresse WHERE Id = @Id";

                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@Prenom", txtPrenom.Text);
                    cmd.Parameters.AddWithValue("@Nom", txtNom.Text);
                    cmd.Parameters.AddWithValue("@Mail", email);

                    // Téléphone
                    if (!int.TryParse(txtTelephone.Text, out int telephone))
                    {
                        MessageBox.Show("Numéro de téléphone invalide !");
                        return;
                    }
                    cmd.Parameters.AddWithValue("@Telephone", telephone);

                    // Solde
                    if (!decimal.TryParse(txtSolde.Text.Replace(" ", "").Replace("$", "").Replace(",", "."), out decimal solde))
                    {
                        MessageBox.Show("Solde invalide !");
                        return;
                    }
                    cmd.Parameters.AddWithValue("@Solde", solde);

                    // Adresse
                    cmd.Parameters.AddWithValue("@Adresse", string.IsNullOrEmpty(txtAdresse.Text) ? DBNull.Value : (object)txtAdresse.Text);

                    cmd.Parameters.AddWithValue("@Id", clientId);

                    cmd.ExecuteNonQuery();
                }
            }

            // Rafraîchir l'affichage
            parentForm?.ChargerClient();

            MessageBox.Show("Client modifié avec succès !");
            this.Close();
        }

    }

}
