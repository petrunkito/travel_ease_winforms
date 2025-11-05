namespace Vista.ControlCliente
{
    partial class UserControlClientes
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
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle1 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle2 = new System.Windows.Forms.DataGridViewCellStyle();
            this.comboBoxDepartamentos = new System.Windows.Forms.ComboBox();
            this.comboBoxMunicipios = new System.Windows.Forms.ComboBox();
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.textBoxNombre = new System.Windows.Forms.TextBox();
            this.textBoxCedula = new System.Windows.Forms.TextBox();
            this.textBoxDireccion = new System.Windows.Forms.TextBox();
            this.buttonAgregarCliente = new System.Windows.Forms.Button();
            this.buttonActualizarCliente = new System.Windows.Forms.Button();
            this.buttonLimpiarCliente = new System.Windows.Forms.Button();
            this.label6 = new System.Windows.Forms.Label();
            this.textBoxTelefono = new System.Windows.Forms.TextBox();
            this.buttonBorrarTelefono = new System.Windows.Forms.Button();
            this.buttonActualizarTelefono = new System.Windows.Forms.Button();
            this.buttonAgregarTelefono = new System.Windows.Forms.Button();
            this.dataGridViewClientes = new System.Windows.Forms.DataGridView();
            this.ColumnNombre = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.ColumnCedula = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.ColumnDirección = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.ColumnEliminar = new System.Windows.Forms.DataGridViewButtonColumn();
            this.dataGridViewTelefonos = new System.Windows.Forms.DataGridView();
            this.ColumnNumero = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.ColumnEliminarTelefono = new System.Windows.Forms.DataGridViewButtonColumn();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridViewClientes)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridViewTelefonos)).BeginInit();
            this.SuspendLayout();
            // 
            // comboBoxDepartamentos
            // 
            this.comboBoxDepartamentos.FormattingEnabled = true;
            this.comboBoxDepartamentos.Location = new System.Drawing.Point(34, 41);
            this.comboBoxDepartamentos.Name = "comboBoxDepartamentos";
            this.comboBoxDepartamentos.Size = new System.Drawing.Size(222, 28);
            this.comboBoxDepartamentos.TabIndex = 0;
            this.comboBoxDepartamentos.SelectionChangeCommitted += new System.EventHandler(this.comboBoxDepartamentos_SelectionChangeCommitted);
            // 
            // comboBoxMunicipios
            // 
            this.comboBoxMunicipios.FormattingEnabled = true;
            this.comboBoxMunicipios.Location = new System.Drawing.Point(291, 41);
            this.comboBoxMunicipios.Name = "comboBoxMunicipios";
            this.comboBoxMunicipios.Size = new System.Drawing.Size(222, 28);
            this.comboBoxMunicipios.TabIndex = 1;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(30, 13);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(150, 26);
            this.label1.TabIndex = 2;
            this.label1.Text = "Departamento";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 11F);
            this.label2.Location = new System.Drawing.Point(287, 13);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(104, 26);
            this.label2.TabIndex = 3;
            this.label2.Text = "Municipio";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Microsoft Sans Serif", 11F);
            this.label3.Location = new System.Drawing.Point(30, 76);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(90, 26);
            this.label3.TabIndex = 4;
            this.label3.Text = "Nombre";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Microsoft Sans Serif", 11F);
            this.label4.Location = new System.Drawing.Point(287, 76);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(81, 26);
            this.label4.TabIndex = 5;
            this.label4.Text = "Cedula";
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Font = new System.Drawing.Font("Microsoft Sans Serif", 11F);
            this.label5.Location = new System.Drawing.Point(545, 76);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(103, 26);
            this.label5.TabIndex = 6;
            this.label5.Text = "Direccion";
            // 
            // textBoxNombre
            // 
            this.textBoxNombre.Location = new System.Drawing.Point(34, 102);
            this.textBoxNombre.Name = "textBoxNombre";
            this.textBoxNombre.Size = new System.Drawing.Size(222, 26);
            this.textBoxNombre.TabIndex = 7;
            // 
            // textBoxCedula
            // 
            this.textBoxCedula.Location = new System.Drawing.Point(291, 102);
            this.textBoxCedula.Name = "textBoxCedula";
            this.textBoxCedula.Size = new System.Drawing.Size(222, 26);
            this.textBoxCedula.TabIndex = 8;
            // 
            // textBoxDireccion
            // 
            this.textBoxDireccion.Location = new System.Drawing.Point(549, 102);
            this.textBoxDireccion.Name = "textBoxDireccion";
            this.textBoxDireccion.Size = new System.Drawing.Size(222, 26);
            this.textBoxDireccion.TabIndex = 9;
            // 
            // buttonAgregarCliente
            // 
            this.buttonAgregarCliente.Location = new System.Drawing.Point(34, 139);
            this.buttonAgregarCliente.Name = "buttonAgregarCliente";
            this.buttonAgregarCliente.Size = new System.Drawing.Size(118, 44);
            this.buttonAgregarCliente.TabIndex = 10;
            this.buttonAgregarCliente.Text = "Agregar";
            this.buttonAgregarCliente.UseVisualStyleBackColor = true;
            this.buttonAgregarCliente.Click += new System.EventHandler(this.buttonAgregarCliente_Click);
            // 
            // buttonActualizarCliente
            // 
            this.buttonActualizarCliente.Location = new System.Drawing.Point(172, 139);
            this.buttonActualizarCliente.Name = "buttonActualizarCliente";
            this.buttonActualizarCliente.Size = new System.Drawing.Size(118, 44);
            this.buttonActualizarCliente.TabIndex = 11;
            this.buttonActualizarCliente.Text = "Actualizar";
            this.buttonActualizarCliente.UseVisualStyleBackColor = true;
            this.buttonActualizarCliente.Click += new System.EventHandler(this.buttonActualizarCliente_Click);
            // 
            // buttonLimpiarCliente
            // 
            this.buttonLimpiarCliente.Location = new System.Drawing.Point(313, 139);
            this.buttonLimpiarCliente.Name = "buttonLimpiarCliente";
            this.buttonLimpiarCliente.Size = new System.Drawing.Size(118, 44);
            this.buttonLimpiarCliente.TabIndex = 12;
            this.buttonLimpiarCliente.Text = "Limpiar";
            this.buttonLimpiarCliente.UseVisualStyleBackColor = true;
            this.buttonLimpiarCliente.Click += new System.EventHandler(this.buttonLimpiarCliente_Click);
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Font = new System.Drawing.Font("Microsoft Sans Serif", 11F);
            this.label6.Location = new System.Drawing.Point(30, 210);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(203, 26);
            this.label6.TabIndex = 13;
            this.label6.Text = "Numero de telefono";
            // 
            // textBoxTelefono
            // 
            this.textBoxTelefono.Location = new System.Drawing.Point(34, 233);
            this.textBoxTelefono.Name = "textBoxTelefono";
            this.textBoxTelefono.Size = new System.Drawing.Size(222, 26);
            this.textBoxTelefono.TabIndex = 14;
            // 
            // buttonBorrarTelefono
            // 
            this.buttonBorrarTelefono.Font = new System.Drawing.Font("Microsoft Sans Serif", 11F);
            this.buttonBorrarTelefono.Location = new System.Drawing.Point(313, 273);
            this.buttonBorrarTelefono.Name = "buttonBorrarTelefono";
            this.buttonBorrarTelefono.Size = new System.Drawing.Size(118, 44);
            this.buttonBorrarTelefono.TabIndex = 17;
            this.buttonBorrarTelefono.Text = "Borrar";
            this.buttonBorrarTelefono.UseVisualStyleBackColor = true;
            this.buttonBorrarTelefono.Click += new System.EventHandler(this.buttonBorrarTelefono_Click);
            // 
            // buttonActualizarTelefono
            // 
            this.buttonActualizarTelefono.Font = new System.Drawing.Font("Microsoft Sans Serif", 11F);
            this.buttonActualizarTelefono.Location = new System.Drawing.Point(172, 273);
            this.buttonActualizarTelefono.Name = "buttonActualizarTelefono";
            this.buttonActualizarTelefono.Size = new System.Drawing.Size(118, 44);
            this.buttonActualizarTelefono.TabIndex = 16;
            this.buttonActualizarTelefono.Text = "Actualizar";
            this.buttonActualizarTelefono.UseVisualStyleBackColor = true;
            this.buttonActualizarTelefono.Click += new System.EventHandler(this.buttonActualizarTelefono_Click);
            // 
            // buttonAgregarTelefono
            // 
            this.buttonAgregarTelefono.Font = new System.Drawing.Font("Microsoft Sans Serif", 11F);
            this.buttonAgregarTelefono.Location = new System.Drawing.Point(34, 273);
            this.buttonAgregarTelefono.Name = "buttonAgregarTelefono";
            this.buttonAgregarTelefono.Size = new System.Drawing.Size(118, 44);
            this.buttonAgregarTelefono.TabIndex = 15;
            this.buttonAgregarTelefono.Text = "Agregar";
            this.buttonAgregarTelefono.UseVisualStyleBackColor = true;
            this.buttonAgregarTelefono.Click += new System.EventHandler(this.buttonAgregarTelefono_Click);
            // 
            // dataGridViewClientes
            // 
            this.dataGridViewClientes.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.dataGridViewClientes.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            dataGridViewCellStyle1.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle1.BackColor = System.Drawing.SystemColors.Control;
            dataGridViewCellStyle1.Font = new System.Drawing.Font("Microsoft Sans Serif", 11F);
            dataGridViewCellStyle1.ForeColor = System.Drawing.SystemColors.WindowText;
            dataGridViewCellStyle1.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle1.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle1.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dataGridViewClientes.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
            this.dataGridViewClientes.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridViewClientes.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.ColumnNombre,
            this.ColumnCedula,
            this.ColumnDirección,
            this.ColumnEliminar});
            this.dataGridViewClientes.Location = new System.Drawing.Point(3, 323);
            this.dataGridViewClientes.Name = "dataGridViewClientes";
            this.dataGridViewClientes.RowHeadersWidth = 62;
            this.dataGridViewClientes.RowTemplate.Height = 28;
            this.dataGridViewClientes.Size = new System.Drawing.Size(492, 205);
            this.dataGridViewClientes.TabIndex = 51;
            this.dataGridViewClientes.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dataGridViewClientes_CellClick);
            // 
            // ColumnNombre
            // 
            this.ColumnNombre.DataPropertyName = "Nombre";
            this.ColumnNombre.HeaderText = "Nombre";
            this.ColumnNombre.MinimumWidth = 8;
            this.ColumnNombre.Name = "ColumnNombre";
            this.ColumnNombre.ReadOnly = true;
            // 
            // ColumnCedula
            // 
            this.ColumnCedula.DataPropertyName = "Cedula";
            this.ColumnCedula.HeaderText = "Cedula";
            this.ColumnCedula.MinimumWidth = 8;
            this.ColumnCedula.Name = "ColumnCedula";
            this.ColumnCedula.ReadOnly = true;
            // 
            // ColumnDirección
            // 
            this.ColumnDirección.DataPropertyName = "Direccion";
            this.ColumnDirección.HeaderText = "Dirección";
            this.ColumnDirección.MinimumWidth = 8;
            this.ColumnDirección.Name = "ColumnDirección";
            this.ColumnDirección.ReadOnly = true;
            // 
            // ColumnEliminar
            // 
            this.ColumnEliminar.HeaderText = "Eliminar";
            this.ColumnEliminar.MinimumWidth = 8;
            this.ColumnEliminar.Name = "ColumnEliminar";
            this.ColumnEliminar.ReadOnly = true;
            this.ColumnEliminar.Text = "❌";
            this.ColumnEliminar.UseColumnTextForButtonValue = true;
            // 
            // dataGridViewTelefonos
            // 
            this.dataGridViewTelefonos.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.dataGridViewTelefonos.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            dataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = System.Drawing.SystemColors.Control;
            dataGridViewCellStyle2.Font = new System.Drawing.Font("Microsoft Sans Serif", 11F);
            dataGridViewCellStyle2.ForeColor = System.Drawing.SystemColors.WindowText;
            dataGridViewCellStyle2.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle2.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle2.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dataGridViewTelefonos.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle2;
            this.dataGridViewTelefonos.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridViewTelefonos.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.ColumnNumero,
            this.ColumnEliminarTelefono});
            this.dataGridViewTelefonos.Location = new System.Drawing.Point(501, 323);
            this.dataGridViewTelefonos.Name = "dataGridViewTelefonos";
            this.dataGridViewTelefonos.RowHeadersWidth = 62;
            this.dataGridViewTelefonos.RowTemplate.Height = 28;
            this.dataGridViewTelefonos.Size = new System.Drawing.Size(413, 205);
            this.dataGridViewTelefonos.TabIndex = 52;
            this.dataGridViewTelefonos.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dataGridViewTelefonos_CellClick);
            // 
            // ColumnNumero
            // 
            this.ColumnNumero.DataPropertyName = "Numero";
            this.ColumnNumero.HeaderText = "Numero";
            this.ColumnNumero.MinimumWidth = 8;
            this.ColumnNumero.Name = "ColumnNumero";
            this.ColumnNumero.ReadOnly = true;
            // 
            // ColumnEliminarTelefono
            // 
            this.ColumnEliminarTelefono.HeaderText = "Eliminar";
            this.ColumnEliminarTelefono.MinimumWidth = 8;
            this.ColumnEliminarTelefono.Name = "ColumnEliminarTelefono";
            this.ColumnEliminarTelefono.ReadOnly = true;
            this.ColumnEliminarTelefono.Resizable = System.Windows.Forms.DataGridViewTriState.True;
            this.ColumnEliminarTelefono.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.Automatic;
            this.ColumnEliminarTelefono.Text = "❌";
            this.ColumnEliminarTelefono.UseColumnTextForButtonValue = true;
            // 
            // UserControlClientes
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.dataGridViewTelefonos);
            this.Controls.Add(this.dataGridViewClientes);
            this.Controls.Add(this.buttonBorrarTelefono);
            this.Controls.Add(this.buttonActualizarTelefono);
            this.Controls.Add(this.buttonAgregarTelefono);
            this.Controls.Add(this.textBoxTelefono);
            this.Controls.Add(this.label6);
            this.Controls.Add(this.buttonLimpiarCliente);
            this.Controls.Add(this.buttonActualizarCliente);
            this.Controls.Add(this.buttonAgregarCliente);
            this.Controls.Add(this.textBoxDireccion);
            this.Controls.Add(this.textBoxCedula);
            this.Controls.Add(this.textBoxNombre);
            this.Controls.Add(this.label5);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.comboBoxMunicipios);
            this.Controls.Add(this.comboBoxDepartamentos);
            this.Name = "UserControlClientes";
            this.Size = new System.Drawing.Size(917, 531);
            this.Load += new System.EventHandler(this.UserControlClientes_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dataGridViewClientes)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridViewTelefonos)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.ComboBox comboBoxDepartamentos;
        private System.Windows.Forms.ComboBox comboBoxMunicipios;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.TextBox textBoxNombre;
        private System.Windows.Forms.TextBox textBoxCedula;
        private System.Windows.Forms.TextBox textBoxDireccion;
        private System.Windows.Forms.Button buttonAgregarCliente;
        private System.Windows.Forms.Button buttonActualizarCliente;
        private System.Windows.Forms.Button buttonLimpiarCliente;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.TextBox textBoxTelefono;
        private System.Windows.Forms.Button buttonBorrarTelefono;
        private System.Windows.Forms.Button buttonActualizarTelefono;
        private System.Windows.Forms.Button buttonAgregarTelefono;
        private System.Windows.Forms.DataGridView dataGridViewClientes;
        private System.Windows.Forms.DataGridView dataGridViewTelefonos;
        private System.Windows.Forms.DataGridViewTextBoxColumn ColumnNombre;
        private System.Windows.Forms.DataGridViewTextBoxColumn ColumnCedula;
        private System.Windows.Forms.DataGridViewTextBoxColumn ColumnDirección;
        private System.Windows.Forms.DataGridViewButtonColumn ColumnEliminar;
        private System.Windows.Forms.DataGridViewTextBoxColumn ColumnNumero;
        private System.Windows.Forms.DataGridViewButtonColumn ColumnEliminarTelefono;
    }
}
