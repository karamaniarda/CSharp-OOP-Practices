using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Policy;
using System.Text;
using System.Threading.Tasks;

namespace CaesarCipher
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Sifre metin = new Sifre("ABZ");
            Console.Write("İlk hal : ");
            metin.yaz();
            Sifre sifreli = metin + 1;
            Console.Write("Şifrelenmiş hal : ");
            metin.yaz();
            Sifre coz = metin - 1;
            Console.Write("Şifrenin çözülmüş hal : ");
            metin.yaz();
        }
    }
}
class Sifre
{
    public string metin;
    public Sifre(string metin)
    {
        this.metin = metin;
    }
    public static Sifre operator +(Sifre Sifreleme, int Anahtar)
    {
        string SifrelenmisMetin = "";
        for (int i = 0; i < Sifreleme.metin.Length; i++)
        {
            int a = Sifreleme.metin[i] + Anahtar;
            if (a == 91) a = 65;
            if (a == 123) a = 97;
            char b = (char)a;
            SifrelenmisMetin += b;
        }
        Sifreleme.metin = SifrelenmisMetin;
        return new Sifre(Sifreleme.metin);
    }
    public static Sifre operator -(Sifre Sifreleme, int Anahtar)
    {
        string SifrelenenMetin = "";
        for (int i = 0; i < Sifreleme.metin.Length; i++)
        {
            int a = Sifreleme.metin[i] - Anahtar;
            if (a == 64) a = 90;
            if (a == 96) a = 122;
            char b = (char)a;
            SifrelenenMetin += b;
        }
        Sifreleme.metin = SifrelenenMetin;
        return new Sifre(Sifreleme.metin);
    }
    public void yaz()
    {
        Console.WriteLine(metin);
    }
}