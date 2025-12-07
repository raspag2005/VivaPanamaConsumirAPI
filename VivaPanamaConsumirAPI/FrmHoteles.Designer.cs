namespace VivaPanamaConsumirAPI
{
    partial class FrmHoteles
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
            this.picVivaPanama = new System.Windows.Forms.PictureBox();
            this.txtTitulo = new System.Windows.Forms.Label();
            this.grpAccion = new System.Windows.Forms.GroupBox();
            this.rdbEliminar = new System.Windows.Forms.RadioButton();
            this.rdbAgregar = new System.Windows.Forms.RadioButton();
            this.grpAgregar = new System.Windows.Forms.GroupBox();
            this.btnRegistrar = new System.Windows.Forms.Button();
            this.txtTelefono = new System.Windows.Forms.TextBox();
            this.lblTelefono = new System.Windows.Forms.Label();
            this.txtProvincia = new System.Windows.Forms.TextBox();
            this.lblProvincia = new System.Windows.Forms.Label();
            this.numCalif = new System.Windows.Forms.NumericUpDown();
            this.numPrecio = new System.Windows.Forms.NumericUpDown();
            this.txtServicios = new System.Windows.Forms.TextBox();
            this.lblServicios = new System.Windows.Forms.Label();
            this.lblCalif = new System.Windows.Forms.Label();
            this.lblPrecio = new System.Windows.Forms.Label();
            this.txtDesc = new System.Windows.Forms.TextBox();
            this.lblDesc = new System.Windows.Forms.Label();
            this.txtNombre = new System.Windows.Forms.TextBox();
            this.lblNombre = new System.Windows.Forms.Label();
            this.lblResultado = new System.Windows.Forms.Label();
            this.grpEliminar = new System.Windows.Forms.GroupBox();
            this.dgvHoteles = new System.Windows.Forms.DataGridView();
            this.lblExplicacion = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.picVivaPanama)).BeginInit();
            this.grpAccion.SuspendLayout();
            this.grpAgregar.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numCalif)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numPrecio)).BeginInit();
            this.grpEliminar.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvHoteles)).BeginInit();
            this.SuspendLayout();
            // 
            // picVivaPanama
            // 
            this.picVivaPanama.Image = global::VivaPanamaConsumirAPI.Properties.Resources._2edb9356_0735_4662_b440_db69f7f375bb_Cropped;
            this.picVivaPanama.Location = new System.Drawing.Point(12, 12);
            this.picVivaPanama.Name = "picVivaPanama";
            this.picVivaPanama.Size = new System.Drawing.Size(135, 135);
            this.picVivaPanama.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.picVivaPanama.TabIndex = 0;
            this.picVivaPanama.TabStop = false;
            // 
            // txtTitulo
            // 
            this.txtTitulo.AutoSize = true;
            this.txtTitulo.Font = new System.Drawing.Font("Comic Sans MS", 21.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtTitulo.Location = new System.Drawing.Point(262, 12);
            this.txtTitulo.Name = "txtTitulo";
            this.txtTitulo.Size = new System.Drawing.Size(299, 40);
            this.txtTitulo.TabIndex = 1;
            this.txtTitulo.Text = "Administrar Hoteles";
            // 
            // grpAccion
            // 
            this.grpAccion.Controls.Add(this.rdbEliminar);
            this.grpAccion.Controls.Add(this.rdbAgregar);
            this.grpAccion.Font = new System.Drawing.Font("Comic Sans MS", 12F, System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.grpAccion.Location = new System.Drawing.Point(176, 55);
            this.grpAccion.Name = "grpAccion";
            this.grpAccion.Size = new System.Drawing.Size(482, 92);
            this.grpAccion.TabIndex = 2;
            this.grpAccion.TabStop = false;
            this.grpAccion.Text = "Seleccionar Acción";
            // 
            // rdbEliminar
            // 
            this.rdbEliminar.AutoSize = true;
            this.rdbEliminar.Font = new System.Drawing.Font("Comic Sans MS", 18F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.rdbEliminar.Location = new System.Drawing.Point(282, 29);
            this.rdbEliminar.Name = "rdbEliminar";
            this.rdbEliminar.Size = new System.Drawing.Size(126, 39);
            this.rdbEliminar.TabIndex = 1;
            this.rdbEliminar.TabStop = true;
            this.rdbEliminar.Text = "Eliminar";
            this.rdbEliminar.UseVisualStyleBackColor = true;
            this.rdbEliminar.CheckedChanged += new System.EventHandler(this.rdbEliminar_CheckedChanged);
            // 
            // rdbAgregar
            // 
            this.rdbAgregar.AutoSize = true;
            this.rdbAgregar.Font = new System.Drawing.Font("Comic Sans MS", 18F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.rdbAgregar.Location = new System.Drawing.Point(54, 29);
            this.rdbAgregar.Name = "rdbAgregar";
            this.rdbAgregar.Size = new System.Drawing.Size(127, 39);
            this.rdbAgregar.TabIndex = 0;
            this.rdbAgregar.TabStop = true;
            this.rdbAgregar.Text = "Agregar";
            this.rdbAgregar.UseVisualStyleBackColor = true;
            this.rdbAgregar.CheckedChanged += new System.EventHandler(this.rdbAgregar_CheckedChanged);
            // 
            // grpAgregar
            // 
            this.grpAgregar.Controls.Add(this.btnRegistrar);
            this.grpAgregar.Controls.Add(this.txtTelefono);
            this.grpAgregar.Controls.Add(this.lblTelefono);
            this.grpAgregar.Controls.Add(this.txtProvincia);
            this.grpAgregar.Controls.Add(this.lblProvincia);
            this.grpAgregar.Controls.Add(this.numCalif);
            this.grpAgregar.Controls.Add(this.numPrecio);
            this.grpAgregar.Controls.Add(this.txtServicios);
            this.grpAgregar.Controls.Add(this.lblServicios);
            this.grpAgregar.Controls.Add(this.lblCalif);
            this.grpAgregar.Controls.Add(this.lblPrecio);
            this.grpAgregar.Controls.Add(this.txtDesc);
            this.grpAgregar.Controls.Add(this.lblDesc);
            this.grpAgregar.Controls.Add(this.txtNombre);
            this.grpAgregar.Controls.Add(this.lblNombre);
            this.grpAgregar.Location = new System.Drawing.Point(65, 153);
            this.grpAgregar.Name = "grpAgregar";
            this.grpAgregar.Size = new System.Drawing.Size(655, 274);
            this.grpAgregar.TabIndex = 3;
            this.grpAgregar.TabStop = false;
            this.grpAgregar.Text = "Agregar";
            this.grpAgregar.Visible = false;
            // 
            // btnRegistrar
            // 
            this.btnRegistrar.Font = new System.Drawing.Font("Comic Sans MS", 15.75F, System.Drawing.FontStyle.Bold);
            this.btnRegistrar.Location = new System.Drawing.Point(411, 219);
            this.btnRegistrar.Name = "btnRegistrar";
            this.btnRegistrar.Size = new System.Drawing.Size(150, 42);
            this.btnRegistrar.TabIndex = 16;
            this.btnRegistrar.Text = "Agregar";
            this.btnRegistrar.UseVisualStyleBackColor = true;
            this.btnRegistrar.Click += new System.EventHandler(this.btnRegistrar_Click);
            // 
            // txtTelefono
            // 
            this.txtTelefono.Font = new System.Drawing.Font("Microsoft Sans Serif", 15.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtTelefono.Location = new System.Drawing.Point(121, 225);
            this.txtTelefono.Name = "txtTelefono";
            this.txtTelefono.Size = new System.Drawing.Size(215, 31);
            this.txtTelefono.TabIndex = 15;
            // 
            // lblTelefono
            // 
            this.lblTelefono.AutoSize = true;
            this.lblTelefono.Font = new System.Drawing.Font("Comic Sans MS", 15.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTelefono.Location = new System.Drawing.Point(14, 227);
            this.lblTelefono.Name = "lblTelefono";
            this.lblTelefono.Size = new System.Drawing.Size(102, 30);
            this.lblTelefono.TabIndex = 14;
            this.lblTelefono.Text = "Telefono";
            // 
            // txtProvincia
            // 
            this.txtProvincia.Font = new System.Drawing.Font("Microsoft Sans Serif", 15.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtProvincia.Location = new System.Drawing.Point(121, 56);
            this.txtProvincia.Name = "txtProvincia";
            this.txtProvincia.Size = new System.Drawing.Size(215, 31);
            this.txtProvincia.TabIndex = 13;
            // 
            // lblProvincia
            // 
            this.lblProvincia.AutoSize = true;
            this.lblProvincia.Font = new System.Drawing.Font("Comic Sans MS", 15.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblProvincia.Location = new System.Drawing.Point(14, 58);
            this.lblProvincia.Name = "lblProvincia";
            this.lblProvincia.Size = new System.Drawing.Size(101, 30);
            this.lblProvincia.TabIndex = 12;
            this.lblProvincia.Text = "Provincia";
            // 
            // numCalif
            // 
            this.numCalif.DecimalPlaces = 1;
            this.numCalif.Font = new System.Drawing.Font("Microsoft Sans Serif", 15.75F);
            this.numCalif.Increment = new decimal(new int[] {
            5,
            0,
            0,
            65536});
            this.numCalif.Location = new System.Drawing.Point(595, 19);
            this.numCalif.Maximum = new decimal(new int[] {
            5,
            0,
            0,
            0});
            this.numCalif.Name = "numCalif";
            this.numCalif.Size = new System.Drawing.Size(54, 31);
            this.numCalif.TabIndex = 11;
            this.numCalif.ValueChanged += new System.EventHandler(this.numCalif_ValueChanged);
            // 
            // numPrecio
            // 
            this.numPrecio.DecimalPlaces = 2;
            this.numPrecio.Font = new System.Drawing.Font("Microsoft Sans Serif", 15.75F);
            this.numPrecio.Location = new System.Drawing.Point(535, 56);
            this.numPrecio.Maximum = new decimal(new int[] {
            100000,
            0,
            0,
            0});
            this.numPrecio.Name = "numPrecio";
            this.numPrecio.Size = new System.Drawing.Size(114, 31);
            this.numPrecio.TabIndex = 10;
            this.numPrecio.ValueChanged += new System.EventHandler(this.numPrecio_ValueChanged);
            // 
            // txtServicios
            // 
            this.txtServicios.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtServicios.Location = new System.Drawing.Point(335, 126);
            this.txtServicios.Multiline = true;
            this.txtServicios.Name = "txtServicios";
            this.txtServicios.Size = new System.Drawing.Size(314, 83);
            this.txtServicios.TabIndex = 9;
            // 
            // lblServicios
            // 
            this.lblServicios.AutoSize = true;
            this.lblServicios.Font = new System.Drawing.Font("Comic Sans MS", 15.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblServicios.Location = new System.Drawing.Point(436, 93);
            this.lblServicios.Name = "lblServicios";
            this.lblServicios.Size = new System.Drawing.Size(104, 30);
            this.lblServicios.TabIndex = 8;
            this.lblServicios.Text = "Servicios";
            // 
            // lblCalif
            // 
            this.lblCalif.AutoSize = true;
            this.lblCalif.Font = new System.Drawing.Font("Comic Sans MS", 15.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblCalif.Location = new System.Drawing.Point(462, 19);
            this.lblCalif.Name = "lblCalif";
            this.lblCalif.Size = new System.Drawing.Size(129, 30);
            this.lblCalif.TabIndex = 6;
            this.lblCalif.Text = "Calificación";
            // 
            // lblPrecio
            // 
            this.lblPrecio.AutoSize = true;
            this.lblPrecio.Font = new System.Drawing.Font("Comic Sans MS", 15.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblPrecio.Location = new System.Drawing.Point(342, 56);
            this.lblPrecio.Name = "lblPrecio";
            this.lblPrecio.Size = new System.Drawing.Size(187, 30);
            this.lblPrecio.TabIndex = 4;
            this.lblPrecio.Text = "Precio por Noche";
            // 
            // txtDesc
            // 
            this.txtDesc.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtDesc.Location = new System.Drawing.Point(6, 126);
            this.txtDesc.Multiline = true;
            this.txtDesc.Name = "txtDesc";
            this.txtDesc.Size = new System.Drawing.Size(323, 83);
            this.txtDesc.TabIndex = 3;
            // 
            // lblDesc
            // 
            this.lblDesc.AutoSize = true;
            this.lblDesc.Font = new System.Drawing.Font("Comic Sans MS", 15.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblDesc.Location = new System.Drawing.Point(106, 93);
            this.lblDesc.Name = "lblDesc";
            this.lblDesc.Size = new System.Drawing.Size(127, 30);
            this.lblDesc.TabIndex = 2;
            this.lblDesc.Text = "Descripción";
            // 
            // txtNombre
            // 
            this.txtNombre.Font = new System.Drawing.Font("Microsoft Sans Serif", 15.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtNombre.Location = new System.Drawing.Point(111, 19);
            this.txtNombre.Name = "txtNombre";
            this.txtNombre.Size = new System.Drawing.Size(345, 31);
            this.txtNombre.TabIndex = 1;
            // 
            // lblNombre
            // 
            this.lblNombre.AutoSize = true;
            this.lblNombre.Font = new System.Drawing.Font("Comic Sans MS", 15.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblNombre.Location = new System.Drawing.Point(14, 20);
            this.lblNombre.Name = "lblNombre";
            this.lblNombre.Size = new System.Drawing.Size(91, 30);
            this.lblNombre.TabIndex = 0;
            this.lblNombre.Text = "Nombre";
            // 
            // lblResultado
            // 
            this.lblResultado.AutoSize = true;
            this.lblResultado.Font = new System.Drawing.Font("Comic Sans MS", 15.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblResultado.Location = new System.Drawing.Point(339, 432);
            this.lblResultado.Name = "lblResultado";
            this.lblResultado.Size = new System.Drawing.Size(134, 30);
            this.lblResultado.TabIndex = 17;
            this.lblResultado.Text = "lblResultado";
            this.lblResultado.Visible = false;
            // 
            // grpEliminar
            // 
            this.grpEliminar.Controls.Add(this.lblExplicacion);
            this.grpEliminar.Controls.Add(this.dgvHoteles);
            this.grpEliminar.Location = new System.Drawing.Point(49, 155);
            this.grpEliminar.Name = "grpEliminar";
            this.grpEliminar.Size = new System.Drawing.Size(692, 274);
            this.grpEliminar.TabIndex = 17;
            this.grpEliminar.TabStop = false;
            this.grpEliminar.Text = "Eliminar";
            this.grpEliminar.Visible = false;
            // 
            // dgvHoteles
            // 
            this.dgvHoteles.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvHoteles.Location = new System.Drawing.Point(16, 49);
            this.dgvHoteles.MultiSelect = false;
            this.dgvHoteles.Name = "dgvHoteles";
            this.dgvHoteles.ReadOnly = true;
            this.dgvHoteles.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvHoteles.Size = new System.Drawing.Size(655, 205);
            this.dgvHoteles.TabIndex = 0;
            this.dgvHoteles.DoubleClick += new System.EventHandler(this.dgvHoteles_DoubleClick);
            // 
            // lblExplicacion
            // 
            this.lblExplicacion.AutoSize = true;
            this.lblExplicacion.Font = new System.Drawing.Font("Comic Sans MS", 15.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblExplicacion.Location = new System.Drawing.Point(108, 14);
            this.lblExplicacion.Name = "lblExplicacion";
            this.lblExplicacion.Size = new System.Drawing.Size(479, 30);
            this.lblExplicacion.TabIndex = 18;
            this.lblExplicacion.Text = "Haz doble click en un registro para eliminarlo";
            // 
            // FrmHoteles
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.SystemColors.Info;
            this.ClientSize = new System.Drawing.Size(800, 471);
            this.Controls.Add(this.grpEliminar);
            this.Controls.Add(this.lblResultado);
            this.Controls.Add(this.grpAgregar);
            this.Controls.Add(this.grpAccion);
            this.Controls.Add(this.txtTitulo);
            this.Controls.Add(this.picVivaPanama);
            this.Name = "FrmHoteles";
            this.Text = "Hoteles";
            ((System.ComponentModel.ISupportInitialize)(this.picVivaPanama)).EndInit();
            this.grpAccion.ResumeLayout(false);
            this.grpAccion.PerformLayout();
            this.grpAgregar.ResumeLayout(false);
            this.grpAgregar.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numCalif)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numPrecio)).EndInit();
            this.grpEliminar.ResumeLayout(false);
            this.grpEliminar.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvHoteles)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.PictureBox picVivaPanama;
        private System.Windows.Forms.Label txtTitulo;
        private System.Windows.Forms.GroupBox grpAccion;
        private System.Windows.Forms.RadioButton rdbEliminar;
        private System.Windows.Forms.RadioButton rdbAgregar;
        private System.Windows.Forms.GroupBox grpAgregar;
        private System.Windows.Forms.TextBox txtNombre;
        private System.Windows.Forms.Label lblNombre;
        private System.Windows.Forms.NumericUpDown numCalif;
        private System.Windows.Forms.NumericUpDown numPrecio;
        private System.Windows.Forms.TextBox txtServicios;
        private System.Windows.Forms.Label lblServicios;
        private System.Windows.Forms.Label lblCalif;
        private System.Windows.Forms.Label lblPrecio;
        private System.Windows.Forms.TextBox txtDesc;
        private System.Windows.Forms.Label lblDesc;
        private System.Windows.Forms.TextBox txtProvincia;
        private System.Windows.Forms.Label lblProvincia;
        private System.Windows.Forms.Button btnRegistrar;
        private System.Windows.Forms.TextBox txtTelefono;
        private System.Windows.Forms.Label lblTelefono;
        private System.Windows.Forms.Label lblResultado;
        private System.Windows.Forms.GroupBox grpEliminar;
        private System.Windows.Forms.Label lblExplicacion;
        private System.Windows.Forms.DataGridView dgvHoteles;
    }
}