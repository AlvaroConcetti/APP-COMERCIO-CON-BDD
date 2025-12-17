using Dominio;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConexionDB
{
    public class MarcaNegocio
    {
        public List<Marca> ListarMarcas()
        {
			AccesoDatos datos = new AccesoDatos();
            List<Marca> lista = new List<Marca>();

			try
			{
				datos.SetearConsulta("SELECT Id, Descripcion FROM MARCAS");
				datos.EjecutarLectura();
                
                while (datos.Lector.Read())
                {
                    Marca aux = new Marca();

                    aux.Descripcion = (string)datos.Lector["Descripcion"];
                    aux.Id = (int)datos.Lector["Id"];

                    lista.Add(aux);
                }

                return lista;

            }
			catch (Exception)
			{

				throw;
			}
        }
    }
}
