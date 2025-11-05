using Entidad;
using Negocio;
using System;
using System.Windows.Forms;

namespace Vista.ControlesServicios
{
    public partial class UserControlHoteles : UserControl
    {
        private HotelNegocio hotelNegocio;
        private HotelEntidad hotelEntidad;
        public UserControlHoteles()
        {
            InitializeComponent();
        }

        private void UserControlHoteles_Load(object sender, EventArgs e)
        {
            dataGridViewHotel.AutoGenerateColumns = false;
            hotelNegocio = new HotelNegocio();
            numericUpDownPrecio.Maximum = decimal.MaxValue;
            MostrarHoteles();
        }
        private void MostrarHoteles()
        {
            dataGridViewHotel.DataSource = null;
            dataGridViewHotel.DataSource = hotelNegocio.ObtenerTodos(); 
        }

        private void dataGridViewHotel_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {

                DataGridViewRow fila = dataGridViewHotel.Rows[e.RowIndex];
                string name = e.ColumnIndex != -1 ? dataGridViewHotel.Columns[e.ColumnIndex].Name : "";

                hotelEntidad = fila.DataBoundItem as HotelEntidad;

                if (name == "ColumnEliminar")
                {
                    Eliminar(hotelEntidad);
                }
                else
                {
                    SeleccionarHotel(hotelEntidad);
                }
            }
        }

        private void Eliminar(HotelEntidad hotel)
        {
            bool esHotelEliminado = hotelNegocio.Eliminar(hotel.Id);
            if (esHotelEliminado)
            {
                MessageBox.Show("Hotel eliminado exitosamente.");
                LimpiarCampos();
                MostrarHoteles();
            }
            else
            {
                MessageBox.Show("Error al eliminar el hotel. Por favor, inténtelo de nuevo.");
            }
        }

        private void SeleccionarHotel(HotelEntidad hotel)
        {
            textBoxCiudad.Text = hotel.Ciudad;
            textBoxNombre.Text = hotel.Nombre;
            numericUpDownEstrellas.Value = hotel.Estrellas;
            numericUpDownPrecio.Value = hotel.Precio;
            hotelEntidad = hotel;
        }

        //private void buttonEliminar_Click(object sender, EventArgs e)
        //{

        //    if (hotelEntidad == null)
        //    {
        //        MessageBox.Show("Debe seleccionar un hotel para eliminar.");
        //        return;
        //    }

        //    bool estaEliminado = hotelNegocio.Eliminar(hotelEntidad.Id);
        //    if (estaEliminado)
        //    {
        //        MessageBox.Show("Hotel eliminado");
        //        MostrarHoteles();
        //        LimpiarCampos();
        //    }
        //    else
        //    {
        //        MessageBox.Show("Ocurrio un problema al eliminar el hotel");
        //    }
        //}

        private void LimpiarCampos()
        {
            textBoxNombre.Text = "";
            textBoxCiudad.Text = "";
            numericUpDownPrecio.Value = 0;
            numericUpDownEstrellas.Value = 0;
            hotelEntidad = null;
        }

        private void buttonActualizar_Click(object sender, EventArgs e)
        {
            if (hotelEntidad == null)
            {
                MessageBox.Show("Debe seleccionar un hotel para actualizar.");
                return;
            }

            string nombre = textBoxNombre.Text.Trim();
            string ciudad = textBoxCiudad.Text.Trim();
            decimal precio = numericUpDownPrecio.Value;
            int estrellas = (int)numericUpDownEstrellas.Value;

            if (nombre.Length == 0)
            {
                MessageBox.Show("Debe proporcionar el nombre");
                return;
            }
            if (ciudad.Length == 0)
            {
                MessageBox.Show("Debe proporcionar la ciudad");
                return;
            }
            if (precio == 0)
            {
                MessageBox.Show("Debe proporcionar un precio mayor a 0");
                return;
            }
            if (nombre.Length == 0)
            {
                MessageBox.Show("Debe tener almenos una estrella");
                return;
            }

            HotelEntidad hotel = new HotelEntidad()
            {
                Id = hotelEntidad.Id,
                Ciudad = ciudad,
                Estrellas = estrellas,
                Nombre = nombre,
                Precio = precio
            };

            bool estaEliminado = hotelNegocio.Actualizar(hotel);

            if (estaEliminado)
            {
                MessageBox.Show("Hotel actualizado");
                MostrarHoteles();
                LimpiarCampos();
            }
            else
            {
                MessageBox.Show("Ocurrio un problema al actualizar el hotel");
            }
        }

        private void buttonCancelar_Click(object sender, EventArgs e)
        {
            LimpiarCampos();
        }

        private void buttonAgregar_Click(object sender, EventArgs e)
        {
            string nombre = textBoxNombre.Text.Trim();
            string ciudad = textBoxCiudad.Text.Trim();
            decimal precio = numericUpDownPrecio.Value;
            int estrellas = (int)numericUpDownEstrellas.Value;

            if (nombre.Length == 0)
            {
                MessageBox.Show("Debe proporcionar el nombre");
                return;
            }
            if (ciudad.Length == 0)
            {
                MessageBox.Show("Debe proporcionar la ciudad");
                return;
            }
            if (precio == 0)
            {
                MessageBox.Show("Debe proporcionar un precio mayor a 0");
                return;
            }
            if (nombre.Length == 0)
            {
                MessageBox.Show("Debe tener almenos una estrella");
                return;
            }

            HotelEntidad hotelEntidad = new HotelEntidad()
            {
                Nombre = nombre,
                Ciudad = ciudad,
                Precio = precio,
                Estrellas = estrellas
            };


            bool estaHotelAgregado = hotelNegocio.Agregar(hotelEntidad);

            if (estaHotelAgregado)
            {
                MessageBox.Show("hotel agregado de manera exitosa");
                LimpiarCampos();
                MostrarHoteles();
            }
            else
            {
                MessageBox.Show("ocurrio un problema al insertar");
            }
        }

       
    }
}
