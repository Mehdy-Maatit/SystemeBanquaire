namespace Projet_Systeme_Banquaire
{
    partial class GestionnaireClient
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            dgvClients = new DataGridView();
            button1 = new Button();
            button2 = new Button();
            button3 = new Button();
            txtRecherche = new TextBox();
            btnRecherche = new Button();
            lblTotalClients = new Label();
            ((System.ComponentModel.ISupportInitialize)dgvClients).BeginInit();
            SuspendLayout();
            // 
            // dgvClients
            // 
            dgvClients.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvClients.Location = new Point(209, 101);
            dgvClients.Name = "dgvClients";
            dgvClients.RowHeadersWidth = 62;
            dgvClients.Size = new Size(360, 366);
            dgvClients.TabIndex = 0;
            dgvClients.CellContentClick += dgvClients_CellContentClick;
            // 
            // button1
            // 
            button1.Location = new Point(95, 482);
            button1.Name = "button1";
            button1.Size = new Size(164, 34);
            button1.TabIndex = 1;
            button1.Text = "Ajouter un client";
            button1.UseVisualStyleBackColor = true;
            button1.Click += button1_Click;
            // 
            // button2
            // 
            button2.Location = new Point(311, 482);
            button2.Name = "button2";
            button2.Size = new Size(180, 34);
            button2.TabIndex = 2;
            button2.Text = "Supprimer un client";
            button2.UseVisualStyleBackColor = true;
            button2.Click += button2_Click;
            // 
            // button3
            // 
            button3.Location = new Point(543, 482);
            button3.Name = "button3";
            button3.Size = new Size(172, 34);
            button3.TabIndex = 3;
            button3.Text = "Modifier la table";
            button3.UseVisualStyleBackColor = true;
            button3.Click += button3_Click;
            // 
            // txtRecherche
            // 
            txtRecherche.Location = new Point(225, 57);
            txtRecherche.Name = "txtRecherche";
            txtRecherche.Size = new Size(150, 31);
            txtRecherche.TabIndex = 4;
            // 
            // btnRecherche
            // 
            btnRecherche.Location = new Point(402, 57);
            btnRecherche.Name = "btnRecherche";
            btnRecherche.Size = new Size(167, 34);
            btnRecherche.TabIndex = 5;
            btnRecherche.Text = "Rerchercher client";
            btnRecherche.UseVisualStyleBackColor = true;
            btnRecherche.Click += btnRecherche_Click;
            // 
            // lblTotalClients
            // 
            lblTotalClients.AutoSize = true;
            lblTotalClients.Location = new Point(-1, 229);
            lblTotalClients.Name = "lblTotalClients";
            lblTotalClients.Size = new Size(204, 25);
            lblTotalClients.TabIndex = 6;
            lblTotalClients.Text = "nombre total de clients: ";
            // 
            // GestionnaireClient
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 552);
            Controls.Add(lblTotalClients);
            Controls.Add(btnRecherche);
            Controls.Add(txtRecherche);
            Controls.Add(button3);
            Controls.Add(button2);
            Controls.Add(button1);
            Controls.Add(dgvClients);
            Name = "GestionnaireClient";
            Text = "Form4";
            Load += GestionnaireClient_Load;
            ((System.ComponentModel.ISupportInitialize)dgvClients).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private DataGridView dgvClients;
        private Button button1;
        private Button button2;
        private Button button3;
        private TextBox txtRecherche;
        private Button btnRecherche;
        private Label lblTotalClients;
    }
}