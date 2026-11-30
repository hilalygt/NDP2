using System;
using System.Collections;

namespace Proje1
{
    /// <summary>
    /// Non-generik DiziListe sınıfı (System.Collections.ArrayList benzeri).
    /// Dinamik olarak büyüyen object dizisi tabanlı veri yapısıdır.
    /// </summary>
    public class DiziListe : IEnumerable
    {
        private object[] _elemanlar;
        private int _elemanSayisi;
        private const int VarsayilanKapasite = 4;

        /// <summary>
        /// Listedeki toplam eleman sayısını döndürür (Count özelliği yerine).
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
            get { return _elemanlar.Length; }
        }

        /// <summary>
        /// Varsayılan kurucu metot (Varsayılan kapasite: 4).
        /// </summary>
        public DiziListe() : this(VarsayilanKapasite)
        {
        }

        /// <summary>
        /// Belirtilen başlangıç kapasitesiyle listeyi başlatan kurucu metot.
        /// </summary>
        /// <param name="baslangicKapasitesi">Başlangıç dizi boyutu</param>
        public DiziListe(int baslangicKapasitesi)
        {
            if (baslangicKapasitesi < 0)
                throw new ArgumentOutOfRangeException(nameof(baslangicKapasitesi), "Kapasite negatif olamaz.");

            _elemanlar = new object[baslangicKapasitesi];
            _elemanSayisi = 0;
        }

        /// <summary>
        /// Listenin sonuna yeni bir eleman ekler (Add metodu yerine).
        /// </summary>
        /// <param name="deger">Eklenecek eleman</param>
        public void SonaEkle(object deger)
        {
            KapasiteGerekiyorsaArtir(_elemanSayisi + 1);
            _elemanlar[_elemanSayisi] = deger;
            _elemanSayisi++;
        }

        /// <summary>
        /// Belirtilen indekse yeni bir eleman ekler (Insert metodu yerine).
        /// </summary>
        /// <param name="indeks">Eklenecek indeks konumu</param>
        /// <param name="deger">Eklenecek eleman</param>
        public void ArayaEkle(int indeks, object deger)
        {
            if (indeks < 0 || indeks > _elemanSayisi)
                throw new ArgumentOutOfRangeException(nameof(indeks), "Geçersiz indeks konumu.");

            KapasiteGerekiyorsaArtir(_elemanSayisi + 1);

            // Elemanları sağa doğru bir basamak kaydır
            for (int i = _elemanSayisi; i > indeks; i--)
            {
                _elemanlar[i] = _elemanlar[i - 1];
            }

            _elemanlar[indeks] = deger;
            _elemanSayisi++;
        }

        /// <summary>
        /// Belirtilen indeksteki elemanı listeden kaldırır (RemoveAt metodu yerine).
        /// </summary>
        /// <param name="indeks">Silinecek elemanın indeksi</param>
        public void Sil(int indeks)
        {
            if (indeks < 0 || indeks >= _elemanSayisi)
                throw new ArgumentOutOfRangeException(nameof(indeks), "İndeks liste sınırları dışında.");

            // Elemanları sola doğru kaydır
            for (int i = indeks; i < _elemanSayisi - 1; i++)
            {
                _elemanlar[i] = _elemanlar[i + 1];
            }

            _elemanlar[_elemanSayisi - 1] = null!;
            _elemanSayisi--;
        }

        /// <summary>
        /// Belirtilen değere sahip ilk elemanı listeden kaldırır (Remove metodu yerine).
        /// </summary>
        /// <param name="deger">Silinmek istenen eleman</param>
        /// <returns>Eleman bulunup silindiyse true, bulunamadıysa false</returns>
        public bool Sil(object deger)
        {
            int indeks = Bul(deger);
            if (indeks >= 0)
            {
                Sil(indeks);
                return true;
            }
            return false;
        }

        /// <summary>
        /// Belirtilen elemanın listede olup olmadığını kontrol eder (Contains metodu yerine).
        /// </summary>
        /// <param name="deger">Aranan değer</param>
        /// <returns>Eleman varsa true, yoksa false</returns>
        public bool VarMi(object deger)
        {
            return Bul(deger) != -1;
        }

        /// <summary>
        /// Belirtilen elemanın listedeki ilk indeksini döndürür (IndexOf metodu yerine).
        /// </summary>
        /// <param name="deger">Aranan değer</param>
        /// <returns>Bulunursa indeks numarası, bulunamazsa -1</returns>
        public int Bul(object deger)
        {
            for (int i = 0; i < _elemanSayisi; i++)
            {
                if (Equals(_elemanlar[i], deger))
                    return i;
            }
            return -1;
        }

        /// <summary>
        /// Listedeki tüm elemanları temizler (Clear metodu yerine).
        /// </summary>
        public void Temizle()
        {
            for (int i = 0; i < _elemanSayisi; i++)
            {
                _elemanlar[i] = null!;
            }
            _elemanSayisi = 0;
        }

        /// <summary>
        /// Listedeki elemanları artan sırada sıralar (Sort metodu yerine).
        /// IComparable arayüzünü kullanan QuickSort / Hızlı Sıralama algoritması uygulanmıştır.
        /// </summary>
        public void Sirala()
        {
            if (_elemanSayisi > 1)
            {
                HizliSirala(0, _elemanSayisi - 1);
            }
        }

        private void HizliSirala(int sol, int sag)
        {
            if (sol < sag)
            {
                int pivotIndeksi = Bolumle(sol, sag);
                HizliSirala(sol, pivotIndeksi - 1);
                HizliSirala(pivotIndeksi + 1, sag);
            }
        }

        private int Bolumle(int sol, int sag)
        {
            object pivot = _elemanlar[sag];
            int i = sol - 1;

            for (int j = sol; j < sag; j++)
            {
                if (Karsilastir(_elemanlar[j], pivot) <= 0)
                {
                    i++;
                    Degistir(i, j);
                }
            }

            Degistir(i + 1, sag);
            return i + 1;
        }

        private int Karsilastir(object a, object b)
        {
            if (a == null && b == null) return 0;
            if (a == null) return -1;
            if (b == null) return 1;

            if (a is IComparable compA)
            {
                return compA.CompareTo(b);
            }

            throw new InvalidOperationException($"'{a.GetType().Name}' tipi IComparable arayüzünü uygulamıyor, sıralanamaz.");
        }

        private void Degistir(int i, int j)
        {
            object gecici = _elemanlar[i];
            _elemanlar[i] = _elemanlar[j];
            _elemanlar[j] = gecici;
        }

        /// <summary>
        /// Listedeki elemanların sırasını tersine çevirir (Reverse metodu yerine).
        /// </summary>
        public void TerCevir()
        {
            int sol = 0;
            int sag = _elemanSayisi - 1;
            while (sol < sag)
            {
                Degistir(sol, sag);
                sol++;
                sag--;
            }
        }

        /// <summary>
        /// Belirtilen indeksteki elemana erişim ve atama sağlar (Endeksleyici / Indexer).
        /// </summary>
        /// <param name="indeks">Erişilmek istenen indeks</param>
        public object this[int indeks]
        {
            get
            {
                if (indeks < 0 || indeks >= _elemanSayisi)
                    throw new ArgumentOutOfRangeException(nameof(indeks), "İndeks liste sınırları dışında.");
                return _elemanlar[indeks];
            }
            set
            {
                if (indeks < 0 || indeks >= _elemanSayisi)
                    throw new ArgumentOutOfRangeException(nameof(indeks), "İndeks liste sınırları dışında.");
                _elemanlar[indeks] = value;
            }
        }

        /// <summary>
        /// Liste üzerinde foreach döngüsü ile gezilebilmeyi sağlayan Nümeratör (IEnumerator).
        /// </summary>
        public IEnumerator GetEnumerator()
        {
            return new DiziListeNumerateur(this);
        }

        private void KapasiteGerekiyorsaArtir(int gerekenKapasite)
        {
            if (gerekenKapasite > _elemanlar.Length)
            {
                int yeniKapasite = _elemanlar.Length == 0 ? VarsayilanKapasite : _elemanlar.Length * 2;
                if (yeniKapasite < gerekenKapasite)
                {
                    yeniKapasite = gerekenKapasite;
                }

                object[] yeniDizi = new object[yeniKapasite];
                for (int i = 0; i < _elemanSayisi; i++)
                {
                    yeniDizi[i] = _elemanlar[i];
                }
                _elemanlar = yeniDizi;
            }
        }

        /// <summary>
        /// DiziListe için özel Nümeratör (IEnumerator) sınıfı.
        /// </summary>
        private class DiziListeNumerateur : IEnumerator
        {
            private readonly DiziListe _liste;
            private int _indeks;

            public DiziListeNumerateur(DiziListe liste)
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
                    return _liste._elemanlar[_indeks];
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
