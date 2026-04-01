using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _10_databaseCrud
{
    internal class Program
    {
        static void Main(string[] args)
        {

            SqlConnection connection = new SqlConnection(Constants.connection);
            Console.WriteLine("Müenü sipariş işlem paneli");
            Console.WriteLine();

            #region Kategori ekleme işlemi
            // Console.Write("Eklemek istediğiniz Kategori Adı: ");
            // string categoryName = Console.ReadLine();


            // connection.Open();  
            // SqlCommand command = new SqlCommand("insert into TblCategory (CategoryName) values (@p1)", connection);
            // command.Parameters.AddWithValue("@p1", categoryName);
            //int result = command.ExecuteNonQuery();
            // connection.Close();

            // if (result > 0)
            // {
            //     Console.WriteLine("Ekleme başarılı");
            // }
            // else
            // {
            //     Console.WriteLine("Ekleme başarısız");
            // }
            #endregion

            #region Ürün ekleme işlemi
            //Console.Write("Ürün adı: ");
            //string productName = Console.ReadLine();
            //Console.Write("Ürün Fiyatı: ");
            //double productPrice = double.Parse(Console.ReadLine());
            //bool productStatus = true;
            //connection.Open();
            //SqlCommand command = new SqlCommand("insert into TblProduct (ProductName,ProductPrice,ProductStatus) values (@p1,@p2,@p3)", connection);
            //command.Parameters.AddWithValue("@p1", productName);
            //command.Parameters.AddWithValue("@p2", productPrice);
            //command.Parameters.AddWithValue("@p3", productStatus);
            //int result = command.ExecuteNonQuery();
            //connection.Close();
            //if (result == 1)
            //{
            //    Console.WriteLine("Ekleme Başarılı");
            //}
            //else
            //{
            //    Console.WriteLine("Ekleme Başarısız");
            //}
            #endregion

            #region Ürün listeleme işlemi

            connection.Open();
            SqlCommand command = new SqlCommand("select *from TblProduct", connection);
            connection.Close();
            SqlDataAdapter adapter = new SqlDataAdapter(command);
            DataTable dataTable = new DataTable();
            adapter.Fill(dataTable);
            foreach (DataRow row in dataTable.Rows)
            {
                foreach (var item in row.ItemArray)
                {
                    Console.Write(item.ToString() + " ");
                }
                Console.WriteLine();
            }
            #endregion

            #region Ürün Silme İşlemi

            //Console.Write("Silmek istediğiniz Ürün no giriniz: ");
            //string productId = Console.ReadLine();
            //connection.Open();
            //SqlCommand command2 = new SqlCommand("delete from TblProduct where ProductId = @p1", connection);
            //command2.Parameters.AddWithValue("@p1", productId);
            //int result = command2.ExecuteNonQuery();
            //connection.Close();
            //if (result == 1)
            //{ Console.WriteLine("Silme İşlemi Başarılı"); }
            //else { Console.WriteLine("Silme İşlemi Başarısız"); }

            #endregion

            #region Ürün günceleme işlemi

            //Console.Write("Güncellemek istediğiniz kayıdın Ürün No giriniz: ");
            //int productId = int.Parse(Console.ReadLine());
            //Console.Write("Güncellemek istediğiniz kayıdın Ürün Adı giriniz:  ");
            //string productName = Console.ReadLine();
            //Console.Write("Güncellemek istediğiniz kayıdın Ürün Fiyatını giriniz: ");
            //double productPrice = double.Parse(Console.ReadLine());


            //connection.Open();
            //SqlCommand sqlCommand = new SqlCommand("update TblProduct set ProductName = @p1,ProductPrice = @p2 where ProductId=@p3", connection);
            //sqlCommand.Parameters.AddWithValue("@p1", productName);
            //sqlCommand.Parameters.AddWithValue("@p2", productPrice);
            //sqlCommand.Parameters.AddWithValue("@p3", productId);
            //int result = sqlCommand.ExecuteNonQuery();
            //if (result == 1) { Console.WriteLine("Güncelleme Başarılı"); }
            //else { Console.WriteLine("Güncelleme Başarısız"); }
            //connection.Close();





            #endregion





            Console.ReadLine();
        }
    }
}
