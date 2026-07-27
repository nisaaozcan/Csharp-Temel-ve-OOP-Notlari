using System;
using System.Collections.Generic;
using System.Data;
using System.Data.OleDb;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace VeritabaniIslemleriOleDb
{
    class VTislemleri
    {
        private OleDbConnection bag;

        public VTislemleri(string bc)
        {
            bag = new OleDbConnection(bc);
        }

        // 1 - Kayıt Listeleme
        public void kayitListele()
        {
            int i;
            OleDbCommand komut = new OleDbCommand("SELECT * FROM KAYIT", bag);
            DataTable tablo = new DataTable();
            OleDbDataAdapter adp = new OleDbDataAdapter(komut);
            adp.Fill(tablo);

            Console.Clear();
            Console.SetCursorPosition(0, 0); Console.Write("NUMARA");
            Console.SetCursorPosition(15, 0); Console.Write("AD");
            Console.SetCursorPosition(35, 0); Console.Write("ADRES");
            Console.SetCursorPosition(55, 0); Console.Write("BÖLÜM");
            Console.SetCursorPosition(0, 1);
            for (i = 0; i < 75; i++) Console.Write("-");

            for (i = 0; i < tablo.Rows.Count; i++)
            {
                Console.SetCursorPosition(0, i + 2);
                Console.Write(tablo.Rows[i][0]);
                Console.SetCursorPosition(15, i + 2);
                Console.Write(tablo.Rows[i][1]);
                Console.SetCursorPosition(35, i + 2);
                Console.Write(tablo.Rows[i][2]);
                Console.SetCursorPosition(55, i + 2);
                Console.Write(tablo.Rows[i][3]);
            }

            Console.SetCursorPosition(0, tablo.Rows.Count + 3);
            for (i = 0; i < 75; i++) Console.Write("-");
            Console.WriteLine("\nDevam etmek için bir tuşa basın...");
            Console.ReadKey();
        }

        // 2 - Kayıt Ekleme
        public void kayitEkle()
        {
            int num;
            string ad, adres, bolum;
            Console.Clear();
            Console.Write("KAYIT EKLEME\n----------------------\n");
            Console.Write("Numara: ");
            num = int.Parse(Console.ReadLine());
            Console.Write("Ad: ");
            ad = Console.ReadLine();
            Console.Write("Adres: ");
            adres = Console.ReadLine();
            Console.Write("Bölüm: ");
            bolum = Console.ReadLine();

            string kc = "INSERT INTO KAYIT VALUES(@n, @ad, @adr, @bol)";
            OleDbCommand komut = new OleDbCommand(kc, bag);
            komut.Parameters.AddWithValue("@n", num);
            komut.Parameters.AddWithValue("@ad", ad);
            komut.Parameters.AddWithValue("@adr", adres);
            komut.Parameters.AddWithValue("@bol", bolum);

            bag.Open();
            komut.ExecuteNonQuery();
            bag.Close();

            Console.Write("\nKayıt Eklendi!..");
            Console.ReadKey();
        }

        // 3 - Kayıt Arama
        public void kayitArama()
        {
            Console.Clear();
            Console.Write("KAYIT ARAMA\n----------------------\n");
            Console.Write("Aranacak Numara: ");
            int num = int.Parse(Console.ReadLine());

            OleDbCommand komut = new OleDbCommand("SELECT * FROM KAYIT WHERE NUMARA = @n", bag);
            komut.Parameters.AddWithValue("@n", num);

            DataTable tablo = new DataTable();
            OleDbDataAdapter adp = new OleDbDataAdapter(komut);
            adp.Fill(tablo);

            if (tablo.Rows.Count > 0)
            {
                Console.WriteLine("\nKayıt Bulundu:");
                Console.WriteLine($"Numara : {tablo.Rows[0][0]}");
                Console.WriteLine($"Ad     : {tablo.Rows[0][1]}");
                Console.WriteLine($"Adres  : {tablo.Rows[0][2]}");
                Console.WriteLine($"Bölüm  : {tablo.Rows[0][3]}");
            }
            else
            {
                Console.WriteLine("\nAranan numaraya ait kayıt bulunamadı!");
            }
            Console.ReadKey();
        }

        // 4 - Kayıt Güncelleme
        public void kayitGuncelle()
        {
            Console.Clear();
            Console.Write("KAYIT GÜNCELLEME\n----------------------\n");
            Console.Write("Güncellenecek Numara: ");
            int num = int.Parse(Console.ReadLine());

            Console.Write("Yeni Ad: ");
            string ad = Console.ReadLine();
            Console.Write("Yeni Adres: ");
            string adres = Console.ReadLine();
            Console.Write("Yeni Bölüm: ");
            string bolum = Console.ReadLine();

            string guncelKod = "UPDATE KAYIT SET AD=@ad, ADRES=@adr, BOLUM=@bol WHERE NUMARA=@n";
            OleDbCommand komut = new OleDbCommand(guncelKod, bag);
            komut.Parameters.AddWithValue("@ad", ad);
            komut.Parameters.AddWithValue("@adr", adres);
            komut.Parameters.AddWithValue("@bol", bolum);
            komut.Parameters.AddWithValue("@n", num);

            bag.Open();
            int etkilenen = komut.ExecuteNonQuery();
            bag.Close();

            if (etkilenen > 0)
                Console.WriteLine("\nKayıt başarıyla güncellendi!");
            else
                Console.WriteLine("\nGüncellenecek kayıt bulunamadı!");

            Console.ReadKey();
        }

        // 5 - Kayıt Silme
        public void kayitSil()
        {
            Console.Clear();
            Console.Write("KAYIT SİLME\n----------------------\n");
            Console.Write("Silinecek Numara: ");
            int num = int.Parse(Console.ReadLine());

            string silKod = "DELETE FROM KAYIT WHERE NUMARA = @n";
            OleDbCommand komut = new OleDbCommand(silKod, bag);
            komut.Parameters.AddWithValue("@n", num);

            bag.Open();
            int etkilenen = komut.ExecuteNonQuery();
            bag.Close();

            if (etkilenen > 0)
                Console.WriteLine("\nKayıt başarıyla silindi!");
            else
                Console.WriteLine("\nSilinecek kayıt bulunamadı!");

            Console.ReadKey();
        }

        // Menü Yapısı
        public char menu()
        {
            Console.Clear();
            Console.Write("KAYIT İŞLEMLERİ\n-----------------\n");
            Console.Write("1-Kayıt Listele\n2-Kayıt Ekle\n");
            Console.Write("3-Kayıt Arama\n4-Kayıt Güncelleme\n");
            Console.Write("5-Kayıt Silme\n6-ÇIKIŞ\n\nSeçiminiz: ");
            char sec = Console.ReadKey().KeyChar;
            return sec;
        }
    }

    class Program
    {
        static void Main(string[] args)
        {
            char sec;
            // Connection string düzeltildi (tek satır haline getirildi)
            VTislemleri vt1 = new VTislemleri("Provider=Microsoft.Jet.OleDb.4.0; Data Source=vt.mdb");

            do
            {
                sec = vt1.menu();
                switch (sec)
                {
                    case '1': vt1.kayitListele(); break;
                    case '2': vt1.kayitEkle(); break;
                    case '3': vt1.kayitArama(); break;
                    case '4': vt1.kayitGuncelle(); break;
                    case '5': vt1.kayitSil(); break;
                }
            } while (sec != '6');
        }
    }
}