namespace WCA_PersonelKayitFormu
{
    partial class Form1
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
            panel1 = new Panel();
            cmbUnvan = new ComboBox();
            dateTimePicker1 = new DateTimePicker();
            pbResim = new PictureBox();
            txtTelefon = new MaskedTextBox();
            label5 = new Label();
            label4 = new Label();
            txtEmail = new TextBox();
            label3 = new Label();
            txtSoyad = new TextBox();
            label2 = new Label();
            txtAd = new TextBox();
            label1 = new Label();
            txtTCKimlikNo = new TextBox();
            btnEkle = new Button();
            listBox1 = new ListBox();
            panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pbResim).BeginInit();
            SuspendLayout();
            // 
            // panel1
            // 
            panel1.Controls.Add(btnEkle);
            panel1.Controls.Add(cmbUnvan);
            panel1.Controls.Add(dateTimePicker1);
            panel1.Controls.Add(pbResim);
            panel1.Controls.Add(txtTelefon);
            panel1.Controls.Add(label5);
            panel1.Controls.Add(label4);
            panel1.Controls.Add(txtEmail);
            panel1.Controls.Add(label3);
            panel1.Controls.Add(txtSoyad);
            panel1.Controls.Add(label2);
            panel1.Controls.Add(txtAd);
            panel1.Controls.Add(label1);
            panel1.Controls.Add(txtTCKimlikNo);
            panel1.Location = new Point(0, 0);
            panel1.Name = "panel1";
            panel1.Size = new Size(858, 365);
            panel1.TabIndex = 0;
            // 
            // cmbUnvan
            // 
            cmbUnvan.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbUnvan.FormattingEnabled = true;
            cmbUnvan.Items.AddRange(new object[] { "Lütfen Ünvan Seçiniz", "Eğitmen", "Satış Temsilcisi", "Developer", "Takim Lideri", "Direktor", "Genel Müdür" });
            cmbUnvan.Location = new Point(582, 81);
            cmbUnvan.Name = "cmbUnvan";
            cmbUnvan.Size = new Size(250, 28);
            cmbUnvan.TabIndex = 13;
            // 
            // dateTimePicker1
            // 
            dateTimePicker1.Location = new Point(582, 20);
            dateTimePicker1.Name = "dateTimePicker1";
            dateTimePicker1.Size = new Size(250, 27);
            dateTimePicker1.TabIndex = 12;
            // 
            // pbResim
            // 
            pbResim.Location = new Point(361, 42);
            pbResim.Name = "pbResim";
            pbResim.Size = new Size(163, 163);
            pbResim.TabIndex = 11;
            pbResim.TabStop = false;
            // 
            // txtTelefon
            // 
            txtTelefon.Location = new Point(176, 233);
            txtTelefon.Mask = "(999) 000-0000";
            txtTelefon.Name = "txtTelefon";
            txtTelefon.Size = new Size(131, 27);
            txtTelefon.TabIndex = 10;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(101, 236);
            label5.Name = "label5";
            label5.Size = new Size(69, 20);
            label5.TabIndex = 9;
            label5.Text = "Telefon : ";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(113, 185);
            label4.Name = "label4";
            label4.Size = new Size(57, 20);
            label4.TabIndex = 7;
            label4.Text = "Email : ";
            // 
            // txtEmail
            // 
            txtEmail.Location = new Point(176, 182);
            txtEmail.Name = "txtEmail";
            txtEmail.Size = new Size(133, 27);
            txtEmail.TabIndex = 6;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(109, 135);
            label3.Name = "label3";
            label3.Size = new Size(61, 20);
            label3.TabIndex = 5;
            label3.Text = "Soyad : ";
            // 
            // txtSoyad
            // 
            txtSoyad.Location = new Point(176, 132);
            txtSoyad.Name = "txtSoyad";
            txtSoyad.Size = new Size(133, 27);
            txtSoyad.TabIndex = 4;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(131, 80);
            label2.Name = "label2";
            label2.Size = new Size(39, 20);
            label2.TabIndex = 3;
            label2.Text = "Ad : ";
            // 
            // txtAd
            // 
            txtAd.Location = new Point(176, 77);
            txtAd.Name = "txtAd";
            txtAd.Size = new Size(133, 27);
            txtAd.TabIndex = 2;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(26, 29);
            label1.Name = "label1";
            label1.Size = new Size(144, 20);
            label1.TabIndex = 1;
            label1.Text = "TC Kimlik Numarası :";
            // 
            // txtTCKimlikNo
            // 
            txtTCKimlikNo.Location = new Point(176, 26);
            txtTCKimlikNo.Name = "txtTCKimlikNo";
            txtTCKimlikNo.Size = new Size(133, 27);
            txtTCKimlikNo.TabIndex = 0;
            // 
            // btnEkle
            // 
            btnEkle.Location = new Point(603, 294);
            btnEkle.Name = "btnEkle";
            btnEkle.Size = new Size(252, 68);
            btnEkle.TabIndex = 14;
            btnEkle.Text = "Ekle";
            btnEkle.UseVisualStyleBackColor = true;
            btnEkle.Click += btnEkle_Click;
            // 
            // listBox1
            // 
            listBox1.FormattingEnabled = true;
            listBox1.Location = new Point(12, 368);
            listBox1.Name = "listBox1";
            listBox1.Size = new Size(828, 204);
            listBox1.TabIndex = 1;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(870, 588);
            Controls.Add(listBox1);
            Controls.Add(panel1);
            Name = "Form1";
            Text = "Form1";
            Load += Form1_Load;
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)pbResim).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private Panel panel1;
        private ComboBox cmbUnvan;
        private DateTimePicker dateTimePicker1;
        private PictureBox pbResim;
        private MaskedTextBox txtTelefon;
        private Label label5;
        private Label label4;
        private TextBox txtEmail;
        private Label label3;
        private TextBox txtSoyad;
        private Label label2;
        private TextBox txtAd;
        private Label label1;
        private TextBox txtTCKimlikNo;
        private Button btnEkle;
        private ListBox listBox1;
    }
}
