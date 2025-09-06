using System;
using System.Collections.Generic;
using System.Data.SQLite;
using Dapper;
using System.Linq;

namespace KitapOtomasyonu
{
    public class Database
    {
        private static readonly string dbFile = "KitapOtomasyonu.db";
        private static readonly string connectionString = $"Data Source={dbFile};Version=3;";

        public static void InitializeDatabase()
        {
            using (var connection = new SQLiteConnection(connectionString))
            {
                connection.Open();
                string createKitaplarTable = @"
                CREATE TABLE IF NOT EXISTS Kitaplar (
                    Id INTEGER PRIMARY KEY AUTOINCREMENT,
                    Baslik TEXT NOT NULL,
                    Yazar TEXT NOT NULL,
                    SayfaSayisi INTEGER,
                    Tur TEXT,
                    EklenmeTarihi TEXT
                );";

                string createUyelerTable = @"
                CREATE TABLE IF NOT EXISTS Uyeler (
                    Id INTEGER PRIMARY KEY AUTOINCREMENT,
                    Ad TEXT NOT NULL,
                    Soyad TEXT NOT NULL,
                    Telefon TEXT,
                    Email TEXT,
                    UyelikTarihi TEXT
                );";

                connection.Execute(createKitaplarTable);
                connection.Execute(createUyelerTable);
            }
        }

        // --- Kitap İşlemleri ---
        public static List<Kitap> TumKitaplariGetir()
        {
            using (var connection = new SQLiteConnection(connectionString))
            {
                connection.Open();
                return connection.Query<Kitap>("SELECT * FROM Kitaplar").ToList();
            }
        }

        public static List<Kitap> KitapAra(string aramaMetni)
        {
            using (var connection = new SQLiteConnection(connectionString))
            {
                connection.Open();
                string sql = "SELECT * FROM Kitaplar WHERE Baslik LIKE @AramaMetni OR Yazar LIKE @AramaMetni";
                return connection.Query<Kitap>(sql, new { AramaMetni = $"%{aramaMetni}%" }).ToList();
            }
        }

        public static void KitapEkle(Kitap kitap)
        {
            using (var connection = new SQLiteConnection(connectionString))
            {
                connection.Open();
                string sql = "INSERT INTO Kitaplar (Baslik, Yazar, SayfaSayisi, Tur, EklenmeTarihi) VALUES (@Baslik, @Yazar, @SayfaSayisi, @Tur, @EklenmeTarihi)";
                connection.Execute(sql, kitap);
            }
        }

        public static void KitapGuncelle(Kitap kitap)
        {
            using (var connection = new SQLiteConnection(connectionString))
            {
                connection.Open();
                string sql = "UPDATE Kitaplar SET Baslik = @Baslik, Yazar = @Yazar, SayfaSayisi = @SayfaSayisi, Tur = @Tur WHERE Id = @Id";
                connection.Execute(sql, kitap);
            }
        }

        public static void KitapSil(int id)
        {
            using (var connection = new SQLiteConnection(connectionString))
            {
                connection.Open();
                string sql = "DELETE FROM Kitaplar WHERE Id = @Id";
                connection.Execute(sql, new { Id = id });
            }
        }

        // --- YENİ: Üye İşlemleri ---
        public static List<Uye> TumUyeleriGetir()
        {
            using (var connection = new SQLiteConnection(connectionString))
            {
                connection.Open();
                return connection.Query<Uye>("SELECT * FROM Uyeler").ToList();
            }
        }

        public static List<Uye> UyeAra(string aramaMetni)
        {
            using (var connection = new SQLiteConnection(connectionString))
            {
                connection.Open();
                string sql = "SELECT * FROM Uyeler WHERE Ad LIKE @AramaMetni OR Soyad LIKE @AramaMetni OR Email LIKE @AramaMetni";
                return connection.Query<Uye>(sql, new { AramaMetni = $"%{aramaMetni}%" }).ToList();
            }
        }

        public static void UyeEkle(Uye uye)
        {
            using (var connection = new SQLiteConnection(connectionString))
            {
                connection.Open();
                string sql = "INSERT INTO Uyeler (Ad, Soyad, Telefon, Email, UyelikTarihi) VALUES (@Ad, @Soyad, @Telefon, @Email, @UyelikTarihi)";
                connection.Execute(sql, uye);
            }
        }

        public static void UyeGuncelle(Uye uye)
        {
            using (var connection = new SQLiteConnection(connectionString))
            {
                connection.Open();
                string sql = "UPDATE Uyeler SET Ad = @Ad, Soyad = @Soyad, Telefon = @Telefon, Email = @Email WHERE Id = @Id";
                connection.Execute(sql, uye);
            }
        }

        public static void UyeSil(int id)
        {
            using (var connection = new SQLiteConnection(connectionString))
            {
                connection.Open();
                string sql = "DELETE FROM Uyeler WHERE Id = @Id";
                connection.Execute(sql, new { Id = id });
            }
        }
    }
}

