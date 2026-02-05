
using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.ComponentModel.Design;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Traderconsole
{
    internal class Program
    {

        public static string ConnectionString = "server=localhost;database=trader;user=root;password=";
        public static MySqlConnection Conn = new MySqlConnection(ConnectionString);

        public static void InsertData(string brand, string type, string color)
        {
            Conn.Open();

            string sql = "INSERT INTO `cars`(`Brand`, `Type`, `Color`,`RegTime`) VALUES (@brand,@type,@color,@regtime)";

            MySqlCommand cmd = new MySqlCommand(sql, Conn);

            cmd.Parameters.AddWithValue("@brand", brand);
            cmd.Parameters.AddWithValue("@type", type);
            cmd.Parameters.AddWithValue("@color", color);
            cmd.Parameters.AddWithValue("@regtime", DateTime.Now);

            cmd.ExecuteNonQuery();

            Conn.Close();

        }

        public static void ReadData()
        {
            Conn.Open();

            string sql = "SELECT * FROM cars";

            MySqlCommand cmd = new MySqlCommand(sql, Conn);

            MySqlDataReader dr = cmd.ExecuteReader();


            while (dr.Read())
            {
                Console.WriteLine($"" +
                    $"{dr.GetInt32(0)} " +
                    $"{dr.GetString(1)} " +
                    $"{dr.GetString(2)} " +
                    $"{dr.GetString(3)} " +
                    $"{dr.GetDateTime(5)}");
            }

            Conn.Close();
        }

        public static void DeleteUser(int id)
        {
            Conn.Open();

            string sql = "DELETE FROM cars WHERE Id = @id";

            MySqlCommand cmd = new MySqlCommand(sql, Conn);

            cmd.Parameters.AddWithValue("@id", id);

            cmd.ExecuteNonQuery();

            Conn.Close();
        }

        public static void UpdateUser(int id, string brand, string type, string color)
        {
            Conn.Open();

            string sql = "UPDATE `cars` SET `Brand`= @brand,`Type`=@type,`Color`= @color  WHERE `Id`= @id";

            MySqlCommand cmd = new MySqlCommand(sql, Conn);

            cmd.Parameters.AddWithValue("@brand", brand);
            cmd.Parameters.AddWithValue("@type", type);
            cmd.Parameters.AddWithValue("@color", color);
            cmd.Parameters.AddWithValue("@id", id);

            cmd.ExecuteNonQuery();

            Conn.Close();
        }
        static void Main(string[] args)
        {
            Console.WriteLine("Válasz menüpontot");
            Console.WriteLine("1. Lekérdezés");
            Console.WriteLine("2. Beszúrás");
            Console.WriteLine("3. Módosítás");
            Console.WriteLine("4. Törlés");
            byte menu;

            do
            {
                menu = byte.Parse(Console.ReadLine());

            } while (menu < 1 || menu > 4);


            switch (menu)
            {
                case 1:
                    {
                        ReadData();
                        break;
                    }
                case 2:
                    {
                        Console.Write("Kérem a márkáját:");
                        string brand = Console.ReadLine();
                        Console.Write("Kérem a tipusát:");
                        string type = Console.ReadLine();
                        Console.Write("Kérem a szinét:");
                        string color = Console.ReadLine();

                        InsertData(brand, type, color);
                        break;
                    }
                case 3:
                    {
                        Console.Write("Kérem az azonosítót:");
                        int id = int.Parse(Console.ReadLine());

                        Console.Write("Kérem az autó márkáját");
                        string brand = Console.ReadLine();
                        Console.Write("Kérem az autó tipusát");
                        string type = Console.ReadLine();
                        Console.Write("Kérem az sutó szinét");
                        string color = Console.ReadLine();

                        UpdateUser(id, brand, type, color);
                        break;
                    }

                case 4:
                    {
                        Console.Write("Kérem a törlendő kocsi Id-jét:");
                        int id = int.Parse(Console.ReadLine());
                        DeleteUser(id);
                        break;
                    }
            }



        }
    }
}

