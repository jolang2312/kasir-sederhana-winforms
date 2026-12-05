namespace kasirSederhana
{
    partial class Form1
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

        private void InitializeComponent()
        {
            txtId = new TextBox();
            txtJudul = new TextBox();
            txtPenulis = new TextBox();
            txtStok = new TextBox();
            btnSimpan = new Button();
            btnUpdate = new Button();
            btnHapus = new Button();
            btnReset = new Button();
            dataGridView1 = new DataGridView();
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            label4 = new Label();
            label5 = new Label();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).BeginInit();
            SuspendLayout();
            // 
            // txtId
            // 
            txtId.Location = new Point(140, 65);
            txtId.Name = "txtId";
            txtId.ReadOnly = true;
            txtId.Size = new Size(300, 27);
            txtId.TabIndex = 0;
            // 
            // txtJudul
            // 
            txtJudul.Location = new Point(140, 105);
            txtJudul.Name = "txtJudul";
            txtJudul.Size = new Size(300, 27);
            txtJudul.TabIndex = 1;
            // 
            // txtPenulis
            // 
            txtPenulis.Location = new Point(140, 145);
            txtPenulis.Name = "txtPenulis";
            txtPenulis.Size = new Size(300, 27);
            txtPenulis.TabIndex = 2;
            // 
            // txtStok
            // 
            txtStok.Location = new Point(140, 185);
            txtStok.Name = "txtStok";
            txtStok.Size = new Size(300, 27);
            txtStok.TabIndex = 3;
            // 
            // btnSimpan
            // 
            btnSimpan.Location = new Point(40, 235);
            btnSimpan.Name = "btnSimpan";
            btnSimpan.Size = new Size(110, 35);
            btnSimpan.TabIndex = 4;
            btnSimpan.Text = "Simpan";
            btnSimpan.UseVisualStyleBackColor = true;
            btnSimpan.Click += btnSimpan_Click;
            // 
            // btnUpdate
            // 
            btnUpdate.Location = new Point(165, 235);
            btnUpdate.Name = "btnUpdate";
            btnUpdate.Size = new Size(110, 35);
            btnUpdate.TabIndex = 5;
            btnUpdate.Text = "Update";
            btnUpdate.UseVisualStyleBackColor = true;
            btnUpdate.Click += btnUpdate_Click;
            // 
            // btnHapus
            // 
            btnHapus.Location = new Point(290, 235);
            btnHapus.Name = "btnHapus";
            btnHapus.Size = new Size(110, 35);
            btnHapus.TabIndex = 6;
            btnHapus.Text = "Hapus";
            btnHapus.UseVisualStyleBackColor = true;
            btnHapus.Click += btnHapus_Click;
            // 
            // btnReset
            // 
            btnReset.Location = new Point(415, 235);
            btnReset.Name = "btnReset";
            btnReset.Size = new Size(110, 35);
            btnReset.TabIndex = 7;
            btnReset.Text = "Reset";
            btnReset.UseVisualStyleBackColor = true;
            btnReset.Click += btnReset_Click;
            // 
            // dataGridView1
            // 
            dataGridView1.AllowUserToAddRows = false;
            dataGridView1.AllowUserToDeleteRows = false;
            dataGridView1.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dataGridView1.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridView1.Location = new Point(20, 290);
            dataGridView1.Name = "dataGridView1";
            dataGridView1.ReadOnly = true;
            dataGridView1.RowHeadersWidth = 51;
            dataGridView1.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dataGridView1.Size = new Size(565, 180);
            dataGridView1.TabIndex = 8;
            dataGridView1.CellClick += dataGridView1_CellClick;
            dataGridView1.CellContentClick += dataGridView1_CellContentClick;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(40, 68);
            label1.Name = "label1";
            label1.Size = new Size(60, 20);
            label1.TabIndex = 9;
            label1.Text = "ID Buku";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(40, 108);
            label2.Name = "label2";
            label2.Size = new Size(43, 20);
            label2.TabIndex = 10;
            label2.Text = "Judul";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(40, 148);
            label3.Name = "label3";
            label3.Size = new Size(54, 20);
            label3.TabIndex = 11;
            label3.Text = "Penulis";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(40, 188);
            label4.Name = "label4";
            label4.Size = new Size(38, 20);
            label4.TabIndex = 12;
            label4.Text = "Stok";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            label5.Location = new Point(220, 20);
            label5.Name = "label5";
            label5.Size = new Size(148, 32);
            label5.TabIndex = 13;
            label5.Text = "DATA BUKU";
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(607, 490);
            Controls.Add(label5);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(dataGridView1);
            Controls.Add(btnReset);
            Controls.Add(btnHapus);
            Controls.Add(btnUpdate);
            Controls.Add(btnSimpan);
            Controls.Add(txtStok);
            Controls.Add(txtPenulis);
            Controls.Add(txtJudul);
            Controls.Add(txtId);
            Name = "Form1";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Data Buku";
            Load += Form1_Load;
            ((System.ComponentModel.ISupportInitialize)dataGridView1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TextBox txtId;
        private TextBox txtJudul;
        private TextBox txtPenulis;
        private TextBox txtStok;

        private Button btnSimpan;
        private Button btnUpdate;
        private Button btnHapus;
        private Button btnReset;

        private DataGridView dataGridView1;

        private Label label1;
        private Label label2;
        private Label label3;
        private Label label4;
        private Label label5;
    }
}