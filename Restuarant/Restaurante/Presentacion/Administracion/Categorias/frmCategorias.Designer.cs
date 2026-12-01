namespace Restaurante.Presentacion.Administracion.Categorias
{
    partial class frmCategorias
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

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            splitContainer1 = new SplitContainer();
            btn_listar = new Button();
            btn_insertar = new Button();
            btn_editar = new Button();
            btn_eliminar = new Button();
            ((System.ComponentModel.ISupportInitialize)splitContainer1).BeginInit();
            splitContainer1.Panel1.SuspendLayout();
            splitContainer1.SuspendLayout();
            SuspendLayout();
            // 
            // splitContainer1
            // 
            splitContainer1.Dock = DockStyle.Fill;
            splitContainer1.Location = new Point(0, 0);
            splitContainer1.Name = "splitContainer1";
            // 
            // splitContainer1.Panel1
            // 
            splitContainer1.Panel1.Controls.Add(btn_listar);
            splitContainer1.Panel1.Controls.Add(btn_insertar);
            splitContainer1.Panel1.Controls.Add(btn_editar);
            splitContainer1.Panel1.Controls.Add(btn_eliminar);
            splitContainer1.Size = new Size(449, 283);
            splitContainer1.SplitterDistance = 89;
            splitContainer1.TabIndex = 0;
            splitContainer1.SplitterMoved += splitContainer1_SplitterMoved;
            // 
            // btn_listar
            // 
            btn_listar.AutoSize = true;
            btn_listar.Dock = DockStyle.Bottom;
            btn_listar.Location = new Point(0, -1);
            btn_listar.Name = "btn_listar";
            btn_listar.Size = new Size(89, 71);
            btn_listar.TabIndex = 3;
            btn_listar.Text = "Listar";
            btn_listar.UseVisualStyleBackColor = true;
            btn_listar.Click += btn_listar_Click;
            // 
            // btn_insertar
            // 
            btn_insertar.AutoSize = true;
            btn_insertar.Dock = DockStyle.Bottom;
            btn_insertar.Location = new Point(0, 70);
            btn_insertar.Name = "btn_insertar";
            btn_insertar.Size = new Size(89, 71);
            btn_insertar.TabIndex = 2;
            btn_insertar.Text = "Insertar";
            btn_insertar.UseVisualStyleBackColor = true;
            btn_insertar.Click += btn_insertar_Click;
            // 
            // btn_editar
            // 
            btn_editar.AutoSize = true;
            btn_editar.Dock = DockStyle.Bottom;
            btn_editar.Location = new Point(0, 141);
            btn_editar.Name = "btn_editar";
            btn_editar.Size = new Size(89, 71);
            btn_editar.TabIndex = 1;
            btn_editar.Text = "Editar";
            btn_editar.UseVisualStyleBackColor = true;
            btn_editar.Click += btn_editar_Click;
            // 
            // btn_eliminar
            // 
            btn_eliminar.AutoSize = true;
            btn_eliminar.Dock = DockStyle.Bottom;
            btn_eliminar.Location = new Point(0, 212);
            btn_eliminar.Name = "btn_eliminar";
            btn_eliminar.Size = new Size(89, 71);
            btn_eliminar.TabIndex = 0;
            btn_eliminar.Text = "Eliminar";
            btn_eliminar.UseVisualStyleBackColor = true;
            // 
            // frmCategorias
            // 
            AutoScaleDimensions = new SizeF(11F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(449, 283);
            Controls.Add(splitContainer1);
            Font = new Font("Segoe UI", 14F);
            FormBorderStyle = FormBorderStyle.Fixed3D;
            Margin = new Padding(5);
            Name = "frmCategorias";
            Text = "frmCategorias";
            splitContainer1.Panel1.ResumeLayout(false);
            splitContainer1.Panel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)splitContainer1).EndInit();
            splitContainer1.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private SplitContainer splitContainer1;
        private Button btn_eliminar;
        private Button btn_listar;
        private Button btn_insertar;
        private Button btn_editar;
    }
}