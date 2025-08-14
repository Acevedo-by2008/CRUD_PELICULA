using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Modelo;

namespace vistas
{
    public partial class frmPeliculas: Form
    {
        public frmPeliculas()
        {
            InitializeComponent();
        }

        private void frmPeliculas_Load(object sender, EventArgs e)
        {
            MostrarPeliculas();
        }
        private void MostrarPeliculas()
        {
            dgvPeliculas.DataSource = null;
            dgvPeliculas.DataSource = peliculas.cargarPelicula();
        }

        private void btnAgregar_Click(object sender, EventArgs e)
        {
            peliculas p = new peliculas();
            p.Nombre = txtNombre.Text;
            p.Director =txtDirector.Text;
            p.FechaLanzamiento =dtpFecha.Value;
            p.InsertarPelicula();
            MostrarPeliculas();
        }

        private void btnEliminar_Click(object sender, EventArgs e)
        {
            int id = int.Parse(dgvPeliculas.CurrentRow.Cells[0].Value.ToString());
            peliculas p = new peliculas();

            if(p.EliminarPelicula(id) == true)
            {
                MessageBox.Show("Pelicula eliminada correctamente");
                MostrarPeliculas();
            }
            else
            {
                MessageBox.Show("Error al eliminar la pelicula");
            }
        }

        private void btnActualizar_Click(object sender, EventArgs e)
        {
            peliculas p = new peliculas();
            p.Nombre = txtNombre.Text;
            p.Director=txtDirector.Text;
            p.FechaLanzamiento=dtpFecha.Value;
            p.Id= int.Parse(dgvPeliculas.CurrentRow.Cells[0].Value.ToString());
            if (p.ActualizarPeliculas() == true)
            {
               
                MostrarPeliculas();
            }
            else
            {
                MessageBox.Show("Error al actualizar la pelicula");
            }
        }

        private void dgvPeliculas_DoubleClick(object sender, EventArgs e)
        {
            txtNombre.Text = dgvPeliculas.CurrentRow.Cells[1].Value.ToString();
            txtDirector.Text = dgvPeliculas.CurrentRow.Cells[2].Value.ToString();
            dtpFecha.Value = DateTime.Parse(dgvPeliculas.CurrentRow.Cells[3].Value.ToString());
        }
    }
}
