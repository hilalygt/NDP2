using System;
using System.Collections;

namespace Proje4
{
    /// <summary>
    /// Non-generik HashTablo sınıfı (System.Collections.Hashtable benzeri).
    /// Anahtar-Değer (Key-Value) çiftlerini depolayan, O(1) ortalama erişim karmaşıklığına sahip
    /// kova zincirleme (chaining) yöntemli hash tablosu veri yapısıdır.
    /// </summary>
    public class HashTablo : IEnumerable
    {
        private class HashDugumu
        {
            public object Anahtar { get; set; }
            public object Deger { get; set; }
            public HashDugumu? Sonraki { get; set; }

            public HashDugumu(object anahtar, object deger, HashDugumu? sonraki = null)
            {
                Anahtar = anahtar;
                Deger = deger;
                Sonraki = sonraki;
            }
        }

        private HashDugumu?[] _kovalar;
        private int _elemanSayisi;
        private const int VarsayilanKapasite = 7;
        private const double YukFaktoru = 0.75;

        /// <summary>
        /// Hash tablosundaki toplam eleman sayısını döndürür (Count özelliği yerine).
        /// </summary>
        public int ElemanSayisi
        {
            get { return _elemanSayisi; }
        }

        /// <summary>
        /// Hash tablosundaki tüm anahtarların koleksiyonunu döndürür (Keys özelliği yerine).
        /// </summary>
        public ICollection Anahtarlar
        {
            get
            {
                object[] anahtarDizisi = new object[_elemanSayisi];
                int indeks = 0;
                for (int i = 0; i < _kovalar.Length; i++)
                {
                    HashDugumu? suanki = _kovalar[i];
                    while (suanki != null)
                    {
                        anahtarDizisi[indeks++] = suanki.Anahtar;
                        suanki = suanki.Sonraki;
                    }
                }
                return anahtarDizisi;
            }
        }

        /// <summary>
        /// Hash tablosundaki tüm değerlerin koleksiyonunu döndürür (Values özelliği yerine).
        /// </summary>
        public ICollection Degerler
        {
            get
            {
                object[] degerDizisi = new object[_elemanSayisi];
                int indeks = 0;
                for (int i = 0; i < _kovalar.Length; i++)
                {
                    HashDugumu? suanki = _kovalar[i];
                    while (suanki != null)
                    {
                        degerDizisi[indeks++] = suanki.Deger;
                        suanki = suanki.Sonraki;
                    }
                }
                return degerDizisi;
            }
        }

        /// <summary>
        /// Varsayılan kurucu metot.
        /// </summary>
        public HashTablo() : this(VarsayilanKapasite)
        {
        }

        /// <summary>
        /// Belirtilen kova kapasitesiyle hash tablosunu başlatan kurucu metot.
        /// </summary>
        /// <param name="baslangicKapasitesi">Başlangıç kova sayısı</param>
        public HashTablo(int baslangicKapasitesi)
        {
            if (baslangicKapasitesi <= 0)
                throw new ArgumentOutOfRangeException(nameof(baslangicKapasitesi), "Kapasite 0'dan büyük olmalıdır.");

            _kovalar = new HashDugumu[baslangicKapasitesi];
            _elemanSayisi = 0;
        }

        /// <summary>
        /// Verilen anahtar için kova indeksini üreten hash fonksiyonu.
        /// </summary>
        /// <param name="anahtar">Hash değeri üretilecek anahtar</param>
        /// <returns>Geçerli bir kova dizi indeksi</returns>
        public int HashUret(object anahtar)
        {
            if (anahtar == null)
                throw new ArgumentNullException(nameof(anahtar), "Anahtar null olamaz.");

            // Negatif hash kodlarının pozitif indekse dönüştürülmesi
            int hashKodu = anahtar.GetHashCode();
            int indeks = (hashKodu & 0x7FFFFFFF) % _kovalar.Length;
            return indeks;
        }

        /// <summary>
        /// Hash tablosuna yeni bir anahtar-değer çifti ekler (Add metodu yerine).
        /// </summary>
        /// <param name="anahtar">Benzersiz anahtar</param>
        /// <param name="deger">İlişkili değer</param>
        public void Ekle(object anahtar, object deger)
        {
            if (anahtar == null)
                throw new ArgumentNullException(nameof(anahtar), "Anahtar null olamaz.");

            // Kapasite kontrolü ve yeniden boyutlandırma
            if ((double)(_elemanSayisi + 1) / _kovalar.Length > YukFaktoru)
            {
                TabloyuGenislet();
            }

            int indeks = HashUret(anahtar);
            HashDugumu? suanki = _kovalar[indeks];

            // Anahtar zaten var mı kontrol et
            while (suanki != null)
            {
                if (Equals(suanki.Anahtar, anahtar))
                    throw new ArgumentException($"'{anahtar}' anahtarı tabloda zaten mevcut.");
                suanki = suanki.Sonraki;
            }

            // Çarpışma zincirinin başına yeni düğüm eklenir
            HashDugumu yeniDugum = new HashDugumu(anahtar, deger, _kovalar[indeks]);
            _kovalar[indeks] = yeniDugum;
            _elemanSayisi++;
        }

        /// <summary>
        /// Belirtilen anahtara sahip elemanı tablodan kaldırır (Remove metodu yerine).
        /// </summary>
        /// <param name="anahtar">Silinecek elemanın anahtarı</param>
        /// <returns>Eleman bulunup silindiyse true, yoksa false</returns>
        public bool Sil(object anahtar)
        {
            if (anahtar == null)
                return false;

            int indeks = HashUret(anahtar);
            HashDugumu? suanki = _kovalar[indeks];
            HashDugumu? onceki = null;

            while (suanki != null)
            {
                if (Equals(suanki.Anahtar, anahtar))
                {
                    if (onceki == null)
                    {
                        _kovalar[indeks] = suanki.Sonraki;
                    }
                    else
                    {
                        onceki.Sonraki = suanki.Sonraki;
                    }
                    _elemanSayisi--;
                    return true;
                }
                onceki = suanki;
                suanki = suanki.Sonraki;
            }

            return false;
        }

        /// <summary>
        /// Hash tablosundaki tüm girdileri temizler (Clear metodu yerine).
        /// </summary>
        public void Temizle()
        {
            Array.Clear(_kovalar, 0, _kovalar.Length);
            _elemanSayisi = 0;
        }

        /// <summary>
        /// Anahtar ile değere erişim veya güncelleme sağlayan Endeksleyici.
        /// </summary>
        /// <param name="anahtar">Erişilmek istenen anahtar</param>
        public object this[object anahtar]
        {
            get
            {
                if (anahtar == null)
                    throw new ArgumentNullException(nameof(anahtar));

                int indeks = HashUret(anahtar);
                HashDugumu? suanki = _kovalar[indeks];

                while (suanki != null)
                {
                    if (Equals(suanki.Anahtar, anahtar))
                        return suanki.Deger;
                    suanki = suanki.Sonraki;
                }

                throw new KeyNotFoundException($"'{anahtar}' anahtarı hash tablosunda bulunamadı.");
            }
            set
            {
                if (anahtar == null)
                    throw new ArgumentNullException(nameof(anahtar));

                int indeks = HashUret(anahtar);
                HashDugumu? suanki = _kovalar[indeks];

                while (suanki != null)
                {
                    if (Equals(suanki.Anahtar, anahtar))
                    {
                        suanki.Deger = value;
                        return;
                    }
                    suanki = suanki.Sonraki;
                }

                // Yoksa yeni eleman olarak ekle
                Ekle(anahtar, value);
            }
        }

        /// <summary>
        /// Tablo üzerinde foreach ile DictionaryEntry nesneleri olarak gezinmeyi sağlayan Nümeratör.
        /// </summary>
        public IEnumerator GetEnumerator()
        {
            return new HashTabloNumerateur(this);
        }

        private void TabloyuGenislet()
        {
            int yeniKapasite = _kovalar.Length * 2 + 1;
            HashDugumu?[] eskiKovalar = _kovalar;
            _kovalar = new HashDugumu[yeniKapasite];
            _elemanSayisi = 0;

            for (int i = 0; i < eskiKovalar.Length; i++)
            {
                HashDugumu? suanki = eskiKovalar[i];
                while (suanki != null)
                {
                    Ekle(suanki.Anahtar, suanki.Deger);
                    suanki = suanki.Sonraki;
                }
            }
        }

        /// <summary>
        /// HashTablo için özel Nümeratör sınıfı.
        /// </summary>
        private class HashTabloNumerateur : IEnumerator
        {
            private readonly HashTablo _tablo;
            private int _kovaIndeksi;
            private HashDugumu? _suankiDugum;
            private bool _basladi;

            public HashTabloNumerateur(HashTablo tablo)
            {
                _tablo = tablo;
                _kovaIndeksi = -1;
                _suankiDugum = null;
                _basladi = false;
            }

            public object Current
            {
                get
                {
                    if (!_basladi || _suankiDugum == null)
                        throw new InvalidOperationException("Nümeratör sınırların dışında.");
                    return new DictionaryEntry(_suankiDugum.Anahtar, _suankiDugum.Deger);
                }
            }

            public bool MoveNext()
            {
                _basladi = true;

                if (_suankiDugum != null && _suankiDugum.Sonraki != null)
                {
                    _suankiDugum = _suankiDugum.Sonraki;
                    return true;
                }

                while (++_kovaIndeksi < _tablo._kovalar.Length)
                {
                    if (_tablo._kovalar[_kovaIndeksi] != null)
                    {
                        _suankiDugum = _tablo._kovalar[_kovaIndeksi];
                        return true;
                    }
                }

                _suankiDugum = null;
                return false;
            }

            public void Reset()
            {
                _kovaIndeksi = -1;
                _suankiDugum = null;
                _basladi = false;
            }
        }
    }
}
