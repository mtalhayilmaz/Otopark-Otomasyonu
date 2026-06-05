namespace otopark_çalışma
{
    partial class Form1
    {
        /// <summary>
        ///Gerekli tasarımcı değişkeni.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///Kullanılan tüm kaynakları temizleyin.
        /// </summary>
        ///<param name="disposing">yönetilen kaynaklar dispose edilmeliyse doğru; aksi halde yanlış.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer üretilen kod

        /// <summary>
        /// Tasarımcı desteği için gerekli metot - bu metodun 
        ///içeriğini kod düzenleyici ile değiştirmeyin.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Form1));
            this.gbx1 = new System.Windows.Forms.GroupBox();
            this.button2 = new System.Windows.Forms.Button();
            this.btnGiris = new System.Windows.Forms.Button();
            this.label2 = new System.Windows.Forms.Label();
            this.cmbAracTuru = new System.Windows.Forms.ComboBox();
            this.txtPlaka = new System.Windows.Forms.TextBox();
            this.label1 = new System.Windows.Forms.Label();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.lblToplamKazanc = new System.Windows.Forms.Label();
            this.btnSıfırla = new System.Windows.Forms.Button();
            this.lblCikanSayisi = new System.Windows.Forms.Label();
            this.lblGirenSayisi = new System.Windows.Forms.Label();
            this.lblOtobus = new System.Windows.Forms.Label();
            this.lblKamyon = new System.Windows.Forms.Label();
            this.lblMotosiklet = new System.Windows.Forms.Label();
            this.lblOtomobil = new System.Windows.Forms.Label();
            this.lblBosYer = new System.Windows.Forms.Label();
            this.lblDoluYer = new System.Windows.Forms.Label();
            this.gbx1.SuspendLayout();
            this.groupBox1.SuspendLayout();
            this.SuspendLayout();
            // 
            // gbx1
            // 
            this.gbx1.BackColor = System.Drawing.Color.Ivory;
            resources.ApplyResources(this.gbx1, "gbx1");
            this.gbx1.Controls.Add(this.button2);
            this.gbx1.Controls.Add(this.btnGiris);
            this.gbx1.Controls.Add(this.label2);
            this.gbx1.Controls.Add(this.cmbAracTuru);
            this.gbx1.Controls.Add(this.txtPlaka);
            this.gbx1.Controls.Add(this.label1);
            this.gbx1.ForeColor = System.Drawing.SystemColors.ControlText;
            this.gbx1.Name = "gbx1";
            this.gbx1.TabStop = false;
            // 
            // button2
            // 
            resources.ApplyResources(this.button2, "button2");
            this.button2.Name = "button2";
            this.button2.UseVisualStyleBackColor = true;
            this.button2.Click += new System.EventHandler(this.button2_Click);
            // 
            // btnGiris
            // 
            resources.ApplyResources(this.btnGiris, "btnGiris");
            this.btnGiris.Name = "btnGiris";
            this.btnGiris.UseVisualStyleBackColor = true;
            this.btnGiris.Click += new System.EventHandler(this.btnGiris_Click_1);
            // 
            // label2
            // 
            resources.ApplyResources(this.label2, "label2");
            this.label2.Name = "label2";
            // 
            // cmbAracTuru
            // 
            this.cmbAracTuru.FormattingEnabled = true;
            this.cmbAracTuru.Items.AddRange(new object[] {
            resources.GetString("cmbAracTuru.Items"),
            resources.GetString("cmbAracTuru.Items1"),
            resources.GetString("cmbAracTuru.Items2"),
            resources.GetString("cmbAracTuru.Items3")});
            resources.ApplyResources(this.cmbAracTuru, "cmbAracTuru");
            this.cmbAracTuru.Name = "cmbAracTuru";
            // 
            // txtPlaka
            // 
            resources.ApplyResources(this.txtPlaka, "txtPlaka");
            this.txtPlaka.Name = "txtPlaka";
            // 
            // label1
            // 
            resources.ApplyResources(this.label1, "label1");
            this.label1.Name = "label1";
            // 
            // groupBox1
            // 
            this.groupBox1.BackColor = System.Drawing.Color.Ivory;
            this.groupBox1.Controls.Add(this.lblToplamKazanc);
            this.groupBox1.Controls.Add(this.btnSıfırla);
            this.groupBox1.Controls.Add(this.lblCikanSayisi);
            this.groupBox1.Controls.Add(this.lblGirenSayisi);
            this.groupBox1.Controls.Add(this.lblOtobus);
            this.groupBox1.Controls.Add(this.lblKamyon);
            this.groupBox1.Controls.Add(this.lblMotosiklet);
            this.groupBox1.Controls.Add(this.lblOtomobil);
            this.groupBox1.Controls.Add(this.lblBosYer);
            this.groupBox1.Controls.Add(this.lblDoluYer);
            resources.ApplyResources(this.groupBox1, "groupBox1");
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.TabStop = false;
            // 
            // lblToplamKazanc
            // 
            resources.ApplyResources(this.lblToplamKazanc, "lblToplamKazanc");
            this.lblToplamKazanc.ForeColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.lblToplamKazanc.Name = "lblToplamKazanc";
            // 
            // btnSıfırla
            // 
            this.btnSıfırla.ForeColor = System.Drawing.SystemColors.ActiveCaptionText;
            resources.ApplyResources(this.btnSıfırla, "btnSıfırla");
            this.btnSıfırla.Name = "btnSıfırla";
            this.btnSıfırla.UseVisualStyleBackColor = true;
            this.btnSıfırla.Click += new System.EventHandler(this.button3_Click);
            // 
            // lblCikanSayisi
            // 
            resources.ApplyResources(this.lblCikanSayisi, "lblCikanSayisi");
            this.lblCikanSayisi.ForeColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.lblCikanSayisi.Name = "lblCikanSayisi";
            // 
            // lblGirenSayisi
            // 
            resources.ApplyResources(this.lblGirenSayisi, "lblGirenSayisi");
            this.lblGirenSayisi.ForeColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.lblGirenSayisi.Name = "lblGirenSayisi";
            // 
            // lblOtobus
            // 
            resources.ApplyResources(this.lblOtobus, "lblOtobus");
            this.lblOtobus.ForeColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.lblOtobus.Name = "lblOtobus";
            // 
            // lblKamyon
            // 
            resources.ApplyResources(this.lblKamyon, "lblKamyon");
            this.lblKamyon.ForeColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.lblKamyon.Name = "lblKamyon";
            // 
            // lblMotosiklet
            // 
            resources.ApplyResources(this.lblMotosiklet, "lblMotosiklet");
            this.lblMotosiklet.ForeColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.lblMotosiklet.Name = "lblMotosiklet";
            // 
            // lblOtomobil
            // 
            resources.ApplyResources(this.lblOtomobil, "lblOtomobil");
            this.lblOtomobil.ForeColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.lblOtomobil.Name = "lblOtomobil";
            // 
            // lblBosYer
            // 
            resources.ApplyResources(this.lblBosYer, "lblBosYer");
            this.lblBosYer.ForeColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.lblBosYer.Name = "lblBosYer";
            // 
            // lblDoluYer
            // 
            resources.ApplyResources(this.lblDoluYer, "lblDoluYer");
            this.lblDoluYer.ForeColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.lblDoluYer.Name = "lblDoluYer";
            // 
            // Form1
            // 
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            resources.ApplyResources(this, "$this");
            this.BackColor = System.Drawing.SystemColors.Control;
            this.Controls.Add(this.groupBox1);
            this.Controls.Add(this.gbx1);
            this.ForeColor = System.Drawing.SystemColors.Control;
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.Name = "Form1";
            this.Load += new System.EventHandler(this.Form1_Load);
            this.gbx1.ResumeLayout(false);
            this.gbx1.PerformLayout();
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.GroupBox gbx1;
        private System.Windows.Forms.TextBox txtPlaka;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Button button2;
        private System.Windows.Forms.Button btnGiris;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.ComboBox cmbAracTuru;
        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.Label lblDoluYer;
        private System.Windows.Forms.Label lblBosYer;
        private System.Windows.Forms.Label lblMotosiklet;
        private System.Windows.Forms.Label lblOtomobil;
        private System.Windows.Forms.Label lblOtobus;
        private System.Windows.Forms.Label lblKamyon;
        private System.Windows.Forms.Label lblCikanSayisi;
        private System.Windows.Forms.Label lblGirenSayisi;
        private System.Windows.Forms.Button btnSıfırla;
        private System.Windows.Forms.Label lblToplamKazanc;
    }
}

