using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.NetworkInformation;
using System.Text;
using System.Threading.Tasks;

using System.Data;
using Capa_Datos;
using Capa_Entidad;

namespace Capa_Negocio
{
    public class ClassNegocio
    {
        ClassDatos objd = new ClassDatos();

        public DataTable N_listar_contactos()
        {
            return objd.D_listar_contactos();
        }

        public DataTable N_buscar_contactos(ClassEntidad obje)
        {
            return objd.D_buscar_contactos(obje);
        }

        public String N_mantenimiento_contactos(ClassEntidad obje)
        {
            return objd.D_mantenimiento_contactos(obje);
        }

    }
}
