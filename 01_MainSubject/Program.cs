using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;

namespace _01_MainSubject
//Temel Konular
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //bu proje  ana klasörün sağ tık add-new project -> console app (.net faremework) olarak açıldı

            //satırı komple silme ctrl +L dir, 2 satır seçilirse 2 satırda gider.
            //Tüm satırı kesmek ctrl + x tir.(satırda imleç yanıp sönse dahi keser)
            //seçili değişkeni tüm sayfada değiştirmek için değişkeni seçip açılan pencerede değiştirebiliriz
            //satırı yorkum yapmak için ctrl + k + c , yorumdan çıkarmak için ctrl +k + u
            //ctrl + d ilede aynı satırı çoğaltıp aşağı atıcaktır.
            //ctrl+k+d kod hizalanması sağlar

            //bir alan açarak belirtebiliriz
            #region Yazdırma_Komutları
            //consola ekranına yazı yazar
            //Console.Write("merhaba dünya");
            //line ifadesi alta atar yoksa o satırda durur
            //Console.WriteLine("alta atar");

            //\n ifadesi alt satıra atar line gerek bırakmaz
            //Console.WriteLine("***** Yemek Kategorileri *****\n\n" + "1-Çorbalar"+"\n"+"2-Ana Yemekler"+"\n"+"3-Salatalar"+"\n\n"+ "***** Yemek Kategorileri *****");
            #endregion

            #region String Değişkenler

            //string name;
            //name = "murat";
            //Console.WriteLine(name);

            //string customerName;
            //string customerSurname, customerEmail;
            //customerName = "Ali";
            //customerSurname = "Kaya";
            //customerEmail = "deneme@gmail.com";

            //Console.WriteLine("** Rezervasyon Kartı **");
            //Console.WriteLine("--------------------------");
            //Console.WriteLine("Müşteri: " + customerName + " " + customerSurname);
            //Console.WriteLine("Email: " + customerEmail);
            //Console.WriteLine("--------------------------");
            //customerName = "Berk";
            //customerSurname = "Kayacı";
            //customerEmail = "deneme2@gmail.com";

            //Console.WriteLine("Müşteri: " + customerName + " " + customerSurname);
            //Console.WriteLine("Email: " + customerEmail);

            #endregion

            #region Int Değişkenler

            //int hamburgerPrice = 300;
            //int cokePrice = 35;
            //int waterPrice = 10;
            //int friesPrice = 50;
            //Console.WriteLine("** Restoran Menü Fiyatı **");
            //Console.WriteLine();
            //Console.WriteLine("--hamburger Fiyatı: " + hamburgerPrice+" TL");
            //Console.WriteLine("--kola Fiyatı: " + cokePrice + " TL");
            //Console.WriteLine("--su Fiyatı: " + waterPrice + " TL");
            //Console.WriteLine("--kızartma Fiyatı: " + friesPrice + " TL");

            //int hamburgerCount = 5;
            //int cokeCount = 3;
            //int waterCount = 2;
            //int friesCount = 2;

            //int totalHamburgerPrice = hamburgerPrice * hamburgerCount;
            //int totalCokePrice = cokePrice * cokeCount;
            //int totalWaterPrice = waterPrice * waterCount;
            //int totalFriesPrice = friesPrice * friesCount;

            //Console.WriteLine("-----------------");

            //Console.WriteLine("hamburger tutarı: " + totalHamburgerPrice);
            //Console.WriteLine("kola tutarı: " + totalCokePrice);
            //Console.WriteLine("su tutarı: " + totalWaterPrice);
            //Console.WriteLine("kızartma tutarı: " + totalFriesPrice);
            //Console.WriteLine("**********");
            //Console.WriteLine("Toplam: " + (totalHamburgerPrice + totalCokePrice + totalWaterPrice + totalFriesPrice)+" TL");

            //Console.WriteLine();


            #endregion

            //consol ekranını kendi kapatamamasını sağlar
            Console.Read();

        }
    }
}

//yorum satırı
/* program satırı
 */


/*
 bomboş proje oluşturmak içinse Blank Solution ile açıldı
 
 */