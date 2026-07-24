using System;

namespace OturumApp
{
    class Oturum
    {
        private string ka;
        private string sifre;

        public string KullaniciAdi
        {
            get { return ka; }
            set
            {
                while (value.Length > 10)
                {
                    Console.WriteLine("Kullanıcı Adı Çok Uzun");
                    Console.Write("Kullanıcı adını tekrar giriniz: ");
                    value = Console.ReadLine();
                }
                ka = value;
            }
        }

        public string Sifre
        {
            get { return sifre; }
            set { sifre = value; }
        }

        public bool Kontrol()
        {
            if (ka == "admin" && sifre == "123")
            {
                return true;
            }
            else
            {
                Console.WriteLine("Kullanıcı adı veya şifre yanlış");
                Console.ReadKey();
                return false;
            }
        }
    }

    internal class Program
    {
        static void Main(string[] args)
        {
            Oturum ot = new Oturum();
            do
            {
                Console.Write("Kullanıcı adını giriniz: ");
                ot.KullaniciAdi = Console.ReadLine();
                Console.Write("Şifreyi giriniz: ");
                ot.Sifre = Console.ReadLine();
            }
            while (!ot.Kontrol());

            Console.WriteLine("Oturum açıldı");
            Console.ReadKey();
        }
    }
}