namespace Projet_Systeme_Banquaire
{
    partial class AjouterClient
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
            txtPrenom = new TextBox();
            txtNom = new TextBox();
            txtMail = new TextBox();
            txtTelephone = new TextBox();
            txtSolde = new TextBox();
            label1 = new Label();
            TxtPrenoù = new Label();
            label3 = new Label();
            label4 = new Label();
            label5 = new Label();
            button1 = new Button();
            txtAdresse = new TextBox();
            label2 = new Label();
            SuspendLayout();
            // 
            // txtPrenom
            // 
            txtPrenom.Location = new Point(312, 29);
            txtPrenom.Name = "txtPrenom";
            txtPrenom.Size = new Size(150, 31);
            txtPrenom.TabIndex = 0;
            txtPrenom.TextChanged += txtPrenom_TextChanged;
            // 
            // txtNom
            // 
            txtNom.Location = new Point(312, 89);
            txtNom.Name = "txtNom";
            txtNom.Size = new Size(150, 31);
            txtNom.TabIndex = 1;
            // 
            // txtMail
            // 
            txtMail.Location = new Point(312, 147);
            txtMail.Name = "txtMail";
            txtMail.Size = new Size(150, 31);
            txtMail.TabIndex = 2;
            // 
            // txtTelephone
            // 
            txtTelephone.Location = new Point(312, 208);
            txtTelephone.Name = "txtTelephone";
            txtTelephone.Size = new Size(150, 31);
            txtTelephone.TabIndex = 3;
            // 
            // txtSolde
            // 
            txtSolde.Location = new Point(312, 270);
            txtSolde.Name = "txtSolde";
            txtSolde.Size = new Size(150, 31);
            txtSolde.TabIndex = 4;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(225, 35);
            label1.Name = "label1";
            label1.Size = new Size(74, 25);
            label1.TabIndex = 5;
            label1.Text = "Prénom";
            // 
            // TxtPrenoù
            // 
            TxtPrenoù.AutoSize = true;
            TxtPrenoù.Location = new Point(247, 95);
            TxtPrenoù.Name = "TxtPrenoù";
            TxtPrenoù.Size = new Size(52, 25);
            TxtPrenoù.TabIndex = 6;
            TxtPrenoù.Text = "Nom";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(254, 153);
            label3.Name = "label3";
            label3.Size = new Size(45, 25);
            label3.TabIndex = 7;
            label3.Text = "mail";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(207, 214);
            label4.Name = "label4";
            label4.Size = new Size(92, 25);
            label4.TabIndex = 8;
            label4.Text = "Téléphone";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(128, 276);
            label5.Name = "label5";
            label5.Size = new Size(171, 25);
            label5.TabIndex = 9;
            label5.Text = "Montant de la solde";
            label5.Click += label5_Click;
            // 
            // button1
            // 
            button1.Location = new Point(312, 381);
            button1.Name = "button1";
            button1.Size = new Size(161, 34);
            button1.TabIndex = 10;
            button1.Text = "Ajouter un client";
            button1.UseVisualStyleBackColor = true;
            button1.Click += button1_Click;
            // 
            // txtAdresse
            // 
            txtAdresse.Location = new Point(312, 323);
            txtAdresse.Name = "txtAdresse";
            txtAdresse.Size = new Size(150, 31);
            txtAdresse.TabIndex = 11;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(225, 326);
            label2.Name = "label2";
            label2.Size = new Size(75, 25);
            label2.TabIndex = 12;
            label2.Text = "Adresse";
            // 
            // AjouterClient
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(label2);
            Controls.Add(txtAdresse);
            Controls.Add(button1);
            Controls.Add(label5);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(TxtPrenoù);
            Controls.Add(label1);
            Controls.Add(txtSolde);
            Controls.Add(txtTelephone);
            Controls.Add(txtMail);
            Controls.Add(txtNom);
            Controls.Add(txtPrenom);
            Name = "AjouterClient";
            Text = "Form4";
            Load += AjouterClient_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TextBox txtPrenom;
        private TextBox txtNom;
        private TextBox txtMail;
        private TextBox txtTelephone;
        private TextBox txtSolde;
        private Label label1;
        private Label TxtPrenoù;
        private Label label3;
        private Label label4;
        private Label label5;
        private Button button1;
        private TextBox txtAdresse;
        private Label label2;
    }
}