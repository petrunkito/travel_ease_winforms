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

namespace Vista.ControlReserva
{
    public partial class UserControlReserva : UserControl
    {
        private ClienteNegocio clienteNegocio;
        private PaqueteTuristicoNegocio paqueteTuristicoNegocio;
        private ReservaNegocio reservaNegocio;
        private ClienteEntidad clienteSeleccionado;
        private PaqueteTuristicoEntidad paqueteTuristicoSeleccionado;
        private ReservaEntidad reservaSeleccionada;
        private List<EstadoReservaEntidad> estados;
        private List<PaqueteTuristicoEntidad> paquetes;
        private List<ClienteEntidad> clientes;
        public UserControlReserva()
        {
            InitializeComponent();
            clienteNegocio = new ClienteNegocio();
            paqueteTuristicoNegocio = new PaqueteTuristicoNegocio();
            reservaNegocio = new ReservaNegocio();
            clientes = new List<ClienteEntidad>();
            paquetes = new List<PaqueteTuristicoEntidad>();
        }

        private void UserControlReserva_Load(object sender, EventArgs e)
        {
            dataGridViewClientes.AutoGenerateColumns = false;
            dataGridViewPaquetesTuristicos.AutoGenerateColumns = false;
            dataGridViewReservas.AutoGenerateColumns = false;
            RellenarEstados();
            RellenarClientes();
            RellenarPaquetes();
            RellenarReservas();
            LimpiarCampos();
        }

        private void RellenarEstados()
        {
            estados = reservaNegocio.ObtenerEstadosReserva();
            comboBoxEstadosReserva.DataSource = estados;
            comboBoxEstadosReserva.DisplayMember = "Descripcion";
            comboBoxEstadosReserva.SelectedIndex = -1;
        }

        private void RellenarClientes()
        {
            clientes = clienteNegocio.ObtenerClientes();
            dataGridViewClientes.DataSource = clientes;
            dataGridViewClientes.ClearSelection();
        }

        private void RellenarPaquetes()
        {
            paquetes = paqueteTuristicoNegocio.ObtenerPaquetesTuristicos();
            dataGridViewPaquetesTuristicos.DataSource = paquetes;
            dataGridViewPaquetesTuristicos.ClearSelection();
        }
        private void RellenarReservas()
        {
            List<ReservaEntidad> reservas = reservaNegocio.ObtenerReservas();
            dataGridViewReservas.DataSource = reservas;
            dataGridViewReservas.ClearSelection();
        }

        private void LimpiarCampos()
        {
            labelNombreCliente.Text = "";
            labelCedulaCliente.Text = "";
            labelTituloPaquete.Text = "";
            labelDescripcionPaquete.Text = "";
            labelTotalPrecioPaquete.Text = "";
            clienteSeleccionado = null;
            paqueteTuristicoSeleccionado = null;
            comboBoxEstadosReserva.Enabled = false;
            comboBoxEstadosReserva.SelectedIndex = -1;
            reservaSeleccionada = null;

        }


        private void dataGridViewClientes_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                // Obtén la fila seleccionada
                DataGridViewRow fila = dataGridViewClientes.Rows[e.RowIndex];
                // Por ejemplo, obtener el valor de la primera columna
                clienteSeleccionado = fila.DataBoundItem as ClienteEntidad;

                SeleccionarCliente(clienteSeleccionado);
            }
        }

        private void dataGridViewPaquetesTuristicos_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                // Obtén la fila seleccionada
                DataGridViewRow fila = dataGridViewPaquetesTuristicos.Rows[e.RowIndex];
                // Por ejemplo, obtener el valor de la primera columna
                paqueteTuristicoSeleccionado = fila.DataBoundItem as PaqueteTuristicoEntidad;

                SeleccionarPaqueteTuristico(paqueteTuristicoSeleccionado);
            }
        }

        private void SeleccionarPaqueteTuristico(PaqueteTuristicoEntidad paquete)
        {
            labelTituloPaquete.Text = paquete.Nombre;
            labelDescripcionPaquete.Text = paquete.Descripcion;
            labelTotalPrecioPaquete.Text = paquete.Total.HasValue ? paquete.Total.ToString() : "No disponible";
        }

        private void SeleccionarCliente(ClienteEntidad cliente)
        {
            labelNombreCliente.Text = cliente.Nombre;
            labelCedulaCliente.Text = cliente.Cedula;
            clienteSeleccionado = cliente;
        }

        private void buttonCancelar_Click(object sender, EventArgs e)
        {
            LimpiarCampos();
        }

        private void buttonAgregar_Click(object sender, EventArgs e)
        {
            if (!ValidarCampos()) return;

            ReservaEntidad reserva = new ReservaEntidad()
            {
                IdCliente = clienteSeleccionado.Id,
                IdPaqueteTuristico = paqueteTuristicoSeleccionado.Id
            };

            bool esReservaCreada = reservaNegocio.CrearReserva(reserva);

            if(esReservaCreada)
            {
                MessageBox.Show("Reserva creada exitosamente.");
                LimpiarCampos();
                RellenarReservas();
            }
            else
            {
                MessageBox.Show("Error al crear la reserva.");
            }

        }

        private bool ValidarCampos()
        {
            if (clienteSeleccionado == null)
            {
                MessageBox.Show("Debe seleccionar un cliente.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            if (paqueteTuristicoSeleccionado == null)
            {
                MessageBox.Show("Debe seleccionar un paquete turístico.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            return true;
        }

        private void dataGridViewReservas_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {

                DataGridViewRow fila = dataGridViewReservas.Rows[e.RowIndex];

                reservaSeleccionada = fila.DataBoundItem as ReservaEntidad;

                clienteSeleccionado = clientes.FirstOrDefault(c=>c.Id == reservaSeleccionada.IdCliente);
                if (clienteSeleccionado == null)
                {
                    MessageBox.Show("Cliente no encontrado para la reserva seleccionada.");
                    return;
                }

                paqueteTuristicoSeleccionado = paquetes.FirstOrDefault(p => p.Id == reservaSeleccionada.IdPaqueteTuristico);
                if(paqueteTuristicoSeleccionado == null)
                {
                    MessageBox.Show("Paquete turístico no encontrado para la reserva seleccionada.");
                    return;
                }
                int idEstadoReserva = reservaSeleccionada.IdEstadoReserva;
                int indexEstado = estados.FindIndex(estado => estado.Id == idEstadoReserva);

                comboBoxEstadosReserva.Enabled = true;
                comboBoxEstadosReserva.SelectedIndex = indexEstado;
                SeleccionarCliente(clienteSeleccionado);
                SeleccionarPaqueteTuristico(paqueteTuristicoSeleccionado);
            }
        }

        private void buttonActualizar_Click(object sender, EventArgs e)
        {
            if (!ValidarCampos()) return;

            if(reservaSeleccionada == null)
            {
                MessageBox.Show("Debe seleccionar una reserva para actualizar.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            ReservaEntidad reserva = new ReservaEntidad()
            {
                Id = reservaSeleccionada.Id,
                IdCliente = clienteSeleccionado.Id,
                IdPaqueteTuristico = paqueteTuristicoSeleccionado.Id,
                IdEstadoReserva = ((EstadoReservaEntidad)comboBoxEstadosReserva.SelectedItem).Id,
            };

            bool esReservaActualizada = reservaNegocio.ActualizarReserva(reserva);
            if (esReservaActualizada)
            {
                MessageBox.Show("Reserva actualizada exitosamente.");
                LimpiarCampos();
                RellenarReservas();
            }
            else
            {
                MessageBox.Show("Error al actualizar la reserva.");
            }

        }

        //pensar como vamos a actualizar
        //ya sea solo el estado o todo de hecho, bueno quien sabe, y falta eliminar
    }
}
