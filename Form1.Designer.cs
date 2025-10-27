namespace Transacciones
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
            btnBuscar = new Button();
            btnDescontinuar = new Button();
            dgvVenta = new DataGridView();
            ProductoID = new DataGridViewTextBoxColumn();
            CodigoBarras = new DataGridViewTextBoxColumn();
            Nombre = new DataGridViewTextBoxColumn();
            Descontinuado = new DataGridViewTextBoxColumn();
            PrecioVenta = new DataGridViewTextBoxColumn();
            Descripcion = new DataGridViewTextBoxColumn();
            FechaCreacion = new DataGridViewTextBoxColumn();
            label1 = new Label();
            txtCodigoBarras = new TextBox();
            ((System.ComponentModel.ISupportInitialize)dgvVenta).BeginInit();
            SuspendLayout();
            // 
            // btnBuscar
            // 
            btnBuscar.Location = new Point(424, 13);
            btnBuscar.Margin = new Padding(3, 2, 3, 2);
            btnBuscar.Name = "btnBuscar";
            btnBuscar.Size = new Size(120, 27);
            btnBuscar.TabIndex = 0;
            btnBuscar.Text = "Buscar";
            btnBuscar.UseVisualStyleBackColor = true;
            btnBuscar.Click += btnBuscar_Click;
            // 
            // btnDescontinuar
            // 
            btnDescontinuar.FlatAppearance.BorderColor = Color.Lime;
            btnDescontinuar.FlatAppearance.MouseDownBackColor = Color.FromArgb(224, 224, 224);
            btnDescontinuar.Location = new Point(839, 393);
            btnDescontinuar.Margin = new Padding(3, 2, 3, 2);
            btnDescontinuar.Name = "btnDescontinuar";
            btnDescontinuar.Size = new Size(120, 27);
            btnDescontinuar.TabIndex = 1;
            btnDescontinuar.Text = "Descontinuar";
            btnDescontinuar.UseVisualStyleBackColor = true;
            btnDescontinuar.Click += btnDescontinuar_Click;
            // 
            // dgvVenta
            // 
            dgvVenta.AllowUserToAddRows = false;
            dgvVenta.AllowUserToDeleteRows = false;
            dgvVenta.AllowUserToOrderColumns = true;
            dgvVenta.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvVenta.Columns.AddRange(new DataGridViewColumn[] { ProductoID, CodigoBarras, Nombre, Descontinuado, PrecioVenta, Descripcion, FechaCreacion });
            dgvVenta.Location = new Point(12, 48);
            dgvVenta.Margin = new Padding(3, 2, 3, 2);
            dgvVenta.Name = "dgvVenta";
            dgvVenta.ReadOnly = true;
            dgvVenta.RowHeadersWidth = 51;
            dgvVenta.Size = new Size(947, 341);
            dgvVenta.TabIndex = 2;
            // 
            // ProductoID
            // 
            ProductoID.HeaderText = "ID";
            ProductoID.MinimumWidth = 6;
            ProductoID.Name = "ProductoID";
            ProductoID.ReadOnly = true;
            ProductoID.Width = 125;
            // 
            // CodigoBarras
            // 
            CodigoBarras.HeaderText = "Código de Barras";
            CodigoBarras.MinimumWidth = 6;
            CodigoBarras.Name = "CodigoBarras";
            CodigoBarras.ReadOnly = true;
            CodigoBarras.Width = 125;
            // 
            // Nombre
            // 
            Nombre.HeaderText = "Producto";
            Nombre.MinimumWidth = 6;
            Nombre.Name = "Nombre";
            Nombre.ReadOnly = true;
            Nombre.Width = 125;
            // 
            // Descontinuado
            // 
            Descontinuado.HeaderText = "Descontinuado";
            Descontinuado.MinimumWidth = 6;
            Descontinuado.Name = "Descontinuado";
            Descontinuado.ReadOnly = true;
            Descontinuado.Width = 125;
            // 
            // PrecioVenta
            // 
            PrecioVenta.HeaderText = "Precio";
            PrecioVenta.MinimumWidth = 6;
            PrecioVenta.Name = "PrecioVenta";
            PrecioVenta.ReadOnly = true;
            PrecioVenta.Width = 125;
            // 
            // Descripcion
            // 
            Descripcion.HeaderText = "Descripción";
            Descripcion.MinimumWidth = 6;
            Descripcion.Name = "Descripcion";
            Descripcion.ReadOnly = true;
            Descripcion.Width = 125;
            // 
            // FechaCreacion
            // 
            FechaCreacion.FillWeight = 130F;
            FechaCreacion.HeaderText = "Fecha de Alta";
            FechaCreacion.MinimumWidth = 6;
            FechaCreacion.Name = "FechaCreacion";
            FechaCreacion.ReadOnly = true;
            FechaCreacion.Width = 145;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(12, 13);
            label1.Name = "label1";
            label1.Size = new Size(115, 19);
            label1.TabIndex = 3;
            label1.Text = "Código de barras:";
            // 
            // txtCodigoBarras
            // 
            txtCodigoBarras.Location = new Point(143, 12);
            txtCodigoBarras.Margin = new Padding(3, 2, 3, 2);
            txtCodigoBarras.Name = "txtCodigoBarras";
            txtCodigoBarras.Size = new Size(275, 26);
            txtCodigoBarras.TabIndex = 4;
            txtCodigoBarras.KeyDown += txtCodigoBarras_KeyDown;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 19F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.MenuHighlight;
            ClientSize = new Size(975, 428);
            Controls.Add(txtCodigoBarras);
            Controls.Add(label1);
            Controls.Add(dgvVenta);
            Controls.Add(btnDescontinuar);
            Controls.Add(btnBuscar);
            Font = new Font("Ink Free", 9F);
            Margin = new Padding(3, 2, 3, 2);
            Name = "Form1";
            Text = "Productos";
            ((System.ComponentModel.ISupportInitialize)dgvVenta).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button btnBuscar;
        private Button btnDescontinuar;
        private DataGridView dgvVenta;
        private Label label1;
        private TextBox txtCodigoBarras;
        private DataGridViewTextBoxColumn ProductoID;
        private DataGridViewTextBoxColumn CodigoBarras;
        private DataGridViewTextBoxColumn Nombre;
        private DataGridViewTextBoxColumn Descontinuado;
        private DataGridViewTextBoxColumn PrecioVenta;
        private DataGridViewTextBoxColumn Descripcion;
        private DataGridViewTextBoxColumn FechaCreacion;
    }
}
