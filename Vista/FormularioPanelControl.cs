using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Vista.ControlCliente;
using Vista.ControlesPaqueteTuristico;
using Vista.ControlReserva;

namespace Vista
{
    public partial class FormularioPanelControl : Form
    {
        public FormularioPanelControl()
        {
            InitializeComponent();
        }

        private void MarcarBotonSeleccionado(Button botonSeleccionado)
        {
            foreach (Control control in panelOpciones.Controls)
            {
                if (control is Button button)
                {
                    button.BackColor = Color.FromArgb(217, 226, 240);
                    button.ForeColor = Color.Black;
                }
            }

            if (botonSeleccionado != null)
            {
                botonSeleccionado.BackColor = Color.CornflowerBlue;
                botonSeleccionado.ForeColor = Color.White;
            }
        }


        private void MostrarPaneles(UserControl control)
        {
            panel2.Controls.Clear();
            control.Dock = DockStyle.Fill;
            panel2.Controls.Add(control);
        }

        private void button1_Click(object sender, EventArgs e)
        {
            UserControlServicios userControlServicios = new UserControlServicios();
            MostrarPaneles(userControlServicios);
            MarcarBotonSeleccionado(sender as Button);

        }

        private void buttonAbrirPanelCliente_Click(object sender, EventArgs e)
        {
            UserControlClientes userControlClientes = new UserControlClientes();
            MostrarPaneles(userControlClientes);
            MarcarBotonSeleccionado(sender as Button);

        }

        private void buttonPaqueteTuristicos_Click(object sender, EventArgs e)
        {
            UserControlPaqueteTuristico userControlPaquetesTuristicos = new UserControlPaqueteTuristico();
            MostrarPaneles(userControlPaquetesTuristicos);
            MarcarBotonSeleccionado(sender as Button);

        }

        private void buttonAbrirPanelReserva_Click(object sender, EventArgs e)
        {
            UserControlReserva userControlReserva = new UserControlReserva();
            MostrarPaneles(userControlReserva);
            MarcarBotonSeleccionado(sender as Button);

        }
    }
}
