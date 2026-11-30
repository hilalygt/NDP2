using System;
using System.Collections;
using System.Collections.Generic;

namespace Proje6
{
    /// <summary>
    /// Generik Liste sınıfı (System.Collections.Generic.List&lt;T&gt; yerine).
    /// Tip güvenli (Type-safe), dinamik büyüyen generic dizi tabanlı veri yapısıdır.
    /// </summary>
    /// <typeparam name="T">Listenin tutacağı eleman türü</typeparam>
    public class Liste<T> : IEnumerable<T>
    {
        private T[] _elemanlar;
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
        /// Listenin mevcut toplam dizi kapasitesini döndürür.
        /// </summary>
        public int Kapasite
        {
            get { return _elemanlar.Length; }
        }

        /// <summary>
        /// Varsayılan kurucu metot (Varsayılan kapasite: 4).
        /// </summary>
        public Liste() : this(VarsayilanKapasite)
        {
        }

        /// <summary>
        /// Belirtilen başlangıç kapasitesiyle listeyi başlatan kurucu metot.
        /// </summary>
        /// <param name="baslangicKapasitesi">Başlangıç kapasitesi</param>
        public Liste(int baslangicKapasitesi)
        {
            if (baslangicKapasitesi < 0)
                throw new ArgumentOutOfRangeException(nameof(baslangicKapasitesi), "Kapasite negatif olamaz.");

            _elemanlar = new T[baslangicKapasitesi];
            _elemanSayisi = 0;
        }

        /// <summary>
        /// Listenin sonuna yeni bir eleman ekler (Add metodu yerine - Overloaded).
        /// </summary>
        /// <param name="deger">Eklenecek eleman</param>
        public void Ekle(T deger)
        {
            KapasiteGerekiyorsaArtir(_elemanSayisi + 1);
            _elemanlar[_elemanSayisi] = deger;
            _elemanSayisi++;
        }

        /// <summary>
        /// Belirtilen indekse yeni bir eleman ekler (Insert metodu yerine - Overloaded).
        /// </summary>
        /// <param name="indeks">Eklenecek sıfır tabanlı indeks</param>
        /// <param name="deger">Eklenecek eleman</param>
        public void Ekle(int indeks, T deger)
        {
            if (indeks < 0 || indeks > _elemanSayisi)
                throw new ArgumentOutOfRangeException(nameof(indeks), "İndeks liste sınırları dışında.");

            KapasiteGerekiyorsaArtir(_elemanSayisi + 1);

            for (int i = _elemanSayisi; i > indeks; i--)
            {
                _elemanlar[i] = _elemanlar[i - 1];
            }

            _elemanlar[indeks] = deger;
            _elemanSayisi++;
        }

        /// <summary>
        /// Belirtilen indeksteki elemanı listeden kaldırır (RemoveAt metodu yerine - Overloaded).
        /// </summary>
        /// <param name="indeks">Silinecek elemanın indeksi</param>
        public void Sil(int indeks)
        {
            if (indeks < 0 || indeks >= _elemanSayisi)
                throw new ArgumentOutOfRangeException(nameof(indeks), "İndeks liste sınırları dışında.");

            for (int i = indeks; i < _elemanSayisi - 1; i++)
            {
                _elemanlar[i] = _elemanlar[i + 1];
            }

            _elemanlar[_elemanSayisi - 1] = default!;
            _elemanSayisi--;
        }

        /// <summary>
        /// Belirtilen değere sahip ilk elemanı listeden kaldırır (Remove metodu yerine - Overloaded).
        /// </summary>
        /// <param name="deger">Silinecek eleman</param>
        /// <returns>Eleman bulunup silindiyse true, bulunamadıysa false</returns>
        public bool Sil(T deger)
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
        /// <param name="deger">Aranan eleman</param>
        /// <returns>Varsa true, yoksa false</returns>
        public bool VarMi(T deger)
        {
            return Bul(deger) != -1;
        }

        /// <summary>
        /// Belirtilen elemanın listedeki ilk indeks numarasını döndürür (IndexOf metodu yerine).
        /// </summary>
        /// <param name="deger">Aranan eleman</param>
        /// <returns>Bulunursa indeks, bulunamazsa -1</returns>
        public int Bul(T deger)
        {
            EqualityComparer<T> karsilastirici = EqualityComparer<T>.Default;
            for (int i = 0; i < _elemanSayisi; i++)
            {
                if (karsilastirici.Equals(_elemanlar[i], deger))
                    return i;
            }
            return -1;
        }

        /// <summary>
        /// Listedeki tüm elemanları temizler (Clear metodu yerine).
        /// </summary>
        public void Temizle()
        {
            Array.Clear(_elemanlar, 0, _elemanSayisi);
            _elemanSayisi = 0;
        }

        /// <summary>
        /// Listedeki elemanları QuickSort algoritması ile artan sırada sıralar (Sort metodu yerine).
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
            T pivot = _elemanlar[sag];
            int i = sol - 1;
            Comparer<T> karsilastirici = Comparer<T>.Default;

            for (int j = sol; j < sag; j++)
            {
                if (karsilastirici.Compare(_elemanlar[j], pivot) <= 0)
                {
                    i++;
                    Degistir(i, j);
                }
            }

            Degistir(i + 1, sag);
            return i + 1;
        }

        private void Degistir(int i, int j)
        {
            T gecici = _elemanlar[i];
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
        /// Belirtilen indeksteki elemana doğrudan erişim ve atama sağlar (Endeksleyici / Indexer).
        /// </summary>
        /// <param name="indeks">Erişilecek indeks</param>
        public T this[int indeks]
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
        /// Generik foreach dolaşımını sağlayan Nümeratör (IEnumerator&lt;T&gt;).
        /// </summary>
        public IEnumerator<T> GetEnumerator()
        {
            return new ListeNumerateur(this);
        }

        /// <summary>
        /// Non-generik foreach dolaşımını sağlayan Nümeratör (IEnumerator).
        /// </summary>
        IEnumerator IEnumerable.GetEnumerator()
        {
            return GetEnumerator();
        }

        private void KapasiteGerekiyorsaArtir(int gerekenKapasite)
        {
            if (gerekenKapasite > _elemanlar.Length)
            {
                int yeniKapasite = _elemanlar.Length == 0 ? VarsayilanKapasite : _elemanlar.Length * 2;
                if (yeniKapasite < gerekenKapasite)
                    yeniKapasite = gerekenKapasite;

                T[] yeniDizi = new T[yeniKapasite];
                Array.Copy(_elemanlar, 0, yeniDizi, 0, _elemanSayisi);
                _elemanlar = yeniDizi;
            }
        }

        /// <summary>
        /// Liste&lt;T&gt; için özel Generik Nümeratör sınıfı.
        /// </summary>
        private class ListeNumerateur : IEnumerator<T>
        {
            private readonly Liste<T> _liste;
            private int _indeks;

            public ListeNumerateur(Liste<T> liste)
            {
                _liste = liste;
                _indeks = -1;
            }

            public T Current
            {
                get
                {
                    if (_indeks < 0 || _indeks >= _liste._elemanSayisi)
                        throw new InvalidOperationException("Nümeratör sınırların dışında.");
                    return _liste._elemanlar[_indeks];
                }
            }

            object IEnumerator.Current => Current!;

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

            public void Dispose()
            {
                // Ekstra kaynak temizliği gerekirse uygulanır
            }
        }
    }
}
