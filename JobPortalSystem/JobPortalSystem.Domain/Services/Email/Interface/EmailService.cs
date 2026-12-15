using JobPortalSystem.Domain.Helpers;
using MailKit.Security;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Options;
using MimeKit;
using MailKit;
using System;
using System.Collections.Generic;
using System.Text;
using SmtpClient = MailKit.Net.Smtp.SmtpClient;

namespace JobPortalSystem.Domain.Services.Email.Interface
{
    public class EmailService : IEmailService
    {
        private readonly MailSettings mailSettings;
        private readonly IConfiguration config;

        public EmailService(IOptions<MailSettings> _mailsettings, IConfiguration _config)
        {
            mailSettings = _mailsettings.Value;
            config = _config;
        }

        public async Task SendEmailAsync(MailRequest mailRequest)
        {
            try
            {
                var FromMail = config.GetSection("MailSettings")["FromMail"];
                var DisplayName = config.GetSection("MailSettings")["DisplayName"];

                var email = new MimeMessage();

                email.From.Add(new MailboxAddress(DisplayName, FromMail));

                email.To.Add(MailboxAddress.Parse(mailRequest.ToEmail));

                email.Subject = mailRequest.Subject;

                var builder = new BodyBuilder
                {
                    HtmlBody = mailRequest.Body
                };

                email.Body = builder.ToMessageBody();

                using var smtp = new SmtpClient();

                await smtp.ConnectAsync(
                    mailSettings.Host,
                    mailSettings.Port,
                    mailSettings.UseSSL
                );

                await smtp.AuthenticateAsync(
                    mailSettings.UserMail,
                    mailSettings.Password
                );

                await smtp.SendAsync(email);

                await smtp.DisconnectAsync(true);

                Console.WriteLine("Email sent successfully!");
            }
            catch (Exception ex)
            {
                Console.WriteLine("Email sending failed: " + ex.ToString());

                throw;
            }
        }
    }
}






//using JobPortalSystem.Domain.Helpers;
//using MailKit.Security;
//using Microsoft.Extensions.Configuration;
//using Microsoft.Extensions.Options;
//using MimeKit;
//using MailKit;
//using System;
//using System.Collections.Generic;
//using System.Text;
//using SmtpClient = MailKit.Net.Smtp.SmtpClient;

//namespace JobPortalSystem.Domain.Services.Email.Interface
//{
//    public class EmailService : IEmailService
//    {
//        private readonly MailSettings mailSettings;
//        private readonly IConfiguration config;

//        public EmailService(IOptions<MailSettings> _mailsettings, IConfiguration _config)
//        {
//            mailSettings = _mailsettings.Value;
//            config = _config;
//        }

//        public async Task SendEmailAsync(MailRequest mailRequest)
//        {
//            try
//            {
//                var FromMail = config.GetSection("MailSettings")["FromMail"];
//                var DisplayName = config.GetSection("MailSettings")["DisplayName"];

//                var email = new MimeMessage();

//                email.From.Add(new MailboxAddress(DisplayName, FromMail));
//                email.To.Add(MailboxAddress.Parse(mailRequest.ToEmail));
//                email.Subject = mailRequest.Subject;

//                var builder = new BodyBuilder
//                {
//                    HtmlBody = mailRequest.Body
//                };

//                email.Body = builder.ToMessageBody();

//                //using var smtp = new SmtpClient();
//                using var smtp = new SmtpClient(new ProtocolLogger(Console.OpenStandardOutput()));

//                await smtp.ConnectAsync(
//                    mailSettings.Host,
//                    mailSettings.Port,
//                    SecureSocketOptions.SslOnConnect
//                );

//                await smtp.AuthenticateAsync(
//                    mailSettings.UserMail,
//                    mailSettings.Password
//                );

//                await smtp.SendAsync(email);
//                await smtp.DisconnectAsync(true);

//                Console.WriteLine("Email sent successfully!");
//            }
//            catch (Exception ex)
//            {
//                Console.WriteLine("Email sending failed: " + ex.ToString());
//                throw;
//            }
//        }
//    }

//}
