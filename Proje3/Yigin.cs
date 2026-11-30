using System;
using System.Collections;

namespace Proje3
{
    /// <summary>
    /// Non-generik Yığın sınıfı (System.Collections.Stack benzeri).
    /// LIFO (Last In First Out / Son Giren İlk Çıkar) prensibiyle çalışan dinamik dizi tabanlı veri yapısıdır.
    /// </summary>
    public class Yigin : IEnumerable
    {
        private object[] _elemanlar;
        private int _elemanSayisi;
        private const int VarsayilanKapasite = 4;

        /// <summary>
        /// Yığındaki mevcut eleman sayısını döndürür (Count özelliği yerine).
        /// </summary>
        public int ElemanSayisi
        {
            get { return _elemanSayisi; }
        }

        /// <summary>
        /// Yığının mevcut toplam kapasitesini döndürür.
        /// </summary>
        public int Kapasite
        {
            get { return _elemanlar.Length; }
        }

        /// <summary>
        /// Varsayılan kurucu metot (Varsayılan kapasite: 4).
        /// </summary>
        public Yigin() : this(VarsayilanKapasite)
        {
        }

        /// <summary>
        /// Belirtilen başlangıç kapasitesiyle yığın oluşturan kurucu metot.
        /// </summary>
        /// <param name="baslangicKapasitesi">Yığın başlangıç boyutu</param>
        public Yigin(int baslangicKapasitesi)
        {
            if (baslangicKapasitesi < 0)
                throw new ArgumentOutOfRangeException(nameof(baslangicKapasitesi), "Kapasite negatif olamaz.");

            _elemanlar = new object[baslangicKapasitesi];
            _elemanSayisi = 0;
        }

        /// <summary>
        /// Yığının en üstüne yeni bir eleman ekler (Push metodu yerine).
        /// </summary>
        /// <param name="deger">Eklenecek eleman</param>
        public void Doldur(object deger)
        {
            if (_elemanSayisi == _elemanlar.Length)
            {
                int yeniKapasite = _elemanlar.Length == 0 ? VarsayilanKapasite : _elemanlar.Length * 2;
                object[] yeniDizi = new object[yeniKapasite];
                Array.Copy(_elemanlar, 0, yeniDizi, 0, _elemanSayisi);
                _elemanlar = yeniDizi;
            }

            _elemanlar[_elemanSayisi] = deger;
            _elemanSayisi++;
        }

        /// <summary>
        /// Yığının en üstündeki elemanı çıkarır ve döndürür (Pop metodu yerine).
        /// </summary>
        /// <returns>Yığından çıkarılan en üstteki eleman</returns>
        public object Cek()
        {
            if (_elemanSayisi == 0)
                throw new InvalidOperationException("Yığın boş, çıkarılacak eleman yok.");

            _elemanSayisi--;
            object cikarilan = _elemanlar[_elemanSayisi];
            _elemanlar[_elemanSayisi] = null!;
            return cikarilan;
        }

        /// <summary>
        /// Yığının en üstündeki elemanı çıkarmadan sadece okur (Peek metodu yerine).
        /// </summary>
        /// <returns>Yığının en üstündeki eleman</returns>
        public object Bak()
        {
            if (_elemanSayisi == 0)
                throw new InvalidOperationException("Yığın boş.");

            return _elemanlar[_elemanSayisi - 1];
        }

        /// <summary>
        /// Yığındaki tüm elemanları temizler (Clear metodu yerine).
        /// </summary>
        public void Temizle()
        {
            Array.Clear(_elemanlar, 0, _elemanSayisi);
            _elemanSayisi = 0;
        }

        /// <summary>
        /// Yığındaki elemanları en üstten en alta LIFO sırasıyla bir diziye aktarır (ToArray metodu yerine).
        /// </summary>
        /// <returns>Elemanların dizisi</returns>
        public object[] Diziye()
        {
            object[] sonucDizisi = new object[_elemanSayisi];
            for (int i = 0; i < _elemanSayisi; i++)
            {
                // En üstteki eleman dizinin 0. indeksine yerleştirilir
                sonucDizisi[i] = _elemanlar[_elemanSayisi - 1 - i];
            }
            return sonucDizisi;
        }

        /// <summary>
        /// Yığın üzerinde foreach döngüsü ile dolaşmayı sağlayan Nümeratör (IEnumerator).
        /// </summary>
        public IEnumerator GetEnumerator()
        {
            return new YiginNumerateur(this);
        }

        /// <summary>
        /// Yığın için özel Nümeratör (IEnumerator) sınıfı (LIFO sırasıyla gezinir).
        /// </summary>
        private class YiginNumerateur : IEnumerator
        {
            private readonly Yigin _yigin;
            private int _indeks;

            public YiginNumerateur(Yigin yigin)
            {
                _yigin = yigin;
                _indeks = _yigin._elemanSayisi;
            }

            public object Current
            {
                get
                {
                    if (_indeks < 0 || _indeks >= _yigin._elemanSayisi)
                        throw new InvalidOperationException("Nümeratör sınırların dışında.");
                    return _yigin._elemanlar[_indeks];
                }
            }

            public bool MoveNext()
            {
                if (_indeks > 0)
                {
                    _indeks--;
                    return true;
                }
                return false;
            }

            public void Reset()
            {
                _indeks = _yigin._elemanSayisi;
            }
        }
    }
}
