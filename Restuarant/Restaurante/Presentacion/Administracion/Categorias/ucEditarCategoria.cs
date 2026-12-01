using Restaurante.Negocio;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace Restaurante.Presentacion.Administracion.Categorias
{
    public partial class ucEditarCategoria : UserControl
    {
        int _id = 0;
        public readonly CategoriasServicio _categoriasServicio =
            new CategoriasServicio();

        public ucEditarCategoria(int id)
        {
            InitializeComponent();
            _id = id;
        }

        private void ucEditarCategoria_Load(object sender, EventArgs e)
        {
            var categoria = _categoriasServicio.uno(_id);
            txtNombre.Text = categoria.detalle;
        }

        private void button2_Click(object sender, EventArgs e)
        {
            txtNombre.Text = "";
        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (txtNombre.Text.Trim() == "" || txtNombre.Text.Trim() == string.Empty)
            {
                MessageBox.Show("Complete el nombre de la categoria para guardar");
                return;
            }
            try
            {
                var categoria = new Datos.Entidades.Categorias
                {
                    detalle = txtNombre.Text.Trim()
                };
                if (_categoriasServicio.atualizar(categoria))
                {
                    MessageBox.Show("Se guardo con exito");
                }
                else
                {
                    MessageBox.Show("Ocurrio un error al guardar");
                }

            }
            catch (Exception ex)
            {
                MessageBox.Show("Ocurrio un eror al guardar" + ex);
            }
        }
    }
}
