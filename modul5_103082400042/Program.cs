using System;

namespace modul5_103082400042
{
    public class Penjumlahan
    {
        public void JumlahTigaAngka<T>(T angka1, T angka2, T angka3)
        {
            // 4.D: Gunakan dynamic untuk operasi matematika
            dynamic a = angka1;
            dynamic b = angka2;
            dynamic c = angka3;
            Console.WriteLine(a + b + c);
        }
    }

    class Program
    {
        static void Main(string[] args)
        {
            Penjumlahan hitung = new Penjumlahan();
            // 4.E & 4.i: Panggil dengan float karena NIM akhiran 2
            // Ambil 3 digit dari NIM: 10, 30, dan 82
            hitung.JumlahTigaAngka<float>(10.0f, 30.0f, 82.0f);
        }
    }
}