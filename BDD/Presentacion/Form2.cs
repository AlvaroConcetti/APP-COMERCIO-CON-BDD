using ConexionDB;
using Dominio;
using System;
using System.Collections;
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
    public partial class frmAltaArticulo: Form
    {
        private Articulo articulo = null;
        public frmAltaArticulo()
        {
            InitializeComponent();
        }

        private bool Requeridos(string campo, string mensaje)
        {
            if (string.IsNullOrEmpty(campo))
            {
                MessageBox.Show(mensaje, "Error.", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }
            return true;
        }
        private void CargarImagen(string imagen)
        {
            try
            {
                picBoxAlta.Load(imagen);
            }
            catch (Exception)
            {
                picBoxAlta.Load("https://encrypted-tbn0.gstatic.com/images?q=tbn:ANd9GcSk8RLjeIEybu1xwZigumVersvGJXzhmG8-0Q&s"); // Carga imagen default si no puede acceder a la original.
            }
        }
        private void btnCancelar_Click(object sender, EventArgs e)
        {
            this.Close(); // Cierra la ventana.
        }
        private void txtBoxImagen_Leave(object sender, EventArgs e) // Este evento hace que cuando salga del txtBoxImagen se actualice la foto.
        {
            string imagen = txtBoxImagen.Text.ToString();
            CargarImagen(imagen);
        }

        // ----- PUNTO 4 ----- //
        public frmAltaArticulo(Articulo articulo) // Sobrescribimos el constructor para poder pasarle por parametros un articulo, y asi poder precargar los datos del mismo para poder modificarlo. 
        {
            InitializeComponent();
            this.articulo = articulo; // Cuanto usemos el boton modificar el atributo que esta en null, deja de estarlo, asi podemos identificar cuando necesitamos precargar los datos y cuando añadir un articulo nuevo.
        }

        // ----- PUNTO 3 ----- //
        private void Form2_Load(object sender, EventArgs e)
        {
            MarcaNegocio marca = new MarcaNegocio();
            CategoriaNegocio categoria = new CategoriaNegocio();
            try
            {
                cboMarca.DataSource = marca.ListarMarcas(); // Carga las marcas en el combo box.
                cboMarca.ValueMember = "Id"; // Lo que ve el programa en el combo box internamente.
                cboMarca.DisplayMember = "Descripcion"; // Lo que muestra el programa en lugar de los IDs.

                cboCategoria.DataSource = categoria.ListarCategorias(); // Carga las categorias en el combo box.
                cboCategoria.ValueMember = "Id"; // Lo que ve el programa en el combo box internamente.
                cboCategoria.DisplayMember = "Descripcion"; // Lo que muestra el programa en lugar de los IDs.

                // (PUNTO 4) //
                if (articulo != null) // Esto significa que cambio el estado de null porque clickeamos modificar.
                {
                    txtBoxCodigo.Text = articulo.Codigo;
                    txtBoxNombre.Text = articulo.Nombre;
                    txtBoxDescripcion.Text = articulo.Descripcion;
                    cboMarca.SelectedValue = articulo.Marca.Id;
                    cboCategoria.SelectedValue = articulo.Categoria.Id;
                    txtBoxImagen.Text = articulo.UrlImagen;
                    txtBoxPrecio.Text = articulo.Precio.ToString();
                    CargarImagen(articulo.UrlImagen);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString());
            }

            if (articulo == null) // Esto es porque si cliqueamos en modificar se precarga con la imagen de (?)placeholder(?).
            {
                picBoxAlta.Load("https://encrypted-tbn0.gstatic.com/images?q=tbn:ANd9GcSk8RLjeIEybu1xwZigumVersvGJXzhmG8-0Q&s");
            }
        }
        private void btnAceptar_Click(object sender, EventArgs e)
        {
            ArticuloNegocio nuevo_modificado = new ArticuloNegocio();
            try
            {
                // Si articulo es null, significa que es un articulo nuevo entonces instanciamos un objeto nuevo y le agregamos datos desde 0.
                if (articulo == null)
                {
                    articulo = new Articulo();
                }

                // Validaiciones para que estos campos no puedan estar vacios.
                if (!Requeridos(txtBoxCodigo.Text, "Los campos código, nombre y precio son obligatorios, completar."))
                {
                    return;
                }

                if (!Requeridos(txtBoxNombre.Text, "Los campos código, nombre y precio son obligatorios, completar."))
                {
                    return;
                }

                if (!Requeridos(txtBoxPrecio.Text, "Los campos código, nombre y precio son obligatorios, completar."))
                {
                    return;
                }

                foreach (var item in txtBoxPrecio.Text) // Validacion para que no pueda ingrasar letras o simbolos en el precio.
                {
                    if (!(char.IsNumber(item)))
                    {
                        MessageBox.Show("Indicar solamente numeros en la casilla de precio.", "Error.", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return;
                    }
                }

                articulo.Codigo = txtBoxCodigo.Text;
                articulo.Nombre = txtBoxNombre.Text;
                articulo.Descripcion = txtBoxDescripcion.Text;
                articulo.Marca = (Marca)cboMarca.SelectedItem;
                articulo.Categoria = (Categoria)cboCategoria.SelectedItem;
                articulo.UrlImagen = txtBoxImagen.Text;
                articulo.Precio = decimal.Parse(txtBoxPrecio.Text);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString());
            }

            if (articulo.Id == 0)
            {
                MessageBox.Show("Artículo agregado correctamente.");
                nuevo_modificado.AgregarArticulo(articulo);
            }
            else
            {
                MessageBox.Show("Artículo modificado correctamente.");
                nuevo_modificado.ModificarArticulo(articulo);
            }

            this.Close();
        }

    }
}
