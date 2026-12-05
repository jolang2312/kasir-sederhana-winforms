using System;
using System.Data;
using System.Windows.Forms;
using Microsoft.Data.SqlClient;

namespace kasirSederhana
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }
        private void Form1_Load(object sender, EventArgs e)
        {
            TampilData();
        }
        private void TampilData()
        {
            try
            {
                using (SqlConnection conn = Koneksi.GetConnection())
                {
                    conn.Open();

                    string query = @"
                        SELECT
                            id_buku,
                            judul,
                            penulis,
                            stok
                        FROM dbo.bukuku
                        ORDER BY id_buku ASC";

                    using (SqlDataAdapter adapter =
                           new SqlDataAdapter(query, conn))
                    {
                        DataTable dt = new DataTable();

                        adapter.Fill(dt);

                        dataGridView1.DataSource = dt;
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Gagal menampilkan data!\n\n" +
                    ex.Message,
                    "Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            }
        }

        private void btnSimpan_Click(object sender, EventArgs e)
        {
            if (txtJudul.Text.Trim() == "")
            {
                MessageBox.Show(
                    "Judul buku harus diisi!",
                    "Peringatan",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );

                txtJudul.Focus();
                return;
            }


            if (txtPenulis.Text.Trim() == "")
            {
                MessageBox.Show(
                    "Penulis harus diisi!",
                    "Peringatan",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );

                txtPenulis.Focus();
                return;
            }


            if (!int.TryParse(txtStok.Text, out int stok))
            {
                MessageBox.Show(
                    "Stok harus berupa angka!",
                    "Peringatan",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );

                txtStok.Focus();
                return;
            }

            if (stok < 0)
            {
                MessageBox.Show(
                    "Stok tidak boleh kurang dari 0!",
                    "Peringatan",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );

                return;
            }

            try
            {
                using (SqlConnection conn = Koneksi.GetConnection())
                {
                    conn.Open();

                    string query = @"
                        INSERT INTO dbo.bukuku
                        (
                            judul,
                            penulis,
                            stok
                        )
                        VALUES
                        (
                            @judul,
                            @penulis,
                            @stok
                        )";

                    using (SqlCommand cmd =
                           new SqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue(
                            "@judul",
                            txtJudul.Text.Trim()
                        );

                        cmd.Parameters.AddWithValue(
                            "@penulis",
                            txtPenulis.Text.Trim()
                        );

                        cmd.Parameters.AddWithValue(
                            "@stok",
                            stok
                        );

                        cmd.ExecuteNonQuery();
                    }
                }

                MessageBox.Show(
                    "Data buku berhasil disimpan!",
                    "Berhasil",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information
                );

                TampilData();
                ResetForm();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Gagal menyimpan data!\n\n" +
                    ex.Message,
                    "Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            }
        }
        private void btnUpdate_Click(object sender, EventArgs e)
        {

            if (txtId.Text.Trim() == "")
            {
                MessageBox.Show(
                    "Pilih data yang ingin diubah terlebih dahulu!",
                    "Peringatan",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );

                return;
            }


            if (txtJudul.Text.Trim() == "")
            {
                MessageBox.Show(
                    "Judul buku harus diisi!",
                    "Peringatan",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );

                return;
            }
            if (txtPenulis.Text.Trim() == "")
            {
                MessageBox.Show(
                    "Penulis harus diisi!",
                    "Peringatan",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );

                return;
            }
            if (!int.TryParse(txtStok.Text, out int stok))
            {
                MessageBox.Show(
                    "Stok harus berupa angka!",
                    "Peringatan",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );

                return;
            }

            int id = Convert.ToInt32(txtId.Text);

            try
            {
                using (SqlConnection conn = Koneksi.GetConnection())
                {
                    conn.Open();

                    string query = @"
                        UPDATE dbo.bukuku
                        SET
                            judul = @judul,
                            penulis = @penulis,
                            stok = @stok
                        WHERE id_buku = @id";

                    using (SqlCommand cmd =
                           new SqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue(
                            "@id",
                            id
                        );

                        cmd.Parameters.AddWithValue(
                            "@judul",
                            txtJudul.Text.Trim()
                        );

                        cmd.Parameters.AddWithValue(
                            "@penulis",
                            txtPenulis.Text.Trim()
                        );

                        cmd.Parameters.AddWithValue(
                            "@stok",
                            stok
                        );

                        cmd.ExecuteNonQuery();
                    }
                }

                MessageBox.Show(
                    "Data buku berhasil diubah!",
                    "Berhasil",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information
                );

                TampilData();
                ResetForm();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Gagal mengubah data!\n\n" +
                    ex.Message,
                    "Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            }
        }


        private void btnHapus_Click(object sender, EventArgs e)
        {

            if (txtId.Text.Trim() == "")
            {
                MessageBox.Show(
                    "Pilih data yang ingin dihapus terlebih dahulu!",
                    "Peringatan",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );

                return;
            }

            DialogResult hasil = MessageBox.Show(
                "Apakah kamu yakin ingin menghapus data ini?",
                "Konfirmasi Hapus",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question
            );

            if (hasil != DialogResult.Yes)
            {
                return;
            }

            int id = Convert.ToInt32(txtId.Text);

            try
            {
                using (SqlConnection conn = Koneksi.GetConnection())
                {
                    conn.Open();

                    string query = @"
                        DELETE FROM dbo.bukuku
                        WHERE id_buku = @id";

                    using (SqlCommand cmd =
                           new SqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue(
                            "@id",
                            id
                        );

                        cmd.ExecuteNonQuery();
                    }
                }

                MessageBox.Show(
                    "Data buku berhasil dihapus!",
                    "Berhasil",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information
                );

                TampilData();
                ResetForm();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Gagal menghapus data!\n\n" +
                    ex.Message,
                    "Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            }
        }
        private void btnReset_Click(object sender, EventArgs e)
        {
            ResetForm();
        }

        private void ResetForm()
        {
            txtId.Clear();
            txtJudul.Clear();
            txtPenulis.Clear();
            txtStok.Clear();

            txtJudul.Focus();
        }

        private void dataGridView1_CellClick(
            object sender,
            DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0)
            {
                return;
            }

            DataGridViewRow row =
                dataGridView1.Rows[e.RowIndex];

            if (row.Cells["id_buku"].Value != null)
            {
                txtId.Text =
                    row.Cells["id_buku"].Value.ToString();
            }

            if (row.Cells["judul"].Value != null)
            {
                txtJudul.Text =
                    row.Cells["judul"].Value.ToString();
            }

            if (row.Cells["penulis"].Value != null)
            {
                txtPenulis.Text =
                    row.Cells["penulis"].Value.ToString();
            }

            if (row.Cells["stok"].Value != null)
            {
                txtStok.Text =
                    row.Cells["stok"].Value.ToString();
            }
        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }
    }
}