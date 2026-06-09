namespace Arıza_Takip_Otomasyonu
{
    partial class onay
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
            this.textBox1 = new System.Windows.Forms.TextBox();
            this.onayla = new System.Windows.Forms.Button();
            this.vazgeç = new System.Windows.Forms.Button();
            this.ımageList1 = new System.Windows.Forms.ImageList(this.components);
            this.acıklama = new System.Windows.Forms.ToolTip(this.components);
            this.errorProvider1 = new System.Windows.Forms.ErrorProvider(this.components);
            ((System.ComponentModel.ISupportInitialize)(this.errorProvider1)).BeginInit();
            this.SuspendLayout();
            // 
            // textBox1
            // 
            this.textBox1.Location = new System.Drawing.Point(4, 5);
            this.textBox1.MaxLength = 8;
            this.textBox1.Name = "textBox1";
            this.textBox1.Size = new System.Drawing.Size(150, 20);
            this.textBox1.TabIndex = 2;
            this.textBox1.UseSystemPasswordChar = true;
            this.textBox1.Click += new System.EventHandler(this.textBox1_Click);
            this.textBox1.TextChanged += new System.EventHandler(this.textBox1_TextChanged);
            // 
            // onayla
            // 
            this.onayla.Location = new System.Drawing.Point(169, 3);
            this.onayla.Name = "onayla";
            this.onayla.Size = new System.Drawing.Size(75, 23);
            this.onayla.TabIndex = 0;
            this.onayla.Text = "Onayla";
            this.onayla.UseVisualStyleBackColor = true;
            this.onayla.Click += new System.EventHandler(this.onayla_Click);
            // 
            // vazgeç
            // 
            this.vazgeç.DialogResult = System.Windows.Forms.DialogResult.Cancel;
            this.vazgeç.Location = new System.Drawing.Point(245, 3);
            this.vazgeç.Name = "vazgeç";
            this.vazgeç.Size = new System.Drawing.Size(75, 23);
            this.vazgeç.TabIndex = 1;
            this.vazgeç.Text = "Vazgeç";
            this.vazgeç.UseVisualStyleBackColor = true;
            this.vazgeç.Click += new System.EventHandler(this.vazgeç_Click);
            // 
            // ımageList1
            // 
            this.ımageList1.ColorDepth = System.Windows.Forms.ColorDepth.Depth8Bit;
            this.ımageList1.ImageSize = new System.Drawing.Size(16, 16);
            this.ımageList1.TransparentColor = System.Drawing.Color.Transparent;
            // 
            // acıklama
            // 
            this.acıklama.ToolTipIcon = System.Windows.Forms.ToolTipIcon.Info;
            this.acıklama.ToolTipTitle = "Şifrenizi Dogrulayın !!!";
            // 
            // errorProvider1
            // 
            this.errorProvider1.ContainerControl = this;
            // 
            // onay
            // 
            this.AcceptButton = this.onayla;
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.CancelButton = this.vazgeç;
            this.ClientSize = new System.Drawing.Size(325, 28);
            this.ControlBox = false;
            this.Controls.Add(this.vazgeç);
            this.Controls.Add(this.onayla);
            this.Controls.Add(this.textBox1);
            this.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "onay";
            this.ShowIcon = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Load += new System.EventHandler(this.onay_Load);
            ((System.ComponentModel.ISupportInitialize)(this.errorProvider1)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.TextBox textBox1;
        private System.Windows.Forms.Button onayla;
        private System.Windows.Forms.Button vazgeç;
        private System.Windows.Forms.ImageList ımageList1;
        private System.Windows.Forms.ToolTip acıklama;
        private System.Windows.Forms.ErrorProvider errorProvider1;
    }
}