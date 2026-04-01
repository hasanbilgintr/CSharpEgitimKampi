using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _06_Arrays
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region Temel Dizi Örnekleri

            //string[] colors = new string[4];
            //colors[0] = "Kırmızı";
            //colors[2] = "Beyaz";
            //colors[3] = "Mavi";
            //Console.WriteLine(colors[2]);
            ////hata vericektir çünkü dizi 4 elemanlı biz 5.elemanı istedik
            ////Console.WriteLine(colors[5]);
            ////1.dexli olan eleman tanımlı olmadığı halde hata değil boşlu verdi int olsaydı 0 vericekti.
            //Console.WriteLine(colors[1]);

            //int[] number = new int[10];
            //number[0] = 50;
            //number[1] = 505;
            //number[2] = 500;
            ////0 vericektir tanımlanmadığı halde
            //Console.WriteLine(number[5]);


            //string[] cities = { "Prag", "Roma", "Atina", "Ankara", "Bursa" };
            //Console.WriteLine(cities[2]);





            #endregion

            #region dizideki tüm elemanları listeleme

            //string[] colors = { "Sarı", "Kırmızı", "Beyaz", "Mavi", "Yeşil", "Turuncu" };
            //for (int i = 0; i< colors.Length; i++)
            //{
            //    Console.WriteLine(colors[i]);
            //}

            //int[] numbers = { 1, 2, 3, 4, 5, 6, 71, 8, 95, 10, 51 };

            //for (int i = 0; i < numbers.Length; i++)
            //{
            //    if (numbers[i] % 2 == 0)
            //    {
            //        Console.WriteLine(numbers[i]);
            //    }
            //}

            //char[] symbols = { 'a', 'c', 'h', '-', ' ', '5' };
            //for (int i = 0; i < symbols.Length; i++)
            //{
            //    Console.WriteLine(symbols[i]);
            //}

            //max değeri bulmak 
            //int[] myArray = { 50, 75, 62, 45, 80, 25, 12, 60 };
            //int maxnumber = myArray[0];

            //for (int i = 0; i < myArray.Length; i++)
            //{
            //    if (myArray[i] > maxnumber) 
            //    {
            //        maxnumber = myArray[i];
            //    }
            //}
            //Console.WriteLine(maxnumber);

            //int[] numbers = { 25, 6, 35, 64, 79, 64, 36, 85, 61, 45 };
            ////diziyi küçükten büyüğüe sıraladı
            //Array.Sort(numbers);
            //for (int i = 0; i < numbers.Length; i++)
            //{
            //    Console.Write(numbers[i]+"-");
            //}
            //Console.WriteLine();
            ////diziyi tersten sıralar
            //Array.Reverse(numbers);
            //for (int i = 0; i < numbers.Length; i++)
            //{
            //    Console.Write(numbers[i]+"-");
            //}




            #endregion

            #region Dizi metotları

            //veri kaçıncı indexte
            //string[] customers = { "ali", "mert", "merve" };
            //int kacinciIndex = Array.IndexOf(customers, "merve");
            //Console.WriteLine(kacinciIndex);

            //int[] numbers = { 42, 56, 58, 25, 36, 15, 59, 56, 94, 32 };
            ////\n bir alt satıra atıcaktır
            //Console.WriteLine("Dizinin en küçük elemanı: " + numbers.Min() + "\n" + "Dizinin en büyük değeri: " + numbers.Max());





            #endregion

            #region Kullanıcıdan değer almak

            //string[] deger = new string[5];
            //for (int i = 0; i < deger.Length; i++)
            //{
            //    Console.Write(i + ". elemanın değerini giriniz: ");
            //    deger[i] = Console.ReadLine();
            //}
            //for (int i = 0; i < deger.Length; i++) {

            //        Console.WriteLine(deger[i]);
            //}

            //int[] number = { 1, 2, 3, 4, 5, 6, 7 };
            //int sum = 0;
            //for (int i = 0; i < number.Length; i++)
            //{
            //    sum += number[i];
            //}
            //Console.WriteLine(sum);



            #endregion


            Console.Read();
        }
    }
}



