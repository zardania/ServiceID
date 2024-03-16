using System;
using System.Net.Mail;
using System.Net;
using MySql.Data.MySqlClient;


namespace ServiceID_email
{
    internal class Program
    {
        static void Main(string[] args)
        {
            MySqlConnection connection = new MySqlConnection("server=localhost;database=serviceid;uid=root;pwd=\"\";");
            connection.Open();
            MySqlCommand command = new MySqlCommand("SELECT email, link FROM emails;", connection);
            MySqlDataReader reader = command.ExecuteReader();
            while (reader.Read())
            {
                string email = reader.GetString("email");
                string link = reader.GetString("link");
                HttpWebRequest request = (HttpWebRequest)WebRequest.Create(link);
                try
                {
                    HttpWebResponse response = (HttpWebResponse)WebRequest.Create(link).GetResponse();
                }
                catch (WebException ex)
                {
                    string from = "danzardan@gmail.com";
                    string password = "trwa udft celk rimo";

                    MailMessage message = new MailMessage(from, email);
                    message.Subject = "Ваш ID освободился!";
                    message.Body = $"Ваш ID Осовободился: {link}";
                    SmtpClient client = new SmtpClient("smtp.gmail.com");
                    client.Port = 587;
                    client.Credentials = new NetworkCredential(from, password);
                    client.EnableSsl = true;
                    client.Send(message);
                    message.Dispose();
                }
            }
            connection.Close();
        }
    }
}
