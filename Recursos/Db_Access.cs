

using Microsoft.Extensions.Configuration;
using System;
using System.Data;
using Api_QuickMetrics_R.Entidades;
using Microsoft.Data.SqlClient;



namespace Api_QuickMetrics_R.Recursos
{

    public class Db_Access
    {

        public static DataSet ListarTablas(string nombreProcedimiento, List<Ent_Parametros> parametros = null, Ent_Parametros_Coneccion parametros_Cone = null)
        {

            var config = new ConfigurationBuilder().SetBasePath(Directory.GetCurrentDirectory()).AddJsonFile("appsettings.json");
            IConfigurationRoot configuration = config.Build();
            string cadenaConexion = configuration.GetConnectionString("DataBase_Client");


            cadenaConexion = cadenaConexion.Replace("@SERVER", parametros_Cone.cone_Server).Replace("@BD", parametros_Cone.cone_DB).Replace("@user", parametros_Cone.cone_user).Replace("@passw", parametros_Cone.cone_passw);

            SqlConnection conexion = new SqlConnection(cadenaConexion);

            try
            {
                conexion.Open();
                SqlCommand cmd = new SqlCommand(nombreProcedimiento, conexion);
                cmd.CommandType = System.Data.CommandType.StoredProcedure;

                if (parametros != null)
                {
                    foreach (var parametro in parametros)
                    {
                        cmd.Parameters.AddWithValue(parametro.Nombre, parametro.Valor);
                    }
                }
                DataSet tabla = new DataSet();
                SqlDataAdapter da = new SqlDataAdapter(cmd);
                da.Fill(tabla);


                return tabla;
            }
            catch (Exception ex)
            {
                return null;
            }
            finally
            {
                conexion.Close();
            }
        }

        public static DataTable Listar(string nombreProcedimiento, List<Ent_Parametros> parametros = null, Ent_Parametros_Coneccion parametros_Cone = null)
        {
            var config = new ConfigurationBuilder().SetBasePath(Directory.GetCurrentDirectory()).AddJsonFile("appsettings.json");
            IConfigurationRoot configuration = config.Build();
            string cadenaConexion = configuration.GetConnectionString("DataBase_Client");
            cadenaConexion = cadenaConexion.Replace("@SERVER", parametros_Cone.cone_Server).Replace("@BD", parametros_Cone.cone_DB).Replace("@user", parametros_Cone.cone_user).Replace("@passw", parametros_Cone.cone_passw);
            SqlConnection conexion = new SqlConnection(cadenaConexion);

            try
            {
                conexion.Open();
                SqlCommand cmd = new SqlCommand(nombreProcedimiento, conexion);
                cmd.CommandType = System.Data.CommandType.StoredProcedure;

                if (parametros != null)
                {
                    foreach (var parametro in parametros)
                    {
                        cmd.Parameters.AddWithValue(parametro.Nombre, parametro.Valor);
                    }
                }
                DataTable tabla = new DataTable();
                SqlDataAdapter da = new SqlDataAdapter(cmd);
                da.Fill(tabla);


                return tabla;
            }
            catch (Exception ex)
            {
                string result = ex.Message;
                return null;
            }
            finally
            {
                conexion.Close();
            }
        }

        public static bool Ejecutar(string nombreProcedimiento, List<Ent_Parametros> parametros = null, Ent_Parametros_Coneccion parametros_Cone = null)
        {
            var config = new ConfigurationBuilder().SetBasePath(Directory.GetCurrentDirectory()).AddJsonFile("appsettings.json");
            IConfigurationRoot configuration = config.Build();
            string cadenaConexion = configuration.GetConnectionString("DataBase_Client");
            cadenaConexion = cadenaConexion.Replace("@SERVER", parametros_Cone.cone_Server).Replace("@BD", parametros_Cone.cone_DB).Replace("@user", parametros_Cone.cone_user).Replace("@passw", parametros_Cone.cone_passw);
            SqlConnection conexion = new SqlConnection(cadenaConexion);

            try
            {
                conexion.Open();
                SqlCommand cmd = new SqlCommand(nombreProcedimiento, conexion);
                cmd.CommandType = System.Data.CommandType.StoredProcedure;

                if (parametros != null)
                {
                    foreach (var parametro in parametros)
                    {
                        cmd.Parameters.AddWithValue(parametro.Nombre, parametro.Valor);
                    }
                }

                //int i = 
                cmd.ExecuteNonQuery();
                return  true ;
                //return (i > 0) ? true : false;
            }
            catch (Exception ex)
            {
                return false;
            }
            finally
            {
                conexion.Close();
            }
        }
    }
}


