using Entidad;
using Negocio;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Vista.ControlesServicios
{
    public partial class UserControlTransportes : UserControl
    {
        private TransporteNegocio transporteNegocio;
        private DetalleTransporte transporte;
        List<TipoTransporteEntidad> tiposTransportes;
        public UserControlTransportes()
        {
            InitializeComponent();
            transporteNegocio = new TransporteNegocio();
            
        }

        private void UserControlTransportes_Load(object sender, EventArgs e)
        {
            dataGridViewTransportes.AutoGenerateColumns = false;
            MostrarTransportes();
            MostrarTipoTransportes();
            numericUpDownPrecio.Minimum = 0;
            numericUpDownPrecio.Maximum = Decimal.MaxValue;
            dataGridViewTransportes.AutoGenerateColumns = false;
        }

        private void MostrarTipoTransportes()
        {
            tiposTransportes = transporteNegocio.ObtenerTiposTransporte();
            if (tiposTransportes.Count > 0)
            {
                comboBoxTipoTransporte.DataSource = tiposTransportes;
                comboBoxTipoTransporte.DisplayMember = "Nombre";
                comboBoxTipoTransporte.SelectedIndex = -1; // No seleccionar ningún elemento por defecto
            }
            else
            {
                MessageBox.Show("No se encontraron tipos de transporte disponibles.");
            }
        }

        private void MostrarTransportes()
        {
            dataGridViewTransportes.DataSource = null;
            dataGridViewTransportes.DataSource = transporteNegocio.ObtenerTodos();
        }

        private void buttonAgregar_Click(object sender, EventArgs e)
        {

            string origen = txtOrigen.Text.Trim();
            string destino = txtDestino.Text.Trim();
            decimal precio = (int)numericUpDownPrecio.Value;
            TipoTransporteEntidad tipoTransporteEntidad = (TipoTransporteEntidad)comboBoxTipoTransporte.SelectedItem;

            if(tipoTransporteEntidad == null)
            {
                MessageBox.Show("Debe seleccionar un tipo de transporte.");
                return;
            }
            if (origen.Length == 0)
            {
                MessageBox.Show("Debe proporcionar el lugar de origen.");
                return;
            }
            if (destino.Length == 0)
            {
                MessageBox.Show("Debe proporcionar el lugar de destino.");
                return;
            }
            if (precio == 0)
            {
                MessageBox.Show("Debe ingresar un precio mayor a 0.");
                return;
            }

            TransporteEntidad transporteEntidad = new TransporteEntidad()
            {
                IdTipoTransporte = tipoTransporteEntidad.Id,
                Origen = origen,
                Destino = destino,
                Precio = precio,
            };


            bool TransporteAgregado = transporteNegocio.Agregar(transporteEntidad);

            if (TransporteAgregado)
            {
                MessageBox.Show("Transporte agregado de manera exitosa");
                MostrarTransportes();
                LimpiarCampos();
            }
            else
            {
                MessageBox.Show("Ocurrió un problema al insertar");
            }
        }

        private void LimpiarCampos()
        {
            comboBoxTipoTransporte.SelectedIndex = -1; // Limpiar la selección del comboBox
            txtOrigen.Text = "";
            txtDestino.Text = "";
            numericUpDownPrecio.Value = 0;
            transporte = null;
        }

        

        private void dataGridViewTransportes_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {

                DataGridViewRow fila = dataGridViewTransportes.Rows[e.RowIndex];
                string name = e.ColumnIndex != -1 ? dataGridViewTransportes.Columns[e.ColumnIndex].Name : "";

                transporte = fila.DataBoundItem as DetalleTransporte;

                if (name == "ColumnEliminar")
                {
                    Eliminar(transporte);
                }
                else
                {
                    SeleccionarTransporte(transporte);
                }
            }
        }

        private void Eliminar(DetalleTransporte transporte)
        {
            bool esTransporteEliminado = transporteNegocio.Eliminar(transporte.Id);
            if (esTransporteEliminado)
            {
                MessageBox.Show("Transporte eliminado exitosamente.");
                LimpiarCampos();
                MostrarTransportes();
            }
            else
            {
                MessageBox.Show("Error al eliminar el transporte. Por favor, inténtelo de nuevo.");
            }
        }
        private void SeleccionarTransporte(DetalleTransporte transporte)
        {
            //en transporte quedamos en obtener el tipo de transporte
            int index = comboBoxTipoTransporte.FindString(transporte.Nombre);
            if(index == -1)
            {
                MessageBox.Show("El tipo de transporte seleccionado no es válido.");
                return;
            }
            comboBoxTipoTransporte.SelectedIndex = index;
            txtOrigen.Text = transporte.Origen;
            txtDestino.Text = transporte.Destino;
            numericUpDownPrecio.Value = transporte.Precio;
            //

        }

        private void buttonCancelar_Click(object sender, EventArgs e)
        {
            LimpiarCampos();
        }

        private void buttonActualizar_Click(object sender, EventArgs e)
        {

            string origen = txtOrigen.Text.Trim();
            string destino = txtDestino.Text.Trim();
            decimal precio = (int)numericUpDownPrecio.Value;
            TipoTransporteEntidad tipoTransporteEntidad = (TipoTransporteEntidad)comboBoxTipoTransporte.SelectedItem;


            if (tipoTransporteEntidad == null)
            {
                MessageBox.Show("Debe proporcionar el tipo de transporte");
                return;
            }
            if (origen.Length == 0)
            {
                MessageBox.Show("Debe proporcionar el lugar de origen.");
                return;
            }
            if (destino.Length == 0)
            {
                MessageBox.Show("Debe proporcionar el lugar de destino.");
                return;
            }
            if (precio == 0)
            {
                MessageBox.Show("Debe ingresar un precio mayor a 0.");
                return;
            }

            TransporteEntidad transporteEntidad = new TransporteEntidad()
            {
                Id = transporte.Id, 
                IdTipoTransporte = tipoTransporteEntidad.Id,
                Origen = origen,
                Destino = destino,
                Precio = precio
            };

            bool estaEliminado = transporteNegocio.Actualizar(transporteEntidad);

            if (estaEliminado)
            {
                MessageBox.Show("Tipo de transporte actualizado.");
                MostrarTransportes();
                LimpiarCampos();
            }
            else
            {
                MessageBox.Show("Ocurrió un problema al actualizar el tipo de transporte.");
            }
        }
    }
}
