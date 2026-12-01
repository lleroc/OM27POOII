namespace Restaurante.Presentacion.Administracion.Categorias
{
    partial class usInsertarCategoria
    {
        /// <summary> 
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary> 
        /// Clean up any resources being used.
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

        #region Component Designer generated code

        /// <summary> 
        /// Required method for Designer support - do not modify 
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            btnGuardar = new Button();
            btnCancelar = new Button();
            label1 = new Label();
            label2 = new Label();
            txtNombre = new TextBox();
            SuspendLayout();
            // 
            // btnGuardar
            // 
            btnGuardar.Location = new Point(32, 147);
            btnGuardar.Name = "btnGuardar";
            btnGuardar.Size = new Size(121, 65);
            btnGuardar.TabIndex = 0;
            btnGuardar.Text = "Guardar";
            btnGuardar.UseVisualStyleBackColor = true;
            btnGuardar.Click += button1_Click;
            // 
            // btnCancelar
            // 
            btnCancelar.Location = new Point(159, 147);
            btnCancelar.Name = "btnCancelar";
            btnCancelar.Size = new Size(121, 65);
            btnCancelar.TabIndex = 1;
            btnCancelar.Text = "Cancelar";
            btnCancelar.UseVisualStyleBackColor = true;
            btnCancelar.Click += btnCancelar_Click;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 18F);
            label1.Location = new Point(19, 9);
            label1.Name = "label1";
            label1.Size = new Size(248, 32);
            label1.TabIndex = 2;
            label1.Text = "Gestion de Categorias";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(53, 67);
            label2.Name = "label2";
            label2.Size = new Size(214, 25);
            label2.TabIndex = 3;
            label2.Text = "Nombre de la Categoria";
            // 
            // txtNombre
            // 
            txtNombre.Location = new Point(53, 95);
            txtNombre.Name = "txtNombre";
            txtNombre.Size = new Size(197, 32);
            txtNombre.TabIndex = 4;
            // 
            // usInsertarCategoria
            // 
            AutoScaleDimensions = new SizeF(11F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            Controls.Add(txtNombre);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(btnCancelar);
            Controls.Add(btnGuardar);
            Font = new Font("Segoe UI", 14F);
            Margin = new Padding(5);
            Name = "usInsertarCategoria";
            Size = new Size(318, 215);
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button btnGuardar;
        private Button btnCancelar;
        private Label label1;
        private Label label2;
        private TextBox txtNombre;
    }
}
