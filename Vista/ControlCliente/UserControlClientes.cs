using Datos;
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

namespace Vista.ControlCliente
{
    public partial class UserControlClientes : UserControl
    {
        private ClienteNegocio clienteNegocio;
        private List<MunicipioEntidad> municipios;
        private List<DepartamentoEntidad> departamentos;
        private ClienteEntidad clienteSeleccionado;
        private TelefonoEntidad telefonoSeleccionado;

        public UserControlClientes()
        {
            InitializeComponent();
            clienteNegocio = new ClienteNegocio();
        }

        private void UserControlClientes_Load(object sender, EventArgs e)
        {

            dataGridViewClientes.AutoGenerateColumns = false;
            dataGridViewTelefonos.AutoGenerateColumns = false;
            municipios = clienteNegocio.ObtenerMunicipios();
            RellenarDepartamento();
            RellenarClientes();


        }

        private void RellenarDepartamento()
        {
            departamentos = clienteNegocio.ObtenerDepartamentos();
            comboBoxDepartamentos.DataSource = departamentos;
            comboBoxDepartamentos.DisplayMember = "Nombre";
            comboBoxDepartamentos.SelectedIndex = -1;
        }

        private void RellenarMunicipios(int idDepartamento)
        {
            List<MunicipioEntidad> municipiosFiltrados = municipios.Where(m => m.IdDepartamento == idDepartamento).ToList();
            comboBoxMunicipios.DataSource = municipiosFiltrados;
            comboBoxMunicipios.DisplayMember = "Nombre";
            comboBoxMunicipios.SelectedIndex = -1;
        }

        private void RellenarClientes()
        {
            List<ClienteEntidad> clientes = clienteNegocio.ObtenerClientes();
            dataGridViewClientes.DataSource = clientes;
            dataGridViewClientes.ClearSelection();
        }

        private void RellenarTelefonos(int idCliente)
        {
            List<TelefonoEntidad> telefonos = clienteNegocio.ObtenerTelefonosPorCliente(idCliente);
            dataGridViewTelefonos.DataSource = telefonos;
            dataGridViewTelefonos.ClearSelection();
        }
        private void comboBoxDepartamentos_SelectionChangeCommitted(object sender, EventArgs e)
        {
            DepartamentoEntidad departamentoSeleccionado = (DepartamentoEntidad)comboBoxDepartamentos.SelectedItem;
            RellenarMunicipios(departamentoSeleccionado.Id);
        }

        private void buttonAgregarCliente_Click(object sender, EventArgs e)
        {
            bool tieneTodosCamposValidos = ValidarCampos();
            if (!tieneTodosCamposValidos) return;

            DepartamentoEntidad departamentoSeleccionado = (DepartamentoEntidad)comboBoxDepartamentos.SelectedItem;
            MunicipioEntidad municipioSeleccionado = (MunicipioEntidad)comboBoxMunicipios.SelectedItem;
            bool estaClienteCreado = clienteNegocio.Agregar(new ClienteEntidad()
            {
                IdMunicipio = municipioSeleccionado.Id,
                IdEmpleado = DetalleInicioSesion.detalleInicioSesion.Id, // Asignar un empleado por defecto o modificar según sea necesario
                Nombre = textBoxNombre.Text,
                Cedula = textBoxCedula.Text,
                Direccion = textBoxDireccion.Text
            });

            if (estaClienteCreado)
            {
                MessageBox.Show("Cliente agregado correctamente.");
                LimpiarCampos();
                RellenarClientes();
            }
            else
            {
                MessageBox.Show("Error al agregar el cliente.");
            }
        }
        private bool ValidarCampos()
        {
            DepartamentoEntidad departamentoSeleccionado = (DepartamentoEntidad)comboBoxDepartamentos.SelectedItem;
            if (departamentoSeleccionado == null)
            {
                MessageBox.Show("Debe seleccionar un departamento.");
                return false;
            }

            MunicipioEntidad municipioSeleccionado = (MunicipioEntidad)comboBoxMunicipios.SelectedItem;
            if (municipioSeleccionado == null)
            {
                MessageBox.Show("Debe seleccionar un municipio.");
                return false;
            }
            if (string.IsNullOrWhiteSpace(textBoxNombre.Text))
            {
                MessageBox.Show("Debe proporcionar el nombre del cliente.");
                return false;
            }

            if (string.IsNullOrWhiteSpace(textBoxCedula.Text))
            {
                MessageBox.Show("Debe proporcionar la decula del cliente.");
                return false;
            }
            if (string.IsNullOrWhiteSpace(textBoxDireccion.Text))
            {
                MessageBox.Show("Debe proporcionar la dirección del cliente.");
                return false;
            }
            return true;

        }
        private void LimpiarCampos()
        {
            textBoxNombre.Clear();
            textBoxCedula.Clear();
            textBoxDireccion.Clear();
            comboBoxDepartamentos.SelectedIndex = -1;
            comboBoxMunicipios.SelectedIndex = -1;
            dataGridViewTelefonos.DataSource = null;
            clienteSeleccionado = null;
            textBoxTelefono.Clear();
        }

        private void buttonActualizarCliente_Click(object sender, EventArgs e)
        {

            if (clienteSeleccionado == null)
            {
                MessageBox.Show("Debe seleccionar un cliente para actualizar.");
                return;
            }

            bool tieneTodosCamposValidos = ValidarCampos();
            if (!tieneTodosCamposValidos) return;

            ClienteEntidad cliente = new ClienteEntidad()
            {
                Id = clienteSeleccionado.Id,
                Nombre = textBoxNombre.Text,
                Cedula = textBoxCedula.Text,
                Direccion = textBoxDireccion.Text,
                IdMunicipio = ((MunicipioEntidad)comboBoxMunicipios.SelectedItem).Id,
                IdEmpleado = DetalleInicioSesion.detalleInicioSesion.Id
            };
            bool esClienteActualizado = clienteNegocio.Actualizar(cliente);

            if (esClienteActualizado)
            {
                MessageBox.Show("Cliente actualizado correctamente.");
                LimpiarCampos();
                RellenarClientes();
            }
            else
            {
                MessageBox.Show("Error al actualizar el cliente.");
            }

        }

        private void dataGridViewClientes_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                // Obtén la fila seleccionada
                DataGridViewRow fila = dataGridViewClientes.Rows[e.RowIndex];
                string name = e.ColumnIndex != -1 ? dataGridViewClientes.Columns[e.ColumnIndex].Name : "";
                // Por ejemplo, obtener el valor de la primera columna
                clienteSeleccionado = fila.DataBoundItem as ClienteEntidad;

                if (name == "ColumnEliminar")
                {
                    EliminarCliente();
                }
                else
                {
                    SeleccionarCliente(clienteSeleccionado);
                }

            }
        }

        private void EliminarCliente()
        {
            if (clienteSeleccionado == null)
            {
                MessageBox.Show("Debe seleccionar un cliente para eliminar.");
                return;
            }

            bool esClienteEliminado = clienteNegocio.Eliminar(clienteSeleccionado.Id);
            if (esClienteEliminado)
            {
                MessageBox.Show("Cliente eliminado correctamente.");
                LimpiarCampos();
                RellenarClientes();
            }
            else
            {
                MessageBox.Show("Error al eliminar el cliente.");
            }

        }


        private void SeleccionarCliente(ClienteEntidad cliente)
        {

            int idMunicipio = cliente.IdMunicipio;

            MunicipioEntidad municipio = municipios.FirstOrDefault(m => m.Id == idMunicipio);
            DepartamentoEntidad departamento = departamentos.FirstOrDefault(d => d.Id == municipio.IdDepartamento);

            int indiceDepartamento = departamentos.FindIndex(d => d.Id == departamento.Id);
            int indiceMunicipio = municipios.Where(m => m.IdDepartamento == departamento.Id).ToList().FindIndex(m => m.Id == idMunicipio);

            comboBoxDepartamentos.SelectedIndex = indiceDepartamento;
            RellenarMunicipios(departamento.Id);
            comboBoxMunicipios.SelectedIndex = indiceMunicipio;

            textBoxNombre.Text = cliente.Nombre;
            textBoxCedula.Text = cliente.Cedula;
            textBoxDireccion.Text = cliente.Direccion;

            RellenarTelefonos(cliente.Id);
            textBoxTelefono.Clear();

        }

        private void buttonLimpiarCliente_Click(object sender, EventArgs e)
        {
            LimpiarCampos();
        }

        private void buttonAgregarTelefono_Click(object sender, EventArgs e)
        {
            if (clienteSeleccionado == null)
            {
                MessageBox.Show("Debe seleccionar un cliente para actualizar.");
                return;
            }

            string numeroTelefono = textBoxTelefono.Text.Trim();
            if (string.IsNullOrWhiteSpace(numeroTelefono))
            {
                MessageBox.Show("Debe proporcionar un número de teléfono.");
                return;
            }

            if(numeroTelefono.Length != 8)
            {
                MessageBox.Show("El número de teléfono debe tener 8 dígitos sin guines medios.");
                return;
            }

            TelefonoEntidad telefono = new TelefonoEntidad()
            {
                IdCliente = clienteSeleccionado.Id,
                Numero = numeroTelefono
            };

            bool estaTelefenoAgregado = clienteNegocio.AgregarTelefono(telefono);
            if (estaTelefenoAgregado)
            {
                MessageBox.Show("Teléfono agregado correctamente.");
                textBoxTelefono.Clear();
                RellenarTelefonos(clienteSeleccionado.Id);
            }
            else
            {
                MessageBox.Show("Error al agregar el teléfono.");
            }
        }

        private void buttonBorrarTelefono_Click(object sender, EventArgs e)
        {
            textBoxTelefono.Clear();
        }

        private void dataGridViewTelefonos_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {

                DataGridViewRow fila = dataGridViewTelefonos.Rows[e.RowIndex];
                string name = dataGridViewTelefonos.Columns[e.ColumnIndex].Name; 
                
                telefonoSeleccionado = fila.DataBoundItem as TelefonoEntidad;

                if (name == "ColumnEliminarTelefono")
                {
                    EliminarClienteTelefono();
                }
                else
                {
                    SeleccionarTelefono(telefonoSeleccionado);
                }

            }
        }

        private void EliminarClienteTelefono()
        {
            if (telefonoSeleccionado == null)
            {
                MessageBox.Show("Debe seleccionar un teléfono para eliminar.");
                return;
            }

            bool esTelefonoEliminado = clienteNegocio.EliminarTelefono(telefonoSeleccionado.Id);
            if (esTelefonoEliminado)
            {
                MessageBox.Show("Teléfono eliminado correctamente.");
                textBoxTelefono.Clear();
                RellenarTelefonos(clienteSeleccionado.Id);
            }
            else
            {
                MessageBox.Show("Error al eliminar el teléfono.");
            }
        }

        private void SeleccionarTelefono(TelefonoEntidad telefono)
        {
            textBoxTelefono.Text = telefono.Numero;

        }

        private void buttonActualizarTelefono_Click(object sender, EventArgs e)
        {
            if (clienteSeleccionado == null)
            {
                MessageBox.Show("Debe seleccionar un telefono para actualizar.");
                return;
            }

            if(telefonoSeleccionado == null)
            {
                MessageBox.Show("Debe seleccionar un teléfono para actualizar.");
                return;
            }

            string numeroTelefono = textBoxTelefono.Text.Trim();
            if (numeroTelefono.Length != 8)
            {
                MessageBox.Show("El número de teléfono debe tener 8 dígitos sin guines medios.");
                return;
            }

            TelefonoEntidad telefono = new TelefonoEntidad()
            {
                Id = telefonoSeleccionado.Id,
                Numero = numeroTelefono
            };

            bool estaTelefenoAgregado = clienteNegocio.ActualizarTelefono(telefono);
            if (estaTelefenoAgregado)
            {
                MessageBox.Show("Teléfono actualizado correctamente.");
                textBoxTelefono.Clear();
                RellenarTelefonos(clienteSeleccionado.Id);
            }
            else
            {
                MessageBox.Show("Error al actualizar el teléfono.");
            }



            //bool tieneTodosCamposValidos = ValidarCampos();
            //if (!tieneTodosCamposValidos) return;

            //ClienteEntidad cliente = new ClienteEntidad()
            //{
            //    Id = clienteSeleccionado.Id,
            //    Nombre = textBoxNombre.Text,
            //    Cedula = textBoxCedula.Text,
            //    Direccion = textBoxDireccion.Text,
            //    IdMunicipio = ((MunicipioEntidad)comboBoxMunicipios.SelectedItem).Id,
            //    IdEmpleado = DetalleInicioSesion.detalleInicioSesion.Id
            //};
            //bool esClienteActualizado = clienteNegocio.Actualizar(cliente);

            //if (esClienteActualizado)
            //{
            //    MessageBox.Show("Cliente actualizado correctamente.");
            //    LimpiarCampos();
            //    RellenarClientes();
            //}
            //else
            //{
            //    MessageBox.Show("Error al actualizar el cliente.");
            //}
        }
    }



}
