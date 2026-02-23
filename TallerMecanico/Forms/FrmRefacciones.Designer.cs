namespace TallerMecanico.Forms
{
    partial class FrmRefacciones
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
            dgvRefacciones = new DataGridView();
            txtCodigo = new TextBox();
            nudPrecio = new NumericUpDown();
            btnAgregar = new Button();
            btnModificar = new Button();
            btnEliminar = new Button();
            btnLimpiar = new Button();
            txtNombre = new TextBox();
            txtMarca = new TextBox();
            txtProveedor = new TextBox();
            nudStockActual = new NumericUpDown();
            nudStockMinimo = new NumericUpDown();
            groupBox1 = new GroupBox();
            label7 = new Label();
            label1 = new Label();
            label6 = new Label();
            label5 = new Label();
            label4 = new Label();
            label3 = new Label();
            label2 = new Label();
            ((System.ComponentModel.ISupportInitialize)dgvRefacciones).BeginInit();
            ((System.ComponentModel.ISupportInitialize)nudPrecio).BeginInit();
            ((System.ComponentModel.ISupportInitialize)nudStockActual).BeginInit();
            ((System.ComponentModel.ISupportInitialize)nudStockMinimo).BeginInit();
            groupBox1.SuspendLayout();
            SuspendLayout();
            // 
            // dgvRefacciones
            // 
            dgvRefacciones.AllowUserToAddRows = false;
            dgvRefacciones.AllowUserToDeleteRows = false;
            dgvRefacciones.AllowUserToResizeRows = false;
            dgvRefacciones.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvRefacciones.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvRefacciones.Dock = DockStyle.Top;
            dgvRefacciones.Location = new Point(0, 0);
            dgvRefacciones.MultiSelect = false;
            dgvRefacciones.Name = "dgvRefacciones";
            dgvRefacciones.ReadOnly = true;
            dgvRefacciones.RowHeadersVisible = false;
            dgvRefacciones.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvRefacciones.Size = new Size(800, 150);
            dgvRefacciones.TabIndex = 0;
            dgvRefacciones.CellClick += dgvRefacciones_CellClick;
            // 
            // txtCodigo
            // 
            txtCodigo.Location = new Point(103, 29);
            txtCodigo.Name = "txtCodigo";
            txtCodigo.Size = new Size(120, 23);
            txtCodigo.TabIndex = 1;
            // 
            // nudPrecio
            // 
            nudPrecio.DecimalPlaces = 2;
            nudPrecio.Location = new Point(103, 116);
            nudPrecio.Maximum = new decimal(new int[] { 100000, 0, 0, 0 });
            nudPrecio.Name = "nudPrecio";
            nudPrecio.Size = new Size(120, 23);
            nudPrecio.TabIndex = 2;
            // 
            // btnAgregar
            // 
            btnAgregar.BackColor = Color.SeaGreen;
            btnAgregar.FlatStyle = FlatStyle.Popup;
            btnAgregar.ForeColor = Color.White;
            btnAgregar.Location = new Point(6, 253);
            btnAgregar.Name = "btnAgregar";
            btnAgregar.Size = new Size(75, 23);
            btnAgregar.TabIndex = 3;
            btnAgregar.Text = "Agregar";
            btnAgregar.UseVisualStyleBackColor = false;
            btnAgregar.Click += btnAgregar_Click;
            // 
            // btnModificar
            // 
            btnModificar.BackColor = Color.SteelBlue;
            btnModificar.FlatStyle = FlatStyle.Popup;
            btnModificar.ForeColor = Color.White;
            btnModificar.Location = new Point(87, 253);
            btnModificar.Name = "btnModificar";
            btnModificar.Size = new Size(75, 23);
            btnModificar.TabIndex = 4;
            btnModificar.Text = "Modificar";
            btnModificar.UseVisualStyleBackColor = false;
            btnModificar.Click += btnModificar_Click;
            // 
            // btnEliminar
            // 
            btnEliminar.BackColor = Color.IndianRed;
            btnEliminar.FlatStyle = FlatStyle.Popup;
            btnEliminar.ForeColor = Color.White;
            btnEliminar.Location = new Point(168, 253);
            btnEliminar.Name = "btnEliminar";
            btnEliminar.Size = new Size(75, 23);
            btnEliminar.TabIndex = 5;
            btnEliminar.Text = "Eliminar";
            btnEliminar.UseVisualStyleBackColor = false;
            btnEliminar.Click += btnEliminar_Click;
            // 
            // btnLimpiar
            // 
            btnLimpiar.BackColor = Color.Gray;
            btnLimpiar.FlatStyle = FlatStyle.Popup;
            btnLimpiar.ForeColor = Color.White;
            btnLimpiar.Location = new Point(249, 253);
            btnLimpiar.Name = "btnLimpiar";
            btnLimpiar.Size = new Size(75, 23);
            btnLimpiar.TabIndex = 6;
            btnLimpiar.Text = "Limpiar";
            btnLimpiar.UseVisualStyleBackColor = false;
            btnLimpiar.Click += btnLimpiar_Click;
            // 
            // txtNombre
            // 
            txtNombre.Location = new Point(103, 58);
            txtNombre.Name = "txtNombre";
            txtNombre.Size = new Size(120, 23);
            txtNombre.TabIndex = 7;
            // 
            // txtMarca
            // 
            txtMarca.Location = new Point(103, 87);
            txtMarca.Name = "txtMarca";
            txtMarca.Size = new Size(120, 23);
            txtMarca.TabIndex = 8;
            // 
            // txtProveedor
            // 
            txtProveedor.Location = new Point(103, 203);
            txtProveedor.Name = "txtProveedor";
            txtProveedor.Size = new Size(120, 23);
            txtProveedor.TabIndex = 9;
            // 
            // nudStockActual
            // 
            nudStockActual.Location = new Point(103, 145);
            nudStockActual.Name = "nudStockActual";
            nudStockActual.Size = new Size(120, 23);
            nudStockActual.TabIndex = 10;
            // 
            // nudStockMinimo
            // 
            nudStockMinimo.Location = new Point(103, 174);
            nudStockMinimo.Name = "nudStockMinimo";
            nudStockMinimo.Size = new Size(120, 23);
            nudStockMinimo.TabIndex = 11;
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(label7);
            groupBox1.Controls.Add(btnLimpiar);
            groupBox1.Controls.Add(label1);
            groupBox1.Controls.Add(btnEliminar);
            groupBox1.Controls.Add(label6);
            groupBox1.Controls.Add(btnModificar);
            groupBox1.Controls.Add(txtCodigo);
            groupBox1.Controls.Add(btnAgregar);
            groupBox1.Controls.Add(label5);
            groupBox1.Controls.Add(nudPrecio);
            groupBox1.Controls.Add(label4);
            groupBox1.Controls.Add(txtNombre);
            groupBox1.Controls.Add(label3);
            groupBox1.Controls.Add(txtMarca);
            groupBox1.Controls.Add(label2);
            groupBox1.Controls.Add(txtProveedor);
            groupBox1.Controls.Add(nudStockActual);
            groupBox1.Controls.Add(nudStockMinimo);
            groupBox1.Location = new Point(12, 156);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(392, 282);
            groupBox1.TabIndex = 12;
            groupBox1.TabStop = false;
            groupBox1.Text = "Datos";
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Location = new Point(12, 206);
            label7.Name = "label7";
            label7.Size = new Size(61, 15);
            label7.TabIndex = 19;
            label7.Text = "Proveedor";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(15, 32);
            label1.Name = "label1";
            label1.Size = new Size(46, 15);
            label1.TabIndex = 13;
            label1.Text = "Código";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Location = new Point(12, 176);
            label6.Name = "label6";
            label6.Size = new Size(81, 15);
            label6.TabIndex = 18;
            label6.Text = "Stock Minimo";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(12, 147);
            label5.Name = "label5";
            label5.Size = new Size(73, 15);
            label5.TabIndex = 17;
            label5.Text = "Stock Actual";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(12, 118);
            label4.Name = "label4";
            label4.Size = new Size(85, 15);
            label4.TabIndex = 16;
            label4.Text = "Precio Unitario";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(12, 90);
            label3.Name = "label3";
            label3.Size = new Size(40, 15);
            label3.TabIndex = 15;
            label3.Text = "Marca";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(12, 61);
            label2.Name = "label2";
            label2.Size = new Size(51, 15);
            label2.TabIndex = 14;
            label2.Text = "Nombre";
            // 
            // FrmRefacciones
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(groupBox1);
            Controls.Add(dgvRefacciones);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MinimizeBox = false;
            Name = "FrmRefacciones";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "FrmRefacciones";
            Load += FrmRefacciones_Load;
            ((System.ComponentModel.ISupportInitialize)dgvRefacciones).EndInit();
            ((System.ComponentModel.ISupportInitialize)nudPrecio).EndInit();
            ((System.ComponentModel.ISupportInitialize)nudStockActual).EndInit();
            ((System.ComponentModel.ISupportInitialize)nudStockMinimo).EndInit();
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private DataGridView dgvRefacciones;
        private TextBox txtCodigo;
        private NumericUpDown nudPrecio;
        private Button btnAgregar;
        private Button btnModificar;
        private Button btnEliminar;
        private Button btnLimpiar;
        private TextBox txtNombre;
        private TextBox txtMarca;
        private TextBox txtProveedor;
        private NumericUpDown nudStockActual;
        private NumericUpDown nudStockMinimo;
        private GroupBox groupBox1;
        private Label label1;
        private Label label2;
        private Label label3;
        private Label label4;
        private Label label5;
        private Label label6;
        private Label label7;
    }
}