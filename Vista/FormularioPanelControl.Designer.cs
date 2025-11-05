namespace Vista
{
    partial class FormularioPanelControl
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.tableLayoutPanel1 = new System.Windows.Forms.TableLayoutPanel();
            this.panelOpciones = new System.Windows.Forms.Panel();
            this.buttonAbrirPanelCliente = new System.Windows.Forms.Button();
            this.buttonPaqueteTuristicos = new System.Windows.Forms.Button();
            this.buttonAbrirPanelReserva = new System.Windows.Forms.Button();
            this.buttonAbrirPanelServicios = new System.Windows.Forms.Button();
            this.panel2 = new System.Windows.Forms.Panel();
            this.tableLayoutPanel1.SuspendLayout();
            this.panelOpciones.SuspendLayout();
            this.SuspendLayout();
            // 
            // tableLayoutPanel1
            // 
            this.tableLayoutPanel1.ColumnCount = 2;
            this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 17.19925F));
            this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 82.80075F));
            this.tableLayoutPanel1.Controls.Add(this.panelOpciones, 0, 0);
            this.tableLayoutPanel1.Controls.Add(this.panel2, 1, 0);
            this.tableLayoutPanel1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tableLayoutPanel1.Location = new System.Drawing.Point(0, 0);
            this.tableLayoutPanel1.Name = "tableLayoutPanel1";
            this.tableLayoutPanel1.RowCount = 1;
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tableLayoutPanel1.Size = new System.Drawing.Size(1396, 671);
            this.tableLayoutPanel1.TabIndex = 1;
            // 
            // panelOpciones
            // 
            this.panelOpciones.Controls.Add(this.buttonAbrirPanelCliente);
            this.panelOpciones.Controls.Add(this.buttonPaqueteTuristicos);
            this.panelOpciones.Controls.Add(this.buttonAbrirPanelReserva);
            this.panelOpciones.Controls.Add(this.buttonAbrirPanelServicios);
            this.panelOpciones.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panelOpciones.Location = new System.Drawing.Point(3, 3);
            this.panelOpciones.Name = "panelOpciones";
            this.panelOpciones.Size = new System.Drawing.Size(234, 665);
            this.panelOpciones.TabIndex = 2;
            // 
            // buttonAbrirPanelCliente
            // 
            this.buttonAbrirPanelCliente.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.buttonAbrirPanelCliente.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(217)))), ((int)(((byte)(226)))), ((int)(((byte)(240)))));
            this.buttonAbrirPanelCliente.Font = new System.Drawing.Font("Microsoft Sans Serif", 11F);
            this.buttonAbrirPanelCliente.Location = new System.Drawing.Point(3, 231);
            this.buttonAbrirPanelCliente.Name = "buttonAbrirPanelCliente";
            this.buttonAbrirPanelCliente.Size = new System.Drawing.Size(228, 70);
            this.buttonAbrirPanelCliente.TabIndex = 2;
            this.buttonAbrirPanelCliente.Text = "Cliente";
            this.buttonAbrirPanelCliente.UseVisualStyleBackColor = false;
            this.buttonAbrirPanelCliente.Click += new System.EventHandler(this.buttonAbrirPanelCliente_Click);
            // 
            // buttonPaqueteTuristicos
            // 
            this.buttonPaqueteTuristicos.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.buttonPaqueteTuristicos.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(217)))), ((int)(((byte)(226)))), ((int)(((byte)(240)))));
            this.buttonPaqueteTuristicos.Font = new System.Drawing.Font("Microsoft Sans Serif", 11F);
            this.buttonPaqueteTuristicos.Location = new System.Drawing.Point(3, 79);
            this.buttonPaqueteTuristicos.Name = "buttonPaqueteTuristicos";
            this.buttonPaqueteTuristicos.Size = new System.Drawing.Size(228, 70);
            this.buttonPaqueteTuristicos.TabIndex = 1;
            this.buttonPaqueteTuristicos.Text = "Paquete turistico";
            this.buttonPaqueteTuristicos.UseVisualStyleBackColor = false;
            this.buttonPaqueteTuristicos.Click += new System.EventHandler(this.buttonPaqueteTuristicos_Click);
            // 
            // buttonAbrirPanelReserva
            // 
            this.buttonAbrirPanelReserva.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.buttonAbrirPanelReserva.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(217)))), ((int)(((byte)(226)))), ((int)(((byte)(240)))));
            this.buttonAbrirPanelReserva.Font = new System.Drawing.Font("Microsoft Sans Serif", 11F);
            this.buttonAbrirPanelReserva.Location = new System.Drawing.Point(3, 155);
            this.buttonAbrirPanelReserva.Name = "buttonAbrirPanelReserva";
            this.buttonAbrirPanelReserva.Size = new System.Drawing.Size(228, 70);
            this.buttonAbrirPanelReserva.TabIndex = 1;
            this.buttonAbrirPanelReserva.Text = "Reserva";
            this.buttonAbrirPanelReserva.UseVisualStyleBackColor = false;
            this.buttonAbrirPanelReserva.Click += new System.EventHandler(this.buttonAbrirPanelReserva_Click);
            // 
            // buttonAbrirPanelServicios
            // 
            this.buttonAbrirPanelServicios.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.buttonAbrirPanelServicios.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(217)))), ((int)(((byte)(226)))), ((int)(((byte)(240)))));
            this.buttonAbrirPanelServicios.Font = new System.Drawing.Font("Microsoft Sans Serif", 11F);
            this.buttonAbrirPanelServicios.Location = new System.Drawing.Point(3, 3);
            this.buttonAbrirPanelServicios.Name = "buttonAbrirPanelServicios";
            this.buttonAbrirPanelServicios.Size = new System.Drawing.Size(228, 70);
            this.buttonAbrirPanelServicios.TabIndex = 0;
            this.buttonAbrirPanelServicios.Text = "Servicios";
            this.buttonAbrirPanelServicios.UseVisualStyleBackColor = false;
            this.buttonAbrirPanelServicios.Click += new System.EventHandler(this.button1_Click);
            // 
            // panel2
            // 
            this.panel2.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.panel2.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panel2.Location = new System.Drawing.Point(250, 10);
            this.panel2.Margin = new System.Windows.Forms.Padding(10);
            this.panel2.Name = "panel2";
            this.panel2.Size = new System.Drawing.Size(1136, 651);
            this.panel2.TabIndex = 3;
            // 
            // FormularioPanelControl
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1396, 671);
            this.Controls.Add(this.tableLayoutPanel1);
            this.Name = "FormularioPanelControl";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Panel de control";
            this.tableLayoutPanel1.ResumeLayout(false);
            this.panelOpciones.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.TableLayoutPanel tableLayoutPanel1;
        private System.Windows.Forms.Panel panelOpciones;
        private System.Windows.Forms.Button buttonAbrirPanelServicios;
        private System.Windows.Forms.Panel panel2;
        private System.Windows.Forms.Button buttonAbrirPanelCliente;
        private System.Windows.Forms.Button buttonPaqueteTuristicos;
        private System.Windows.Forms.Button buttonAbrirPanelReserva;
    }
}