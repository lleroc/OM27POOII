namespace Jardineria
{
    using System.Drawing;
    using System.Windows.Forms;
    using System;
    using System.IO;
    using System.Linq;
    using Jardineria.Negocios;
    using Jardineria.Datos.Entidades;
    public partial class Form1 : Form
    {
        private string nombreImagen = string.Empty;
        private readonly gamProductosService _gamProductosService = 
            new gamProductosService();
        public Form1()
        {
            InitializeComponent();
            pbImagen.AllowDrop = true;
        }

        private void pbImagen_DragEnter(object sender, DragEventArgs e)
        {
            e.Effect = DragDropEffects.None;
            if (e.Data.GetDataPresent(DataFormats.FileDrop))
            {
                string[] files = (string[])e.Data.GetData(DataFormats.FileDrop);
                if (files.Length > 0 && EsImagen(files[0]))
                {
                    e.Effect = DragDropEffects.Copy;
                }
            }
        }
        public bool EsImagen(string filePath)
        {
            string[] validExtensions = { ".jpg", ".jpeg", ".png", ".gif", ".bmp" };
            string fileExtension = Path.GetExtension(filePath).ToLower();
            return validExtensions.Contains(fileExtension);
        }

        private void pbImagen_DragDrop(object sender, DragEventArgs e)
        {
            try
            {
                string[] archivos = (string[])e.Data.GetData(DataFormats.FileDrop);
                string origen = archivos[0];

                string carpeta = Path.Combine(Application.StartupPath,
                    "Images", "Gama", Path.GetFileName(origen));
                Directory.CreateDirectory(carpeta);

                nombreImagen = Guid.NewGuid().ToString() + Path.GetExtension(origen);
                string destino = Path.Combine(carpeta, nombreImagen);


                //File.Copy(origen, carpeta , true);
                using (var imagen = Image.FromFile(origen))
                {
                    File.Copy(origen, destino);
                    pbImagen.Image?.Dispose();
                    pbImagen.Image = new Bitmap(imagen);
                }

            }
            catch (Exception ex)
            {

                throw;
            }
        }

        private void btnGuardar_Click(object sender, EventArgs e)
        {
            var gama = new gama_producto
            {
                gama = txtNombre.Text,
                descripcion_texto = txtDescripcion.Text,
                descripcion_html = txtDescripcionHtml.Text,
                imagen = nombreImagen
            };
            if (_gamProductosService.insertar(gama))
            {

                string carpeta = Path.GetFullPath("Images/Gama/");
                nombreImagen = Guid.NewGuid().ToString() + Path.GetExtension(pbImagen.ImageLocation);
                pbImagen.Image.Save(Path.Combine(carpeta, nombreImagen));
                MessageBox.Show("Gama guardada correctamente.");
            }
            else {
                MessageBox.Show("Error al guardar la gama.");
            }
        }
    }

}
