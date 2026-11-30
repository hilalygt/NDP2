using System;
using System.Collections;

namespace Proje2
{
    /// <summary>
    /// Non-generik Kuyruk sınıfı (System.Collections.Queue benzeri).
    /// FIFO (First In First Out / İlk Giren İlk Çıkar) prensibiyle çalışan dairesel dizi tabanlı veri yapısıdır.
    /// </summary>
    public class Kuyruk : IEnumerable
    {
        private object[] _elemanlar;
        private int _bas;
        private int _son;
        private int _elemanSayisi;
        private const int VarsayilanKapasite = 4;

        /// <summary>
        /// Kuyruktaki mevcut eleman sayısını döndürür (Count özelliği yerine).
        /// </summary>
        public int ElemanSayisi
        {
            get { return _elemanSayisi; }
        }

        /// <summary>
        /// Kuyruğun mevcut toplam kapasitesini döndürür.
        /// </summary>
        public int Kapasite
        {
            get { return _elemanlar.Length; }
        }

        /// <summary>
        /// Varsayılan kurucu metot (Varsayılan kapasite: 4).
        /// </summary>
        public Kuyruk() : this(VarsayilanKapasite)
        {
        }

        /// <summary>
        /// Belirtilen başlangıç kapasitesiyle kuyruk oluşturan kurucu metot.
        /// </summary>
        /// <param name="baslangicKapasitesi">Kuyruk başlangıç boyutu</param>
        public Kuyruk(int baslangicKapasitesi)
        {
            if (baslangicKapasitesi < 0)
                throw new ArgumentOutOfRangeException(nameof(baslangicKapasitesi), "Kapasite negatif olamaz.");

            _elemanlar = new object[baslangicKapasitesi];
            _bas = 0;
            _son = 0;
            _elemanSayisi = 0;
        }

        /// <summary>
        /// Kuyruğun sonuna yeni bir eleman ekler (Enqueue metodu yerine).
        /// </summary>
        /// <param name="deger">Eklenecek eleman</param>
        public void KuyrugaGir(object deger)
        {
            if (_elemanSayisi == _elemanlar.Length)
            {
                int yeniKapasite = _elemanlar.Length == 0 ? VarsayilanKapasite : _elemanlar.Length * 2;
                KapasiteAyarla(yeniKapasite);
            }

            _elemanlar[_son] = deger;
            _son = (_son + 1) % _elemanlar.Length;
            _elemanSayisi++;
        }

        /// <summary>
        /// Kuyruğun başındaki elemanı çıkarır ve döndürür (Dequeue metodu yerine).
        /// </summary>
        /// <returns>Kuyruktan çıkarılan eleman</returns>
        public object KuyruktanCik()
        {
            if (_elemanSayisi == 0)
                throw new InvalidOperationException("Kuyrukta çıkarılacak eleman yok (Kuyruk boş).");

            object cikarilan = _elemanlar[_bas];
            _elemanlar[_bas] = null!;
            _bas = (_bas + 1) % _elemanlar.Length;
            _elemanSayisi--;
            return cikarilan;
        }

        /// <summary>
        /// Kuyruğun başındaki elemanı çıkarmadan sadece okur (Peek metodu yerine).
        /// </summary>
        /// <returns>Kuyruğun başındaki eleman</returns>
        public object Bak()
        {
            if (_elemanSayisi == 0)
                throw new InvalidOperationException("Kuyrukta eleman yok (Kuyruk boş).");

            return _elemanlar[_bas];
        }

        /// <summary>
        /// Kuyruktaki tüm elemanları temizler (Clear metodu yerine).
        /// </summary>
        public void Temizle()
        {
            if (_bas < _son)
            {
                Array.Clear(_elemanlar, _bas, _elemanSayisi);
            }
            else if (_elemanSayisi > 0)
            {
                Array.Clear(_elemanlar, _bas, _elemanlar.Length - _bas);
                Array.Clear(_elemanlar, 0, _son);
            }

            _bas = 0;
            _son = 0;
            _elemanSayisi = 0;
        }

        /// <summary>
        /// Kuyruktaki elemanları FIFO sırasına göre yeni bir diziye aktarır (ToArray metodu yerine).
        /// </summary>
        /// <returns>Elemanların dizisi</returns>
        public object[] Diziye()
        {
            object[] sonucDizisi = new object[_elemanSayisi];
            for (int i = 0; i < _elemanSayisi; i++)
            {
                sonucDizisi[i] = _elemanlar[(_bas + i) % _elemanlar.Length];
            }
            return sonucDizisi;
        }

        /// <summary>
        /// Kuyruk üzerinde foreach döngüsü ile dolaşmayı sağlayan Nümeratör.
        /// </summary>
        public IEnumerator GetEnumerator()
        {
            return new KuyrukNumerateur(this);
        }

        private void KapasiteAyarla(int yeniKapasite)
        {
            object[] yeniDizi = new object[yeniKapasite];
            if (_elemanSayisi > 0)
            {
                if (_bas < _son)
                {
                    Array.Copy(_elemanlar, _bas, yeniDizi, 0, _elemanSayisi);
                }
                else
                {
                    Array.Copy(_elemanlar, _bas, yeniDizi, 0, _elemanlar.Length - _bas);
                    Array.Copy(_elemanlar, 0, yeniDizi, _elemanlar.Length - _bas, _son);
                }
            }

            _elemanlar = yeniDizi;
            _bas = 0;
            _son = _elemanSayisi;
        }

        /// <summary>
        /// Kuyruk için özel Nümeratör (IEnumerator) sınıfı.
        /// </summary>
        private class KuyrukNumerateur : IEnumerator
        {
            private readonly Kuyruk _kuyruk;
            private int _indeks;
            private object _suankiEleman;

            public KuyrukNumerateur(Kuyruk kuyruk)
            {
                _kuyruk = kuyruk;
                _indeks = -1;
                _suankiEleman = null!;
            }

            public object Current
            {
                get
                {
                    if (_indeks < 0 || _indeks >= _kuyruk._elemanSayisi)
                        throw new InvalidOperationException("Nümeratör sınırların dışında.");
                    return _suankiEleman;
                }
            }

            public bool MoveNext()
            {
                if (_indeks < _kuyruk._elemanSayisi - 1)
                {
                    _indeks++;
                    int gercekIndeks = (_kuyruk._bas + _indeks) % _kuyruk._elemanlar.Length;
                    _suankiEleman = _kuyruk._elemanlar[gercekIndeks];
                    return true;
                }
                _indeks = _kuyruk._elemanSayisi;
                _suankiEleman = null!;
                return false;
            }

            public void Reset()
            {
                _indeks = -1;
                _suankiEleman = null!;
            }
        }
    }
}
