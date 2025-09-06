using System;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

namespace KitapOtomasyonu
{
    public partial class UyeYonetimiForm : Form
    {
        private Uye seciliUye;

        public UyeYonetimiForm()
        {
            InitializeComponent();
        }

        private void UyeYonetimiForm_Load(object sender, EventArgs e)
        {
            UyeleriListele();
        }

        private void UyeleriListele()
        {
            string aramaMetni = txtUyeAra.Text;
            if (string.IsNullOrWhiteSpace(aramaMetni))
            {
                dgvUyeler.DataSource = Database.TumUyeleriGetir();
            }
            else
            {
                dgvUyeler.DataSource = Database.UyeAra(aramaMetni);
            }
            DataGridViewTasariminiAyarla();
        }

        private void DataGridViewTasariminiAyarla()
        {
            if (dgvUyeler.DataSource == null || dgvUyeler.Columns.Count == 0) return;

            dgvUyeler.Columns["Id"].Visible = false;
            dgvUyeler.Columns["UyelikTarihi"].HeaderText = "Üyelik Tarihi";

            // Modern tasarım ayarları
            dgvUyeler.BackgroundColor = Color.FromArgb(45, 45, 48);
            dgvUyeler.ForeColor = Color.Black;
            dgvUyeler.DefaultCellStyle.BackColor = Color.FromArgb(62, 62, 66);
            dgvUyeler.DefaultCellStyle.ForeColor = Color.White;
            dgvUyeler.DefaultCellStyle.SelectionBackColor = Color.SeaGreen;
            dgvUyeler.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(30, 30, 30);
            dgvUyeler.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            dgvUyeler.EnableHeadersVisualStyles = false;
            dgvUyeler.RowHeadersVisible = false;
            dgvUyeler.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        }

        private void btnEkle_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtAd.Text) || string.IsNullOrWhiteSpace(txtSoyad.Text))
            {
                MessageBox.Show("Ad ve Soyad alanları boş bırakılamaz.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                Uye yeniUye = new Uye
                {
                    Ad = txtAd.Text,
                    Soyad = txtSoyad.Text,
                    Telefon = txtTelefon.Text,
                    Email = txtEmail.Text,
                    UyelikTarihi = DateTime.Now
                };

                Database.UyeEkle(yeniUye);
                UyeleriListele();
                MessageBox.Show("Üye başarıyla eklendi!", "Başarılı", MessageBoxButtons.OK, MessageBoxIcon.Information);
                FormuTemizle();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Üye eklenirken bir hata oluştu: " + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnGuncelle_Click(object sender, EventArgs e)
        {
            if (seciliUye == null)
            {
                MessageBox.Show("Lütfen güncellemek için bir üye seçin.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                seciliUye.Ad = txtAd.Text;
                seciliUye.Soyad = txtSoyad.Text;
                seciliUye.Telefon = txtTelefon.Text;
                seciliUye.Email = txtEmail.Text;

                Database.UyeGuncelle(seciliUye);
                UyeleriListele();
                MessageBox.Show("Üye başarıyla güncellendi!", "Başarılı", MessageBoxButtons.OK, MessageBoxIcon.Information);
                FormuTemizle();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Üye güncellenirken bir hata oluştu: " + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnSil_Click(object sender, EventArgs e)
        {
            if (seciliUye == null)
            {
                MessageBox.Show("Lütfen silmek için bir üye seçin.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var result = MessageBox.Show($"'{seciliUye.Ad} {seciliUye.Soyad}' adlı üyeyi silmek istediğinizden emin misiniz?", "Silme Onayı", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (result == DialogResult.Yes)
            {
                try
                {
                    Database.UyeSil(seciliUye.Id);
                    UyeleriListele();
                    MessageBox.Show("Üye başarıyla silindi.", "Başarılı", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    FormuTemizle();
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Üye silinirken bir hata oluştu: " + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void btnTemizle_Click(object sender, EventArgs e)
        {
            FormuTemizle();
        }

        private void FormuTemizle()
        {
            txtAd.Clear();
            txtSoyad.Clear();
            txtTelefon.Clear();
            txtEmail.Clear();
            seciliUye = null;
            txtAd.Focus();
        }

        private void dgvUyeler_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                seciliUye = dgvUyeler.Rows[e.RowIndex].DataBoundItem as Uye;
                if (seciliUye != null)
                {
                    txtAd.Text = seciliUye.Ad;
                    txtSoyad.Text = seciliUye.Soyad;
                    txtTelefon.Text = seciliUye.Telefon;
                    txtEmail.Text = seciliUye.Email;
                }
            }
        }

        private void txtUyeAra_TextChanged(object sender, EventArgs e)
        {
            UyeleriListele();
        }
    }
}

