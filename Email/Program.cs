using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Mail;
using System.Text;
using System.Threading.Tasks;

namespace Email
{
    internal class Program
    {
        public void SendLinkedInEmail(string toEmail)
        {
            string linkedinUrl = "https://www.linkedin.com/in/nourhan-khaled-27143914b/";

            MailMessage mail = new MailMessage();
            mail.From = new MailAddress("norhan.khaled1818@gmail.com");     
            mail.To.Add(toEmail);
            mail.Subject = "Let's Connect on LinkedIn";
            mail.IsBodyHtml = true;

            // Email Body (HTML)
            mail.Body = @"
                <h3>Hello,</h3>

                <p>I hope you're doing well.</p>

                <p>
                    I would be glad to stay connected with you on LinkedIn.<br/>
                    Please feel free to follow my profile using the button below:
                </p>

                <a href='https://www.linkedin.com/in/nourhan-khaled-27143914b/' 
                   style='padding:12px 25px;background:#0077B5;color:white;
                          border-radius:6px;text-decoration:none;font-weight:bold;'>
                   Follow My LinkedIn Profile
                </a>

                <p style='margin-top:20px;'>
                    Thank you!<br/>
                    Best regards
                </p>
            ";

            // SMTP 
            SmtpClient smtp = new SmtpClient("smtp.gmail.com", 587);
            smtp.Credentials = new NetworkCredential("norhan.khaled1818@gmail.com", "kjjj ehag lmny plhi");
            smtp.EnableSsl = true;

            smtp.Send(mail);
        }

        static void Main(string[] args)
        {
            Console.WriteLine("Sending email...");
            new Program().SendLinkedInEmail("norhan.khaled202027@gmail.com");  
            Console.WriteLine("Email sent!");
        }
    }
}
