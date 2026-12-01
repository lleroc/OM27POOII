using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace Restaurante.Presentacion.Administracion.Categorias
{
    public partial class frmCategorias : Form
    {
        public frmCategorias()
        {
            InitializeComponent();
        }

        private void splitContainer1_SplitterMoved(object sender, SplitterEventArgs e)
        {

        }

        private void btn_listar_Click(object sender, EventArgs e)
        {
            var uclistar = new ucListaCategorias();
            splitContainer1.Panel2.Controls.Clear();
            splitContainer1.Panel2.Controls.Add(uclistar);

        }

        private void btn_insertar_Click(object sender, EventArgs e)
        {
            var ucInsertar = new Presentacion.Administracion.Categorias.usInsertarCategoria();
            splitContainer1.Panel2.Controls.Clear();
            splitContainer1.Panel2.Controls.Add(ucInsertar);
        }

        private void btn_editar_Click(object sender, EventArgs e)
        {
            int id = 0;
            ListBox lstCatgorias = splitContainer1.Panel2.Controls["lstCategorias"] as ListBox;
            id = (int) lstCatgorias.SelectedValue;
            var ucEditarCategoria = new ucEditarCategoria(id);
            splitContainer1.Panel2.Controls.Add(ucEditarCategoria);

        }
    }
}
