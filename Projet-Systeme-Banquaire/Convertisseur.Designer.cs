namespace Projet_Systeme_Banquaire
{
    partial class Convertisseur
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Convertisseur));
            buttonConvert = new Button();
            comboBoxFrom = new ComboBox();
            comboBoxTo = new ComboBox();
            textBoxAmount = new TextBox();
            labelResult = new Label();
            pictureBox1 = new PictureBox();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            SuspendLayout();
            // 
            // buttonConvert
            // 
            buttonConvert.Location = new Point(323, 350);
            buttonConvert.Name = "buttonConvert";
            buttonConvert.Size = new Size(112, 36);
            buttonConvert.TabIndex = 0;
            buttonConvert.Text = "Convertir";
            buttonConvert.UseVisualStyleBackColor = true;
            buttonConvert.Click += buttonConvert_Click;
            // 
            // comboBoxFrom
            // 
            comboBoxFrom.DropDownHeight = 80;
            comboBoxFrom.DropDownWidth = 182;
            comboBoxFrom.FormattingEnabled = true;
            comboBoxFrom.IntegralHeight = false;
            comboBoxFrom.Location = new Point(179, 198);
            comboBoxFrom.Name = "comboBoxFrom";
            comboBoxFrom.Size = new Size(182, 33);
            comboBoxFrom.TabIndex = 1;
            // 
            // comboBoxTo
            // 
            comboBoxTo.FormattingEnabled = true;
            comboBoxTo.Location = new Point(532, 198);
            comboBoxTo.Name = "comboBoxTo";
            comboBoxTo.Size = new Size(182, 33);
            comboBoxTo.TabIndex = 2;
            // 
            // textBoxAmount
            // 
            textBoxAmount.ForeColor = SystemColors.GrayText;
            textBoxAmount.Location = new Point(12, 200);
            textBoxAmount.Name = "textBoxAmount";
            textBoxAmount.Size = new Size(150, 31);
            textBoxAmount.TabIndex = 3;
            textBoxAmount.Text = "Entrez une valeur";
            textBoxAmount.MouseDown += textBoxAmount_MouseDown;
            // 
            // labelResult
            // 
            labelResult.AutoSize = true;
            labelResult.Font = new Font("Segoe UI", 24F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 0);
            labelResult.Location = new Point(114, 51);
            labelResult.Name = "labelResult";
            labelResult.Size = new Size(0, 65);
            labelResult.TabIndex = 4;
            // 
            // pictureBox1
            // 
            pictureBox1.Image = (Image)resources.GetObject("pictureBox1.Image");
            pictureBox1.Location = new Point(383, 179);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(116, 75);
            pictureBox1.SizeMode = PictureBoxSizeMode.StretchImage;
            pictureBox1.TabIndex = 5;
            pictureBox1.TabStop = false;
            // 
            // Convertisseur
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(pictureBox1);
            Controls.Add(labelResult);
            Controls.Add(textBoxAmount);
            Controls.Add(comboBoxTo);
            Controls.Add(comboBoxFrom);
            Controls.Add(buttonConvert);
            Name = "Convertisseur";
            Text = "Form4";
            Load += Convertisseur_Load;
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button buttonConvert;
        private ComboBox comboBoxFrom;
        private ComboBox comboBoxTo;
        private TextBox textBoxAmount;
        private Label labelResult;
        private PictureBox pictureBox1;
    }
}