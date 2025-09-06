using System;

namespace KitapOtomasyonu
{
    public class Kitap
    {
        public int Id { get; set; } // Veritabanındaki benzersiz kimlik
        public string Baslik { get; set; } // Kitabın başlığı
        public string Yazar { get; set; } // Kitabın yazarı
        public int SayfaSayisi { get; set; } // Kitabın sayfa sayısı
        public string Tur { get; set; } // Roman, Tarih, Bilim Kurgu vb.
        public DateTime EklenmeTarihi { get; set; } // Sisteme ne zaman eklendiği
    }
}