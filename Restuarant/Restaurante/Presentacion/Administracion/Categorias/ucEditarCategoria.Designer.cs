namespace Restaurante.Presentacion.Administracion.Categorias
{
    partial class ucEditarCategoria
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
            button1 = new Button();
            label1 = new Label();
            txtNombre = new TextBox();
            label2 = new Label();
            button2 = new Button();
            SuspendLayout();
            // 
            // button1
            // 
            button1.Location = new Point(40, 138);
            button1.Name = "button1";
            button1.Size = new Size(98, 35);
            button1.TabIndex = 0;
            button1.Text = "Guardar";
            button1.UseVisualStyleBackColor = true;
            button1.Click += button1_Click;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(40, 72);
            label1.Name = "label1";
            label1.Size = new Size(194, 25);
            label1.TabIndex = 1;
            label1.Text = "Nombre de Categoria";
            // 
            // txtNombre
            // 
            txtNombre.Location = new Point(40, 100);
            txtNombre.Name = "txtNombre";
            txtNombre.Size = new Size(202, 32);
            txtNombre.TabIndex = 2;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 20F);
            label2.Location = new Point(33, 22);
            label2.Name = "label2";
            label2.Size = new Size(209, 37);
            label2.TabIndex = 3;
            label2.Text = "Editar Categoria";
            // 
            // button2
            // 
            button2.Location = new Point(144, 138);
            button2.Name = "button2";
            button2.Size = new Size(98, 35);
            button2.TabIndex = 4;
            button2.Text = "Cancelar";
            button2.UseVisualStyleBackColor = true;
            button2.Click += button2_Click;
            // 
            // ucEditarCategoria
            // 
            AutoScaleDimensions = new SizeF(11F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            Controls.Add(button2);
            Controls.Add(label2);
            Controls.Add(txtNombre);
            Controls.Add(label1);
            Controls.Add(button1);
            Font = new Font("Segoe UI", 14F);
            Margin = new Padding(5);
            Name = "ucEditarCategoria";
            Size = new Size(283, 211);
            Load += ucEditarCategoria_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button button1;
        private Label label1;
        private TextBox txtNombre;
        private Label label2;
        private Button button2;
    }
}
