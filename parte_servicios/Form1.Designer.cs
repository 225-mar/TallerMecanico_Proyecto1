namespace proyecto1_u2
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
            tabPage2 = new TabPage();
            btnLimpiar2 = new Button();
            btnEliminar2 = new Button();
            btnEditar2 = new Button();
            dataGridRefacciones = new DataGridView();
            txtID = new TextBox();
            label9 = new Label();
            btnAgregar2 = new Button();
            txtProveedor = new TextBox();
            txtSMinimo = new TextBox();
            txtSActual = new TextBox();
            txtPrecio = new TextBox();
            txtMarca = new TextBox();
            txtNombre2 = new TextBox();
            lbProveedor = new Label();
            lbSMinimo = new Label();
            lbSActual = new Label();
            lbPrecio = new Label();
            lbMarca = new Label();
            lnNombre = new Label();
            tabPage1 = new TabPage();
            btnLimpiar = new Button();
            txtTiempo = new TextBox();
            label2 = new Label();
            txtCosto = new TextBox();
            label3 = new Label();
            btnEliminar = new Button();
            btnEditar = new Button();
            dgvServicios = new DataGridView();
            btnAgregar = new Button();
            txtDescripcion = new TextBox();
            label7 = new Label();
            txtNombre = new TextBox();
            label6 = new Label();
            txtIdServicio = new TextBox();
            label1 = new Label();
            tabControl1 = new TabControl();
            tabPage2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridRefacciones).BeginInit();
            tabPage1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvServicios).BeginInit();
            tabControl1.SuspendLayout();
            SuspendLayout();
            // 
            // tabPage2
            // 
            tabPage2.BackColor = Color.FromArgb(214, 228, 240);
            tabPage2.Controls.Add(btnLimpiar2);
            tabPage2.Controls.Add(btnEliminar2);
            tabPage2.Controls.Add(btnEditar2);
            tabPage2.Controls.Add(dataGridRefacciones);
            tabPage2.Controls.Add(txtID);
            tabPage2.Controls.Add(label9);
            tabPage2.Controls.Add(btnAgregar2);
            tabPage2.Controls.Add(txtProveedor);
            tabPage2.Controls.Add(txtSMinimo);
            tabPage2.Controls.Add(txtSActual);
            tabPage2.Controls.Add(txtPrecio);
            tabPage2.Controls.Add(txtMarca);
            tabPage2.Controls.Add(txtNombre2);
            tabPage2.Controls.Add(lbProveedor);
            tabPage2.Controls.Add(lbSMinimo);
            tabPage2.Controls.Add(lbSActual);
            tabPage2.Controls.Add(lbPrecio);
            tabPage2.Controls.Add(lbMarca);
            tabPage2.Controls.Add(lnNombre);
            tabPage2.Location = new Point(4, 29);
            tabPage2.Margin = new Padding(3, 4, 3, 4);
            tabPage2.Name = "tabPage2";
            tabPage2.Padding = new Padding(3, 4, 3, 4);
            tabPage2.Size = new Size(1130, 822);
            tabPage2.TabIndex = 1;
            tabPage2.Text = "Refacciones";
            // 
            // btnLimpiar2
            // 
            btnLimpiar2.Font = new Font("Verdana", 12F);
            btnLimpiar2.Location = new Point(860, 371);
            btnLimpiar2.Margin = new Padding(3, 4, 3, 4);
            btnLimpiar2.Name = "btnLimpiar2";
            btnLimpiar2.Size = new Size(191, 40);
            btnLimpiar2.TabIndex = 10;
            btnLimpiar2.Text = "Limpiar campos";
            btnLimpiar2.UseVisualStyleBackColor = true;
            btnLimpiar2.Click += btnLimpiar2_Click;
            // 
            // btnEliminar2
            // 
            btnEliminar2.Font = new Font("Verdana", 12F);
            btnEliminar2.Location = new Point(627, 370);
            btnEliminar2.Margin = new Padding(3, 4, 3, 4);
            btnEliminar2.Name = "btnEliminar2";
            btnEliminar2.Size = new Size(114, 40);
            btnEliminar2.TabIndex = 9;
            btnEliminar2.Text = "Eliminar";
            btnEliminar2.UseVisualStyleBackColor = true;
            btnEliminar2.Click += btnEliminar2_Click;
            // 
            // btnEditar2
            // 
            btnEditar2.Font = new Font("Verdana", 12F);
            btnEditar2.Location = new Point(378, 369);
            btnEditar2.Margin = new Padding(3, 4, 3, 4);
            btnEditar2.Name = "btnEditar2";
            btnEditar2.Size = new Size(114, 41);
            btnEditar2.TabIndex = 8;
            btnEditar2.Text = "Editar";
            btnEditar2.UseVisualStyleBackColor = true;
            btnEditar2.Click += btnEditar2_Click;
            // 
            // dataGridRefacciones
            // 
            dataGridRefacciones.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridRefacciones.Location = new Point(102, 445);
            dataGridRefacciones.Margin = new Padding(3, 4, 3, 4);
            dataGridRefacciones.Name = "dataGridRefacciones";
            dataGridRefacciones.RowHeadersWidth = 51;
            dataGridRefacciones.Size = new Size(949, 350);
            dataGridRefacciones.TabIndex = 0;
            dataGridRefacciones.CellClick += dataGridRefacciones_CellClick;
            dataGridRefacciones.DataError += dataGridRefacciones_DataError;
            // 
            // txtID
            // 
            txtID.Font = new Font("Verdana", 16F);
            txtID.Location = new Point(426, 76);
            txtID.Margin = new Padding(3, 4, 3, 4);
            txtID.Name = "txtID";
            txtID.ReadOnly = true;
            txtID.Size = new Size(266, 40);
            txtID.TabIndex = 0;
            // 
            // label9
            // 
            label9.AutoSize = true;
            label9.Font = new Font("Verdana", 16F);
            label9.Location = new Point(426, 21);
            label9.Name = "label9";
            label9.Size = new Size(266, 32);
            label9.TabIndex = 0;
            label9.Text = "ID de la refacción:";
            // 
            // btnAgregar2
            // 
            btnAgregar2.Font = new Font("Verdana", 12F);
            btnAgregar2.Location = new Point(130, 368);
            btnAgregar2.Margin = new Padding(3, 4, 3, 4);
            btnAgregar2.Name = "btnAgregar2";
            btnAgregar2.Size = new Size(117, 43);
            btnAgregar2.TabIndex = 7;
            btnAgregar2.Text = "Agregar";
            btnAgregar2.UseVisualStyleBackColor = true;
            btnAgregar2.Click += btnAgregar2_Click;
            // 
            // txtProveedor
            // 
            txtProveedor.Font = new Font("Verdana", 12F);
            txtProveedor.Location = new Point(739, 281);
            txtProveedor.Margin = new Padding(3, 4, 3, 4);
            txtProveedor.Name = "txtProveedor";
            txtProveedor.Size = new Size(239, 32);
            txtProveedor.TabIndex = 6;
            // 
            // txtSMinimo
            // 
            txtSMinimo.Font = new Font("Verdana", 12F);
            txtSMinimo.Location = new Point(739, 221);
            txtSMinimo.Margin = new Padding(3, 4, 3, 4);
            txtSMinimo.Name = "txtSMinimo";
            txtSMinimo.Size = new Size(239, 32);
            txtSMinimo.TabIndex = 5;
            // 
            // txtSActual
            // 
            txtSActual.Font = new Font("Verdana", 12F);
            txtSActual.Location = new Point(739, 156);
            txtSActual.Margin = new Padding(3, 4, 3, 4);
            txtSActual.Name = "txtSActual";
            txtSActual.Size = new Size(239, 32);
            txtSActual.TabIndex = 4;
            // 
            // txtPrecio
            // 
            txtPrecio.Font = new Font("Verdana", 12F);
            txtPrecio.Location = new Point(245, 265);
            txtPrecio.Margin = new Padding(3, 4, 3, 4);
            txtPrecio.Name = "txtPrecio";
            txtPrecio.Size = new Size(239, 32);
            txtPrecio.TabIndex = 3;
            // 
            // txtMarca
            // 
            txtMarca.Font = new Font("Verdana", 12F);
            txtMarca.Location = new Point(245, 198);
            txtMarca.Margin = new Padding(3, 4, 3, 4);
            txtMarca.Name = "txtMarca";
            txtMarca.Size = new Size(239, 32);
            txtMarca.TabIndex = 2;
            // 
            // txtNombre2
            // 
            txtNombre2.Font = new Font("Verdana", 12F);
            txtNombre2.Location = new Point(245, 150);
            txtNombre2.Margin = new Padding(3, 4, 3, 4);
            txtNombre2.Name = "txtNombre2";
            txtNombre2.Size = new Size(239, 32);
            txtNombre2.TabIndex = 1;
            // 
            // lbProveedor
            // 
            lbProveedor.AutoSize = true;
            lbProveedor.Font = new Font("Verdana", 12F);
            lbProveedor.Location = new Point(586, 281);
            lbProveedor.Name = "lbProveedor";
            lbProveedor.Size = new Size(123, 25);
            lbProveedor.TabIndex = 0;
            lbProveedor.Text = "Proveedor:";
            // 
            // lbSMinimo
            // 
            lbSMinimo.AutoSize = true;
            lbSMinimo.Font = new Font("Verdana", 12F);
            lbSMinimo.Location = new Point(586, 221);
            lbSMinimo.Name = "lbSMinimo";
            lbSMinimo.Size = new Size(157, 25);
            lbSMinimo.TabIndex = 0;
            lbSMinimo.Text = "Stock Minimo:";
            // 
            // lbSActual
            // 
            lbSActual.AutoSize = true;
            lbSActual.Font = new Font("Verdana", 12F);
            lbSActual.Location = new Point(586, 156);
            lbSActual.Name = "lbSActual";
            lbSActual.Size = new Size(147, 25);
            lbSActual.TabIndex = 0;
            lbSActual.Text = "Stock Actual:";
            // 
            // lbPrecio
            // 
            lbPrecio.AutoSize = true;
            lbPrecio.Font = new Font("Verdana", 12F);
            lbPrecio.Location = new Point(105, 269);
            lbPrecio.Name = "lbPrecio";
            lbPrecio.Size = new Size(82, 25);
            lbPrecio.TabIndex = 0;
            lbPrecio.Text = "Precio:";
            // 
            // lbMarca
            // 
            lbMarca.AutoSize = true;
            lbMarca.Font = new Font("Verdana", 12F);
            lbMarca.Location = new Point(105, 209);
            lbMarca.Name = "lbMarca";
            lbMarca.Size = new Size(81, 25);
            lbMarca.TabIndex = 0;
            lbMarca.Text = "Marca:";
            // 
            // lnNombre
            // 
            lnNombre.AutoSize = true;
            lnNombre.Font = new Font("Verdana", 12F);
            lnNombre.Location = new Point(105, 150);
            lnNombre.Name = "lnNombre";
            lnNombre.Size = new Size(100, 25);
            lnNombre.TabIndex = 0;
            lnNombre.Text = "Nombre:";
            // 
            // tabPage1
            // 
            tabPage1.BackColor = Color.FromArgb(214, 228, 240);
            tabPage1.Controls.Add(btnLimpiar);
            tabPage1.Controls.Add(txtTiempo);
            tabPage1.Controls.Add(label2);
            tabPage1.Controls.Add(txtCosto);
            tabPage1.Controls.Add(label3);
            tabPage1.Controls.Add(btnEliminar);
            tabPage1.Controls.Add(btnEditar);
            tabPage1.Controls.Add(dgvServicios);
            tabPage1.Controls.Add(btnAgregar);
            tabPage1.Controls.Add(txtDescripcion);
            tabPage1.Controls.Add(label7);
            tabPage1.Controls.Add(txtNombre);
            tabPage1.Controls.Add(label6);
            tabPage1.Controls.Add(txtIdServicio);
            tabPage1.Controls.Add(label1);
            tabPage1.Location = new Point(4, 29);
            tabPage1.Margin = new Padding(3, 4, 3, 4);
            tabPage1.Name = "tabPage1";
            tabPage1.Padding = new Padding(3, 4, 3, 4);
            tabPage1.Size = new Size(1130, 822);
            tabPage1.TabIndex = 0;
            tabPage1.Text = "Servicios";
            // 
            // btnLimpiar
            // 
            btnLimpiar.Font = new Font("Verdana", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnLimpiar.Location = new Point(897, 329);
            btnLimpiar.Margin = new Padding(3, 4, 3, 4);
            btnLimpiar.Name = "btnLimpiar";
            btnLimpiar.Size = new Size(215, 53);
            btnLimpiar.TabIndex = 8;
            btnLimpiar.Text = "Limpiar campos";
            btnLimpiar.UseVisualStyleBackColor = true;
            btnLimpiar.Click += btnLimpiar_Click;
            // 
            // txtTiempo
            // 
            txtTiempo.Font = new Font("Verdana", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtTiempo.Location = new Point(711, 250);
            txtTiempo.Margin = new Padding(3, 4, 3, 4);
            txtTiempo.Name = "txtTiempo";
            txtTiempo.Size = new Size(271, 32);
            txtTiempo.TabIndex = 4;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Verdana", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label2.Location = new Point(597, 257);
            label2.Name = "label2";
            label2.Size = new Size(94, 25);
            label2.TabIndex = 0;
            label2.Text = "Tiempo:";
            label2.TextAlign = ContentAlignment.BottomLeft;
            // 
            // txtCosto
            // 
            txtCosto.Font = new Font("Verdana", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtCosto.Location = new Point(241, 250);
            txtCosto.Margin = new Padding(3, 4, 3, 4);
            txtCosto.Name = "txtCosto";
            txtCosto.Size = new Size(271, 32);
            txtCosto.TabIndex = 2;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Verdana", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label3.Location = new Point(146, 257);
            label3.Name = "label3";
            label3.Size = new Size(77, 25);
            label3.TabIndex = 0;
            label3.Text = "Costo:";
            // 
            // btnEliminar
            // 
            btnEliminar.Font = new Font("Verdana", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnEliminar.Location = new Point(509, 329);
            btnEliminar.Margin = new Padding(3, 4, 3, 4);
            btnEliminar.Name = "btnEliminar";
            btnEliminar.Size = new Size(128, 53);
            btnEliminar.TabIndex = 7;
            btnEliminar.Text = "Eliminar";
            btnEliminar.UseVisualStyleBackColor = true;
            btnEliminar.Click += btnEliminar_Click;
            // 
            // btnEditar
            // 
            btnEditar.Font = new Font("Verdana", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnEditar.Location = new Point(245, 329);
            btnEditar.Margin = new Padding(3, 4, 3, 4);
            btnEditar.Name = "btnEditar";
            btnEditar.Size = new Size(128, 53);
            btnEditar.TabIndex = 6;
            btnEditar.Text = "Editar";
            btnEditar.UseVisualStyleBackColor = true;
            btnEditar.Click += btnEditar_Click;
            // 
            // dgvServicios
            // 
            dgvServicios.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvServicios.Location = new Point(178, 424);
            dgvServicios.Margin = new Padding(3, 4, 3, 4);
            dgvServicios.Name = "dgvServicios";
            dgvServicios.RowHeadersWidth = 51;
            dgvServicios.Size = new Size(804, 361);
            dgvServicios.TabIndex = 0;
            dgvServicios.CellClick += dgvServicios_CellClick;
            dgvServicios.DataError += dgvServicios_DataError;
            // 
            // btnAgregar
            // 
            btnAgregar.Font = new Font("Verdana", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnAgregar.Location = new Point(21, 329);
            btnAgregar.Margin = new Padding(3, 4, 3, 4);
            btnAgregar.Name = "btnAgregar";
            btnAgregar.Size = new Size(128, 53);
            btnAgregar.TabIndex = 5;
            btnAgregar.Text = "Agregar";
            btnAgregar.UseVisualStyleBackColor = true;
            btnAgregar.Click += btnAgregar_Click;
            // 
            // txtDescripcion
            // 
            txtDescripcion.Font = new Font("Verdana", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtDescripcion.Location = new Point(711, 167);
            txtDescripcion.Margin = new Padding(3, 4, 3, 4);
            txtDescripcion.Name = "txtDescripcion";
            txtDescripcion.Size = new Size(271, 32);
            txtDescripcion.TabIndex = 3;
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Font = new Font("Verdana", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label7.Location = new Point(555, 174);
            label7.Name = "label7";
            label7.Size = new Size(136, 25);
            label7.TabIndex = 0;
            label7.Text = "Descripción:";
            label7.TextAlign = ContentAlignment.BottomLeft;
            // 
            // txtNombre
            // 
            txtNombre.Font = new Font("Verdana", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtNombre.Location = new Point(241, 167);
            txtNombre.Margin = new Padding(3, 4, 3, 4);
            txtNombre.Name = "txtNombre";
            txtNombre.Size = new Size(271, 32);
            txtNombre.TabIndex = 1;
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Font = new Font("Verdana", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label6.Location = new Point(123, 174);
            label6.Name = "label6";
            label6.Size = new Size(100, 25);
            label6.TabIndex = 0;
            label6.Text = "Nombre:";
            // 
            // txtIdServicio
            // 
            txtIdServicio.Font = new Font("Verdana", 16F);
            txtIdServicio.Location = new Point(462, 78);
            txtIdServicio.Margin = new Padding(3, 4, 3, 4);
            txtIdServicio.Name = "txtIdServicio";
            txtIdServicio.ReadOnly = true;
            txtIdServicio.Size = new Size(269, 40);
            txtIdServicio.TabIndex = 0;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Verdana", 16F);
            label1.Location = new Point(485, 18);
            label1.Name = "label1";
            label1.Size = new Size(220, 32);
            label1.TabIndex = 0;
            label1.Text = "ID del servicio:";
            // 
            // tabControl1
            // 
            tabControl1.Controls.Add(tabPage1);
            tabControl1.Controls.Add(tabPage2);
            tabControl1.Location = new Point(14, 16);
            tabControl1.Margin = new Padding(3, 4, 3, 4);
            tabControl1.Name = "tabControl1";
            tabControl1.SelectedIndex = 0;
            tabControl1.Size = new Size(1138, 855);
            tabControl1.TabIndex = 0;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(234, 242, 248);
            ClientSize = new Size(1164, 887);
            Controls.Add(tabControl1);
            Margin = new Padding(3, 4, 3, 4);
            Name = "Form1";
            Text = "Taller Mecanico";
            Load += Form1_Load;
            tabPage2.ResumeLayout(false);
            tabPage2.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridRefacciones).EndInit();
            tabPage1.ResumeLayout(false);
            tabPage1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvServicios).EndInit();
            tabControl1.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private TabPage tabPage2;
        private TabPage tabPage1;
        private TextBox txtIdServicio;
        private Label label1;
        private TabControl tabControl1;
        private DateTimePicker dtpIngreso;
        private DateTimePicker dtpEstimada;
        private Label label4;
        private DateTimePicker dtpReal;
        private TextBox txtNombre;
        private Label label6;
        private TextBox txtEstado;
        private Label label5;
        private TextBox txtDescripcion;
        private Label label7;
        private DataGridView dgvServicios;
        private Button btnAgregar;
        private Button btnEliminar;
        private Button btnEditar;
        private TextBox txtTiempo;
        private Label label2;
        private TextBox txtCosto;
        private Label label3;
        private Button btnVer;
        private Button btnEliminar2;
        private Button btnEditar2;
        private DataGridView dataGridRefacciones;
        private TextBox txtID;
        private Label label9;
        private Button btnAgregar2;
        private TextBox txtProveedor;
        private TextBox txtSMinimo;
        private TextBox txtSActual;
        private TextBox txtPrecio;
        private TextBox txtMarca;
        private TextBox txtNombre2;
        private Label lbProveedor;
        private Label lbSMinimo;
        private Label lbSActual;
        private Label lbPrecio;
        private Label lbMarca;
        private Label lnNombre;
        private Button btnLimpiar;
        private Button btnLimpiar2;
    }
}
