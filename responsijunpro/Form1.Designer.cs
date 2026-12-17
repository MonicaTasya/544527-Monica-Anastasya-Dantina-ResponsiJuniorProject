namespace responsijunpro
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
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            label4 = new Label();
            label5 = new Label();
            label6 = new Label();
            label7 = new Label();
            label8 = new Label();
            label9 = new Label();
            label10 = new Label();
            label11 = new Label();
            label12 = new Label();
            tbNama = new TextBox();
            cbProyek = new ComboBox();
            cbStatus = new ComboBox();
            tbSelesai = new TextBox();
            tbBug = new TextBox();
            dvgPerforma = new DataGridView();
            btnInsert = new Button();
            btnUpdate = new Button();
            btnDelete = new Button();
            ((System.ComponentModel.ISupportInitialize)dvgPerforma).BeginInit();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 20.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.Location = new Point(295, 30);
            label1.Name = "label1";
            label1.Size = new Size(160, 37);
            label1.TabIndex = 0;
            label1.Text = "BayarDong";
            label1.Click += label1_Click;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI Semibold", 14.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label2.Location = new Point(213, 67);
            label2.Name = "label2";
            label2.Size = new Size(330, 25);
            label2.TabIndex = 1;
            label2.Text = "Developer Team Performance Tracker";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(58, 139);
            label3.Name = "label3";
            label3.Size = new Size(101, 15);
            label3.TabIndex = 2;
            label3.Text = "Nama Developer :";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(58, 171);
            label4.Name = "label4";
            label4.Size = new Size(75, 15);
            label4.TabIndex = 3;
            label4.Text = "Pilih Proyek :";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(58, 206);
            label5.Name = "label5";
            label5.Size = new Size(89, 15);
            label5.TabIndex = 4;
            label5.Text = "Status Kontrak :";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label6.Location = new Point(58, 111);
            label6.Name = "label6";
            label6.Size = new Size(119, 17);
            label6.TabIndex = 5;
            label6.Text = "DATA DEVELOPER";
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label7.Location = new Point(58, 254);
            label7.Name = "label7";
            label7.Size = new Size(98, 17);
            label7.TabIndex = 6;
            label7.Text = "DATA KINERJA";
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Location = new Point(58, 288);
            label8.Name = "label8";
            label8.Size = new Size(75, 15);
            label8.TabIndex = 7;
            label8.Text = "Fitur Selesai :";
            // 
            // label9
            // 
            label9.AutoSize = true;
            label9.Location = new Point(58, 317);
            label9.Name = "label9";
            label9.Size = new Size(75, 15);
            label9.TabIndex = 8;
            label9.Text = "Jumlah Bug :";
            // 
            // label10
            // 
            label10.AutoSize = true;
            label10.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label10.Location = new Point(58, 399);
            label10.Name = "label10";
            label10.Size = new Size(159, 17);
            label10.TabIndex = 9;
            label10.Text = "DAFTAR PERFORMA TIM";
            // 
            // label11
            // 
            label11.AutoSize = true;
            label11.Location = new Point(245, 288);
            label11.Name = "label11";
            label11.Size = new Size(151, 15);
            label11.TabIndex = 10;
            label11.Text = "(Jumlah fitur yg dikerjakan)";
            label11.Click += label11_Click;
            // 
            // label12
            // 
            label12.AutoSize = true;
            label12.Location = new Point(245, 317);
            label12.Name = "label12";
            label12.Size = new Size(153, 15);
            label12.TabIndex = 11;
            label12.Text = "(Jumlah bug yg ditemukan)";
            // 
            // tbNama
            // 
            tbNama.Location = new Point(177, 131);
            tbNama.Name = "tbNama";
            tbNama.Size = new Size(175, 23);
            tbNama.TabIndex = 12;
            tbNama.TextChanged += tbNama_TextChanged;
            // 
            // cbProyek
            // 
            cbProyek.FormattingEnabled = true;
            cbProyek.Location = new Point(177, 163);
            cbProyek.Name = "cbProyek";
            cbProyek.Size = new Size(175, 23);
            cbProyek.TabIndex = 13;
            // 
            // cbStatus
            // 
            cbStatus.FormattingEnabled = true;
            cbStatus.Location = new Point(177, 198);
            cbStatus.Name = "cbStatus";
            cbStatus.Size = new Size(175, 23);
            cbStatus.TabIndex = 14;
            // 
            // tbSelesai
            // 
            tbSelesai.Location = new Point(139, 280);
            tbSelesai.Name = "tbSelesai";
            tbSelesai.Size = new Size(100, 23);
            tbSelesai.TabIndex = 15;
            // 
            // tbBug
            // 
            tbBug.Location = new Point(139, 309);
            tbBug.Name = "tbBug";
            tbBug.Size = new Size(100, 23);
            tbBug.TabIndex = 16;
            // 
            // dvgPerforma
            // 
            dvgPerforma.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dvgPerforma.Location = new Point(58, 419);
            dvgPerforma.Name = "dvgPerforma";
            dvgPerforma.Size = new Size(672, 150);
            dvgPerforma.TabIndex = 17;
            // 
            // btnInsert
            // 
            btnInsert.Location = new Point(62, 361);
            btnInsert.Name = "btnInsert";
            btnInsert.Size = new Size(75, 23);
            btnInsert.TabIndex = 18;
            btnInsert.Text = "INSERT";
            btnInsert.UseVisualStyleBackColor = true;
            // 
            // btnUpdate
            // 
            btnUpdate.Location = new Point(177, 361);
            btnUpdate.Name = "btnUpdate";
            btnUpdate.Size = new Size(75, 23);
            btnUpdate.TabIndex = 19;
            btnUpdate.Text = "UPDATE";
            btnUpdate.UseVisualStyleBackColor = true;
            // 
            // btnDelete
            // 
            btnDelete.Location = new Point(306, 361);
            btnDelete.Name = "btnDelete";
            btnDelete.Size = new Size(75, 23);
            btnDelete.TabIndex = 20;
            btnDelete.Text = "DELETE";
            btnDelete.UseVisualStyleBackColor = true;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 581);
            Controls.Add(btnDelete);
            Controls.Add(btnUpdate);
            Controls.Add(btnInsert);
            Controls.Add(dvgPerforma);
            Controls.Add(tbBug);
            Controls.Add(tbSelesai);
            Controls.Add(cbStatus);
            Controls.Add(cbProyek);
            Controls.Add(tbNama);
            Controls.Add(label12);
            Controls.Add(label11);
            Controls.Add(label10);
            Controls.Add(label9);
            Controls.Add(label8);
            Controls.Add(label7);
            Controls.Add(label6);
            Controls.Add(label5);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Name = "Form1";
            Text = "Form1";
            Load += Form1_Load;
            ((System.ComponentModel.ISupportInitialize)dvgPerforma).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private Label label2;
        private Label label3;
        private Label label4;
        private Label label5;
        private Label label6;
        private Label label7;
        private Label label8;
        private Label label9;
        private Label label10;
        private Label label11;
        private Label label12;
        private TextBox tbNama;
        private ComboBox cbProyek;
        private ComboBox cbStatus;
        private TextBox tbSelesai;
        private TextBox tbBug;
        private DataGridView dvgPerforma;
        private Button btnInsert;
        private Button btnUpdate;
        private Button btnDelete;
    }
}
