using Api_QuickMetrics_R.Controllers;
using Api_QuickMetrics_R.Recursos;
using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Api_QuickMetrics_R.Entidades
{
    [ApiController]
    [Route("ValidateController")]
    public class ValidateController : Controller
    {
        // GET: ValidateController

        private readonly SendEmail_ApiREST_Oauth2 _gmailService;

        public ValidateController(SendEmail_ApiREST_Oauth2 emailService)
        {
            _gmailService = emailService;
        }

        [HttpGet]
        [Route("TEST")]
        public dynamic TEST()
        {

            List<Ent_Parametros> lista = new List<Ent_Parametros>();

            lista.Add(new Ent_Parametros("emailFrom","adrianjbellidop@gmail.com"));
            lista.Add(new Ent_Parametros("emailTo","adrianjbellidop1@gmail.com"));
            lista.Add(new Ent_Parametros("email_CC","adrianjbellidop2@gmail.com"));
            lista.Add(new Ent_Parametros("email_CCI","adrianjbellidop3@gmail.com"));
            lista.Add(new Ent_Parametros("asunto","ASUNTO"));
            lista.Add(new Ent_Parametros("variables", "variables"));
            lista.Add(new Ent_Parametros("archivo_1", ""));
            lista.Add(new Ent_Parametros("archivo_2", ""));
            lista.Add(new Ent_Parametros("archivo_3", ""));
            lista.Add(new Ent_Parametros("mensaje", "prueba"));
            lista.Add(new Ent_Parametros("user_disparo", "Soporte"));

            Ent_Parametros_Coneccion coneccion = new Ent_Parametros_Coneccion();

            coneccion.id = 1000;
            coneccion.cone_DB = "QM_Etraders_PRE";
            coneccion.NombreCuenta = "";
            coneccion.Contacto = "";
            coneccion.CorreoContacto = "";
            coneccion.TokenCuenta = "";
            coneccion.id_usuario = "SoporteSistemas";
            coneccion.cone_passw = "";
            coneccion.cone_user = "desarrollador";
            coneccion.cone_passw = "desarrollo2025";
            coneccion.cone_Server= "152.231.77.146,56550";

            Ent_Parametros_Full parametros_full = new Ent_Parametros_Full();

            parametros_full.Ent_Param = lista;
            parametros_full.Ent_Cone = coneccion;

            //SendEmail_ApiREST_Oauth2 sendemail_controller = new SendEmail_ApiREST_Oauth2();

            //sendemail_controller.Save_LogEmails(parametros_full);

            //var result = _gmailService.SendEmail("adrianjbellidop@gmail.com", "", "ASUNTO", "BODY PRUEBA","","","", parametros_full);


            return "PRUEBA TEST API";
        }

    }
}
