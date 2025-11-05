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

namespace Vista
{
    public partial class FormularioInicioSesion : Form
    {
        private InicioNegocio inicioNegocio;
        public FormularioInicioSesion()
        {
            InitializeComponent();
            inicioNegocio = new InicioNegocio();
        }

        private void buttonIniciarSesion_Click(object sender, EventArgs e)
        {
            string correo = textBoxCorreo.Text.Trim();
            string contrasena = textBoxContrasena.Text.Trim();

            if(string.IsNullOrEmpty(correo) && string.IsNullOrEmpty(contrasena) )
            {
                MessageBox.Show("El correo o la contraseña no pueden estar vacios.");
                return;
            }

            ResultadoIniciarSesion resultado = inicioNegocio.IniciarSesion(correo, contrasena);
            if(!resultado.Exito)
            {
                MessageBox.Show(resultado.MensajeError);
                return;
            }

            this.Hide();
            new FormularioPanelControl().ShowDialog();
            this.Close();

        }
    }
}
