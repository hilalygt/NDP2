using System;
using System.Collections;

namespace Proje4
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("==================================================");
            Console.WriteLine("        PROJE 4: NON-GENERİK HASHTABLO TESTİ      ");
            Console.WriteLine("==================================================");

            // 1. Kurucu ve Ekle
            HashTablo tablo = new HashTablo();
            Console.WriteLine("\n[1] Ekle metodu ile plaka-şehir eşleşmeleri ekleniyor...");
            tablo.Ekle("34", "İstanbul");
            tablo.Ekle("06", "Ankara");
            tablo.Ekle("35", "İzmir");
            tablo.Ekle("16", "Bursa");
            tablo.Ekle("07", "Antalya");

            YazdirTablo("5 Eleman Eklendi", tablo);

            // 2. HashUret Metodu Testi
            Console.WriteLine("\n[2] HashUret() testi:");
            Console.WriteLine($"'34' için üretilen kova indeksi: {tablo.HashUret("34")}");
            Console.WriteLine($"'06' için üretilen kova indeksi: {tablo.HashUret("06")}");
            Console.WriteLine($"'35' için üretilen kova indeksi: {tablo.HashUret("35")}");

            // 3. Endeksleyici Testi
            Console.WriteLine("\n[3] Endeksleyici Testi (Okuma ve Yazma):");
            Console.WriteLine($"tablo[\"34\"] = {tablo["34"]}");
            Console.WriteLine($"tablo[\"06\"] = {tablo["06"]}");

            Console.WriteLine("tablo[\"34\"] değeri 'İstanbul (Metropol)' olarak güncelleniyor...");
            tablo["34"] = "İstanbul (Metropol)";
            Console.WriteLine($"Güncellenen tablo[\"34\"] = {tablo["34"]}");

            // 4. Anahtarlar ve Degerler Özellikleri
            Console.WriteLine("\n[4] Anahtarlar ve Degerler Özellikleri:");
            Console.Write("Anahtarlar: [ ");
            foreach (var anahtar in tablo.Anahtarlar)
            {
                Console.Write(anahtar + " ");
            }
            Console.WriteLine("]");

            Console.Write("Degerler:   [ ");
            foreach (var deger in tablo.Degerler)
            {
                Console.Write(deger + " | ");
            }
            Console.WriteLine("]");

            // 5. Sil Metodu Testi
            Console.WriteLine("\n[5] Sil metodu testi (16 - Bursa siliniyor)...");
            bool silindiMi = tablo.Sil("16");
            Console.WriteLine($"'16' anahtarı silindi mi? {silindiMi}");
            YazdirTablo("Bursa Silindikten Sonra", tablo);

            bool olmayanSil = tablo.Sil("99");
            Console.WriteLine($"Olmayan '99' anahtarı silme denemesi: {olmayanSil}");

            // 6. Temizle Metodu Testi
            Console.WriteLine("\n[6] Temizle() testi:");
            tablo.Temizle();
            Console.WriteLine($"Temizle() sonrası Eleman Sayısı: {tablo.ElemanSayisi}");

            Console.WriteLine("\nProje 4 testleri başarıyla tamamlandı.");
        }

        static void YazdirTablo(string baslik, HashTablo tablo)
        {
            Console.WriteLine($"\n--- {baslik} (Eleman Sayısı: {tablo.ElemanSayisi}) ---");
            // Nümeratör testi: foreach ile DictionaryEntry olarak dolaşılır
            foreach (DictionaryEntry giris in tablo)
            {
                Console.WriteLine($"  [Anahtar: {giris.Key,-6}] -> Değer: {giris.Value}");
            }
        }
    }
}
