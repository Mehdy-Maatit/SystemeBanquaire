using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.Common;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Runtime.InteropServices;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.Window;

namespace Projet_Systeme_Banquaire
{


    public partial class Form1 : Form

    {
        SqlCommand cmd;
        SqlConnection cn;
        SqlDataReader dr;




        public const int WM_NCLBUTTONDOWN = 0xA1;
        public const int HTCAPTION = 0x2;

        [DllImport("user32.dll")]
        public static extern int SendMessage(IntPtr hWnd, int Msg, int wParam, int lParam);
        [DllImport("user32.dll")]
        public static extern bool ReleaseCapture();


        public Form1()
        {
            InitializeComponent();
            this.Font = new Font("", 10, FontStyle.Regular);


            // Associer l'événement au panel
            panel2.MouseDown += new MouseEventHandler(panel2_MouseDown);

        }




        private void button1_Click(object sender, EventArgs e)
        {
            if (txtpassword.Text != string.Empty || txtusername.Text != string.Empty)
            {

                SqlCommand cmd = new SqlCommand("select * from LoginTable1 where username='" + txtusername.Text + "' and password='" + txtpassword.Text + "'", cn);
                cmd.Connection = cn;
                dr = cmd.ExecuteReader();
                if (dr.Read())
                {
               
                    dr.Close();
                    this.Hide();
                    Form2 home = new Form2();
                    home.ShowDialog();
                }
                else
                {
                    dr.Close();
                    MessageBox.Show("Pseudo out mot de passe incorect ", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }

            }
            else
            {
                MessageBox.Show("Entrez une valeur dans le champ", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

        }






        private void Form1_Load(object sender, EventArgs e)
        {
            // Code à exécuter lors du chargement du formulaire
            cn = new SqlConnection(@"Data Source=(LocalDB)\MSSQLLocalDB;AttachDbFilename=C:\Users\mehdy\Desktop\Projet-Systeme-Banquaire\Projet-Systeme-Banquaire\Database1.mdf;Integrated Security=True");
            cn.Open();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            // Quitter l'application
            Application.Exit();
        }

        private void label1_Click(object sender, EventArgs e)
        {
            // Code à exécuter lors du clic sur le label (s'il est nécessaire)
        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {
            // Cet événement est déclenché lorsque le texte de textBox1 change (optionnel)
        }

        private void textBox2_TextChanged(object sender, EventArgs e)
        {
            // Cet événement est déclenché lorsque le texte de textBox2 change (optionnel)
        }

        private void textBox3_TextChanged(object sender, EventArgs e)
        {

        }

        private void label3_Click(object sender, EventArgs e)
        {

        }

        private void txtusername_MouseDown(object sender, MouseEventArgs e)
        {

        }

        private void button3_Click(object sender, EventArgs e)
        {
            this.Hide();


            // Crée une instance du nouveau formulaire
            Form3 form3 = new Form3();

            // Affiche le nouveau formulaire
            form3.ShowDialog();


        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {

        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void panel1_Paint_1(object sender, PaintEventArgs e)
        {

        }

        private void panel2_Paint(object sender, PaintEventArgs e)
        {

        }

        private void panel2_MouseDown(object sender, MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Left)
            {
                ReleaseCapture();
                SendMessage(this.Handle, WM_NCLBUTTONDOWN, HTCAPTION, 0);
            }
        }

        private void button4_Click(object sender, EventArgs e)
        {
            this.Close(); // Ferme la fenêtre actuelle
        }
    }
}
