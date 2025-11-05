namespace Vista
{
    partial class UserControlServicios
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

        #region Component Designer generated code

        /// <summary> 
        /// Required method for Designer support - do not modify 
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.buttonPanelVuelo = new System.Windows.Forms.Button();
            this.buttonPanelTransporte = new System.Windows.Forms.Button();
            this.buttonPanelHotel = new System.Windows.Forms.Button();
            this.panelSeccionServicios = new System.Windows.Forms.Panel();
            this.SuspendLayout();
            // 
            // buttonPanelVuelo
            // 
            this.buttonPanelVuelo.Font = new System.Drawing.Font("Microsoft Sans Serif", 11F);
            this.buttonPanelVuelo.Location = new System.Drawing.Point(3, 16);
            this.buttonPanelVuelo.Name = "buttonPanelVuelo";
            this.buttonPanelVuelo.Size = new System.Drawing.Size(144, 49);
            this.buttonPanelVuelo.TabIndex = 0;
            this.buttonPanelVuelo.Text = "Vuelos";
            this.buttonPanelVuelo.UseVisualStyleBackColor = true;
            this.buttonPanelVuelo.Click += new System.EventHandler(this.buttonMostrarServicio_Click);
            // 
            // buttonPanelTransporte
            // 
            this.buttonPanelTransporte.Font = new System.Drawing.Font("Microsoft Sans Serif", 11F);
            this.buttonPanelTransporte.Location = new System.Drawing.Point(153, 16);
            this.buttonPanelTransporte.Name = "buttonPanelTransporte";
            this.buttonPanelTransporte.Size = new System.Drawing.Size(144, 49);
            this.buttonPanelTransporte.TabIndex = 1;
            this.buttonPanelTransporte.Text = "Transporte";
            this.buttonPanelTransporte.UseVisualStyleBackColor = true;
            this.buttonPanelTransporte.Click += new System.EventHandler(this.buttonMostrarServicio_Click);
            // 
            // buttonPanelHotel
            // 
            this.buttonPanelHotel.Font = new System.Drawing.Font("Microsoft Sans Serif", 11F);
            this.buttonPanelHotel.Location = new System.Drawing.Point(303, 16);
            this.buttonPanelHotel.Name = "buttonPanelHotel";
            this.buttonPanelHotel.Size = new System.Drawing.Size(144, 49);
            this.buttonPanelHotel.TabIndex = 2;
            this.buttonPanelHotel.Text = "Hoteles";
            this.buttonPanelHotel.UseVisualStyleBackColor = true;
            this.buttonPanelHotel.Click += new System.EventHandler(this.buttonMostrarServicio_Click);
            // 
            // panelSeccionServicios
            // 
            this.panelSeccionServicios.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.panelSeccionServicios.BackColor = System.Drawing.SystemColors.Control;
            this.panelSeccionServicios.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.panelSeccionServicios.Location = new System.Drawing.Point(4, 81);
            this.panelSeccionServicios.Name = "panelSeccionServicios";
            this.panelSeccionServicios.Size = new System.Drawing.Size(929, 406);
            this.panelSeccionServicios.TabIndex = 3;
            // 
            // UserControlServicios
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.SystemColors.Control;
            this.Controls.Add(this.panelSeccionServicios);
            this.Controls.Add(this.buttonPanelHotel);
            this.Controls.Add(this.buttonPanelTransporte);
            this.Controls.Add(this.buttonPanelVuelo);
            this.Name = "UserControlServicios";
            this.Size = new System.Drawing.Size(936, 490);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Button buttonPanelVuelo;
        private System.Windows.Forms.Button buttonPanelTransporte;
        private System.Windows.Forms.Button buttonPanelHotel;
        private System.Windows.Forms.Panel panelSeccionServicios;
    }
}
