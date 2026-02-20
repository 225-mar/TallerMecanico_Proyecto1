using proyecto1_u2;
using System.Windows.Forms;

namespace proyecto1_u2
{
    public partial class Form1 : Form
    {
        // Instancias de los DAO
        clsDaoServicio daoServicios = new clsDaoServicio();
        RefaccionDAO daoRefacciones = new RefaccionDAO();

        public Form1()
        {
            InitializeComponent();
        }

        // Cargar datos al iniciar
        private void Form1_Load(object sender, EventArgs e)
        {
            CargarServicios();
            CargarRefacciones();
        }

        // Cargar tabla de servicios
        private void CargarServicios()
        {
            dgvServicios.DataSource = daoServicios.Mostrar();
        }

        // Cargar tabla de refacciones
        private void CargarRefacciones()
        {
            dataGridRefacciones.DataSource = daoRefacciones.ObtenerRefacciones();
        }

        // Validar campos obligatorios de servicios
        private bool CamposValidos()
        {
            if (txtNombre.Text.Trim() == "")
            {
                MessageBox.Show("El nombre es obligatorio");
                return false;
            }

            if (txtCosto.Text.Trim() == "")
            {
                MessageBox.Show("El costo es obligatorio");
                return false;
            }

            if (txtTiempo.Text.Trim() == "")
            {
                MessageBox.Show("El tiempo estimado es obligatorio");
                return false;
            }

            return true;
        }

        // Limpiar campos servicios
        private void LimpiarCampos()
        {
            txtIdServicio.Clear();
            txtNombre.Clear();
            txtDescripcion.Clear();
            txtCosto.Clear();
            txtTiempo.Clear();
        }

        // Limpiar campos refacciones
        private void LimpiarRefacciones()
        {
            txtID.Clear();
            txtNombre2.Clear();
            txtMarca.Clear();
            txtPrecio.Clear();
            txtSActual.Clear();
            txtSMinimo.Clear();
            txtProveedor.Clear();
        }

        // ===========================
        // SERVICIOS
        // ===========================

        private void dgvServicios_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;

            DataGridViewRow fila = dgvServicios.Rows[e.RowIndex];

            txtIdServicio.Text = fila.Cells["id_servicio"].Value.ToString();
            txtNombre.Text = fila.Cells["nombre"].Value.ToString();
            txtDescripcion.Text = fila.Cells["descripcion"].Value.ToString();
            txtCosto.Text = fila.Cells["costo_base"].Value.ToString();
            txtTiempo.Text = fila.Cells["tiempo_estimado"].Value.ToString();
        }

        private void btnAgregar_Click(object sender, EventArgs e)
        {
            if (!CamposValidos()) return;

            if (!decimal.TryParse(txtCosto.Text, out decimal costo))
            {
                MessageBox.Show("El costo debe ser numérico");
                return;
            }

            if (!decimal.TryParse(txtTiempo.Text, out decimal tiempo))
            {
                MessageBox.Show("El tiempo debe ser numérico");
                return;
            }

            clsServicio servicio = new clsServicio
            {
                Nombre = txtNombre.Text,
                Descripcion = txtDescripcion.Text,
                CostoBase = costo,
                TiempoEstimado = tiempo
            };

            if (daoServicios.Agregar(servicio))
            {
                MessageBox.Show("Servicio agregado correctamente");
                LimpiarCampos();
                CargarServicios();
            }
        }

        private void btnEditar_Click(object sender, EventArgs e)
        {
            if (dgvServicios.CurrentRow == null)
            {
                MessageBox.Show("Seleccione un servicio para editar");
                return;
            }

            if (!CamposValidos()) return;

            if (!decimal.TryParse(txtCosto.Text, out decimal costo))
            {
                MessageBox.Show("El costo debe ser numérico");
                return;
            }

            if (!decimal.TryParse(txtTiempo.Text, out decimal tiempo))
            {
                MessageBox.Show("El tiempo debe ser numérico");
                return;
            }

            clsServicio servicio = new clsServicio
            {
                IdServicio = Convert.ToInt32(dgvServicios.CurrentRow.Cells["id_servicio"].Value), // convertir el valor objeto para que pueda ser id
                Nombre = txtNombre.Text,
                Descripcion = txtDescripcion.Text,
                CostoBase = costo,
                TiempoEstimado = tiempo
            };

            if (daoServicios.Modificar(servicio))
            {
                MessageBox.Show("Servicio modificado correctamente");
                LimpiarCampos();
                CargarServicios();
            }
        }

        private void btnEliminar_Click(object sender, EventArgs e)
        {
            if (dgvServicios.CurrentRow == null)
            {
                MessageBox.Show("Seleccione un servicio para eliminar");
                return;
            }

            DialogResult resultado = MessageBox.Show(
                "¿Desea eliminar este servicio?",
                "Confirmar",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning);

            if (resultado == DialogResult.No) return;

            int id = Convert.ToInt32(dgvServicios.CurrentRow.Cells["id_servicio"].Value);

            if (daoServicios.Eliminar(id))
            {
                MessageBox.Show("Servicio eliminado correctamente");
                LimpiarCampos();
                CargarServicios();
            }
        }

        // ===========================
        // REFACCIONES
        // ===========================

        private void dataGridRefacciones_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;

            DataGridViewRow fila = dataGridRefacciones.Rows[e.RowIndex];

            txtID.Text = fila.Cells["id_refaccion"].Value.ToString();
            txtNombre2.Text = fila.Cells["nombre"].Value.ToString();
            txtMarca.Text = fila.Cells["marca"].Value.ToString();
            txtPrecio.Text = fila.Cells["precio_unitario"].Value.ToString();
            txtSActual.Text = fila.Cells["stock_actual"].Value.ToString();
            txtSMinimo.Text = fila.Cells["stock_minimo"].Value.ToString();
            txtProveedor.Text = fila.Cells["proveedor"].Value.ToString();
        }

        private void btnAgregar2_Click(object sender, EventArgs e)
        {
            if (!decimal.TryParse(txtPrecio.Text, out decimal precio))
            {
                MessageBox.Show("El precio debe ser numérico");
                return;
            }

            if (!int.TryParse(txtSActual.Text, out int stockActual))
            {
                MessageBox.Show("El stock actual debe ser numérico");
                return;
            }

            if (!int.TryParse(txtSMinimo.Text, out int stockMinimo))
            {
                MessageBox.Show("El stock mínimo debe ser numérico");
                return;
            }

            clsRefaccion r = new clsRefaccion
            {
                Nombre = txtNombre2.Text,
                Marca = txtMarca.Text,
                PrecioUnitario = precio,
                StockActual = stockActual,
                StockMinimo = stockMinimo,
                Proveedor = txtProveedor.Text
            };

            if (daoRefacciones.Agregar(r))
            {
                MessageBox.Show("Refacción agregada correctamente");
                LimpiarRefacciones();
                CargarRefacciones();
            }
        }

        private void btnEditar2_Click(object sender, EventArgs e)
        {
            if (dataGridRefacciones.CurrentRow == null)
            {
                MessageBox.Show("Seleccione una refacción");
                return;
            }

            if (!decimal.TryParse(txtPrecio.Text, out decimal precio))
            {
                MessageBox.Show("El precio debe ser numérico");
                return;
            }

            if (!int.TryParse(txtSActual.Text, out int stockActual))
            {
                MessageBox.Show("El stock actual debe ser numérico");
                return;
            }

            if (!int.TryParse(txtSMinimo.Text, out int stockMinimo))
            {
                MessageBox.Show("El stock mínimo debe ser numérico");
                return;
            }

            clsRefaccion r = new clsRefaccion
            {
                IdRefaccion = Convert.ToInt32(dataGridRefacciones.CurrentRow.Cells["id_refaccion"].Value),
                Nombre = txtNombre2.Text,
                Marca = txtMarca.Text,
                PrecioUnitario = precio,
                StockActual = stockActual,
                StockMinimo = stockMinimo,
                Proveedor = txtProveedor.Text
            };

            if (daoRefacciones.Editar(r))
            {
                MessageBox.Show("Refacción actualizada correctamente");
                LimpiarRefacciones();
                CargarRefacciones();
            }
        }

        private void btnEliminar2_Click(object sender, EventArgs e)
        {
            if (dataGridRefacciones.CurrentRow == null)
            {
                MessageBox.Show("Seleccione una refacción");
                return;
            }

            DialogResult resultado = MessageBox.Show(
                "¿Desea eliminar esta refacción?",
                "Confirmar",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning);

            if (resultado == DialogResult.No) return;

            int id = Convert.ToInt32(dataGridRefacciones.CurrentRow.Cells["id_refaccion"].Value);

            if (daoRefacciones.Eliminar(id))
            {
                MessageBox.Show("Refacción eliminada correctamente");
                LimpiarRefacciones();
                CargarRefacciones();
            }
        }

        // =====================================
        // LIMPIAR LAS CAJAS DE AMBAS PARTES
        // =====================================

        private void btnLimpiar_Click(object sender, EventArgs e)
        {
            LimpiarCampos();
        }

        private void btnLimpiar2_Click(object sender, EventArgs e)
        {
            LimpiarRefacciones();
        }

        // Evitar errores con los dataGrid
        private void dgvServicios_DataError(object sender, DataGridViewDataErrorEventArgs e)
        {
            e.Cancel = true;
        }

        private void dataGridRefacciones_DataError(object sender, DataGridViewDataErrorEventArgs e)
        {
            e.Cancel = true;
        }
    }
}