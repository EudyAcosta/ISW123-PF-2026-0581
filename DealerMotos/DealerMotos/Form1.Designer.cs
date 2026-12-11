namespace DealerMotos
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
            tabControl1 = new TabControl();
            tabPage1 = new TabPage();
            dvgMotos = new DataGridView();
            btnOrdenar = new Button();
            txtBuscar = new TextBox();
            lblBuscar = new Label();
            tabPage2 = new TabPage();
            label3 = new Label();
            label2 = new Label();
            label1 = new Label();
            statusStrip1 = new StatusStrip();
            lblAviso = new ToolStripStatusLabel();
            lblTotal = new Label();
            btnVender = new Button();
            cmbPago = new ComboBox();
            cmbMotos = new ComboBox();
            tabPage3 = new TabPage();
            label6 = new Label();
            label5 = new Label();
            label4 = new Label();
            dgvCuotas = new DataGridView();
            lblCuota = new Label();
            pbCuotas = new ProgressBar();
            btnCancelar = new Button();
            btnGenerar = new Button();
            nudMeses = new NumericUpDown();
            nudInicial = new NumericUpDown();
            cmbMotosFin = new ComboBox();
            tabPage4 = new TabPage();
            txtReporte = new TextBox();
            btnGenerarReporte = new Button();
            tabControl1.SuspendLayout();
            tabPage1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dvgMotos).BeginInit();
            tabPage2.SuspendLayout();
            statusStrip1.SuspendLayout();
            tabPage3.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvCuotas).BeginInit();
            ((System.ComponentModel.ISupportInitialize)nudMeses).BeginInit();
            ((System.ComponentModel.ISupportInitialize)nudInicial).BeginInit();
            tabPage4.SuspendLayout();
            SuspendLayout();
            // 
            // tabControl1
            // 
            tabControl1.Controls.Add(tabPage1);
            tabControl1.Controls.Add(tabPage2);
            tabControl1.Controls.Add(tabPage3);
            tabControl1.Controls.Add(tabPage4);
            tabControl1.Dock = DockStyle.Fill;
            tabControl1.Location = new Point(0, 0);
            tabControl1.Name = "tabControl1";
            tabControl1.SelectedIndex = 0;
            tabControl1.Size = new Size(978, 544);
            tabControl1.TabIndex = 0;
            // 
            // tabPage1
            // 
            tabPage1.Controls.Add(dvgMotos);
            tabPage1.Controls.Add(btnOrdenar);
            tabPage1.Controls.Add(txtBuscar);
            tabPage1.Controls.Add(lblBuscar);
            tabPage1.Location = new Point(4, 34);
            tabPage1.Name = "tabPage1";
            tabPage1.Padding = new Padding(3);
            tabPage1.Size = new Size(970, 506);
            tabPage1.TabIndex = 0;
            tabPage1.Text = "Inventario";
            tabPage1.UseVisualStyleBackColor = true;
            // 
            // dvgMotos
            // 
            dvgMotos.AllowUserToAddRows = false;
            dvgMotos.AllowUserToDeleteRows = false;
            dvgMotos.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            dvgMotos.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dvgMotos.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dvgMotos.Location = new Point(16, 82);
            dvgMotos.Name = "dvgMotos";
            dvgMotos.ReadOnly = true;
            dvgMotos.RowHeadersWidth = 62;
            dvgMotos.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dvgMotos.Size = new Size(946, 416);
            dvgMotos.TabIndex = 3;
            // 
            // btnOrdenar
            // 
            btnOrdenar.Location = new Point(258, 42);
            btnOrdenar.Name = "btnOrdenar";
            btnOrdenar.Size = new Size(194, 34);
            btnOrdenar.TabIndex = 2;
            btnOrdenar.Text = "Ordenar por precio";
            btnOrdenar.UseVisualStyleBackColor = true;
            btnOrdenar.Click += btnOrdenar_Click;
            // 
            // txtBuscar
            // 
            txtBuscar.Location = new Point(89, 44);
            txtBuscar.Name = "txtBuscar";
            txtBuscar.Size = new Size(150, 31);
            txtBuscar.TabIndex = 1;
            txtBuscar.TextChanged += txtBuscar_TextChanged;
            // 
            // lblBuscar
            // 
            lblBuscar.AutoSize = true;
            lblBuscar.Location = new Point(16, 50);
            lblBuscar.Name = "lblBuscar";
            lblBuscar.Size = new Size(67, 25);
            lblBuscar.TabIndex = 0;
            lblBuscar.Text = "Buscar:";
            // 
            // tabPage2
            // 
            tabPage2.Controls.Add(label3);
            tabPage2.Controls.Add(label2);
            tabPage2.Controls.Add(label1);
            tabPage2.Controls.Add(statusStrip1);
            tabPage2.Controls.Add(lblTotal);
            tabPage2.Controls.Add(btnVender);
            tabPage2.Controls.Add(cmbPago);
            tabPage2.Controls.Add(cmbMotos);
            tabPage2.Location = new Point(4, 34);
            tabPage2.Name = "tabPage2";
            tabPage2.Padding = new Padding(3);
            tabPage2.Size = new Size(970, 506);
            tabPage2.TabIndex = 1;
            tabPage2.Text = "Ventas";
            tabPage2.UseVisualStyleBackColor = true;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI Black", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label3.Location = new Point(30, 20);
            label3.Name = "label3";
            label3.Size = new Size(164, 28);
            label3.TabIndex = 7;
            label3.Text = "Registrar venta";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(30, 130);
            label2.Name = "label2";
            label2.Size = new Size(123, 25);
            label2.TabIndex = 6;
            label2.Text = "Tipo de pago:";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(30, 80);
            label1.Name = "label1";
            label1.Size = new Size(60, 25);
            label1.TabIndex = 5;
            label1.Text = "Moto:";
            // 
            // statusStrip1
            // 
            statusStrip1.ImageScalingSize = new Size(24, 24);
            statusStrip1.Items.AddRange(new ToolStripItem[] { lblAviso });
            statusStrip1.Location = new Point(3, 471);
            statusStrip1.Name = "statusStrip1";
            statusStrip1.Size = new Size(964, 32);
            statusStrip1.TabIndex = 4;
            statusStrip1.Text = "statusStrip1";
            // 
            // lblAviso
            // 
            lblAviso.Name = "lblAviso";
            lblAviso.Size = new Size(49, 25);
            lblAviso.Text = "Listo";
            // 
            // lblTotal
            // 
            lblTotal.AutoSize = true;
            lblTotal.Font = new Font("Segoe UI", 10F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblTotal.Location = new Point(160, 260);
            lblTotal.Name = "lblTotal";
            lblTotal.Size = new Size(58, 28);
            lblTotal.TabIndex = 3;
            lblTotal.Text = "Total:";
            // 
            // btnVender
            // 
            btnVender.Location = new Point(160, 190);
            btnVender.Name = "btnVender";
            btnVender.Size = new Size(140, 45);
            btnVender.TabIndex = 2;
            btnVender.Text = "Vender";
            btnVender.UseVisualStyleBackColor = true;
            btnVender.Click += btnVender_Click;
            // 
            // cmbPago
            // 
            cmbPago.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbPago.FormattingEnabled = true;
            cmbPago.Location = new Point(160, 126);
            cmbPago.Name = "cmbPago";
            cmbPago.Size = new Size(220, 33);
            cmbPago.TabIndex = 1;
            // 
            // cmbMotos
            // 
            cmbMotos.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbMotos.FormattingEnabled = true;
            cmbMotos.Location = new Point(160, 76);
            cmbMotos.Name = "cmbMotos";
            cmbMotos.Size = new Size(420, 33);
            cmbMotos.TabIndex = 0;
            // 
            // tabPage3
            // 
            tabPage3.Controls.Add(label6);
            tabPage3.Controls.Add(label5);
            tabPage3.Controls.Add(label4);
            tabPage3.Controls.Add(dgvCuotas);
            tabPage3.Controls.Add(lblCuota);
            tabPage3.Controls.Add(pbCuotas);
            tabPage3.Controls.Add(btnCancelar);
            tabPage3.Controls.Add(btnGenerar);
            tabPage3.Controls.Add(nudMeses);
            tabPage3.Controls.Add(nudInicial);
            tabPage3.Controls.Add(cmbMotosFin);
            tabPage3.Location = new Point(4, 34);
            tabPage3.Name = "tabPage3";
            tabPage3.Size = new Size(970, 506);
            tabPage3.TabIndex = 2;
            tabPage3.Text = "Financiamiento";
            tabPage3.UseVisualStyleBackColor = true;
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Location = new Point(30, 165);
            label6.Name = "label6";
            label6.Size = new Size(66, 25);
            label6.TabIndex = 10;
            label6.Text = "Meses:";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(30, 115);
            label5.Name = "label5";
            label5.Size = new Size(109, 25);
            label5.TabIndex = 9;
            label5.Text = "Inicial (RD$):";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(30, 67);
            label4.Name = "label4";
            label4.Size = new Size(65, 25);
            label4.TabIndex = 8;
            label4.Text = "Moto: ";
            label4.Click += label4_Click;
            // 
            // dgvCuotas
            // 
            dgvCuotas.AllowUserToAddRows = false;
            dgvCuotas.AllowUserToDeleteRows = false;
            dgvCuotas.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Right;
            dgvCuotas.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvCuotas.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllHeaders;
            dgvCuotas.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvCuotas.Location = new Point(650, 76);
            dgvCuotas.Name = "dgvCuotas";
            dgvCuotas.ReadOnly = true;
            dgvCuotas.RowHeadersWidth = 62;
            dgvCuotas.Size = new Size(290, 400);
            dgvCuotas.TabIndex = 7;
            // 
            // lblCuota
            // 
            lblCuota.AutoSize = true;
            lblCuota.Font = new Font("Segoe UI Black", 14F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblCuota.Location = new Point(30, 335);
            lblCuota.Name = "lblCuota";
            lblCuota.Size = new Size(242, 38);
            lblCuota.TabIndex = 6;
            lblCuota.Text = "Cuota mensual: ";
            // 
            // pbCuotas
            // 
            pbCuotas.Location = new Point(30, 295);
            pbCuotas.Name = "pbCuotas";
            pbCuotas.Size = new Size(590, 25);
            pbCuotas.TabIndex = 5;
            // 
            // btnCancelar
            // 
            btnCancelar.Enabled = false;
            btnCancelar.Location = new Point(370, 230);
            btnCancelar.Name = "btnCancelar";
            btnCancelar.Size = new Size(150, 45);
            btnCancelar.TabIndex = 4;
            btnCancelar.Text = "Cancelar";
            btnCancelar.UseVisualStyleBackColor = true;
            btnCancelar.Click += btnCancelar_Click;
            // 
            // btnGenerar
            // 
            btnGenerar.Location = new Point(200, 230);
            btnGenerar.Name = "btnGenerar";
            btnGenerar.Size = new Size(150, 45);
            btnGenerar.TabIndex = 3;
            btnGenerar.Text = "Generar cuotas";
            btnGenerar.UseVisualStyleBackColor = true;
            btnGenerar.Click += btnGenerar_Click;
            // 
            // nudMeses
            // 
            nudMeses.Location = new Point(200, 159);
            nudMeses.Maximum = new decimal(new int[] { 60, 0, 0, 0 });
            nudMeses.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            nudMeses.Name = "nudMeses";
            nudMeses.Size = new Size(120, 31);
            nudMeses.TabIndex = 2;
            nudMeses.Value = new decimal(new int[] { 12, 0, 0, 0 });
            // 
            // nudInicial
            // 
            nudInicial.Increment = new decimal(new int[] { 1000, 0, 0, 0 });
            nudInicial.Location = new Point(200, 109);
            nudInicial.Maximum = new decimal(new int[] { 10000000, 0, 0, 0 });
            nudInicial.Name = "nudInicial";
            nudInicial.Size = new Size(220, 31);
            nudInicial.TabIndex = 1;
            nudInicial.ThousandsSeparator = true;
            // 
            // cmbMotosFin
            // 
            cmbMotosFin.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbMotosFin.FormattingEnabled = true;
            cmbMotosFin.Location = new Point(200, 59);
            cmbMotosFin.Name = "cmbMotosFin";
            cmbMotosFin.Size = new Size(420, 33);
            cmbMotosFin.TabIndex = 0;
            // 
            // tabPage4
            // 
            tabPage4.Controls.Add(txtReporte);
            tabPage4.Controls.Add(btnGenerarReporte);
            tabPage4.Location = new Point(4, 34);
            tabPage4.Name = "tabPage4";
            tabPage4.Size = new Size(970, 506);
            tabPage4.TabIndex = 3;
            tabPage4.Text = "Reportes";
            tabPage4.UseVisualStyleBackColor = true;
            // 
            // txtReporte
            // 
            txtReporte.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            txtReporte.Font = new Font("Consolas", 10F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtReporte.Location = new Point(10, 60);
            txtReporte.Multiline = true;
            txtReporte.Name = "txtReporte";
            txtReporte.ReadOnly = true;
            txtReporte.ScrollBars = ScrollBars.Vertical;
            txtReporte.Size = new Size(930, 380);
            txtReporte.TabIndex = 1;
            // 
            // btnGenerarReporte
            // 
            btnGenerarReporte.Location = new Point(8, 3);
            btnGenerarReporte.Name = "btnGenerarReporte";
            btnGenerarReporte.Size = new Size(112, 34);
            btnGenerarReporte.TabIndex = 0;
            btnGenerarReporte.Text = "Generar reporte";
            btnGenerarReporte.UseVisualStyleBackColor = true;
            btnGenerarReporte.Click += btnGenerarReporte_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(978, 544);
            Controls.Add(tabControl1);
            Name = "Form1";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Dealer de Motos";
            Load += Form1_Load;
            tabControl1.ResumeLayout(false);
            tabPage1.ResumeLayout(false);
            tabPage1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dvgMotos).EndInit();
            tabPage2.ResumeLayout(false);
            tabPage2.PerformLayout();
            statusStrip1.ResumeLayout(false);
            statusStrip1.PerformLayout();
            tabPage3.ResumeLayout(false);
            tabPage3.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvCuotas).EndInit();
            ((System.ComponentModel.ISupportInitialize)nudMeses).EndInit();
            ((System.ComponentModel.ISupportInitialize)nudInicial).EndInit();
            tabPage4.ResumeLayout(false);
            tabPage4.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private TabControl tabControl1;
        private TabPage tabPage1;
        private TabPage tabPage2;
        private TabPage tabPage3;
        private TabPage tabPage4;
        private Button btnOrdenar;
        private TextBox txtBuscar;
        private Label lblBuscar;
        private DataGridView dvgMotos;
        private ComboBox cmbPago;
        private ComboBox cmbMotos;
        private StatusStrip statusStrip1;
        private ToolStripStatusLabel lblAviso;
        private Label lblTotal;
        private Button btnVender;
        private Label label3;
        private Label label2;
        private Label label1;
        private DataGridView dgvCuotas;
        private Label lblCuota;
        private ProgressBar pbCuotas;
        private Button btnCancelar;
        private Button btnGenerar;
        private NumericUpDown nudMeses;
        private NumericUpDown nudInicial;
        private ComboBox cmbMotosFin;
        private Label label4;
        private Label label6;
        private Label label5;
        private TextBox txtReporte;
        private Button btnGenerarReporte;
    }
}
