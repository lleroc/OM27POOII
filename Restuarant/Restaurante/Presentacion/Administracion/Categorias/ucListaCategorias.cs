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
    public partial class ucListaCategorias : UserControl
    {
        public readonly CategoriasServicio _categoriaSevice =
            new CategoriasServicio();
        public ucListaCategorias()
        {
            InitializeComponent();
        }

        private void ucListaCategorias_Load(object sender, EventArgs e)
        {
            lstCategorias.DataSource = _categoriaSevice.todos();
            lstCategorias.ValueMember = "id";
            lstCategorias.DisplayMember = "detalle";
        }
    }
}
