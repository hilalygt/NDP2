# NDP2 - Nesneye Dayalı Programlama Veri Yapıları Proje Ödevi

Bu repo, Nesneye Dayalı Programlama (NDP) dersi kapsamında sıfırdan, C# yerleşik koleksiyon kütüphanelerine dayanmaksızın saf OOP prensipleri ve temel dizi/düğüm yapılarıyla geliştirilmiş 6 adet veri yapısı projesini içermektedir.

Tüm projeler tek bir Visual Studio Solution (`NDP2.sln`) altında toplanmış olup bağımsız çalıştırılabilir test konsol uygulamalarına sahiptir.

---

## 📌 Proje İçeriği ve Yapısı

| Proje Adı | Veri Yapısı Türü | Yerini Aldığı Sınıf | Temel Mekanizma / Algoritma |
| :--- | :--- | :--- | :--- |
| **Proje1** | `DiziListe` | `ArrayList` (Non-generik) | Dinamik Dizi, QuickSort, Özel Nümeratör |
| **Proje2** | `Kuyruk` | `Queue` (Non-generik) | Dairesel Tampon (Circular Buffer - FIFO) |
| **Proje3** | `Yigin` | `Stack` (Non-generik) | Dinamik Dizi (LIFO / Son Giren İlk Çıkar) |
| **Proje4** | `HashTablo` | `Hashtable` (Non-generik) | Kova Zincirleme (Chaining - O(1)), Hash Fonksiyonu |
| **Proje5** | `SiraliListe` | `SortedList` (Non-generik) | Paralel Diziler, İkili Arama (Binary Search - O(log N)) |
| **Proje6** | `Liste<T>` | `List<T>` (Generik) | Tip Güvenli Dinamik Dizi, QuickSort |

---

## 🚀 Projelerin Detaylı İncelemesi

### 1. Proje1: Non-generik `DiziListe` (ArrayList)
- **Özellikler:** `ElemanSayisi`, `Kapasite`
- **Metodlar:**
  - `<Kurucu>`: Parametresiz (varsayılan 4 elemanlık) veya başlangıç kapasitesi alan aşırı yüklenmiş kurucular.
  - `SonaEkle(object deger)`: Dizinin sonuna ekleme yapar, kapasite dolduğunda otomatik 2 katına genişletir.
  - `ArayaEkle(int indeks, object deger)`: İstenilen indekse eleman ekler, sonraki elemanları sağa kaydırır.
  - `Sil(int indeks)`: İndekse göre eleman siler ve sola kaydırır (Overloaded).
  - `Sil(object deger)`: Değere göre ilk eşleşeni siler (Overloaded).
  - `VarMi(object deger)`: Elemanın listede olup olmadığını sorgular (bool döner).
  - `Bul(object deger)`: Elemanın dizideki ilk indeksini döner, yoksa -1 döner.
  - `Sirala()`: QuickSort (Hızlı Sıralama) algoritması ile `IComparable` arayüzü üzerinden artan sırada sıralar.
  - `TerCevir()`: İki işaretçi mantığıyla diziyi ters çevirir.
  - `<Endeksleyici>`: `this[int indeks]` ile doğrudan dizi erişimi ve atama sağlar.
  - `<Nümeratör>`: `IEnumerable` ve `IEnumerator` arayüzlerini uygulayarak `foreach` döngüsünü destekler.

---

### 2. Proje2: Non-generik `Kuyruk` (Queue)
- **Çalışma Prensibi:** FIFO (First In First Out). Dairesel Tampon (Circular Buffer) algoritması kullanılmıştır.
- **Özellikler:** `ElemanSayisi`, `Kapasite`
- **Metodlar:**
  - `KuyrugaGir(object deger)`: Kuyruğun sonuna eleman ekler. Dizi dolduğunda dairesel yapıyı bozmadan kapasiteyi 2 katına çıkarır.
  - `KuyruktanCik()`: Kuyruğun başındaki elemanı çıkarır ve döner.
  - `Bak()`: Kuyruğun başındaki elemanı çıkarmadan gösterir.
  - `Temizle()`: Tüm kuyruğu sıfırlar.
  - `Diziye()`: Kuyruktaki elemanları FIFO sırasına göre yeni bir `object[]` dizisi olarak döndürür.
  - `<Nümeratör>`: `IEnumerable` ve `IEnumerator` ile `foreach` desteği.

---

### 3. Proje3: Non-generik `Yigin` (Stack)
- **Çalışma Prensibi:** LIFO (Last In First Out / Son Giren İlk Çıkar).
- **Özellikler:** `ElemanSayisi`, `Kapasite`
- **Metodlar:**
  - `Doldur(object deger)`: Yığının en üstüne (tepesine) yeni eleman koyar.
  - `Cek()`: En üstteki elemanı yığından çıkarır ve döndürür.
  - `Bak()`: En üstteki elemanı çıkarmadan gösterir.
  - `Temizle()`: Yığını boşaltır.
  - `Diziye()`: Yığındaki elemanları en üstten en alta LIFO sırasında yeni bir `object[]` olarak aktarır.
  - `<Nümeratör>`: Tepeden tabana doğru `foreach` dolaşımını sağlar.

---

### 4. Proje4: Non-generik `HashTablo` (Hashtable)
- **Çalışma Prensibi:** Çarpışma çözümü için **Ayrı Zincirleme (Separate Chaining)** bağlı liste tekniği kullanılmıştır.
- **Özellikler:** `ElemanSayisi`, `Anahtarlar` (ICollection), `Degerler` (ICollection)
- **Metodlar:**
  - `HashUret(object anahtar)`: Anahtarın `GetHashCode()` değerini tablo kova aralığına mod alarak dönüştüren hash fonksiyonu.
  - `Ekle(object anahtar, object deger)`: Anahtar-değer çiftini ilgili kovaya ekler. Yük faktörü (0.75) aşıldığında tabloyu genişletip elemanları yeniden hash'ler (Rehashing).
  - `Sil(object anahtar)`: Anahtara ait düğümü zincirden çıkarır.
  - `Temizle()`: Tabloyu tamamen temizler.
  - `<Endeksleyici>`: `this[object anahtar]` ile okuma ve yazma/güncelleme imkanı.
  - `<Nümeratör>`: Tabloyu `DictionaryEntry` elemanları halinde `foreach` ile dolaştırır.

---

### 5. Proje5: Non-generik `SiraliListe` (SortedList)
- **Çalışma Prensibi:** Sıralı tutulan paralel anahtar ve değer dizileri (`_anahtarlar`, `_degerler`) ve **İkili Arama (Binary Search)** algoritması.
- **Özellikler:** `ElemanSayisi`, `Kapasite`, `Anahtarlar`, `Degerler`
- **Metodlar:**
  - `Ekle(object anahtar, object deger)`: İkili arama ile doğru sıralı konumu bulur, elemanları kaydırıp araya yerleştirir. Otomatik sıralı kalır.
  - `Sil(int indeks)`: İndekse göre elemanı kaldırır (Overloaded).
  - `Sil(object anahtar)`: Anahtara göre ikili arama yapıp siler (Overloaded).
  - `HashUret(object anahtar)`: Anahtarın hash kodunu üretir.
  - `Temizle()`: Listeyi temizler.
  - `<Endeksleyici>`: `this[object anahtar]` ile anahtara karşılık gelen değere erişim ve güncelleme.
  - `<Nümeratör>`: Sıralı anahtar-değer çiftlerini `DictionaryEntry` olarak `foreach` ile döndürür.

---

### 6. Proje6: Generik `Liste<T>` (List<T>)
- **Çalışma Prensibi:** Tip güvenli (Type-safe), boxing/unboxing maliyeti olmayan dinamik generic dizi.
- **Özellikler:** `ElemanSayisi`, `Kapasite`
- **Metodlar:**
  - `<Kurucu>`: Varsayılan ve kapasite parametreli kurucular.
  - `Ekle(T deger)`: Listenin sonuna ekler (Overloaded - Add).
  - `Ekle(int indeks, T deger)`: Belirtilen indekse araya ekler (Overloaded - Insert).
  - `Sil(int indeks)`: İndekse göre siler (Overloaded - RemoveAt).
  - `Sil(T deger)`: Değere göre siler (Overloaded - Remove).
  - `VarMi(T deger)`: Elemanın varlığını sorgular.
  - `Bul(T deger)`: İlk indeks numarasını döner.
  - `Sirala()`: `Comparer<T>.Default` ile QuickSort algoritması uygular.
  - `TerCevir()`: Elemanları ters çevirir.
  - `<Endeksleyici>`: `this[int indeks]` tip güvenli erişim.
  - `<Nümeratör>`: `IEnumerable<T>` ve `IEnumerator<T>` generik gezinti.

---

## 🛠️ Projeleri Derleme ve Çalıştırma

Tüm projeleri derlemek için:
```bash
dotnet build NDP2.sln
```

İstediğiniz projeyi çalıştırmak için:
```bash
dotnet run --project Proje1
dotnet run --project Proje2
dotnet run --project Proje3
dotnet run --project Proje4
dotnet run --project Proje5
dotnet run --project Proje6
```

---

## 🌐 GitHub Bağlantısı
- **GitHub Repository:** [https://github.com/hilalygt/NDP2](https://github.com/hilalygt/NDP2)
