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

namespace Vista.ControlesPaqueteTuristico
{
    public partial class UserControlPaqueteTuristico : UserControl
    {
        private PaqueteTuristicoNegocio paqueteTuristicoNegocio;
        private HotelNegocio hotelNegocio;
        private TransporteNegocio transporteNegocio;
        private VueloNegocio vueloNegocio;
        private PaqueteTuristicoEntidad paqueteTuristicoSeleccionado;
        private List<ServiciosIncluyePaqueteEntidad> serviciosPaqueteSeleccionado;
        private List<ServiciosIncluyePaqueteEntidad> nuevosServiciosPaquete;
        public UserControlPaqueteTuristico()
        {
            InitializeComponent();
            paqueteTuristicoNegocio = new PaqueteTuristicoNegocio();
            hotelNegocio = new HotelNegocio();
            transporteNegocio = new TransporteNegocio();
            vueloNegocio = new VueloNegocio();
            nuevosServiciosPaquete = new List<ServiciosIncluyePaqueteEntidad>();
            serviciosPaqueteSeleccionado = new List<ServiciosIncluyePaqueteEntidad>();
        }

        private void UserControlPaqueteTuristico_Load(object sender, EventArgs e)
        {
            dataGridViewPaquetesTuristicos.AutoGenerateColumns = false;
            dataGridViewServiciosIncluye.AutoGenerateColumns = false;
            dataGridViewServicioVuelo.AutoGenerateColumns = false;
            dataGridViewServicioHotel.AutoGenerateColumns = false;
            dataGridViewServicioTransporte.AutoGenerateColumns = false;
            RellenarPaquetesTuristicos();
            RellenarServicioVuelo();
            RellenarServicioHotel();
            RellenarServicioTransporte();
        }

        private void RellenarPaquetesTuristicos()
        {
            List<PaqueteTuristicoEntidad> paquetes = paqueteTuristicoNegocio.ObtenerPaquetesTuristicos();
            dataGridViewPaquetesTuristicos.DataSource = paquetes;
            dataGridViewPaquetesTuristicos.ClearSelection();
        }
        private void RellenarServicioVuelo()
        {
            dataGridViewServicioVuelo.DataSource = null;
            dataGridViewServicioVuelo.DataSource = vueloNegocio.ObtenerTodos();
        }

        private void RellenarServicioHotel()
        {
            dataGridViewServicioHotel.DataSource = null;
            dataGridViewServicioHotel.DataSource = hotelNegocio.ObtenerTodos();
        }
        private void RellenarServicioTransporte()
        {
            dataGridViewServicioTransporte.DataSource = null;
            dataGridViewServicioTransporte.DataSource = transporteNegocio.ObtenerTodos();
        }

        private void dataGridViewPaquetesTuristicos_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                // Obtén la fila seleccionada
                DataGridViewRow fila = dataGridViewPaquetesTuristicos.Rows[e.RowIndex];
                string name = e.ColumnIndex != -1 ? dataGridViewPaquetesTuristicos.Columns[e.ColumnIndex].Name : "";
                // Por ejemplo, obtener el valor de la primera columna
                paqueteTuristicoSeleccionado = fila.DataBoundItem as PaqueteTuristicoEntidad;

                if (name == "ColumnDesactivar")
                {
                    DesactivarPaqueteTuristico();
                }
                else
                {
                    SeleccionarPaqueteTuristico(paqueteTuristicoSeleccionado);
                }

            }
        }

        private void DesactivarPaqueteTuristico()
        {
            bool esPaqueteEliminado = paqueteTuristicoNegocio.Eliminar(paqueteTuristicoSeleccionado.Id);
            if (esPaqueteEliminado)
            {
                MessageBox.Show("Paquete turístico eliminado exitosamente.");
                LimpiarCampos();
                RellenarPaquetesTuristicos();
            }
            else
            {
                MessageBox.Show("Error al eliminar el paquete turístico. Por favor, inténtelo de nuevo.");
            }
        }

        private void SeleccionarPaqueteTuristico(PaqueteTuristicoEntidad paquete)
        {

            
            textBoxTitulo.Text = paquete.Nombre;
            textBoxDescripcion.Text = paquete.Descripcion;
            labelTotalPaquete.Text = paquete.Total?.ToString() ?? "0.00";
            MostrarServiciosPaqueteTuristico(paquete.Id);
            nuevosServiciosPaquete = serviciosPaqueteSeleccionado;

        }

        private void MostrarServiciosPaqueteTuristico(int idPaqueteTuristico)
        {
            dataGridViewServiciosIncluye.DataSource = null;
            serviciosPaqueteSeleccionado = paqueteTuristicoNegocio.ObtenerServiciosPorPaquete(idPaqueteTuristico);
            dataGridViewServiciosIncluye.DataSource = serviciosPaqueteSeleccionado;
        }


        private void buttonCancelar_Click(object sender, EventArgs e)
        {
            LimpiarCampos();
        }

        private void LimpiarCampos()
        {
            textBoxTitulo.Clear();
            textBoxDescripcion.Clear();
            dataGridViewServiciosIncluye.DataSource = null;
            paqueteTuristicoSeleccionado = null;
            serviciosPaqueteSeleccionado.Clear();
            nuevosServiciosPaquete.Clear();
            labelTotalPaquete.Text = "0.00";
        }

        private void buttonAgregar_Click(object sender, EventArgs e)
        {
            if (!ValidarCampos()) return;

            string titulo = textBoxTitulo.Text;
            string descripcion = textBoxDescripcion.Text;
            List<ServiciosPaquete> serviciosPaquete =
                nuevosServiciosPaquete.Select(s => new ServiciosPaquete
                {
                    IdServicio = s.IdServicio,
                    Cantidad = s.Cantidad,
                    TipoServicio = s.TipoServicio
                })
                .GroupBy(x => new { x.IdServicio, x.TipoServicio })
                .Select(g => new ServiciosPaquete
                {
                    IdServicio = g.Key.IdServicio,
                    Cantidad = g.Sum(x => x.Cantidad),
                    TipoServicio = g.Key.TipoServicio
                }).ToList();


            DetallePaqueteTuristicoEntidad detallePaqueteTuristico = new DetallePaqueteTuristicoEntidad
            {

                Titulo = titulo,
                Descripcion = descripcion,
                ServiciosPaquete = serviciosPaquete
            };




            bool esPaqueteCreado = paqueteTuristicoNegocio.CrearPaqueteTuristico(detallePaqueteTuristico);
            if (esPaqueteCreado)
            {
                MessageBox.Show("Paquete turístico creado exitosamente.");
                LimpiarCampos();
                RellenarPaquetesTuristicos();
            }
            else
            {
                MessageBox.Show("Error al crear el paquete turístico. Por favor, inténtelo de nuevo.");
            }
        }

        private bool ValidarCampos()
        {
            string titulo = textBoxTitulo.Text.Trim();
            if (string.IsNullOrEmpty(titulo))
            {
                MessageBox.Show("El título del paquete turístico es obligatorio.");
                return false;
            }

            string descripcion = textBoxDescripcion.Text.Trim();
            if (string.IsNullOrEmpty(descripcion))
            {
                MessageBox.Show("La descripción del paquete turístico es obligatoria.");
                return false;
            }

            if (nuevosServiciosPaquete.Count == 0)
            {
                MessageBox.Show("Debe agregar al menos un servicio al paquete turístico.");
                return false;
            }


            return true;
        }
        private void ActualizarServiciosInluidos()
        {
            dataGridViewServiciosIncluye.DataSource = null;
            dataGridViewServiciosIncluye.DataSource = nuevosServiciosPaquete;
        }
        private void dataGridViewServicioVuelo_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                // Obtén la fila seleccionada
                string tipoServicio = "Vuelo";
                DataGridViewRow fila = dataGridViewServicioVuelo.Rows[e.RowIndex];
                string name = e.ColumnIndex != -1 ? dataGridViewServicioVuelo.Columns[e.ColumnIndex].Name : "";
                // Por ejemplo, obtener el valor de la primera columna
                if (name != "ColumnAgregarVuelo") return;


                bool esNumeroValido = int.TryParse(fila.Cells["ColumnCantidadVuelo"].Value?.ToString(), out int cantidad);
                if (!esNumeroValido || cantidad < 1)
                {
                    MessageBox.Show("La cantidad debe ser un número entero positivo.");
                    return;
                }
                VueloEntidad vuelo = fila.DataBoundItem as VueloEntidad;

                nuevosServiciosPaquete.Add(new ServiciosIncluyePaqueteEntidad()
                {
                    //IdPaqueteTuristico = paqueteTuristicoSeleccionado.Id,
                    IdServicio = vuelo.Id,
                    Detalle = vuelo.Destino,
                    Precio = vuelo.Precio,
                    Cantidad = cantidad,
                    Total = vuelo.Precio * cantidad,
                    TipoServicio = tipoServicio,
                    EsNuevo = true
                });

                ActualizarServiciosInluidos();
            }
        }

        private void dataGridViewServicioHotel_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                // Obtén la fila seleccionada
                string tipoServicio = "Hotel";
                DataGridViewRow fila = dataGridViewServicioHotel.Rows[e.RowIndex];
                string name = e.ColumnIndex != -1 ? dataGridViewServicioHotel.Columns[e.ColumnIndex].Name : "";
                // Por ejemplo, obtener el valor de la primera columna
                if (name != "ColumnAgregarHotel") return;


                bool esNumeroValido = int.TryParse(fila.Cells["ColumnCantidadHotel"].Value?.ToString(), out int cantidad);
                if (!esNumeroValido || cantidad < 1)
                {
                    MessageBox.Show("La cantidad debe ser un número entero positivo.");
                    return;
                }
                HotelEntidad hotel = fila.DataBoundItem as HotelEntidad;

                nuevosServiciosPaquete.Add(new ServiciosIncluyePaqueteEntidad()
                {
                    IdServicio = hotel.Id,
                    Detalle = hotel.Nombre,
                    Precio = hotel.Precio,
                    Cantidad = cantidad,
                    Total = hotel.Precio * cantidad,
                    TipoServicio = tipoServicio,
                    EsNuevo = true
                });

                ActualizarServiciosInluidos();
            }
        }

        private void dataGridViewServicioTransporte_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                // Obtén la fila seleccionada
                string tipoServicio = "Transporte";
                DataGridViewRow fila = dataGridViewServicioTransporte.Rows[e.RowIndex];
                string name = e.ColumnIndex != -1 ? dataGridViewServicioTransporte.Columns[e.ColumnIndex].Name : "";
                // Por ejemplo, obtener el valor de la primera columna
                if (name != "ColumnAgregarTransporte") return;


                bool esNumeroValido = int.TryParse(fila.Cells["ColumnCantidadTransporte"].Value?.ToString(), out int cantidad);
                if (!esNumeroValido || cantidad < 1)
                {
                    MessageBox.Show("La cantidad debe ser un número entero positivo.");
                    return;
                }
                DetalleTransporte transporte = fila.DataBoundItem as DetalleTransporte;

                nuevosServiciosPaquete.Add(new ServiciosIncluyePaqueteEntidad()
                {
                    IdServicio = transporte.Id,
                    Detalle = transporte.Destino,
                    Precio = transporte.Precio,
                    Cantidad = cantidad,
                    Total = transporte.Precio * cantidad,
                    TipoServicio = tipoServicio,
                    EsNuevo = true
                });

                ActualizarServiciosInluidos();
            }
        }

        private void dataGridViewServiciosIncluye_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                // Obtén la fila seleccionada
                DataGridViewRow fila = dataGridViewServiciosIncluye.Rows[e.RowIndex];
                string name = e.ColumnIndex != -1 ? dataGridViewServiciosIncluye.Columns[e.ColumnIndex].Name : "";
                // Por ejemplo, obtener el valor de la primera columna
                if (name != "ColumnQuitarServicio") return;




                //dataGridViewServiciosIncluye.DataSource = null;
                ServiciosIncluyePaqueteEntidad servicio = fila.DataBoundItem as ServiciosIncluyePaqueteEntidad;

                nuevosServiciosPaquete.Remove(servicio);
                ActualizarServiciosInluidos();
            }
        }

        private void buttonActualizar_Click(object sender, EventArgs e)
        {
            if(!ValidarCampos()) return;

            if(paqueteTuristicoSeleccionado == null)
            {
                MessageBox.Show("Debe seleccionar un paquete turístico para actualizar.");
                return;
            }

            string titulo = textBoxTitulo.Text;
            string descripcion = textBoxDescripcion.Text;

            DetallePaqueteTuristicoEntidad detallePaquete = new DetallePaqueteTuristicoEntidad
            {
                Id = paqueteTuristicoSeleccionado.Id,
                Titulo = titulo,
                Descripcion = descripcion,
            };

            bool esPaqueteActualizado = paqueteTuristicoNegocio.Actualizar(detallePaquete);

            if (esPaqueteActualizado)
            {
                MessageBox.Show("Paquete turistico actualizado correctamente.");
                LimpiarCampos();
                RellenarPaquetesTuristicos();
            }
            else
            {
                MessageBox.Show("Error al actualizar el paquete turistico.");
            }

        }
    }
}
