namespace AgendaElectronica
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
            lblMovil = new Label();
            lblTelefono = new Label();
            lblCorreo = new Label();
            txtNombre = new TextBox();
            txtApellido = new TextBox();
            txtDireccion = new TextBox();
            txtMovil = new TextBox();
            txtTelefono = new TextBox();
            txtCorreo = new TextBox();
            dtpFecha = new DateTimePicker();
            cmbGenero = new ComboBox();
            cmbEstadoCivil = new ComboBox();
            btnAgregar = new Button();
            btnBuscar = new Button();
            btnModificar = new Button();
            btnEliminar = new Button();
            btnLimpiar = new Button();
            dgvAgenda = new DataGridView();
            lblDireccion = new Label();
            lblApellido = new Label();
            lblNombre = new Label();
            lblEstadoCivil = new Label();
            lblGenero = new Label();
            lblFechaDeNacimiento = new Label();
            ((System.ComponentModel.ISupportInitialize)dgvAgenda).BeginInit();
            SuspendLayout();
            // 
            // lblMovil
            // 
            lblMovil.AutoSize = true;
            lblMovil.Location = new Point(23, 252);
            lblMovil.Name = "lblMovil";
            lblMovil.Size = new Size(46, 20);
            lblMovil.TabIndex = 3;
            lblMovil.Text = "Movil";
            // 
            // lblTelefono
            // 
            lblTelefono.AutoSize = true;
            lblTelefono.Location = new Point(23, 303);
            lblTelefono.Name = "lblTelefono";
            lblTelefono.Size = new Size(67, 20);
            lblTelefono.TabIndex = 4;
            lblTelefono.Text = "Telefono";
            // 
            // lblCorreo
            // 
            lblCorreo.AutoSize = true;
            lblCorreo.Location = new Point(23, 355);
            lblCorreo.Name = "lblCorreo";
            lblCorreo.Size = new Size(54, 20);
            lblCorreo.TabIndex = 5;
            lblCorreo.Text = "Correo";
            // 
            // txtNombre
            // 
            txtNombre.Location = new Point(115, 21);
            txtNombre.Name = "txtNombre";
            txtNombre.Size = new Size(239, 27);
            txtNombre.TabIndex = 6;
            txtNombre.TextAlign = HorizontalAlignment.Center;
            txtNombre.TextChanged += textNombre_TextChanged;
            // 
            // txtApellido
            // 
            txtApellido.Location = new Point(115, 80);
            txtApellido.Name = "txtApellido";
            txtApellido.Size = new Size(239, 27);
            txtApellido.TabIndex = 7;
            txtApellido.TextAlign = HorizontalAlignment.Center;
            // 
            // txtDireccion
            // 
            txtDireccion.Location = new Point(115, 194);
            txtDireccion.Name = "txtDireccion";
            txtDireccion.Size = new Size(239, 27);
            txtDireccion.TabIndex = 8;
            txtDireccion.TextAlign = HorizontalAlignment.Center;
            // 
            // txtMovil
            // 
            txtMovil.Location = new Point(115, 249);
            txtMovil.Name = "txtMovil";
            txtMovil.Size = new Size(239, 27);
            txtMovil.TabIndex = 9;
            txtMovil.TextAlign = HorizontalAlignment.Center;
            // 
            // txtTelefono
            // 
            txtTelefono.Location = new Point(115, 300);
            txtTelefono.Name = "txtTelefono";
            txtTelefono.Size = new Size(239, 27);
            txtTelefono.TabIndex = 10;
            txtTelefono.TextAlign = HorizontalAlignment.Center;
            // 
            // txtCorreo
            // 
            txtCorreo.Location = new Point(115, 348);
            txtCorreo.Name = "txtCorreo";
            txtCorreo.Size = new Size(239, 27);
            txtCorreo.TabIndex = 11;
            txtCorreo.TextAlign = HorizontalAlignment.Center;
            // 
            // dtpFecha
            // 
            dtpFecha.Format = DateTimePickerFormat.Short;
            dtpFecha.Location = new Point(197, 136);
            dtpFecha.Name = "dtpFecha";
            dtpFecha.Size = new Size(140, 27);
            dtpFecha.TabIndex = 12;
            dtpFecha.ValueChanged += dtpFecha_ValueChanged;
            // 
            // cmbGenero
            // 
            cmbGenero.FormattingEnabled = true;
            cmbGenero.Location = new Point(115, 402);
            cmbGenero.Name = "cmbGenero";
            cmbGenero.Size = new Size(239, 28);
            cmbGenero.TabIndex = 13;
            cmbGenero.SelectedIndexChanged += comboBox1_SelectedIndexChanged;
            // 
            // cmbEstadoCivil
            // 
            cmbEstadoCivil.FormattingEnabled = true;
            cmbEstadoCivil.Location = new Point(115, 448);
            cmbEstadoCivil.Name = "cmbEstadoCivil";
            cmbEstadoCivil.Size = new Size(239, 28);
            cmbEstadoCivil.TabIndex = 14;
            cmbEstadoCivil.SelectedIndexChanged += cmbEstadoCivil_SelectedIndexChanged;
            // 
            // btnAgregar
            // 
            btnAgregar.Location = new Point(454, 40);
            btnAgregar.Name = "btnAgregar";
            btnAgregar.Size = new Size(94, 29);
            btnAgregar.TabIndex = 15;
            btnAgregar.Text = "Agregar";
            btnAgregar.UseVisualStyleBackColor = true;
            btnAgregar.Click += btnAgregar_Click;
            // 
            // btnBuscar
            // 
            btnBuscar.Location = new Point(695, 40);
            btnBuscar.Name = "btnBuscar";
            btnBuscar.Size = new Size(94, 29);
            btnBuscar.TabIndex = 16;
            btnBuscar.Text = "Buscar";
            btnBuscar.UseVisualStyleBackColor = true;
            btnBuscar.Click += btnBuscar_Click;
            // 
            // btnModificar
            // 
            btnModificar.Location = new Point(575, 40);
            btnModificar.Name = "btnModificar";
            btnModificar.Size = new Size(94, 29);
            btnModificar.TabIndex = 17;
            btnModificar.Text = "Modificar";
            btnModificar.UseVisualStyleBackColor = true;
            btnModificar.Click += btnModificar_Click;
            // 
            // btnEliminar
            // 
            btnEliminar.Location = new Point(816, 40);
            btnEliminar.Name = "btnEliminar";
            btnEliminar.Size = new Size(94, 29);
            btnEliminar.TabIndex = 18;
            btnEliminar.Text = "Eliminar";
            btnEliminar.UseVisualStyleBackColor = true;
            btnEliminar.Click += btnEliminar_Click;
            // 
            // btnLimpiar
            // 
            btnLimpiar.Location = new Point(944, 40);
            btnLimpiar.Name = "btnLimpiar";
            btnLimpiar.Size = new Size(94, 29);
            btnLimpiar.TabIndex = 19;
            btnLimpiar.Text = "Limpiar";
            btnLimpiar.UseVisualStyleBackColor = true;
            btnLimpiar.Click += btnLimpiar_Click;
            // 
            // dgvAgenda
            // 
            dgvAgenda.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvAgenda.Location = new Point(454, 98);
            dgvAgenda.Name = "dgvAgenda";
            dgvAgenda.RowHeadersWidth = 51;
            dgvAgenda.Size = new Size(584, 378);
            dgvAgenda.TabIndex = 20;
            // 
            // lblDireccion
            // 
            lblDireccion.AutoSize = true;
            lblDireccion.Location = new Point(23, 197);
            lblDireccion.Name = "lblDireccion";
            lblDireccion.Size = new Size(72, 20);
            lblDireccion.TabIndex = 2;
            lblDireccion.Text = "Direccion";
            // 
            // lblApellido
            // 
            lblApellido.AutoSize = true;
            lblApellido.Location = new Point(23, 83);
            lblApellido.Name = "lblApellido";
            lblApellido.Size = new Size(66, 20);
            lblApellido.TabIndex = 1;
            lblApellido.Text = "Apellido";
            lblApellido.Click += label1_Click_1;
            // 
            // lblNombre
            // 
            lblNombre.AutoSize = true;
            lblNombre.Location = new Point(23, 24);
            lblNombre.Name = "lblNombre";
            lblNombre.Size = new Size(64, 20);
            lblNombre.TabIndex = 0;
            lblNombre.Text = "Nombre";
            lblNombre.Click += label1_Click;
            // 
            // lblEstadoCivil
            // 
            lblEstadoCivil.AutoSize = true;
            lblEstadoCivil.Location = new Point(23, 456);
            lblEstadoCivil.Name = "lblEstadoCivil";
            lblEstadoCivil.Size = new Size(86, 20);
            lblEstadoCivil.TabIndex = 21;
            lblEstadoCivil.Text = "Estado Civil";
            // 
            // lblGenero
            // 
            lblGenero.AutoSize = true;
            lblGenero.Location = new Point(23, 402);
            lblGenero.Name = "lblGenero";
            lblGenero.Size = new Size(57, 20);
            lblGenero.TabIndex = 22;
            lblGenero.Text = "Genero";
            // 
            // lblFechaDeNacimiento
            // 
            lblFechaDeNacimiento.AutoSize = true;
            lblFechaDeNacimiento.Location = new Point(23, 143);
            lblFechaDeNacimiento.Name = "lblFechaDeNacimiento";
            lblFechaDeNacimiento.Size = new Size(149, 20);
            lblFechaDeNacimiento.TabIndex = 23;
            lblFechaDeNacimiento.Text = "Fecha de Nacimiento";
            lblFechaDeNacimiento.Click += label3_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1139, 537);
            Controls.Add(lblFechaDeNacimiento);
            Controls.Add(lblGenero);
            Controls.Add(lblEstadoCivil);
            Controls.Add(dgvAgenda);
            Controls.Add(btnLimpiar);
            Controls.Add(btnEliminar);
            Controls.Add(btnModificar);
            Controls.Add(btnBuscar);
            Controls.Add(btnAgregar);
            Controls.Add(cmbEstadoCivil);
            Controls.Add(cmbGenero);
            Controls.Add(dtpFecha);
            Controls.Add(txtCorreo);
            Controls.Add(txtTelefono);
            Controls.Add(txtMovil);
            Controls.Add(txtDireccion);
            Controls.Add(txtApellido);
            Controls.Add(txtNombre);
            Controls.Add(lblCorreo);
            Controls.Add(lblTelefono);
            Controls.Add(lblMovil);
            Controls.Add(lblDireccion);
            Controls.Add(lblApellido);
            Controls.Add(lblNombre);
            Name = "Form1";
            Text = "Form1";
            Load += Form1_Load;
            ((System.ComponentModel.ISupportInitialize)dgvAgenda).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion
        private Label lblMovil;
        private Label lblTelefono;
        private Label lblCorreo;
        private TextBox txtNombre;
        private TextBox txtApellido;
        private TextBox txtDireccion;
        private TextBox txtMovil;
        private TextBox txtTelefono;
        private TextBox txtCorreo;
        private DateTimePicker dtpFecha;
        private ComboBox cmbGenero;
        private ComboBox cmbEstadoCivil;
        private Button btnAgregar;
        private Button btnBuscar;
        private Button btnModificar;
        private Button btnEliminar;
        private Button btnLimpiar;
        private DataGridView dgvAgenda;
        private Label lblDireccion;
        private Label lblApellido;
        private Label lblNombre;
        private Label lblEstadoCivil;
        private Label lblGenero;
        private Label lblFechaDeNacimiento;
    }
}
