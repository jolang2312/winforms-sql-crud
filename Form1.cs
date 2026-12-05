using crud;
using Microsoft.Data.SqlClient;
using System;
using System.Data;
using System.Windows.Forms;

namespace crud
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
                        FROM dbo.perpustakaan2
                        ORDER BY id_buku ASC";

                    using (SqlDataAdapter adapter =
                        new SqlDataAdapter(query, conn))
                    {
                        DataTable dt = new DataTable();

                        adapter.Fill(dt);

                        dataGried1.DataSource = dt;
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Gagal menampilkan data:\n\n" + ex.Message,
                    "Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            }
        }

        private void ResetForm()
        {
            txtId.Clear();
            txtJudul.Clear();
            txtPenulis.Clear();
            txtStok.Clear();

            txtJudul.Focus();
        }

          private void btnSimpan_Click(object sender, EventArgs e)
        {
          
            if (string.IsNullOrWhiteSpace(txtJudul.Text))
            {
                MessageBox.Show(
                    "Judul wajib diisi!",
                    "Peringatan",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );

                txtJudul.Focus();
                return;
            }

            if (string.IsNullOrWhiteSpace(txtPenulis.Text))
            {
                MessageBox.Show(
                    "Penulis wajib diisi!",
                    "Peringatan",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );

                txtPenulis.Focus();
                return;
            }

            
            if (!int.TryParse(txtStok.Text.Trim(), out int stok))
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

                txtStok.Focus();
                return;
            }

            try
            {
                using (SqlConnection conn = Koneksi.GetConnection())
                {
                    conn.Open();

                    string query = @"
                        INSERT INTO dbo.perpustakaan2
                        (judul, penulis, stok)
                        VALUES
                        (@judul, @penulis, @stok)";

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
                    "Gagal menyimpan data:\n\n" + ex.Message,
                    "Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            }
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            // Validasi ID
            if (!int.TryParse(txtId.Text.Trim(), out int id))
            {
                MessageBox.Show(
                    "Pilih data yang ingin di-update!",
                    "Peringatan",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );

                return;
            }

            
            if (string.IsNullOrWhiteSpace(txtJudul.Text))
            {
                MessageBox.Show(
                    "Judul wajib diisi!",
                    "Peringatan",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );

                txtJudul.Focus();
                return;
            }

            
            if (string.IsNullOrWhiteSpace(txtPenulis.Text))
            {
                MessageBox.Show(
                    "Penulis wajib diisi!",
                    "Peringatan",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );

                txtPenulis.Focus();
                return;
            }

           
            if (!int.TryParse(txtStok.Text.Trim(), out int stok))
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

                txtStok.Focus();
                return;
            }

            try
            {
                using (SqlConnection conn = Koneksi.GetConnection())
                {
                    conn.Open();

                    string query = @"
                        UPDATE dbo.perpustakaan2
                        SET
                            judul = @judul,
                            penulis = @penulis,
                            stok = @stok
                        WHERE id_buku = @id";

                    using (SqlCommand cmd =
                        new SqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@id", id);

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

                        int hasil = cmd.ExecuteNonQuery();

                        if (hasil > 0)
                        {
                            MessageBox.Show(
                                "Data berhasil di-update!",
                                "Berhasil",
                                MessageBoxButtons.OK,
                                MessageBoxIcon.Information
                            );

                            TampilData();
                            ResetForm();
                        }
                        else
                        {
                            MessageBox.Show(
                                "Data dengan ID tersebut tidak ditemukan!",
                                "Peringatan",
                                MessageBoxButtons.OK,
                                MessageBoxIcon.Warning
                            );
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Gagal meng-update data:\n\n" + ex.Message,
                    "Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            }
        }

        // ==============================
        // DELETE / HAPUS
        // ==============================
        private void btnHapus_Click(object sender, EventArgs e)
        {
            if (!int.TryParse(txtId.Text.Trim(), out int id))
            {
                MessageBox.Show(
                    "Pilih data yang ingin dihapus!",
                    "Peringatan",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );

                return;
            }

            DialogResult hasil = MessageBox.Show(
                "Apakah yakin ingin menghapus data ini?",
                "Konfirmasi",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question
            );

            if (hasil != DialogResult.Yes)
            {
                return;
            }

            try
            {
                using (SqlConnection conn = Koneksi.GetConnection())
                {
                    conn.Open();

                    string query = @"
                        DELETE FROM dbo.perpustakaan2
                        WHERE id_buku = @id";

                    using (SqlCommand cmd =
                        new SqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@id", id);

                        int jumlah = cmd.ExecuteNonQuery();

                        if (jumlah > 0)
                        {
                            MessageBox.Show(
                                "Data berhasil dihapus!",
                                "Berhasil",
                                MessageBoxButtons.OK,
                                MessageBoxIcon.Information
                            );

                            TampilData();
                            ResetForm();
                        }
                        else
                        {
                            MessageBox.Show(
                                "Data tidak ditemukan!",
                                "Peringatan",
                                MessageBoxButtons.OK,
                                MessageBoxIcon.Warning
                            );
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Gagal menghapus data:\n\n" + ex.Message,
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

        private void dataGried1_CellClick(
            object sender,
            DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0)
            {
                return;
            }

            DataGridViewRow row =
                dataGried1.Rows[e.RowIndex];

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

       

        private void lblJudul_Click(
            object sender,
            EventArgs e)
        {
        }

        private void txtId_TextChanged(
            object sender,
            EventArgs e)
        {
        }

        private void txtJudul_TextChanged(
            object sender,
            EventArgs e)
        {
        }

        private void txtPenulis_TextChanged(
            object sender,
            EventArgs e)
        {
        }

        private void txtStok_TextChanged(
            object sender,
            EventArgs e)
        {
        }

        private void TampilData_CellContentClick(
            object sender,
            DataGridViewCellEventArgs e)
        {
        }
    }
}