namespace pryOttonelloPalomaAppHardware
{
    partial class frmPrincipal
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmPrincipal));
            lblRegistrodeVenta = new Label();
            lblFecha = new Label();
            lblProducto = new Label();
            lblCantidad = new Label();
            lblPrecioUnitario = new Label();
            dtpFecha = new DateTimePicker();
            btmRegistrar = new Button();
            nudCantidad = new NumericUpDown();
            btmCancelar = new Button();
            mtbPrecioUnitario = new MaskedTextBox();
            cmbProducto = new ComboBox();
            lblResultados = new Label();
            ((System.ComponentModel.ISupportInitialize)nudCantidad).BeginInit();
            SuspendLayout();
            // 
            // lblRegistrodeVenta
            // 
            lblRegistrodeVenta.AutoSize = true;
            lblRegistrodeVenta.Font = new Font("Book Antiqua", 20F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblRegistrodeVenta.Location = new Point(387, 31);
            lblRegistrodeVenta.Margin = new Padding(4, 0, 4, 0);
            lblRegistrodeVenta.Name = "lblRegistrodeVenta";
            lblRegistrodeVenta.Size = new Size(596, 47);
            lblRegistrodeVenta.TabIndex = 0;
            lblRegistrodeVenta.Text = "Registro de Ventas de Hardware";
            lblRegistrodeVenta.TextAlign = ContentAlignment.TopCenter;
            lblRegistrodeVenta.Click += label1_Click;
            // 
            // lblFecha
            // 
            lblFecha.AutoSize = true;
            lblFecha.Location = new Point(440, 127);
            lblFecha.Margin = new Padding(4, 0, 4, 0);
            lblFecha.Name = "lblFecha";
            lblFecha.Size = new Size(57, 25);
            lblFecha.TabIndex = 1;
            lblFecha.Text = "Fecha";
            // 
            // lblProducto
            // 
            lblProducto.AutoSize = true;
            lblProducto.Location = new Point(440, 224);
            lblProducto.Margin = new Padding(4, 0, 4, 0);
            lblProducto.Name = "lblProducto";
            lblProducto.Size = new Size(85, 25);
            lblProducto.TabIndex = 3;
            lblProducto.Text = "Producto";
            // 
            // lblCantidad
            // 
            lblCantidad.AutoSize = true;
            lblCantidad.Location = new Point(440, 309);
            lblCantidad.Margin = new Padding(4, 0, 4, 0);
            lblCantidad.Name = "lblCantidad";
            lblCantidad.Size = new Size(83, 25);
            lblCantidad.TabIndex = 5;
            lblCantidad.Text = "Cantidad";
            // 
            // lblPrecioUnitario
            // 
            lblPrecioUnitario.AutoSize = true;
            lblPrecioUnitario.Location = new Point(440, 409);
            lblPrecioUnitario.Margin = new Padding(4, 0, 4, 0);
            lblPrecioUnitario.Name = "lblPrecioUnitario";
            lblPrecioUnitario.Size = new Size(127, 25);
            lblPrecioUnitario.TabIndex = 7;
            lblPrecioUnitario.Text = "Precio Unitario";
            // 
            // dtpFecha
            // 
            dtpFecha.Location = new Point(617, 124);
            dtpFecha.Margin = new Padding(4, 5, 4, 5);
            dtpFecha.Name = "dtpFecha";
            dtpFecha.Size = new Size(284, 31);
            dtpFecha.TabIndex = 2;
            dtpFecha.ValueChanged += dtpFecha_ValueChanged;
            // 
            // btmRegistrar
            // 
            btmRegistrar.Location = new Point(846, 650);
            btmRegistrar.Margin = new Padding(4, 5, 4, 5);
            btmRegistrar.Name = "btmRegistrar";
            btmRegistrar.Size = new Size(131, 58);
            btmRegistrar.TabIndex = 11;
            btmRegistrar.Text = "Registrar";
            btmRegistrar.UseVisualStyleBackColor = true;
            btmRegistrar.Click += button1_Click;
            // 
            // nudCantidad
            // 
            nudCantidad.Enabled = false;
            nudCantidad.Location = new Point(617, 306);
            nudCantidad.Margin = new Padding(4, 5, 4, 5);
            nudCantidad.Name = "nudCantidad";
            nudCantidad.Size = new Size(100, 31);
            nudCantidad.TabIndex = 6;
            nudCantidad.ValueChanged += nudCantidad_ValueChanged;
            // 
            // btmCancelar
            // 
            btmCancelar.Location = new Point(706, 650);
            btmCancelar.Margin = new Padding(4, 5, 4, 5);
            btmCancelar.Name = "btmCancelar";
            btmCancelar.Size = new Size(131, 58);
            btmCancelar.TabIndex = 10;
            btmCancelar.Text = "Cancelar";
            btmCancelar.UseVisualStyleBackColor = true;
            btmCancelar.Click += btmCancelar_Click;
            // 
            // mtbPrecioUnitario
            // 
            mtbPrecioUnitario.Enabled = false;
            mtbPrecioUnitario.Location = new Point(617, 406);
            mtbPrecioUnitario.Margin = new Padding(4, 5, 4, 5);
            mtbPrecioUnitario.Mask = "99999";
            mtbPrecioUnitario.Name = "mtbPrecioUnitario";
            mtbPrecioUnitario.Size = new Size(98, 31);
            mtbPrecioUnitario.TabIndex = 8;
            mtbPrecioUnitario.ValidatingType = typeof(int);
            mtbPrecioUnitario.MaskInputRejected += mtbPrecioUnitario_MaskInputRejected;
            // 
            // cmbProducto
            // 
            cmbProducto.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbProducto.FormattingEnabled = true;
            cmbProducto.Items.AddRange(new object[] { "CPU", "RAM", "GPU" });
            cmbProducto.Location = new Point(617, 220);
            cmbProducto.Margin = new Padding(4, 5, 4, 5);
            cmbProducto.Name = "cmbProducto";
            cmbProducto.Size = new Size(171, 33);
            cmbProducto.TabIndex = 4;
            cmbProducto.SelectedIndexChanged += cmbProducto_TextChanged;
            cmbProducto.TextChanged += cmbProducto_TextChanged;
            // 
            // lblResultados
            // 
            lblResultados.BackColor = SystemColors.ControlLight;
            lblResultados.BorderStyle = BorderStyle.Fixed3D;
            lblResultados.Location = new Point(440, 482);
            lblResultados.Name = "lblResultados";
            lblResultados.Size = new Size(537, 135);
            lblResultados.TabIndex = 9;
            lblResultados.Click += lblResultados_Click;
            // 
            // frmPrincipal
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1189, 825);
            Controls.Add(lblResultados);
            Controls.Add(cmbProducto);
            Controls.Add(mtbPrecioUnitario);
            Controls.Add(btmCancelar);
            Controls.Add(nudCantidad);
            Controls.Add(btmRegistrar);
            Controls.Add(dtpFecha);
            Controls.Add(lblPrecioUnitario);
            Controls.Add(lblCantidad);
            Controls.Add(lblProducto);
            Controls.Add(lblFecha);
            Controls.Add(lblRegistrodeVenta);
            Icon = (Icon)resources.GetObject("$this.Icon");
            Margin = new Padding(4, 5, 4, 5);
            Name = "frmPrincipal";
            Text = "frmPrincipal";
            Load += frmPrincipal_Load;
            ((System.ComponentModel.ISupportInitialize)nudCantidad).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblRegistrodeVenta;
        private Label lblFecha;
        private Label lblProducto;
        private Label lblCantidad;
        private Label lblPrecioUnitario;
        private DateTimePicker dtpFecha;
        private Button btmRegistrar;
        private NumericUpDown nudCantidad;
        private Button btmCancelar;
        private MaskedTextBox mtbPrecioUnitario;
        private ComboBox cmbProducto;
        private Label lblResultados;
    }
}