using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Threading.Tasks;

namespace EggFactoryStaticOOP
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Yumurta y1 = new Yumurta("PEMBE");
            Yumurta y2 = new Yumurta("KAHVERENGİ");
            Yumurta y3 = new Yumurta("SARI");
            Yumurta y4 = new Yumurta("BEYAZ");
            Yumurta y5 = new Yumurta("KAHVERENGİ");
            Yumurta y6 = new Yumurta("SARI");
            Yumurta y7 = new Yumurta("BEYAZ");
            Yumurta y8 = new Yumurta("BEYAZ");
            Yumurta y9 = new Yumurta("KAHVERENGİ");
            Yumurta y10 = new Yumurta("SARI");
            Yumurta y11 = new Yumurta("BEYAZ");
            Yumurta y12 = new Yumurta("KAHVERENGİ");
            Yumurta y13 = new Yumurta("BEYAZ");
            Yumurta y14 = new Yumurta("BEYAZ");
            Yumurta y15 = new Yumurta("BEYAZ");
        }
    }
    class Yumurta
    {
        public string renk;
        public static int sayac = 0;
        static int indeks1 = 0, indeks2 = 0;
        static string[,] DİZİ = new string[6, 5];
        public string RENGİ
        {
            get { return renk; }
            set
            {
                if (value == "KAHVERENGİ" || value == "SARI") renk = value;
                else renk = "BEYAZ";
            }
        }
        ~Yumurta()
        {
            Yaz(DİZİ);
            sayac--;
            if (sayac == 0)
            {
                Console.ForegroundColor = ConsoleColor.Red;
                for (int i = 0; i < 6; i++)
                {
                    for (int j = 0; j < 5; j++)
                    {
                        Console.Write("X");
                    }
                    Console.WriteLine();
                }
                Console.ForegroundColor = ConsoleColor.White;
                Console.WriteLine();
                Console.WriteLine("Yumurta sayısı : " + sayac);
            }
        }
        public Yumurta(string geciciRenk)
        {
            RENGİ = geciciRenk;
            sayac++;
            DİZİ[indeks1, indeks2] = renk;
            indeks2++;
            if (indeks2 >= 5)
            {
                indeks2 = 0;
                indeks1++;
            }
        }
        static void Yaz(string[,] dizi)
        {
            int geciciSayac = 0, geciciSayac2 = sayac;
            for (int i = 0; i < 6; i++)
            {
                for (int j = 0; j < 5; j++)
                {
                    geciciSayac++;
                    if (geciciSayac > sayac) continue;
                    else if (dizi[i, j] == "BEYAZ")
                    {
                        Console.ForegroundColor = ConsoleColor.White;
                        Console.Write("O");
                    }
                    else if (dizi[i, j] == "KAHVERENGİ")
                    {
                        Console.ForegroundColor = ConsoleColor.DarkYellow;
                        Console.Write("O");
                    }
                    else if (dizi[i, j] == "SARI")
                    {
                        Console.ForegroundColor = ConsoleColor.Yellow;
                        Console.Write("O");
                    }
                }
                Console.ForegroundColor = ConsoleColor.Red;
                if (geciciSayac > sayac)
                {
                    if (geciciSayac2 % 5 != 0)
                    {
                        for (int k = 0; k < 5 - sayac % 5; k++)
                        {
                            string deneme = "";
                            deneme += "X";
                            Console.Write(deneme);
                        }
                        geciciSayac2 = 0;
                    }
                    else Console.Write("XXXXX");
                }
                Console.WriteLine();
            }
            Console.ForegroundColor = ConsoleColor.White;
            Console.WriteLine();
            Console.WriteLine("Yumurta sayısı : " + sayac);
            Console.WriteLine();
        }
    }
}