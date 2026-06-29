using System;
using System.Configuration;
using System.IO;
using System.Net;
using System.Net.Mail;
using LibraryManagementSystem.Interfaces;

namespace LibraryManagementSystem.Services
{
    public class EmailService : IEmailService
    {
        public void SendEmail(string toEmail, string subject, string body)
        {
            string host = ConfigurationManager.AppSettings["SmtpHost"];
            string portStr = ConfigurationManager.AppSettings["SmtpPort"];
            string username = ConfigurationManager.AppSettings["SmtpUsername"];
            string password = ConfigurationManager.AppSettings["SmtpPassword"];
            string enableSslStr = ConfigurationManager.AppSettings["SmtpEnableSsl"];
            string from = ConfigurationManager.AppSettings["MailFrom"] ?? "library@example.com";

            if (LooksLikePlaceholder(host) || LooksLikePlaceholder(username) || LooksLikePlaceholder(password) || LooksLikePlaceholder(from))
            {
                Console.ForegroundColor = ConsoleColor.Yellow;
                Console.WriteLine("\n[Email System] SMTP is not configured for real delivery.");
                Console.WriteLine("Please update App.config with a real SMTP host, username, password, and sender email.");
                Console.WriteLine("For Gmail use an App Password instead of your normal password.");
                Console.ResetColor();
                return;
            }

            try
            {
                int port = 587;
                if (!int.TryParse(portStr, out port)) port = 587;

                bool enableSsl = true;
                if (!bool.TryParse(enableSslStr, out enableSsl)) enableSsl = true;

                using (var mail = new MailMessage())
                {
                    mail.From = new MailAddress(from);
                    mail.To.Add(toEmail);
                    mail.Subject = subject;
                    mail.Body = body;
                    mail.IsBodyHtml = false;

                    using (var smtp = new SmtpClient(host, port))
                    {
                        smtp.Credentials = new NetworkCredential(username, password);
                        smtp.EnableSsl = enableSsl;
                        smtp.Send(mail);
                    }
                }

                Console.ForegroundColor = ConsoleColor.Green;
                Console.WriteLine("\n[Email System] Email sent successfully to " + toEmail + " (Real SMTP).");
                Console.ResetColor();
            }
            catch (Exception ex)
            {
                Console.ForegroundColor = ConsoleColor.Yellow;
                Console.WriteLine("\n[Email System Warning] Failed to send real email via SMTP.");
                Console.WriteLine("Error: " + ex.Message);
                Console.WriteLine("Check your SMTP settings in App.config and verify the account allows SMTP access.");
                Console.ResetColor();
            }
        }

        private bool LooksLikePlaceholder(string value)
        {
            if (string.IsNullOrWhiteSpace(value))
            {
                return true;
            }

            return value.Equals("your-email@gmail.com", StringComparison.OrdinalIgnoreCase) ||
                   value.Equals("your-app-password", StringComparison.OrdinalIgnoreCase) ||
                   value.Equals("library@example.com", StringComparison.OrdinalIgnoreCase);
        }

        private void SimulateEmail(string toEmail, string subject, string body)
        {
            string logPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "simulated_emails.log");

            string logEntry = "========================================================================\n" +
                              "Timestamp: " + DateTime.Now + "\n" +
                              "To: " + toEmail + "\n" +
                              "Subject: " + subject + "\n" +
                              "------------------------------------------------------------------------\n" +
                              body + "\n" +
                              "========================================================================\n\n";

            try
            {
                File.AppendAllText(logPath, logEntry);
                
                Console.ForegroundColor = ConsoleColor.Cyan;
                Console.WriteLine("\n[Email System - Simulated]");
                Console.WriteLine("---------------------------------------------");
                Console.WriteLine("To      : " + toEmail);
                Console.WriteLine("Subject : " + subject);
                Console.WriteLine("---------------------------------------------");
                Console.WriteLine("Check 'simulated_emails.log' for details.");
                Console.ResetColor();
            }
            catch (Exception ex)
            {
                Console.WriteLine("\n[Email System - Error] Failed to write simulated email log: " + ex.Message);
                Console.WriteLine("\nSimulated email details:\nTo: " + toEmail + "\nSubject: " + subject + "\nBody: " + body);
            }
        }
    }
}
