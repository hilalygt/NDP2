using System;

namespace Proje6
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("==================================================");
            Console.WriteLine("        PROJE 6: GENERİK LİSTE<T> TESTİ           ");
            Console.WriteLine("==================================================");

            // 1. Kurucu ve Overloaded Ekle (Add ve Insert yerine)
            Liste<string> sehirler = new Liste<string>();
            Console.WriteLine("\n[1] Ekle(T) (sona ekleme) ile şehirler ekleniyor...");
            sehirler.Ekle("Trabzon");
            sehirler.Ekle("Ankara");
            sehirler.Ekle("İzmir");
            sehirler.Ekle("Bursa");

            YazdirListe("İlk Eklemeler Sonrası", sehirler);

            Console.WriteLine("\n[2] Ekle(int indeks, T deger) (araya ekleme) ile 1. indekse 'İstanbul' ekleniyor...");
            sehirler.Ekle(1, "İstanbul");
            YazdirListe("Araya Ekleme Sonrası", sehirler);

            // 3. Endeksleyici Testi
            Console.WriteLine($"\n[3] Endeksleyici Testi: sehirler[1] = {sehirler[1]}");
            sehirler[1] = "İstanbul (Kadıköy)";
            Console.WriteLine($"Güncellenen sehirler[1] = {sehirler[1]}");

            // 4. Bul ve VarMi Testleri
            Console.WriteLine("\n[4] Arama Testleri:");
            Console.WriteLine($"VarMi(\"Trabzon\") : {sehirler.VarMi("Trabzon")}");
            Console.WriteLine($"Bul(\"Trabzon\") indeksi : {sehirler.Bul("Trabzon")}");
            Console.WriteLine($"VarMi(\"Antalya\") : {sehirler.VarMi("Antalya")}");
            Console.WriteLine($"Bul(\"Antalya\") indeksi : {sehirler.Bul("Antalya")}");

            // 5. Overloaded Sil Testleri (İndekse göre ve değere göre)
            Console.WriteLine("\n[5] Sil (Overloaded) Testleri:");
            Console.WriteLine("İndekse göre silme: sehirler.Sil(0) ('Trabzon' siliniyor)...");
            sehirler.Sil(0);
            YazdirListe("Sil(0) Sonrası", sehirler);

            Console.WriteLine("Değere göre silme: sehirler.Sil(\"Bursa\")...");
            bool silindiMi = sehirler.Sil("Bursa");
            Console.WriteLine($"Bursa silindi mi? {silindiMi}");
            YazdirListe("Sil(\"Bursa\") Sonrası", sehirler);

            // 6. Sirala (Sort yerine)
            Console.WriteLine("\n[6] Sirala() testi (QuickSort)...");
            sehirler.Sirala();
            YazdirListe("Sirala() Sonrası (Alfabetik)", sehirler);

            // 7. TerCevir (Reverse yerine)
            Console.WriteLine("\n[7] TerCevir() testi...");
            sehirler.TerCevir();
            YazdirListe("TerCevir() Sonrası (Ters Alfabetik)", sehirler);

            // 8. Temizle Testi
            Console.WriteLine("\n[8] Temizle() testi:");
            sehirler.Temizle();
            Console.WriteLine($"Temizle() sonrası Eleman Sayısı: {sehirler.ElemanSayisi}");

            // 9. Sayısal Liste (Liste<int>) ile Ekstra Hızlı Test
            Console.WriteLine("\n[9] Sayısal Tip ile Tip Güvenliği Testi (Liste<int>):");
            Liste<int> sayilar = new Liste<int>();
            sayilar.Ekle(50);
            sayilar.Ekle(20);
            sayilar.Ekle(80);
            sayilar.Ekle(10);
            Console.Write("Orijinal sayılar: [ ");
            foreach (var sayi in sayilar) Console.Write(sayi + " ");
            Console.WriteLine("]");

            sayilar.Sirala();
            Console.Write("Sıralı sayılar:   [ ");
            foreach (var sayi in sayilar) Console.Write(sayi + " ");
            Console.WriteLine("]");

            Console.WriteLine("\nProje 6 testleri başarıyla tamamlandı.");
        }

        static void YazdirListe<T>(string baslik, Liste<T> liste)
        {
            Console.Write($"{baslik} (Eleman Sayısı: {liste.ElemanSayisi}): [ ");
            // Generik Nümeratör (IEnumerable<T> / IEnumerator<T>) testi: foreach
            foreach (var item in liste)
            {
                Console.Write(item + " | ");
            }
            Console.WriteLine("]");
        }
    }
}
