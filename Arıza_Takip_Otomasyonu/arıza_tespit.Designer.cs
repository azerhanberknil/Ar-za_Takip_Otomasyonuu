namespace Arıza_Takip_Otomasyonu
{
    partial class arıza_tespit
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(arıza_tespit));
            this.group_a_tespit = new System.Windows.Forms.GroupBox();
            this.groupBox3 = new System.Windows.Forms.GroupBox();
            this.a_diger_text = new System.Windows.Forms.TextBox();
            this.a_p_ListBox = new System.Windows.Forms.CheckedListBox();
            this.a_t_dateTime = new System.Windows.Forms.DateTimePicker();
            this.label60 = new System.Windows.Forms.Label();
            this.label59 = new System.Windows.Forms.Label();
            this.label58 = new System.Windows.Forms.Label();
            this.a_takip_number = new System.Windows.Forms.TextBox();
            this.a_t_sebebi = new System.Windows.Forms.TextBox();
            this.label57 = new System.Windows.Forms.Label();
            this.label56 = new System.Windows.Forms.Label();
            this.label55 = new System.Windows.Forms.Label();
            this.groupBox2 = new System.Windows.Forms.GroupBox();
            this.groupBox5 = new System.Windows.Forms.GroupBox();
            this.fiyat = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.listBox1 = new System.Windows.Forms.ListBox();
            this.groupBox4 = new System.Windows.Forms.GroupBox();
            this.d_g_ListBox1 = new System.Windows.Forms.CheckedListBox();
            this.d_g_parca = new System.Windows.Forms.TextBox();
            this.b_t_kayit = new System.Windows.Forms.Button();
            this.ımageList1 = new System.Windows.Forms.ImageList(this.components);
            this.b_y_kaydet = new System.Windows.Forms.Button();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.dataGridView1 = new System.Windows.Forms.DataGridView();
            this.timer1 = new System.Windows.Forms.Timer(this.components);
            this.errorProvider1 = new System.Windows.Forms.ErrorProvider(this.components);
            this.islem_onay = new System.Windows.Forms.Button();
            this.group_a_tespit.SuspendLayout();
            this.groupBox3.SuspendLayout();
            this.groupBox2.SuspendLayout();
            this.groupBox5.SuspendLayout();
            this.groupBox4.SuspendLayout();
            this.groupBox1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.errorProvider1)).BeginInit();
            this.SuspendLayout();
            // 
            // group_a_tespit
            // 
            this.group_a_tespit.Controls.Add(this.groupBox3);
            this.group_a_tespit.Controls.Add(this.a_t_dateTime);
            this.group_a_tespit.Controls.Add(this.label60);
            this.group_a_tespit.Controls.Add(this.label59);
            this.group_a_tespit.Controls.Add(this.label58);
            this.group_a_tespit.Controls.Add(this.a_takip_number);
            this.group_a_tespit.Controls.Add(this.a_t_sebebi);
            this.group_a_tespit.Controls.Add(this.label57);
            this.group_a_tespit.Controls.Add(this.label56);
            this.group_a_tespit.Controls.Add(this.label55);
            this.group_a_tespit.Enabled = false;
            this.group_a_tespit.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.group_a_tespit.ForeColor = System.Drawing.Color.Navy;
            this.group_a_tespit.Location = new System.Drawing.Point(274, 12);
            this.group_a_tespit.Name = "group_a_tespit";
            this.group_a_tespit.Size = new System.Drawing.Size(357, 488);
            this.group_a_tespit.TabIndex = 1;
            this.group_a_tespit.TabStop = false;
            // 
            // groupBox3
            // 
            this.groupBox3.Controls.Add(this.a_diger_text);
            this.groupBox3.Controls.Add(this.a_p_ListBox);
            this.groupBox3.Location = new System.Drawing.Point(20, 118);
            this.groupBox3.Name = "groupBox3";
            this.groupBox3.Size = new System.Drawing.Size(331, 238);
            this.groupBox3.TabIndex = 12;
            this.groupBox3.TabStop = false;
            this.groupBox3.Text = "Arızalı Parçalar";
            // 
            // a_diger_text
            // 
            this.a_diger_text.Enabled = false;
            this.a_diger_text.Location = new System.Drawing.Point(12, 164);
            this.a_diger_text.Multiline = true;
            this.a_diger_text.Name = "a_diger_text";
            this.a_diger_text.Size = new System.Drawing.Size(297, 66);
            this.a_diger_text.TabIndex = 26;
            // 
            // a_p_ListBox
            // 
            this.a_p_ListBox.BackColor = System.Drawing.SystemColors.MenuBar;
            this.a_p_ListBox.CheckOnClick = true;
            this.a_p_ListBox.FormattingEnabled = true;
            this.a_p_ListBox.Location = new System.Drawing.Point(12, 19);
            this.a_p_ListBox.MultiColumn = true;
            this.a_p_ListBox.Name = "a_p_ListBox";
            this.a_p_ListBox.ScrollAlwaysVisible = true;
            this.a_p_ListBox.Size = new System.Drawing.Size(297, 139);
            this.a_p_ListBox.TabIndex = 0;
            this.a_p_ListBox.SelectedIndexChanged += new System.EventHandler(this.a_p_ListBox_SelectedIndexChanged);
            // 
            // a_t_dateTime
            // 
            this.a_t_dateTime.Location = new System.Drawing.Point(129, 80);
            this.a_t_dateTime.Name = "a_t_dateTime";
            this.a_t_dateTime.Size = new System.Drawing.Size(200, 20);
            this.a_t_dateTime.TabIndex = 2;
            // 
            // label60
            // 
            this.label60.AutoSize = true;
            this.label60.Location = new System.Drawing.Point(112, 361);
            this.label60.Name = "label60";
            this.label60.Size = new System.Drawing.Size(11, 13);
            this.label60.TabIndex = 7;
            this.label60.Text = ":";
            // 
            // label59
            // 
            this.label59.AutoSize = true;
            this.label59.Location = new System.Drawing.Point(112, 82);
            this.label59.Name = "label59";
            this.label59.Size = new System.Drawing.Size(11, 13);
            this.label59.TabIndex = 6;
            this.label59.Text = ":";
            // 
            // label58
            // 
            this.label58.AutoSize = true;
            this.label58.Location = new System.Drawing.Point(112, 41);
            this.label58.Name = "label58";
            this.label58.Size = new System.Drawing.Size(11, 13);
            this.label58.TabIndex = 5;
            this.label58.Text = ":";
            // 
            // a_takip_number
            // 
            this.a_takip_number.Enabled = false;
            this.a_takip_number.Location = new System.Drawing.Point(129, 38);
            this.a_takip_number.Name = "a_takip_number";
            this.a_takip_number.Size = new System.Drawing.Size(200, 20);
            this.a_takip_number.TabIndex = 1;
            // 
            // a_t_sebebi
            // 
            this.a_t_sebebi.Location = new System.Drawing.Point(129, 362);
            this.a_t_sebebi.Multiline = true;
            this.a_t_sebebi.Name = "a_t_sebebi";
            this.a_t_sebebi.Size = new System.Drawing.Size(200, 101);
            this.a_t_sebebi.TabIndex = 4;
            this.a_t_sebebi.MouseClick += new System.Windows.Forms.MouseEventHandler(this.a_t_sebebi_MouseClick);
            // 
            // label57
            // 
            this.label57.AutoSize = true;
            this.label57.ForeColor = System.Drawing.Color.Black;
            this.label57.Location = new System.Drawing.Point(28, 361);
            this.label57.Name = "label57";
            this.label57.Size = new System.Drawing.Size(78, 13);
            this.label57.TabIndex = 2;
            this.label57.Text = "Arıza Sebebi";
            // 
            // label56
            // 
            this.label56.AutoSize = true;
            this.label56.ForeColor = System.Drawing.Color.Black;
            this.label56.Location = new System.Drawing.Point(28, 82);
            this.label56.Name = "label56";
            this.label56.Size = new System.Drawing.Size(78, 13);
            this.label56.TabIndex = 1;
            this.label56.Text = "Tespit Tarihi";
            // 
            // label55
            // 
            this.label55.AutoSize = true;
            this.label55.ForeColor = System.Drawing.Color.Black;
            this.label55.Location = new System.Drawing.Point(17, 41);
            this.label55.Name = "label55";
            this.label55.Size = new System.Drawing.Size(89, 13);
            this.label55.TabIndex = 0;
            this.label55.Text = "Takip_Number";
            // 
            // groupBox2
            // 
            this.groupBox2.Controls.Add(this.groupBox5);
            this.groupBox2.Controls.Add(this.groupBox4);
            this.groupBox2.Enabled = false;
            this.groupBox2.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.groupBox2.Location = new System.Drawing.Point(642, 12);
            this.groupBox2.Name = "groupBox2";
            this.groupBox2.Size = new System.Drawing.Size(315, 421);
            this.groupBox2.TabIndex = 11;
            this.groupBox2.TabStop = false;
            // 
            // groupBox5
            // 
            this.groupBox5.Controls.Add(this.fiyat);
            this.groupBox5.Controls.Add(this.label1);
            this.groupBox5.Controls.Add(this.listBox1);
            this.groupBox5.ForeColor = System.Drawing.Color.Maroon;
            this.groupBox5.Location = new System.Drawing.Point(6, 266);
            this.groupBox5.Name = "groupBox5";
            this.groupBox5.Size = new System.Drawing.Size(297, 145);
            this.groupBox5.TabIndex = 27;
            this.groupBox5.TabStop = false;
            this.groupBox5.Text = "Değişmesi Gereken Parçalar";
            // 
            // fiyat
            // 
            this.fiyat.AutoSize = true;
            this.fiyat.Location = new System.Drawing.Point(110, 117);
            this.fiyat.Name = "fiyat";
            this.fiyat.Size = new System.Drawing.Size(31, 13);
            this.fiyat.TabIndex = 30;
            this.fiyat.Text = "......";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(7, 117);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(87, 13);
            this.label1.TabIndex = 29;
            this.label1.Text = "Toplam Fiyat :";
            // 
            // listBox1
            // 
            this.listBox1.FormattingEnabled = true;
            this.listBox1.HorizontalScrollbar = true;
            this.listBox1.Location = new System.Drawing.Point(10, 20);
            this.listBox1.MultiColumn = true;
            this.listBox1.Name = "listBox1";
            this.listBox1.Size = new System.Drawing.Size(266, 82);
            this.listBox1.TabIndex = 28;
            // 
            // groupBox4
            // 
            this.groupBox4.Controls.Add(this.d_g_ListBox1);
            this.groupBox4.Controls.Add(this.d_g_parca);
            this.groupBox4.Location = new System.Drawing.Point(6, 19);
            this.groupBox4.Name = "groupBox4";
            this.groupBox4.Size = new System.Drawing.Size(303, 241);
            this.groupBox4.TabIndex = 27;
            this.groupBox4.TabStop = false;
            this.groupBox4.Text = "Değiştirlmesi Gereken Parçalar";
            // 
            // d_g_ListBox1
            // 
            this.d_g_ListBox1.BackColor = System.Drawing.SystemColors.MenuBar;
            this.d_g_ListBox1.CheckOnClick = true;
            this.d_g_ListBox1.FormattingEnabled = true;
            this.d_g_ListBox1.Location = new System.Drawing.Point(10, 19);
            this.d_g_ListBox1.MultiColumn = true;
            this.d_g_ListBox1.Name = "d_g_ListBox1";
            this.d_g_ListBox1.ScrollAlwaysVisible = true;
            this.d_g_ListBox1.Size = new System.Drawing.Size(272, 139);
            this.d_g_ListBox1.TabIndex = 26;
            this.d_g_ListBox1.SelectedIndexChanged += new System.EventHandler(this.d_g_ListBox1_SelectedIndexChanged);
            // 
            // d_g_parca
            // 
            this.d_g_parca.Enabled = false;
            this.d_g_parca.Location = new System.Drawing.Point(6, 164);
            this.d_g_parca.Multiline = true;
            this.d_g_parca.Name = "d_g_parca";
            this.d_g_parca.Size = new System.Drawing.Size(272, 66);
            this.d_g_parca.TabIndex = 25;
            this.d_g_parca.MouseEnter += new System.EventHandler(this.diğer_text_MouseEnter);
            // 
            // b_t_kayit
            // 
            this.b_t_kayit.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.b_t_kayit.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.b_t_kayit.ImageKey = "yeni_kayit.png";
            this.b_t_kayit.ImageList = this.ımageList1;
            this.b_t_kayit.Location = new System.Drawing.Point(674, 462);
            this.b_t_kayit.Name = "b_t_kayit";
            this.b_t_kayit.Size = new System.Drawing.Size(92, 38);
            this.b_t_kayit.TabIndex = 29;
            this.b_t_kayit.Text = "Düzenle";
            this.b_t_kayit.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.b_t_kayit.UseVisualStyleBackColor = true;
            this.b_t_kayit.Click += new System.EventHandler(this.b_t_kayit_Click);
            // 
            // ımageList1
            // 
            this.ımageList1.ImageStream = ((System.Windows.Forms.ImageListStreamer)(resources.GetObject("ımageList1.ImageStream")));
            this.ımageList1.TransparentColor = System.Drawing.Color.Transparent;
            this.ımageList1.Images.SetKeyName(0, "1368610396_archive-insert-directory.png");
            this.ımageList1.Images.SetKeyName(1, "yeni_kayit.png");
            this.ımageList1.Images.SetKeyName(2, "sil.png");
            // 
            // b_y_kaydet
            // 
            this.b_y_kaydet.Enabled = false;
            this.b_y_kaydet.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.b_y_kaydet.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.b_y_kaydet.ImageKey = "1368610396_archive-insert-directory.png";
            this.b_y_kaydet.ImageList = this.ımageList1;
            this.b_y_kaydet.Location = new System.Drawing.Point(772, 462);
            this.b_y_kaydet.Name = "b_y_kaydet";
            this.b_y_kaydet.Size = new System.Drawing.Size(148, 38);
            this.b_y_kaydet.TabIndex = 28;
            this.b_y_kaydet.Text = "Bilgilerimi Kaydet";
            this.b_y_kaydet.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.b_y_kaydet.UseVisualStyleBackColor = true;
            this.b_y_kaydet.Click += new System.EventHandler(this.b_y_kaydet_Click);
            // 
            // groupBox1
            // 
            this.groupBox1.Controls.Add(this.islem_onay);
            this.groupBox1.Controls.Add(this.dataGridView1);
            this.groupBox1.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.groupBox1.Location = new System.Drawing.Point(12, 12);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(256, 488);
            this.groupBox1.TabIndex = 12;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "Cihaz Teknik Bilgileri";
            // 
            // dataGridView1
            // 
            this.dataGridView1.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridView1.Location = new System.Drawing.Point(6, 19);
            this.dataGridView1.Name = "dataGridView1";
            this.dataGridView1.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dataGridView1.Size = new System.Drawing.Size(243, 399);
            this.dataGridView1.TabIndex = 13;
            // 
            // timer1
            // 
            this.timer1.Interval = 60000;
            this.timer1.Tick += new System.EventHandler(this.timer1_Tick);
            // 
            // errorProvider1
            // 
            this.errorProvider1.ContainerControl = this;
            // 
            // islem_onay
            // 
            this.islem_onay.Enabled = false;
            this.islem_onay.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.islem_onay.ForeColor = System.Drawing.Color.Maroon;
            this.islem_onay.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.islem_onay.ImageKey = "sil.png";
            this.islem_onay.ImageList = this.ımageList1;
            this.islem_onay.Location = new System.Drawing.Point(6, 445);
            this.islem_onay.Name = "islem_onay";
            this.islem_onay.Size = new System.Drawing.Size(77, 37);
            this.islem_onay.TabIndex = 31;
            this.islem_onay.Text = "Kapat";
            this.islem_onay.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.islem_onay.UseVisualStyleBackColor = true;
            this.islem_onay.Click += new System.EventHandler(this.islem_onay_Click);
            // 
            // arıza_tespit
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(969, 504);
            this.Controls.Add(this.b_t_kayit);
            this.Controls.Add(this.b_y_kaydet);
            this.Controls.Add(this.groupBox1);
            this.Controls.Add(this.groupBox2);
            this.Controls.Add(this.group_a_tespit);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.MaximizeBox = false;
            this.Name = "arıza_tespit";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Arıza Tespit Bilgi Girişi";
            this.Load += new System.EventHandler(this.arıza_tespit_Load);
            this.group_a_tespit.ResumeLayout(false);
            this.group_a_tespit.PerformLayout();
            this.groupBox3.ResumeLayout(false);
            this.groupBox3.PerformLayout();
            this.groupBox2.ResumeLayout(false);
            this.groupBox5.ResumeLayout(false);
            this.groupBox5.PerformLayout();
            this.groupBox4.ResumeLayout(false);
            this.groupBox4.PerformLayout();
            this.groupBox1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.errorProvider1)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.GroupBox group_a_tespit;
        private System.Windows.Forms.DateTimePicker a_t_dateTime;
        private System.Windows.Forms.Label label60;
        private System.Windows.Forms.Label label59;
        private System.Windows.Forms.Label label58;
        private System.Windows.Forms.TextBox a_takip_number;
        private System.Windows.Forms.TextBox a_t_sebebi;
        private System.Windows.Forms.Label label57;
        private System.Windows.Forms.Label label56;
        private System.Windows.Forms.Label label55;
        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.DataGridView dataGridView1;
        private System.Windows.Forms.GroupBox groupBox2;
        private System.Windows.Forms.TextBox d_g_parca;
        private System.Windows.Forms.CheckedListBox d_g_ListBox1;
        private System.Windows.Forms.GroupBox groupBox3;
        private System.Windows.Forms.CheckedListBox a_p_ListBox;
        private System.Windows.Forms.TextBox a_diger_text;
        private System.Windows.Forms.GroupBox groupBox4;
        public System.Windows.Forms.ListBox listBox1;
        private System.Windows.Forms.GroupBox groupBox5;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Timer timer1;
        public System.Windows.Forms.Label fiyat;
        private System.Windows.Forms.Button b_t_kayit;
        private System.Windows.Forms.Button b_y_kaydet;
        private System.Windows.Forms.ImageList ımageList1;
        private System.Windows.Forms.ErrorProvider errorProvider1;
        private System.Windows.Forms.Button islem_onay;
    }
}