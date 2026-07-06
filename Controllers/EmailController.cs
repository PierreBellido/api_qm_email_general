using Microsoft.AspNetCore.Mvc;
using Api_QuickMetrics_R;
using Api_QuickMetrics_R.Entidades;
using Api_QuickMetrics_R.Recursos;
using System.Data;
using Newtonsoft.Json;
using System.Runtime.InteropServices;
using Newtonsoft.Json.Linq;
using System.Threading.Tasks;
using System.IO;



//Importaciones para el envio de email
using System.Net.Mail;
using System.Net;
using System.Reflection.Metadata;
using Microsoft.Extensions.Configuration;

// For more information on enabling MVC for empty projects, visit https://go.microsoft.com/fwlink/?LinkID=397860

namespace Api_QuickMetrics_R.Controllers
{

    [ApiController]
    [Route("EmailController")]
    public class EmailController : Controller
    {

        private readonly SendEmail_ApiREST_Oauth2 _gmailService;

        public EmailController(SendEmail_ApiREST_Oauth2 emailService)
        {
            _gmailService = emailService;
        }



        // GET: /<controller>/
        IConfigurationRoot configuration = new ConfigurationBuilder().SetBasePath(Directory.GetCurrentDirectory()).AddJsonFile("appsettings.json").Build();


       


        [HttpPost]
        [Route("SendEmail_CotiCreation")]
        public dynamic CotiCreation(Ent_Parametros_Full param_Session)
        {
            ResultApi result = new ResultApi();
            string Token = Request.Headers.Where(x => x.Key == "Authorization").FirstOrDefault().Value;

            if (Token == "01cfa78ff0fdd910dbb71e501b7d83f8")
            {

                try
                {
                    string emailTo = "";
                    string Subject = "";
                    string strBodyEmail = "";
                    string email_copy = "";

                    var config = new ConfigurationBuilder().SetBasePath(Directory.GetCurrentDirectory()).AddJsonFile("appsettings.json");
                    IConfigurationRoot configuration = config.Build();
                    string rutaTemplate = configuration.GetConnectionString("ruta_template_email");

                    StreamReader reader = System.IO.File.OpenText(rutaTemplate + "email_coti_creada.html");
                    strBodyEmail = reader.ReadToEnd();
                    reader.Close();


                    if (param_Session != null)
                    {
                        foreach (var parametro in param_Session.Ent_Param)
                        {
                            if (parametro.Nombre == "@@Subject")
                            {
                                Subject = parametro.Valor;
                            }

                            if (parametro.Nombre == "@@emailTo")
                            {
                                emailTo = parametro.Valor;
                            }

                            if (parametro.Nombre == "@@email_copy")
                            {
                                email_copy = parametro.Valor;
                            }

                            strBodyEmail = strBodyEmail.Replace(parametro.Nombre, parametro.Valor);
                        }
                    }


                    string resultemail = "";

                    resultemail = SendEmailPrincipal(emailTo, Subject, strBodyEmail, email_copy,"","","", param_Session);

                    //string strResultSendEmail = SendEmailPersonalizableCC(emailTo, Subject, strBodyEmail, email_copy);

                    result.Status = "Success";
                    result.Message = "OK";
                    result.bodyResult = resultemail;
                    //    new
                    //{
                    //    TokenCredentials = JsonConvert.DeserializeObject<List<Ent_Parametros_Coneccion>>(strResult_Credenciales)
                    //};

                }
                catch (Exception ex)
                {
                    result.Status = "Error";
                    result.Message = ex.Message;
                    result.bodyResult = new
                    {
                    };
                }
            }
            else
            {
                result.Status = "Error";
                result.Message = "Authorization Error!";
                result.bodyResult = new
                {
                };
            }

            return result;
        }
        

        [HttpPost]
        [Route("SendEmail_DocIncorrecto")]
        public dynamic SendEmail_DocIncorrecto(Ent_Parametros_Full param_Session)
        {
            ResultApi result = new ResultApi();
            string Token = Request.Headers.Where(x => x.Key == "Authorization").FirstOrDefault().Value;

            if (Token == "01cfa78ff0fdd910dbb71e501b7d83f8")
            {

                try
                {
                    string emailTo = "";
                    string Subject = "";
                    string strBodyEmail = "";
                    string email_copy = "";
                    string email_copy_oculta = "";

                    var config = new ConfigurationBuilder().SetBasePath(Directory.GetCurrentDirectory()).AddJsonFile("appsettings.json");
                    IConfigurationRoot configuration = config.Build();
                    string rutaTemplate = configuration.GetConnectionString("ruta_template_email");

                    StreamReader reader = System.IO.File.OpenText(rutaTemplate + "notificacion_docincorrecto.html");
                    strBodyEmail = reader.ReadToEnd();
                    reader.Close();


                    if (param_Session != null)
                    {
                        foreach (var parametro in param_Session.Ent_Param)
                        {
                            if (parametro.Nombre == "@@Subject")
                            {
                                Subject = parametro.Valor;
                            }

                            if (parametro.Nombre == "@@emailTo")
                            {
                                emailTo = parametro.Valor;
                            }

                            if (parametro.Nombre == "@@email_copy")
                            {
                                email_copy = parametro.Valor;
                            }

                            if (parametro.Nombre == "@@email_copy_oculta")
                            {
                                email_copy_oculta = parametro.Valor;
                            }

                            strBodyEmail = strBodyEmail.Replace(parametro.Nombre, parametro.Valor);
                        }
                    }


                    string resultemail = "";

                    resultemail = SendEmailPrincipalCopyOculta(emailTo, Subject, strBodyEmail, email_copy, email_copy_oculta, "", "", "", param_Session);

                    //string strResultSendEmail = SendEmailPersonalizableCC(emailTo, Subject, strBodyEmail, email_copy);

                    result.Status = "Success";
                    result.Message = "OK";
                    result.bodyResult = resultemail;
                    //    new
                    //{
                    //    TokenCredentials = JsonConvert.DeserializeObject<List<Ent_Parametros_Coneccion>>(strResult_Credenciales)
                    //};

                }
                catch (Exception ex)
                {
                    result.Status = "Error";
                    result.Message = ex.Message;
                    result.bodyResult = new
                    {
                    };
                }
            }
            else
            {
                result.Status = "Error";
                result.Message = "Authorization Error!";
                result.bodyResult = new
                {
                };
            }

            return result;
        }
        

        [HttpPost]
        [Route("SendEmailPrealertaUpdate")]
        public dynamic SendEmailPrealertaUpdate(Ent_Parametros_Full param_Session)
        {
            ResultApi result = new ResultApi();
            string Token =  Request.Headers.Where(x => x.Key == "Authorization").FirstOrDefault().Value;

            if (Token == "01cfa78ff0fdd910dbb71e501b7d83f8")
            {

                try
                {
                    string emailTo = "";
                    string Subject = "";
                    string strBodyEmail = "";
                    string email_copy = "";

                    var config = new ConfigurationBuilder().SetBasePath(Directory.GetCurrentDirectory()).AddJsonFile("appsettings.json");
                    IConfigurationRoot configuration = config.Build();
                    string rutaTemplate = configuration.GetConnectionString("ruta_template_email");

                    StreamReader reader = System.IO.File.OpenText(rutaTemplate + "notificacion_prealertaupdate.html");
                    strBodyEmail = reader.ReadToEnd();
                    reader.Close();


                    if (param_Session != null)
                    {
                        foreach (var parametro in param_Session.Ent_Param)
                        {
                            if (parametro.Nombre == "@@Subject")
                            {
                                Subject = parametro.Valor;
                            }

                            if (parametro.Nombre == "@@emailTo")
                            {
                                emailTo = parametro.Valor;
                            }

                            if (parametro.Nombre == "@@email_copy")
                            {
                                email_copy = parametro.Valor;
                            }

                            strBodyEmail = strBodyEmail.Replace(parametro.Nombre, parametro.Valor);
                        }
                    }


                    string resultemail = "";

                    resultemail = SendEmailPrincipal(emailTo, Subject, strBodyEmail, email_copy, "", "", "", param_Session);

                    //string strResultSendEmail = SendEmailPersonalizableCC(emailTo, Subject, strBodyEmail, email_copy);

                    result.Status = "Success";
                    result.Message = "OK";
                    result.bodyResult = resultemail;
                    //    new
                    //{
                    //    TokenCredentials = JsonConvert.DeserializeObject<List<Ent_Parametros_Coneccion>>(strResult_Credenciales)
                    //};

                }
                catch (Exception ex)
                {
                    result.Status = "Error";
                    result.Message = ex.Message;
                    result.bodyResult = new
                    {
                    };
                }
            }
            else
            {
                result.Status = "Error";
                result.Message = "Authorization Error!";
                result.bodyResult = new
                {
                };
            }

            return result;
        }
        

        [HttpPost]
        [Route("SendEmailNotificacionWR")]
        public dynamic SendEmailNotificacionWR(Ent_Parametros_Full param_Session)
        {
            ResultApi result = new ResultApi();
            string Token =  Request.Headers.Where(x => x.Key == "Authorization").FirstOrDefault().Value;

            if (Token == "01cfa78ff0fdd910dbb71e501b7d83f8")
            {

                try
                {
                    string emailTo = "";
                    string Subject = "";
                    string strBodyEmail = "";
                    string email_copy = "";

                    var config = new ConfigurationBuilder().SetBasePath(Directory.GetCurrentDirectory()).AddJsonFile("appsettings.json");
                    IConfigurationRoot configuration = config.Build();
                    string rutaTemplate = configuration.GetConnectionString("ruta_template_email");

                    StreamReader reader = System.IO.File.OpenText(rutaTemplate + "notificacion_warehouse.html");
                    strBodyEmail = reader.ReadToEnd();
                    reader.Close();


                    if (param_Session != null)
                    {
                        foreach (var parametro in param_Session.Ent_Param)
                        {
                            if (parametro.Nombre == "@@Subject")
                            {
                                Subject = parametro.Valor;
                            }

                            if (parametro.Nombre == "@@emailTo")
                            {
                                emailTo = parametro.Valor;
                            }

                            if (parametro.Nombre == "@@email_copy")
                            {
                                email_copy = parametro.Valor;
                            }

                            strBodyEmail = strBodyEmail.Replace(parametro.Nombre, parametro.Valor);
                        }
                    }


                    string resultemail = "";

                    resultemail = SendEmailPrincipal(emailTo, Subject, strBodyEmail, email_copy, "", "", "", param_Session);

                    //string strResultSendEmail = SendEmailPersonalizableCC(emailTo, Subject, strBodyEmail, email_copy);

                    result.Status = "Success";
                    result.Message = "OK";
                    result.bodyResult = resultemail;
                    //    new
                    //{
                    //    TokenCredentials = JsonConvert.DeserializeObject<List<Ent_Parametros_Coneccion>>(strResult_Credenciales)
                    //};

                }
                catch (Exception ex)
                {
                    result.Status = "Error";
                    result.Message = ex.Message;
                    result.bodyResult = new
                    {
                    };
                }
            }
            else
            {
                result.Status = "Error";
                result.Message = "Authorization Error!";
                result.bodyResult = new
                {
                };
            }

            return result;
        }
        

        [HttpPost]
        [Route("SendEmailEmbarqueConfirmadoMaritimo")]
        public dynamic SendEmailEmbarqueConfirmadoMaritimo(Ent_Parametros_Full param_Session)
        {
            ResultApi result = new ResultApi();
            string Token =  Request.Headers.Where(x => x.Key == "Authorization").FirstOrDefault().Value;

            if (Token == "01cfa78ff0fdd910dbb71e501b7d83f8")
            {

                try
                {
                    string emailTo = "";
                    string Subject = "";
                    string strBodyEmail = "";
                    string email_copy = "";

                    var config = new ConfigurationBuilder().SetBasePath(Directory.GetCurrentDirectory()).AddJsonFile("appsettings.json");
                    IConfigurationRoot configuration = config.Build();
                    string rutaTemplate = configuration.GetConnectionString("ruta_template_email");

                    StreamReader reader = System.IO.File.OpenText(rutaTemplate + "notificacion_emb_Maritimo_confirmado.html");
                    strBodyEmail = reader.ReadToEnd();
                    reader.Close();


                    if (param_Session != null)
                    {
                        foreach (var parametro in param_Session.Ent_Param)
                        {
                            if (parametro.Nombre == "@@Subject")
                            {
                                Subject = parametro.Valor;
                            }

                            if (parametro.Nombre == "@@emailTo")
                            {
                                emailTo = parametro.Valor;
                            }

                            if (parametro.Nombre == "@@email_copy")
                            {
                                email_copy = parametro.Valor;
                            }

                            strBodyEmail = strBodyEmail.Replace(parametro.Nombre, parametro.Valor);
                        }
                    }


                    string resultemail = "";

                    resultemail = SendEmailPrincipal(emailTo, Subject, strBodyEmail, email_copy, "", "", "", param_Session);

                    //string strResultSendEmail = SendEmailPersonalizableCC(emailTo, Subject, strBodyEmail, email_copy);

                    result.Status = "Success";
                    result.Message = "OK";
                    result.bodyResult = resultemail;
                    //    new
                    //{
                    //    TokenCredentials = JsonConvert.DeserializeObject<List<Ent_Parametros_Coneccion>>(strResult_Credenciales)
                    //};

                }
                catch (Exception ex)
                {
                    result.Status = "Error";
                    result.Message = ex.Message;
                    result.bodyResult = new
                    {
                    };
                }
            }
            else
            {
                result.Status = "Error";
                result.Message = "Authorization Error!";
                result.bodyResult = new
                {
                };
            }

            return result;
        }
        

        [HttpPost]
        [Route("SendEmailEmbarqueConfirmado")]
        public dynamic SendEmailEmbarqueConfirmado(Ent_Parametros_Full param_Session)
        {
            ResultApi result = new ResultApi();
            string Token =  Request.Headers.Where(x => x.Key == "Authorization").FirstOrDefault().Value;

            if (Token == "01cfa78ff0fdd910dbb71e501b7d83f8")
            {

                try
                {
                    string emailTo = "";
                    string Subject = "";
                    string strBodyEmail = "";
                    string email_copy = "";

                    var config = new ConfigurationBuilder().SetBasePath(Directory.GetCurrentDirectory()).AddJsonFile("appsettings.json");
                    IConfigurationRoot configuration = config.Build();
                    string rutaTemplate = configuration.GetConnectionString("ruta_template_email");

                    StreamReader reader = System.IO.File.OpenText(rutaTemplate + "notificacion_embconfirmado.html");
                    strBodyEmail = reader.ReadToEnd();
                    reader.Close();


                    if (param_Session != null)
                    {
                        foreach (var parametro in param_Session.Ent_Param)
                        {
                            if (parametro.Nombre == "@@Subject")
                            {
                                Subject = parametro.Valor;
                            }

                            if (parametro.Nombre == "@@emailTo")
                            {
                                emailTo = parametro.Valor;
                            }

                            if (parametro.Nombre == "@@email_copy")
                            {
                                email_copy = parametro.Valor;
                            }

                            strBodyEmail = strBodyEmail.Replace(parametro.Nombre, parametro.Valor);
                        }
                    }


                    string resultemail = "";

                    resultemail = SendEmailPrincipal(emailTo, Subject, strBodyEmail, email_copy, "", "", "", param_Session);

                    //string strResultSendEmail = SendEmailPersonalizableCC(emailTo, Subject, strBodyEmail, email_copy);

                    result.Status = "Success";
                    result.Message = "OK";
                    result.bodyResult = resultemail;
                    //    new
                    //{
                    //    TokenCredentials = JsonConvert.DeserializeObject<List<Ent_Parametros_Coneccion>>(strResult_Credenciales)
                    //};

                }
                catch (Exception ex)
                {
                    result.Status = "Error";
                    result.Message = ex.Message;
                    result.bodyResult = new
                    {
                    };
                }
            }
            else
            {
                result.Status = "Error";
                result.Message = "Authorization Error!";
                result.bodyResult = new
                {
                };
            }

            return result;
        }
        

        [HttpPost]
        [Route("SendEmailPrelertasCargadas")]
        public dynamic SendEmailPrelertasCargadas(Ent_Parametros_Full param_Session)
        {
            ResultApi result = new ResultApi();
            string Token =  Request.Headers.Where(x => x.Key == "Authorization").FirstOrDefault().Value;

            if (Token == "01cfa78ff0fdd910dbb71e501b7d83f8")
            {

                try
                {
                    string emailTo = "";
                    string Subject = "";
                    string strBodyEmail = "";
                    string email_copy = "";

                    var config = new ConfigurationBuilder().SetBasePath(Directory.GetCurrentDirectory()).AddJsonFile("appsettings.json");
                    IConfigurationRoot configuration = config.Build();
                    string rutaTemplate = configuration.GetConnectionString("ruta_template_email");

                    StreamReader reader = System.IO.File.OpenText(rutaTemplate + "notf_prealertacargada.html");
                    strBodyEmail = reader.ReadToEnd();
                    reader.Close();


                    if (param_Session != null)
                    {
                        foreach (var parametro in param_Session.Ent_Param)
                        {
                            if (parametro.Nombre == "@@Subject")
                            {
                                Subject = parametro.Valor;
                            }

                            if (parametro.Nombre == "@@emailTo")
                            {
                                emailTo = parametro.Valor;
                            }

                            if (parametro.Nombre == "@@email_copy")
                            {
                                email_copy = parametro.Valor;
                            }

                            strBodyEmail = strBodyEmail.Replace(parametro.Nombre, parametro.Valor);
                        }
                    }


                    string resultemail = "";

                    resultemail = SendEmailPrincipal(emailTo, Subject, strBodyEmail, email_copy, "", "", "", param_Session);

                    //string strResultSendEmail = SendEmailPersonalizableCC(emailTo, Subject, strBodyEmail, email_copy);

                    result.Status = "Success";
                    result.Message = "OK";
                    result.bodyResult = resultemail;
                    //    new
                    //{
                    //    TokenCredentials = JsonConvert.DeserializeObject<List<Ent_Parametros_Coneccion>>(strResult_Credenciales)
                    //};

                }
                catch (Exception ex)
                {
                    result.Status = "Error";
                    result.Message = ex.Message;
                    result.bodyResult = new
                    {
                    };
                }
            }
            else
            {
                result.Status = "Error";
                result.Message = "Authorization Error!";
                result.bodyResult = new
                {
                };
            }

            return result;
        }

        [HttpPost]
        [Route("SendEmailRecuperarPass")]
        public dynamic SendEmailRecuperarPass(Ent_Parametros_Full param_Session)
        {
            ResultApi result = new ResultApi();
            string Token =  Request.Headers.Where(x => x.Key == "Authorization").FirstOrDefault().Value;

            if (Token == "01cfa78ff0fdd910dbb71e501b7d83f8")
            {

                try
                {
                    string emailTo = "";
                    string Subject = "";
                    string strBodyEmail = "";
                    string email_copy = "";

                    var config = new ConfigurationBuilder().SetBasePath(Directory.GetCurrentDirectory()).AddJsonFile("appsettings.json");
                    IConfigurationRoot configuration = config.Build();
                    string rutaTemplate = configuration.GetConnectionString("ruta_template_email");

                    StreamReader reader = System.IO.File.OpenText(rutaTemplate + "notificacion_recuperar_pass.html");
                    strBodyEmail = reader.ReadToEnd();
                    reader.Close();


                    if (param_Session != null)
                    {
                        foreach (var parametro in param_Session.Ent_Param)
                        {
                            if (parametro.Nombre == "@@Subject")
                            {
                                Subject = parametro.Valor;
                            }

                            if (parametro.Nombre == "@@emailTo")
                            {
                                emailTo = parametro.Valor;
                            }

                            if (parametro.Nombre == "@@email_copy")
                            {
                                email_copy = parametro.Valor;
                            }

                            strBodyEmail = strBodyEmail.Replace(parametro.Nombre, parametro.Valor);
                        }
                    }


                    string resultemail = "";

                    resultemail = SendEmailPrincipal(emailTo, Subject, strBodyEmail, email_copy, "", "", "", param_Session);

                    //string strResultSendEmail = SendEmailPersonalizableCC(emailTo, Subject, strBodyEmail, email_copy);

                    result.Status = "Success";
                    result.Message = "OK";
                    result.bodyResult = resultemail;
                    //    new
                    //{
                    //    TokenCredentials = JsonConvert.DeserializeObject<List<Ent_Parametros_Coneccion>>(strResult_Credenciales)
                    //};

                }
                catch (Exception ex)
                {
                    result.Status = "Error";
                    result.Message = ex.Message;
                    result.bodyResult = new
                    {
                    };
                }
            }
            else
            {
                result.Status = "Error";
                result.Message = "Authorization Error!";
                result.bodyResult = new
                {
                };
            }

            return result;
        }

        [HttpPost]
        [Route("SendEmailClienteTerminosCondiciones")]
        public dynamic SendEmailClienteTerminosCondiciones(Ent_Parametros_Full param_Session)
        {
            ResultApi result = new ResultApi();
            string Token =  Request.Headers.Where(x => x.Key == "Authorization").FirstOrDefault().Value;

            if (Token == "01cfa78ff0fdd910dbb71e501b7d83f8")
            {

                try
                {
                    string emailTo = "";
                    string Subject = "Confirmación de Términos y Condiciones";
                    string strBodyEmail = "";
                    string email_copy = "";
                    string dt_string = "";

                    var config = new ConfigurationBuilder().SetBasePath(Directory.GetCurrentDirectory()).AddJsonFile("appsettings.json");
                    IConfigurationRoot configuration = config.Build();
                    string rutaTemplate = configuration.GetConnectionString("ruta_template_email");

                    StreamReader reader = System.IO.File.OpenText(rutaTemplate + "notf_terminos_condiciones_cliente.html");
                    strBodyEmail = reader.ReadToEnd();
                    reader.Close();

                    string str_email_final = strBodyEmail;
                    if (param_Session != null)
                    {
                        foreach (var parametro in param_Session.Ent_Param)
                        {
                            if (parametro.Nombre == "data")
                            {
                                dt_string = parametro.Valor;
                            }

                            //if (parametro.Nombre == "@@emailTo")
                            //{
                            //    emailTo = parametro.Valor;
                            //}

                            //if (parametro.Nombre == "@@email_copy")
                            //{
                            //    email_copy = parametro.Valor;
                            //}

                            //strBodyEmail = strBodyEmail.Replace(parametro.Nombre, parametro.Valor);
                        }
                    }

                    DataTable data = JsonConvert.DeserializeObject<DataTable>(dt_string);

                    if (data != null)
                    {

                        foreach (DataRow row in data.Rows)
                        {
                            str_email_final = strBodyEmail;
                            emailTo = row["email"].ToString();
                            email_copy = row["email_usuario"].ToString();
                            str_email_final = str_email_final.Replace("@@nombresx", row["Nombre_cli"].ToString());
                            str_email_final = str_email_final.Replace("@@link", "https://etraders.tech/casillachile/frm_New_Normativa.aspx?ecode="+ row["id_Cliente"].ToString() + "&pantalla=Email");
                            //SendEmailPersonalizable(emailTo,Subject, str_email_final, email_copy);


                            string resultemail = "";

                            resultemail = SendEmailPrincipal(emailTo, Subject, str_email_final, email_copy,"","","", param_Session);

                           
                        }

                    }


                    //string strResultSendEmail = SendEmailPersonalizableCC(emailTo, Subject, strBodyEmail, email_copy);

                    result.Status = "Success";
                    result.Message = "OK";
                    //result.bodyResult = strResultSendEmail;
                    //    new
                    //{
                    //    TokenCredentials = JsonConvert.DeserializeObject<List<Ent_Parametros_Coneccion>>(strResult_Credenciales)
                    //};

                }
                catch (Exception ex)
                {
                    result.Status = "Error";
                    result.Message = ex.Message;
                    result.bodyResult = new
                    {
                    };
                }
            }
            else
            {
                result.Status = "Error";
                result.Message = "Authorization Error!";
                result.bodyResult = new
                {
                };
            }

            return result;
        }

        [HttpPost]
        [Route("SendEmailNotifSinInstruccion")]
        public dynamic SendEmailNotifSinInstruccion(Ent_Parametros_Full param_Session)
        {
            ResultApi result = new ResultApi();
            string Token =  Request.Headers.Where(x => x.Key == "Authorization").FirstOrDefault().Value;

            if (Token == "01cfa78ff0fdd910dbb71e501b7d83f8")
            {

                try
                {
                    string emailTo = "";
                    string Subject = "ETRADERS: UPS! AUN TENEMOS CARGA SIN INSTRUCCION EN USA";
                    string strBodyEmail = "";
                    string email_copy = "info@etraders.cl,ventas2@etraders.cl";
                    string dt_string = "";
                    string email_usuario_responsable = "";

                    var config = new ConfigurationBuilder().SetBasePath(Directory.GetCurrentDirectory()).AddJsonFile("appsettings.json");
                    IConfigurationRoot configuration = config.Build();
                    string rutaTemplate = configuration.GetConnectionString("ruta_template_email");

                    StreamReader reader = System.IO.File.OpenText(rutaTemplate + "notificacion_d_cargasinInstAutom.html");
                    strBodyEmail = reader.ReadToEnd();
                    reader.Close();

                    string str_email_final = strBodyEmail;
                    if (param_Session != null)
                    {
                        foreach (var parametro in param_Session.Ent_Param)
                        {
                            if (parametro.Nombre == "data")
                            {
                                dt_string = parametro.Valor;
                            }

                        }
                    }

                    string wr_notificados = "";

                    DataTable data = JsonConvert.DeserializeObject<DataTable>(dt_string);

                    if (data != null)
                    {

                        string id_cliente = data.Rows[0]["id_cliente"].ToString();
                        string dias = data.Rows[0]["dias"].ToString();

                        string html = "";
                        int cont = 0;

                        foreach (DataRow row in data.Rows)
                        {

                            if (id_cliente != row["id_cliente"].ToString() || dias != row["dias"].ToString())
                            {
                                str_email_final = str_email_final.Replace("@@html", html);

                                SendEmailPrincipal(emailTo, Subject, str_email_final, email_copy + email_usuario_responsable,"","","", param_Session);

                                
                                str_email_final = strBodyEmail;
                                html = "";

                                id_cliente = row["id_cliente"].ToString();
                                dias = row["dias"].ToString();
                            }

                            emailTo = row["email"].ToString();

                            if (row["email_usuario"].ToString() != "")
                            {
                                email_usuario_responsable = "," + row["email_usuario"].ToString();
                            }
                            else
                            {
                                email_usuario_responsable = "";
                            }

                            html += "<tr>";
                            html += "<td colspan='3' style='font-size: 14px; color: #000000; text-align: left; width: 30%; border-style: solid; border-width: 1px; border-color: #c3c3c3;'>" + row["cod_warehouse"].ToString() + "</td>";
                            html += "<td colspan='3' style='font-size: 14px; color: #000000; text-align: left; width: 30%; border-style: solid; border-width: 1px; border-color: #c3c3c3;'>" + row["Tracking_Number"].ToString() + "</td>";
                            html += "<td colspan='3' style='font-size: 14px; color: #000000; text-align: left; width: 30%; border-style: solid; border-width: 1px; border-color: #c3c3c3;'>" + row["Carrier"].ToString() + "</td>";
                            html += "<td colspan='3' style='font-size: 14px; color: #000000; text-align: center; width: 30%; border-style: solid; border-width: 1px; border-color: #c3c3c3;'>" + row["total_peso"].ToString() + "</td>";
                            html += "<td colspan='3' style='font-size: 14px; color: #000000; text-align: center; width: 30%; border-style: solid; border-width: 1px; border-color: #c3c3c3;'>" + row["total_peso_vol"].ToString() + "</td>";
                            html += "<td colspan='3' style='font-size: 14px; color: #000000; text-align: center; width: 30%; border-style: solid; border-width: 1px; border-color: #c3c3c3;'>" + row["total_peso_m3"].ToString() + "</td></tr>";

                            str_email_final = str_email_final.Replace("@@customername", row["Nombre_cli"].ToString());
                            //str_email_final = str_email_final.Replace("@@cod_warehouse", row["cod_warehouse"].ToString());
                            //str_email_final = str_email_final.Replace("@@tracking", row["Tracking_Number"].ToString());
                            //str_email_final = str_email_final.Replace("@@carrier", row["Carrier"].ToString());
                            //str_email_final = str_email_final.Replace("@@peso_kg", row["total_peso"].ToString());
                            //str_email_final = str_email_final.Replace("@@peso_vol", row["total_peso_vol"].ToString());
                            //str_email_final = str_email_final.Replace("@@peso_m3", row["total_peso_m3"].ToString());

                            if (row["dias"].ToString() == "10")
                            {
                                str_email_final = str_email_final.Replace("@@mensaje", "Tenemos la siguiente carga ya con 10 dias en bodega y aun no recibimos instrucción para el envio a Chile, recuerda que solo te quedan 10 dias de Almacenaje gratis.");
                            }
                            else if (row["dias"].ToString() == "15")
                            {
                                str_email_final = str_email_final.Replace("@@mensaje", "Aun no recibimos instruccion para la siguiente carga, recuerda que solo te quedan 5 dias para el Almacenaje gratis.");
                            }
                            else if (row["dias"].ToString() == "18")
                            {
                                str_email_final = str_email_final.Replace("@@mensaje", "Estás a 2 dias de cumplir con los dias de Almacenaje gratis, si no quieres incurrir en cobros adicionales envianos el invoice lo antes posible.");
                            }
                            //else
                            //{
                            //    str_email_final = str_email_final.Replace("@@mensaje", "Tu carga sigue sin instrucción, recuerda que .");
                            //}

                            wr_notificados += row["cod_warehouse"].ToString() + ",";

                        }

                        str_email_final = str_email_final.Replace("@@html", html);


                        string resultemail = "";

                        resultemail = SendEmailPrincipal(emailTo, Subject, str_email_final, email_copy + email_usuario_responsable,"" ,"" , "", param_Session);

                        //string strResultSendEmail = SendEmailPersonalizableCC(emailTo, Subject, strBodyEmail, email_copy);

                        result.Status = "Success";
                        result.Message = "OK";
                        result.bodyResult = resultemail;
                        //    new
                        //{
                        //    TokenCredentials = JsonConvert.DeserializeObject<List<Ent_Parametros_Coneccion>>(strResult_Credenciales)
                        //};

                        //string strResultSendEmail = SendEmailPersonalizableCC(emailTo, Subject, strBodyEmail, email_copy);

                        result.Status = "Success";
                        result.Message = "OK";
                        result.bodyResult = resultemail;
                        //    new
                        //{
                        //    TokenCredentials = JsonConvert.DeserializeObject<List<Ent_Parametros_Coneccion>>(strResult_Credenciales)
                        //};

                    }


                    //string strResultSendEmail = SendEmailPersonalizableCC(emailTo, Subject, strBodyEmail, email_copy);

                    result.Status = "Success";
                    result.Message = "OK";
                    result.bodyResult = wr_notificados;
                    //result.bodyResult = strResultSendEmail;
                    //    new
                    //{
                    //    TokenCredentials = JsonConvert.DeserializeObject<List<Ent_Parametros_Coneccion>>(strResult_Credenciales)
                    //};

                }
                catch (Exception ex)
                {
                    result.Status = "Error";
                    result.Message = ex.Message;
                    result.bodyResult = new
                    {
                    };
                }
            }
            else
            {
                result.Status = "Error";
                result.Message = "Authorization Error!";
                result.bodyResult = new
                {
                };
            }

            return result;
        }

        [HttpPost]
        [Route("SendEmailNotificacionesMasivas")]
        public dynamic SendEmailNotificacionesMasivas(Ent_Parametros_Full param_Session)
        {
            ResultApi result = new ResultApi();
            string Token = Request.Headers.Where(x => x.Key == "Authorization").FirstOrDefault().Value;

            if (Token == "01cfa78ff0fdd910dbb71e501b7d83f8")
            {

                try
                {
                    string emailTo = "";
                    string Subject = "";
                    string strBodyEmail = "";
                    string email_copy = "";
                    string strResultSendEmail = "";

                    if (param_Session != null)
                    {
                        Ent_Parametros parametros = param_Session.Ent_Param[0];

                        if (!string.IsNullOrEmpty(parametros.Valor))
                        {
                            DataTable dt = JsonConvert.DeserializeObject<DataTable>(parametros.Valor);

                            if (dt.Columns.Contains("@@Subject") && dt.Columns.Contains("@@email_copy"))
                            {
                                foreach (DataRow row in dt.Rows)
                                {
                                    var config = new ConfigurationBuilder().SetBasePath(Directory.GetCurrentDirectory()).AddJsonFile("appsettings.json");
                                    IConfigurationRoot configuration = config.Build();
                                    string rutaTemplate = configuration.GetConnectionString("ruta_template_email");

                                    //StreamReader reader = System.IO.File.OpenText(dt.Rows[0]["ruta_template"].ToString());
                                    StreamReader reader = System.IO.File.OpenText(rutaTemplate + row["@@template"].ToString().ToString() + ".html");
                                    strBodyEmail = reader.ReadToEnd();
                                    reader.Close();

                                    Subject = row["@@Subject"].ToString();
                                    emailTo = row["@@emailTo"].ToString();
                                    email_copy = row["@@email_copy"].ToString();

                                    foreach (DataColumn column in dt.Columns)
                                    {
                                        strBodyEmail = strBodyEmail.Replace(column.ColumnName.ToString(), row[column].ToString());
                                    }

                                    strResultSendEmail = SendEmailPrincipal(emailTo, Subject, strBodyEmail, email_copy, "" , "" , "", param_Session);
                                }
                            }
                        }
                    }

                    result.Status = "Success";
                    result.Message = "OK";
                    result.bodyResult = strResultSendEmail;

                }
                catch (Exception ex)
                {
                    result.Status = "Error";
                    result.Message = ex.Message;
                    result.bodyResult = new
                    {
                    };
                }
            }
            else
            {
                result.Status = "Error";
                result.Message = "Authorization Error!";
                result.bodyResult = new
                {
                };
            }

            return result;
        }

        [HttpPost]
        [Route("SendEmailTransfCreada")]
        public dynamic SendEmailTransfCreada(Ent_Parametros_Full param_Session)
        {
            ResultApi result = new ResultApi();
            string Token = Request.Headers.Where(x => x.Key == "Authorization").FirstOrDefault().Value;

            if (Token == "01cfa78ff0fdd910dbb71e501b7d83f8")
            {

                try
                {
                    string emailTo = "";
                    string Subject = "";
                    string strBodyEmail = "";
                    string email_copy = "";
                    string plataforma = "";
                    string montotransfersistema = "";

                    var config = new ConfigurationBuilder().SetBasePath(Directory.GetCurrentDirectory()).AddJsonFile("appsettings.json");
                    IConfigurationRoot configuration = config.Build();
                    string rutaTemplate = configuration.GetConnectionString("ruta_template_email");

                    StreamReader reader = System.IO.File.OpenText(rutaTemplate + "notificacion_Transfcreada.html");
                    strBodyEmail = reader.ReadToEnd();
                    reader.Close();


                    if (param_Session != null)
                    {
                        foreach (var parametro in param_Session.Ent_Param)
                        {
                            if (parametro.Nombre == "@@Subject")
                            {
                                Subject = parametro.Valor;

                            } else if (parametro.Nombre == "@@emailTo")
                            {
                                emailTo = parametro.Valor;

                            } else if (parametro.Nombre == "@@email_copy")
                            {
                                email_copy = parametro.Valor;

                            }else if (parametro.Nombre == "@@plataforma")
                            {
                                plataforma = parametro.Valor;

                            }else if (parametro.Nombre == "@@plataforma")
                            {
                                plataforma = parametro.Valor;

                            }else if (parametro.Nombre == "@@montotransfersistema")
                            {
                                montotransfersistema = parametro.Valor;
                            }

                            strBodyEmail = strBodyEmail.Replace(parametro.Nombre, parametro.Valor);
                        }
                    }

                    string img_cuenta_usd = @"<img src=""http://etraders.tech/casillachile/assets/img/etraders/bank_security.jpg"" alt=""Banco Security"" class=""navbar-brand"" width=""100"">";

                    string html_cuenta_usd = @"
                        <div class=""t-gr"" style=""padding:0px 20px; display:grid;"">
                            <label style=""margin-bottom: 0px;"">Tipo de cuenta:&nbsp;&nbsp;<label style=""font-weight: 500;margin-bottom: 0px;"">Cuenta Corriente</label></label>
                            <label style=""margin-bottom: 0px;"">N° de cuenta:&nbsp;&nbsp;<label style=""font-weight: 500;margin-bottom: 0px;"">203133755</label></label>
                            <label style=""margin-bottom: 0px;"">RUT:&nbsp;&nbsp;<label style=""font-weight: 500;margin-bottom: 0px;"">76.041.247-3&nbsp;ETRADERS LTDA</label></label>
                            <label style=""margin-bottom: 0px;"">Moneda:&nbsp;&nbsp;<label style=""font-weight: 500;margin-bottom: 0px;"">Dolares (USD)</label></label>
                            <label style=""margin-bottom: 0px;"">Monto:&nbsp;&nbsp;<label style=""font-weight: 500;margin-bottom: 0px;"">" + montotransfersistema + @"</label></label>
                        </div>";

                    if (plataforma == "TIP_101" || plataforma == "TIP_36")
                    {

                        img_cuenta_usd = @"<img src=""https://etraders.tech/customeraccount/assets/images/BCH-200X200PX.PNG"" alt=""Banco de Chile"" class=""navbar-brand"" width=""100"">";
                        html_cuenta_usd = @"
                        <div class=""t-gr"" style=""padding:0px 20px; display:grid;"">
                            <label style=""margin-bottom: 0px;"">Tipo de cuenta:&nbsp;&nbsp;<label style=""font-weight: 500;margin-bottom: 0px;"">Cuenta Corriente</label></label>
                            <label style=""margin-bottom: 0px;"">N° de cuenta:&nbsp;&nbsp;<label style=""font-weight: 500;margin-bottom: 0px;"">05-901-74505-08</label></label>
                            <label style=""margin-bottom: 0px;"">RUT:&nbsp;&nbsp;<label style=""font-weight: 500;margin-bottom: 0px;"">76.041.247-3&nbsp;E-TRADERS ENCOMIENDAS INTERNACIONALES LIMITADA</label></label>
                            <label style=""margin-bottom: 0px;"">Moneda:&nbsp;&nbsp;<label style=""font-weight: 500;margin-bottom: 0px;"">Dolares (USD)</label></label>
                            <label style=""margin-bottom: 0px;"">Monto:&nbsp;&nbsp;<label style=""font-weight: 500;margin-bottom: 0px;"">" + montotransfersistema + @"</label></label>
                        </div>";

                    }

                    strBodyEmail = strBodyEmail.Replace("@@html_cuenta_usd", html_cuenta_usd);
                    strBodyEmail = strBodyEmail.Replace("@@img_cuenta_usd", img_cuenta_usd);

                    string resultemail = "";

                    resultemail = SendEmailPrincipal(emailTo, Subject, strBodyEmail, email_copy, "", "", "", param_Session);

                    //string strResultSendEmail = SendEmailPersonalizableCC(emailTo, Subject, strBodyEmail, email_copy);

                    result.Status = "Success";
                    result.Message = "OK";
                    result.bodyResult = resultemail;
                    //    new
                    //{
                    //    TokenCredentials = JsonConvert.DeserializeObject<List<Ent_Parametros_Coneccion>>(strResult_Credenciales)
                    //};

                }
                catch (Exception ex)
                {
                    result.Status = "Error";
                    result.Message = ex.Message;
                    result.bodyResult = new
                    {
                    };
                }
            }
            else
            {
                result.Status = "Error";
                result.Message = "Authorization Error!";
                result.bodyResult = new
                {
                };
            }

            return result;
        }

        [HttpPost]
        [Route("SendEmailTransferenciaConfirm")]
        public dynamic SendEmailTransferenciaConfirm(Ent_Parametros_Full param_Session)
        {
            ResultApi result = new ResultApi();
            string Token = Request.Headers.Where(x => x.Key == "Authorization").FirstOrDefault().Value;

            if (Token == "01cfa78ff0fdd910dbb71e501b7d83f8")
            {

                try
                {
                    string emailTo = "";
                    string Subject = "";
                    string strBodyEmail = "";
                    string email_copy = "";

                    var config = new ConfigurationBuilder().SetBasePath(Directory.GetCurrentDirectory()).AddJsonFile("appsettings.json");
                    IConfigurationRoot configuration = config.Build();
                    string rutaTemplate = configuration.GetConnectionString("ruta_template_email");

                    StreamReader reader = System.IO.File.OpenText(rutaTemplate + "notificacion_pago_Transferencia.html");
                    strBodyEmail = reader.ReadToEnd();
                    reader.Close();


                    if (param_Session != null)
                    {
                        foreach (var parametro in param_Session.Ent_Param)
                        {
                            if (parametro.Nombre == "@@Subject")
                            {
                                Subject = parametro.Valor;
                            }

                            if (parametro.Nombre == "@@emailTo")
                            {
                                emailTo = parametro.Valor;
                            }

                            if (parametro.Nombre == "@@email_copy")
                            {
                                email_copy = parametro.Valor;
                            }

                            strBodyEmail = strBodyEmail.Replace(parametro.Nombre, parametro.Valor);
                        }
                    }



                    string resultemail = "";

                    resultemail = SendEmailPrincipal(emailTo, Subject, strBodyEmail, email_copy, "", "", "", param_Session);

                    //string strResultSendEmail = SendEmailPersonalizableCC(emailTo, Subject, strBodyEmail, email_copy);

                    result.Status = "Success";
                    result.Message = "OK";
                    result.bodyResult = resultemail;
                    //    new
                    //{
                    //    TokenCredentials = JsonConvert.DeserializeObject<List<Ent_Parametros_Coneccion>>(strResult_Credenciales)
                    //};

                }
                catch (Exception ex)
                {
                    result.Status = "Error";
                    result.Message = ex.Message;
                    result.bodyResult = new
                    {
                    };
                }
            }
            else
            {
                result.Status = "Error";
                result.Message = "Authorization Error!";
                result.bodyResult = new
                {
                };
            }

            return result;
        }

        [HttpPost]
        [Route("SendEmailPagoEncargo")]
        public dynamic SendEmailPagoEncargo(Ent_Parametros_Full param_Session)
        {
            ResultApi result = new ResultApi();
            string Token = Request.Headers.Where(x => x.Key == "Authorization").FirstOrDefault().Value;

            if (Token == "01cfa78ff0fdd910dbb71e501b7d83f8")
            {

                try
                {
                    string emailTo = "";
                    string Subject = "";
                    string strBodyEmail = "";
                    string email_copy = "";

                    var config = new ConfigurationBuilder().SetBasePath(Directory.GetCurrentDirectory()).AddJsonFile("appsettings.json");
                    IConfigurationRoot configuration = config.Build();
                    string rutaTemplate = configuration.GetConnectionString("ruta_template_email");

                    StreamReader reader = System.IO.File.OpenText(rutaTemplate + "email_pago_conf_compra.html");
                    strBodyEmail = reader.ReadToEnd();
                    reader.Close();


                    if (param_Session != null)
                    {
                        foreach (var parametro in param_Session.Ent_Param)
                        {
                            if (parametro.Nombre == "@@Subject")
                            {
                                Subject = parametro.Valor;
                            }

                            if (parametro.Nombre == "@@emailTo")
                            {
                                emailTo = parametro.Valor;
                            }

                            if (parametro.Nombre == "@@email_copy")
                            {
                                email_copy = parametro.Valor;
                            }

                            strBodyEmail = strBodyEmail.Replace(parametro.Nombre, parametro.Valor);
                        }
                    }



                    string resultemail = "";

                    resultemail = SendEmailPrincipal(emailTo, Subject, strBodyEmail, email_copy, "", "", "", param_Session);

                    //string strResultSendEmail = SendEmailPersonalizableCC(emailTo, Subject, strBodyEmail, email_copy);

                    result.Status = "Success";
                    result.Message = "OK";
                    result.bodyResult = resultemail;
                    //    new
                    //{
                    //    TokenCredentials = JsonConvert.DeserializeObject<List<Ent_Parametros_Coneccion>>(strResult_Credenciales)
                    //};

                }
                catch (Exception ex)
                {
                    result.Status = "Error";
                    result.Message = ex.Message;
                    result.bodyResult = new
                    {
                    };
                }
            }
            else
            {
                result.Status = "Error";
                result.Message = "Authorization Error!";
                result.bodyResult = new
                {
                };
            }

            return result;
        }

        [HttpPost]
        [Route("SendEmailDespachoManual")]
        public dynamic SendEmailDespachoManual(Ent_Parametros_Full param_Session)
        {
            ResultApi result = new ResultApi();
            string Token = Request.Headers.Where(x => x.Key == "Authorization").FirstOrDefault().Value;

            if (Token == "01cfa78ff0fdd910dbb71e501b7d83f8")
            {

                try
                {
                    string emailTo = "";
                    string Subject = "";
                    string strBodyEmail = "";
                    string email_copy = "";

                    var config = new ConfigurationBuilder().SetBasePath(Directory.GetCurrentDirectory()).AddJsonFile("appsettings.json");
                    IConfigurationRoot configuration = config.Build();
                    string rutaTemplate = configuration.GetConnectionString("ruta_template_email");

                    StreamReader reader = System.IO.File.OpenText(rutaTemplate + "notificacion_despacho_manual.html");
                    strBodyEmail = reader.ReadToEnd();
                    reader.Close();


                    if (param_Session != null)
                    {
                        foreach (var parametro in param_Session.Ent_Param)
                        {
                            if (parametro.Nombre == "@@Subject")
                            {
                                Subject = parametro.Valor;
                            }

                            if (parametro.Nombre == "@@emailTo")
                            {
                                emailTo = parametro.Valor;
                            }

                            if (parametro.Nombre == "@@email_copy")
                            {
                                email_copy = parametro.Valor;
                            }

                            strBodyEmail = strBodyEmail.Replace(parametro.Nombre, parametro.Valor);
                        }
                    }


                    string resultemail = "";

                    resultemail = SendEmailPrincipal(emailTo, Subject, strBodyEmail, email_copy, "", "", "", param_Session);

                    //string strResultSendEmail = SendEmailPersonalizableCC(emailTo, Subject, strBodyEmail, email_copy);

                    result.Status = "Success";
                    result.Message = "OK";
                    result.bodyResult = resultemail;
                    //    new
                    //{
                    //    TokenCredentials = JsonConvert.DeserializeObject<List<Ent_Parametros_Coneccion>>(strResult_Credenciales)
                    //};
                }
                catch (Exception ex)
                {
                    result.Status = "Error";
                    result.Message = ex.Message;
                    result.bodyResult = new
                    {
                    };
                }
            }
            else
            {
                result.Status = "Error";
                result.Message = "Authorization Error!";
                result.bodyResult = new
                {
                };
            }

            return result;
        }

        [HttpPost]
        [Route("SendEmailPagoRecibido")]
        public dynamic SendEmailPagoRecibido(Ent_Parametros_Full param_Session)
        {
            ResultApi result = new ResultApi();
            string Token = Request.Headers.Where(x => x.Key == "Authorization").FirstOrDefault().Value;

            if (Token == "01cfa78ff0fdd910dbb71e501b7d83f8")
            {

                try
                {
                    string emailTo = "";
                    string Subject = "";
                    string strBodyEmail = "";
                    string email_copy = "";

                    var config = new ConfigurationBuilder().SetBasePath(Directory.GetCurrentDirectory()).AddJsonFile("appsettings.json");
                    IConfigurationRoot configuration = config.Build();
                    string rutaTemplate = configuration.GetConnectionString("ruta_template_email");

                    StreamReader reader = System.IO.File.OpenText(rutaTemplate + "notificacion_pagorecibido.html");
                    strBodyEmail = reader.ReadToEnd();
                    reader.Close();


                    if (param_Session != null)
                    {
                        foreach (var parametro in param_Session.Ent_Param)
                        {
                            if (parametro.Nombre == "@@Subject")
                            {
                                Subject = parametro.Valor;
                            }

                            if (parametro.Nombre == "@@emailTo")
                            {
                                emailTo = parametro.Valor;
                            }

                            if (parametro.Nombre == "@@email_copy")
                            {
                                email_copy = parametro.Valor;
                            }

                            strBodyEmail = strBodyEmail.Replace(parametro.Nombre, parametro.Valor);
                        }
                    }


                    string resultemail = "";

                    resultemail = SendEmailPrincipal(emailTo, Subject, strBodyEmail, email_copy, "", "", "", param_Session);

                    //string strResultSendEmail = SendEmailPersonalizableCC(emailTo, Subject, strBodyEmail, email_copy);

                    result.Status = "Success";
                    result.Message = "OK";
                    result.bodyResult = resultemail;
                    //    new
                    //{
                    //    TokenCredentials = JsonConvert.DeserializeObject<List<Ent_Parametros_Coneccion>>(strResult_Credenciales)
                    //};

                }
                catch (Exception ex)
                {
                    result.Status = "Error";
                    result.Message = ex.Message;
                    result.bodyResult = new
                    {
                    };
                }
            }
            else
            {
                result.Status = "Error";
                result.Message = "Authorization Error!";
                result.bodyResult = new
                {
                };
            }

            return result;
        }

        [HttpPost]
        [Route("SendEmailDespachoEntregado")]
        public dynamic SendEmailDespachoEntregado(Ent_Parametros_Full param_Session)
        {
            ResultApi result = new ResultApi();
            string Token = Request.Headers.Where(x => x.Key == "Authorization").FirstOrDefault().Value;

            if (Token == "01cfa78ff0fdd910dbb71e501b7d83f8")
            {

                try
                {
                    string emailTo = "";
                    string Subject = "";
                    string strBodyEmail = "";
                    string email_copy = "";

                    var config = new ConfigurationBuilder().SetBasePath(Directory.GetCurrentDirectory()).AddJsonFile("appsettings.json");
                    IConfigurationRoot configuration = config.Build();
                    string rutaTemplate = configuration.GetConnectionString("ruta_template_email");

                    StreamReader reader = System.IO.File.OpenText(rutaTemplate + "notificacion_entregafinal.html");
                    strBodyEmail = reader.ReadToEnd();
                    reader.Close();


                    if (param_Session != null)
                    {
                        foreach (var parametro in param_Session.Ent_Param)
                        {
                            if (parametro.Nombre == "@@Subject")
                            {
                                Subject = parametro.Valor;
                            }

                            if (parametro.Nombre == "@@emailTo")
                            {
                                emailTo = parametro.Valor;
                            }

                            if (parametro.Nombre == "@@email_copy")
                            {
                                email_copy = parametro.Valor;
                            }

                            strBodyEmail = strBodyEmail.Replace(parametro.Nombre, parametro.Valor);
                        }
                    }


                    string resultemail = "";

                    resultemail = SendEmailPrincipal(emailTo, Subject, strBodyEmail, email_copy, "", "", "", param_Session);

                    //string strResultSendEmail = SendEmailPersonalizableCC(emailTo, Subject, strBodyEmail, email_copy);

                    result.Status = "Success";
                    result.Message = "OK";
                    result.bodyResult = resultemail;
                    //    new
                    //{
                    //    TokenCredentials = JsonConvert.DeserializeObject<List<Ent_Parametros_Coneccion>>(strResult_Credenciales)
                    //};

                }
                catch (Exception ex)
                {
                    result.Status = "Error";
                    result.Message = ex.Message;
                    result.bodyResult = new
                    {
                    };
                }
            }
            else
            {
                result.Status = "Error";
                result.Message = "Authorization Error!";
                result.bodyResult = new
                {
                };
            }

            return result;
        }

        [HttpPost]
        [Route("SendEmailTransferenciaAnulada")]
        public dynamic SendEmailTransferenciaAnulada(Ent_Parametros_Full param_Session)
        {
            ResultApi result = new ResultApi();
            string Token = Request.Headers.Where(x => x.Key == "Authorization").FirstOrDefault().Value;

            if (Token == "01cfa78ff0fdd910dbb71e501b7d83f8")
            {

                try
                {
                    string emailTo = "";
                    string Subject = "";
                    string strBodyEmail = "";
                    string email_copy = "";

                    var config = new ConfigurationBuilder().SetBasePath(Directory.GetCurrentDirectory()).AddJsonFile("appsettings.json");
                    IConfigurationRoot configuration = config.Build();
                    string rutaTemplate = configuration.GetConnectionString("ruta_template_email");

                    StreamReader reader = System.IO.File.OpenText(rutaTemplate + "notificacion_Baja_Transferencia.html");
                    strBodyEmail = reader.ReadToEnd();
                    reader.Close();


                    if (param_Session != null)
                    {
                        foreach (var parametro in param_Session.Ent_Param)
                        {
                            if (parametro.Nombre == "@@Subject")
                            {
                                Subject = parametro.Valor;
                            }

                            if (parametro.Nombre == "@@emailTo")
                            {
                                emailTo = parametro.Valor;
                            }

                            if (parametro.Nombre == "@@email_copy")
                            {
                                email_copy = parametro.Valor;
                            }

                            strBodyEmail = strBodyEmail.Replace(parametro.Nombre, parametro.Valor);
                        }
                    }


                    string resultemail = "";

                    resultemail = SendEmailPrincipal(emailTo, Subject, strBodyEmail, email_copy, "", "", "", param_Session);

                    //string strResultSendEmail = SendEmailPersonalizableCC(emailTo, Subject, strBodyEmail, email_copy);

                    result.Status = "Success";
                    result.Message = "OK";
                    result.bodyResult = resultemail;
                    //    new
                    //{
                    //    TokenCredentials = JsonConvert.DeserializeObject<List<Ent_Parametros_Coneccion>>(strResult_Credenciales)
                    //};

                }
                catch (Exception ex)
                {
                    result.Status = "Error";
                    result.Message = ex.Message;
                    result.bodyResult = new
                    {
                    };
                }
            }
            else
            {
                result.Status = "Error";
                result.Message = "Authorization Error!";
                result.bodyResult = new
                {
                };
            }

            return result;
        }

        [HttpPost]
        [Route("SendEmailDespachoManualConfirm")]
        public dynamic SendEmailDespachoManualConfirm(Ent_Parametros_Full param_Session)
        {
            ResultApi result = new ResultApi();
            string Token = Request.Headers.Where(x => x.Key == "Authorization").FirstOrDefault().Value;

            if (Token == "01cfa78ff0fdd910dbb71e501b7d83f8")
            {

                try
                {
                    string emailTo = "";
                    string Subject = "";
                    string strBodyEmail = "";
                    string email_copy = "";

                    var config = new ConfigurationBuilder().SetBasePath(Directory.GetCurrentDirectory()).AddJsonFile("appsettings.json");
                    IConfigurationRoot configuration = config.Build();
                    string rutaTemplate = configuration.GetConnectionString("ruta_template_email");

                    StreamReader reader = System.IO.File.OpenText(rutaTemplate + "notificacion_despacho_manual_confirmado.html");
                    strBodyEmail = reader.ReadToEnd();
                    reader.Close();


                    if (param_Session != null)
                    {
                        foreach (var parametro in param_Session.Ent_Param)
                        {
                            if (parametro.Nombre == "@@Subject")
                            {
                                Subject = parametro.Valor;
                            }

                            if (parametro.Nombre == "@@emailTo")
                            {
                                emailTo = parametro.Valor;
                            }

                            if (parametro.Nombre == "@@email_copy")
                            {
                                email_copy = parametro.Valor;
                            }

                            strBodyEmail = strBodyEmail.Replace(parametro.Nombre, parametro.Valor);
                        }
                    }


                    string resultemail = "";

                    resultemail = SendEmailPrincipal(emailTo, Subject, strBodyEmail, email_copy, "", "", "", param_Session);

                    //string strResultSendEmail = SendEmailPersonalizableCC(emailTo, Subject, strBodyEmail, email_copy);

                    result.Status = "Success";
                    result.Message = "OK";
                    result.bodyResult = resultemail;
                    //    new
                    //{
                    //    TokenCredentials = JsonConvert.DeserializeObject<List<Ent_Parametros_Coneccion>>(strResult_Credenciales)
                    //};

                }
                catch (Exception ex)
                {
                    result.Status = "Error";
                    result.Message = ex.Message;
                    result.bodyResult = new
                    {
                    };
                }
            }
            else
            {
                result.Status = "Error";
                result.Message = "Authorization Error!";
                result.bodyResult = new
                {
                };
            }

            return result;
        }

        [HttpPost]
        [Route("SendEmailPersonalizableCasilla")]
        public dynamic SendEmailPersonalizableCasilla(Ent_Parametros_Full param_Session)
        {
            ResultApi result = new ResultApi();
            string Token = Request.Headers.Where(x => x.Key == "Authorization").FirstOrDefault().Value;

            if (Token == "01cfa78ff0fdd910dbb71e501b7d83f8")
            {

                try
                {
                    string emailTo = "";
                    string Subject = "";
                    string strBodyEmail = "";
                    string email_copy = "";
                    string link_1 = "";
                    string link_2 = "";
                    string link_3 = "";

                    string resultemail = "";

                    var config = new ConfigurationBuilder().SetBasePath(Directory.GetCurrentDirectory()).AddJsonFile("appsettings.json");
                    IConfigurationRoot configuration = config.Build();
                    string rutaTemplate = configuration.GetConnectionString("ruta_template_email");

                    StreamReader reader = System.IO.File.OpenText(rutaTemplate + "notificacion_armacorreo.html");
                    strBodyEmail = reader.ReadToEnd();
                    reader.Close();

                    string strBodyReusable  = strBodyEmail;

                    if (param_Session != null)
                    {
                        Ent_Parametros parametros = param_Session.Ent_Param[0];

                        if (!string.IsNullOrEmpty(parametros.Valor))
                        {
                            DataTable dt = JsonConvert.DeserializeObject<DataTable>(parametros.Valor);

                            if (dt.Columns.Contains("@@Subject") && dt.Columns.Contains("@@emailTo") && dt.Columns.Contains("@@email_copy"))
                            {
                                foreach (DataRow row in dt.Rows)
                                {
                                    strBodyReusable = strBodyEmail;
                                    Subject = row["@@Subject"].ToString();
                                    emailTo = row["@@emailTo"].ToString();
                                    email_copy = row["@@email_copy"].ToString();
                                    link_1 = row["@@link_1"].ToString();
                                    link_2 = row["@@link_2"].ToString();
                                    link_3 = row["@@link_3"].ToString();

                                    foreach (DataColumn column in dt.Columns)
                                    {
                                        strBodyReusable = strBodyReusable.Replace(column.ColumnName.ToString(), row[column].ToString());
                                    }

                                    resultemail = SendEmailPrincipal(emailTo, Subject, strBodyReusable, email_copy, link_1, link_2, link_3, param_Session);

                                }
                            }
                        }
                    }

                    result.Status = "Success";
                    result.Message = "OK";
                    result.bodyResult = resultemail;

                }
                catch (Exception ex)
                {
                    result.Status = "Error";
                    result.Message = ex.Message;
                    result.bodyResult = new
                    {
                    };
                }
            }
            else
            {
                result.Status = "Error";
                result.Message = "Authorization Error!";
                result.bodyResult = new
                {
                };
            }

            return result;
        }

        [HttpPost]
        [Route("SendEmailNotificacionDiasRestantes")]
        public dynamic SendEmailNotificacionDiasRestantes(Ent_Parametros_Full param_Session)
        {
            ResultApi result = new ResultApi();
            string Token = Request.Headers.Where(x => x.Key == "Authorization").FirstOrDefault().Value;

            if (Token == "01cfa78ff0fdd910dbb71e501b7d83f8")
            {

                try
                {
                    string emailTo = "";
                    string Subject = "";
                    string strBodyEmail = "";
                    string email_copy = "";
                    string link_1 = "";
                    string link_2 = "";
                    string link_3 = "";

                    var config = new ConfigurationBuilder().SetBasePath(Directory.GetCurrentDirectory()).AddJsonFile("appsettings.json");
                    IConfigurationRoot configuration = config.Build();
                    string rutaTemplate = configuration.GetConnectionString("ruta_template_email");

                    StreamReader reader = System.IO.File.OpenText(rutaTemplate + "notificaion_dias_restantes.html");
                    strBodyEmail = reader.ReadToEnd();
                    reader.Close();


                    if (param_Session != null)
                    {
                        foreach (var parametro in param_Session.Ent_Param)
                        {
                            if (parametro.Nombre == "@@Subject")
                            {
                                Subject = parametro.Valor;
                            }

                            if (parametro.Nombre == "@@emailTo")
                            {
                                emailTo = parametro.Valor;
                            }

                            if (parametro.Nombre == "@@email_copy")
                            {
                                email_copy = parametro.Valor;
                            }

                            if (parametro.Nombre == "@@link_1")
                            {
                                link_1 = parametro.Valor;
                            }

                            if (parametro.Nombre == "@@link_2")
                            {
                                link_2 = parametro.Valor;
                            }

                            if (parametro.Nombre == "@@link_3")
                            {
                                link_3 = parametro.Valor;
                            }

                            strBodyEmail = strBodyEmail.Replace(parametro.Nombre, parametro.Valor);
                        }
                    }


                    string resultemail = "";

                    resultemail = SendEmailPrincipal(emailTo, Subject, strBodyEmail, email_copy, link_1, link_2, link_3, param_Session);

                    result.Status = "Success";
                    result.Message = "OK";
                    result.bodyResult = resultemail;

                }
                catch (Exception ex)
                {
                    result.Status = "Error";
                    result.Message = ex.Message;
                    result.bodyResult = new
                    {
                    };
                }
            }
            else
            {
                result.Status = "Error";
                result.Message = "Authorization Error!";
                result.bodyResult = new
                {
                };
            }

            return result;
        }

        [HttpPost]
        [Route("SendEmailNotificacionOrdenAEREO")]
        public dynamic SendEmailNotificacionOrdenAEREO(Ent_Parametros_Full param_Session)
        {
            ResultApi result = new ResultApi();
            string Token = Request.Headers.Where(x => x.Key == "Authorization").FirstOrDefault().Value;

            if (Token == "01cfa78ff0fdd910dbb71e501b7d83f8")
            {

                try
                {
                    string emailTo = "";
                    string Subject = "";
                    string strBodyEmail = "";
                    string email_copy = "";
                    string link_1 = "";
                    string link_2 = "";
                    string link_3 = "";

                    var config = new ConfigurationBuilder().SetBasePath(Directory.GetCurrentDirectory()).AddJsonFile("appsettings.json");
                    IConfigurationRoot configuration = config.Build();
                    string rutaTemplate = configuration.GetConnectionString("ruta_template_email");

                    StreamReader reader = System.IO.File.OpenText(rutaTemplate + "email_notificar_orden_aereo.html");
                    strBodyEmail = reader.ReadToEnd();
                    reader.Close();


                    if (param_Session != null)
                    {
                        foreach (var parametro in param_Session.Ent_Param)
                        {
                            if (parametro.Nombre == "@@Subject")
                            {
                                Subject = parametro.Valor;
                            }

                            if (parametro.Nombre == "@@emailTo")
                            {
                                emailTo = parametro.Valor;
                            }

                            if (parametro.Nombre == "@@email_copy")
                            {
                                email_copy = parametro.Valor;
                            }

                            if (parametro.Nombre == "@@link_1")
                            {
                                link_1 = parametro.Valor;
                            }

                            if (parametro.Nombre == "@@link_2")
                            {
                                link_2 = parametro.Valor;
                            }

                            if (parametro.Nombre == "@@link_3")
                            {
                                link_3 = parametro.Valor;
                            }

                            strBodyEmail = strBodyEmail.Replace(parametro.Nombre, parametro.Valor);
                        }
                    }


                    string resultemail = "";

                    resultemail = SendEmailPrincipal(emailTo, Subject, strBodyEmail, email_copy, link_1, link_2, link_3, param_Session);

                    result.Status = "Success";
                    result.Message = "OK";
                    result.bodyResult = resultemail;

                }
                catch (Exception ex)
                {
                    result.Status = "Error";
                    result.Message = ex.Message;
                    result.bodyResult = new
                    {
                    };
                }
            }
            else
            {
                result.Status = "Error";
                result.Message = "Authorization Error!";
                result.bodyResult = new
                {
                };
            }

            return result;
        }

        [HttpPost]
        [Route("SendEmailNotificacionOrdenLCL")]
        public dynamic SendEmailNotificacionOrdenLCL(Ent_Parametros_Full param_Session)
        {
            ResultApi result = new ResultApi();
            string Token = Request.Headers.Where(x => x.Key == "Authorization").FirstOrDefault().Value;

            if (Token == "01cfa78ff0fdd910dbb71e501b7d83f8")
            {

                try
                {
                    string emailTo = "";
                    string Subject = "";
                    string strBodyEmail = "";
                    string email_copy = "";
                    string link_1 = "";
                    string link_2 = "";
                    string link_3 = "";

                    var config = new ConfigurationBuilder().SetBasePath(Directory.GetCurrentDirectory()).AddJsonFile("appsettings.json");
                    IConfigurationRoot configuration = config.Build();
                    string rutaTemplate = configuration.GetConnectionString("ruta_template_email");

                    StreamReader reader = System.IO.File.OpenText(rutaTemplate + "email_notificar_orden_lcl.html");
                    strBodyEmail = reader.ReadToEnd();
                    reader.Close();


                    if (param_Session != null)
                    {
                        foreach (var parametro in param_Session.Ent_Param)
                        {
                            if (parametro.Nombre == "@@Subject")
                            {
                                Subject = parametro.Valor;
                            }

                            if (parametro.Nombre == "@@emailTo")
                            {
                                emailTo = parametro.Valor;
                            }

                            if (parametro.Nombre == "@@email_copy")
                            {
                                email_copy = parametro.Valor;
                            }

                            if (parametro.Nombre == "@@link_1")
                            {
                                link_1 = parametro.Valor;
                            }

                            if (parametro.Nombre == "@@link_2")
                            {
                                link_2 = parametro.Valor;
                            }

                            if (parametro.Nombre == "@@link_3")
                            {
                                link_3 = parametro.Valor;
                            }

                            strBodyEmail = strBodyEmail.Replace(parametro.Nombre, parametro.Valor);
                        }
                    }


                    string resultemail = "";

                    resultemail = SendEmailPrincipal(emailTo, Subject, strBodyEmail, email_copy, link_1, link_2, link_3, param_Session);

                    result.Status = "Success";
                    result.Message = "OK";
                    result.bodyResult = resultemail;

                }
                catch (Exception ex)
                {
                    result.Status = "Error";
                    result.Message = ex.Message;
                    result.bodyResult = new
                    {
                    };
                }
            }
            else
            {
                result.Status = "Error";
                result.Message = "Authorization Error!";
                result.bodyResult = new
                {
                };
            }

            return result;
        }

        [HttpPost]
        [Route("SendEmailNotificacionOrden")]
        public dynamic SendEmailNotificacionOrden(Ent_Parametros_Full param_Session)
        {
            ResultApi result = new ResultApi();
            string Token = Request.Headers.Where(x => x.Key == "Authorization").FirstOrDefault().Value;

            if (Token == "01cfa78ff0fdd910dbb71e501b7d83f8")
            {

                try
                {
                    string emailTo = "";
                    string Subject = "";
                    string strBodyEmail = "";
                    string email_copy = "";
                    string link_1 = "";
                    string link_2 = "";
                    string link_3 = "";

                    var config = new ConfigurationBuilder().SetBasePath(Directory.GetCurrentDirectory()).AddJsonFile("appsettings.json");
                    IConfigurationRoot configuration = config.Build();
                    string rutaTemplate = configuration.GetConnectionString("ruta_template_email");

                    StreamReader reader = System.IO.File.OpenText(rutaTemplate + "email_notificar_orden.html");
                    strBodyEmail = reader.ReadToEnd();
                    reader.Close();


                    if (param_Session != null)
                    {
                        foreach (var parametro in param_Session.Ent_Param)
                        {
                            if (parametro.Nombre == "@@Subject")
                            {
                                Subject = parametro.Valor;
                            }

                            if (parametro.Nombre == "@@emailTo")
                            {
                                emailTo = parametro.Valor;
                            }

                            if (parametro.Nombre == "@@email_copy")
                            {
                                email_copy = parametro.Valor;
                            }

                            if (parametro.Nombre == "@@link_1")
                            {
                                link_1 = parametro.Valor;
                            }

                            if (parametro.Nombre == "@@link_2")
                            {
                                link_2 = parametro.Valor;
                            }

                            if (parametro.Nombre == "@@link_3")
                            {
                                link_3 = parametro.Valor;
                            }

                            strBodyEmail = strBodyEmail.Replace(parametro.Nombre, parametro.Valor);
                        }
                    }


                    string resultemail = "";

                    resultemail = SendEmailPrincipal(emailTo, Subject, strBodyEmail, email_copy, link_1, link_2, link_3, param_Session);

                    result.Status = "Success";
                    result.Message = "OK";
                    result.bodyResult = resultemail;

                }
                catch (Exception ex)
                {
                    result.Status = "Error";
                    result.Message = ex.Message;
                    result.bodyResult = new
                    {
                    };
                }
            }
            else
            {
                result.Status = "Error";
                result.Message = "Authorization Error!";
                result.bodyResult = new
                {
                };
            }

            return result;
        }

        [HttpPost]
        [Route("SendEmailSolicitarServicio")]
        public dynamic SendEmailSolicitarServicio(Ent_Parametros_Full param_Session)
        {
            ResultApi result = new ResultApi();
            string Token = Request.Headers.Where(x => x.Key == "Authorization").FirstOrDefault().Value;

            if (Token == "01cfa78ff0fdd910dbb71e501b7d83f8")
            {

                try
                {
                    string emailTo = "";
                    string Subject = "";
                    string strBodyEmail = "";
                    string email_copy = "";

                    var config = new ConfigurationBuilder().SetBasePath(Directory.GetCurrentDirectory()).AddJsonFile("appsettings.json");
                    IConfigurationRoot configuration = config.Build();
                    string rutaTemplate = configuration.GetConnectionString("ruta_template_email");

                    StreamReader reader = System.IO.File.OpenText(rutaTemplate + "notificacion_soli_plataforma.html");
                    strBodyEmail = reader.ReadToEnd();
                    reader.Close();


                    if (param_Session != null)
                    {
                        foreach (var parametro in param_Session.Ent_Param)
                        {
                            if (parametro.Nombre == "@@Subject")
                            {
                                Subject = parametro.Valor;
                            }

                            if (parametro.Nombre == "@@emailTo")
                            {
                                emailTo = parametro.Valor;
                            }

                            if (parametro.Nombre == "@@email_copy")
                            {
                                email_copy = parametro.Valor;
                            }

                            strBodyEmail = strBodyEmail.Replace(parametro.Nombre, parametro.Valor);
                        }
                    }


                    string resultemail = "";

                    resultemail = SendEmailPrincipal(emailTo, Subject, strBodyEmail, email_copy, "", "", "", param_Session);

                    //string strResultSendEmail = SendEmailPersonalizableCC(emailTo, Subject, strBodyEmail, email_copy);

                    result.Status = "Success";
                    result.Message = "OK";
                    result.bodyResult = resultemail;
                    //    new
                    //{
                    //    TokenCredentials = JsonConvert.DeserializeObject<List<Ent_Parametros_Coneccion>>(strResult_Credenciales)
                    //};

                }
                catch (Exception ex)
                {
                    result.Status = "Error";
                    result.Message = ex.Message;
                    result.bodyResult = new
                    {
                    };
                }
            }
            else
            {
                result.Status = "Error";
                result.Message = "Authorization Error!";
                result.bodyResult = new
                {
                };
            }

            return result;
        }


        [HttpPost]
        [Route("SendEmail_SoliCotizacionEncargo")]
        public dynamic SendEmail_SoliCotizacionEncargo(Ent_Parametros_Full param_Session)
        {
            ResultApi result = new ResultApi();
            string Token = Request.Headers.Where(x => x.Key == "Authorization").FirstOrDefault().Value;

            if (Token == "01cfa78ff0fdd910dbb71e501b7d83f8")
            {

                try
                {
                    string emailTo = "";
                    string Subject = "";
                    string strBodyEmail = "";
                    string email_copy = "";

                    var config = new ConfigurationBuilder().SetBasePath(Directory.GetCurrentDirectory()).AddJsonFile("appsettings.json");
                    IConfigurationRoot configuration = config.Build();
                    string rutaTemplate = configuration.GetConnectionString("ruta_template_email");

                    StreamReader reader = System.IO.File.OpenText(rutaTemplate + "notificacion_coti_encargo.html");
                    strBodyEmail = reader.ReadToEnd();
                    reader.Close();


                    if (param_Session != null)
                    {
                        foreach (var parametro in param_Session.Ent_Param)
                        {
                            if (parametro.Nombre == "@@Subject")
                            {
                                Subject = parametro.Valor;
                            }else if (parametro.Nombre == "@@emailTo")
                            {
                                emailTo = parametro.Valor;
                            }else if (parametro.Nombre == "@@email_copy")
                            {
                                email_copy = parametro.Valor;
                            }
                            else
                            {

                            }

                                strBodyEmail = strBodyEmail.Replace(parametro.Nombre, parametro.Valor);
                        }
                    }

                    string resultemail = "";

                    resultemail = SendEmailPrincipal(emailTo, Subject, strBodyEmail, email_copy, "", "", "", param_Session);

                    //string strResultSendEmail = SendEmailPersonalizableCC(emailTo, Subject, strBodyEmail, email_copy);

                    result.Status = "Success";
                    result.Message = "OK";
                    result.bodyResult = resultemail;
                    //    new
                    //{
                    //    TokenCredentials = JsonConvert.DeserializeObject<List<Ent_Parametros_Coneccion>>(strResult_Credenciales)
                    //};

                }
                catch (Exception ex)
                {
                    result.Status = "Error";
                    result.Message = ex.Message;
                    result.bodyResult = new
                    {
                    };
                }
            }
            else
            {
                result.Status = "Error";
                result.Message = "Authorization Error!";
                result.bodyResult = new
                {
                };
            }

            return result;
        }

        [HttpPost]
        [Route("SendEmail_SoliCotizacionMineria")]
        public dynamic SendEmail_SoliCotizacionMineria(Ent_Parametros_Full param_Session)
        {
            ResultApi result = new ResultApi();
            string Token = Request.Headers.Where(x => x.Key == "Authorization").FirstOrDefault().Value;

            if (Token == "01cfa78ff0fdd910dbb71e501b7d83f8")
            {

                try
                {
                    string emailTo = "";
                    string Subject = "";
                    string strBodyEmail = "";
                    string email_copy = "";

                    var config = new ConfigurationBuilder().SetBasePath(Directory.GetCurrentDirectory()).AddJsonFile("appsettings.json");
                    IConfigurationRoot configuration = config.Build();
                    string rutaTemplate = configuration.GetConnectionString("ruta_template_email");

                    StreamReader reader = System.IO.File.OpenText(rutaTemplate + "notificacion_coti_mineria.html");
                    strBodyEmail = reader.ReadToEnd();
                    reader.Close();


                    if (param_Session != null)
                    {
                        foreach (var parametro in param_Session.Ent_Param)
                        {
                            if (parametro.Nombre == "@@Subject")
                            {
                                Subject = parametro.Valor;
                            }

                            if (parametro.Nombre == "@@emailTo")
                            {
                                emailTo = parametro.Valor;
                            }

                            if (parametro.Nombre == "@@email_copy")
                            {
                                email_copy = parametro.Valor;
                            }

                            strBodyEmail = strBodyEmail.Replace(parametro.Nombre, parametro.Valor);
                        }
                    }


                    string resultemail = "";

                    resultemail = SendEmailPrincipal(emailTo, Subject, strBodyEmail, email_copy, "", "", "", param_Session);

                    //string strResultSendEmail = SendEmailPersonalizableCC(emailTo, Subject, strBodyEmail, email_copy);

                    result.Status = "Success";
                    result.Message = "OK";
                    result.bodyResult = resultemail;
                    //    new
                    //{
                    //    TokenCredentials = JsonConvert.DeserializeObject<List<Ent_Parametros_Coneccion>>(strResult_Credenciales)
                    //};

                }
                catch (Exception ex)
                {
                    result.Status = "Error";
                    result.Message = ex.Message;
                    result.bodyResult = new
                    {
                    };
                }
            }
            else
            {
                result.Status = "Error";
                result.Message = "Authorization Error!";
                result.bodyResult = new
                {
                };
            }

            return result;
        }

        [HttpPost]
        [Route("SendEmail_Contacto")]
        public dynamic SendEmail_Contacto(Ent_Parametros_Full param_Session)
        {
            ResultApi result = new ResultApi();
            string Token = Request.Headers.Where(x => x.Key == "Authorization").FirstOrDefault().Value;

            if (Token == "01cfa78ff0fdd910dbb71e501b7d83f8")
            {

                try
                {
                    string emailTo = "";
                    string Subject = "";
                    string strBodyEmail = "";
                    string email_copy = "";

                    if (param_Session != null)
                    {
                        foreach (var parametro in param_Session.Ent_Param)
                        {
                            if (parametro.Nombre == "@@Subject")
                            {
                                Subject = parametro.Valor;
                            }

                            if (parametro.Nombre == "@@emailTo")
                            {
                                emailTo = parametro.Valor;
                            }

                            if (parametro.Nombre == "@@email_copy")
                            {
                                email_copy = parametro.Valor;
                            }

                            if (parametro.Nombre == "@@body")
                            {
                                strBodyEmail = parametro.Valor;
                            }

                        }
                    }




                    string resultemail = "";

                    resultemail = SendEmailPrincipal(emailTo, Subject, strBodyEmail, email_copy, "", "", "", param_Session);

                    //string strResultSendEmail = SendEmailPersonalizableCC(emailTo, Subject, strBodyEmail, email_copy);

                    result.Status = "Success";
                    result.Message = "OK";
                    result.bodyResult = resultemail;
                    //    new
                    //{
                    //    TokenCredentials = JsonConvert.DeserializeObject<List<Ent_Parametros_Coneccion>>(strResult_Credenciales)
                    //};

                }
                catch (Exception ex)
                {
                    result.Status = "Error";
                    result.Message = ex.Message;
                    result.bodyResult = new
                    {
                    };
                }
            }
            else
            {
                result.Status = "Error";
                result.Message = "Authorization Error!";
                result.bodyResult = new
                {
                };
            }

            return result;
        }


        [HttpPost]
        [Route("SendEmail_SoliCreateEncargo")]
        public dynamic SendEmail_SoliCreateEncargo(Ent_Parametros_Full param_Session)
        {
            ResultApi result = new ResultApi();
            string Token = Request.Headers.Where(x => x.Key == "Authorization").FirstOrDefault().Value;

            if (Token == "01cfa78ff0fdd910dbb71e501b7d83f8")
            {

                try
                {
                    string emailTo = "";
                    string Subject = "";
                    string strBodyEmail = "";
                    string email_copy = "";

                    var config = new ConfigurationBuilder().SetBasePath(Directory.GetCurrentDirectory()).AddJsonFile("appsettings.json");
                    IConfigurationRoot configuration = config.Build();
                    string rutaTemplate = configuration.GetConnectionString("ruta_template_email");

                    StreamReader reader = System.IO.File.OpenText(rutaTemplate + "notificacion_create_encargo.html");
                    strBodyEmail = reader.ReadToEnd();
                    reader.Close();


                    if (param_Session != null)
                    {
                        foreach (var parametro in param_Session.Ent_Param)
                        {
                            if (parametro.Nombre == "@@Subject")
                            {
                                Subject = parametro.Valor;
                            }

                            if (parametro.Nombre == "@@emailTo")
                            {
                                emailTo = parametro.Valor;
                            }

                            if (parametro.Nombre == "@@email_copy")
                            {
                                email_copy = parametro.Valor;
                            }

                            strBodyEmail = strBodyEmail.Replace(parametro.Nombre, parametro.Valor);
                        }
                    }




                    string resultemail = "";

                    resultemail = SendEmailPrincipal(emailTo, Subject, strBodyEmail, email_copy, "", "", "", param_Session);

                    //string strResultSendEmail = SendEmailPersonalizableCC(emailTo, Subject, strBodyEmail, email_copy);

                    result.Status = "Success";
                    result.Message = "OK";
                    result.bodyResult = resultemail;
                    //    new
                    //{
                    //    TokenCredentials = JsonConvert.DeserializeObject<List<Ent_Parametros_Coneccion>>(strResult_Credenciales)
                    //};

                }
                catch (Exception ex)
                {
                    result.Status = "Error";
                    result.Message = ex.Message;
                    result.bodyResult = new
                    {
                    };
                }
            }
            else
            {
                result.Status = "Error";
                result.Message = "Authorization Error!";
                result.bodyResult = new
                {
                };
            }

            return result;
        }

        [HttpPost]
        [Route("SendEmailConfirmarAcessoPlataforma")]
        public dynamic SendEmailConfirmarAcessoPlataforma(Ent_Parametros_Full param_Session)
        {
            ResultApi result = new ResultApi();
            string Token = Request.Headers.Where(x => x.Key == "Authorization").FirstOrDefault().Value;

            if (Token == "01cfa78ff0fdd910dbb71e501b7d83f8")
            {

                try
                {
                    string emailTo = "";
                    string Subject = "";
                    string strBodyEmail = "";
                    string email_copy = "";

                    var config = new ConfigurationBuilder().SetBasePath(Directory.GetCurrentDirectory()).AddJsonFile("appsettings.json");
                    IConfigurationRoot configuration = config.Build();
                    string rutaTemplate = configuration.GetConnectionString("ruta_template_email");

                    StreamReader reader = System.IO.File.OpenText(rutaTemplate + "notificacion_confi_plataforma.html");
                    strBodyEmail = reader.ReadToEnd();
                    reader.Close();


                    if (param_Session != null)
                    {
                        foreach (var parametro in param_Session.Ent_Param)
                        {
                            if (parametro.Nombre == "@@Subject")
                            {
                                Subject = parametro.Valor;
                            }

                            if (parametro.Nombre == "@@emailTo")
                            {
                                emailTo = parametro.Valor;
                            }

                            if (parametro.Nombre == "@@email_copy")
                            {
                                email_copy = parametro.Valor;
                            }

                            strBodyEmail = strBodyEmail.Replace(parametro.Nombre, parametro.Valor);
                        }
                    }




                    string resultemail = "";

                    resultemail = SendEmailPrincipal(emailTo, Subject, strBodyEmail, email_copy, "", "", "", param_Session);

                    //string strResultSendEmail = SendEmailPersonalizableCC(emailTo, Subject, strBodyEmail, email_copy);

                    result.Status = "Success";
                    result.Message = "OK";
                    result.bodyResult = resultemail;
                    //    new
                    //{
                    //    TokenCredentials = JsonConvert.DeserializeObject<List<Ent_Parametros_Coneccion>>(strResult_Credenciales)
                    //};

                }
                catch (Exception ex)
                {
                    result.Status = "Error";
                    result.Message = ex.Message;
                    result.bodyResult = new
                    {
                    };
                }
            }
            else
            {
                result.Status = "Error";
                result.Message = "Authorization Error!";
                result.bodyResult = new
                {
                };
            }

            return result;
        }

        [HttpPost]
        [Route("SendEmailChangePassword")]
        public dynamic SendEmailChangePassword(Ent_Parametros_Full param_Session)
        {
            ResultApi result = new ResultApi();
            string Token = Request.Headers.Where(x => x.Key == "Authorization").FirstOrDefault().Value;

            if (Token == "01cfa78ff0fdd910dbb71e501b7d83f8")
            {

                try
                {
                    string emailTo = "";
                    string Subject = "";
                    string strBodyEmail = "";
                    string email_copy = "";

                    var config = new ConfigurationBuilder().SetBasePath(Directory.GetCurrentDirectory()).AddJsonFile("appsettings.json");
                    IConfigurationRoot configuration = config.Build();
                    string rutaTemplate = configuration.GetConnectionString("ruta_template_email");

                    StreamReader reader = System.IO.File.OpenText(rutaTemplate + "notificacion_change_password.html");
                    strBodyEmail = reader.ReadToEnd();
                    reader.Close();


                    if (param_Session != null)
                    {
                        foreach (var parametro in param_Session.Ent_Param)
                        {
                            if (parametro.Nombre == "@@Subject")
                            {
                                Subject = parametro.Valor;
                            }

                            if (parametro.Nombre == "@@emailTo")
                            {
                                emailTo = parametro.Valor;
                            }

                            if (parametro.Nombre == "@@email_copy")
                            {
                                email_copy = parametro.Valor;
                            }

                            strBodyEmail = strBodyEmail.Replace(parametro.Nombre, parametro.Valor);
                        }
                    }

                    string resultemail = "";

                    resultemail = SendEmailPrincipal(emailTo, Subject, strBodyEmail, email_copy, "", "", "", param_Session);

                    //string strResultSendEmail = SendEmailPersonalizableCC(emailTo, Subject, strBodyEmail, email_copy);

                    result.Status = "Success";
                    result.Message = "OK";
                    result.bodyResult = resultemail;
                    //    new
                    //{
                    //    TokenCredentials = JsonConvert.DeserializeObject<List<Ent_Parametros_Coneccion>>(strResult_Credenciales)
                    //};

                }
                catch (Exception ex)
                {
                    result.Status = "Error";
                    result.Message = ex.Message;
                    result.bodyResult = new
                    {
                    };
                }
            }
            else
            {
                result.Status = "Error";
                result.Message = "Authorization Error!";
                result.bodyResult = new
                {
                };
            }

            return result;
        }

        [HttpPost]
        [Route("SendEmailNewClient")]
        public dynamic SendEmailNewClient(Ent_Parametros_Full param_Session)
        {
            ResultApi result = new ResultApi();
            string Token = Request.Headers.Where(x => x.Key == "Authorization").FirstOrDefault().Value;

            if (Token == "01cfa78ff0fdd910dbb71e501b7d83f8")
            {

                try
                {
                    string emailTo = "";
                    string Subject = "";
                    string strBodyEmail = "";
                    string email_copy = "";

                    var config = new ConfigurationBuilder().SetBasePath(Directory.GetCurrentDirectory()).AddJsonFile("appsettings.json");
                    IConfigurationRoot configuration = config.Build();
                    string rutaTemplate = configuration.GetConnectionString("ruta_template_email");

                    StreamReader reader = System.IO.File.OpenText(rutaTemplate + "notificacion_new_client.html");
                    strBodyEmail = reader.ReadToEnd();
                    reader.Close();


                    if (param_Session != null)
                    {
                        foreach (var parametro in param_Session.Ent_Param)
                        {
                            if (parametro.Nombre == "@@Subject")
                            {
                                Subject = parametro.Valor;
                            }

                            if (parametro.Nombre == "@@emailTo")
                            {
                                emailTo = parametro.Valor;
                            }

                            if (parametro.Nombre == "@@email_copy")
                            {
                                email_copy = parametro.Valor;
                            }

                            strBodyEmail = strBodyEmail.Replace(parametro.Nombre, parametro.Valor);
                        }
                    }

                    string resultemail = "";

                    resultemail = SendEmailPrincipal(emailTo, Subject, strBodyEmail, email_copy, "", "", "", param_Session);

                    //string strResultSendEmail = SendEmailPersonalizableCC(emailTo, Subject, strBodyEmail, email_copy);

                    result.Status = "Success";
                    result.Message = "OK";
                    result.bodyResult = resultemail;
                    //    new
                    //{
                    //    TokenCredentials = JsonConvert.DeserializeObject<List<Ent_Parametros_Coneccion>>(strResult_Credenciales)
                    //};

                }
                catch (Exception ex)
                {
                    result.Status = "Error";
                    result.Message = ex.Message;
                    result.bodyResult = new
                    {
                    };
                }
            }
            else
            {
                result.Status = "Error";
                result.Message = "Authorization Error!";
                result.bodyResult = new
                {
                };
            }

            return result;
        }

        [HttpPost]
        [Route("SendEmailIngresoBodega")]
        public dynamic SendEmailIngresoBodega(Ent_Parametros_Full param_Session)
        {
            ResultApi result = new ResultApi();
            string Token = Request.Headers.Where(x => x.Key == "Authorization").FirstOrDefault().Value;

            if (Token == "01cfa78ff0fdd910dbb71e501b7d83f8")
            {

                try
                {
                    string emailTo = "";
                    string Subject = "";
                    string strBodyEmail = "";
                    string email_copy = "";

                    var config = new ConfigurationBuilder().SetBasePath(Directory.GetCurrentDirectory()).AddJsonFile("appsettings.json");
                    IConfigurationRoot configuration = config.Build();
                    string rutaTemplate = configuration.GetConnectionString("ruta_template_email");

                    StreamReader reader = System.IO.File.OpenText(rutaTemplate + "notificacion_ingreso_bodega.html");
                    strBodyEmail = reader.ReadToEnd();
                    reader.Close();


                    if (param_Session != null)
                    {
                        foreach (var parametro in param_Session.Ent_Param)
                        {
                            if (parametro.Nombre == "@@Subject")
                            {
                                Subject = parametro.Valor;
                            }

                            if (parametro.Nombre == "@@emailTo")
                            {
                                emailTo = parametro.Valor;
                            }

                            if (parametro.Nombre == "@@email_copy")
                            {
                                email_copy = parametro.Valor;
                            }

                            strBodyEmail = strBodyEmail.Replace(parametro.Nombre, parametro.Valor);
                        }
                    }

                    string resultemail = "";

                    resultemail = SendEmailPrincipal(emailTo, Subject, strBodyEmail, email_copy, "", "", "", param_Session);

                    //string strResultSendEmail = SendEmailPersonalizableCC(emailTo, Subject, strBodyEmail, email_copy);

                    result.Status = "Success";
                    result.Message = "OK";
                    result.bodyResult = resultemail;
                    //    new
                    //{
                    //    TokenCredentials = JsonConvert.DeserializeObject<List<Ent_Parametros_Coneccion>>(strResult_Credenciales)
                    //};

                }
                catch (Exception ex)
                {
                    result.Status = "Error";
                    result.Message = ex.Message;
                    result.bodyResult = new
                    {
                    };
                }
            }
            else
            {
                result.Status = "Error";
                result.Message = "Authorization Error!";
                result.bodyResult = new
                {
                };
            }

            return result;
        }

        [HttpPost]
        [Route("SendEmailNewClientRegister")]
        public dynamic SendEmailNewClientRegister(Ent_Parametros_Full param_Session)
        {
            ResultApi result = new ResultApi();
            string Token = Request.Headers.Where(x => x.Key == "Authorization").FirstOrDefault().Value;

            if (Token == "01cfa78ff0fdd910dbb71e501b7d83f8")
            {

                try
                {
                    string emailTo = "";
                    string Subject = "";
                    string strBodyEmail = "";
                    string email_copy = "";

                    var config = new ConfigurationBuilder().SetBasePath(Directory.GetCurrentDirectory()).AddJsonFile("appsettings.json");
                    IConfigurationRoot configuration = config.Build();
                    string rutaTemplate = configuration.GetConnectionString("ruta_template_email");

                    StreamReader reader = System.IO.File.OpenText(rutaTemplate + "notificacion_new_client_register.html");
                    strBodyEmail = reader.ReadToEnd();
                    reader.Close();


                    if (param_Session != null)
                    {
                        foreach (var parametro in param_Session.Ent_Param)
                        {
                            if (parametro.Nombre == "@@Subject")
                            {
                                Subject = parametro.Valor;
                            }

                            if (parametro.Nombre == "@@emailTo")
                            {
                                emailTo = parametro.Valor;
                            }

                            if (parametro.Nombre == "@@email_copy")
                            {
                                email_copy = parametro.Valor;
                            }

                            strBodyEmail = strBodyEmail.Replace(parametro.Nombre, parametro.Valor);
                        }
                    }


                    string resultemail = "";

                    resultemail = SendEmailPrincipal(emailTo, Subject, strBodyEmail, email_copy, "", "", "", param_Session);

                    //string strResultSendEmail = SendEmailPersonalizableCC(emailTo, Subject, strBodyEmail, email_copy);

                    result.Status = "Success";
                    result.Message = "OK";
                    result.bodyResult = resultemail;
                    //    new
                    //{
                    //    TokenCredentials = JsonConvert.DeserializeObject<List<Ent_Parametros_Coneccion>>(strResult_Credenciales)
                    //};

                }
                catch (Exception ex)
                {
                    result.Status = "Error";
                    result.Message = ex.Message;
                    result.bodyResult = new
                    {
                    };
                }
            }
            else
            {
                result.Status = "Error";
                result.Message = "Authorization Error!";
                result.bodyResult = new
                {
                };
            }

            return result;
        }

        [HttpPost]
        [Route("SendEmailLiquidacionEncargo")]
        public dynamic SendEmailLiquidacionEncargo(Ent_Parametros_Full param_Session)
        {
            ResultApi result = new ResultApi();
            string Token = Request.Headers.Where(x => x.Key == "Authorization").FirstOrDefault().Value;

            if (Token == "01cfa78ff0fdd910dbb71e501b7d83f8")
            {

                try
                {
                    string emailTo = "";
                    string Subject = "";
                    string strBodyEmail = "";
                    string email_copy = "";

                    var config = new ConfigurationBuilder().SetBasePath(Directory.GetCurrentDirectory()).AddJsonFile("appsettings.json");
                    IConfigurationRoot configuration = config.Build();
                    string rutaTemplate = configuration.GetConnectionString("ruta_template_email");

                    StreamReader reader = System.IO.File.OpenText(rutaTemplate + "notificacion_liquidacion_encargo.html");
                    strBodyEmail = reader.ReadToEnd();
                    reader.Close();


                    if (param_Session != null)
                    {
                        foreach (var parametro in param_Session.Ent_Param)
                        {
                            if (parametro.Nombre == "@@Subject")
                            {
                                Subject = parametro.Valor;
                            }

                            if (parametro.Nombre == "@@emailTo")
                            {
                                emailTo = parametro.Valor;
                            }

                            if (parametro.Nombre == "@@email_copy")
                            {
                                email_copy = parametro.Valor;
                            }

                            strBodyEmail = strBodyEmail.Replace(parametro.Nombre, parametro.Valor);
                        }
                    }

                    string resultemail = "";

                    resultemail = SendEmailPrincipal(emailTo, Subject, strBodyEmail, email_copy, "", "", "", param_Session);

                    //string strResultSendEmail = SendEmailPersonalizableCC(emailTo, Subject, strBodyEmail, email_copy);

                    result.Status = "Success";
                    result.Message = "OK";
                    result.bodyResult = resultemail;
                    //    new
                    //{
                    //    TokenCredentials = JsonConvert.DeserializeObject<List<Ent_Parametros_Coneccion>>(strResult_Credenciales)
                    //};

                }
                catch (Exception ex)
                {
                    result.Status = "Error";
                    result.Message = ex.Message;
                    result.bodyResult = new
                    {
                    };
                }
            }
            else
            {
                result.Status = "Error";
                result.Message = "Authorization Error!";
                result.bodyResult = new
                {
                };
            }

            return result;
        }

        [HttpPost]
        [Route("SendEmailSustentoCargado")]
        public dynamic SendEmailSustentoCargado(Ent_Parametros_Full param_Session)
        {
            ResultApi result = new ResultApi();
            string Token = Request.Headers.Where(x => x.Key == "Authorization").FirstOrDefault().Value;

            if (Token == "01cfa78ff0fdd910dbb71e501b7d83f8")
            {

                try
                {
                    string emailTo = "";
                    string Subject = "";
                    string strBodyEmail = "";
                    string email_copy = "";

                    var config = new ConfigurationBuilder().SetBasePath(Directory.GetCurrentDirectory()).AddJsonFile("appsettings.json");
                    IConfigurationRoot configuration = config.Build();
                    string rutaTemplate = configuration.GetConnectionString("ruta_template_email");

                    StreamReader reader = System.IO.File.OpenText(rutaTemplate + "email_sustento_desembolso.html");
                    strBodyEmail = reader.ReadToEnd();
                    reader.Close();


                    if (param_Session != null)
                    {
                        foreach (var parametro in param_Session.Ent_Param)
                        {
                            if (parametro.Nombre == "@@Subject")
                            {
                                Subject = parametro.Valor;
                            }

                            if (parametro.Nombre == "@@emailTo")
                            {
                                emailTo = parametro.Valor;
                            }

                            if (parametro.Nombre == "@@email_copy")
                            {
                                email_copy = parametro.Valor;
                            }

                            strBodyEmail = strBodyEmail.Replace(parametro.Nombre, parametro.Valor);
                        }
                    }

                    string resultemail = "";

                    resultemail = SendEmailPrincipal(emailTo, Subject, strBodyEmail, email_copy, "", "", "", param_Session);

                    //string strResultSendEmail = SendEmailPersonalizableCC(emailTo, Subject, strBodyEmail, email_copy);

                    result.Status = "Success";
                    result.Message = "OK";
                    result.bodyResult = resultemail;
                    //    new
                    //{
                    //    TokenCredentials = JsonConvert.DeserializeObject<List<Ent_Parametros_Coneccion>>(strResult_Credenciales)
                    //};

                }
                catch (Exception ex)
                {
                    result.Status = "Error";
                    result.Message = ex.Message;
                    result.bodyResult = new
                    {
                    };
                }
            }
            else
            {
                result.Status = "Error";
                result.Message = "Authorization Error!";
                result.bodyResult = new
                {
                };
            }

            return result;
        }

        [HttpPost]
        [Route("SendEmailConfirmarCuenta")]
        public dynamic SendEmailConfirmarCuenta(Ent_Parametros_Full param_Session)
        {
            ResultApi result = new ResultApi();
            string Token = Request.Headers.Where(x => x.Key == "Authorization").FirstOrDefault().Value;

            if (Token == "01cfa78ff0fdd910dbb71e501b7d83f8")
            {

                try
                {
                    string emailTo = "";
                    string Subject = "";
                    string strBodyEmail = "";
                    string email_copy = "";

                    var config = new ConfigurationBuilder().SetBasePath(Directory.GetCurrentDirectory()).AddJsonFile("appsettings.json");
                    IConfigurationRoot configuration = config.Build();
                    string rutaTemplate = configuration.GetConnectionString("ruta_template_email");

                    StreamReader reader = System.IO.File.OpenText(rutaTemplate + "notificacion_confirmar_cuenta.html");
                    strBodyEmail = reader.ReadToEnd();
                    reader.Close();


                    if (param_Session != null)
                    {
                        foreach (var parametro in param_Session.Ent_Param)
                        {
                            if (parametro.Nombre == "@@Subject")
                            {
                                Subject = parametro.Valor;
                            }

                            if (parametro.Nombre == "@@emailTo")
                            {
                                emailTo = parametro.Valor;
                            }

                            if (parametro.Nombre == "@@email_copy")
                            {
                                email_copy = parametro.Valor;
                            }

                            strBodyEmail = strBodyEmail.Replace(parametro.Nombre, parametro.Valor);
                        }
                    }

                    string resultemail = "";

                    resultemail = SendEmailPrincipal(emailTo, Subject, strBodyEmail, email_copy, "", "", "", param_Session);

                    //string strResultSendEmail = SendEmailPersonalizableCC(emailTo, Subject, strBodyEmail, email_copy);

                    result.Status = "Success";
                    result.Message = "OK";
                    result.bodyResult = resultemail;
                    //    new
                    //{
                    //    TokenCredentials = JsonConvert.DeserializeObject<List<Ent_Parametros_Coneccion>>(strResult_Credenciales)
                    //};

                }
                catch (Exception ex)
                {
                    result.Status = "Error";
                    result.Message = ex.Message;
                    result.bodyResult = new
                    {
                    };
                }
            }
            else
            {
                result.Status = "Error";
                result.Message = "Authorization Error!";
                result.bodyResult = new
                {
                };
            }

            return result;
        }

        [HttpPost]
        [Route("SendEmailWrAduana")]
        public dynamic SendEmailWrAduana(Ent_Parametros_Full param_Session)
        {
            ResultApi result = new ResultApi();
            string Token = Request.Headers.Where(x => x.Key == "Authorization").FirstOrDefault().Value;

            if (Token == "01cfa78ff0fdd910dbb71e501b7d83f8")
            {

                try
                {
                    string emailTo = "";
                    string Subject = "";
                    string strBodyEmail = "";
                    string email_copy = "";

                    var config = new ConfigurationBuilder().SetBasePath(Directory.GetCurrentDirectory()).AddJsonFile("appsettings.json");
                    IConfigurationRoot configuration = config.Build();
                    string rutaTemplate = configuration.GetConnectionString("ruta_template_email");

                    StreamReader reader = System.IO.File.OpenText(rutaTemplate + "notificacion_wr_aduana.html");
                    strBodyEmail = reader.ReadToEnd();
                    reader.Close();


                    if (param_Session != null)
                    {
                        foreach (var parametro in param_Session.Ent_Param)
                        {
                            if (parametro.Nombre == "@@Subject")
                            {
                                Subject = parametro.Valor;
                            }

                            if (parametro.Nombre == "@@emailTo")
                            {
                                emailTo = parametro.Valor;
                            }

                            if (parametro.Nombre == "@@email_copy")
                            {
                                email_copy = parametro.Valor;
                            }

                            strBodyEmail = strBodyEmail.Replace(parametro.Nombre, parametro.Valor);
                        }
                    }

                    string resultemail = "";

                    resultemail = SendEmailPrincipal(emailTo, Subject, strBodyEmail, email_copy, "", "", "", param_Session);

                    //string strResultSendEmail = SendEmailPersonalizableCC(emailTo, Subject, strBodyEmail, email_copy);

                    result.Status = "Success";
                    result.Message = "OK";
                    result.bodyResult = resultemail;
                    //    new
                    //{
                    //    TokenCredentials = JsonConvert.DeserializeObject<List<Ent_Parametros_Coneccion>>(strResult_Credenciales)
                    //};

                }
                catch (Exception ex)
                {
                    result.Status = "Error";
                    result.Message = ex.Message;
                    result.bodyResult = new
                    {
                    };
                }
            }
            else
            {
                result.Status = "Error";
                result.Message = "Authorization Error!";
                result.bodyResult = new
                {
                };
            }

            return result;
        }

        [HttpPost]
        [Route("SendEmailAvisoLlegada")]
        public dynamic SendEmailAvisoLlegada(Ent_Parametros_Full param_Session)
        {
            ResultApi result = new ResultApi();
            string Token = Request.Headers.Where(x => x.Key == "Authorization").FirstOrDefault().Value;

            if (Token == "01cfa78ff0fdd910dbb71e501b7d83f8")
            {

                try
                {
                    string emailTo = "";
                    string Subject = "";
                    string strBodyEmail = "";
                    string email_copy = "";

                    var config = new ConfigurationBuilder().SetBasePath(Directory.GetCurrentDirectory()).AddJsonFile("appsettings.json");
                    IConfigurationRoot configuration = config.Build();
                    string rutaTemplate = configuration.GetConnectionString("ruta_template_email");

                    StreamReader reader = System.IO.File.OpenText(rutaTemplate + "email_aviso_llegada.html");
                    strBodyEmail = reader.ReadToEnd();
                    reader.Close();


                    if (param_Session != null)
                    {
                        foreach (var parametro in param_Session.Ent_Param)
                        {
                            if (parametro.Nombre == "@@Subject")
                            {
                                Subject = parametro.Valor;
                            }

                            if (parametro.Nombre == "@@emailTo")
                            {
                                emailTo = parametro.Valor;
                            }

                            if (parametro.Nombre == "@@email_copy")
                            {
                                email_copy = parametro.Valor;
                            }

                            strBodyEmail = strBodyEmail.Replace(parametro.Nombre, parametro.Valor);
                        }
                    }

                    string resultemail = "";

                    resultemail = SendEmailPrincipal(emailTo, Subject, strBodyEmail, email_copy, "", "", "", param_Session);

                    //string strResultSendEmail = SendEmailPersonalizableCC(emailTo, Subject, strBodyEmail, email_copy);

                    result.Status = "Success";
                    result.Message = "OK";
                    result.bodyResult = resultemail;
                    //    new
                    //{
                    //    TokenCredentials = JsonConvert.DeserializeObject<List<Ent_Parametros_Coneccion>>(strResult_Credenciales)
                    //};

                }
                catch (Exception ex)
                {
                    result.Status = "Error";
                    result.Message = ex.Message;
                    result.bodyResult = new
                    {
                    };
                }
            }
            else
            {
                result.Status = "Error";
                result.Message = "Authorization Error!";
                result.bodyResult = new
                {
                };
            }

            return result;
        }

        [HttpPost]
        [Route("SendEmailAvisoLlegada_primero")]
        public dynamic SendEmailAvisoLlegada_primero(Ent_Parametros_Full param_Session)
        {
            ResultApi result = new ResultApi();
            string Token = Request.Headers.Where(x => x.Key == "Authorization").FirstOrDefault().Value;

            if (Token == "01cfa78ff0fdd910dbb71e501b7d83f8")
            {

                try
                {
                    string emailTo = "";
                    string Subject = "";
                    string strBodyEmail = "";
                    string email_copy = "";

                    var config = new ConfigurationBuilder().SetBasePath(Directory.GetCurrentDirectory()).AddJsonFile("appsettings.json");
                    IConfigurationRoot configuration = config.Build();
                    string rutaTemplate = configuration.GetConnectionString("ruta_template_email");

                    StreamReader reader = System.IO.File.OpenText(rutaTemplate + "email_aviso_llegada_1.html");
                    strBodyEmail = reader.ReadToEnd();
                    reader.Close();


                    if (param_Session != null)
                    {
                        foreach (var parametro in param_Session.Ent_Param)
                        {
                            if (parametro.Nombre == "@@Subject")
                            {
                                Subject = parametro.Valor;
                            }

                            if (parametro.Nombre == "@@emailTo")
                            {
                                emailTo = parametro.Valor;
                            }

                            if (parametro.Nombre == "@@email_copy")
                            {
                                email_copy = parametro.Valor;
                            }

                            strBodyEmail = strBodyEmail.Replace(parametro.Nombre, parametro.Valor);
                        }
                    }

                    string resultemail = "";

                    resultemail = SendEmailPrincipal(emailTo, Subject, strBodyEmail, email_copy, "", "", "", param_Session);

                    //string strResultSendEmail = SendEmailPersonalizableCC(emailTo, Subject, strBodyEmail, email_copy);

                    result.Status = "Success";
                    result.Message = "OK";
                    result.bodyResult = resultemail;
                    //    new
                    //{
                    //    TokenCredentials = JsonConvert.DeserializeObject<List<Ent_Parametros_Coneccion>>(strResult_Credenciales)
                    //};

                }
                catch (Exception ex)
                {
                    result.Status = "Error";
                    result.Message = ex.Message;
                    result.bodyResult = new
                    {
                    };
                }
            }
            else
            {
                result.Status = "Error";
                result.Message = "Authorization Error!";
                result.bodyResult = new
                {
                };
            }

            return result;
        }

        [HttpPost]
        [Route("SendEmailLinkPago")]
        public dynamic SendEmailLinkPago(Ent_Parametros_Full param_Session)
        {
            ResultApi result = new ResultApi();
            string Token = Request.Headers.Where(x => x.Key == "Authorization").FirstOrDefault().Value;

            if (Token == "01cfa78ff0fdd910dbb71e501b7d83f8")
            {

                try
                {
                    string emailTo = "";
                    string Subject = "";
                    string strBodyEmail = "";
                    string email_copy = "";

                    var config = new ConfigurationBuilder().SetBasePath(Directory.GetCurrentDirectory()).AddJsonFile("appsettings.json");
                    IConfigurationRoot configuration = config.Build();
                    string rutaTemplate = configuration.GetConnectionString("ruta_template_email");

                    StreamReader reader = System.IO.File.OpenText(rutaTemplate + "email_link_pago.html");
                    strBodyEmail = reader.ReadToEnd();
                    reader.Close();


                    if (param_Session != null)
                    {
                        foreach (var parametro in param_Session.Ent_Param)
                        {
                            if (parametro.Nombre == "@@Subject")
                            {
                                Subject = parametro.Valor;
                            }

                            if (parametro.Nombre == "@@emailTo")
                            {
                                emailTo = parametro.Valor;
                            }

                            if (parametro.Nombre == "@@email_copy")
                            {
                                email_copy = parametro.Valor;
                            }

                            strBodyEmail = strBodyEmail.Replace(parametro.Nombre, parametro.Valor);
                        }
                    }

                    string resultemail = "";

                    resultemail = SendEmailPrincipal(emailTo, Subject, strBodyEmail, email_copy, "", "", "", param_Session);

                    //string strResultSendEmail = SendEmailPersonalizableCC(emailTo, Subject, strBodyEmail, email_copy);

                    result.Status = "Success";
                    result.Message = "OK";
                    result.bodyResult = resultemail;
                    //    new
                    //{
                    //    TokenCredentials = JsonConvert.DeserializeObject<List<Ent_Parametros_Coneccion>>(strResult_Credenciales)
                    //};

                }
                catch (Exception ex)
                {
                    result.Status = "Error";
                    result.Message = ex.Message;
                    result.bodyResult = new
                    {
                    };
                }
            }
            else
            {
                result.Status = "Error";
                result.Message = "Authorization Error!";
                result.bodyResult = new
                {
                };
            }

            return result;
        }

        [HttpPost]
        [Route("SendEmailLinkPagoGeneral")]
        public dynamic SendEmailLinkPagoGeneral(Ent_Parametros_Full param_Session)
        {
            ResultApi result = new ResultApi();
            string Token = Request.Headers.Where(x => x.Key == "Authorization").FirstOrDefault().Value;

            if (Token == "01cfa78ff0fdd910dbb71e501b7d83f8")
            {

                try
                {
                    string emailTo = "";
                    string Subject = "";
                    string strBodyEmail = "";
                    string email_copy = "";

                    var config = new ConfigurationBuilder().SetBasePath(Directory.GetCurrentDirectory()).AddJsonFile("appsettings.json");
                    IConfigurationRoot configuration = config.Build();
                    string rutaTemplate = configuration.GetConnectionString("ruta_template_email");

                    StreamReader reader = System.IO.File.OpenText(rutaTemplate + "email_link_pago_general.html");
                    strBodyEmail = reader.ReadToEnd();
                    reader.Close();


                    if (param_Session != null)
                    {
                        foreach (var parametro in param_Session.Ent_Param)
                        {
                            if (parametro.Nombre == "@@Subject")
                            {
                                Subject = parametro.Valor;
                            }

                            if (parametro.Nombre == "@@emailTo")
                            {
                                emailTo = parametro.Valor;
                            }

                            if (parametro.Nombre == "@@email_copy")
                            {
                                email_copy = parametro.Valor;
                            }

                            strBodyEmail = strBodyEmail.Replace(parametro.Nombre, parametro.Valor);
                        }
                    }

                    string resultemail = "";

                    resultemail = SendEmailPrincipal(emailTo, Subject, strBodyEmail, email_copy, "", "", "", param_Session);

                    //string strResultSendEmail = SendEmailPersonalizableCC(emailTo, Subject, strBodyEmail, email_copy);

                    result.Status = "Success";
                    result.Message = "OK";
                    result.bodyResult = resultemail;
                    //    new
                    //{
                    //    TokenCredentials = JsonConvert.DeserializeObject<List<Ent_Parametros_Coneccion>>(strResult_Credenciales)
                    //};

                }
                catch (Exception ex)
                {
                    result.Status = "Error";
                    result.Message = ex.Message;
                    result.bodyResult = new
                    {
                    };
                }
            }
            else
            {
                result.Status = "Error";
                result.Message = "Authorization Error!";
                result.bodyResult = new
                {
                };
            }

            return result;
        }

        [HttpPost]
        [Route("SendEmailNewClientOrden")]
        public dynamic SendEmailNewClientOrden(Ent_Parametros_Full param_Session)
        {
            ResultApi result = new ResultApi();
            string Token = Request.Headers.Where(x => x.Key == "Authorization").FirstOrDefault().Value;

            if (Token == "01cfa78ff0fdd910dbb71e501b7d83f8")
            {

                try
                {
                    string emailTo = "";
                    string Subject = "";
                    string strBodyEmail = "";
                    string email_copy = "";

                    var config = new ConfigurationBuilder().SetBasePath(Directory.GetCurrentDirectory()).AddJsonFile("appsettings.json");
                    IConfigurationRoot configuration = config.Build();
                    string rutaTemplate = configuration.GetConnectionString("ruta_template_email");

                    StreamReader reader = System.IO.File.OpenText(rutaTemplate + "email_notif_new_client_orden.html");
                    strBodyEmail = reader.ReadToEnd();
                    reader.Close();


                    if (param_Session != null)
                    {
                        foreach (var parametro in param_Session.Ent_Param)
                        {
                            if (parametro.Nombre == "@@Subject")
                            {
                                Subject = parametro.Valor;
                            }

                            if (parametro.Nombre == "@@emailTo")
                            {
                                emailTo = parametro.Valor;
                            }

                            if (parametro.Nombre == "@@email_copy")
                            {
                                email_copy = parametro.Valor;
                            }

                            strBodyEmail = strBodyEmail.Replace(parametro.Nombre, parametro.Valor);
                        }
                    }

                    string resultemail = "";

                    resultemail = SendEmailPrincipal(emailTo, Subject, strBodyEmail, email_copy, "", "", "", param_Session);

                    //string strResultSendEmail = SendEmailPersonalizableCC(emailTo, Subject, strBodyEmail, email_copy);

                    result.Status = "Success";
                    result.Message = "OK";
                    result.bodyResult = resultemail;
                    //    new
                    //{
                    //    TokenCredentials = JsonConvert.DeserializeObject<List<Ent_Parametros_Coneccion>>(strResult_Credenciales)
                    //};

                }
                catch (Exception ex)
                {
                    result.Status = "Error";
                    result.Message = ex.Message;
                    result.bodyResult = new
                    {
                    };
                }
            }
            else
            {
                result.Status = "Error";
                result.Message = "Authorization Error!";
                result.bodyResult = new
                {
                };
            }

            return result;
        }

        [HttpPost]
        [Route("SendEmailPerdidaFlete")]
        public dynamic SendEmailPerdidaFlete(Ent_Parametros_Full param_Session)
        {
            ResultApi result = new ResultApi();
            string Token = Request.Headers.Where(x => x.Key == "Authorization").FirstOrDefault().Value;

            if (Token == "01cfa78ff0fdd910dbb71e501b7d83f8")
            {

                try
                {
                    string emailTo = "";
                    string Subject = "";
                    string strBodyEmail = "";
                    string email_copy = "";

                    var config = new ConfigurationBuilder().SetBasePath(Directory.GetCurrentDirectory()).AddJsonFile("appsettings.json");
                    IConfigurationRoot configuration = config.Build();
                    string rutaTemplate = configuration.GetConnectionString("ruta_template_email");

                    StreamReader reader = System.IO.File.OpenText(rutaTemplate + "email_notif_peso_perdida.html");
                    strBodyEmail = reader.ReadToEnd();
                    reader.Close();


                    if (param_Session != null)
                    {
                        foreach (var parametro in param_Session.Ent_Param)
                        {
                            if (parametro.Nombre == "@@Subject")
                            {
                                Subject = parametro.Valor;
                            }

                            if (parametro.Nombre == "@@emailTo")
                            {
                                emailTo = parametro.Valor;
                            }

                            if (parametro.Nombre == "@@email_copy")
                            {
                                email_copy = parametro.Valor;
                            }

                            strBodyEmail = strBodyEmail.Replace(parametro.Nombre, parametro.Valor);
                        }
                    }

                    string resultemail = "";

                    resultemail = SendEmailPrincipal(emailTo, Subject, strBodyEmail, email_copy, "", "", "", param_Session);

                    //string strResultSendEmail = SendEmailPersonalizableCC(emailTo, Subject, strBodyEmail, email_copy);

                    result.Status = "Success";
                    result.Message = "OK";
                    result.bodyResult = resultemail;
                    //    new
                    //{
                    //    TokenCredentials = JsonConvert.DeserializeObject<List<Ent_Parametros_Coneccion>>(strResult_Credenciales)
                    //};

                }
                catch (Exception ex)
                {
                    result.Status = "Error";
                    result.Message = ex.Message;
                    result.bodyResult = new
                    {
                    };
                }
            }
            else
            {
                result.Status = "Error";
                result.Message = "Authorization Error!";
                result.bodyResult = new
                {
                };
            }

            return result;
        }
        [HttpPost]
        [Route("SendEmailAvisoTransbordo")]
        public dynamic SendEmailAvisoTransbordo(Ent_Parametros_Full param_Session)
        {
            ResultApi result = new ResultApi();
            string Token = Request.Headers.Where(x => x.Key == "Authorization").FirstOrDefault().Value;

            if (Token == "01cfa78ff0fdd910dbb71e501b7d83f8")
            {

                try
                {
                    string emailTo = "";
                    string Subject = "";
                    string strBodyEmail = "";
                    string email_copy = "";
                    string email_copy_oculta = "";

                    var config = new ConfigurationBuilder().SetBasePath(Directory.GetCurrentDirectory()).AddJsonFile("appsettings.json");
                    IConfigurationRoot configuration = config.Build();
                    string rutaTemplate = configuration.GetConnectionString("ruta_template_email");

                    StreamReader reader = System.IO.File.OpenText(rutaTemplate + "email_aviso_transbordo.html");
                    strBodyEmail = reader.ReadToEnd();
                    reader.Close();


                    if (param_Session != null)
                    {
                        foreach (var parametro in param_Session.Ent_Param)
                        {
                            if (parametro.Nombre == "@@Subject")
                            {
                                Subject = parametro.Valor;
                            }

                            if (parametro.Nombre == "@@emailTo")
                            {
                                emailTo = parametro.Valor;
                            }

                            if (parametro.Nombre == "@@email_copy")
                            {
                                email_copy = parametro.Valor;
                            }

                            if (parametro.Nombre == "@@email_copy_oculta")
                            {
                                email_copy_oculta = parametro.Valor;
                            }

                            strBodyEmail = strBodyEmail.Replace(parametro.Nombre, parametro.Valor);
                        }
                    }

                    string resultemail = "";

                    resultemail = SendEmailPrincipal(emailTo, Subject, strBodyEmail, email_copy, "", "", "", param_Session);

                    //string strResultSendEmail = SendEmailPersonalizableCC(emailTo, Subject, strBodyEmail, email_copy);

                    result.Status = "Success";
                    result.Message = "OK";
                    result.bodyResult = resultemail;
                    //    new
                    //{
                    //    TokenCredentials = JsonConvert.DeserializeObject<List<Ent_Parametros_Coneccion>>(strResult_Credenciales)
                    //};

                }
                catch (Exception ex)
                {
                    result.Status = "Error";
                    result.Message = ex.Message;
                    result.bodyResult = new
                    {
                    };
                }
            }
            else
            {
                result.Status = "Error";
                result.Message = "Authorization Error!";
                result.bodyResult = new
                {
                };
            }

            return result;
        }
        [HttpPost]
        [Route("SendEmailAvisoArribo")]
        public dynamic SendEmailAvisoArribo(Ent_Parametros_Full param_Session)
        {
            ResultApi result = new ResultApi();
            string Token = Request.Headers.Where(x => x.Key == "Authorization").FirstOrDefault().Value;

            if (Token == "01cfa78ff0fdd910dbb71e501b7d83f8")
            {

                try
                {
                    string emailTo = "";
                    string Subject = "";
                    string strBodyEmail = "";
                    string email_copy = "";
                    string email_copy_oculta = "";

                    var config = new ConfigurationBuilder().SetBasePath(Directory.GetCurrentDirectory()).AddJsonFile("appsettings.json");
                    IConfigurationRoot configuration = config.Build();
                    string rutaTemplate = configuration.GetConnectionString("ruta_template_email");

                    StreamReader reader = System.IO.File.OpenText(rutaTemplate + "email_aviso_arribo.html");
                    strBodyEmail = reader.ReadToEnd();
                    reader.Close();


                    if (param_Session != null)
                    {
                        foreach (var parametro in param_Session.Ent_Param)
                        {
                            if (parametro.Nombre == "@@Subject")
                            {
                                Subject = parametro.Valor;
                            }

                            if (parametro.Nombre == "@@emailTo")
                            {
                                emailTo = parametro.Valor;
                            }

                            if (parametro.Nombre == "@@email_copy")
                            {
                                email_copy = parametro.Valor;
                            }

                            if (parametro.Nombre == "@@email_copy_oculta")
                            {
                                email_copy_oculta = parametro.Valor;
                            }

                            strBodyEmail = strBodyEmail.Replace(parametro.Nombre, parametro.Valor);
                        }
                    }

                    string resultemail = "";

                    resultemail = SendEmailPrincipal(emailTo, Subject, strBodyEmail, email_copy, "", "", "", param_Session);

                    //string strResultSendEmail = SendEmailPersonalizableCC(emailTo, Subject, strBodyEmail, email_copy);

                    result.Status = "Success";
                    result.Message = "OK";
                    result.bodyResult = resultemail;
                    //    new
                    //{
                    //    TokenCredentials = JsonConvert.DeserializeObject<List<Ent_Parametros_Coneccion>>(strResult_Credenciales)
                    //};

                }
                catch (Exception ex)
                {
                    result.Status = "Error";
                    result.Message = ex.Message;
                    result.bodyResult = new
                    {
                    };
                }
            }
            else
            {
                result.Status = "Error";
                result.Message = "Authorization Error!";
                result.bodyResult = new
                {
                };
            }

            return result;
        }

        [HttpPost]
        [Route("SendEmailAvisoZarpe")]
        public dynamic SendEmailAvisoZarpe(Ent_Parametros_Full param_Session)
        {
            ResultApi result = new ResultApi();
            string Token = Request.Headers.Where(x => x.Key == "Authorization").FirstOrDefault().Value;

            if (Token == "01cfa78ff0fdd910dbb71e501b7d83f8")
            {

                try
                {
                    string emailTo = "";
                    string Subject = "";
                    string strBodyEmail = "";
                    string email_copy = "";
                    string email_copy_oculta = "";

                    var config = new ConfigurationBuilder().SetBasePath(Directory.GetCurrentDirectory()).AddJsonFile("appsettings.json");
                    IConfigurationRoot configuration = config.Build();
                    string rutaTemplate = configuration.GetConnectionString("ruta_template_email");

                    StreamReader reader = System.IO.File.OpenText(rutaTemplate + "email_aviso_zarpe.html");
                    strBodyEmail = reader.ReadToEnd();
                    reader.Close();


                    if (param_Session != null)
                    {
                        foreach (var parametro in param_Session.Ent_Param)
                        {
                            if (parametro.Nombre == "@@Subject")
                            {
                                Subject = parametro.Valor;
                            }

                            if (parametro.Nombre == "@@emailTo")
                            {
                                emailTo = parametro.Valor;
                            }

                            if (parametro.Nombre == "@@email_copy")
                            {
                                email_copy = parametro.Valor;
                            }

                            if (parametro.Nombre == "@@email_copy_oculta")
                            {
                                email_copy_oculta = parametro.Valor;
                            }

                            strBodyEmail = strBodyEmail.Replace(parametro.Nombre, parametro.Valor);
                        }
                    }

                    string resultemail = "";

                    resultemail = SendEmailPrincipal(emailTo, Subject, strBodyEmail, email_copy,  "", "", "", param_Session);

                    //string strResultSendEmail = SendEmailPersonalizableCC(emailTo, Subject, strBodyEmail, email_copy);

                    result.Status = "Success";
                    result.Message = "OK";
                    result.bodyResult = resultemail;
                    //    new
                    //{
                    //    TokenCredentials = JsonConvert.DeserializeObject<List<Ent_Parametros_Coneccion>>(strResult_Credenciales)
                    //};

                }
                catch (Exception ex)
                {
                    result.Status = "Error";
                    result.Message = ex.Message;
                    result.bodyResult = new
                    {
                    };
                }
            }
            else
            {
                result.Status = "Error";
                result.Message = "Authorization Error!";
                result.bodyResult = new
                {
                };
            }

            return result;
        }

        [HttpPost]
        [Route("SendEmailObservaciones")]
        public dynamic SendEmailObservaciones(Ent_Parametros_Full param_Session)
        {
            ResultApi result = new ResultApi();
            string Token = Request.Headers.Where(x => x.Key == "Authorization").FirstOrDefault().Value;

            if (Token == "01cfa78ff0fdd910dbb71e501b7d83f8")
            {

                try
                {
                    string emailTo = "";
                    string Subject = "";
                    string strBodyEmail = "";
                    string email_copy = "";


                    List<Ent_Parametros> ListInfoCuenta = new List<Ent_Parametros>
                    {
                        new Ent_Parametros("usuario_excluido", param_Session.Ent_Param[0].Valor),
                        new Ent_Parametros("agrupador", param_Session.Ent_Param[1].Valor)
                    };

                    Ent_Parametros_Full parametros_Full = new Ent_Parametros_Full();
                    parametros_Full.Ent_Param = ListInfoCuenta;
                    parametros_Full.Ent_Cone = param_Session.Ent_Cone;

                    ResultApi resultado = GetUsuariosAgrupadorServicios(parametros_Full);
                    DataTable dt = JsonConvert.DeserializeObject<DataTable>(resultado.bodyResult.ToString());

                    if (dt.Rows.Count > 0)
                    {
                        emailTo = dt.Rows[0]["Email"].ToString();

                        if (dt.Rows.Count > 1)
                        {

                            email_copy = dt.Rows[1]["Email"].ToString();

                        }

                        var config = new ConfigurationBuilder().SetBasePath(Directory.GetCurrentDirectory()).AddJsonFile("appsettings.json");
                        IConfigurationRoot configuration = config.Build();
                        string rutaTemplate = configuration.GetConnectionString("ruta_template_email");

                        StreamReader reader = System.IO.File.OpenText(rutaTemplate + "email_observaciones.html");
                        strBodyEmail = reader.ReadToEnd();
                        reader.Close();


                        if (param_Session != null)
                        {
                            foreach (var parametro in param_Session.Ent_Param)
                            {
                                if (parametro.Nombre == "@@Subject")
                                {
                                    Subject = parametro.Valor;
                                }

                                strBodyEmail = strBodyEmail.Replace(parametro.Nombre, parametro.Valor);
                            }
                        }

                        string resultemail = "";

                        resultemail = SendEmailPrincipal(emailTo, Subject, strBodyEmail, email_copy, "", "", "", param_Session);

                        //string strResultSendEmail = SendEmailPersonalizableCC(emailTo, Subject, strBodyEmail, email_copy);

                        result.Status = "Success";
                        result.Message = "OK";
                        result.bodyResult = resultemail;
                        //    new
                        //{
                        //    TokenCredentials = JsonConvert.DeserializeObject<List<Ent_Parametros_Coneccion>>(strResult_Credenciales)
                        //};

                    }
                    else
                    {

                    }

                }
                catch (Exception ex)
                {
                    result.Status = "Error";
                    result.Message = ex.Message;
                    result.bodyResult = new
                    {
                    };
                }
            }
            else
            {
                result.Status = "Error";
                result.Message = "Authorization Error!";
                result.bodyResult = new
                {
                };
            }

            return result;
        }

        [HttpPost]
        [Route("SendEmailWRIncluidos")]
        public dynamic SendEmailWRIncluidos(Ent_Parametros_Full param_Session)
        {
            ResultApi result = new ResultApi();
            string Token = Request.Headers.Where(x => x.Key == "Authorization").FirstOrDefault().Value;

            if (Token == "01cfa78ff0fdd910dbb71e501b7d83f8")
            {

                try
                {

                    var config = new ConfigurationBuilder().SetBasePath(Directory.GetCurrentDirectory()).AddJsonFile("appsettings.json");
                    IConfigurationRoot configuration = config.Build();
                    string rutaTemplate = configuration.GetConnectionString("ruta_template_email");
                    string resultemail = "";
                    string emailTo = "";
                    string Subject = "";
                    string strBodyEmail = "";
                    string email_copy = "";
                    string html_wr = "";
                    string wr_confirmar = "";
                    string nombre_cli = "";


                    List<Ent_Parametros> ListInfoCuenta = new List<Ent_Parametros>
                    {
                        new Ent_Parametros("cod_embarqueP", param_Session.Ent_Param[0].Valor)
                    };

                    Ent_Parametros_Full parametros_Full = new Ent_Parametros_Full();
                    parametros_Full.Ent_Param = ListInfoCuenta;
                    parametros_Full.Ent_Cone = param_Session.Ent_Cone;

                    for (int i = 0; i <500; i++)
                    {

                        ResultApi resultado = Get_InfoNotifWRIncluidos(parametros_Full);
                        DataTable dt = JsonConvert.DeserializeObject<DataTable>(resultado.bodyResult.ToString());

                        if (dt.Rows.Count > 0)
                        {
                            html_wr = "";
                            wr_confirmar = "";
                            Subject = dt.Rows[0]["asunto"].ToString();                            
                            emailTo = dt.Rows[0]["emaildir"].ToString();
                            nombre_cli = dt.Rows[0]["Nombre_cli"].ToString();
                            email_copy = dt.Rows[0]["email_copy"].ToString();



                            for (int j = 0; j < dt.Rows.Count; j++) {

                                wr_confirmar += dt.Rows[j][3].ToString()+",";

                                html_wr += "<tr>";
                                html_wr += "     <td colspan=\"3\" style=\"font-size: 14px; color: #000000;text-align:left;width: 30%;border-style: solid;border-width: 1px;border-color: #c3c3c3;\">" + dt.Rows[j][3].ToString() + "</td>";
                                html_wr += "     <td colspan=\"3\" style=\"font-size: 14px; color: #000000;text-align:left;width: 30%;border-style: solid;border-width: 1px;border-color: #c3c3c3;\">" + dt.Rows[j][13].ToString() + "</td>";
                                html_wr += "     <td colspan=\"3\" style=\"font-size: 14px; color: #000000;text-align:left;width: 30%;border-style: solid;border-width: 1px;border-color: #c3c3c3;\">" + dt.Rows[j][4].ToString() + "</td>";
                                html_wr += "     <td colspan=\"3\" style=\"font-size: 14px; color: #000000;text-align:left;width: 30%;border-style: solid;border-width: 1px;border-color: #c3c3c3;\">" + dt.Rows[j][5].ToString() + "</td>";
                                html_wr += "</tr>";


                            }


                            StreamReader reader = System.IO.File.OpenText(rutaTemplate + dt.Rows[0]["template"].ToString()+".html");
                            strBodyEmail = reader.ReadToEnd();
                            reader.Close();

                            strBodyEmail = strBodyEmail.Replace("@@customername", nombre_cli);
                            strBodyEmail = strBodyEmail.Replace("@@codembpadre", dt.Rows[0]["cod_embarqueP"].ToString());
                            strBodyEmail = strBodyEmail.Replace("@@tipoembarque", dt.Rows[0]["Descrip_TipoEmb"].ToString());
                            strBodyEmail = strBodyEmail.Replace("@@recibostd", html_wr);



                            resultemail = SendEmailPrincipal(emailTo, Subject, strBodyEmail, email_copy, "", "", "", param_Session);

                            if (resultemail == "")
                            {
                                List<Ent_Parametros> ListParamConfirmar = new List<Ent_Parametros>
                                {
                                    new Ent_Parametros("cod_number", wr_confirmar),
                                    new Ent_Parametros("cod_tipo_noti", "CTN002")
                                };

                                Ent_Parametros_Full parametros_Full_confirmar = new Ent_Parametros_Full();
                                parametros_Full_confirmar.Ent_Param = ListParamConfirmar;
                                parametros_Full_confirmar.Ent_Cone = param_Session.Ent_Cone;

                                confirm_notifi_email_Casilla(parametros_Full_confirmar);
                            }

                        }
                        else
                        {
                            break;
                        }

                    }

                    //string strResultSendEmail = SendEmailPersonalizableCC(emailTo, Subject, strBodyEmail, email_copy);

                    result.Status = "Success";
                    result.Message = "OK";
                    result.bodyResult = resultemail;
                    //    new
                    //{
                    //    TokenCredentials = JsonConvert.DeserializeObject<List<Ent_Parametros_Coneccion>>(strResult_Credenciales)
                    //};

                }
                catch (Exception ex)
                {
                    result.Status = "Error";
                    result.Message = ex.Message;
                    result.bodyResult = new
                    {
                    };
                }
            }
            else
            {
                result.Status = "Error";
                result.Message = "Authorization Error!";
                result.bodyResult = new
                {
                };
            }

            return result;
        }

        [HttpPost]
        [Route("GetUsuariosAgrupadorServicios")]
        public dynamic GetUsuariosAgrupadorServicios(Ent_Parametros_Full parametros_full)
        {
            ResultApi result = new ResultApi();
            try
            {
                DataTable dt_result = Db_Access.Listar("sp_GetUsuariosAgrupadorServicios", parametros_full.Ent_Param, parametros_full.Ent_Cone);
                string str_result_1 = JsonConvert.SerializeObject(dt_result);

                result.Status = "Success";
                result.Message = "OK";
                result.bodyResult = str_result_1;
               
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

        public dynamic Get_InfoNotifWRIncluidos(Ent_Parametros_Full parametros_full)
        {
            ResultApi result = new ResultApi();
            try
            {
                DataTable dt_result = Db_Access.Listar("sp_Get_InfoNotifWRIncluidos", parametros_full.Ent_Param, parametros_full.Ent_Cone);
                string str_result_1 = JsonConvert.SerializeObject(dt_result);

                result.Status = "Success";
                result.Message = "OK";
                result.bodyResult = str_result_1;
               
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

        public dynamic confirm_notifi_email_Casilla(Ent_Parametros_Full parametros_full)
        {
            ResultApi result = new ResultApi();
            try
            {
                DataTable dt_result = Db_Access.Listar("sp_confirm_notifi_email_Casilla", parametros_full.Ent_Param, parametros_full.Ent_Cone);
                string str_result_1 = JsonConvert.SerializeObject(dt_result);

                result.Status = "Success";
                result.Message = "OK";
                result.bodyResult = str_result_1;
               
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
        [HttpPost]
        [Route("SendEmailTrazabilidad")]
        public dynamic SendEmailTrazabilidad(Ent_Parametros_Full param_Session)
        {
            ResultApi result = new ResultApi();
            string Token = Request.Headers.Where(x => x.Key == "Authorization").FirstOrDefault().Value;

            if (Token == "01cfa78ff0fdd910dbb71e501b7d83f8")
            {

                try
                {
                    string emailTo = "";
                    string Subject = "";
                    string strBodyEmail = "";
                    string email_copy = "";
                    string email_copy_oculta = "";

                    var config = new ConfigurationBuilder().SetBasePath(Directory.GetCurrentDirectory()).AddJsonFile("appsettings.json");
                    IConfigurationRoot configuration = config.Build();
                    string rutaTemplate = configuration.GetConnectionString("ruta_template_email");

                    StreamReader reader = System.IO.File.OpenText(rutaTemplate + "email_aviso_tracking.html");
                    strBodyEmail = reader.ReadToEnd();
                    reader.Close();


                    if (param_Session != null)
                    {
                        foreach (var parametro in param_Session.Ent_Param)
                        {
                            if (parametro.Nombre == "@@Subject")
                            {
                                Subject = parametro.Valor;
                            }

                            if (parametro.Nombre == "@@emailTo")
                            {
                                emailTo = parametro.Valor;
                            }

                            if (parametro.Nombre == "@@email_copy")
                            {
                                email_copy = parametro.Valor;
                            }

                            if (parametro.Nombre == "@@email_copy_oculta")
                            {
                                email_copy_oculta = parametro.Valor;
                            }

                            strBodyEmail = strBodyEmail.Replace(parametro.Nombre, parametro.Valor);
                        }
                    }

                    string resultemail = "";

                    resultemail = SendEmailPrincipal(emailTo, Subject, strBodyEmail, email_copy,  "", "", "", param_Session);

                    //string strResultSendEmail = SendEmailPersonalizableCC(emailTo, Subject, strBodyEmail, email_copy);

                    result.Status = "Success";
                    result.Message = "OK";
                    result.bodyResult = resultemail;
                    //    new
                    //{
                    //    TokenCredentials = JsonConvert.DeserializeObject<List<Ent_Parametros_Coneccion>>(strResult_Credenciales)
                    //};

                }
                catch (Exception ex)
                {
                    result.Status = "Error";
                    result.Message = ex.Message;
                    result.bodyResult = new
                    {
                    };
                }
            }
            else
            {
                result.Status = "Error";
                result.Message = "Authorization Error!";
                result.bodyResult = new
                {
                };
            }

            return result;
        }

        [HttpPost]
        [Route("SendEmail_SoliValidacion")]
        public dynamic SendEmail_SoliValidacion(Ent_Parametros_Full param_Session)
        {
            ResultApi result = new ResultApi();
            string Token = Request.Headers.Where(x => x.Key == "Authorization").FirstOrDefault().Value;

            if (Token == "01cfa78ff0fdd910dbb71e501b7d83f8")
            {

                try
                {
                    string emailTo = "";
                    string Subject = "";
                    string strBodyEmail = "";
                    string email_copy = "";

                    var config = new ConfigurationBuilder().SetBasePath(Directory.GetCurrentDirectory()).AddJsonFile("appsettings.json");
                    IConfigurationRoot configuration = config.Build();
                    string rutaTemplate = configuration.GetConnectionString("ruta_template_email");

                    StreamReader reader = System.IO.File.OpenText(rutaTemplate + "email_notif_soli_validacion.html");
                    strBodyEmail = reader.ReadToEnd();
                    reader.Close();

                    string cadena_archivos = "";

                    if (param_Session != null)
                    {
                        foreach (var parametro in param_Session.Ent_Param)
                        {
                            if (parametro.Nombre == "@@Subject")
                            {
                                Subject = parametro.Valor;
                            }
                            else if (parametro.Nombre == "@@emailTo")
                            {
                                emailTo = parametro.Valor;
                            }
                            else if (parametro.Nombre == "@@email_copy")
                            {
                                email_copy = parametro.Valor;
                            }
                            else if (parametro.Nombre == "@@cadena_archivos")
                            {
                                cadena_archivos = parametro.Valor;
                            }

                            strBodyEmail = strBodyEmail.Replace(parametro.Nombre, parametro.Valor);
                        }
                    }


                    List<(string, string, byte[])> attachments = ProcesarArchivos(cadena_archivos);

                    string resultemail = "";

                    resultemail = SendEmailVariosDocs(emailTo, Subject, strBodyEmail, email_copy, attachments, param_Session);

                    //string strResultSendEmail = SendEmailPersonalizableCC(emailTo, Subject, strBodyEmail, email_copy);

                    result.Status = "Success";
                    result.Message = "OK";
                    result.bodyResult = resultemail;
                    //    new
                    //{
                    //    TokenCredentials = JsonConvert.DeserializeObject<List<Ent_Parametros_Coneccion>>(strResult_Credenciales)
                    //};

                }
                catch (Exception ex)
                {
                    result.Status = "Error";
                    result.Message = ex.Message;
                    result.bodyResult = new
                    {
                    };
                }
            }
            else
            {
                result.Status = "Error";
                result.Message = "Authorization Error!";
                result.bodyResult = new
                {
                };
            }

            return result;
        }

        [HttpPost]
        [Route("SendEmail_DespachoDocumento")]
        public dynamic SendEmail_DespachoDocumento(Ent_Parametros_Full param_Session)
        {
            ResultApi result = new ResultApi();
            string Token = Request.Headers.Where(x => x.Key == "Authorization").FirstOrDefault().Value;

            if (Token == "01cfa78ff0fdd910dbb71e501b7d83f8")
            {

                try
                {
                    string emailTo = "";
                    string Subject = "";
                    string strBodyEmail = "";
                    string email_copy = "";

                    var config = new ConfigurationBuilder().SetBasePath(Directory.GetCurrentDirectory()).AddJsonFile("appsettings.json");
                    IConfigurationRoot configuration = config.Build();
                    string rutaTemplate = configuration.GetConnectionString("ruta_template_email");

                    StreamReader reader = System.IO.File.OpenText(rutaTemplate + "email_notif_despacho_documento.html");
                    strBodyEmail = reader.ReadToEnd();
                    reader.Close();

                    string cadena_archivos = "";

                    if (param_Session != null)
                    {
                        foreach (var parametro in param_Session.Ent_Param)
                        {
                            if (parametro.Nombre == "@@Subject")
                            {
                                Subject = parametro.Valor;
                            }
                            else if (parametro.Nombre == "@@emailTo")
                            {
                                emailTo = parametro.Valor;
                            }
                            else if (parametro.Nombre == "@@email_copy")
                            {
                                email_copy = parametro.Valor;
                            }
                            else if (parametro.Nombre == "@@cadena_archivos")
                            {
                                cadena_archivos = parametro.Valor;
                            }

                            strBodyEmail = strBodyEmail.Replace(parametro.Nombre, parametro.Valor);
                        }
                    }

                    List<(string, string, byte[])> attachments = ProcesarArchivos(cadena_archivos);

                    string resultemail = "";

                    resultemail = SendEmailVariosDocs(emailTo, Subject, strBodyEmail, email_copy, attachments, param_Session);

                    //string strResultSendEmail = SendEmailPersonalizableCC(emailTo, Subject, strBodyEmail, email_copy);

                    result.Status = "Success";
                    result.Message = "OK";
                    result.bodyResult = resultemail;
                    //    new
                    //{
                    //    TokenCredentials = JsonConvert.DeserializeObject<List<Ent_Parametros_Coneccion>>(strResult_Credenciales)
                    //};

                }
                catch (Exception ex)
                {
                    result.Status = "Error";
                    result.Message = ex.Message;
                    result.bodyResult = new
                    {
                    };
                }
            }
            else
            {
                result.Status = "Error";
                result.Message = "Authorization Error!";
                result.bodyResult = new
                {
                };
            }

            return result;
        }

        [HttpPost]
        [Route("SendEmail_DespachoSalida")]
        public dynamic SendEmail_DespachoSalida(Ent_Parametros_Full param_Session)
        {
            ResultApi result = new ResultApi();
            string Token = Request.Headers.Where(x => x.Key == "Authorization").FirstOrDefault().Value;

            if (Token == "01cfa78ff0fdd910dbb71e501b7d83f8")
            {

                try
                {
                    string emailTo = "";
                    string Subject = "";
                    string strBodyEmail = "";
                    string email_copy = "";

                    var config = new ConfigurationBuilder().SetBasePath(Directory.GetCurrentDirectory()).AddJsonFile("appsettings.json");
                    IConfigurationRoot configuration = config.Build();
                    string rutaTemplate = configuration.GetConnectionString("ruta_template_email");

                    StreamReader reader = System.IO.File.OpenText(rutaTemplate + "email_notif_despacho_salida.html");
                    strBodyEmail = reader.ReadToEnd();
                    reader.Close();

                    string cadena_archivos = "";

                    if (param_Session != null)
                    {
                        foreach (var parametro in param_Session.Ent_Param)
                        {
                            if (parametro.Nombre == "@@Subject")
                            {
                                Subject = parametro.Valor;
                            }
                            else if (parametro.Nombre == "@@emailTo")
                            {
                                emailTo = parametro.Valor;
                            }
                            else if (parametro.Nombre == "@@email_copy")
                            {
                                email_copy = parametro.Valor;
                            }
                            else if (parametro.Nombre == "@@cadena_archivos")
                            {
                                cadena_archivos = parametro.Valor;
                            }

                            strBodyEmail = strBodyEmail.Replace(parametro.Nombre, parametro.Valor);
                        }
                    }

                    List<(string, string, byte[])> attachments = ProcesarArchivos(cadena_archivos);

                    string resultemail = "";

                    resultemail = SendEmailVariosDocs(emailTo, Subject, strBodyEmail, email_copy, attachments, param_Session);

                    //string strResultSendEmail = SendEmailPersonalizableCC(emailTo, Subject, strBodyEmail, email_copy);

                    result.Status = "Success";
                    result.Message = "OK";
                    result.bodyResult = resultemail;
                    //    new
                    //{
                    //    TokenCredentials = JsonConvert.DeserializeObject<List<Ent_Parametros_Coneccion>>(strResult_Credenciales)
                    //};

                }
                catch (Exception ex)
                {
                    result.Status = "Error";
                    result.Message = ex.Message;
                    result.bodyResult = new
                    {
                    };
                }
            }
            else
            {
                result.Status = "Error";
                result.Message = "Authorization Error!";
                result.bodyResult = new
                {
                };
            }

            return result;
        }

        [HttpPost]
        [Route("SendEmailDespachoGrupos")]
        public dynamic SendEmailDespachoGrupos(Ent_Parametros_Full param_Session)
        {
            ResultApi result = new ResultApi();
            string Token = Request.Headers.Where(x => x.Key == "Authorization").FirstOrDefault().Value;

            if (Token == "01cfa78ff0fdd910dbb71e501b7d83f8")
            {

                try
                {
                    string emailTo = "";
                    string Subject = "";
                    string strBodyEmail = "";
                    string email_copy = "";
                    string email_copy_oculta = "";

                    var config = new ConfigurationBuilder().SetBasePath(Directory.GetCurrentDirectory()).AddJsonFile("appsettings.json");
                    IConfigurationRoot configuration = config.Build();
                    string rutaTemplate = configuration.GetConnectionString("ruta_template_email");

                    StreamReader reader = System.IO.File.OpenText(rutaTemplate + "email_notif_despacho_grupo.html");
                    strBodyEmail = reader.ReadToEnd();
                    reader.Close();

                    string cadena_archivos = "";


                    if (param_Session != null)
                    {
                        foreach (var parametro in param_Session.Ent_Param)
                        {
                            if (parametro.Nombre == "@@Subject")
                            {
                                Subject = parametro.Valor;
                            }

                            if (parametro.Nombre == "@@emailTo")
                            {
                                emailTo = parametro.Valor;
                            }

                            if (parametro.Nombre == "@@email_copy")
                            {
                                email_copy = parametro.Valor;
                            }

                            if (parametro.Nombre == "@@email_copy_oculta")
                            {
                                email_copy_oculta = parametro.Valor;
                            }
                            else if (parametro.Nombre == "@@cadena_archivos")
                            {
                                cadena_archivos = parametro.Valor;
                            }

                            strBodyEmail = strBodyEmail.Replace(parametro.Nombre, parametro.Valor);
                        }
                    }

                    List<(string, string, byte[])> attachments = ProcesarArchivos(cadena_archivos);

                    string resultemail = "";

                    resultemail = SendEmailVariosDocs(emailTo, Subject, strBodyEmail, email_copy, attachments, param_Session);

                    //string strResultSendEmail = SendEmailPersonalizableCC(emailTo, Subject, strBodyEmail, email_copy);

                    result.Status = "Success";
                    result.Message = "OK";
                    result.bodyResult = resultemail;
                    //    new
                    //{
                    //    TokenCredentials = JsonConvert.DeserializeObject<List<Ent_Parametros_Coneccion>>(strResult_Credenciales)
                    //};

                }
                catch (Exception ex)
                {
                    result.Status = "Error";
                    result.Message = ex.Message;
                    result.bodyResult = new
                    {
                    };
                }
            }
            else
            {
                result.Status = "Error";
                result.Message = "Authorization Error!";
                result.bodyResult = new
                {
                };
            }

            return result;
        }

        [HttpPost]
        [Route("SendEmailNotifItemCompradoMatch")]
        public dynamic SendEmailNotifItemCompradoMatch(Ent_Parametros_Full param_Session)
        {
            ResultApi result = new ResultApi();
            string Token = Request.Headers.Where(x => x.Key == "Authorization").FirstOrDefault().Value;

            if (Token == "01cfa78ff0fdd910dbb71e501b7d83f8")
            {

                try
                {
                    string emailTo = "";
                    string Subject = "";
                    string strBodyEmail = "";
                    string email_copy = "";
                    string email_copy_oculta = "";

                    var config = new ConfigurationBuilder().SetBasePath(Directory.GetCurrentDirectory()).AddJsonFile("appsettings.json");
                    IConfigurationRoot configuration = config.Build();
                    string rutaTemplate = configuration.GetConnectionString("ruta_template_email");

                    StreamReader reader = System.IO.File.OpenText(rutaTemplate + "email_notif_match_itemcomprado.html");
                    strBodyEmail = reader.ReadToEnd();
                    reader.Close();


                    if (param_Session != null)
                    {
                        foreach (var parametro in param_Session.Ent_Param)
                        {
                            if (parametro.Nombre == "@@Subject")
                            {
                                Subject = parametro.Valor;
                            }

                            if (parametro.Nombre == "@@emailTo")
                            {
                                emailTo = parametro.Valor;
                            }

                            if (parametro.Nombre == "@@email_copy")
                            {
                                email_copy = parametro.Valor;
                            }

                            if (parametro.Nombre == "@@email_copy_oculta")
                            {
                                email_copy_oculta = parametro.Valor;
                            }

                            strBodyEmail = strBodyEmail.Replace(parametro.Nombre, parametro.Valor);
                        }
                    }

                    string resultemail = "";

                    resultemail = SendEmailPrincipal(emailTo, Subject, strBodyEmail, email_copy, "", "", "", param_Session);

                    //string strResultSendEmail = SendEmailPersonalizableCC(emailTo, Subject, strBodyEmail, email_copy);

                    result.Status = "Success";
                    result.Message = "OK";
                    result.bodyResult = resultemail;
                    //    new
                    //{
                    //    TokenCredentials = JsonConvert.DeserializeObject<List<Ent_Parametros_Coneccion>>(strResult_Credenciales)
                    //};

                }
                catch (Exception ex)
                {
                    result.Status = "Error";
                    result.Message = ex.Message;
                    result.bodyResult = new
                    {
                    };
                }
            }
            else
            {
                result.Status = "Error";
                result.Message = "Authorization Error!";
                result.bodyResult = new
                {
                };
            }

            return result;
        }

        [HttpPost]
        [Route("SendEmailBookingConfirmation")]
        public dynamic SendEmailBookingConfirmation(Ent_Parametros_Full param_Session)
        {
            ResultApi result = new ResultApi();
            string Token = Request.Headers.Where(x => x.Key == "Authorization").FirstOrDefault().Value;

            if (Token == "01cfa78ff0fdd910dbb71e501b7d83f8")
            {

                try
                {
                    string emailTo = "";
                    string Subject = "";
                    string strBodyEmail = "";
                    string email_copy = "";
                    string link_1 = "";
                    string link_2 = "";
                    string link_3 = "";

                    var config = new ConfigurationBuilder().SetBasePath(Directory.GetCurrentDirectory()).AddJsonFile("appsettings.json");
                    IConfigurationRoot configuration = config.Build();
                    string rutaTemplate = configuration.GetConnectionString("ruta_template_email");

                    StreamReader reader = System.IO.File.OpenText(rutaTemplate + "notificacion_booking_confir.html");
                    strBodyEmail = reader.ReadToEnd();
                    reader.Close();


                    if (param_Session != null)
                    {
                        foreach (var parametro in param_Session.Ent_Param)
                        {
                            if (parametro.Nombre == "@@Subject")
                            {
                                Subject = parametro.Valor;
                            }

                            if (parametro.Nombre == "@@emailTo")
                            {
                                emailTo = parametro.Valor;
                            }

                            if (parametro.Nombre == "@@email_copy")
                            {
                                email_copy = parametro.Valor;
                            }

                            if (parametro.Nombre == "@@link_1")
                            {
                                link_1 = parametro.Valor;
                            }

                            if (parametro.Nombre == "@@link_2")
                            {
                                link_2 = parametro.Valor;
                            }

                            if (parametro.Nombre == "@@link_3")
                            {
                                link_3 = parametro.Valor;
                            }

                            strBodyEmail = strBodyEmail.Replace(parametro.Nombre, parametro.Valor);
                        }
                    }


                    string resultemail = "";

                    resultemail = SendEmailPrincipal(emailTo, Subject, strBodyEmail, email_copy, link_1, link_2, link_3, param_Session);

                    result.Status = "Success";
                    result.Message = "OK";
                    result.bodyResult = resultemail;

                }
                catch (Exception ex)
                {
                    result.Status = "Error";
                    result.Message = ex.Message;
                    result.bodyResult = new
                    {
                    };
                }
            }
            else
            {
                result.Status = "Error";
                result.Message = "Authorization Error!";
                result.bodyResult = new
                {
                };
            }

            return result;
        }

        [HttpPost]
        [Route("SendEmailVesselDeparture")]
        public dynamic SendEmailVesselDeparture(Ent_Parametros_Full param_Session)
        {
            ResultApi result = new ResultApi();
            string Token = Request.Headers.Where(x => x.Key == "Authorization").FirstOrDefault().Value;

            if (Token == "01cfa78ff0fdd910dbb71e501b7d83f8")
            {

                try
                {
                    string emailTo = "";
                    string Subject = "";
                    string strBodyEmail = "";
                    string email_copy = "";
                    string link_1 = "";
                    string link_2 = "";
                    string link_3 = "";

                    var config = new ConfigurationBuilder().SetBasePath(Directory.GetCurrentDirectory()).AddJsonFile("appsettings.json");
                    IConfigurationRoot configuration = config.Build();
                    string rutaTemplate = configuration.GetConnectionString("ruta_template_email");

                    StreamReader reader = System.IO.File.OpenText(rutaTemplate + "notificacion_vessel_dep.html");
                    strBodyEmail = reader.ReadToEnd();
                    reader.Close();


                    if (param_Session != null)
                    {
                        foreach (var parametro in param_Session.Ent_Param)
                        {
                            if (parametro.Nombre == "@@Subject")
                            {
                                Subject = parametro.Valor;
                            }

                            if (parametro.Nombre == "@@emailTo")
                            {
                                emailTo = parametro.Valor;
                            }

                            if (parametro.Nombre == "@@email_copy")
                            {
                                email_copy = parametro.Valor;
                            }

                            if (parametro.Nombre == "@@link_1")
                            {
                                link_1 = parametro.Valor;
                            }

                            if (parametro.Nombre == "@@link_2")
                            {
                                link_2 = parametro.Valor;
                            }

                            if (parametro.Nombre == "@@link_3")
                            {
                                link_3 = parametro.Valor;
                            }

                            strBodyEmail = strBodyEmail.Replace(parametro.Nombre, parametro.Valor);
                        }
                    }


                    string resultemail = "";

                    resultemail = SendEmailPrincipal(emailTo, Subject, strBodyEmail, email_copy, link_1, link_2, link_3, param_Session);

                    result.Status = "Success";
                    result.Message = "OK";
                    result.bodyResult = resultemail;

                }
                catch (Exception ex)
                {
                    result.Status = "Error";
                    result.Message = ex.Message;
                    result.bodyResult = new
                    {
                    };
                }
            }
            else
            {
                result.Status = "Error";
                result.Message = "Authorization Error!";
                result.bodyResult = new
                {
                };
            }

            return result;
        }


        [HttpPost]
        [Route("SendEmailPrelertasErrores")]
        public dynamic SendEmailPrelertasErrores(Ent_Parametros_Full param_Session)
        {
            ResultApi result = new ResultApi();
            string Token = Request.Headers.Where(x => x.Key == "Authorization").FirstOrDefault().Value;

            if (Token == "01cfa78ff0fdd910dbb71e501b7d83f8")
            {

                try
                {
                    string emailTo = "";
                    string Subject = "";
                    string strBodyEmail = "";
                    string email_copy = "";

                    var config = new ConfigurationBuilder().SetBasePath(Directory.GetCurrentDirectory()).AddJsonFile("appsettings.json");
                    IConfigurationRoot configuration = config.Build();
                    string rutaTemplate = configuration.GetConnectionString("ruta_template_email");

                    StreamReader reader = System.IO.File.OpenText(rutaTemplate + "notf_prealertaerrores.html");
                    strBodyEmail = reader.ReadToEnd();
                    reader.Close();


                    if (param_Session != null)
                    {
                        foreach (var parametro in param_Session.Ent_Param)
                        {
                            if (parametro.Nombre == "@@Subject")
                            {
                                Subject = parametro.Valor;
                            }

                            if (parametro.Nombre == "@@emailTo")
                            {
                                emailTo = parametro.Valor;
                            }

                            if (parametro.Nombre == "@@email_copy")
                            {
                                email_copy = parametro.Valor;
                            }

                            strBodyEmail = strBodyEmail.Replace(parametro.Nombre, parametro.Valor);
                        }
                    }


                    string resultemail = "";

                    resultemail = SendEmailPrincipal(emailTo, Subject, strBodyEmail, email_copy, "", "", "", param_Session);

                    //string strResultSendEmail = SendEmailPersonalizableCC(emailTo, Subject, strBodyEmail, email_copy);

                    result.Status = "Success";
                    result.Message = "OK";
                    result.bodyResult = resultemail;
                    //    new
                    //{
                    //    TokenCredentials = JsonConvert.DeserializeObject<List<Ent_Parametros_Coneccion>>(strResult_Credenciales)
                    //};

                }
                catch (Exception ex)
                {
                    result.Status = "Error";
                    result.Message = ex.Message;
                    result.bodyResult = new
                    {
                    };
                }
            }
            else
            {
                result.Status = "Error";
                result.Message = "Authorization Error!";
                result.bodyResult = new
                {
                };
            }

            return result;
        }

        [HttpPost]
        [Route("SendEmailSinTarifas")]
        public dynamic SendEmailSinTarifas(Ent_Parametros_Full param_Session)
        {
            ResultApi result = new ResultApi();
            string Token = Request.Headers.Where(x => x.Key == "Authorization").FirstOrDefault().Value;

            if (Token == "01cfa78ff0fdd910dbb71e501b7d83f8")
            {

                try
                {
                    string emailTo = "";
                    string Subject = "";
                    string strBodyEmail = "";
                    string email_copy = "";

                    var config = new ConfigurationBuilder().SetBasePath(Directory.GetCurrentDirectory()).AddJsonFile("appsettings.json");
                    IConfigurationRoot configuration = config.Build();
                    string rutaTemplate = configuration.GetConnectionString("ruta_template_email");

                    StreamReader reader = System.IO.File.OpenText(rutaTemplate + "notificacion_sin_tarifas_f2.html");
                    strBodyEmail = reader.ReadToEnd();
                    reader.Close();


                    if (param_Session != null)
                    {
                        foreach (var parametro in param_Session.Ent_Param)
                        {
                            if (parametro.Nombre == "@@Subject")
                            {
                                Subject = parametro.Valor;
                            }

                            if (parametro.Nombre == "@@emailTo")
                            {
                                emailTo = parametro.Valor;
                            }

                            if (parametro.Nombre == "@@email_copy")
                            {
                                email_copy = parametro.Valor;
                            }

                            strBodyEmail = strBodyEmail.Replace(parametro.Nombre, parametro.Valor);
                        }
                    }


                    string resultemail = "";

                    resultemail = SendEmailPrincipal(emailTo, Subject, strBodyEmail, email_copy, "", "", "", param_Session);

                    //string strResultSendEmail = SendEmailPersonalizableCC(emailTo, Subject, strBodyEmail, email_copy);

                    result.Status = "Success";
                    result.Message = "OK";
                    result.bodyResult = resultemail;
                    //    new
                    //{
                    //    TokenCredentials = JsonConvert.DeserializeObject<List<Ent_Parametros_Coneccion>>(strResult_Credenciales)
                    //};

                }
                catch (Exception ex)
                {
                    result.Status = "Error";
                    result.Message = ex.Message;
                    result.bodyResult = new
                    {
                    };
                }
            }
            else
            {
                result.Status = "Error";
                result.Message = "Authorization Error!";
                result.bodyResult = new
                {
                };
            }

            return result;
        }

        private dynamic SendEmailPrincipal(string emailTo, string Subject, string strBodyEmail, string email_copy, string archivo_1, string archivo_2, string archivo_3, Ent_Parametros_Full param_full)
        {

            ResultApi result = new ResultApi();

            try
            {

               List<(string, string, byte[])> attachments = ProcesarArchivos(archivo_1 +"," +archivo_2+","+archivo_3);

                var result_send = _gmailService.SendEmail(emailTo, email_copy, "", Subject, strBodyEmail, attachments, param_full);

                if (result_send.Success)
                {
                    return "";
                }
                else
                {
                    return result_send.Message;
                }


            }
            catch (Exception ex)
            {
                return ex.Message;
            }

        }

        private dynamic SendEmailPrincipalCopyOculta(string emailTo, string Subject, string strBodyEmail, string email_copy, string email_copy_oculta, string archivo_1, string archivo_2, string archivo_3, Ent_Parametros_Full param_full)
        {

            ResultApi result = new ResultApi();

            try
            {

                List<(string, string, byte[])> attachments = ProcesarArchivos(archivo_1 + "," + archivo_2 + "," + archivo_3);

                var result_send = _gmailService.SendEmail(emailTo, email_copy, email_copy_oculta, Subject, strBodyEmail, attachments, param_full);

                if (result_send.Success)
                {
                    return "";
                }
                else
                {
                    return result_send.Message;
                }


            }
            catch (Exception ex)
            {
                return ex.Message;
            }

        }

        private dynamic SendEmailVariosDocs(string emailTo, string Subject, string strBodyEmail, string email_copy, List<(string, string, byte[])> attachments, Ent_Parametros_Full param_full)
        {

            ResultApi result = new ResultApi();

            try
            {

               //List<(string, string, byte[])> attachments = ProcesarArchivos(archivo_1 +"," +archivo_2+","+archivo_3);

                var result_send = _gmailService.SendEmail(emailTo, email_copy, "", Subject, strBodyEmail, attachments, param_full);

                if (result_send.Success)
                {
                    return "";
                }
                else
                {
                    return result_send.Message;
                }


            }
            catch (Exception ex)
            {
                return ex.Message;
            }

        }

        public static List<(string filename, string extension, byte[] content)> ProcesarArchivos(string archivos)
        {
            var attachments = new List<(string, string, byte[])>();

            if (string.IsNullOrWhiteSpace(archivos))
                return attachments;

            // Separa por comas
            var listaArchivos = archivos.Split(',');

            foreach (var archivo in listaArchivos)
            {
                string ruta = archivo.Trim();

                if (ruta!="")
                {

                    if (System.IO.File.Exists(ruta))
                    {
                        string extension = Path.GetExtension(ruta);
                        string filename = Path.GetFileName(ruta);
                        string mime = MimeTypes.ContainsKey(extension)
                            ? MimeTypes[extension]
                            : "application/octet-stream";

                        byte[] contenido = System.IO.File.ReadAllBytes(ruta);

                        attachments.Add((filename, mime, contenido));
                    }

                }
            }

            return attachments;
        }



        private static readonly Dictionary<string, string> MimeTypes = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
        {
            { ".pdf", "application/pdf" },
            { ".doc", "application/msword" },
            { ".docx", "application/vnd.openxmlformats-officedocument.wordprocessingml.document" },
            { ".txt", "text/plain" },
            { ".jpg", "image/jpeg" },
            { ".jpeg", "image/jpeg" },
            { ".png", "image/png" },
            // Agrega más según necesites
        };

    }
}

