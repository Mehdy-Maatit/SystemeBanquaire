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
using static System.Windows.Forms.VisualStyles.VisualStyleElement.ListView;


namespace Projet_Systeme_Banquaire
{
    public partial class AjouterClient : Form
    {

        // 🔹 Déclaration de la chaîne de connexion en tant que variable de classe
        private string connectionString = "Data Source=(LocalDB)\\MSSQLLocalDB;AttachDbFilename=C:\\Users\\mehdy\\Desktop\\Projet-Systeme-Banquaire\\Projet-Systeme-Banquaire\\Database1.mdf;Integrated Security=True";

        private GestionnaireClient parentForm; // 🔹 Stocke l'instance de GestionnaireClient

        public AjouterClient(GestionnaireClient parent)
        {
            InitializeComponent();
            this.parentForm = parent;
        }


        public AjouterClient()
        {
            InitializeComponent();
        }

        private void txtPrenom_TextChanged(object sender, EventArgs e)
        {

        }

        private void label5_Click(object sender, EventArgs e)
        {

        }

        private void AjouterClient_Load(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            string email = txtMail.Text.Trim();

            // Vérification du format de l'e-mail avec Regex
            Regex regexEmail = new Regex(@"^[^@\s]+@[^@\s]+\.[^@\s]+$");
            if (!regexEmail.IsMatch(email))
            {
                MessageBox.Show("Veuillez entrer une adresse e-mail valide (ex: exemple@mail.com).", "E-mail invalide", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();

                // Vérification d’unicité du mail
                using (SqlCommand checkCmd = new SqlCommand("SELECT COUNT(*) FROM Clients WHERE mail = @Mail", conn))
                {
                    checkCmd.Parameters.AddWithValue("@Mail", email);
                    int count = (int)checkCmd.ExecuteScalar();

                    if (count > 0)
                    {
                        MessageBox.Show("Cette adresse e-mail est déjà utilisée par un autre client.", "Doublon e-mail", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return;
                    }
                }

                // Requête d'insertion
                string query = "INSERT INTO Clients (prenom, nom, mail, telephone, solde, adresse) VALUES (@Prenom, @Nom, @Mail, @Telephone, @Solde, @Adresse)";

                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@Prenom", txtPrenom.Text);
                    cmd.Parameters.AddWithValue("@Nom", txtNom.Text);
                    cmd.Parameters.AddWithValue("@Mail", email);
                    cmd.Parameters.AddWithValue("@Adresse", string.IsNullOrEmpty(txtAdresse.Text) ? DBNull.Value : (object)txtAdresse.Text);

                    // Téléphone
                    if (!int.TryParse(txtTelephone.Text, out int telephone))
                    {
                        MessageBox.Show("Veuillez entrer un numéro de téléphone valide (chiffres uniquement).", "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        return;
                    }
                    cmd.Parameters.AddWithValue("@Telephone", telephone);

                    // Solde
                    if (!decimal.TryParse(txtSolde.Text.Replace(" ", "").Replace("$", "").Replace(",", "."), out decimal solde))
                    {
                        MessageBox.Show("Veuillez entrer un solde valide (nombre uniquement).", "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        return;
                    }
                    cmd.Parameters.AddWithValue("@Solde", solde);

                    // Exécution
                    cmd.ExecuteNonQuery();
                    MessageBox.Show("Client ajouté avec succès !", "Succès", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }

            // Rafraîchir la liste
            parentForm.ChargerClient();
            this.Close();
        }

    }
}
