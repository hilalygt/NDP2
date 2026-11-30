using System;
using System.Collections;

namespace Proje5
{
    /// <summary>
    /// Non-generik Sıralı Liste sınıfı (System.Collections.SortedList benzeri).
    /// Anahtarlara göre sıralı tutulan paralel diziler (keys, values) tabanlı veri yapısıdır.
    /// İkili arama (Binary Search) ile O(log N) erişim sağlar.
    /// </summary>
    public class SiraliListe : IEnumerable
    {
        private object[] _anahtarlar;
        private object[] _degerler;
        private int _elemanSayisi;
        private const int VarsayilanKapasite = 4;

        /// <summary>
        /// Listedeki toplam anahtar-değer çifti sayısını döndürür (Count özelliği yerine).
        /// </summary>
        public int ElemanSayisi
        {
            get { return _elemanSayisi; }
        }

        /// <summary>
        /// Listenin mevcut toplam kapasitesini döndürür.
        /// </summary>
        public int Kapasite
        {
            get { return _anahtarlar.Length; }
        }

        /// <summary>
        /// Sıralı anahtarların koleksiyonunu döndürür (Keys özelliği yerine).
        /// </summary>
        public ICollection Anahtarlar
        {
            get
            {
                object[] sonuc = new object[_elemanSayisi];
                Array.Copy(_anahtarlar, 0, sonuc, 0, _elemanSayisi);
                return sonuc;
            }
        }

        /// <summary>
        /// Anahtarlara karşılık gelen değerlerin koleksiyonunu döndürür (Values özelliği yerine).
        /// </summary>
        public ICollection Degerler
        {
            get
            {
                object[] sonuc = new object[_elemanSayisi];
                Array.Copy(_degerler, 0, sonuc, 0, _elemanSayisi);
                return sonuc;
            }
        }

        /// <summary>
        /// Varsayılan kurucu metot.
        /// </summary>
        public SiraliListe() : this(VarsayilanKapasite)
        {
        }

        /// <summary>
        /// Belirtilen kapasiteyle başlatan kurucu metot.
        /// </summary>
        /// <param name="baslangicKapasitesi">Başlangıç kapasitesi</param>
        public SiraliListe(int baslangicKapasitesi)
        {
            if (baslangicKapasitesi < 0)
                throw new ArgumentOutOfRangeException(nameof(baslangicKapasitesi), "Kapasite negatif olamaz.");

            _anahtarlar = new object[baslangicKapasitesi];
            _degerler = new object[baslangicKapasitesi];
            _elemanSayisi = 0;
        }

        /// <summary>
        /// Belirtilen anahtar için hash kodunu üreten metot.
        /// </summary>
        /// <param name="anahtar">Hash üretilecek anahtar nesnesi</param>
        /// <returns>Üretilen tamsayı hash değeri</returns>
        public int HashUret(object anahtar)
        {
            if (anahtar == null)
                throw new ArgumentNullException(nameof(anahtar), "Anahtar null olamaz.");

            return anahtar.GetHashCode();
        }

        /// <summary>
        /// Anahtarı sıralı konuma yerleştirerek anahtar-değer çiftini ekler (Add metodu yerine).
        /// </summary>
        /// <param name="anahtar">Sıralanabilir (IComparable) anahtar</param>
        /// <param name="deger">İlişkili değer</param>
        public void Ekle(object anahtar, object deger)
        {
            if (anahtar == null)
                throw new ArgumentNullException(nameof(anahtar), "Anahtar null olamaz.");

            int indeks = IkiliArama(anahtar);

            // Eğer indeks >= 0 ise anahtar zaten mevcuttur
            if (indeks >= 0)
                throw new ArgumentException($"'{anahtar}' anahtarı sıralı listede zaten mevcut.");

            // İkili arama negatif dönerse bitwise complement (~indeks) eklenecek yeri verir
            int eklenecekYer = ~indeks;

            KapasiteGerekiyorsaArtir(_elemanSayisi + 1);

            // Elemanları sağa kaydır
            for (int i = _elemanSayisi; i > eklenecekYer; i--)
            {
                _anahtarlar[i] = _anahtarlar[i - 1];
                _degerler[i] = _degerler[i - 1];
            }

            _anahtarlar[eklenecekYer] = anahtar;
            _degerler[eklenecekYer] = deger;
            _elemanSayisi++;
        }

        /// <summary>
        /// Belirtilen indeksteki elemanı listeden kaldırır (RemoveAt metodu yerine - Overloaded).
        /// </summary>
        /// <param name="indeks">Kaldırılacak elemanın indeksi</param>
        public void Sil(int indeks)
        {
            if (indeks < 0 || indeks >= _elemanSayisi)
                throw new ArgumentOutOfRangeException(nameof(indeks), "İndeks liste sınırları dışında.");

            for (int i = indeks; i < _elemanSayisi - 1; i++)
            {
                _anahtarlar[i] = _anahtarlar[i + 1];
                _degerler[i] = _degerler[i + 1];
            }

            _anahtarlar[_elemanSayisi - 1] = null!;
            _degerler[_elemanSayisi - 1] = null!;
            _elemanSayisi--;
        }

        /// <summary>
        /// Belirtilen anahtara sahip elemanı listeden kaldırır (Remove metodu yerine - Overloaded).
        /// </summary>
        /// <param name="anahtar">Silinecek elemanın anahtarı</param>
        /// <returns>Eleman bulunup silindiyse true, yoksa false</returns>
        public bool Sil(object anahtar)
        {
            if (anahtar == null)
                return false;

            int indeks = IkiliArama(anahtar);
            if (indeks >= 0)
            {
                Sil(indeks);
                return true;
            }
            return false;
        }

        /// <summary>
        /// Listedeki tüm elemanları temizler (Clear metodu yerine).
        /// </summary>
        public void Temizle()
        {
            Array.Clear(_anahtarlar, 0, _elemanSayisi);
            Array.Clear(_degerler, 0, _elemanSayisi);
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

                int indeks = IkiliArama(anahtar);
                if (indeks >= 0)
                    return _degerler[indeks];

                throw new KeyNotFoundException($"'{anahtar}' anahtarı sıralı listede bulunamadı.");
            }
            set
            {
                if (anahtar == null)
                    throw new ArgumentNullException(nameof(anahtar));

                int indeks = IkiliArama(anahtar);
                if (indeks >= 0)
                {
                    _degerler[indeks] = value;
                }
                else
                {
                    Ekle(anahtar, value);
                }
            }
        }

        /// <summary>
        /// Sıralı liste üzerinde foreach ile DictionaryEntry olarak gezilmeyi sağlayan Nümeratör.
        /// </summary>
        public IEnumerator GetEnumerator()
        {
            return new SiraliListeNumerateur(this);
        }

        /// <summary>
        /// Anahtarlar üzerinde ikili arama (Binary Search) yapar.
        /// </summary>
        private int IkiliArama(object anahtar)
        {
            int sol = 0;
            int sag = _elemanSayisi - 1;

            while (sol <= sag)
            {
                int orta = sol + (sag - sol) / 2;
                int karsilastirma = Karsilastir(_anahtarlar[orta], anahtar);

                if (karsilastirma == 0)
                    return orta; // Bulundu
                if (karsilastirma < 0)
                    sol = orta + 1;
                else
                    sag = orta - 1;
            }

            return ~sol; // Bulunamadı, eklenebileceği yerin complement'i
        }

        private int Karsilastir(object a, object b)
        {
            if (a is IComparable compA)
            {
                return compA.CompareTo(b);
            }
            throw new InvalidOperationException($"'{a.GetType().Name}' tipi IComparable arayüzünü uygulamıyor, sıralanamaz.");
        }

        private void KapasiteGerekiyorsaArtir(int gerekenKapasite)
        {
            if (gerekenKapasite > _anahtarlar.Length)
            {
                int yeniKapasite = _anahtarlar.Length == 0 ? VarsayilanKapasite : _anahtarlar.Length * 2;
                if (yeniKapasite < gerekenKapasite)
                    yeniKapasite = gerekenKapasite;

                object[] yeniAnahtarlar = new object[yeniKapasite];
                object[] yeniDegerler = new object[yeniKapasite];

                Array.Copy(_anahtarlar, 0, yeniAnahtarlar, 0, _elemanSayisi);
                Array.Copy(_degerler, 0, yeniDegerler, 0, _elemanSayisi);

                _anahtarlar = yeniAnahtarlar;
                _degerler = yeniDegerler;
            }
        }

        /// <summary>
        /// SiraliListe için özel Nümeratör sınıfı.
        /// </summary>
        private class SiraliListeNumerateur : IEnumerator
        {
            private readonly SiraliListe _liste;
            private int _indeks;

            public SiraliListeNumerateur(SiraliListe liste)
            {
                _liste = liste;
                _indeks = -1;
            }

            public object Current
            {
                get
                {
                    if (_indeks < 0 || _indeks >= _liste._elemanSayisi)
                        throw new InvalidOperationException("Nümeratör sınırların dışında.");

                    return new DictionaryEntry(_liste._anahtarlar[_indeks], _liste._degerler[_indeks]);
                }
            }

            public bool MoveNext()
            {
                if (_indeks < _liste._elemanSayisi - 1)
                {
                    _indeks++;
                    return true;
                }
                return false;
            }

            public void Reset()
            {
                _indeks = -1;
            }
        }
    }
}
