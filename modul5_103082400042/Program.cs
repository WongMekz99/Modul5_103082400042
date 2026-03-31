using System;
using System.Collections.Generic;

namespace modul5_103082400042
{
    public class SimpleDataBase<T>
    {
        // 6.B: Properti List untuk data dan waktu input
        private List<T> storedData; 
        private List<DateTime> inputDates; 

        // 6.C.i: Konstruktor untuk inisialisasi list
        public SimpleDataBase()
        {
            this.storedData = new List<T>(); 
            this.inputDates = new List<DateTime>(); 
        }

        // 6.C.ii: Method untuk tambah data dan waktu saat ini
        public void AddNewData(T data)
        {
            this.storedData.Add(data);
            this.inputDates.Add(DateTime.Now); // Mencatat waktu input 
        }

        // 6.C.iii: Method untuk cetak semua data
        public void PrintAllData()
        {
            for (int i = 0; i < storedData.Count; i++)
            {
                Console.WriteLine($"Data {i + 1} berisi: {storedData[i]}, yang disimpan pada waktu UTC: {inputDates[i]}");
            }
        }
    }

    class Program
    {
        static void Main(string[] args)
        {
            // 6.D: Instansiasi dengan tipe float (karena NIM akhiran 2)
            SimpleDataBase<float> db = new SimpleDataBase<float>(); 
            
            // Tambahkan 3 data (digit NIM: 10, 30, 82)
            db.AddNewData(10.0f); 
            db.AddNewData(30.0f); 
            db.AddNewData(82.0f); 

            db.PrintAllData();
        }
    }
}