using System;

namespace Proje2
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("==================================================");
            Console.WriteLine("          PROJE 2: NON-GENERİK KUYRUK TESTİ       ");
            Console.WriteLine("==================================================");

            // 1. Kurucu ve KuyrugaGir (Enqueue yerine)
            Kuyruk kuyruk = new Kuyruk();
            Console.WriteLine("\n[1] KuyrugaGir ile elemanlar ekleniyor...");
            kuyruk.KuyrugaGir("Ahmet");
            kuyruk.KuyrugaGir("Mehmet");
            kuyruk.KuyrugaGir("Ayşe");
            kuyruk.KuyrugaGir("Fatma");
            kuyruk.KuyrugaGir("Zeynep");

            YazdirKuyruk("Kuyruğa 5 Kişi Eklendi", kuyruk);

            // 2. Bak (Peek yerine)
            Console.WriteLine($"\n[2] Bak() çağrılıyor: Kuyruğun başındaki eleman = {kuyruk.Bak()}");
            Console.WriteLine($"Eleman Sayısı Değişmedi: {kuyruk.ElemanSayisi}");

            // 3. KuyruktanCik (Dequeue yerine)
            Console.WriteLine("\n[3] KuyruktanCik() işlemleri yapılıyor:");
            object cikan1 = kuyruk.KuyruktanCik();
            Console.WriteLine($"Kuyruktan çıkan 1. eleman: {cikan1}");
            object cikan2 = kuyruk.KuyruktanCik();
            Console.WriteLine($"Kuyruktan çıkan 2. eleman: {cikan2}");

            YazdirKuyruk("2 Kişi Çıktıktan Sonra", kuyruk);

            // Yeni ekleme (Dairesel tampon davranışı testi)
            Console.WriteLine("\n[4] Yeni elemanlar ekleniyor (Dairesel tampon testi)...");
            kuyruk.KuyrugaGir("Ali");
            kuyruk.KuyrugaGir("Veli");
            YazdirKuyruk("Ali ve Veli Eklendikten Sonra", kuyruk);

            // 5. Diziye (ToArray yerine)
            Console.WriteLine("\n[5] Diziye() metodu çağrılıyor...");
            object[] dizi = kuyruk.Diziye();
            Console.Write("Diziye aktarılan elemanlar: [ ");
            foreach (var eleman in dizi)
            {
                Console.Write(eleman + " ");
            }
            Console.WriteLine("]");

            // 6. Temizle (Clear yerine)
            Console.WriteLine("\n[6] Temizle() testi:");
            kuyruk.Temizle();
            Console.WriteLine($"Temizle() sonrası Eleman Sayısı: {kuyruk.ElemanSayisi}");

            Console.WriteLine("\nProje 2 testleri başarıyla tamamlandı.");
        }

        static void YazdirKuyruk(string baslik, Kuyruk kuyruk)
        {
            Console.Write($"{baslik} (Eleman Sayısı: {kuyruk.ElemanSayisi}): [ ");
            // Nümeratör (IEnumerable / IEnumerator) testi: foreach
            foreach (var item in kuyruk)
            {
                Console.Write(item + " ");
            }
            Console.WriteLine("]");
        }
    }
}
