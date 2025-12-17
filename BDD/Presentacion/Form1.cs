using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using ConexionDB;
using Dominio;


namespace Presentacion
{
    public partial class Form1 : Form
    {
        private List<Articulo> listaArticulos;
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            CargarDgv(); // Llama a la funcion para cargar DGV
            dgvListaArticulos.Columns["UrlImagen"].Visible = false; // Esto no muestra la columna del la URL.
            dgvListaArticulos.Columns["Id"].Visible = false;
            dgvListaArticulos.Columns["Codigo"].Visible = false;
            dgvListaArticulos.Columns["Descripcion"].Visible = false;
            dgvListaArticulos.Columns["Marca"].Visible = false;
            dgvListaArticulos.Columns["Categoria"].Visible = false;

            // (PUNTO 2) //
            cboCampo.Items.Add("Código");
            cboCampo.Items.Add("Nombre");
            cboCampo.Items.Add("Marca");
            cboCampo.Items.Add("Categoría");
        }

        // ----- PUNTO 1 ----- //
        private void CargarDgv()
        {
            ArticuloNegocio conexion = new ArticuloNegocio();

            listaArticulos = conexion.ListarArticulos(); // Guarda los articulos en la variable.
            dgvListaArticulos.DataSource = listaArticulos; // Carga los datos de la variable en el DGV.
            picBox.Load(listaArticulos[0].UrlImagen); // Al cargar el picture box le asigna la primer imagen a la primera row.
        }

        private void dgvListaArticulos_SelectionChanged(object sender, EventArgs e) 
        {
            Articulo seleccionado = (Articulo)dgvListaArticulos.CurrentRow.DataBoundItem; // Cambia de imagen al cambiar de row.
            CargarImagen(seleccionado.UrlImagen); // Llama a la funcion para cargar imagen.
        }

        private void CargarImagen(string imagen) 
        {
            try
            {
                picBox.Load(imagen);
            }
            catch (Exception)
            {
                picBox.Load("https://encrypted-tbn0.gstatic.com/images?q=tbn:ANd9GcSk8RLjeIEybu1xwZigumVersvGJXzhmG8-0Q&s"); // Carga imagen default si no puede acceder a la original.
            }
        }

        // ----- PUNTO 2 ----- //
        private void cboCampo_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cboCampo.SelectedItem != null) // Esta validacion sirve para no romper boton para borrar filtros.
            {
                string opcion = cboCampo.SelectedItem.ToString();

                if (opcion == "Código")
                {
                    cboCriterio.Items.Clear();
                    cboCriterio.Items.Add("Igual a");
                }
                else
                {
                    cboCriterio.Items.Clear();
                    cboCriterio.Items.Add("Empieza con");
                    cboCriterio.Items.Add("Contiene");
                    cboCriterio.Items.Add("Igual a");
                }
            }
        }
        private void btnBuscar_Click(object sender, EventArgs e)
        {
            ArticuloNegocio articuloFiltrado = new ArticuloNegocio();

            if (cboCampo.SelectedItem == null) // Esta validacion sirve por si el combo box campo esta vacio no se rompa la ejecucion.
            {
                MessageBox.Show("Seleccionar un campo antes de buscar.");
                return;
            }
            string campo = cboCampo.SelectedItem.ToString();
            if (cboCriterio.SelectedItem == null) // Esta validacion sirve por si el combo box criterio esta vacio no se rompa la ejecucion.
            {
                MessageBox.Show("Seleccionar un criterio antes de buscar.");
                return;
            }
            string criterio = cboCriterio.SelectedItem.ToString();
            string filtro = txtBoxFiltro.Text;

            dgvListaArticulos.DataSource = articuloFiltrado.Filtrar(campo, criterio, filtro); // Le carga al DGV lo que obtenga de el metodo filtrar.
        }
        
        private void btnBorrarFiltros_Click(object sender, EventArgs e)
        {
            cboCampo.SelectedIndex = -1; // Esto borra la seleccion del combo box.
            cboCriterio.SelectedIndex = -1; // Esto borra la seleccion del combo box.
            txtBoxFiltro.Text = ""; // Esto borra la seleccion del text box.
            CargarDgv(); // Vuelve a cargar el DGV.
        }

        // ----- PUNTO 3 ----- //
        private void btnAgregar_Click(object sender, EventArgs e)
        {
            frmAltaArticulo altaArticulo = new frmAltaArticulo();
            altaArticulo.ShowDialog();
            CargarDgv(); // Actuliza el DGV una vez agregado el articulo.
        }

        // ----- PUNTO 4 ----- //
        private void btnModificar_Click(object sender, EventArgs e)
        {
            Articulo seleccionado; // Creamos una variable tipo Articulo.
            seleccionado = (Articulo)dgvListaArticulos.CurrentRow.DataBoundItem; // A la variable le asignamos todos los datos de la row seleccionada.

            frmAltaArticulo modificarArticulo = new frmAltaArticulo(seleccionado); // Le pasamos a la otra ventana el articulo con los datos precargados.
            modificarArticulo.ShowDialog();
            CargarDgv(); // Actuliza el DGV una vez modificado el articulo.
        }

        // ----- PUNTO 5 ----- //
        private void btnEliminar_Click(object sender, EventArgs e)
        {
            try
            {
                Articulo seleccionado;
                ArticuloNegocio articulo = new ArticuloNegocio();

                // Esto tira un messagebox con 2 botones para aceptar o cancelar, el resultado se guarda y dependiendo la eleccion el articulo se borra o no.
                DialogResult mensaje = MessageBox.Show("¿Desea eliminar el artículo? Se eliminará permanentemente.", "Eliminar artículo.", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
                if (mensaje == DialogResult.Yes)
                {
                    seleccionado = (Articulo)dgvListaArticulos.CurrentRow.DataBoundItem;
                    articulo.EliminarArticulo(seleccionado);
                    MessageBox.Show("Artículo eliminado correctamente.");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString());
            }
            CargarDgv();
        }

        // ----- PUNTO 6 ----- //
        private void btnDetalle_Click(object sender, EventArgs e)
        {
            Articulo seleccionado;
            seleccionado = (Articulo)dgvListaArticulos.CurrentRow.DataBoundItem;

            Form3 verDetalle = new Form3(seleccionado);
            verDetalle.ShowDialog();
        }
    }
}
