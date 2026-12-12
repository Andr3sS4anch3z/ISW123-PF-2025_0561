namespace ISW123_PF_2025_0561
{
    partial class frmCitas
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
            chkFiltrarFecha = new CheckBox();
            btnLimpiar = new Button();
            btnConfirmar = new Button();
            btnAgendar = new Button();
            dgvCitas = new DataGridView();
            label6 = new Label();
            label5 = new Label();
            label4 = new Label();
            label3 = new Label();
            label2 = new Label();
            label1 = new Label();
            cboCliente = new ComboBox();
            cboEstilista = new ComboBox();
            cboServicio = new ComboBox();
            dtpFecha = new DateTimePicker();
            dtpHora = new DateTimePicker();
            lblPrecio = new Label();
            lblHoraFin = new Label();
            cboFiltroEstado = new ComboBox();
            dtpFiltroFecha = new DateTimePicker();
            btnCompletar = new Button();
            btnCancelarCita = new Button();
            label7 = new Label();
            label8 = new Label();
            ((System.ComponentModel.ISupportInitialize)dgvCitas).BeginInit();
            SuspendLayout();
            // 
            // chkFiltrarFecha
            // 
            chkFiltrarFecha.AutoSize = true;
            chkFiltrarFecha.Font = new Font("Snap ITC", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            chkFiltrarFecha.Location = new Point(730, 86);
            chkFiltrarFecha.Name = "chkFiltrarFecha";
            chkFiltrarFecha.Size = new Size(195, 23);
            chkFiltrarFecha.TabIndex = 51;
            chkFiltrarFecha.Text = "Filtrar Por Fecha?";
            chkFiltrarFecha.UseVisualStyleBackColor = true;
            chkFiltrarFecha.CheckedChanged += chkFiltrarFecha_CheckedChanged;
            // 
            // btnLimpiar
            // 
            btnLimpiar.Font = new Font("Snap ITC", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnLimpiar.Location = new Point(455, 184);
            btnLimpiar.Name = "btnLimpiar";
            btnLimpiar.Size = new Size(115, 44);
            btnLimpiar.TabIndex = 50;
            btnLimpiar.Text = "Limpiar";
            btnLimpiar.UseVisualStyleBackColor = true;
            btnLimpiar.Click += btnLimpiar_Click;
            // 
            // btnConfirmar
            // 
            btnConfirmar.Font = new Font("Snap ITC", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnConfirmar.Location = new Point(471, 479);
            btnConfirmar.Name = "btnConfirmar";
            btnConfirmar.Size = new Size(175, 44);
            btnConfirmar.TabIndex = 49;
            btnConfirmar.Text = "Confirmar";
            btnConfirmar.UseVisualStyleBackColor = true;
            btnConfirmar.Click += btnConfirmar_Click;
            // 
            // btnAgendar
            // 
            btnAgendar.Font = new Font("Snap ITC", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnAgendar.Location = new Point(584, 184);
            btnAgendar.Name = "btnAgendar";
            btnAgendar.Size = new Size(126, 44);
            btnAgendar.TabIndex = 48;
            btnAgendar.Text = "Agendar";
            btnAgendar.UseVisualStyleBackColor = true;
            btnAgendar.Click += btnAgendar_Click;
            // 
            // dgvCitas
            // 
            dgvCitas.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvCitas.Location = new Point(58, 231);
            dgvCitas.Name = "dgvCitas";
            dgvCitas.RowHeadersWidth = 51;
            dgvCitas.Size = new Size(950, 242);
            dgvCitas.TabIndex = 47;
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Font = new Font("Snap ITC", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label6.Location = new Point(671, 122);
            label6.Name = "label6";
            label6.Size = new Size(96, 27);
            label6.TabIndex = 46;
            label6.Text = "Buscar";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Snap ITC", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label5.Location = new Point(671, 52);
            label5.Name = "label5";
            label5.Size = new Size(96, 27);
            label5.TabIndex = 40;
            label5.Text = "Estado";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Snap ITC", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label4.Location = new Point(56, 131);
            label4.Name = "label4";
            label4.Size = new Size(118, 27);
            label4.TabIndex = 39;
            label4.Text = "Servicio";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Snap ITC", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label3.Location = new Point(50, 89);
            label3.Name = "label3";
            label3.Size = new Size(124, 27);
            label3.TabIndex = 38;
            label3.Text = "Estilista";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Snap ITC", 13.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label2.Location = new Point(50, 52);
            label2.Name = "label2";
            label2.Size = new Size(115, 30);
            label2.TabIndex = 37;
            label2.Text = "Cliente";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Snap ITC", 18F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 0);
            label1.Location = new Point(471, -2);
            label1.Name = "label1";
            label1.Size = new Size(115, 39);
            label1.TabIndex = 36;
            label1.Text = "Citas";
            // 
            // cboCliente
            // 
            cboCliente.FormattingEnabled = true;
            cboCliente.Location = new Point(181, 54);
            cboCliente.Name = "cboCliente";
            cboCliente.Size = new Size(255, 28);
            cboCliente.TabIndex = 53;
            // 
            // cboEstilista
            // 
            cboEstilista.FormattingEnabled = true;
            cboEstilista.Location = new Point(180, 91);
            cboEstilista.Name = "cboEstilista";
            cboEstilista.Size = new Size(256, 28);
            cboEstilista.TabIndex = 54;
            // 
            // cboServicio
            // 
            cboServicio.FormattingEnabled = true;
            cboServicio.Location = new Point(181, 130);
            cboServicio.Name = "cboServicio";
            cboServicio.Size = new Size(255, 28);
            cboServicio.TabIndex = 55;
            cboServicio.SelectedIndexChanged += cboServicio_SelectedIndexChanged;
            // 
            // dtpFecha
            // 
            dtpFecha.Location = new Point(180, 165);
            dtpFecha.Name = "dtpFecha";
            dtpFecha.Size = new Size(256, 27);
            dtpFecha.TabIndex = 56;
            // 
            // dtpHora
            // 
            dtpHora.Location = new Point(180, 198);
            dtpHora.Name = "dtpHora";
            dtpHora.Size = new Size(256, 27);
            dtpHora.TabIndex = 57;
            dtpHora.ValueChanged += dtpHora_ValueChanged;
            // 
            // lblPrecio
            // 
            lblPrecio.AutoSize = true;
            lblPrecio.Font = new Font("Snap ITC", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblPrecio.Location = new Point(442, 52);
            lblPrecio.Name = "lblPrecio";
            lblPrecio.Size = new Size(0, 27);
            lblPrecio.TabIndex = 58;
            // 
            // lblHoraFin
            // 
            lblHoraFin.AutoSize = true;
            lblHoraFin.Font = new Font("Snap ITC", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblHoraFin.Location = new Point(442, 89);
            lblHoraFin.Name = "lblHoraFin";
            lblHoraFin.Size = new Size(0, 27);
            lblHoraFin.TabIndex = 59;
            // 
            // cboFiltroEstado
            // 
            cboFiltroEstado.FormattingEnabled = true;
            cboFiltroEstado.Location = new Point(773, 52);
            cboFiltroEstado.Name = "cboFiltroEstado";
            cboFiltroEstado.Size = new Size(250, 28);
            cboFiltroEstado.TabIndex = 60;
            cboFiltroEstado.SelectedIndexChanged += cboFiltroEstado_SelectedIndexChanged;
            // 
            // dtpFiltroFecha
            // 
            dtpFiltroFecha.Location = new Point(773, 122);
            dtpFiltroFecha.Name = "dtpFiltroFecha";
            dtpFiltroFecha.Size = new Size(250, 27);
            dtpFiltroFecha.TabIndex = 61;
            dtpFiltroFecha.ValueChanged += dtpFiltroFecha_ValueChanged;
            // 
            // btnCompletar
            // 
            btnCompletar.Font = new Font("Snap ITC", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnCompletar.Location = new Point(652, 479);
            btnCompletar.Name = "btnCompletar";
            btnCompletar.Size = new Size(175, 44);
            btnCompletar.TabIndex = 62;
            btnCompletar.Text = "Completar";
            btnCompletar.UseVisualStyleBackColor = true;
            btnCompletar.Click += btnCompletar_Click;
            // 
            // btnCancelarCita
            // 
            btnCancelarCita.Font = new Font("Snap ITC", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnCancelarCita.Location = new Point(833, 479);
            btnCancelarCita.Name = "btnCancelarCita";
            btnCancelarCita.Size = new Size(175, 44);
            btnCancelarCita.TabIndex = 63;
            btnCancelarCita.Text = "Cancelar";
            btnCancelarCita.UseVisualStyleBackColor = true;
            btnCancelarCita.Click += btnCancelarCita_Click;
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Font = new Font("Snap ITC", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label7.Location = new Point(56, 165);
            label7.Name = "label7";
            label7.Size = new Size(83, 27);
            label7.TabIndex = 64;
            label7.Text = "Fecha";
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Font = new Font("Snap ITC", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label8.Location = new Point(56, 198);
            label8.Name = "label8";
            label8.Size = new Size(71, 27);
            label8.TabIndex = 65;
            label8.Text = "Hora";
            // 
            // frmCitas
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.Plum;
            ClientSize = new Size(1035, 554);
            Controls.Add(label8);
            Controls.Add(label7);
            Controls.Add(btnCancelarCita);
            Controls.Add(btnCompletar);
            Controls.Add(dtpFiltroFecha);
            Controls.Add(cboFiltroEstado);
            Controls.Add(lblHoraFin);
            Controls.Add(lblPrecio);
            Controls.Add(dtpHora);
            Controls.Add(dtpFecha);
            Controls.Add(cboServicio);
            Controls.Add(cboEstilista);
            Controls.Add(cboCliente);
            Controls.Add(chkFiltrarFecha);
            Controls.Add(btnLimpiar);
            Controls.Add(btnConfirmar);
            Controls.Add(btnAgendar);
            Controls.Add(dgvCitas);
            Controls.Add(label6);
            Controls.Add(label5);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Name = "frmCitas";
            Text = "frmCitas";
            Load += frmCitas_Load;
            ((System.ComponentModel.ISupportInitialize)dgvCitas).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion
        private CheckBox chkFiltrarFecha;
        private Button btnLimpiar;
        private Button btnConfirmar;
        private Button btnAgendar;
        private DataGridView dgvCitas;
        private Label label6;
        private Label label5;
        private Label label4;
        private Label label3;
        private Label label2;
        private Label label1;
        private ComboBox cboCliente;
        private ComboBox cboEstilista;
        private ComboBox cboServicio;
        private DateTimePicker dtpFecha;
        private DateTimePicker dtpHora;
        private Label lblPrecio;
        private Label lblHoraFin;
        private ComboBox cboFiltroEstado;
        private DateTimePicker dtpFiltroFecha;
        private Button btnCompletar;
        private Button btnCancelarCita;
        private Label label7;
        private Label label8;
    }
}