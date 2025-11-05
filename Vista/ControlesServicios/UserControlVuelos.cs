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
    public partial class UserControlVuelos : UserControl
    {
        private VueloNegocio vueloNegocio;
        private VueloEntidad vueloEntidad;

        public UserControlVuelos()
        {
            InitializeComponent();
            vueloNegocio = new VueloNegocio();
        }

        private void UserControlVuelos_Load(object sender, EventArgs e)
        {
            dataGridViewVuelos.AutoGenerateColumns = false;
            numericUpDownPrecio.Minimum = 0;
            numericUpDownPrecio.Maximum = Decimal.MaxValue;
            MostrarVuelos();
        }

        private void MostrarVuelos()
        {
            dataGridViewVuelos.DataSource = null;
            dataGridViewVuelos.DataSource = vueloNegocio.ObtenerTodos();
        }

        private void buttonAgregar_Click(object sender, EventArgs e)
        {
            string aerolinea = textBoxAerolinea.Text.Trim();
            string origen = textBoxOrigen.Text.Trim();
            string destino = textBoxDestino.Text.Trim();
            DateTime fechaSalida = dateTimePickerFechaSalida.Value;
            DateTime fechaEntrada = dateTimePickerFechaEntrada.Value;
            decimal precio = numericUpDownPrecio.Value;

            if (aerolinea.Length == 0)
            {
                MessageBox.Show("Debe proporcionar la aerolinea");
                return;
            }
            if (origen.Length == 0)
            {
                MessageBox.Show("Debe proporcionar el origen");
                return;
            }
            if (destino.Length == 0)
            {
                MessageBox.Show("Debe proporcionar el destino");
                return;
            }
            if (fechaSalida == null)
            {
                MessageBox.Show("Debe proporcinar la fecha de salida");
                return;
            }
            if (fechaEntrada == null)
            {
                MessageBox.Show("Debe proporcinar la fecha de entrada");
                return;
            }
            if (precio == 0)
            {
                MessageBox.Show("Debe proporcionar un precio mayor a 0");
                return;
            }


            VueloEntidad vueloEntidad = new VueloEntidad()
            {
                AeroLinea = aerolinea,
                Destino = destino,
                FechaSalida = fechaSalida,
                FechaEntrada = fechaEntrada,
                Origen = origen,
                Precio = precio
            };


            bool estaVueloAgregado = vueloNegocio.Agregar(vueloEntidad);

            if (estaVueloAgregado)
            {
                MessageBox.Show("vuelo agregado de manera exitosa");
                LimpiarCampos();
                MostrarVuelos();
            }
            else
            {
                MessageBox.Show("ocurrio un problema al insertar");
            }

        }

        private void LimpiarCampos()
        {
            textBoxAerolinea.Text = "";
            textBoxOrigen.Text = "";
            textBoxDestino.Text = "";
            dateTimePickerFechaSalida.Value = DateTime.Now;
            dateTimePickerFechaEntrada.Value = DateTime.Now;
            numericUpDownPrecio.Value = 0;
            vueloEntidad = null;
        }

        private void dataGridViewVuelos_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {

                DataGridViewRow fila = dataGridViewVuelos.Rows[e.RowIndex];
                string name = e.ColumnIndex != -1 ? dataGridViewVuelos.Columns[e.ColumnIndex].Name : "";

                vueloEntidad = fila.DataBoundItem as VueloEntidad;

                if (name == "ColumnEliminar")
                {
                    Eliminar(vueloEntidad);
                }
                else
                {
                    SeleccionarVuelo(vueloEntidad);
                }

            }
        }


        private void Eliminar(VueloEntidad vuelo)
        {
            bool esVueloEliminado = vueloNegocio.Eliminar(vuelo.Id);
            if (esVueloEliminado)
            {
                MessageBox.Show("Vuelo eliminado exitosamente.");
                LimpiarCampos();
                MostrarVuelos();
            }
            else
            {
                MessageBox.Show("Error al eliminar el vuelo. Por favor, inténtelo de nuevo.");
            }
        }
        private void SeleccionarVuelo(VueloEntidad vuelo)
        {
            textBoxAerolinea.Text = vuelo.AeroLinea;
            textBoxOrigen.Text = vuelo.Origen;
            textBoxDestino.Text = vuelo.Destino;
            dateTimePickerFechaSalida.Value = vuelo.FechaSalida;
            dateTimePickerFechaEntrada.Value = vuelo.FechaEntrada;
            numericUpDownPrecio.Value = vuelo.Precio;
        }

        private void buttonEliminar_Click(object sender, EventArgs e)
        {
            if (vueloEntidad == null)
            {
                MessageBox.Show("Debe seleccionar un vuelo antes de eliminar.");
                return;
            }
            int idVuelo = vueloEntidad.Id;
            bool estaEliminado = vueloNegocio.Eliminar(idVuelo);

            if (estaEliminado)
            {
                MessageBox.Show("Vuelo eliminado");
                MostrarVuelos();
                LimpiarCampos();
            }
            else
            {
                MessageBox.Show("Ocurrio un problema al eliminar el vuelo");
            }
        }

        private void buttonActualizar_Click(object sender, EventArgs e)
        {
            if (vueloEntidad == null)
            {
                MessageBox.Show("Selecciona un vuelo");
                return;
            }

            string aerolinea = textBoxAerolinea.Text.Trim();
            string origen = textBoxOrigen.Text.Trim();
            string destino = textBoxDestino.Text.Trim();
            DateTime fechaSalida = dateTimePickerFechaSalida.Value;
            DateTime fechaEntrada = dateTimePickerFechaEntrada.Value;
            decimal precio = numericUpDownPrecio.Value;

            if (aerolinea.Length == 0)
            {
                MessageBox.Show("Debe proporcionar la aerolinea");
                return;
            }
            if (origen.Length == 0)
            {
                MessageBox.Show("Debe proporcionar el origen");
                return;
            }
            if (destino.Length == 0)
            {
                MessageBox.Show("Debe proporcionar el destino");
                return;
            }
            if (fechaSalida == null)
            {
                MessageBox.Show("Debe proporcinar la fecha de salida");
                return;
            }
            if (fechaEntrada == null)
            {
                MessageBox.Show("Debe proporcinar la fecha de entrada");
                return;
            }
            if (precio == 0)
            {
                MessageBox.Show("Debe proporcionar un precio mayor a 0");
                return;
            }

            VueloEntidad vuelo = new VueloEntidad()
            {
                Id = vueloEntidad.Id,
                AeroLinea = aerolinea,
                FechaSalida = fechaSalida,
                FechaEntrada = fechaEntrada,
                Destino = destino,
                Origen = origen,
                Precio = precio
            };

            bool estaEliminado = vueloNegocio.Actualizar(vuelo);

            if (estaEliminado)
            {
                MessageBox.Show("vuelo actualizado");
                MostrarVuelos();
                LimpiarCampos();
            }
            else
            {
                MessageBox.Show("Ocurrio un problema al actualizar el vuelo");
            }
        }

        private void buttonCancelar_Click(object sender, EventArgs e)
        {
            LimpiarCampos();
        }
    }
}
