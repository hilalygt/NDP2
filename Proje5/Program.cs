using System;
using System.Collections;

namespace Proje5
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("==================================================");
            Console.WriteLine("       PROJE 5: NON-GENERİK SIRALILİSTE TESTİ     ");
            Console.WriteLine("==================================================");

            // 1. Kurucu ve Ekle (Karışık sırayla eklenir, otomatik sıralanır)
            SiraliListe siraliListe = new SiraliListe();
            Console.WriteLine("\n[1] Ekle metodu ile karışık sırayla öğrenci no - isim ekleniyor...");
            siraliListe.Ekle(105, "Zeynep");
            siraliListe.Ekle(101, "Ali");
            siraliListe.Ekle(104, "Mehmet");
            siraliListe.Ekle(102, "Ayşe");
            siraliListe.Ekle(103, "Burak");

            YazdirSiraliListe("5 Öğrenci Eklendi (Anahtara Göre Otomatik Sıralı)", siraliListe);

            // 2. HashUret Metodu Testi
            Console.WriteLine("\n[2] HashUret() testi:");
            Console.WriteLine($"Anahtar 101 için HashUret: {siraliListe.HashUret(101)}");
            Console.WriteLine($"Anahtar 'test' için HashUret: {siraliListe.HashUret("test")}");

            // 3. Endeksleyici Testi
            Console.WriteLine("\n[3] Endeksleyici Testi (Okuma ve Güncelleme):");
            Console.WriteLine($"siraliListe[103] = {siraliListe[103]}");
            siraliListe[103] = "Burak (Temsilci)";
            Console.WriteLine($"Güncellenen siraliListe[103] = {siraliListe[103]}");

            // 4. Anahtarlar ve Degerler Özellikleri
            Console.WriteLine("\n[4] Anahtarlar ve Degerler Özellikleri:");
            Console.Write("Anahtarlar: [ ");
            foreach (var anahtar in siraliListe.Anahtarlar)
            {
                Console.Write(anahtar + " ");
            }
            Console.WriteLine("]");

            Console.Write("Degerler:   [ ");
            foreach (var deger in siraliListe.Degerler)
            {
                Console.Write(deger + " | ");
            }
            Console.WriteLine("]");

            // 5. Sil Metodu Testleri (Overloaded: İndeks ve Anahtar ile)
            Console.WriteLine("\n[5] Sil (Overloaded) Testleri:");
            Console.WriteLine("İndekse göre silme: siraliListe.Sil(0) (ilk sıradaki 101 siliniyor)...");
            siraliListe.Sil(0);
            YazdirSiraliListe("Sil(0) Sonrası", siraliListe);

            Console.WriteLine("Anahtara göre silme: siraliListe.Sil((object)104) (104 nolu Mehmet siliniyor)...");
            bool silindiMi = siraliListe.Sil((object)104);
            Console.WriteLine($"104 silindi mi? {silindiMi}");
            YazdirSiraliListe("Sil(104) Sonrası", siraliListe);

            // 6. Temizle Metodu Testi
            Console.WriteLine("\n[6] Temizle() testi:");
            siraliListe.Temizle();
            Console.WriteLine($"Temizle() sonrası Eleman Sayısı: {siraliListe.ElemanSayisi}");

            Console.WriteLine("\nProje 5 testleri başarıyla tamamlandı.");
        }

        static void YazdirSiraliListe(string baslik, SiraliListe liste)
        {
            Console.WriteLine($"\n--- {baslik} (Eleman Sayısı: {liste.ElemanSayisi}) ---");
            // Nümeratör testi: foreach ile DictionaryEntry olarak dolaşılır
            foreach (DictionaryEntry giris in liste)
            {
                Console.WriteLine($"  [No: {giris.Key,-5}] -> İsim: {giris.Value}");
            }
        }
    }
}
