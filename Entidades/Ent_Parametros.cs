using System.Drawing;

namespace Api_QuickMetrics_R.Entidades
{

    public class Ent_Parametros_Full
    { 
        public List<Ent_Parametros> Ent_Param { get; set; }
        public Ent_Parametros_Coneccion Ent_Cone { get; set; }
    }



    public class Ent_Parametros
    {
        public Ent_Parametros(string nombre, string valor)
        {
            Nombre = nombre;
            Valor = valor;
        }

        public string Nombre { get; set; }
        public string Valor { get; set; }


    }

    public class Ent_Parametros_Coneccion
    {
       
        public int id { get; set; }
        public string NombreCuenta { get; set; }
        public string Contacto { get; set; }
        public string CorreoContacto { get; set; }
        public string TokenCuenta { get; set; }
        public string cone_Server { get; set; }
        public string cone_DB { get; set; }
        public string cone_user { get; set; }
        public string cone_passw { get; set; }
        public string id_usuario { get; set; }
        public string password { get; set; }
    }

    public class Ent_Coneccion
    {
        public string TokenCuenta { get; set; }
        public string cone_Server { get; set; }
        public string cone_DB { get; set; }
        public string cone_user { get; set; }
        public string cone_passw { get; set; }
        public string id_usuario { get; set; }
        public string password { get; set; }
    }
}
