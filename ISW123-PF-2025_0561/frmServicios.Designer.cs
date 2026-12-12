namespace ISW123_PF_2025_0561
{
    partial class frmServicios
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
            btnLimpiar = new Button();
            btnGuardar = new Button();
            btnNuevo = new Button();
            dgvServicios = new DataGridView();
            label6 = new Label();
            txtBuscar = new TextBox();
            txtNombre = new TextBox();
            txtCodigo = new TextBox();
            label3 = new Label();
            label2 = new Label();
            label1 = new Label();
            btnEliminar = new Button();
            nudPrecio = new NumericUpDown();
            nudDuracion = new NumericUpDown();
            label4 = new Label();
            label5 = new Label();
            ((System.ComponentModel.ISupportInitialize)dgvServicios).BeginInit();
            ((System.ComponentModel.ISupportInitialize)nudPrecio).BeginInit();
            ((System.ComponentModel.ISupportInitialize)nudDuracion).BeginInit();
            SuspendLayout();
            // 
            // btnLimpiar
            // 
            btnLimpiar.Font = new Font("Snap ITC", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnLimpiar.Location = new Point(382, 199);
            btnLimpiar.Name = "btnLimpiar";
            btnLimpiar.Size = new Size(173, 44);
            btnLimpiar.TabIndex = 50;
            btnLimpiar.Text = "Limpiar";
            btnLimpiar.UseVisualStyleBackColor = true;
            btnLimpiar.Click += btnLimpiar_Click;
            // 
            // btnGuardar
            // 
            btnGuardar.Font = new Font("Snap ITC", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnGuardar.Location = new Point(201, 199);
            btnGuardar.Name = "btnGuardar";
            btnGuardar.Size = new Size(175, 44);
            btnGuardar.TabIndex = 49;
            btnGuardar.Text = "Guardar";
            btnGuardar.UseVisualStyleBackColor = true;
            btnGuardar.Click += btnGuardar_Click;
            // 
            // btnNuevo
            // 
            btnNuevo.Font = new Font("Snap ITC", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnNuevo.Location = new Point(51, 199);
            btnNuevo.Name = "btnNuevo";
            btnNuevo.Size = new Size(144, 44);
            btnNuevo.TabIndex = 48;
            btnNuevo.Text = "Nuevo";
            btnNuevo.UseVisualStyleBackColor = true;
            btnNuevo.Click += btnNuevo_Click;
            // 
            // dgvServicios
            // 
            dgvServicios.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvServicios.Location = new Point(51, 249);
            dgvServicios.Name = "dgvServicios";
            dgvServicios.RowHeadersWidth = 51;
            dgvServicios.Size = new Size(691, 239);
            dgvServicios.TabIndex = 47;
            dgvServicios.CellContentClick += dgvServicios_CellContentClick;
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Font = new Font("Snap ITC", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label6.Location = new Point(53, 147);
            label6.Name = "label6";
            label6.Size = new Size(96, 27);
            label6.TabIndex = 46;
            label6.Text = "Buscar";
            // 
            // txtBuscar
            // 
            txtBuscar.Location = new Point(168, 149);
            txtBuscar.Name = "txtBuscar";
            txtBuscar.Size = new Size(184, 27);
            txtBuscar.TabIndex = 45;
            txtBuscar.TextChanged += txtBuscar_TextChanged;
            // 
            // txtNombre
            // 
            txtNombre.Location = new Point(168, 116);
            txtNombre.Name = "txtNombre";
            txtNombre.Size = new Size(184, 27);
            txtNombre.TabIndex = 42;
            // 
            // txtCodigo
            // 
            txtCodigo.Location = new Point(167, 83);
            txtCodigo.Name = "txtCodigo";
            txtCodigo.ReadOnly = true;
            txtCodigo.Size = new Size(184, 27);
            txtCodigo.TabIndex = 41;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Snap ITC", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label3.Location = new Point(58, 116);
            label3.Name = "label3";
            label3.Size = new Size(103, 27);
            label3.TabIndex = 38;
            label3.Text = "Nombre";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Snap ITC", 13.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label2.Location = new Point(58, 78);
            label2.Name = "label2";
            label2.Size = new Size(104, 30);
            label2.TabIndex = 37;
            label2.Text = "Codigo";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Snap ITC", 18F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 0);
            label1.Location = new Point(305, 25);
            label1.Name = "label1";
            label1.Size = new Size(200, 39);
            label1.TabIndex = 36;
            label1.Text = "Estilistas";
            // 
            // btnEliminar
            // 
            btnEliminar.Font = new Font("Snap ITC", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnEliminar.Location = new Point(569, 199);
            btnEliminar.Name = "btnEliminar";
            btnEliminar.Size = new Size(173, 44);
            btnEliminar.TabIndex = 51;
            btnEliminar.Text = "Eliminar";
            btnEliminar.UseVisualStyleBackColor = true;
            btnEliminar.Click += btnEliminar_Click;
            // 
            // nudPrecio
            // 
            nudPrecio.DecimalPlaces = 2;
            nudPrecio.Location = new Point(592, 84);
            nudPrecio.Name = "nudPrecio";
            nudPrecio.Size = new Size(150, 27);
            nudPrecio.TabIndex = 52;
            // 
            // nudDuracion
            // 
            nudDuracion.Location = new Point(592, 147);
            nudDuracion.Name = "nudDuracion";
            nudDuracion.Size = new Size(150, 27);
            nudDuracion.TabIndex = 53;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Snap ITC", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label4.Location = new Point(400, 83);
            label4.Name = "label4";
            label4.Size = new Size(173, 27);
            label4.TabIndex = 54;
            label4.Text = "Precio (RD$)";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Snap ITC", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label5.Location = new Point(366, 147);
            label5.Name = "label5";
            label5.Size = new Size(220, 27);
            label5.TabIndex = 55;
            label5.Text = "Tiempo (minutos)";
            // 
            // frmServicios
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.Plum;
            ClientSize = new Size(800, 490);
            Controls.Add(label5);
            Controls.Add(label4);
            Controls.Add(nudDuracion);
            Controls.Add(nudPrecio);
            Controls.Add(btnEliminar);
            Controls.Add(btnLimpiar);
            Controls.Add(btnGuardar);
            Controls.Add(btnNuevo);
            Controls.Add(dgvServicios);
            Controls.Add(label6);
            Controls.Add(txtBuscar);
            Controls.Add(txtNombre);
            Controls.Add(txtCodigo);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Name = "frmServicios";
            Text = "frmServicios";
            Load += frmServicios_Load;
            ((System.ComponentModel.ISupportInitialize)dgvServicios).EndInit();
            ((System.ComponentModel.ISupportInitialize)nudPrecio).EndInit();
            ((System.ComponentModel.ISupportInitialize)nudDuracion).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion
        private Button btnLimpiar;
        private Button btnGuardar;
        private Button btnNuevo;
        private DataGridView dgvServicios;
        private Label label6;
        private TextBox txtBuscar;
        private TextBox txtNombre;
        private TextBox txtCodigo;
        private Label label3;
        private Label label2;
        private Label label1;
        private Button btnEliminar;
        private NumericUpDown nudPrecio;
        private NumericUpDown nudDuracion;
        private Label label4;
        private Label label5;
    }
}