namespace Vista.ControlesPaqueteTuristico
{
    partial class UserControlPaqueteTuristico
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
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle11 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle12 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle13 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle14 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle15 = new System.Windows.Forms.DataGridViewCellStyle();
            this.label1 = new System.Windows.Forms.Label();
            this.textBoxTitulo = new System.Windows.Forms.TextBox();
            this.textBoxDescripcion = new System.Windows.Forms.TextBox();
            this.label2 = new System.Windows.Forms.Label();
            this.dataGridViewServiciosIncluye = new System.Windows.Forms.DataGridView();
            this.ColumnDetalle = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.ColumnPrecio = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.ColumnCantidad = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.ColumnTotal = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.ColumnTipoServicio = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.ColumnQuitarServicio = new System.Windows.Forms.DataGridViewButtonColumn();
            this.dataGridViewPaquetesTuristicos = new System.Windows.Forms.DataGridView();
            this.dataGridViewTextBoxColumn1 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dataGridViewTextBoxColumn2 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.ColumnTotalPaquete = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.ColumnDesactivar = new System.Windows.Forms.DataGridViewButtonColumn();
            this.buttonAgregar = new System.Windows.Forms.Button();
            this.buttonActualizar = new System.Windows.Forms.Button();
            this.buttonCancelar = new System.Windows.Forms.Button();
            this.dataGridViewServicioVuelo = new System.Windows.Forms.DataGridView();
            this.dataGridViewTextBoxColumn4 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dataGridViewTextBoxColumn5 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dataGridViewTextBoxColumn6 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.ColumnCantidadVuelo = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.ColumnAgregarVuelo = new System.Windows.Forms.DataGridViewButtonColumn();
            this.label5 = new System.Windows.Forms.Label();
            this.dataGridViewServicioHotel = new System.Windows.Forms.DataGridView();
            this.dataGridViewTextBoxColumn7 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dataGridViewTextBoxColumn8 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dataGridViewTextBoxColumn9 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.ColumnCantidadHotel = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.ColumnAgregarHotel = new System.Windows.Forms.DataGridViewButtonColumn();
            this.label4 = new System.Windows.Forms.Label();
            this.dataGridViewServicioTransporte = new System.Windows.Forms.DataGridView();
            this.dataGridViewTextBoxColumn10 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dataGridViewTextBoxColumn11 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dataGridViewTextBoxColumn12 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.ColumnCantidadTransporte = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.ColumnAgregarTransporte = new System.Windows.Forms.DataGridViewButtonColumn();
            this.label3 = new System.Windows.Forms.Label();
            this.label6 = new System.Windows.Forms.Label();
            this.labelTotalPaquete = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridViewServiciosIncluye)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridViewPaquetesTuristicos)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridViewServicioVuelo)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridViewServicioHotel)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridViewServicioTransporte)).BeginInit();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 11F);
            this.label1.Location = new System.Drawing.Point(18, 28);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(76, 26);
            this.label1.TabIndex = 0;
            this.label1.Text = "Titulo: ";
            // 
            // textBoxTitulo
            // 
            this.textBoxTitulo.Location = new System.Drawing.Point(88, 30);
            this.textBoxTitulo.Name = "textBoxTitulo";
            this.textBoxTitulo.Size = new System.Drawing.Size(261, 26);
            this.textBoxTitulo.TabIndex = 1;
            // 
            // textBoxDescripcion
            // 
            this.textBoxDescripcion.Location = new System.Drawing.Point(22, 113);
            this.textBoxDescripcion.Multiline = true;
            this.textBoxDescripcion.Name = "textBoxDescripcion";
            this.textBoxDescripcion.Size = new System.Drawing.Size(327, 130);
            this.textBoxDescripcion.TabIndex = 3;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 11F);
            this.label2.Location = new System.Drawing.Point(18, 74);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(132, 26);
            this.label2.TabIndex = 2;
            this.label2.Text = "Descripción:";
            // 
            // dataGridViewServiciosIncluye
            // 
            this.dataGridViewServiciosIncluye.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.dataGridViewServiciosIncluye.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            dataGridViewCellStyle11.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle11.BackColor = System.Drawing.SystemColors.Control;
            dataGridViewCellStyle11.Font = new System.Drawing.Font("Microsoft Sans Serif", 11F);
            dataGridViewCellStyle11.ForeColor = System.Drawing.SystemColors.WindowText;
            dataGridViewCellStyle11.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle11.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle11.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dataGridViewServiciosIncluye.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle11;
            this.dataGridViewServiciosIncluye.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridViewServiciosIncluye.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.ColumnDetalle,
            this.ColumnPrecio,
            this.ColumnCantidad,
            this.ColumnTotal,
            this.ColumnTipoServicio,
            this.ColumnQuitarServicio});
            this.dataGridViewServiciosIncluye.Location = new System.Drawing.Point(409, 25);
            this.dataGridViewServiciosIncluye.Name = "dataGridViewServiciosIncluye";
            this.dataGridViewServiciosIncluye.RowHeadersWidth = 62;
            this.dataGridViewServiciosIncluye.RowTemplate.Height = 28;
            this.dataGridViewServiciosIncluye.Size = new System.Drawing.Size(573, 218);
            this.dataGridViewServiciosIncluye.TabIndex = 52;
            this.dataGridViewServiciosIncluye.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dataGridViewServiciosIncluye_CellClick);
            // 
            // ColumnDetalle
            // 
            this.ColumnDetalle.DataPropertyName = "Detalle";
            this.ColumnDetalle.HeaderText = "Detalle";
            this.ColumnDetalle.MinimumWidth = 8;
            this.ColumnDetalle.Name = "ColumnDetalle";
            this.ColumnDetalle.ReadOnly = true;
            // 
            // ColumnPrecio
            // 
            this.ColumnPrecio.DataPropertyName = "Precio";
            this.ColumnPrecio.HeaderText = "Precio";
            this.ColumnPrecio.MinimumWidth = 8;
            this.ColumnPrecio.Name = "ColumnPrecio";
            this.ColumnPrecio.ReadOnly = true;
            // 
            // ColumnCantidad
            // 
            this.ColumnCantidad.DataPropertyName = "Cantidad";
            this.ColumnCantidad.HeaderText = "Cantidad";
            this.ColumnCantidad.MinimumWidth = 8;
            this.ColumnCantidad.Name = "ColumnCantidad";
            this.ColumnCantidad.ReadOnly = true;
            // 
            // ColumnTotal
            // 
            this.ColumnTotal.DataPropertyName = "Total";
            this.ColumnTotal.HeaderText = "Total";
            this.ColumnTotal.MinimumWidth = 8;
            this.ColumnTotal.Name = "ColumnTotal";
            this.ColumnTotal.ReadOnly = true;
            // 
            // ColumnTipoServicio
            // 
            this.ColumnTipoServicio.DataPropertyName = "TipoServicio";
            this.ColumnTipoServicio.HeaderText = "Tipo de servicio";
            this.ColumnTipoServicio.MinimumWidth = 8;
            this.ColumnTipoServicio.Name = "ColumnTipoServicio";
            this.ColumnTipoServicio.ReadOnly = true;
            // 
            // ColumnQuitarServicio
            // 
            this.ColumnQuitarServicio.HeaderText = "Quitar";
            this.ColumnQuitarServicio.MinimumWidth = 8;
            this.ColumnQuitarServicio.Name = "ColumnQuitarServicio";
            this.ColumnQuitarServicio.ReadOnly = true;
            this.ColumnQuitarServicio.Text = "❌";
            this.ColumnQuitarServicio.UseColumnTextForButtonValue = true;
            // 
            // dataGridViewPaquetesTuristicos
            // 
            this.dataGridViewPaquetesTuristicos.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.dataGridViewPaquetesTuristicos.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            dataGridViewCellStyle12.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle12.BackColor = System.Drawing.SystemColors.Control;
            dataGridViewCellStyle12.Font = new System.Drawing.Font("Microsoft Sans Serif", 11F);
            dataGridViewCellStyle12.ForeColor = System.Drawing.SystemColors.WindowText;
            dataGridViewCellStyle12.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle12.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle12.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dataGridViewPaquetesTuristicos.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle12;
            this.dataGridViewPaquetesTuristicos.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridViewPaquetesTuristicos.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.dataGridViewTextBoxColumn1,
            this.dataGridViewTextBoxColumn2,
            this.ColumnTotalPaquete,
            this.ColumnDesactivar});
            this.dataGridViewPaquetesTuristicos.Location = new System.Drawing.Point(22, 314);
            this.dataGridViewPaquetesTuristicos.Name = "dataGridViewPaquetesTuristicos";
            this.dataGridViewPaquetesTuristicos.RowHeadersWidth = 62;
            this.dataGridViewPaquetesTuristicos.RowTemplate.Height = 28;
            this.dataGridViewPaquetesTuristicos.Size = new System.Drawing.Size(364, 444);
            this.dataGridViewPaquetesTuristicos.TabIndex = 53;
            this.dataGridViewPaquetesTuristicos.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dataGridViewPaquetesTuristicos_CellClick);
            // 
            // dataGridViewTextBoxColumn1
            // 
            this.dataGridViewTextBoxColumn1.DataPropertyName = "Nombre";
            this.dataGridViewTextBoxColumn1.HeaderText = "Titulo";
            this.dataGridViewTextBoxColumn1.MinimumWidth = 8;
            this.dataGridViewTextBoxColumn1.Name = "dataGridViewTextBoxColumn1";
            this.dataGridViewTextBoxColumn1.ReadOnly = true;
            // 
            // dataGridViewTextBoxColumn2
            // 
            this.dataGridViewTextBoxColumn2.DataPropertyName = "Descripcion";
            this.dataGridViewTextBoxColumn2.HeaderText = "Descripcion";
            this.dataGridViewTextBoxColumn2.MinimumWidth = 8;
            this.dataGridViewTextBoxColumn2.Name = "dataGridViewTextBoxColumn2";
            this.dataGridViewTextBoxColumn2.ReadOnly = true;
            // 
            // ColumnTotalPaquete
            // 
            this.ColumnTotalPaquete.DataPropertyName = "Total";
            this.ColumnTotalPaquete.HeaderText = "Total";
            this.ColumnTotalPaquete.MinimumWidth = 8;
            this.ColumnTotalPaquete.Name = "ColumnTotalPaquete";
            this.ColumnTotalPaquete.ReadOnly = true;
            // 
            // ColumnDesactivar
            // 
            this.ColumnDesactivar.HeaderText = "Desactivar";
            this.ColumnDesactivar.MinimumWidth = 8;
            this.ColumnDesactivar.Name = "ColumnDesactivar";
            this.ColumnDesactivar.ReadOnly = true;
            this.ColumnDesactivar.Resizable = System.Windows.Forms.DataGridViewTriState.True;
            this.ColumnDesactivar.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.Automatic;
            this.ColumnDesactivar.Text = "❌";
            this.ColumnDesactivar.UseColumnTextForButtonValue = true;
            // 
            // buttonAgregar
            // 
            this.buttonAgregar.Font = new System.Drawing.Font("Microsoft Sans Serif", 11F);
            this.buttonAgregar.Location = new System.Drawing.Point(26, 250);
            this.buttonAgregar.Name = "buttonAgregar";
            this.buttonAgregar.Size = new System.Drawing.Size(116, 45);
            this.buttonAgregar.TabIndex = 57;
            this.buttonAgregar.Text = "Agregar";
            this.buttonAgregar.UseVisualStyleBackColor = true;
            this.buttonAgregar.Click += new System.EventHandler(this.buttonAgregar_Click);
            // 
            // buttonActualizar
            // 
            this.buttonActualizar.Font = new System.Drawing.Font("Microsoft Sans Serif", 11F);
            this.buttonActualizar.Location = new System.Drawing.Point(148, 250);
            this.buttonActualizar.Name = "buttonActualizar";
            this.buttonActualizar.Size = new System.Drawing.Size(116, 45);
            this.buttonActualizar.TabIndex = 58;
            this.buttonActualizar.Text = "Actualizar";
            this.buttonActualizar.UseVisualStyleBackColor = true;
            this.buttonActualizar.Click += new System.EventHandler(this.buttonActualizar_Click);
            // 
            // buttonCancelar
            // 
            this.buttonCancelar.Font = new System.Drawing.Font("Microsoft Sans Serif", 11F);
            this.buttonCancelar.Location = new System.Drawing.Point(270, 249);
            this.buttonCancelar.Name = "buttonCancelar";
            this.buttonCancelar.Size = new System.Drawing.Size(108, 45);
            this.buttonCancelar.TabIndex = 59;
            this.buttonCancelar.Text = "Cancelar";
            this.buttonCancelar.UseVisualStyleBackColor = true;
            this.buttonCancelar.Click += new System.EventHandler(this.buttonCancelar_Click);
            // 
            // dataGridViewServicioVuelo
            // 
            this.dataGridViewServicioVuelo.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.dataGridViewServicioVuelo.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            dataGridViewCellStyle13.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle13.BackColor = System.Drawing.SystemColors.Control;
            dataGridViewCellStyle13.Font = new System.Drawing.Font("Microsoft Sans Serif", 11F);
            dataGridViewCellStyle13.ForeColor = System.Drawing.SystemColors.WindowText;
            dataGridViewCellStyle13.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle13.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle13.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dataGridViewServicioVuelo.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle13;
            this.dataGridViewServicioVuelo.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridViewServicioVuelo.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.dataGridViewTextBoxColumn4,
            this.dataGridViewTextBoxColumn5,
            this.dataGridViewTextBoxColumn6,
            this.ColumnCantidadVuelo,
            this.ColumnAgregarVuelo});
            this.dataGridViewServicioVuelo.Location = new System.Drawing.Point(409, 314);
            this.dataGridViewServicioVuelo.Name = "dataGridViewServicioVuelo";
            this.dataGridViewServicioVuelo.RowHeadersWidth = 62;
            this.dataGridViewServicioVuelo.RowTemplate.Height = 28;
            this.dataGridViewServicioVuelo.Size = new System.Drawing.Size(578, 150);
            this.dataGridViewServicioVuelo.TabIndex = 63;
            this.dataGridViewServicioVuelo.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dataGridViewServicioVuelo_CellClick);
            // 
            // dataGridViewTextBoxColumn4
            // 
            this.dataGridViewTextBoxColumn4.DataPropertyName = "Aerolinea";
            this.dataGridViewTextBoxColumn4.HeaderText = "Aerolinea";
            this.dataGridViewTextBoxColumn4.MinimumWidth = 8;
            this.dataGridViewTextBoxColumn4.Name = "dataGridViewTextBoxColumn4";
            this.dataGridViewTextBoxColumn4.ReadOnly = true;
            // 
            // dataGridViewTextBoxColumn5
            // 
            this.dataGridViewTextBoxColumn5.DataPropertyName = "Destino";
            this.dataGridViewTextBoxColumn5.HeaderText = "Destino";
            this.dataGridViewTextBoxColumn5.MinimumWidth = 8;
            this.dataGridViewTextBoxColumn5.Name = "dataGridViewTextBoxColumn5";
            this.dataGridViewTextBoxColumn5.ReadOnly = true;
            // 
            // dataGridViewTextBoxColumn6
            // 
            this.dataGridViewTextBoxColumn6.DataPropertyName = "Precio";
            this.dataGridViewTextBoxColumn6.HeaderText = "Precio";
            this.dataGridViewTextBoxColumn6.MinimumWidth = 8;
            this.dataGridViewTextBoxColumn6.Name = "dataGridViewTextBoxColumn6";
            this.dataGridViewTextBoxColumn6.ReadOnly = true;
            // 
            // ColumnCantidadVuelo
            // 
            this.ColumnCantidadVuelo.HeaderText = "Cantidad";
            this.ColumnCantidadVuelo.MinimumWidth = 8;
            this.ColumnCantidadVuelo.Name = "ColumnCantidadVuelo";
            // 
            // ColumnAgregarVuelo
            // 
            this.ColumnAgregarVuelo.HeaderText = "Agregar";
            this.ColumnAgregarVuelo.MinimumWidth = 8;
            this.ColumnAgregarVuelo.Name = "ColumnAgregarVuelo";
            this.ColumnAgregarVuelo.ReadOnly = true;
            this.ColumnAgregarVuelo.Text = "➕";
            this.ColumnAgregarVuelo.UseColumnTextForButtonValue = true;
            // 
            // label5
            // 
            this.label5.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.label5.AutoSize = true;
            this.label5.Font = new System.Drawing.Font("Microsoft Sans Serif", 11F);
            this.label5.Location = new System.Drawing.Point(405, 665);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(121, 26);
            this.label5.TabIndex = 68;
            this.label5.Text = "Transporte:";
            // 
            // dataGridViewServicioHotel
            // 
            this.dataGridViewServicioHotel.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.dataGridViewServicioHotel.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            dataGridViewCellStyle14.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle14.BackColor = System.Drawing.SystemColors.Control;
            dataGridViewCellStyle14.Font = new System.Drawing.Font("Microsoft Sans Serif", 11F);
            dataGridViewCellStyle14.ForeColor = System.Drawing.SystemColors.WindowText;
            dataGridViewCellStyle14.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle14.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle14.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dataGridViewServicioHotel.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle14;
            this.dataGridViewServicioHotel.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridViewServicioHotel.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.dataGridViewTextBoxColumn7,
            this.dataGridViewTextBoxColumn8,
            this.dataGridViewTextBoxColumn9,
            this.ColumnCantidadHotel,
            this.ColumnAgregarHotel});
            this.dataGridViewServicioHotel.Location = new System.Drawing.Point(409, 505);
            this.dataGridViewServicioHotel.Name = "dataGridViewServicioHotel";
            this.dataGridViewServicioHotel.RowHeadersWidth = 62;
            this.dataGridViewServicioHotel.RowTemplate.Height = 28;
            this.dataGridViewServicioHotel.Size = new System.Drawing.Size(578, 150);
            this.dataGridViewServicioHotel.TabIndex = 64;
            this.dataGridViewServicioHotel.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dataGridViewServicioHotel_CellClick);
            // 
            // dataGridViewTextBoxColumn7
            // 
            this.dataGridViewTextBoxColumn7.DataPropertyName = "Nombre";
            this.dataGridViewTextBoxColumn7.HeaderText = "Nombre";
            this.dataGridViewTextBoxColumn7.MinimumWidth = 8;
            this.dataGridViewTextBoxColumn7.Name = "dataGridViewTextBoxColumn7";
            this.dataGridViewTextBoxColumn7.ReadOnly = true;
            // 
            // dataGridViewTextBoxColumn8
            // 
            this.dataGridViewTextBoxColumn8.DataPropertyName = "Ciudad";
            this.dataGridViewTextBoxColumn8.HeaderText = "Ciudad";
            this.dataGridViewTextBoxColumn8.MinimumWidth = 8;
            this.dataGridViewTextBoxColumn8.Name = "dataGridViewTextBoxColumn8";
            this.dataGridViewTextBoxColumn8.ReadOnly = true;
            // 
            // dataGridViewTextBoxColumn9
            // 
            this.dataGridViewTextBoxColumn9.DataPropertyName = "Precio";
            this.dataGridViewTextBoxColumn9.HeaderText = "Precio";
            this.dataGridViewTextBoxColumn9.MinimumWidth = 8;
            this.dataGridViewTextBoxColumn9.Name = "dataGridViewTextBoxColumn9";
            this.dataGridViewTextBoxColumn9.ReadOnly = true;
            // 
            // ColumnCantidadHotel
            // 
            this.ColumnCantidadHotel.HeaderText = "Cantidad";
            this.ColumnCantidadHotel.MinimumWidth = 8;
            this.ColumnCantidadHotel.Name = "ColumnCantidadHotel";
            // 
            // ColumnAgregarHotel
            // 
            this.ColumnAgregarHotel.HeaderText = "Agregar";
            this.ColumnAgregarHotel.MinimumWidth = 8;
            this.ColumnAgregarHotel.Name = "ColumnAgregarHotel";
            this.ColumnAgregarHotel.ReadOnly = true;
            this.ColumnAgregarHotel.Text = "➕";
            this.ColumnAgregarHotel.UseColumnTextForButtonValue = true;
            // 
            // label4
            // 
            this.label4.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Microsoft Sans Serif", 11F);
            this.label4.Location = new System.Drawing.Point(405, 480);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(92, 26);
            this.label4.TabIndex = 67;
            this.label4.Text = "Hoteles:";
            // 
            // dataGridViewServicioTransporte
            // 
            this.dataGridViewServicioTransporte.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.dataGridViewServicioTransporte.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            dataGridViewCellStyle15.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle15.BackColor = System.Drawing.SystemColors.Control;
            dataGridViewCellStyle15.Font = new System.Drawing.Font("Microsoft Sans Serif", 11F);
            dataGridViewCellStyle15.ForeColor = System.Drawing.SystemColors.WindowText;
            dataGridViewCellStyle15.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle15.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle15.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dataGridViewServicioTransporte.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle15;
            this.dataGridViewServicioTransporte.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridViewServicioTransporte.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.dataGridViewTextBoxColumn10,
            this.dataGridViewTextBoxColumn11,
            this.dataGridViewTextBoxColumn12,
            this.ColumnCantidadTransporte,
            this.ColumnAgregarTransporte});
            this.dataGridViewServicioTransporte.Location = new System.Drawing.Point(409, 692);
            this.dataGridViewServicioTransporte.Name = "dataGridViewServicioTransporte";
            this.dataGridViewServicioTransporte.RowHeadersWidth = 62;
            this.dataGridViewServicioTransporte.RowTemplate.Height = 28;
            this.dataGridViewServicioTransporte.Size = new System.Drawing.Size(578, 66);
            this.dataGridViewServicioTransporte.TabIndex = 65;
            this.dataGridViewServicioTransporte.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dataGridViewServicioTransporte_CellClick);
            // 
            // dataGridViewTextBoxColumn10
            // 
            this.dataGridViewTextBoxColumn10.DataPropertyName = "Nombre";
            this.dataGridViewTextBoxColumn10.HeaderText = "Nombre";
            this.dataGridViewTextBoxColumn10.MinimumWidth = 8;
            this.dataGridViewTextBoxColumn10.Name = "dataGridViewTextBoxColumn10";
            this.dataGridViewTextBoxColumn10.ReadOnly = true;
            // 
            // dataGridViewTextBoxColumn11
            // 
            this.dataGridViewTextBoxColumn11.DataPropertyName = "Destino";
            this.dataGridViewTextBoxColumn11.HeaderText = "Destino";
            this.dataGridViewTextBoxColumn11.MinimumWidth = 8;
            this.dataGridViewTextBoxColumn11.Name = "dataGridViewTextBoxColumn11";
            this.dataGridViewTextBoxColumn11.ReadOnly = true;
            // 
            // dataGridViewTextBoxColumn12
            // 
            this.dataGridViewTextBoxColumn12.DataPropertyName = "Precio";
            this.dataGridViewTextBoxColumn12.HeaderText = "Precio";
            this.dataGridViewTextBoxColumn12.MinimumWidth = 8;
            this.dataGridViewTextBoxColumn12.Name = "dataGridViewTextBoxColumn12";
            this.dataGridViewTextBoxColumn12.ReadOnly = true;
            // 
            // ColumnCantidadTransporte
            // 
            this.ColumnCantidadTransporte.HeaderText = "Cantidad";
            this.ColumnCantidadTransporte.MinimumWidth = 8;
            this.ColumnCantidadTransporte.Name = "ColumnCantidadTransporte";
            // 
            // ColumnAgregarTransporte
            // 
            this.ColumnAgregarTransporte.HeaderText = "Agregar";
            this.ColumnAgregarTransporte.MinimumWidth = 8;
            this.ColumnAgregarTransporte.Name = "ColumnAgregarTransporte";
            this.ColumnAgregarTransporte.ReadOnly = true;
            this.ColumnAgregarTransporte.Text = " ➕";
            this.ColumnAgregarTransporte.UseColumnTextForButtonValue = true;
            // 
            // label3
            // 
            this.label3.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Microsoft Sans Serif", 11F);
            this.label3.Location = new System.Drawing.Point(405, 288);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(85, 26);
            this.label3.TabIndex = 66;
            this.label3.Text = "Vuelos:";
            // 
            // label6
            // 
            this.label6.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.label6.AutoSize = true;
            this.label6.Font = new System.Drawing.Font("Microsoft Sans Serif", 11F);
            this.label6.Location = new System.Drawing.Point(791, 249);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(71, 26);
            this.label6.TabIndex = 69;
            this.label6.Text = "Total: ";
            // 
            // labelTotalPaquete
            // 
            this.labelTotalPaquete.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.labelTotalPaquete.AutoSize = true;
            this.labelTotalPaquete.Font = new System.Drawing.Font("Microsoft Sans Serif", 11F);
            this.labelTotalPaquete.Location = new System.Drawing.Point(856, 250);
            this.labelTotalPaquete.Name = "labelTotalPaquete";
            this.labelTotalPaquete.Size = new System.Drawing.Size(24, 26);
            this.labelTotalPaquete.TabIndex = 70;
            this.labelTotalPaquete.Text = "0";
            // 
            // UserControlPaqueteTuristico
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.labelTotalPaquete);
            this.Controls.Add(this.label6);
            this.Controls.Add(this.dataGridViewServicioVuelo);
            this.Controls.Add(this.label5);
            this.Controls.Add(this.dataGridViewServicioHotel);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.dataGridViewServicioTransporte);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.buttonCancelar);
            this.Controls.Add(this.buttonActualizar);
            this.Controls.Add(this.buttonAgregar);
            this.Controls.Add(this.dataGridViewPaquetesTuristicos);
            this.Controls.Add(this.dataGridViewServiciosIncluye);
            this.Controls.Add(this.textBoxDescripcion);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.textBoxTitulo);
            this.Controls.Add(this.label1);
            this.Name = "UserControlPaqueteTuristico";
            this.Size = new System.Drawing.Size(999, 782);
            this.Load += new System.EventHandler(this.UserControlPaqueteTuristico_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dataGridViewServiciosIncluye)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridViewPaquetesTuristicos)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridViewServicioVuelo)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridViewServicioHotel)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridViewServicioTransporte)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.TextBox textBoxTitulo;
        private System.Windows.Forms.TextBox textBoxDescripcion;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.DataGridView dataGridViewServiciosIncluye;
        private System.Windows.Forms.DataGridView dataGridViewPaquetesTuristicos;
        private System.Windows.Forms.Button buttonAgregar;
        private System.Windows.Forms.Button buttonActualizar;
        private System.Windows.Forms.Button buttonCancelar;
        private System.Windows.Forms.DataGridView dataGridViewServicioVuelo;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.DataGridView dataGridViewServicioHotel;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.DataGridView dataGridViewServicioTransporte;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.DataGridViewTextBoxColumn ColumnDetalle;
        private System.Windows.Forms.DataGridViewTextBoxColumn ColumnPrecio;
        private System.Windows.Forms.DataGridViewTextBoxColumn ColumnCantidad;
        private System.Windows.Forms.DataGridViewTextBoxColumn ColumnTotal;
        private System.Windows.Forms.DataGridViewTextBoxColumn ColumnTipoServicio;
        private System.Windows.Forms.DataGridViewButtonColumn ColumnQuitarServicio;
        private System.Windows.Forms.DataGridViewTextBoxColumn dataGridViewTextBoxColumn4;
        private System.Windows.Forms.DataGridViewTextBoxColumn dataGridViewTextBoxColumn5;
        private System.Windows.Forms.DataGridViewTextBoxColumn dataGridViewTextBoxColumn6;
        private System.Windows.Forms.DataGridViewTextBoxColumn ColumnCantidadVuelo;
        private System.Windows.Forms.DataGridViewButtonColumn ColumnAgregarVuelo;
        private System.Windows.Forms.DataGridViewTextBoxColumn dataGridViewTextBoxColumn7;
        private System.Windows.Forms.DataGridViewTextBoxColumn dataGridViewTextBoxColumn8;
        private System.Windows.Forms.DataGridViewTextBoxColumn dataGridViewTextBoxColumn9;
        private System.Windows.Forms.DataGridViewTextBoxColumn ColumnCantidadHotel;
        private System.Windows.Forms.DataGridViewButtonColumn ColumnAgregarHotel;
        private System.Windows.Forms.DataGridViewTextBoxColumn dataGridViewTextBoxColumn10;
        private System.Windows.Forms.DataGridViewTextBoxColumn dataGridViewTextBoxColumn11;
        private System.Windows.Forms.DataGridViewTextBoxColumn dataGridViewTextBoxColumn12;
        private System.Windows.Forms.DataGridViewTextBoxColumn ColumnCantidadTransporte;
        private System.Windows.Forms.DataGridViewButtonColumn ColumnAgregarTransporte;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.Label labelTotalPaquete;
        private System.Windows.Forms.DataGridViewTextBoxColumn dataGridViewTextBoxColumn1;
        private System.Windows.Forms.DataGridViewTextBoxColumn dataGridViewTextBoxColumn2;
        private System.Windows.Forms.DataGridViewTextBoxColumn ColumnTotalPaquete;
        private System.Windows.Forms.DataGridViewButtonColumn ColumnDesactivar;
    }
}
