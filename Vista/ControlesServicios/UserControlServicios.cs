using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Vista.ControlesServicios;

namespace Vista
{
    public partial class UserControlServicios : UserControl
    {
        public UserControlServicios()
        {
            InitializeComponent();

        }

        private void MarcarBotonSeleccionado(Button botonSeleccionado)
        {
            foreach (Control control in this.Controls)
            {
                if (control is Button button)
                {
                    button.BackColor = SystemColors.Control;
                    button.ForeColor = Color.Black;
                }
            }
            
            if (botonSeleccionado != null)
            {
                botonSeleccionado.BackColor = Color.CornflowerBlue;
                botonSeleccionado.ForeColor = Color.White;
            }
        }

        private void buttonMostrarServicio_Click(object sender, EventArgs e)
        {
            Button button = sender as Button;
            MarcarBotonSeleccionado(button);

            string nombreServicio = button.Name;
            if (nombreServicio == "buttonPanelVuelo")
                AgregarControlServicio(new UserControlVuelos());
            if(nombreServicio == "buttonPanelHotel")
                AgregarControlServicio(new UserControlHoteles());
            if (nombreServicio == "buttonPanelTransporte")
                AgregarControlServicio(new UserControlTransportes());
        }

        private void AgregarControlServicio(UserControl control)
        {
            panelSeccionServicios.Controls.Clear();
            control.Dock = DockStyle.Fill;
            panelSeccionServicios.Controls.Add(control);


        }



    }
}
