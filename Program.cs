using System;
using System.Collections.Generic;
using System.Linq;

namespace VeriYapilariOdevleri
{
    // --- HAFTA 2: STACK (YIĞIN) ---
    class Hafta2
    {
        public static void Calistir()
        {
            // 1. 1..n arası toplam
            Stack<int> s1 = new Stack<int>();
            for (int i = 1; i <= 10; i++) s1.Push(i);
            int toplam = 0;
            while (s1.Count > 0) toplam += s1.Pop();

            // 2. String ters çevirme
            string kelime = "game";
            Stack<char> s2 = new Stack<char>(kelime);
            string ters = "";
            while (s2.Count > 0) ters += s2.Pop();

            // 3. Undo (Geri Al)
            Stack<string> islemler = new Stack<string>();
            islemler.Push("Add"); islemler.Push("Update");
            string geriAlinan = islemler.Pop();

            // 4. Peek() ile Çift/Tek (10 Adım)
            Stack<int> s4 = new Stack<int>();
            s4.Push(1);
            for (int i = 0; i < 10; i++)
            {
                int ust = s4.Peek();
                if (ust % 2 == 0) s4.Pop(); else s4.Push(ust + 1);
            }

            // 5. Parantez Denge
            string metin = "(())";
            Stack<char> p = new Stack<char>();
            bool dengeli = true;
            foreach (char c in metin)
            {
                if (c == '(') p.Push(c);
                else if (c == ')') { if (p.Count == 0) { dengeli = false; break; } p.Pop(); }
            }
            if (p.Count > 0) dengeli = false;
        }
    }

    // --- HAFTA 3: QUEUE & LIST ---
    class Hafta3
    {
        public static void Calistir()
        {
            // 1. Banka Kuyruğu
            Queue<string> banka = new Queue<string>(new[] { "Ali", "Ayşe", "Mehmet", "Zeynep" });
            Console.WriteLine(banka.Peek());
            banka.Dequeue(); banka.Dequeue();

            // 2. Ürün Stok (Contains)
            Queue<int> stok = new Queue<int>(new[] { 101, 203, 305 });
            bool varMi = stok.Contains(203);
            stok.Clear();

            // 3. Kuyruk Diziye (CopyTo)
            Queue<int> k3 = new Queue<int>(new[] { 10, 20, 30 });
            int[] dizi = new int[10];
            k3.CopyTo(dizi, 3);

            // 4. List Not Sistemi
            List<int> notlar = new List<int> { 80, 45, 90, 30, 70 };
            notlar.Sort(); notlar.Reverse();

            // 5. Ürün Listesi (RemoveAt)
            List<string> urunler = new List<string> { "Mouse", "Klavye", "Monitör" };
            int index = urunler.IndexOf("Klavye");
            urunler.RemoveAt(index);
        }
    }

    // --- HAFTA 5: REKÜRSİF (ÖZYİNELEMELİ) ---
    class Hafta5
    {
        // 1. 1'den n'e yazdır
        public static void Yazdir1n(int n)
        {
            if (n < 1) return;
            Yazdir1n(n - 1);
            Console.Write(n + " ");
        }

        // 2. n'den 1'e yazdır
        public static void Yazdirn1(int n)
        {
            if (n < 1) return;
            Console.Write(n + " ");
            Yazdirn1(n - 1);
        }

        // 3. Dizi elemanlarını yazdır
        public static void DiziYazdir(int[] dizi, int i)
        {
            if (i == dizi.Length) return;
            Console.Write(dizi[i] + " ");
            DiziYazdir(dizi, i + 1);
        }

        // 4. String ters çevir
        public static string TersCevir(string s)
        {
            if (s.Length <= 1) return s;
            return TersCevir(s.Substring(1)) + s[0];
        }

        // 5. 1'den n'e toplam
        public static int Toplam(int n)
        {
            if (n <= 1) return n;
            return n + Toplam(n - 1);
        }

        // 6. Dizide en büyük eleman
        public static int EnBuyuk(int[] dizi, int n)
        {
            if (n == 1) return dizi[0];
            return Math.Max(dizi[n - 1], EnBuyuk(dizi, n - 1));
        }

        // 7. Basamak toplamı
        public static int BasamakToplami(int n)
        {
            if (n == 0) return 0;
            return (n % 10) + BasamakToplami(n / 10);
        }
    }

    class Program
    {
        static void Main()
        {
            Console.WriteLine("--- Ödevler Çalıştırılıyor ---");
            Hafta2.Calistir();
            Hafta3.Calistir();

            // Hafta 5 örnek test
            Console.WriteLine("Hafta 5 - 1'den 5'e:");
            Hafta5.Yazdir1n(5);
            Console.WriteLine("\nHafta 5 - Basamak Toplamı (123): " + Hafta5.BasamakToplami(123));
        }
    }
}