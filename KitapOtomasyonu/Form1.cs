using System;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

namespace KitapOtomasyonu
{
    public partial class Form1 : Form
    {
        private Kitap seciliKitap;

        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            try
            {
                Database.InitializeDatabase();
                KitaplariListele();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Veritabanı başlatılırken bir hata oluştu: " + ex.Message);
            }
        }

        private void KitaplariListele()
        {
            // Arama kutusundaki metni al
            string aramaMetni = txtArama.Text;

            // Eğer arama kutusu boş ise tüm kitapları getir, dolu ise arama yap
            if (string.IsNullOrWhiteSpace(aramaMetni))
            {
                dgvKitaplar.DataSource = Database.TumKitaplariGetir();
            }
            else
            {
                dgvKitaplar.DataSource = Database.KitapAra(aramaMetni);
            }
            DataGridViewTasariminiAyarla();
        }

        private void DataGridViewTasariminiAyarla()
        {
            if (dgvKitaplar.DataSource == null || dgvKitaplar.Columns.Count == 0) return;

            dgvKitaplar.Columns["Id"].Visible = false; // Id sütununu gizle
            dgvKitaplar.Columns["Baslik"].HeaderText = "Kitap Adı";
            dgvKitaplar.Columns["SayfaSayisi"].HeaderText = "Sayfa Sayısı";
            dgvKitaplar.Columns["EklenmeTarihi"].HeaderText = "Eklenme Tarihi";

            // Modern tasarım ayarları
            dgvKitaplar.BackgroundColor = Color.FromArgb(45, 45, 48);
            dgvKitaplar.ForeColor = Color.Black; // Yazıların okunması için siyah
            dgvKitaplar.DefaultCellStyle.BackColor = Color.FromArgb(62, 62, 66);
            dgvKitaplar.DefaultCellStyle.ForeColor = Color.White;
            dgvKitaplar.DefaultCellStyle.SelectionBackColor = Color.DodgerBlue;
            dgvKitaplar.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(30, 30, 30);
            dgvKitaplar.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            dgvKitaplar.EnableHeadersVisualStyles = false;
            dgvKitaplar.RowHeadersVisible = false; // Sol baştaki boş sütunu gizle
            dgvKitaplar.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill; // Sütunları tabloya sığdır
        }

        private void btnEkle_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtBaslik.Text) || string.IsNullOrWhiteSpace(txtYazar.Text))
            {
                MessageBox.Show("Başlık ve Yazar alanları boş bırakılamaz.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // SayfaSayisi boş bırakılabilir, ancak girildiyse sayı olmalı
            int sayfaSayisi = 0;
            if (!string.IsNullOrWhiteSpace(txtSayfaSayisi.Text) && !int.TryParse(txtSayfaSayisi.Text, out sayfaSayisi))
            {
                MessageBox.Show("Lütfen Sayfa Sayısı alanına geçerli bir sayı girin veya boş bırakın.", "Geçersiz Girdi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                Kitap yeniKitap = new Kitap
                {
                    Baslik = txtBaslik.Text,
                    Yazar = txtYazar.Text,
                    SayfaSayisi = sayfaSayisi,
                    Tur = txtTur.Text,
                    EklenmeTarihi = DateTime.Now
                };

                Database.KitapEkle(yeniKitap);
                KitaplariListele();
                MessageBox.Show("Kitap başarıyla eklendi!", "Başarılı", MessageBoxButtons.OK, MessageBoxIcon.Information);
                FormuTemizle();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Kitap eklenirken bir veritabanı hatası oluştu: " + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnGuncelle_Click(object sender, EventArgs e)
        {
            if (seciliKitap == null)
            {
                MessageBox.Show("Lütfen güncellemek için bir kitap seçin.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int sayfaSayisi = 0;
            if (!string.IsNullOrWhiteSpace(txtSayfaSayisi.Text) && !int.TryParse(txtSayfaSayisi.Text, out sayfaSayisi))
            {
                MessageBox.Show("Lütfen Sayfa Sayısı alanına geçerli bir sayı girin veya boş bırakın.", "Geçersiz Girdi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                seciliKitap.Baslik = txtBaslik.Text;
                seciliKitap.Yazar = txtYazar.Text;
                seciliKitap.SayfaSayisi = sayfaSayisi;
                seciliKitap.Tur = txtTur.Text;

                Database.KitapGuncelle(seciliKitap);
                KitaplariListele();
                MessageBox.Show("Kitap başarıyla güncellendi!", "Başarılı", MessageBoxButtons.OK, MessageBoxIcon.Information);
                FormuTemizle();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Kitap güncellenirken bir hata oluştu: " + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnSil_Click(object sender, EventArgs e)
        {
            if (seciliKitap == null)
            {
                MessageBox.Show("Lütfen silmek için bir kitap seçin.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var dialogResult = MessageBox.Show($"'{seciliKitap.Baslik}' adlı kitabı silmek istediğinizden emin misiniz?", "Silme Onayı", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (dialogResult == DialogResult.Yes)
            {
                try
                {
                    Database.KitapSil(seciliKitap.Id);
                    KitaplariListele();
                    MessageBox.Show("Kitap başarıyla silindi.", "Başarılı", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    FormuTemizle();
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Kitap silinirken bir hata oluştu: " + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void btnTemizle_Click(object sender, EventArgs e)
        {
            FormuTemizle();
        }

        private void FormuTemizle()
        {
            txtBaslik.Clear();
            txtYazar.Clear();
            txtSayfaSayisi.Clear();
            txtTur.Clear();
            seciliKitap = null;
            txtBaslik.Focus();
        }

        private void dgvKitaplar_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                var rows = dgvKitaplar.Rows[e.RowIndex];
                seciliKitap = rows.DataBoundItem as Kitap;

                if (seciliKitap != null)
                {
                    txtBaslik.Text = seciliKitap.Baslik;
                    txtYazar.Text = seciliKitap.Yazar;
                    txtSayfaSayisi.Text = seciliKitap.SayfaSayisi.ToString();
                    txtTur.Text = seciliKitap.Tur;
                }
            }
        }

        // Arama kutusunun metni her değiştiğinde bu metot çalışacak.
        private void txtArama_TextChanged(object sender, EventArgs e)
        {
            KitaplariListele();
        }

        private void btnUyeYonetimi_Click(object sender, EventArgs e)
        {

        }
    }
}
