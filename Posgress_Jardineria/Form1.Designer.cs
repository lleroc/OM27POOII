namespace Posgress_Jardineria
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            txtNombre = new TextBox();
            label1 = new Label();
            btnNuevo = new Button();
            label2 = new Label();
            label3 = new Label();
            txtDescripcion = new TextBox();
            label4 = new Label();
            txtDescripcionHtml = new TextBox();
            pbImagen = new PictureBox();
            btnEditar = new Button();
            btnEliminar = new Button();
            btnCancelar = new Button();
            lstLista = new ListBox();
            btnGuardar = new Button();
            btnPosgres = new Button();
            btnMysql = new Button();
            btnSP = new Button();
            dgvResporte = new DataGridView();
            btnReporte = new Button();
            label5 = new Label();
            txtPais = new TextBox();
            ((System.ComponentModel.ISupportInitialize)pbImagen).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dgvResporte).BeginInit();
            SuspendLayout();
            // 
            // txtNombre
            // 
            txtNombre.Location = new Point(25, 71);
            txtNombre.Name = "txtNombre";
            txtNombre.Size = new Size(100, 23);
            txtNombre.TabIndex = 0;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(25, 53);
            label1.Name = "label1";
            label1.Size = new Size(51, 15);
            label1.TabIndex = 1;
            label1.Text = "Nombre";
            // 
            // btnNuevo
            // 
            btnNuevo.Location = new Point(25, 196);
            btnNuevo.Name = "btnNuevo";
            btnNuevo.Size = new Size(75, 23);
            btnNuevo.TabIndex = 2;
            btnNuevo.Text = "Nuevo";
            btnNuevo.UseVisualStyleBackColor = true;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(87, 9);
            label2.Name = "label2";
            label2.Size = new Size(122, 15);
            label2.TabIndex = 3;
            label2.Text = "Gestion de Categorias";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(25, 98);
            label3.Name = "label3";
            label3.Size = new Size(69, 15);
            label3.TabIndex = 5;
            label3.Text = "Descripcion";
            // 
            // txtDescripcion
            // 
            txtDescripcion.Location = new Point(25, 116);
            txtDescripcion.Name = "txtDescripcion";
            txtDescripcion.Size = new Size(100, 23);
            txtDescripcion.TabIndex = 4;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(25, 149);
            label4.Name = "label4";
            label4.Size = new Size(99, 15);
            label4.TabIndex = 7;
            label4.Text = "Descripcion Html";
            // 
            // txtDescripcionHtml
            // 
            txtDescripcionHtml.Location = new Point(25, 167);
            txtDescripcionHtml.Name = "txtDescripcionHtml";
            txtDescripcionHtml.Size = new Size(100, 23);
            txtDescripcionHtml.TabIndex = 6;
            // 
            // pbImagen
            // 
            pbImagen.Location = new Point(131, 71);
            pbImagen.Name = "pbImagen";
            pbImagen.Size = new Size(50, 42);
            pbImagen.TabIndex = 8;
            pbImagen.TabStop = false;
            pbImagen.DragDrop += pbImagen_DragDrop;
            pbImagen.DragEnter += pbImagen_DragEnter;
            // 
            // btnEditar
            // 
            btnEditar.Location = new Point(25, 225);
            btnEditar.Name = "btnEditar";
            btnEditar.Size = new Size(75, 23);
            btnEditar.TabIndex = 9;
            btnEditar.Text = "Editar";
            btnEditar.UseVisualStyleBackColor = true;
            // 
            // btnEliminar
            // 
            btnEliminar.Location = new Point(25, 254);
            btnEliminar.Name = "btnEliminar";
            btnEliminar.Size = new Size(75, 23);
            btnEliminar.TabIndex = 10;
            btnEliminar.Text = "Eliminar";
            btnEliminar.UseVisualStyleBackColor = true;
            // 
            // btnCancelar
            // 
            btnCancelar.Location = new Point(25, 283);
            btnCancelar.Name = "btnCancelar";
            btnCancelar.Size = new Size(75, 23);
            btnCancelar.TabIndex = 11;
            btnCancelar.Text = "Cancelar";
            btnCancelar.UseVisualStyleBackColor = true;
            // 
            // lstLista
            // 
            lstLista.FormattingEnabled = true;
            lstLista.Location = new Point(187, 63);
            lstLista.Name = "lstLista";
            lstLista.Size = new Size(95, 64);
            lstLista.TabIndex = 12;
            // 
            // btnGuardar
            // 
            btnGuardar.Location = new Point(25, 312);
            btnGuardar.Name = "btnGuardar";
            btnGuardar.Size = new Size(75, 23);
            btnGuardar.TabIndex = 13;
            btnGuardar.Text = "guardar";
            btnGuardar.UseVisualStyleBackColor = true;
            btnGuardar.Click += btnGuardar_Click;
            // 
            // btnPosgres
            // 
            btnPosgres.Location = new Point(187, 133);
            btnPosgres.Name = "btnPosgres";
            btnPosgres.Size = new Size(83, 23);
            btnPosgres.TabIndex = 14;
            btnPosgres.Text = "PostgresSql";
            btnPosgres.UseVisualStyleBackColor = true;
            btnPosgres.Click += btnPosgres_Click;
            // 
            // btnMysql
            // 
            btnMysql.Location = new Point(195, 162);
            btnMysql.Name = "btnMysql";
            btnMysql.Size = new Size(75, 23);
            btnMysql.TabIndex = 15;
            btnMysql.Text = "MySql";
            btnMysql.UseVisualStyleBackColor = true;
            btnMysql.Click += btnMysql_Click;
            // 
            // btnSP
            // 
            btnSP.Location = new Point(174, 191);
            btnSP.Name = "btnSP";
            btnSP.Size = new Size(108, 23);
            btnSP.TabIndex = 16;
            btnSP.Text = "SP - PostgresSql";
            btnSP.UseVisualStyleBackColor = true;
            btnSP.Click += btnSP_Click;
            // 
            // dgvResporte
            // 
            dgvResporte.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvResporte.Location = new Point(288, 64);
            dgvResporte.Name = "dgvResporte";
            dgvResporte.Size = new Size(328, 262);
            dgvResporte.TabIndex = 17;
            // 
            // btnReporte
            // 
            btnReporte.Location = new Point(508, 332);
            btnReporte.Name = "btnReporte";
            btnReporte.Size = new Size(108, 23);
            btnReporte.TabIndex = 18;
            btnReporte.Text = "Reporte";
            btnReporte.UseVisualStyleBackColor = true;
            btnReporte.Click += btnReporte_Click;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(288, 314);
            label5.Name = "label5";
            label5.Size = new Size(51, 15);
            label5.TabIndex = 20;
            label5.Text = "Nombre";
            // 
            // txtPais
            // 
            txtPais.Location = new Point(288, 332);
            txtPais.Name = "txtPais";
            txtPais.Size = new Size(100, 23);
            txtPais.TabIndex = 19;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(628, 360);
            Controls.Add(label5);
            Controls.Add(txtPais);
            Controls.Add(btnReporte);
            Controls.Add(dgvResporte);
            Controls.Add(btnSP);
            Controls.Add(btnMysql);
            Controls.Add(btnPosgres);
            Controls.Add(btnGuardar);
            Controls.Add(lstLista);
            Controls.Add(btnCancelar);
            Controls.Add(btnEliminar);
            Controls.Add(btnEditar);
            Controls.Add(pbImagen);
            Controls.Add(label4);
            Controls.Add(txtDescripcionHtml);
            Controls.Add(label3);
            Controls.Add(txtDescripcion);
            Controls.Add(label2);
            Controls.Add(btnNuevo);
            Controls.Add(label1);
            Controls.Add(txtNombre);
            Name = "Form1";
            Text = "Form1";
            ((System.ComponentModel.ISupportInitialize)pbImagen).EndInit();
            ((System.ComponentModel.ISupportInitialize)dgvResporte).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TextBox txtNombre;
        private Label label1;
        private Button btnNuevo;
        private Label label2;
        private Label label3;
        private TextBox txtDescripcion;
        private Label label4;
        private TextBox txtDescripcionHtml;
        private PictureBox pbImagen;
        private Button btnEditar;
        private Button btnEliminar;
        private Button btnCancelar;
        private ListBox lstLista;
        private Button btnGuardar;
        private Button btnPosgres;
        private Button btnMysql;
        private Button btnSP;
        private DataGridView dgvResporte;
        private Button btnReporte;
        private Label label5;
        private TextBox txtPais;
    }
}
