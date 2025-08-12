using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MimeKit;
using MailKit.Net.Smtp;
using MailKit.Security;

namespace BL_DLL.General
{
    public class Email
    {
        private readonly EmailSettings _emailSettings;
        private readonly clsEncryption _clsEncryption;

        private string SmtpServer = "";
        private int SmtpPort = 0;
        private string SmtpUser = "";
        private string SmtpPassword = "";

        public Email(EmailSettings emailSettings, clsEncryption clsEncryption)
        {
            _emailSettings = emailSettings;
            _clsEncryption = clsEncryption;

            SmtpServer = _emailSettings.SmtpServer ?? "";
            SmtpPort = _emailSettings.SmtpPort > 0 ? _emailSettings.SmtpPort : 0;
            SmtpUser = _emailSettings.SmtpUser ?? "";
            SmtpPassword = !string.IsNullOrWhiteSpace(_emailSettings.SmtpPassword) ? _clsEncryption.EncryptDecryptString(_emailSettings.SmtpPassword, "D") : "";
        }


        // Send plain email
        public bool SendEmail(string toEmail, string subject, string body, string fromEmail = null, bool isHtmlBody = false)
        {
            try
            {
                var message = new MimeMessage();
                message.From.Add(new MailboxAddress(fromEmail ?? SmtpUser, fromEmail ?? SmtpUser));
                message.To.Add(new MailboxAddress(toEmail, toEmail));
                message.Subject = subject;
                if (isHtmlBody)
                {
                    message.Body = new TextPart("html") { Text = body };
                }
                else 
                {
                    message.Body = new TextPart("plain") { Text = body };
                }


                using (var client = new SmtpClient())
                {
                    client.Connect(SmtpServer, SmtpPort, SecureSocketOptions.SslOnConnect);
                    client.Authenticate(SmtpUser, SmtpPassword);
                    client.Send(message);
                    client.Disconnect(true);
                }

                Console.WriteLine("Email sent successfully.");
                return true;
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error sending email: " + ex.Message);
                return false;
            }
        }


        // Send email with attachment
        public bool SendEmailWithAttachment(string toEmail, string subject, string body, string attachmentPath, string fromEmail = null)
        {
            try
            {
                if (!File.Exists(attachmentPath))
                    throw new FileNotFoundException("Attachment file not found.", attachmentPath);

                var message = new MimeMessage();
                message.From.Add(new MailboxAddress(fromEmail ?? SmtpUser, fromEmail ?? SmtpUser));
                message.To.Add(new MailboxAddress(toEmail, toEmail));
                message.Subject = subject;

                var builder = new BodyBuilder
                {
                    TextBody = body
                };

                builder.Attachments.Add(attachmentPath);
                message.Body = builder.ToMessageBody();

                using (var client = new SmtpClient())
                {
                    client.Connect(SmtpServer, SmtpPort, SecureSocketOptions.SslOnConnect);
                    client.Authenticate(SmtpUser, SmtpPassword);
                    client.Send(message);
                    client.Disconnect(true);
                }

                Console.WriteLine("Email with attachment sent successfully.");
                return true;
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error sending email with attachment: " + ex.Message);
                return false;
            }
        }


        //public class SendEmail()
        //{


            //    // Create an instance of Email
            //    Email emailSender = new Email(smtpServer, smtpPort, smtpUser, smtpPassword);

            //    // Test sending a plain email
            //    string toEmail = "muzzammilayoub@gmail.com"; // Replace with the recipient's email
            //    string subject = "Test Email from sanaullah.co";
            //    string body = "This is a test email sent using MailKit from a C# app.";

            //    bool success = emailSender.SendEmail(toEmail, subject, body);

            //    Console.WriteLine(success? "Email sent!" : "Failed to send email.");
            //}

        public class EmailSettings
        {
            public string SmtpServer { get; set; }
            public int SmtpPort { get; set; }
            public string SmtpUser { get; set; }
            public string SmtpPassword { get; set; }
        }
    }
}