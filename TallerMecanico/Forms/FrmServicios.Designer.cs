namespace TallerMecanico.Forms
{
    partial class FrmServicios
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
            dgvServicios = new DataGridView();
            txtDescripcion = new TextBox();
            txtNombre = new TextBox();
            nudCosto = new NumericUpDown();
            nudTiempo = new NumericUpDown();
            btnAgregar = new Button();
            btnModificar = new Button();
            btnEliminar = new Button();
            btnRefacciones = new Button();
            btnLimpiar = new Button();
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            label4 = new Label();
            groupBox1 = new GroupBox();
            ((System.ComponentModel.ISupportInitialize)dgvServicios).BeginInit();
            ((System.ComponentModel.ISupportInitialize)nudCosto).BeginInit();
            ((System.ComponentModel.ISupportInitialize)nudTiempo).BeginInit();
            groupBox1.SuspendLayout();
            SuspendLayout();
            // 
            // dgvServicios
            // 
            dgvServicios.AllowUserToAddRows = false;
            dgvServicios.AllowUserToResizeRows = false;
            dgvServicios.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvServicios.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvServicios.Dock = DockStyle.Top;
            dgvServicios.Location = new Point(0, 0);
            dgvServicios.Margin = new Padding(4);
            dgvServicios.MultiSelect = false;
            dgvServicios.Name = "dgvServicios";
            dgvServicios.ReadOnly = true;
            dgvServicios.RowHeadersVisible = false;
            dgvServicios.Size = new Size(1029, 280);
            dgvServicios.TabIndex = 0;
            dgvServicios.CellClick += dgvServicios_CellClick;
            // 
            // txtDescripcion
            // 
            txtDescripcion.Location = new Point(104, 77);
            txtDescripcion.Margin = new Padding(4);
            txtDescripcion.Name = "txtDescripcion";
            txtDescripcion.Size = new Size(208, 29);
            txtDescripcion.TabIndex = 1;
            // 
            // txtNombre
            // 
            txtNombre.Location = new Point(104, 35);
            txtNombre.Margin = new Padding(4);
            txtNombre.Name = "txtNombre";
            txtNombre.Size = new Size(208, 29);
            txtNombre.TabIndex = 2;
            // 
            // nudCosto
            // 
            nudCosto.DecimalPlaces = 2;
            nudCosto.Location = new Point(104, 125);
            nudCosto.Margin = new Padding(3, 1, 3, 1);
            nudCosto.Maximum = new decimal(new int[] { 100000, 0, 0, 0 });
            nudCosto.Name = "nudCosto";
            nudCosto.Size = new Size(208, 29);
            nudCosto.TabIndex = 3;
            // 
            // nudTiempo
            // 
            nudTiempo.DecimalPlaces = 1;
            nudTiempo.Location = new Point(104, 173);
            nudTiempo.Margin = new Padding(3, 1, 3, 1);
            nudTiempo.Maximum = new decimal(new int[] { 24, 0, 0, 0 });
            nudTiempo.Name = "nudTiempo";
            nudTiempo.Size = new Size(208, 29);
            nudTiempo.TabIndex = 4;
            // 
            // btnAgregar
            // 
            btnAgregar.BackColor = Color.SeaGreen;
            btnAgregar.FlatStyle = FlatStyle.Popup;
            btnAgregar.ForeColor = Color.White;
            btnAgregar.Location = new Point(8, 224);
            btnAgregar.Margin = new Padding(4);
            btnAgregar.Name = "btnAgregar";
            btnAgregar.Size = new Size(96, 32);
            btnAgregar.TabIndex = 5;
            btnAgregar.Text = "Agregar";
            btnAgregar.UseVisualStyleBackColor = false;
            btnAgregar.Click += btnAgregar_Click;
            // 
            // btnModificar
            // 
            btnModificar.BackColor = Color.SteelBlue;
            btnModificar.FlatStyle = FlatStyle.Flat;
            btnModificar.ForeColor = Color.White;
            btnModificar.Location = new Point(112, 224);
            btnModificar.Margin = new Padding(4);
            btnModificar.Name = "btnModificar";
            btnModificar.Size = new Size(96, 32);
            btnModificar.TabIndex = 6;
            btnModificar.Text = "Modificar";
            btnModificar.UseVisualStyleBackColor = false;
            btnModificar.Click += btnModificar_Click;
            // 
            // btnEliminar
            // 
            btnEliminar.BackColor = Color.IndianRed;
            btnEliminar.FlatStyle = FlatStyle.Popup;
            btnEliminar.ForeColor = Color.White;
            btnEliminar.Location = new Point(216, 224);
            btnEliminar.Margin = new Padding(4);
            btnEliminar.Name = "btnEliminar";
            btnEliminar.Size = new Size(96, 32);
            btnEliminar.TabIndex = 7;
            btnEliminar.Text = "Eliminar";
            btnEliminar.UseVisualStyleBackColor = false;
            btnEliminar.Click += btnEliminar_Click;
            // 
            // btnRefacciones
            // 
            btnRefacciones.BackColor = Color.Coral;
            btnRefacciones.FlatStyle = FlatStyle.Popup;
            btnRefacciones.ForeColor = Color.White;
            btnRefacciones.Location = new Point(904, 300);
            btnRefacciones.Margin = new Padding(4);
            btnRefacciones.Name = "btnRefacciones";
            btnRefacciones.Size = new Size(109, 32);
            btnRefacciones.TabIndex = 8;
            btnRefacciones.Text = "Refacciones";
            btnRefacciones.UseVisualStyleBackColor = false;
            btnRefacciones.Click += btnRefacciones_Click;
            // 
            // btnLimpiar
            // 
            btnLimpiar.BackColor = Color.Gray;
            btnLimpiar.FlatStyle = FlatStyle.Popup;
            btnLimpiar.ForeColor = Color.White;
            btnLimpiar.Location = new Point(320, 224);
            btnLimpiar.Margin = new Padding(4);
            btnLimpiar.Name = "btnLimpiar";
            btnLimpiar.Size = new Size(96, 32);
            btnLimpiar.TabIndex = 9;
            btnLimpiar.Text = "Limpiar";
            btnLimpiar.UseVisualStyleBackColor = false;
            btnLimpiar.Click += btnLimpiar_Click;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(8, 40);
            label1.Margin = new Padding(4, 0, 4, 0);
            label1.Name = "label1";
            label1.Size = new Size(68, 21);
            label1.TabIndex = 10;
            label1.Text = "Nombre";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(8, 82);
            label2.Margin = new Padding(4, 0, 4, 0);
            label2.Name = "label2";
            label2.Size = new Size(91, 21);
            label2.TabIndex = 11;
            label2.Text = "Descripción";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(8, 128);
            label3.Margin = new Padding(4, 0, 4, 0);
            label3.Name = "label3";
            label3.Size = new Size(50, 21);
            label3.TabIndex = 12;
            label3.Text = "Costo";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(8, 175);
            label4.Margin = new Padding(4, 0, 4, 0);
            label4.Name = "label4";
            label4.Size = new Size(62, 21);
            label4.TabIndex = 13;
            label4.Text = "Tiempo";
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(label1);
            groupBox1.Controls.Add(btnLimpiar);
            groupBox1.Controls.Add(label4);
            groupBox1.Controls.Add(txtDescripcion);
            groupBox1.Controls.Add(btnEliminar);
            groupBox1.Controls.Add(label3);
            groupBox1.Controls.Add(btnModificar);
            groupBox1.Controls.Add(txtNombre);
            groupBox1.Controls.Add(btnAgregar);
            groupBox1.Controls.Add(label2);
            groupBox1.Controls.Add(nudCosto);
            groupBox1.Controls.Add(nudTiempo);
            groupBox1.Location = new Point(15, 288);
            groupBox1.Margin = new Padding(4);
            groupBox1.Name = "groupBox1";
            groupBox1.Padding = new Padding(4);
            groupBox1.Size = new Size(537, 301);
            groupBox1.TabIndex = 14;
            groupBox1.TabStop = false;
            groupBox1.Text = "Datos";
            groupBox1.Enter += groupBox1_Enter;
            // 
            // FrmServicios
            // 
            AutoScaleDimensions = new SizeF(9F, 21F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1029, 630);
            Controls.Add(groupBox1);
            Controls.Add(btnRefacciones);
            Controls.Add(dgvServicios);
            Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            Margin = new Padding(4);
            MaximizeBox = false;
            Name = "FrmServicios";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "FrmServicios";
            Load += FrmServicios_Load;
            ((System.ComponentModel.ISupportInitialize)dgvServicios).EndInit();
            ((System.ComponentModel.ISupportInitialize)nudCosto).EndInit();
            ((System.ComponentModel.ISupportInitialize)nudTiempo).EndInit();
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private DataGridView dgvServicios;
        private TextBox txtDescripcion;
        private TextBox txtNombre;
        private NumericUpDown nudCosto;
        private NumericUpDown nudTiempo;
        private Button btnAgregar;
        private Button btnModificar;
        private Button btnEliminar;
        private Button btnRefacciones;
        private Button btnLimpiar;
        private Label label1;
        private Label label2;
        private Label label3;
        private Label label4;
        private GroupBox groupBox1;
    }
}