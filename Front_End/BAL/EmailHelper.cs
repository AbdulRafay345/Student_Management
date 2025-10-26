using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Net;
using System.Net.Mail;
using System.Windows.Forms;


namespace Front_End.BAL
{
    class EmailHelper
    {
        public static void SendEmail(string toEmail, string subject, string body)
        {
            MailMessage mail = new MailMessage();
            mail.From = new MailAddress("hafizmr.360@gmail.com"); 
            mail.To.Add(toEmail);
            mail.Subject = subject;
            mail.Body = body;

            SmtpClient smtp = new SmtpClient("smtp.gmail.com", 587);
            smtp.Credentials = new NetworkCredential("hafizmr.360@gmail.com", "avghvvrwlunqrbvs");
            smtp.EnableSsl = true;

            smtp.Send(mail);
        }

    }
}
