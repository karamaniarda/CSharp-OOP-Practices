using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Chess-Indexer
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Satranc oyun = new Satranc();
            oyun['a', 8] = "Siyah Kale";
            oyun['b', 2] = "Beyaz Piyon";
            oyun['b', 1] = "Siyah At";
            oyun['f', 4] = "Beyaz Fil";

            oyun.Yaz();
        }
    }
    class Satranc
    {
        private string[,] dizi = new string[8, 8];
        public string this[char harf, int sayi]
        {
            get { return dizi[harf - 'a', sayi - 1]; }
            set { dizi[harf - 'a', sayi - 1] = value; }
        }

        public void Yaz()
        {
            for (int i = 0; i < 8; i++)
            {
                for (int j = 0; j < 8; j++)
                {
                    if (dizi[i, j] != null)
                        Console.WriteLine("{0}-{1}: {2}", (char)('a' + i), (j + 1), dizi[i, j]);
                }
            }
        }
    }
}