using System;

namespace Proje1
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("==================================================");
            Console.WriteLine("        PROJE 1: NON-GENERİK DİZİLİSTE TESTİ     ");
            Console.WriteLine("==================================================");

            // 1. Kurucu ve SonaEkle (Add yerine)
            DiziListe liste = new DiziListe();
            Console.WriteLine("\n[1] Elemanlar SonaEkle ile ekleniyor...");
            liste.SonaEkle(45);
            liste.SonaEkle(12);
            liste.SonaEkle(89);
            liste.SonaEkle(33);
            liste.SonaEkle(7);

            YazdirListe("İlk Eklemeler Sonrası", liste);

            // 2. ArayaEkle (Insert yerine)
            Console.WriteLine("\n[2] ArayaEkle testi: 2. indekse 99 ekleniyor...");
            liste.ArayaEkle(2, 99);
            YazdirListe("ArayaEkle(2, 99) Sonrası", liste);

            // 3. Endeksleyici Testi
            Console.WriteLine($"\n[3] Endeksleyici Testi: liste[2] = {liste[2]}");
            liste[2] = 100;
            Console.WriteLine($"liste[2] değeri 100 olarak güncellendi. Yeni liste[2] = {liste[2]}");

            // 4. Bul ve VarMi Testi
            Console.WriteLine($"\n[4] Arama Testleri:");
            Console.WriteLine($"VarMi(33) : {liste.VarMi(33)}");
            Console.WriteLine($"Bul(33) indeksi : {liste.Bul(33)}");
            Console.WriteLine($"VarMi(555) : {liste.VarMi(555)}");
            Console.WriteLine($"Bul(555) indeksi : {liste.Bul(555)}");

            // 5. Sil Testi (Aşırı Yüklenmiş - Overloaded)
            Console.WriteLine("\n[5] Sil (Overloaded) Testleri:");
            Console.WriteLine("İndekse göre sil: liste.Sil(0) (ilk eleman 45 siliniyor)...");
            liste.Sil(0);
            YazdirListe("Sil(0) Sonrası", liste);

            Console.WriteLine("Değere göre sil: liste.Sil((object)100) ...");
            bool silindi = liste.Sil((object)100);
            Console.WriteLine($"Silme sonucu: {silindi}");
            YazdirListe("Sil(100) Sonrası", liste);

            // 6. Sirala (Sort yerine)
            Console.WriteLine("\n[6] Sirala (QuickSort) testi yapılıyor...");
            liste.Sirala();
            YazdirListe("Sirala() Sonrası (Küçükten Büyüğe)", liste);

            // 7. TerCevir (Reverse yerine)
            Console.WriteLine("\n[7] TerCevir (Reverse) testi yapılıyor...");
            liste.TerCevir();
            YazdirListe("TerCevir() Sonrası (Büyükten Küçüğe)", liste);

            // 8. Temizle (Clear yerine)
            Console.WriteLine("\n[8] Temizle testi yapılıyor...");
            liste.Temizle();
            Console.WriteLine($"Temizle() Sonrası Eleman Sayısı: {liste.ElemanSayisi}");

            Console.WriteLine("\nProje 1 testleri başarıyla tamamlandı.");
        }

        static void YazdirListe(string baslik, DiziListe liste)
        {
            Console.Write($"{baslik} (Eleman Sayısı: {liste.ElemanSayisi}): [ ");
            // Nümeratör (IEnumerable / IEnumerator) testi: foreach
            foreach (var item in liste)
            {
                Console.Write(item + " ");
            }
            Console.WriteLine("]");
        }
    }
}
