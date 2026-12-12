namespace ISW123_PF_2025_0561
{
    partial class frmReportes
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
            btnExportar = new Button();
            btnCancelarProceso = new Button();
            btnGenerar = new Button();
            label3 = new Label();
            label2 = new Label();
            label1 = new Label();
            dtpDesde = new DateTimePicker();
            dtpHasta = new DateTimePicker();
            label4 = new Label();
            cboEstilista = new ComboBox();
            pgbProgreso = new ProgressBar();
            lblEstado = new Label();
            txtReporte = new TextBox();
            SuspendLayout();
            // 
            // btnExportar
            // 
            btnExportar.Font = new Font("Snap ITC", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnExportar.Location = new Point(505, 161);
            btnExportar.Name = "btnExportar";
            btnExportar.Size = new Size(173, 44);
            btnExportar.TabIndex = 49;
            btnExportar.Text = "Exportar";
            btnExportar.UseVisualStyleBackColor = true;
            btnExportar.Click += btnExportar_Click;
            // 
            // btnCancelarProceso
            // 
            btnCancelarProceso.Font = new Font("Snap ITC", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnCancelarProceso.Location = new Point(265, 161);
            btnCancelarProceso.Name = "btnCancelarProceso";
            btnCancelarProceso.Size = new Size(175, 44);
            btnCancelarProceso.TabIndex = 48;
            btnCancelarProceso.Text = "Cancelar";
            btnCancelarProceso.UseVisualStyleBackColor = true;
            btnCancelarProceso.Click += btnCancelarProceso_Click;
            // 
            // btnGenerar
            // 
            btnGenerar.Font = new Font("Snap ITC", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnGenerar.Location = new Point(26, 161);
            btnGenerar.Name = "btnGenerar";
            btnGenerar.Size = new Size(170, 44);
            btnGenerar.TabIndex = 47;
            btnGenerar.Text = "Generar";
            btnGenerar.UseVisualStyleBackColor = true;
            btnGenerar.Click += btnGenerar_Click;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Snap ITC", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label3.Location = new Point(27, 103);
            label3.Name = "label3";
            label3.Size = new Size(85, 27);
            label3.TabIndex = 38;
            label3.Text = "Hasta";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Snap ITC", 13.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label2.Location = new Point(26, 57);
            label2.Name = "label2";
            label2.Size = new Size(94, 30);
            label2.TabIndex = 37;
            label2.Text = "Desde";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Snap ITC", 18F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 0);
            label1.Location = new Point(302, 9);
            label1.Name = "label1";
            label1.Size = new Size(179, 39);
            label1.TabIndex = 36;
            label1.Text = "Reportes";
            // 
            // dtpDesde
            // 
            dtpDesde.Location = new Point(149, 63);
            dtpDesde.Name = "dtpDesde";
            dtpDesde.Size = new Size(250, 27);
            dtpDesde.TabIndex = 50;
            // 
            // dtpHasta
            // 
            dtpHasta.Location = new Point(149, 103);
            dtpHasta.Name = "dtpHasta";
            dtpHasta.Size = new Size(250, 27);
            dtpHasta.TabIndex = 51;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Snap ITC", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label4.Location = new Point(432, 63);
            label4.Name = "label4";
            label4.Size = new Size(124, 27);
            label4.TabIndex = 52;
            label4.Text = "Estilista";
            // 
            // cboEstilista
            // 
            cboEstilista.FormattingEnabled = true;
            cboEstilista.Location = new Point(418, 103);
            cboEstilista.Name = "cboEstilista";
            cboEstilista.Size = new Size(151, 28);
            cboEstilista.TabIndex = 53;
            // 
            // pgbProgreso
            // 
            pgbProgreso.Location = new Point(27, 211);
            pgbProgreso.Name = "pgbProgreso";
            pgbProgreso.Size = new Size(651, 29);
            pgbProgreso.TabIndex = 54;
            // 
            // lblEstado
            // 
            lblEstado.AutoSize = true;
            lblEstado.Font = new Font("Snap ITC", 13.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblEstado.Location = new Point(27, 243);
            lblEstado.Name = "lblEstado";
            lblEstado.Size = new Size(182, 30);
            lblEstado.TabIndex = 55;
            lblEstado.Text = "En espera...";
            // 
            // txtReporte
            // 
            txtReporte.Location = new Point(27, 276);
            txtReporte.Multiline = true;
            txtReporte.Name = "txtReporte";
            txtReporte.ReadOnly = true;
            txtReporte.Size = new Size(651, 262);
            txtReporte.TabIndex = 56;
            // 
            // frmReportes
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.Plum;
            ClientSize = new Size(719, 569);
            Controls.Add(txtReporte);
            Controls.Add(lblEstado);
            Controls.Add(pgbProgreso);
            Controls.Add(cboEstilista);
            Controls.Add(label4);
            Controls.Add(dtpHasta);
            Controls.Add(dtpDesde);
            Controls.Add(btnExportar);
            Controls.Add(btnCancelarProceso);
            Controls.Add(btnGenerar);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Name = "frmReportes";
            Text = "frmReportes";
            FormClosing += frmReportes_FormClosing;
            Load += frmReportes_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button btnExportar;
        private Button btnCancelarProceso;
        private Button btnGenerar;
        private Label label3;
        private Label label2;
        private Label label1;
        private DateTimePicker dtpDesde;
        private DateTimePicker dtpHasta;
        private Label label4;
        private ComboBox cboEstilista;
        private ProgressBar pgbProgreso;
        private Label lblEstado;
        private TextBox txtReporte;
    }
}