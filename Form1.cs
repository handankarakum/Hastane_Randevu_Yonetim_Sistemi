using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Hastane_randevu_Yönetim_Sistemi
{
    public partial class Form1 : Form
    {
        // 1. DEĞİŞKENLER SINIFIN İÇİNDE TANIMLANDI:
        private readonly RandevuDal _randevuDal = new RandevuDal();

        // Form kontrolleri (Kod tarafından otomatik üretilir)
        private DataGridView dgvRandevular;
        private TextBox txtRandevuID, txtHastaID, txtDoktorID, txtSikayet;
        private DateTimePicker dtpTarih;
        private ComboBox cmbDurum;
        private Button btnEkle, btnListele, btnGuncelle, btnSil;
        public Form1()
        {
         
            ArayuzuOtomatikOlustur();
            this.Load += (s, e) => RandevulariListele();
        }
        private void ArayuzuOtomatikOlustur()
        {
            this.Text = "Hastane Randevu Yönetim Sistemi (Tam Otomatik Arayüz)";
            this.Size = new Size(1000, 680);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.BackColor = Color.FromArgb(245, 247, 250);
            this.Font = new Font("Segoe UI", 9.5f, FontStyle.Regular);

            // 1. DataGridView (Üst Kısım)
            dgvRandevular = new DataGridView
            {
                Location = new Point(20, 20),
                Size = new Size(945, 340),
                ReadOnly = true,
                AllowUserToAddRows = false,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                MultiSelect = false,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                BackgroundColor = Color.White,
                BorderStyle = BorderStyle.Fixed3D
            };
            dgvRandevular.CellClick += DgvRandevular_CellClick;
            this.Controls.Add(dgvRandevular);

            // 2. Kontrol Paneli (Giriş Kutuları ve Butonlar)
            GroupBox grpIslem = new GroupBox
            {
                Text = " Randevu Bilgileri ve CRUD İşlemleri ",
                Location = new Point(20, 380),
                Size = new Size(945, 240),
                ForeColor = Color.DarkSlateGray
            };
            this.Controls.Add(grpIslem);

            // Etiketler ve Kutular
            Label lblID = new Label { Text = "Randevu ID:", Location = new Point(30, 40), AutoSize = true };
            txtRandevuID = new TextBox { Location = new Point(130, 37), Width = 160, ReadOnly = true, BackColor = Color.LightGray };

            Label lblHasta = new Label { Text = "Hasta ID:", Location = new Point(30, 80), AutoSize = true };
            txtHastaID = new TextBox { Location = new Point(130, 77), Width = 160 };

            Label lblDoktor = new Label { Text = "Doktor ID:", Location = new Point(30, 120), AutoSize = true };
            txtDoktorID = new TextBox { Location = new Point(130, 117), Width = 160 };

            Label lblTarih = new Label { Text = "Randevu Tarihi:", Location = new Point(330, 40), AutoSize = true };
            dtpTarih = new DateTimePicker
            {
                Location = new Point(445, 37),
                Width = 200,
                Format = DateTimePickerFormat.Custom,
                CustomFormat = "yyyy-MM-dd HH:mm"
            };

            Label lblDurum = new Label { Text = "Durum:", Location = new Point(330, 80), AutoSize = true };
            cmbDurum = new ComboBox
            {
                Location = new Point(445, 77),
                Width = 200,
                DropDownStyle = ComboBoxStyle.DropDownList
            };
            cmbDurum.Items.AddRange(new object[] { "Onaylandı", "Tamamlandı", "İptal" });
            cmbDurum.SelectedIndex = 0;

            Label lblSikayet = new Label { Text = "Hasta Şikayeti:", Location = new Point(330, 120), AutoSize = true };
            txtSikayet = new TextBox { Location = new Point(445, 117), Width = 200, Height = 60, Multiline = true };

            // Butonlar
            btnEkle = new Button
            {
                Text = "➕ EKLE",
                Location = new Point(680, 35),
                Size = new Size(110, 45),
                BackColor = Color.FromArgb(46, 204, 113),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat
            };
            btnEkle.Click += BtnEkle_Click;

            btnListele = new Button
            {
                Text = "🔄 LİSTELE",
                Location = new Point(805, 35),
                Size = new Size(110, 45),
                BackColor = Color.FromArgb(52, 152, 219),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat
            };
            btnListele.Click += (s, e) => RandevulariListele();

            btnGuncelle = new Button
            {
                Text = "✏️ GÜNCELLE",
                Location = new Point(680, 95),
                Size = new Size(110, 45),
                BackColor = Color.FromArgb(241, 196, 15),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat
            };
            btnGuncelle.Click += BtnGuncelle_Click;

            btnSil = new Button
            {
                Text = "🗑️ SİL",
                Location = new Point(805, 95),
                Size = new Size(110, 45),
                BackColor = Color.FromArgb(231, 76, 60),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat
            };
            btnSil.Click += BtnSil_Click;

            Button btnTemizle = new Button
            {
                Text = "🧹 Formu Temizle",
                Location = new Point(680, 155),
                Size = new Size(235, 35),
                BackColor = Color.FromArgb(149, 165, 166),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat
            };
            btnTemizle.Click += (s, e) => FormuTemizle();

            // Elemanları GroupBox'a ekle
            grpIslem.Controls.AddRange(new Control[] {
                lblID, txtRandevuID, lblHasta, txtHastaID, lblDoktor, txtDoktorID,
                lblTarih, dtpTarih, lblDurum, cmbDurum, lblSikayet, txtSikayet,
                btnEkle, btnListele, btnGuncelle, btnSil, btnTemizle
            });
        }

        // ========================================================================
        // 2. BUTON EVENT'LERİ VE EKRAN DAVRANIŞLARI
        // ========================================================================
        private void RandevulariListele()
        {
            DataTable dt = _randevuDal.RandevulariListele();
            dgvRandevular.DataSource = dt;
        }

        private void BtnEkle_Click(object sender, EventArgs e)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(txtHastaID.Text) || string.IsNullOrWhiteSpace(txtDoktorID.Text))
                {
                    MessageBox.Show("Lütfen Hasta ID ve Doktor ID alanlarını doldurunuz!", "Eksik Veri", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                Randevu yeni = new Randevu
                {
                    HastaID = Convert.ToInt32(txtHastaID.Text.Trim()),
                    DoktorID = Convert.ToInt32(txtDoktorID.Text.Trim()),
                    RandevuTarihi = dtpTarih.Value,
                    Sikayet = txtSikayet.Text.Trim()
                };

                if (_randevuDal.RandevuEkle(yeni))
                {
                    MessageBox.Show("Randevu başarıyla eklendi!", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    RandevulariListele();
                    FormuTemizle();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Hata: " + ex.Message, "Giriş Hatası", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BtnGuncelle_Click(object sender, EventArgs e)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(txtRandevuID.Text))
                {
                    MessageBox.Show("Lütfen tablodan güncellenecek bir randevu seçiniz!", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                Randevu guncellenecek = new Randevu
                {
                    RandevuID = Convert.ToInt32(txtRandevuID.Text),
                    RandevuTarihi = dtpTarih.Value,
                    Sikayet = txtSikayet.Text.Trim(),
                    Durum = cmbDurum.SelectedItem.ToString()
                };

                if (_randevuDal.RandevuGuncelle(guncellenecek))
                {
                    MessageBox.Show("Randevu başarıyla güncellendi!", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    RandevulariListele();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Hata: " + ex.Message, "Güncelleme Hatası", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BtnSil_Click(object sender, EventArgs e)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(txtRandevuID.Text))
                {
                    MessageBox.Show("Lütfen tablodan silinecek bir randevu seçiniz!", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                int id = Convert.ToInt32(txtRandevuID.Text);
                DialogResult onay = MessageBox.Show($"{id} ID'li randevuyu silmek istediğinize emin misiniz?", "Silme Onayı", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

                if (onay == DialogResult.Yes && _randevuDal.RandevuSil(id))
                {
                    MessageBox.Show("Randevu başarıyla silindi.", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    RandevulariListele();
                    FormuTemizle();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Hata: " + ex.Message, "Silme Hatası", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void DgvRandevular_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0 && dgvRandevular.Rows[e.RowIndex].Cells["RandevuID"].Value != null)
            {
                DataGridViewRow r = dgvRandevular.Rows[e.RowIndex];
                txtRandevuID.Text = r.Cells["RandevuID"].Value.ToString();
                txtHastaID.Text = r.Cells["HastaID"].Value.ToString();
                txtDoktorID.Text = r.Cells["DoktorID"].Value.ToString();
                dtpTarih.Value = Convert.ToDateTime(r.Cells["RandevuTarihi"].Value);
                txtSikayet.Text = r.Cells["Sikayet"].Value.ToString();
                cmbDurum.Text = r.Cells["Durum"].Value.ToString();
            }
        }

        private void FormuTemizle()
        {
            txtRandevuID.Clear();
            txtHastaID.Clear();
            txtDoktorID.Clear();
            txtSikayet.Clear();
            dtpTarih.Value = DateTime.Now;
            cmbDurum.SelectedIndex = 0;
        }
    } // Form1 bitti

    // ========================================================================
    // 3. MODEL VE VERİ ERİŞİM KATMANI (DAL)
    // ========================================================================
    public class Randevu
    {
        public int RandevuID { get; set; }
        public int HastaID { get; set; }
        public int DoktorID { get; set; }
        public DateTime RandevuTarihi { get; set; }
        public string Sikayet { get; set; }
        public string Durum { get; set; }
    }

    public class RandevuDal
    {
        private readonly string connectionString = @"Server=.;Database=HastaneDB;Trusted_Connection=True;TrustServerCertificate=True;";

        public DataTable RandevulariListele()
        {
            DataTable dt = new DataTable();
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                using (SqlCommand cmd = new SqlCommand("dbo.sp_RandevulariListele", conn))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    try
                    {
                        using (SqlDataAdapter da = new SqlDataAdapter(cmd))
                        {
                            da.Fill(dt);
                        }
                    }
                    catch (SqlException ex)
                    {
                        MessageBox.Show($"Bağlantı Hatası: {ex.Message}", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
            return dt;
        }

        public bool RandevuEkle(Randevu r)
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                using (SqlCommand cmd = new SqlCommand("dbo.sp_RandevuEkle", conn))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@HastaID", r.HastaID);
                    cmd.Parameters.AddWithValue("@DoktorID", r.DoktorID);
                    cmd.Parameters.AddWithValue("@RandevuTarihi", r.RandevuTarihi);
                    cmd.Parameters.AddWithValue("@Sikayet", (object)r.Sikayet ?? DBNull.Value);

                    try
                    {
                        conn.Open();
                        return cmd.ExecuteNonQuery() > 0;
                    }
                    catch (SqlException ex)
                    {
                        MessageBox.Show(ex.Message, "SQL Trigger Engellemesi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return false;
                    }
                }
            }
        }

        public bool RandevuGuncelle(Randevu r)
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                using (SqlCommand cmd = new SqlCommand("dbo.sp_RandevuGuncelle", conn))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@RandevuID", r.RandevuID);
                    cmd.Parameters.AddWithValue("@RandevuTarihi", r.RandevuTarihi);
                    cmd.Parameters.AddWithValue("@Sikayet", (object)r.Sikayet ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("@Durum", r.Durum);

                    try
                    {
                        conn.Open();
                        return cmd.ExecuteNonQuery() > 0;
                    }
                    catch (SqlException ex)
                    {
                        MessageBox.Show(ex.Message, "Güncelleme Hatası", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return false;
                    }
                }
            }
        }

        public bool RandevuSil(int randevuId)
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                using (SqlCommand cmd = new SqlCommand("dbo.sp_RandevuSil", conn))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@RandevuID", randevuId);

                    try
                    {
                        conn.Open();
                        return cmd.ExecuteNonQuery() > 0;
                    }
                    catch (SqlException ex)
                    {
                        MessageBox.Show(ex.Message, "Silme Hatası", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        return false;
                    }
                }
            }
        }
    }
}
    