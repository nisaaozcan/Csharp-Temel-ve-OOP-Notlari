using System;
using System.Collections.Generic;

namespace NotTakibi
{
    internal class Program
    {
        static char menu(int wg, int wy)
        {
            Console.CursorVisible = false;
            Console.WindowWidth = wg;
            Console.WindowHeight = wy;
            Console.BackgroundColor = ConsoleColor.Blue;
            Console.ForegroundColor = ConsoleColor.White;
            Console.Clear();

            int g = Console.WindowWidth;
            int y = Console.WindowHeight;
            int left = (g - 15) / 2;
            int top = (y - 5) / 2;

            Console.SetCursorPosition(left, top); Console.Write("İŞLEMLER");
            Console.SetCursorPosition(left, top + 1); Console.Write("---------------");
            Console.SetCursorPosition(left, top + 2); Console.Write("1- Öğrenci Ekle");
            Console.SetCursorPosition(left, top + 3); Console.Write("2- Listele");
            Console.SetCursorPosition(left, top + 4); Console.Write("3- ÇIKIŞ");

            char secenek = Console.ReadKey(true).KeyChar;
            return secenek;
        }

        static List<int> numara = new List<int>();
        static List<string> ad = new List<string>();
        static List<int> arasinav = new List<int>();
        static List<int> final = new List<int>();
        static List<int> d = new List<int>();
        static List<int> ort = new List<int>();
        static List<string> durum = new List<string>();

        static void kayitgirisi()
        {
            Console.CursorVisible = true;
            Console.WindowWidth = 100;
            Console.Clear();
            Console.WriteLine("KAYIT GİRİŞİ");
            Console.Write("Kaç Kayıt Gireceksiniz: ");
            int adet = int.Parse(Console.ReadLine());

            Console.CursorLeft = 1; Console.Write("NUMARA");
            Console.CursorLeft = 14; Console.Write("AD");
            Console.CursorLeft = 36; Console.Write("ARASINAV");
            Console.CursorLeft = 50; Console.Write("FİNAL");
            Console.CursorLeft = 64; Console.WriteLine("DEVAMSIZLIK");
            Console.WriteLine(new string('-', 90));

            int satir = 4;
            for (int i = 0; i < adet; i++)
            {
                Console.CursorLeft = 1; Console.CursorTop = satir;
                numara.Add(int.Parse(Console.ReadLine()));
                Console.CursorLeft = 14; Console.CursorTop = satir;
                ad.Add(Console.ReadLine());
                Console.CursorLeft = 36; Console.CursorTop = satir;
                arasinav.Add(int.Parse(Console.ReadLine()));
                Console.CursorLeft = 50; Console.CursorTop = satir;
                final.Add(int.Parse(Console.ReadLine()));
                Console.CursorLeft = 64; Console.CursorTop = satir;
                d.Add(int.Parse(Console.ReadLine()));
                satir++;
            }

            Console.Write("Başka Kayıt girecek misiniz?(e/h): ");
            char cevap = Console.ReadKey().KeyChar;
            DeleteLastLine(satir);

            while (cevap == 'e')
            {
                Console.CursorLeft = 1; Console.CursorTop = satir;
                numara.Add(int.Parse(Console.ReadLine()));
                Console.CursorLeft = 14; Console.CursorTop = satir;
                ad.Add(Console.ReadLine());
                Console.CursorLeft = 36; Console.CursorTop = satir;
                arasinav.Add(int.Parse(Console.ReadLine()));
                Console.CursorLeft = 50; Console.CursorTop = satir;
                final.Add(int.Parse(Console.ReadLine()));
                Console.CursorLeft = 64; Console.CursorTop = satir;
                d.Add(int.Parse(Console.ReadLine()));
                satir++;

                Console.Write("Başka Kayıt girecek misiniz?(e/h): ");
                cevap = Console.ReadKey().KeyChar;
                DeleteLastLine(satir);
            }
        }

        static void DeleteLastLine(int s)
        {
            Console.SetCursorPosition(0, s);
            Console.Write(new string(' ', Console.WindowWidth));
            Console.SetCursorPosition(0, s);
        }

        static void Main(string[] args)
        {
            char secenek;
            do
            {
                secenek = menu(50, 25);

                switch (secenek)
                {
                    case '1':
                        kayitgirisi();
                        break;
                    case '2':
                        break;
                }

            } while (secenek != '3');
        }
    }
}