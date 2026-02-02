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

namespace Projet_Systeme_Banquaire
{
    public partial class GestionnaireClient : Form
    {
        private DataTable dtClients;
        private string connectionString = "Data Source=(LocalDB)\\MSSQLLocalDB;AttachDbFilename=C:\\Users\\mehdy\\Desktop\\Projet-Systeme-Banquaire\\Projet-Systeme-Banquaire\\Database1.mdf;Integrated Security=True";

        public GestionnaireClient()
        {
            InitializeComponent();
        }

        public void ChargerClient()
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();
                string query = "SELECT Id, prenom, nom, mail, telephone, solde, adresse FROM Clients";

                using (SqlDataAdapter adapter = new SqlDataAdapter(query, conn))
                {
                    dtClients = new DataTable();  // <-- on stocke dans la variable globale
                    adapter.Fill(dtClients);
                    dgvClients.DataSource = dtClients;
                    dgvClients.Columns["Id"].Visible = false;

                    // ➕ Mise à jour du label
                    lblTotalClients.Text = $"Total clients : {dtClients.Rows.Count}";
                }
            }
        }


        private void GestionnaireClient_Load(object sender, EventArgs e)
        {
            ChargerClient();
        }

        private void dgvClients_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            // Vide
        }

        private void button1_Click(object sender, EventArgs e)
        {
            AjouterClient formAjout = new AjouterClient(this);
            formAjout.ShowDialog();
        }

        private void button3_Click(object sender, EventArgs e)
        {
            if (dgvClients.SelectedRows.Count > 0)
            {
                int clientId = Convert.ToInt32(dgvClients.SelectedRows[0].Cells["Id"].Value);
                ModifierClient formModifier = new ModifierClient(this, clientId);
                formModifier.ShowDialog();
            }
            else
            {
                MessageBox.Show("Veuillez sélectionner un client à modifier !");
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            if (dgvClients.SelectedRows.Count > 0)
            {
                int clientId = Convert.ToInt32(dgvClients.SelectedRows[0].Cells["Id"].Value);

                DialogResult result = MessageBox.Show(
                    "Êtes-vous sûr de vouloir supprimer ce client ?",
                    "Confirmation",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Warning
                );

                if (result == DialogResult.Yes)
                {
                    try
                    {
                        using (SqlConnection conn = new SqlConnection(connectionString))
                        {
                            conn.Open();
                            string query = "DELETE FROM Clients WHERE Id = @Id";

                            using (SqlCommand cmd = new SqlCommand(query, conn))
                            {
                                cmd.Parameters.AddWithValue("@Id", clientId);
                                int rowsAffected = cmd.ExecuteNonQuery();

                                if (rowsAffected > 0)
                                {
                                    MessageBox.Show("Client supprimé avec succès !");
                                    ChargerClient();
                                }
                                else
                                {
                                    MessageBox.Show("Erreur : aucun client supprimé.");
                                }
                            }
                        }
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("Erreur lors de la suppression : " + ex.Message);
                    }
                }
            }
            else
            {
                MessageBox.Show("Veuillez sélectionner un client à supprimer !");
            }
        }

        private void btnRecherche_Click(object sender, EventArgs e)
        {
            string termeRecherche = txtRecherche.Text.Trim().ToLower();

            if (dtClients == null)
                return;

            if (string.IsNullOrWhiteSpace(termeRecherche))
            {
                // Si la recherche est vide, recharger les données d'origine
                dgvClients.DataSource = dtClients;
                return;
            }

            // Cloner le DataTable pour le manipuler
            DataTable tableTriee = dtClients.Clone();
            tableTriee.Columns.Add("Pertinence", typeof(int));

            foreach (DataRow row in dtClients.Rows)
            {
                string nom = row["nom"].ToString().ToLower();

                int pertinence = nom.Contains(termeRecherche) ? 1 : 0;

                DataRow newRow = tableTriee.NewRow();
                newRow.ItemArray = row.ItemArray;
                newRow["Pertinence"] = pertinence;

                tableTriee.Rows.Add(newRow);
            }

            // Trier par pertinence DESC (ceux qui correspondent en haut)
            DataView dv = new DataView(tableTriee);
            dv.Sort = "Pertinence DESC";

            // Masquer la colonne de pertinence
            dgvClients.DataSource = dv;
            if (dgvClients.Columns.Contains("Pertinence"))
                dgvClients.Columns["Pertinence"].Visible = false;
        }

    }
}
