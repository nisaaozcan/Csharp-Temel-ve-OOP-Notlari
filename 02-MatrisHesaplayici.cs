using System;

namespace matris_köşegen_hesaplayıcı
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.Write("Satır sayısını girin: ");
            int satir = Convert.ToInt32(Console.ReadLine());
            Console.Write("Sütun sayısını girin: ");
            int sutun = Convert.ToInt32(Console.ReadLine());

            int[,] matris = new int[satir, sutun];

            Console.WriteLine("\n--- Dizi Elemanlarını Girin ---");
            for (int i = 0; i < satir; i++)
            {
                for (int j = 0; j < sutun; j++)
                {
                    Console.Write($"[{i},{j}]= ");
                    matris[i, j] = Convert.ToInt32(Console.ReadLine());
                }
            }

            Console.WriteLine("\n---Girilen Dizi---");
            for (int i = 0; i < satir; i++)
            {
                for (int j = 0; j < sutun; j++)
                {
                    Console.Write(matris[i, j] + "\t");
                }
                Console.WriteLine();
            }

            Console.WriteLine("\n---Satırların toplamı---");
            for (int i = 0; i < satir; i++)
            {
                int satirT = 0;
                for (int j = 0; j < sutun; j++)
                {
                    satirT += matris[i, j];
                }
                Console.WriteLine($"{i}. satır toplamı= {satirT}");
            }

            Console.WriteLine("\n---Sütunların toplamı---");
            for (int j = 0; j < sutun; j++)
            {
                int sutunT = 0;
                for (int i = 0; i < satir; i++)
                {
                    sutunT += matris[i, j];
                }
                Console.WriteLine($"{j}. sütun toplamı= {sutunT}");
            }

            int ana = 0, yan = 0;
            for (int i = 0; i < satir; i++)
            {
                ana += matris[i, i];
                yan += matris[i, satir - 1 - i];
            }

            Console.WriteLine($"Ana köşegen: {ana}");
            Console.WriteLine($"Yan köşegen: {yan}");
            Console.ReadKey();
        }
    }
}
