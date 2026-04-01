using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _04_Loops
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region   For döngüsü

            //for (int i = 1; i <= 5; i++)
            //{
            //    Console.WriteLine(i+" eğitim");
            //}

            //for (int i = 3; i < 50; i+=3)
            //{
            //    Console.WriteLine(i);
            //}

            //Console.Write("ne kadar yazdıralım: ");
            //int sayi = int.Parse (Console.ReadLine());

            //for (int i = 1; i <= sayi; i++)
            //{
            //    Console.WriteLine(i);
            //}

            #endregion

            #region For döngüsü ile karar yapıları

            //for (int i = 1; i <= 100; i++)
            //{
            //    if (i % 5 == 0)
            //    {
            //        Console.WriteLine(i);
            //    }
            //}



            //int totalvalue = 0;
            //for (int i = 1; i <= 10; i++)
            //{
            //    totalvalue += i;
            //}
            //Console.WriteLine(totalvalue);

            //1den 20e kadar olan çift sayıların toplamı
            //int totalValue = 0;
            //for (int i = 1; i <= 20; i++)
            //{
            //    if (i % 2 == 0)
            //    {
            //        totalValue += i;
            //        Console.WriteLine(i);
            //    }
            //                }
            //Console.WriteLine("-----------------");
            //Console.WriteLine(totalValue);

            //int say = 0;
            //for (int i = 1; i < 50; i++)
            //{
            //    if (i % 7 == 0)
            //    {
            //        say++;
            //    }
            //}
            //Console.WriteLine(say);

            #endregion

            #region While Döngüsü
            //int i = 1;
            //while (i <=10)
            //{
            //    Console.WriteLine(i);
            //    i++;
            //}

            //int i = 1;
            //while (i <= 10)
            //{
            //    if (i % 3 == 0)
            //    {
            //        Console.WriteLine(i);
            //    }
            //    i++;
            //}

            //int i = 1;
            //int sum = 0;
            //while (i <=10) 
            //{

            //    sum += i;
            //    i++;
            //}
            //Console.WriteLine(sum);




            #endregion

            #region  örnek soru

            //Console.Write("3 basamaklı sayı giriniz: ");
            //int sayi =int.Parse (Console.ReadLine());
            //int birler = sayi % 10;
            //int onlar = (sayi / 10) % 10;
            //int yuzler = sayi / 100;

            //Console.WriteLine($"{yuzler} - {onlar} - {birler}");
            ////aynı
            //Console.WriteLine(yuzler+" - "+onlar+" - "+birler);
            //Console.WriteLine(birler + onlar + yuzler);
            #endregion



            Console.Read();
        }
    }
}
