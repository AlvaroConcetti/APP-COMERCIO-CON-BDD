using Dominio;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Presentacion
{
    public partial class Form3: Form
    {
        private Articulo articulo;
        public Form3(Articulo articulo)
        {
            InitializeComponent();
            this.articulo = articulo;
        }
        private void CargarImagen(string imagen)
        {
            try
            {
                picBoxDetalle.Load(imagen);
            }
            catch (Exception)
            {
                picBoxDetalle.Load("https://encrypted-tbn0.gstatic.com/images?q=tbn:ANd9GcSk8RLjeIEybu1xwZigumVersvGJXzhmG8-0Q&s"); // Carga imagen default si no puede acceder a la original.
            }
        }

        private void Form3_Load(object sender, EventArgs e)
        {
            txtBoxId.Text = articulo.Id.ToString();
            txtBoxNombre.Text = articulo.Nombre;
            txtBoxCodigo.Text = articulo.Codigo;
            txtBoxDescripcion.Text = articulo.Descripcion;
            txtBoxMarca.Text = articulo.Marca.ToString();
            txtBoxCategoria.Text = articulo.Categoria.ToString();
            txtBoxPrecio.Text = articulo.Precio.ToString();

            string imagen = articulo.UrlImagen;
            CargarImagen(imagen);
        }

    }
}
