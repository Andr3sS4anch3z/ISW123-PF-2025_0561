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
            chkMostrarInactivos = new CheckBox();
            chkActivo = new CheckBox();
            btnLimpiar = new Button();
            btnGuardar = new Button();
            btnNuevo = new Button();
            dgvEstilistas = new DataGridView();
            label6 = new Label();
            txtBuscar = new TextBox();
            txtTelefono = new TextBox();
            txtApellido = new TextBox();
            txtNombre = new TextBox();
            txtCodigo = new TextBox();
            label5 = new Label();
            label4 = new Label();
            label3 = new Label();
            label2 = new Label();
            label1 = new Label();
            ((System.ComponentModel.ISupportInitialize)dgvEstilistas).BeginInit();
            SuspendLayout();
            // 
            // chkMostrarInactivos
            // 
            chkMostrarInactivos.AutoSize = true;
            chkMostrarInactivos.Font = new Font("Snap ITC", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            chkMostrarInactivos.Location = new Point(593, 191);
            chkMostrarInactivos.Name = "chkMostrarInactivos";
            chkMostrarInactivos.Size = new Size(115, 23);
            chkMostrarInactivos.TabIndex = 52;
            chkMostrarInactivos.Text = "Inactivo?";
            chkMostrarInactivos.UseVisualStyleBackColor = true;
            // 
            // chkActivo
            // 
            chkActivo.AutoSize = true;
            chkActivo.Font = new Font("Snap ITC", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            chkActivo.Location = new Point(593, 161);
            chkActivo.Name = "chkActivo";
            chkActivo.Size = new Size(102, 23);
            chkActivo.TabIndex = 51;
            chkActivo.Text = "Activo?";
            chkActivo.UseVisualStyleBackColor = true;
            // 
            // btnLimpiar
            // 
            btnLimpiar.Font = new Font("Snap ITC", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnLimpiar.Location = new Point(401, 161);
            btnLimpiar.Name = "btnLimpiar";
            btnLimpiar.Size = new Size(173, 44);
            btnLimpiar.TabIndex = 50;
            btnLimpiar.Text = "Limpiar";
            btnLimpiar.UseVisualStyleBackColor = true;
            // 
            // btnGuardar
            // 
            btnGuardar.Font = new Font("Snap ITC", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnGuardar.Location = new Point(208, 161);
            btnGuardar.Name = "btnGuardar";
            btnGuardar.Size = new Size(175, 44);
            btnGuardar.TabIndex = 49;
            btnGuardar.Text = "Guardar";
            btnGuardar.UseVisualStyleBackColor = true;
            // 
            // btnNuevo
            // 
            btnNuevo.Font = new Font("Snap ITC", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnNuevo.Location = new Point(58, 161);
            btnNuevo.Name = "btnNuevo";
            btnNuevo.Size = new Size(144, 44);
            btnNuevo.TabIndex = 48;
            btnNuevo.Text = "Nuevo";
            btnNuevo.UseVisualStyleBackColor = true;
            // 
            // dgvEstilistas
            // 
            dgvEstilistas.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvEstilistas.Location = new Point(51, 249);
            dgvEstilistas.Name = "dgvEstilistas";
            dgvEstilistas.RowHeadersWidth = 51;
            dgvEstilistas.Size = new Size(691, 239);
            dgvEstilistas.TabIndex = 47;
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Font = new Font("Snap ITC", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label6.Location = new Point(435, 74);
            label6.Name = "label6";
            label6.Size = new Size(96, 27);
            label6.TabIndex = 46;
            label6.Text = "Buscar";
            // 
            // txtBuscar
            // 
            txtBuscar.Location = new Point(537, 78);
            txtBuscar.Name = "txtBuscar";
            txtBuscar.Size = new Size(212, 27);
            txtBuscar.TabIndex = 45;
            // 
            // txtTelefono
            // 
            txtTelefono.Location = new Point(537, 36);
            txtTelefono.Name = "txtTelefono";
            txtTelefono.Size = new Size(212, 27);
            txtTelefono.TabIndex = 44;
            // 
            // txtApellido
            // 
            txtApellido.Location = new Point(170, 112);
            txtApellido.Name = "txtApellido";
            txtApellido.Size = new Size(184, 27);
            txtApellido.TabIndex = 43;
            // 
            // txtNombre
            // 
            txtNombre.Location = new Point(170, 76);
            txtNombre.Name = "txtNombre";
            txtNombre.Size = new Size(184, 27);
            txtNombre.TabIndex = 42;
            // 
            // txtCodigo
            // 
            txtCodigo.Location = new Point(168, 34);
            txtCodigo.Name = "txtCodigo";
            txtCodigo.Size = new Size(184, 27);
            txtCodigo.TabIndex = 41;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Snap ITC", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label5.Location = new Point(413, 34);
            label5.Name = "label5";
            label5.Size = new Size(118, 27);
            label5.TabIndex = 40;
            label5.Text = "Telefono";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Snap ITC", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label4.Location = new Point(51, 112);
            label4.Name = "label4";
            label4.Size = new Size(113, 27);
            label4.TabIndex = 39;
            label4.Text = "Apellido";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Snap ITC", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label3.Location = new Point(58, 76);
            label3.Name = "label3";
            label3.Size = new Size(103, 27);
            label3.TabIndex = 38;
            label3.Text = "Nombre";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Snap ITC", 13.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label2.Location = new Point(58, 29);
            label2.Name = "label2";
            label2.Size = new Size(104, 30);
            label2.TabIndex = 37;
            label2.Text = "Codigo";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Snap ITC", 18F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 0);
            label1.Location = new Point(318, -19);
            label1.Name = "label1";
            label1.Size = new Size(200, 39);
            label1.TabIndex = 36;
            label1.Text = "Estilistas";
            // 
            // frmServicios
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 490);
            Controls.Add(chkMostrarInactivos);
            Controls.Add(chkActivo);
            Controls.Add(btnLimpiar);
            Controls.Add(btnGuardar);
            Controls.Add(btnNuevo);
            Controls.Add(dgvEstilistas);
            Controls.Add(label6);
            Controls.Add(txtBuscar);
            Controls.Add(txtTelefono);
            Controls.Add(txtApellido);
            Controls.Add(txtNombre);
            Controls.Add(txtCodigo);
            Controls.Add(label5);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Name = "frmServicios";
            Text = "frmServicios";
            ((System.ComponentModel.ISupportInitialize)dgvEstilistas).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private CheckBox chkMostrarInactivos;
        private CheckBox chkActivo;
        private Button btnLimpiar;
        private Button btnGuardar;
        private Button btnNuevo;
        private DataGridView dgvEstilistas;
        private Label label6;
        private TextBox txtBuscar;
        private TextBox txtTelefono;
        private TextBox txtApellido;
        private TextBox txtNombre;
        private TextBox txtCodigo;
        private Label label5;
        private Label label4;
        private Label label3;
        private Label label2;
        private Label label1;
    }
}