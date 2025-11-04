namespace Pengelolaan_obat
{
    partial class LaporanPage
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

        #region Component Designer generated code

        /// <summary> 
        /// Required method for Designer support - do not modify 
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.label1 = new System.Windows.Forms.Label();
            this.comboBox1 = new System.Windows.Forms.ComboBox();
            this.label2 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.dateTimePicker1 = new System.Windows.Forms.DateTimePicker();
            this.button1 = new System.Windows.Forms.Button();
            this.dataGridView1 = new System.Windows.Forms.DataGridView();
            this.labelTotalMasuk = new System.Windows.Forms.Label();
            this.labelTotalKeluar = new System.Windows.Forms.Label();
            this.labelSisaStok = new System.Windows.Forms.Label();
            this.labelHampirKedaluwarsa = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).BeginInit();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 16F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(617, 128);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(425, 37);
            this.label1.TabIndex = 0;
            this.label1.Text = "Laporan Pengelolaan Obat";
            // 
            // comboBox1
            // 
            this.comboBox1.Font = new System.Drawing.Font("Microsoft Tai Le", 8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.comboBox1.FormattingEnabled = true;
            this.comboBox1.Location = new System.Drawing.Point(449, 274);
            this.comboBox1.Name = "comboBox1";
            this.comboBox1.Size = new System.Drawing.Size(228, 29);
            this.comboBox1.TabIndex = 1;
            this.comboBox1.Text = "  Pilih";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.Location = new System.Drawing.Point(210, 272);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(215, 25);
            this.label2.TabIndex = 2;
            this.label2.Text = " Pilih Jenis Laporan :";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.Location = new System.Drawing.Point(774, 278);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(99, 25);
            this.label3.TabIndex = 3;
            this.label3.Text = "Periode :";
            // 
            // dateTimePicker1
            // 
            this.dateTimePicker1.Location = new System.Drawing.Point(901, 278);
            this.dateTimePicker1.Name = "dateTimePicker1";
            this.dateTimePicker1.Size = new System.Drawing.Size(200, 26);
            this.dateTimePicker1.TabIndex = 4;
            // 
            // button1
            // 
            this.button1.Location = new System.Drawing.Point(1179, 275);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(121, 35);
            this.button1.TabIndex = 5;
            this.button1.Text = "Tampilkan";
            this.button1.UseVisualStyleBackColor = true;
            this.button1.Click += new System.EventHandler(this.button1_Click);
            // 
            // dataGridView1
            // 
            this.dataGridView1.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dataGridView1.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridView1.Location = new System.Drawing.Point(215, 439);
            this.dataGridView1.Name = "dataGridView1";
            this.dataGridView1.RowHeadersWidth = 62;
            this.dataGridView1.RowTemplate.Height = 28;
            this.dataGridView1.Size = new System.Drawing.Size(1385, 292);
            this.dataGridView1.TabIndex = 6;
            // 
            // labelTotalMasuk
            // 
            this.labelTotalMasuk.AutoSize = true;
            this.labelTotalMasuk.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labelTotalMasuk.Location = new System.Drawing.Point(229, 852);
            this.labelTotalMasuk.Name = "labelTotalMasuk";
            this.labelTotalMasuk.Size = new System.Drawing.Size(144, 25);
            this.labelTotalMasuk.TabIndex = 7;
            this.labelTotalMasuk.Text = "Total Masuk :";
            // 
            // labelTotalKeluar
            // 
            this.labelTotalKeluar.AutoSize = true;
            this.labelTotalKeluar.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labelTotalKeluar.Location = new System.Drawing.Point(546, 852);
            this.labelTotalKeluar.Name = "labelTotalKeluar";
            this.labelTotalKeluar.Size = new System.Drawing.Size(143, 25);
            this.labelTotalKeluar.TabIndex = 8;
            this.labelTotalKeluar.Text = "Total Keluar :";
            // 
            // labelSisaStok
            // 
            this.labelSisaStok.AutoSize = true;
            this.labelSisaStok.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labelSisaStok.Location = new System.Drawing.Point(896, 852);
            this.labelSisaStok.Name = "labelSisaStok";
            this.labelSisaStok.Size = new System.Drawing.Size(118, 25);
            this.labelSisaStok.TabIndex = 9;
            this.labelSisaStok.Text = "Sisa Stok :";
            // 
            // labelHampirKedaluwarsa
            // 
            this.labelHampirKedaluwarsa.AutoSize = true;
            this.labelHampirKedaluwarsa.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labelHampirKedaluwarsa.Location = new System.Drawing.Point(1211, 852);
            this.labelHampirKedaluwarsa.Name = "labelHampirKedaluwarsa";
            this.labelHampirKedaluwarsa.Size = new System.Drawing.Size(224, 25);
            this.labelHampirKedaluwarsa.TabIndex = 10;
            this.labelHampirKedaluwarsa.Text = "Hampir Kedaluwarsa :";
            // 
            // LaporanPage
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.labelHampirKedaluwarsa);
            this.Controls.Add(this.labelSisaStok);
            this.Controls.Add(this.labelTotalKeluar);
            this.Controls.Add(this.labelTotalMasuk);
            this.Controls.Add(this.dataGridView1);
            this.Controls.Add(this.button1);
            this.Controls.Add(this.dateTimePicker1);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.comboBox1);
            this.Controls.Add(this.label1);
            this.Name = "LaporanPage";
            this.Size = new System.Drawing.Size(1699, 983);
            this.Load += new System.EventHandler(this.LaporanPage_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.ComboBox comboBox1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.DateTimePicker dateTimePicker1;
        private System.Windows.Forms.Button button1;
        private System.Windows.Forms.DataGridView dataGridView1;
        private System.Windows.Forms.Label labelTotalMasuk;
        private System.Windows.Forms.Label labelTotalKeluar;
        private System.Windows.Forms.Label labelSisaStok;
        private System.Windows.Forms.Label labelHampirKedaluwarsa;
    }
}
