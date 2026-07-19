namespace ContadorDeVocales
{
    partial class FrmCountVowels
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FrmCountVowels));
            pictureBox1 = new PictureBox();
            pictureBox2 = new PictureBox();
            label1 = new Label();
            TxtPhrase = new TextBox();
            pictureBox3 = new PictureBox();
            pictureBox4 = new PictureBox();
            label2 = new Label();
            roundedPanel1 = new ContadorDeVocales.CustomControls.RoundedPanel();
            BtnClear = new ContadorDeVocales.CustomControls.OperationButton();
            BtnCountVowels = new ContadorDeVocales.CustomControls.OperationButton();
            roundedPanel2 = new ContadorDeVocales.CustomControls.RoundedPanel();
            LblResultado = new Label();
            folderBrowserDialog1 = new FolderBrowserDialog();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox2).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox3).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox4).BeginInit();
            roundedPanel1.SuspendLayout();
            roundedPanel2.SuspendLayout();
            SuspendLayout();
            // 
            // pictureBox1
            // 
            pictureBox1.Image = (Image)resources.GetObject("pictureBox1.Image");
            pictureBox1.Location = new Point(3, 3);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(901, 127);
            pictureBox1.TabIndex = 0;
            pictureBox1.TabStop = false;
            // 
            // pictureBox2
            // 
            pictureBox2.Image = (Image)resources.GetObject("pictureBox2.Image");
            pictureBox2.Location = new Point(12, 136);
            pictureBox2.Name = "pictureBox2";
            pictureBox2.Size = new Size(892, 94);
            pictureBox2.SizeMode = PictureBoxSizeMode.StretchImage;
            pictureBox2.TabIndex = 1;
            pictureBox2.TabStop = false;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Cambria", 14F, FontStyle.Bold);
            label1.ForeColor = Color.FromArgb(0, 64, 0);
            label1.Location = new Point(176, 39);
            label1.Name = "label1";
            label1.Size = new Size(165, 22);
            label1.TabIndex = 2;
            label1.Text = "Ingrese una frase:";
            // 
            // TxtPhrase
            // 
            TxtPhrase.Font = new Font("Segoe UI", 12F);
            TxtPhrase.Location = new Point(176, 64);
            TxtPhrase.Multiline = true;
            TxtPhrase.Name = "TxtPhrase";
            TxtPhrase.PlaceholderText = "Ejemplo: Hola mundo";
            TxtPhrase.Size = new Size(678, 56);
            TxtPhrase.TabIndex = 3;
            // 
            // pictureBox3
            // 
            pictureBox3.Image = (Image)resources.GetObject("pictureBox3.Image");
            pictureBox3.Location = new Point(52, 23);
            pictureBox3.Name = "pictureBox3";
            pictureBox3.Size = new Size(104, 97);
            pictureBox3.SizeMode = PictureBoxSizeMode.StretchImage;
            pictureBox3.TabIndex = 4;
            pictureBox3.TabStop = false;
            // 
            // pictureBox4
            // 
            pictureBox4.Image = (Image)resources.GetObject("pictureBox4.Image");
            pictureBox4.Location = new Point(52, 142);
            pictureBox4.Name = "pictureBox4";
            pictureBox4.Size = new Size(104, 86);
            pictureBox4.SizeMode = PictureBoxSizeMode.StretchImage;
            pictureBox4.TabIndex = 5;
            pictureBox4.TabStop = false;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Cambria", 14.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label2.ForeColor = Color.FromArgb(0, 64, 0);
            label2.Location = new Point(174, 154);
            label2.Name = "label2";
            label2.Size = new Size(103, 22);
            label2.TabIndex = 6;
            label2.Text = "Resultado:";
            // 
            // roundedPanel1
            // 
            roundedPanel1.BackColor = Color.FromArgb(250, 253, 255);
            roundedPanel1.Controls.Add(BtnClear);
            roundedPanel1.Controls.Add(BtnCountVowels);
            roundedPanel1.Controls.Add(roundedPanel2);
            roundedPanel1.Controls.Add(pictureBox3);
            roundedPanel1.Controls.Add(label2);
            roundedPanel1.Controls.Add(label1);
            roundedPanel1.Controls.Add(pictureBox4);
            roundedPanel1.Controls.Add(TxtPhrase);
            roundedPanel1.Location = new Point(12, 236);
            roundedPanel1.Name = "roundedPanel1";
            roundedPanel1.Padding = new Padding(20);
            roundedPanel1.Size = new Size(877, 369);
            roundedPanel1.TabIndex = 7;
            // 
            // BtnClear
            // 
            BtnClear.BackColor = Color.Transparent;
            BtnClear.FlatAppearance.BorderSize = 0;
            BtnClear.FlatAppearance.MouseDownBackColor = Color.Transparent;
            BtnClear.FlatAppearance.MouseOverBackColor = Color.Transparent;
            BtnClear.FlatStyle = FlatStyle.Flat;
            BtnClear.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            BtnClear.ForeColor = Color.ForestGreen;
            BtnClear.Location = new Point(441, 292);
            BtnClear.Name = "BtnClear";
            BtnClear.Size = new Size(289, 54);
            BtnClear.Symbol = "";
            BtnClear.TabIndex = 9;
            BtnClear.Text = "Limpiar";
            BtnClear.UseVisualStyleBackColor = false;
            BtnClear.Click += BtnClear_Click;
            // 
            // BtnCountVowels
            // 
            BtnCountVowels.BackColor = Color.Transparent;
            BtnCountVowels.FlatAppearance.BorderSize = 0;
            BtnCountVowels.FlatAppearance.MouseDownBackColor = Color.Transparent;
            BtnCountVowels.FlatAppearance.MouseOverBackColor = Color.Transparent;
            BtnCountVowels.FlatStyle = FlatStyle.Flat;
            BtnCountVowels.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            BtnCountVowels.ForeColor = Color.Green;
            BtnCountVowels.Location = new Point(146, 292);
            BtnCountVowels.Name = "BtnCountVowels";
            BtnCountVowels.Size = new Size(289, 54);
            BtnCountVowels.Symbol = "";
            BtnCountVowels.TabIndex = 8;
            BtnCountVowels.Text = "Contar Vocales";
            BtnCountVowels.UseVisualStyleBackColor = false;
            BtnCountVowels.Click += BtnCountVowels_Click;
            // 
            // roundedPanel2
            // 
            roundedPanel2.BackColor = Color.FromArgb(250, 253, 255);
            roundedPanel2.Controls.Add(LblResultado);
            roundedPanel2.Location = new Point(178, 185);
            roundedPanel2.Name = "roundedPanel2";
            roundedPanel2.Padding = new Padding(20);
            roundedPanel2.Size = new Size(676, 43);
            roundedPanel2.TabIndex = 7;
            // 
            // LblResultado
            // 
            LblResultado.AutoSize = true;
            LblResultado.Font = new Font("Cambria", 14.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            LblResultado.ForeColor = Color.FromArgb(0, 64, 0);
            LblResultado.Location = new Point(16, 10);
            LblResultado.Name = "LblResultado";
            LblResultado.Size = new Size(98, 22);
            LblResultado.TabIndex = 10;
            LblResultado.Text = "Resultado";
            LblResultado.Visible = false;
            // 
            // FrmCountVowels
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(901, 625);
            Controls.Add(roundedPanel1);
            Controls.Add(pictureBox2);
            Controls.Add(pictureBox1);
            Name = "FrmCountVowels";
            Text = "Contador de vocales";
            Load += Form1_Load;
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox2).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox3).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox4).EndInit();
            roundedPanel1.ResumeLayout(false);
            roundedPanel1.PerformLayout();
            roundedPanel2.ResumeLayout(false);
            roundedPanel2.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private PictureBox pictureBox1;
        private PictureBox pictureBox2;
        private Label label1;
        private TextBox TxtPhrase;
        private PictureBox pictureBox3;
        private PictureBox pictureBox4;
        private Label label2;
        private CustomControls.RoundedPanel roundedPanel1;
        private CustomControls.OperationButton BtnCountVowels;
        private CustomControls.RoundedPanel roundedPanel2;
        private FolderBrowserDialog folderBrowserDialog1;
        private CustomControls.OperationButton BtnClear;
        private Label LblResultado;
    }
}
