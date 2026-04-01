using Microsoft.Win32;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _08_Methods
{
    internal class Program
    {
        static void Main(string[] args)
        {

            #region void Metodlar

            //dene2();
            //void dene2()
            //{
            //    Console.WriteLine("döndürmeyen metot");
            //}

            #endregion

            #region Geriye değer döndürmeyen string parametreli  metotlar

            //banayaz("merhaba");

            //void banayaz(string kelime)
            //{
            //    Console.WriteLine(kelime);
            //}

            //musteriler("Hasan", "Bilgin");


            //void musteriler(string name, string surName)
            //{
            //    Console.WriteLine("Müşteri: "+name + " " + surName);
            //}



            #endregion

            #region Geriye değer döndürmeyen string parametreli  metotlar
            //sum(10, 5);


            //void sum(int firstNumber, int secondNumber)
            //{
            //    Console.WriteLine(firstNumber + secondNumber);
            //}

            #endregion

            #region Geriye değer döndüren metotlar

            //Console.WriteLine(customerCard());
            //string customerCard()
            //{
            //    return "hasan" + " " + "bilgin";
            //}

            #endregion

            #region Geriye değer döndüren parametreli metotlar

            //Console.WriteLine(revizeName("hasan","bilgin"));
            //string revizeName(string name,string surName)
            //{
            //    return name.ToUpper() + " " + surName.ToUpper();
            //}

            #endregion

            #region Geriye değer döndüren int parametreli metot

            //Console.WriteLine(toplasana(10, 50));

            //int  toplasana(int sayi1,int sayi2)
            //{
            //    int sonuc = 0;
            //    sonuc = sayi1 + sayi2;
            //    return sonuc;
            //}

            #endregion

            #region 3 not ver geçti kaldı yazsın

            //string gectimmi(int ilkNot,int ikinciNot,int ucuncuNot)
            //{
            //    double result = (ilkNot+ikinciNot+ucuncuNot)/ 3;
            //   if (result >= 50)
            //    {
            //        return "gecti";
            //    }
            //    return "kaldı";
            //}
            //Console.WriteLine(gectimmi(50, 12, 60));
            //Console.WriteLine(gectimmi(50, 92, 60));
            //Console.WriteLine(gectimmi(50, 0, 0));
            #endregion


            Console.ReadLine();

        }


    }


}
