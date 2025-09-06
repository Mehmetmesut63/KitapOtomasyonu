using System;

namespace KitapOtomasyonu
{
    public class Uye
    {
        public int Id { get; set; } // Veritabanındaki benzersiz kimlik
        public string Ad { get; set; }
        public string Soyad { get; set; }
        public string Telefon { get; set; }
        public string Email { get; set; }
        public DateTime UyelikTarihi { get; set; }
    }
}