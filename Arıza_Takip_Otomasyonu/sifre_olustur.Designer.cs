namespace Arıza_Takip_Otomasyonu
{
    partial class sifre_olustur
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
            this.components = new System.ComponentModel.Container();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(sifre_olustur));
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.sifre_yenile = new System.Windows.Forms.Button();
            this.ımageList1 = new System.Windows.Forms.ImageList(this.components);
            this.y_sifre_tekrar = new System.Windows.Forms.TextBox();
            this.y_sifre = new System.Windows.Forms.TextBox();
            this.label4 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.errorProvider1 = new System.Windows.Forms.ErrorProvider(this.components);
            this.toolTip1 = new System.Windows.Forms.ToolTip(this.components);
            this.groupBox1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.errorProvider1)).BeginInit();
            this.SuspendLayout();
            // 
            // groupBox1
            // 
            this.groupBox1.Controls.Add(this.sifre_yenile);
            this.groupBox1.Controls.Add(this.y_sifre_tekrar);
            this.groupBox1.Controls.Add(this.y_sifre);
            this.groupBox1.Controls.Add(this.label4);
            this.groupBox1.Controls.Add(this.label3);
            this.groupBox1.Controls.Add(this.label1);
            this.groupBox1.Controls.Add(this.label2);
            this.groupBox1.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.groupBox1.Location = new System.Drawing.Point(12, 12);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(364, 206);
            this.groupBox1.TabIndex = 0;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "Şifrenizi Belirleyiniz !!!";
            // 
            // sifre_yenile
            // 
            this.sifre_yenile.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.sifre_yenile.ImageKey = "Adsız-2.png";
            this.sifre_yenile.ImageList = this.ımageList1;
            this.sifre_yenile.Location = new System.Drawing.Point(179, 140);
            this.sifre_yenile.Name = "sifre_yenile";
            this.sifre_yenile.Size = new System.Drawing.Size(132, 41);
            this.sifre_yenile.TabIndex = 7;
            this.sifre_yenile.Text = "Şifremi Oluştur";
            this.sifre_yenile.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.sifre_yenile.UseVisualStyleBackColor = true;
            this.sifre_yenile.Click += new System.EventHandler(this.sifre_yenile_Click);
            // 
            // ımageList1
            // 
            this.ımageList1.ImageStream = ((System.Windows.Forms.ImageListStreamer)(resources.GetObject("ımageList1.ImageStream")));
            this.ımageList1.TransparentColor = System.Drawing.Color.Transparent;
            this.ımageList1.Images.SetKeyName(0, "Adsız-2.png");
            // 
            // y_sifre_tekrar
            // 
            this.y_sifre_tekrar.Location = new System.Drawing.Point(161, 101);
            this.y_sifre_tekrar.MaxLength = 8;
            this.y_sifre_tekrar.Name = "y_sifre_tekrar";
            this.y_sifre_tekrar.Size = new System.Drawing.Size(150, 20);
            this.y_sifre_tekrar.TabIndex = 6;
            this.y_sifre_tekrar.UseSystemPasswordChar = true;
            this.y_sifre_tekrar.TextChanged += new System.EventHandler(this.y_sifre_tekrar_TextChanged);
            // 
            // y_sifre
            // 
            this.y_sifre.Location = new System.Drawing.Point(161, 46);
            this.y_sifre.MaxLength = 8;
            this.y_sifre.Name = "y_sifre";
            this.y_sifre.Size = new System.Drawing.Size(150, 20);
            this.y_sifre.TabIndex = 5;
            this.y_sifre.UseSystemPasswordChar = true;
            this.y_sifre.TextChanged += new System.EventHandler(this.y_sifre_TextChanged);
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(144, 104);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(11, 13);
            this.label4.TabIndex = 4;
            this.label4.Text = ":";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(144, 49);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(11, 13);
            this.label3.TabIndex = 3;
            this.label3.Text = ":";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(14, 49);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(124, 13);
            this.label1.TabIndex = 1;
            this.label1.Text = "Yeni Şifrenizi Giriniz ";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(6, 104);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(132, 13);
            this.label2.TabIndex = 2;
            this.label2.Text = "Şifrenizi Tekrar Giriniz";
            // 
            // errorProvider1
            // 
            this.errorProvider1.ContainerControl = this;
            // 
            // toolTip1
            // 
            this.toolTip1.AutoPopDelay = 5000;
            this.toolTip1.InitialDelay = 100;
            this.toolTip1.ReshowDelay = 3000;
            this.toolTip1.ToolTipIcon = System.Windows.Forms.ToolTipIcon.Info;
            this.toolTip1.ToolTipTitle = "Bilgi";
            // 
            // sifre_olustur
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(388, 234);
            this.Controls.Add(this.groupBox1);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.MaximizeBox = false;
            this.Name = "sifre_olustur";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Şifrenizi Oluşturun";
            this.Load += new System.EventHandler(this.sifre_olustur_Load);
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.errorProvider1)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.TextBox y_sifre_tekrar;
        private System.Windows.Forms.TextBox y_sifre;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Button sifre_yenile;
        private System.Windows.Forms.ImageList ımageList1;
        private System.Windows.Forms.ErrorProvider errorProvider1;
        private System.Windows.Forms.ToolTip toolTip1;
    }
}