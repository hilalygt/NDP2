using System;

namespace Proje3
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("==================================================");
            Console.WriteLine("          PROJE 3: NON-GENERİK YIĞIN TESTİ        ");
            Console.WriteLine("==================================================");

            // 1. Kurucu ve Doldur (Push yerine)
            Yigin yigin = new Yigin();
            Console.WriteLine("\n[1] Doldur (Push) ile yığına elemanlar ekleniyor...");
            yigin.Doldur(10);
            yigin.Doldur(20);
            yigin.Doldur(30);
            yigin.Doldur(40);
            yigin.Doldur(50);

            YazdirYigin("5 Eleman Eklendi", yigin);

            // 2. Bak (Peek yerine)
            Console.WriteLine($"\n[2] Bak() çağrılıyor: Yığının en üstündeki eleman = {yigin.Bak()}");
            Console.WriteLine($"Eleman Sayısı Değişmedi: {yigin.ElemanSayisi}");

            // 3. Cek (Pop yerine)
            Console.WriteLine("\n[3] Cek() işlemleri yapılıyor:");
            object cikan1 = yigin.Cek();
            Console.WriteLine($"Yığından çekilen 1. eleman: {cikan1}");
            object cikan2 = yigin.Cek();
            Console.WriteLine($"Yığından çekilen 2. eleman: {cikan2}");

            YazdirYigin("2 Eleman Çekildikten Sonra", yigin);

            // 4. Yeni eleman ekleme
            Console.WriteLine("\n[4] Yeni eleman (99) yığına dolduruluyor...");
            yigin.Doldur(99);
            YazdirYigin("99 Eklendikten Sonra", yigin);

            // 5. Diziye (ToArray yerine)
            Console.WriteLine("\n[5] Diziye() metodu çağrılıyor...");
            object[] dizi = yigin.Diziye();
            Console.Write("Diziye aktarılan elemanlar (LIFO sırasıyla): [ ");
            foreach (var eleman in dizi)
            {
                Console.Write(eleman + " ");
            }
            Console.WriteLine("]");

            // 6. Temizle (Clear yerine)
            Console.WriteLine("\n[6] Temizle() testi:");
            yigin.Temizle();
            Console.WriteLine($"Temizle() sonrası Eleman Sayısı: {yigin.ElemanSayisi}");

            Console.WriteLine("\nProje 3 testleri başarıyla tamamlandı.");
        }

        static void YazdirYigin(string baslik, Yigin yigin)
        {
            Console.Write($"{baslik} (Eleman Sayısı: {yigin.ElemanSayisi}): [ ");
            // Nümeratör (IEnumerable / IEnumerator) testi: foreach
            foreach (var item in yigin)
            {
                Console.Write(item + " ");
            }
            Console.WriteLine("]");
        }
    }
}
