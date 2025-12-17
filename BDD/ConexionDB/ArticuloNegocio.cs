using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using Dominio;
using static System.Net.Mime.MediaTypeNames;

namespace ConexionDB
{
    public class ArticuloNegocio
    {
        AccesoDatos datos = new AccesoDatos();

        // ----- PUNTO 1 ----- //
        public List<Articulo> ListarArticulos()
        {
            List<Articulo> listaArticulo = new List<Articulo>();
            try
            {
                datos.SetearConsulta("SELECT art.Id, art.Codigo, art.Nombre, art.Descripcion, mar.Descripcion desMar, mar.Id marId, cat.Descripcion desCat, cat.Id catId, art.ImagenUrl, art.Precio FROM ARTICULOS art, CATEGORIAS cat, MARCAS mar WHERE cat.Id = IdCategoria AND mar.Id = IdMarca");
                datos.EjecutarLectura();

                while (datos.Lector.Read())
                {
                    Articulo aux = new Articulo();

                    aux.Id = (int)datos.Lector["Id"];
                    aux.Codigo = (string)datos.Lector["Codigo"];
                    aux.Nombre = (string)datos.Lector["Nombre"];
                    aux.Descripcion = (string)datos.Lector["Descripcion"];
                    aux.UrlImagen = (string)datos.Lector["ImagenUrl"];
                    aux.Precio = (decimal)datos.Lector["Precio"];

                    aux.Categoria = new Categoria();
                    aux.Categoria.Descripcion = (string)datos.Lector["desCat"];
                    aux.Categoria.Id = (int)datos.Lector["catId"];

                    aux.Marca = new Marca();
                    aux.Marca.Descripcion = (string)datos.Lector["desMar"];
                    aux.Marca.Id = (int)datos.Lector["marId"];

                    listaArticulo.Add(aux);
                }

                return listaArticulo;
            }
            catch (Exception ex)
            {
                throw ex;
            }

        }

        // ----- PUNTO 2 ----- //
        public List<Articulo> Filtrar(string campo, string criterio, string filtro)
        {
            List<Articulo> lista = new List<Articulo>();
            string consulta = "SELECT art.Id, art.Codigo, art.Nombre, art.Descripcion, mar.Descripcion desMar, mar.Id marId, cat.Descripcion desCat, cat.Id catId, art.ImagenUrl, art.Precio FROM ARTICULOS art, CATEGORIAS cat, MARCAS mar WHERE cat.Id = IdCategoria AND mar.Id = IdMarca AND ";
            try
            {
                if (campo == "Codigo")
                {
                    consulta += $"art.Codigo = '{filtro}'";
                }
                else if (campo == "Nombre")
                {
                    if (criterio == "Empieza con")
                    {
                        consulta += $"art.Nombre like '{filtro}%'";
                    }
                    else if (criterio == "Contiene")
                    {
                        consulta += $"art.Nombre like '%{filtro}%'";
                    }
                    else if (criterio == "Igual a")
                    {
                        consulta += $"art.Nombre like '{filtro}'";
                    }
                }
                else if (campo == "Marca")
                {
                    if (criterio == "Empieza con")
                    {
                        consulta += $"mar.Descripcion like '{filtro}%'";
                    }
                    else if (criterio == "Contiene")
                    {
                        consulta += $"mar.Descripcion like '%{filtro}%'";
                    }
                    else if (criterio == "Igual a")
                    {
                        consulta += $"mar.Descripcion like '{filtro}'";
                    }
                }
                else
                {
                    if (criterio == "Empieza con")
                    {
                        consulta += $"cat.Descripcion like '{filtro}%'";
                    }
                    else if (criterio == "Contiene")
                    {
                        consulta += $"cat.Descripcion like '%{filtro}%'";
                    }
                    else if (criterio == "Igual a")
                    {
                        consulta += $"cat.Descripcion like '{filtro}'";
                    }
                }

                datos.SetearConsulta(consulta);
                datos.EjecutarLectura();

                while (datos.Lector.Read())
                {
                    Articulo aux = new Articulo();

                    aux.Id = (int)datos.Lector["Id"];
                    aux.Codigo = (string)datos.Lector["Codigo"];
                    aux.Nombre = (string)datos.Lector["Nombre"];
                    aux.Descripcion = (string)datos.Lector["Descripcion"];
                    aux.UrlImagen = (string)datos.Lector["ImagenUrl"];
                    aux.Precio = (decimal)datos.Lector["Precio"];

                    aux.Categoria = new Categoria();
                    aux.Categoria.Descripcion = (string)datos.Lector["desCat"];
                    aux.Categoria.Id = (int)datos.Lector["catId"];

                    aux.Marca = new Marca();
                    aux.Marca.Descripcion = (string)datos.Lector["desMar"];
                    aux.Marca.Id = (int)datos.Lector["marId"];

                    lista.Add(aux);
                }
                
                return lista;
            }
            catch (Exception ex)
            {
                throw ex; 
            }
        }

        // ----- PUNTO 3 ----- //
        public void AgregarArticulo(Articulo articulo)
        {
            string consulta = $"INSERT INTO ARTICULOS (Codigo, Nombre, Descripcion, IdMarca, IdCategoria, ImagenUrl, Precio) VALUES ('{articulo.Codigo}', '{articulo.Nombre}', '{articulo.Descripcion}', '{articulo.Marca.Id}', '{articulo.Categoria.Id}', '{articulo.UrlImagen}', '{articulo.Precio}')";
            
            datos.SetearConsulta(consulta);
            datos.EjecutarAccion();
        }

        // ----- PUNTO 4 ----- //
        public void ModificarArticulo(Articulo articulo)
        {
            try
            {
                string consulta = $"UPDATE ARTICULOS set Codigo = '{articulo.Codigo}', Nombre = '{articulo.Nombre}', Descripcion = '{articulo.Descripcion}', IdMarca = {articulo.Marca.Id}, IdCategoria = {articulo.Categoria.Id}, ImagenUrl = '{articulo.UrlImagen}', Precio = {articulo.Precio} WHERE Codigo = '{articulo.Codigo}'";
                datos.SetearConsulta(consulta);
                datos.EjecutarAccion();
            }
            catch (Exception)
            {
                throw;
            }
            datos.CerrarConexion();
        }

        // ----- PUNTO 5 ----- //
        public void EliminarArticulo(Articulo seleccionado)
        {
            string consulta = $"DELETE FROM ARTICULOS WHERE Id = {seleccionado.Id};";
            datos.SetearConsulta(consulta);
            datos.EjecutarAccion();
        }
    }

}
