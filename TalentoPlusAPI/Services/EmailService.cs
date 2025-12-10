using MailKit.Net.Smtp;
using MailKit.Security;
using Microsoft.Extensions.Options;
using MimeKit;
using System; // Added for Exception
using System.Threading.Tasks;
using TalentoPlusAPI.Models; // Added this using statement

namespace TalentoPlusAPI.Services
{
    public class EmailService
    {
        private readonly SmtpSettings _smtp;

        public EmailService(IOptions<SmtpSettings> smtpOptions)
        {
            _smtp = smtpOptions.Value;
        }

        public async Task EnviarCorreoBienvenida(string toEmail, string nombre)
        {
            try
            {
                var email = new MimeMessage();
                email.From.Add(new MailboxAddress(_smtp.FromName, _smtp.FromEmail));
                email.To.Add(MailboxAddress.Parse(toEmail));
                email.Subject = "Bienvenido a TalentoPlus";
                email.Body = new TextPart(MimeKit.Text.TextFormat.Plain) // Corrected here
                {
                    Text = $"Hola {nombre}, tu registro fue exitoso. Ya puedes iniciar sesión en la plataforma."
                };

                using var smtp = new SmtpClient();
                
                // Conexión segura
                await smtp.ConnectAsync(_smtp.Server, _smtp.Port, SecureSocketOptions.StartTls);
                
                // Quitamos espacios de la App Password automáticamente
                var password = _smtp.Pass.Replace(" ", "");
                await smtp.AuthenticateAsync(_smtp.User, password);

                await smtp.SendAsync(email);
                await smtp.DisconnectAsync(true);
            }
            catch (Exception ex)
            {
                // Aquí podrías loguear el error
                throw new Exception("Error enviando correo: " + ex.Message);
            }
        }
    }
}
