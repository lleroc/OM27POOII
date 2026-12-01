using Restaurante.Negocio;


namespace Restaurante.Presentacion.Administracion.Categorias
{
    public partial class usInsertarCategoria : UserControl
    {
        private readonly CategoriasServicio _categoriasServicio =
            new CategoriasServicio();
        public usInsertarCategoria()
        {
            InitializeComponent();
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
                if (_categoriasServicio.insertar(categoria))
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

        private void btnCancelar_Click(object sender, EventArgs e)
        {
            txtNombre.Text = "";
        }
    }
}
