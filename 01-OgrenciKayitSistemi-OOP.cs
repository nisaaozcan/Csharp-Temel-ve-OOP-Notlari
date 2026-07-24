using System;
using System.Collections.Generic;
using System.Linq;

namespace OgrenciKayitSistemi
{
    // 1. ÖĞRENCİ MODELİ (CLASS)
    public class Ogrenci
    {
        public string Numara { get; set; }
        public string Ad { get; set; }
        public int Arasinav { get; set; }
        public int Final { get; set; }
        public int Devamsizlik { get; set; }
        public int Ortalama => (int)Math.Round(Arasinav * 0.3 + Final * 0.7);
        public string Durum => (Ortalama >= 60 && Devamsizlik < 5 && Final >= 50) ? "BAŞARILI" : "BAŞARISIZ";
    }

    class Program
    {
        static List<Ogrenci> ogrenciListesi = new List<Ogrenci>();

        static void Main(string[] args)
        {
            EkranAyarla();
            char secim;
            do
            {
                secim = MenuGetir();
                if (secim == '1') OgrenciEkle();
                else if (secim == '2') OgrencileriListele();

            } while (secim != '3');
        }

        // Konsol Görünüm Ayarları
        static void EkranAyarla()
        {
            Console.BackgroundColor = ConsoleColor.Blue;
            Console.ForegroundColor = ConsoleColor.White;
            Console.Clear();
            Console.Title = "ÖĞRENCİ KAYIT İŞLEMLERİ (OOP)";
        }

        // Ana Menü
        static char MenuGetir()
        {
            Console.Clear();
            Console.WriteLine("İŞLEMLER\n--------------");
            Console.WriteLine("1- Öğrenci Ekle");
            Console.WriteLine("2- Öğrencileri Listele");
            Console.WriteLine("3- ÇIKIŞ");
            Console.Write("\nSeçiminiz: ");

            return Console.ReadKey().KeyChar;
        }

        // Öğrenci Ekleme Fonksiyonu
        static void OgrenciEkle()
        {
            Console.Clear();
            Console.WriteLine("--- YENİ ÖĞRENCİ KAYDI ---\n");

            Ogrenci yeniOgrenci = new Ogrenci();

            Console.Write("Numara: ");
            yeniOgrenci.Numara = Console.ReadLine();

            Console.Write("Ad Soyad: ");
            yeniOgrenci.Ad = Console.ReadLine();

            Console.Write("Arasınav Notu: ");
            yeniOgrenci.Arasinav = int.Parse(Console.ReadLine());

            Console.Write("Final Notu: ");
            yeniOgrenci.Final = int.Parse(Console.ReadLine());

            Console.Write("Devamsızlık Gün Sayısı: ");
            yeniOgrenci.Devamsizlik = int.Parse(Console.ReadLine());

            ogrenciListesi.Add(yeniOgrenci);

            Console.WriteLine("\nKayıt başarıyla eklendi! Devam etmek için bir tuşa basın...");
            Console.ReadKey();
        }

        // Öğrenci Listeleme ve İstatistikler
        static void OgrencileriListele()
        {
            Console.Clear();

            if (ogrenciListesi.Count == 0)
            {
                Console.WriteLine("Henüz kayıtlı öğrenci bulunmamaktadır!");
                Console.ReadKey();
                return;
            }

            // Tablo Başlıkları
            Console.SetCursorPosition(1, 1); Console.Write("NUMARA");
            Console.CursorLeft = 12; Console.Write("AD SOYAD");
            Console.CursorLeft = 32; Console.Write("VİZE");
            Console.CursorLeft = 42; Console.Write("FİNAL");
            Console.CursorLeft = 52; Console.Write("DEVAM");
            Console.CursorLeft = 62; Console.Write("ORT.");
            Console.CursorLeft = 70; Console.Write("DURUM");

            Console.SetCursorPosition(1, 2);
            Console.Write(new string('-', 78));

            // Öğrenci Verilerinin Ekran Hizalamasıyla Yazdırılması
            int satir = 3;
            foreach (var ogr in ogrenciListesi)
            {
                Console.CursorTop = satir;
                Console.CursorLeft = 1; Console.Write(ogr.Numara);
                Console.CursorLeft = 12; Console.Write(ogr.Ad);
                Console.CursorLeft = 32; Console.Write(ogr.Arasinav);
                Console.CursorLeft = 42; Console.Write(ogr.Final);
                Console.CursorLeft = 52; Console.Write(ogr.Devamsizlik);
                Console.CursorLeft = 62; Console.Write(ogr.Ortalama);
                Console.CursorLeft = 70; Console.Write(ogr.Durum);
                satir++;
            }

            Console.SetCursorPosition(1, satir);
            Console.WriteLine(new string('-', 78));

            // Sınıf İstatistikleri (LINQ Kullanımı)
            double sinifOrtalamasi = ogrenciListesi.Average(o => o.Ortalama);
            int basariliSayisi = ogrenciListesi.Count(o => o.Durum == "BAŞARILI");
            int basarisizSayisi = ogrenciListesi.Count(o => o.Durum == "BAŞARISIZ");

            Console.WriteLine($"\nSınıf Ortalaması : {Math.Round(sinifOrtalamasi, 2)}");
            Console.WriteLine($"Başarılı Öğrenci Sayısı : {basariliSayisi}");
            Console.WriteLine($"Başarısız Öğrenci Sayısı: {basarisizSayisi}");

            // En Başarılı Öğrencinin Bulunması
            int enYuksekNot = ogrenciListesi.Max(o => o.Ortalama);
            var enBasarililar = ogrenciListesi.Where(o => o.Ortalama == enYuksekNot);

            Console.WriteLine("\nEn Başarılı Öğrenci(ler):");
            foreach (var b in enBasarililar)
            {
                Console.WriteLine($"-> {b.Numara} - {b.Ad} (Ortalama: {b.Ortalama})");
            }

            Console.WriteLine("\nMenüye dönmek için bir tuşa basın...");
            Console.ReadKey();
        }
    }
}