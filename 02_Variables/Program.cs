using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _02_Variables
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region Double Değişkenler

            ////double number;
            //////ondalık ifade nkta ile yazılır virgül çıkar
            ////number = 4.85;
            ////Console.WriteLine(number);

            //Console.WriteLine("** Fiyat Listesi **");
            //Console.WriteLine();
            //double applePrice, orangePrice, strawberryPrice;

            //applePrice = 14.85;
            //orangePrice = 9.55;
            //strawberryPrice = 17.85;

            //Console.WriteLine("-- Elma Birim Fiyatı: " + applePrice+ " TL");
            //Console.WriteLine("-- Portakal Birim Fiyatı: " + orangePrice + " TL");
            //Console.WriteLine("-- Çilek Birim Fiyatı: " + strawberryPrice + " TL ");

            //double appleGram, orangeGram, strawberryGram;

            //appleGram = 1.256;
            //orangeGram = 9.558;
            //strawberryGram = 0.850;
            //Console.WriteLine("Alınan Ürün Elma: " + " - Birim Fiyatı: " + applePrice + " TL" + " - Gramaj: " + appleGram + " GR " + " - Toplam tutar: " + (applePrice * appleGram));
            //Console.WriteLine("Alınan Ürün Portakal: " + " - Birim Fiyatı: " + orangeGram + " TL" + " - Gramaj: " + orangeGram + " GR " + " - Toplam tutar: " + (orangePrice * orangeGram));
            //Console.WriteLine("Alınan Ürün Çilek: " + " - Birim Fiyatı: " + strawberryPrice + " TL" + " - Gramaj: " + strawberryGram + " GR " + " - Toplam tutar: " + (strawberryPrice * strawberryGram));

            #endregion

            #region Char Değişkenler

            //ABCDEF
            //DEF....
            //TOPLANTI SAAT 20:00'DE
            //"" YERİNE ' KULLANILIR
            //char symbol;
            //symbol = 'a';
            //Console.WriteLine(symbol);

            #endregion

            #region Klavyeden veri girişleri

            //Console.WriteLine("** CSharp Hava Yolları Yolcu Bilgisi **\n");
            //string passengerName, passengerSurname, passengerCtiy, passengerAge;
            ////ctrl+f arama çıkan sol üsttte tırnak yazıp replace alanına (değiştirilmesi gerekn kelime yazılırsa en başa yazılan iafede raplace ifade olucaktır) ctrl+h ilede gelinebilir
            //Console.Write("Yolcu Adı: ");
            //passengerName = Console.ReadLine();
            //Console.Write("Yolcu Soyadı: ");
            //passengerSurname = Console.ReadLine();
            //Console.Write("Yolcu İli: ");
            //passengerCtiy = Console.ReadLine();
            //Console.Write("Yolcu Yaşı: ");
            //passengerAge = Console.ReadLine();
            //Console.WriteLine("Yolcu Bilgisi: " + passengerName + " " + passengerSurname + " " + passengerCtiy + " " + passengerAge);


            #endregion

            #region klavyeden tam sayı girişleri

            //int shoesPrice, computerPrice, chairPrice, tvPrice;
            //shoesPrice = 1000;
            //computerPrice = 20000;
            //chairPrice = 5000;
            //chairPrice = 5000;
            //tvPrice = 12000;

            //int shoesCount, computerCount, chairCount, tvCount;
            //Console.Write("Ayakkabı sayısını giriniz: ");
            ////Dönüşüm yapıldı
            //shoesCount = int.Parse(Console.ReadLine());

            //Console.Write("Bilgisayar sayısını giriniz: ");
            //computerCount = int.Parse(Console.ReadLine());

            //Console.Write("Koltuk sayısını giriniz: ");
            //chairCount = int.Parse(Console.ReadLine());

            //Console.Write("Tv sayısını giriniz: ");
            //tvCount = int.Parse(Console.ReadLine());

            //int totalPrice = (shoesCount * shoesPrice) + (computerCount * computerPrice) + (chairPrice * chairCount) + (tvPrice * tvCount);
            //Console.WriteLine("toplam fiyat: " + totalPrice + " TL");

            #endregion

            #region klavyeden ondalıklı sayı girme

            //double exam1, exam2, exam3,result;
            //Console.Write("1.sınav notu gir: ");
            //exam1 = double.Parse(Console.ReadLine());

            //Console.Write("2.sınav notu gir: ");
            //exam2 = double.Parse(Console.ReadLine());

            //Console.Write("3.sınav notu gir: ");
            //exam3 = double.Parse(Console.ReadLine());

            //result = (exam1 + exam2 + exam3) / 3;
            //Console.WriteLine();
            //Console.WriteLine("sınav ortalaması: " + result);




            #endregion

            #region klavyeden karakter girişi

            char gender;
            Console.WriteLine("cinsiyetinizi giriniz: ");
            gender = char.Parse(Console.ReadLine());
            Console.WriteLine("cinsiyetiniz: " + gender);

            #endregion


            Console.Read();
        }
    }
}

//Console App (.net farework) olarak açıldı 
//1 klasörde 2 proje varsa çalışılması istenen proje üstten startın hemen solunda o proje seçilmesi gerekir
//ctrl+k+d kod hizalanması sağlar
