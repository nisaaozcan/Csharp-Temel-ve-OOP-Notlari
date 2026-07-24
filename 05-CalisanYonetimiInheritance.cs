using System;
using System.Collections.Generic;

namespace ConsoleApp1
{
    class Calisan
    {
        private string _sskNo;
        private string _adi;
        private double _maasi;

        public string Sskno
        {
            get { return _sskNo; }
            set { _sskNo = value; }
        }

        public string Ad
        {
            get { return _adi; }
            set { _adi = value; }
        }

        public double Maas
        {
            get { return _maasi; }
            set { _maasi = value; }
        }

        public void Goster()
        {
            Console.WriteLine($"SSK NO: {Sskno}, AD: {Ad}, MAAŞ: {Maas} TL");
        }

        public virtual void ZamYap(double zamMiktari)
        {
            _maasi += zamMiktari;
        }

        public virtual string BilgiVer()
        {
            return $"{Sskno} / {Ad} / {Maas}";
        }
    }

    class Mudur : Calisan
    {
        private long _departmanKar;
        private long _gider;

        public long DepartmanKar
        {
            get { return _departmanKar; }
            set { _departmanKar = value; }
        }

        public long Gider
        {
            get { return _gider; }
            set { _gider = value; }
        }
    }

    class SatisElemani : Calisan
    {
        private int _satisSayisi;

        public int SatisSayisi
        {
            get { return _satisSayisi; }
            set { _satisSayisi = value; }
        }

        public override void ZamYap(double zamMiktari)
        {
            double ekstraZam = 0;
            if (SatisSayisi > 0 && SatisSayisi < 50)
            {
                ekstraZam = 30;
            }
            Maas += (zamMiktari + ekstraZam);
        }

        public override string BilgiVer()
        {
            string temelBilgi = base.BilgiVer();
            return $"{temelBilgi} / Toplam Satış: {SatisSayisi}";
        }
    }

    internal class Program
    {
        static void Main(string[] args)
        {
            // 1. Müdür Nesnesinin Oluşturulması ve Veri Girişi
            Mudur md = new Mudur();
            Console.WriteLine("=== MÜDÜR GİRİŞİ ===");
            Console.Write("Müdürün SSK Numarası: ");
            md.Sskno = Console.ReadLine();

            Console.Write("Müdürün Adı: ");
            md.Ad = Console.ReadLine();

            Console.Write("Müdürün Maaşı: ");
            md.Maas = double.Parse(Console.ReadLine());

            Console.Write("Departman Karı: ");
            md.DepartmanKar = long.Parse(Console.ReadLine());

            // 2. Satış Elemanları Listesinin Yönetimi
            List<SatisElemani> seListesi = new List<SatisElemani>();
            Console.WriteLine("\n=== SATIŞ ELEMANI GİRİŞİ ===");
            Console.Write("Kaç Satış Elemanı var: ");
            int ses = int.Parse(Console.ReadLine());

            for (int i = 0; i < ses; i++)
            {
                SatisElemani yeniEleman = new SatisElemani();
                Console.WriteLine($"\n--> {i + 1}. Satış Elemanı Bilgileri:");

                Console.Write("SSK Numarası: ");
                yeniEleman.Sskno = Console.ReadLine();

                Console.Write("Adı: ");
                yeniEleman.Ad = Console.ReadLine();

                Console.Write("Maaşı: ");
                yeniEleman.Maas = double.Parse(Console.ReadLine());

                Console.Write("Satış Sayısı: ");
                yeniEleman.SatisSayisi = int.Parse(Console.ReadLine());

                // Performans bazlı zam simülasyonunu çalıştırıyoruz
                yeniEleman.ZamYap(500); // 500 TL baz zam + satış adedine göre +30 TL bonus

                seListesi.Add(yeniEleman);
            }

            // 3. Raporlama Ekranı (Temizleme ve Sonuç)
            Console.Clear();
            Console.WriteLine("==================================================");
            Console.WriteLine("               PROJE RAPOR ÇIKTISI                ");
            Console.WriteLine("==================================================");
            Console.WriteLine("MÜDÜR BİLGİLERİ:");
            md.Goster();
            Console.WriteLine($"Polymorphism Formatı: {md.BilgiVer()}");
            Console.WriteLine("--------------------------------------------------");

            Console.WriteLine("\nSATIŞ ELEMANLARI BİLGİLERİ (Zamlar İşlendi):");
            Console.WriteLine("--------------------------------------------------");
            foreach (SatisElemani s in seListesi)
            {
                s.Goster();
                Console.WriteLine($"Polymorphism Formatı (Detaylı): {s.BilgiVer()}");
                Console.WriteLine("--------------------------------------------------");
            }

            Console.ReadKey();
        }
    }
}
