using System;
using System.Data;

using System.Data.SqlClient;
using System.Configuration;
using Capa_Entidad;

namespace Capa_Datos
{
    public class ClassDatos
    {
        private readonly string _connString = ConfigurationManager.ConnectionStrings["sql"].ConnectionString;

        public DataTable D_listar_contactos()
        {
            using (SqlConnection cn = new SqlConnection(_connString))
            using (SqlCommand cmd = new SqlCommand("sp_listar_contactos", cn))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                using (SqlDataAdapter da = new SqlDataAdapter(cmd))
                {
                    DataTable dt = new DataTable();
                    da.Fill(dt);
                    return dt;
                }
            }
        }

        public DataTable D_buscar_contactos(ClassEntidad obje)
        {
            using (SqlConnection cn = new SqlConnection(_connString))
            using (SqlCommand cmd = new SqlCommand("sp_buscar_contacto", cn))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@Nombre", obje.nombre ?? "");
                using (SqlDataAdapter da = new SqlDataAdapter(cmd))
                {
                    DataTable dt = new DataTable();
                    da.Fill(dt);
                    return dt;
                }
            }
        }

        public string D_mantenimiento_contactos(ClassEntidad obje)
        {
            string accion = "";
            using (SqlConnection cn = new SqlConnection(_connString))
            using (SqlCommand cmd = new SqlCommand("sp_mantenimiento_contactos", cn))
            {
                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.AddWithValue("@IdContacto", obje.IdContacto);
                cmd.Parameters.AddWithValue("@Nombre", obje.nombre);
                cmd.Parameters.AddWithValue("@Telefono", obje.telefono);
                cmd.Parameters.AddWithValue("@Email", obje.email);
                cmd.Parameters.AddWithValue("@Accion", obje.accion);

                try
                {
                    cn.Open();
                    cmd.ExecuteNonQuery();
                    accion = "¡Operación exitosa!";
                }
                catch (Exception ex)
                {
                    // Devuelve el mensaje de error para visualizarlo en la capa UI
                    accion = "ERROR: " + ex.Message;
                }

                return accion;
            }
        }
    }
}
