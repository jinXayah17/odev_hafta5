using System;

class Program
{
    static void Main()
    {
        Console.WriteLine("--- 1. Soru: 1'den 5'e kadar ---");
        BirdenNeYazdir(5);

        Console.WriteLine("\n--- 2. Soru: 5'ten 1'e kadar ---");
        NdenBireYazdir(5);

        Console.WriteLine("\n--- 3. Soru: Diziyi Yazdır ---");
        int[] sayilar = { 10, 20, 30, 40 };
        DiziYazdir(sayilar, 0);

        Console.WriteLine("\n--- 4. Soru: String Ters Çevir ---");
        Console.WriteLine(TersCevir("programlama"));

        Console.WriteLine("\n--- 5. Soru: 1'den 5'e kadar Toplam ---");
        Console.WriteLine(Topla(5));

        Console.WriteLine("\n--- 6. Soru: Dizideki En Büyük Eleman ---");
        Console.WriteLine(EnBuyukBul(sayilar, sayilar.Length));

        Console.WriteLine("\n--- 7. Soru: Basamak Toplamı (1234) ---");
        Console.WriteLine(BasamakToplami(1234));

        Console.ReadLine(); // Konsolun hemen kapanmamasını sağlar
    }

    // 1. 1’den n’e kadar sayıları rekürsif yazdır.
    static void BirdenNeYazdir(int n)
    {
        if (n == 0) return;
        BirdenNeYazdir(n - 1);
        Console.WriteLine(n);
    }

    // 2. n’den 1’e kadar sayıları rekürsif yazdır.
    static void NdenBireYazdir(int n)
    {
        if (n == 0) return;
        Console.WriteLine(n);
        NdenBireYazdir(n - 1);
    }

    // 3. Bir dizinin elemanlarını rekürsif yazdır.
    static void DiziYazdir(int[] dizi, int index)
    {
        if (index == dizi.Length) return;
        Console.WriteLine(dizi[index]);
        DiziYazdir(dizi, index + 1);
    }

    // 4. Bir string’i rekürsif ters çevir.
    static string TersCevir(string metin)
    {
        if (metin.Length <= 1) return metin;
        return metin[metin.Length - 1] + TersCevir(metin.Substring(0, metin.Length - 1));
    }

    // 5. 1’den n’e kadar toplamı rekürsif bul.
    static int Topla(int n)
    {
        if (n == 1) return 1;
        return n + Topla(n - 1);
    }

    // 6. Bir dizide en büyük elemanı rekürsif bul.
    static int EnBuyukBul(int[] dizi, int n)
    {
        if (n == 1) return dizi[0];
        return Math.Max(dizi[n - 1], EnBuyukBul(dizi, n - 1));
    }

    // 7. Bir sayının basamakları toplamını rekürsif hesapla.
    static int BasamakToplami(int sayi)
    {
        if (sayi == 0) return 0;
        return (sayi % 10) + BasamakToplami(sayi / 10);
    }
}