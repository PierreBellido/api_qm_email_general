using Api_QuickMetrics_R.Entidades;
using System.Net.Mail;
using System.Text.Json;
using System.Text;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System;
using System.IO;
using System.Net.Http;
using System.Threading.Tasks;
using Api_QuickMetrics_R.Controllers;
using Microsoft.AspNetCore.Http.HttpResults;
using Api_QuickMetrics_eMail.Entidades;




namespace Api_QuickMetrics_R.Recursos
{
    public class SendEmail_ApiREST_Oauth2
    {
        private string _clientId = string.Empty;
        private string _clientSecret = string.Empty;
        private string _redirectUri = string.Empty;
        private string _accessToken = string.Empty;
        private string _refreshToken = string.Empty;
        private DateTime _tokenExpiry;
        private HttpClient _httpClient;

        //public string GmailApiServicePro(IHttpClientFactory clientFactory)
        //{
        //    _httpClient = clientFactory.CreateClient();
        //    LoadCredentials();
        //    LoadToken();
        //    return string.Empty;
        //}

        public SendEmail_ApiREST_Oauth2(IHttpClientFactory clientFactory)
        {
            _httpClient = clientFactory.CreateClient();
            LoadToken(); // Cargamos token y credenciales al iniciar el servicio
        }



        /// <summary>
        /// Lee el archivo credentials.json y carga client_id, client_secret y redirect_uri
        /// </summary>
        private void LoadCredentials()
        {
            var credentialsJson = File.ReadAllText("credentials.json");
            var credentials = JsonSerializer.Deserialize<JsonElement>(credentialsJson);

            _clientId = credentials.GetProperty("web").GetProperty("client_id").GetString();
            _clientSecret = credentials.GetProperty("web").GetProperty("client_secret").GetString();
            _redirectUri = credentials.GetProperty("web").GetProperty("redirect_uris")[0].GetString();
        }

        /// <summary>
        /// Carga el token desde token.json si existe. No inicia autorización.
        /// </summary>
        private void LoadToken()
        {
            LoadCredentials();

            if (File.Exists("token.json"))
            {
                try
                {
                    var tokenJson = File.ReadAllText("token.json");
                    var token = JsonSerializer.Deserialize<JsonElement>(tokenJson);

                    _accessToken = token.GetProperty("access_token").GetString();
                    _refreshToken = token.GetProperty("refresh_token").GetString();
                    _tokenExpiry = DateTime.Now.AddSeconds(token.GetProperty("expires_in").GetInt32() - 60);
                }
                catch (Exception ex)
                {
                    Authorize().Wait();
                }


            }
            else
            {
                //Console.WriteLine("No existe token.json, iniciando autorización...");
                Authorize().Wait();
            }
        }

        /// <summary>
        /// Inicia el flujo de autorización para obtener access_token y refresh_token
        /// </summary>
        private async Task Authorize()
        {

            // URL para pedir autorización al usuario
            //var authUrl = $"https://accounts.google.com/o/oauth2/v2/auth?client_id={_clientId}&redirect_uri={_redirectUri}&response_type=code&scope=https://www.googleapis.com/auth/gmail.send&access_type=offline&prompt=consent";

            //Console.WriteLine("Por favor abre esta URL en tu navegador:");
            //Console.WriteLine(authUrl);

            //Console.WriteLine("Pega aquí el código de autorización:");
            //var authCode = "4/0Ab_5qlkOfW-W24OwwkLPA_A-kT0_EPvXw1GEZ44NjvpsyVhRWBDU0W13WYNl_GpRcC99rA";//Console.ReadLine();

            var config = new ConfigurationBuilder().SetBasePath(Directory.GetCurrentDirectory()).AddJsonFile("appsettings.json");
            IConfigurationRoot configuration = config.Build();

            var authCode = configuration.GetConnectionString("auth_code");//Console.ReadLine();

            // Intercambia código de autorización por tokens
            var requestData = new StringContent(
                $"code={authCode}&client_id={_clientId}&client_secret={_clientSecret}&redirect_uri={_redirectUri}&grant_type=authorization_code",
                Encoding.UTF8,
                "application/x-www-form-urlencoded"
            );

            var response = await _httpClient.PostAsync("https://oauth2.googleapis.com/token", requestData);
            var responseString = await response.Content.ReadAsStringAsync();

            var token = JsonSerializer.Deserialize<JsonElement>(responseString);

            _accessToken = token.GetProperty("access_token").GetString();
            _refreshToken = token.GetProperty("refresh_token").GetString();
            _tokenExpiry = DateTime.Now.AddSeconds(token.GetProperty("expires_in").GetInt32() - 60);

            // Guarda token en archivo para futuros usos
            File.WriteAllText("token.json", responseString);
        }


        /// <summary>
        /// Refresca el token de acceso utilizando el refresh_token
        /// </summary>
        private void RefreshToken(Ent_Parametros_Full param_full)
        {
            var requestData = new StringContent(
                $"client_id={_clientId}&client_secret={_clientSecret}&refresh_token={_refreshToken}&grant_type=refresh_token",
                Encoding.UTF8,
                "application/x-www-form-urlencoded"
            );

            var response = _httpClient.PostAsync("https://oauth2.googleapis.com/token", requestData).Result;
            var responseString = response.Content.ReadAsStringAsync().Result;

            if (!response.IsSuccessStatusCode)
                throw new Exception($"Error al refrescar token: {responseString}");

            var token = JsonSerializer.Deserialize<JsonElement>(responseString);

            _accessToken = token.GetProperty("access_token").GetString();
            _tokenExpiry = DateTime.Now.AddSeconds(token.GetProperty("expires_in").GetInt32() - 60);

            // Guardamos el nuevo token en token.json
            var updatedToken = new
            {
                access_token = _accessToken,
                refresh_token = _refreshToken,
                expires_in = (int)(_tokenExpiry - DateTime.Now).TotalSeconds
            };

            File.WriteAllText("token.json", JsonSerializer.Serialize(updatedToken));
            Save_LogEmailsToken(_clientId, _accessToken, _refreshToken, updatedToken.expires_in.ToString(), param_full);
        }

        /// <summary>
        /// Método público que puedes llamar desde tu API para enviar un correo
        /// </summary>
        public (bool Success, string Message) SendEmail(string to, string cc, string cc_oculta, string subject, string htmlBody, List<(string, string, byte[])> attachments, Ent_Parametros_Full param_full)
        {
            string email_From = "info@etraders.cl";

            try
            {

                // Si el token ha expirado, lo refrescamos
                if (string.IsNullOrEmpty(_accessToken) || DateTime.Now >= _tokenExpiry)
                    RefreshToken(param_full); // Versión sincrónica


                //List<(string, string, byte[])> attachments = ProcesarArchivos(archivo_1, archivo_2, archivo_3);

                var rawMessage = CreateRawEmail(to, cc, cc_oculta, subject, htmlBody, attachments);

                // Intentamos enviar el correo
                var result = SendEmailRequest(rawMessage); // Versión sincrónica

                // Si el token está vencido o inválido, lo refrescamos y reenviamos
                if (!result.success && result.statusCode == System.Net.HttpStatusCode.Unauthorized)
                {
                    RefreshToken(param_full); // Versión sincrónica
                    result = SendEmailRequest(rawMessage);
                }

                string mensaje_error = result.success ? "" : result.response;


                Ent_response_email response = JsonSerializer.Deserialize<Ent_response_email>(result.response);
                var etiquetasComoCadena = string.Join(",", response.labelIds);


                Save_LogEmails(email_From, to, cc, "", subject, "", "", "", mensaje_error, response.id, response.threadId, etiquetasComoCadena, param_full);
                return (result.success, result.response);
            }
            catch (Exception ex)
            {
                Save_LogEmails(email_From, to, cc, "", subject, "", "", "", ex.Message, "", "", "", param_full);
                return (false, ex.Message);
            }
        }


        private void Save_LogEmails(string EmailFrom, string EmailTo, string Email_CC, string Email_CCI, string Asunto, string Archivo_1, string Archivo_2, string Archivo_3,
            string mensaje, string email_Id, string email_threadId, string email_labellds, Ent_Parametros_Full param_full)
        {

            string variables = "";

            foreach (Ent_Parametros param in param_full.Ent_Param)
            {
                variables += param.Nombre + ":" + param.Valor + ",";
            }

            variables = "{" + variables + "}";


            List<Ent_Parametros> parametros = new List<Ent_Parametros>
            {
                new Ent_Parametros("EmailFrom", EmailFrom),
                new Ent_Parametros("EmailTo", EmailTo),
                new Ent_Parametros("Email_CC", Email_CC),
                new Ent_Parametros("Email_CCI", Email_CCI),
                new Ent_Parametros("Asunto", Asunto),
                new Ent_Parametros("Archivo_1", Archivo_1),
                new Ent_Parametros("Archivo_2", Archivo_2),
                new Ent_Parametros("Archivo_3", Archivo_3),
                new Ent_Parametros("mensaje", mensaje),
                new Ent_Parametros("variables", variables),
                new Ent_Parametros("email_Id", email_Id),
                new Ent_Parametros("email_threadId", email_threadId),
                new Ent_Parametros("email_labellds", email_labellds),
                new Ent_Parametros("user_disparo", param_full.Ent_Cone.id_usuario)
            };

            Ent_Parametros_Full parametros_Full = new Ent_Parametros_Full();
            parametros_Full.Ent_Param = parametros;
            parametros_Full.Ent_Cone = param_full.Ent_Cone;

            Save_LogEmails(parametros_Full);
        }

        private void Save_LogEmailsToken(string id_cliente, string access_token, string refresh_token, string expires_in, Ent_Parametros_Full param_full)
        {


            List<Ent_Parametros> parametros = new List<Ent_Parametros>
            {
                new Ent_Parametros("id_cliente", id_cliente),
                new Ent_Parametros("access_token", access_token),
                new Ent_Parametros("refresh_token", refresh_token),
                new Ent_Parametros("expires_in", expires_in),
                new Ent_Parametros("usuario_creacion", param_full.Ent_Cone.id_usuario)
            };

            Ent_Parametros_Full parametros_Full = new Ent_Parametros_Full();
            parametros_Full.Ent_Param = parametros;
            parametros_Full.Ent_Cone = param_full.Ent_Cone;

            Save_LogEmailsToken(parametros_Full);
        }


        /// <summary>
        /// Hace la petición HTTP POST a la API de Gmail para enviar el correo
        /// </summary>

        private (bool success, System.Net.HttpStatusCode statusCode, string response) SendEmailRequest(string rawMessage)
        {
            var request = new HttpRequestMessage(HttpMethod.Post, "https://gmail.googleapis.com/gmail/v1/users/me/messages/send");

            // Adjuntamos el token como Authorization Bearer
            request.Headers.Add("Authorization", $"Bearer {_accessToken}");

            // Contenido en JSON con el mensaje codificado
            var content = JsonSerializer.Serialize(new { raw = rawMessage });
            request.Content = new StringContent(content, Encoding.UTF8, "application/json");

            var response = _httpClient.Send(request); // <--- Método sincrónico
            var responseString = response.Content.ReadAsStringAsync().Result; // <--- Sincrónico (pero cuidado con .Result)

            return (response.IsSuccessStatusCode, response.StatusCode, responseString);
        }


        /// <summary>
        /// Construye y codifica el cuerpo del correo en base64
        /// </summary>
        private string CreateRawEmail(string to, string cc, string cco,string subject, string htmlBody, List<(string FileName, string MimeType, byte[] Content)> attachments)
        {
            var boundary = "boundary_" + Guid.NewGuid().ToString("N");
            var emailContent = new StringBuilder();

            //DIRIGIDO A: Y COPIADO A:
            emailContent.AppendLine($"To: {to}");

            //if (cc.Contains(","))
            //{
            //    string[] lista = cc.Split(",");

            //    foreach (string str in lista)
            //    {
            //        if (str.Trim()!="")
            //        {
            //            emailContent.AppendLine($"Cc: {str.Trim()}");
            //        }

            //    }
            //}
            //else
            //{
            //    emailContent.AppendLine($"Cc: {cc}");
            //}

            emailContent.AppendLine($"Cc: {cc}");
            emailContent.AppendLine($"Bcc: {cco}");


            //SUBJECT
            // Codificamos correctamente el Subject con base64 UTF-8
            var subjectBase64 = Convert.ToBase64String(Encoding.UTF8.GetBytes(subject));
            emailContent.AppendLine($"Subject: =?utf-8?B?{subjectBase64}?=");


            //VERSION DEL MIME
            emailContent.AppendLine("MIME-Version: 1.0");
            emailContent.AppendLine($"Content-Type: multipart/mixed; boundary=\"{boundary}\"");
            emailContent.AppendLine();
            emailContent.AppendLine($"--{boundary}");


            //AGREGANDO EL HTML
            emailContent.AppendLine("Content-Type: text/html; charset=utf-8");
            emailContent.AppendLine();
            emailContent.AppendLine(htmlBody);



            // Archivos adjuntos
            foreach (var attachment in attachments)
            {
                var base64Content = Convert.ToBase64String(attachment.Content);
                emailContent.AppendLine($"--{boundary}");
                emailContent.AppendLine($"Content-Type: {attachment.MimeType}; name=\"{attachment.FileName}\"");
                emailContent.AppendLine("Content-Transfer-Encoding: base64");
                emailContent.AppendLine($"Content-Disposition: attachment; filename=\"{attachment.FileName}\"");
                emailContent.AppendLine();
                emailContent.AppendLine(base64Content);
                emailContent.AppendLine();
            }

            // Cierre del boundary
            emailContent.AppendLine($"--{boundary}--");


            var bytes = Encoding.UTF8.GetBytes(emailContent.ToString());
            return Convert.ToBase64String(bytes)
                .Replace("+", "-").Replace("/", "_").Replace("=", "");
        }


        public dynamic Save_LogEmails(Ent_Parametros_Full parametros_full)
        {
            ResultApi result = new ResultApi();
            try
            {
                //string Token = Request.Headers.Where(x => x.Key == "Authorization").FirstOrDefault().Value;

                bool dt_result = Db_Access.Ejecutar("sp_Save_LogEmails", parametros_full.Ent_Param, parametros_full.Ent_Cone);


                result.Status = "Success";
                result.Message = "OK";
                result.bodyResult = dt_result.ToString();

                return result;
            }
            catch (Exception ex)
            {
                result.Status = "Error";
                result.Message = ex.Message;
                result.bodyResult = "";
                return result;
            }
        }

        public dynamic Save_LogEmailsToken(Ent_Parametros_Full parametros_full)
        {
            ResultApi result = new ResultApi();
            try
            {
                //string Token = Request.Headers.Where(x => x.Key == "Authorization").FirstOrDefault().Value;

                bool dt_result = Db_Access.Ejecutar("sp_Save_LogEmailsToken", parametros_full.Ent_Param, parametros_full.Ent_Cone);


                result.Status = "Success";
                result.Message = "OK";
                result.bodyResult = dt_result.ToString();

                return result;
            }
            catch (Exception ex)
            {
                result.Status = "Error";
                result.Message = ex.Message;
                result.bodyResult = "";
                return result;
            }
        }
    }
}