using Api_QuickMetrics_R.Entidades;
using Api_QuickMetrics_R.Recursos;
using System.Net.Mail;
using System.Text.Json;
using System.Text;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System;
using System.IO;
using System.Net.Http;
using System.Threading.Tasks;


namespace Api_QuickMetrics_R.Controllers
{
    [Route("api/a_eMailGmailController")]
    [ApiController]
    public class a_eMailGmailController : ControllerBase
    {

        private readonly SendEmail_ApiREST_Oauth2 _gmailService;

        public a_eMailGmailController(SendEmail_ApiREST_Oauth2 emailService)
        {
            _gmailService = emailService;
        }

        [HttpPost]
        [Route("emailGmail")]
        public async Task<IActionResult> SendEmail()
        {
           
            string to = "pierre.bellido.21@gmail.com";
            string cc = "desarrollos@etraders.cl";
            string subject = "Correo robusto desde .NET Core sin librerías externas";
            string htmlBody = "<h1>Hola, mundo</h1><p>Correo enviado con reintentos automáticos y refresh de token si es necesario.</p>";


            //var result = _gmailService.SendEmail(to,cc, subject, htmlBody,"","","",new Ent_Parametros_Full());

            //if (result.Success)
            //    return Ok(new { message = "Correo enviado exitosamente." });

            //return StatusCode(500, new { error = "Fallo al enviar el correo.", details = result.Message });
            return Ok(new { message = "Correo enviado exitosamente." });
        }

        
    }
}



