using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using System.Data;
using System.Data.SqlClient;
using System.Configuration;
using Capa_Entidad;


namespace Capa_Datos
{
    public class ClassDatos
    {

        SqlConnection cn = new SqlConnection(ConfigurationManager.ConnectionStrings["sql"].ConnectionString);

        public DataTable D_listar_contactos()
        {
            SqlCommand cmd = new SqlCommand("sp_listar_contactos", cn);
            SqlDataAdapter da = new SqlDataAdapter(cmd);
            DataTable dt = new DataTable();
            da.Fill(dt);
            return dt;
        }

        public DataTable D_buscar_contactos(ClassEntidad obje)
        {
            SqlCommand cmd = new SqlCommand("sp_buscar_contacto", cn);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@Nombre", obje.nombre);
            SqlDataAdapter da = new SqlDataAdapter(cmd);
            DataTable dt = new DataTable();
            da.Fill(dt);
            return dt;

        }

        public String D_mantenimiento_contactos(ClassEntidad obje)
        {
            string accion = "";
            SqlCommand cmd = new SqlCommand("sp_mantenimiento_contactos", cn);
            cmd.CommandType = CommandType.StoredProcedure;
            if (string.IsNullOrEmpty(obje.IdContacto))
            {
                cmd.Parameters.AddWithValue("@IdContacto", DBNull.Value);
            }
            else
            {
                cmd.Parameters.AddWithValue("@IdContacto", obje.IdContacto);
            }
            cmd.Parameters.AddWithValue("@Nombre", obje.nombre);
            cmd.Parameters.AddWithValue("@Email", obje.email);
            cmd.Parameters.AddWithValue("@Telefono", obje.telefono);
            cmd.Parameters.Add("@Accion", SqlDbType.VarChar, 50).Value = obje.accion;
            cmd.Parameters["@Accion"].Direction = ParameterDirection.InputOutput;
            if (cn.State == ConnectionState.Open) cn.Close();
            cn.Open();
            cmd.ExecuteNonQuery();
            accion = cmd.Parameters["@Accion"].Value.ToString();
            cn.Close();
            return accion;
        }
    }
}
