namespace App2
{
    partial class Form1
    {
        /// <summary>
        /// Variable del diseñador necesaria.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Limpiar los recursos que se estén usando.
        /// </summary>
        /// <param name="disposing">true si los recursos administrados se deben desechar; false en caso contrario.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Código generado por el Diseñador de Windows Forms

        /// <summary>
        /// Método necesario para admitir el Diseñador. No se puede modificar
        /// el contenido de este método con el editor de código.
        /// </summary>
        private void InitializeComponent()
        {
            this.lbTitulo = new System.Windows.Forms.Label();
            this.gbInformacion = new System.Windows.Forms.GroupBox();
            this.btLimpiarDatos = new System.Windows.Forms.Button();
            this.lbSolicitud = new System.Windows.Forms.Label();
            this.lbCuota = new System.Windows.Forms.Label();
            this.lbMontoSolicitado = new System.Windows.Forms.Label();
            this.lbSalarioNeto = new System.Windows.Forms.Label();
            this.lbNameID = new System.Windows.Forms.Label();
            this.cbPlazo = new System.Windows.Forms.ComboBox();
            this.lbPlazo = new System.Windows.Forms.Label();
            this.btSolicitar = new System.Windows.Forms.Button();
            this.tbMonto = new System.Windows.Forms.TextBox();
            this.tbSalario = new System.Windows.Forms.TextBox();
            this.tbName = new System.Windows.Forms.TextBox();
            this.tbID = new System.Windows.Forms.TextBox();
            this.lbMonto = new System.Windows.Forms.Label();
            this.lbSalario = new System.Windows.Forms.Label();
            this.lbName = new System.Windows.Forms.Label();
            this.lbID = new System.Windows.Forms.Label();
            this.gbInformacion.SuspendLayout();
            this.SuspendLayout();
            // 
            // lbTitulo
            // 
            this.lbTitulo.Font = new System.Drawing.Font("Microsoft Sans Serif", 27.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbTitulo.Location = new System.Drawing.Point(234, 9);
            this.lbTitulo.Name = "lbTitulo";
            this.lbTitulo.Size = new System.Drawing.Size(408, 86);
            this.lbTitulo.TabIndex = 0;
            this.lbTitulo.Text = "Charlie David 8-1057-613";
            this.lbTitulo.TextAlign = System.Drawing.ContentAlignment.TopCenter;
            // 
            // gbInformacion
            // 
            this.gbInformacion.Controls.Add(this.btLimpiarDatos);
            this.gbInformacion.Controls.Add(this.lbSolicitud);
            this.gbInformacion.Controls.Add(this.lbCuota);
            this.gbInformacion.Controls.Add(this.lbMontoSolicitado);
            this.gbInformacion.Controls.Add(this.lbSalarioNeto);
            this.gbInformacion.Controls.Add(this.lbNameID);
            this.gbInformacion.Controls.Add(this.cbPlazo);
            this.gbInformacion.Controls.Add(this.lbPlazo);
            this.gbInformacion.Controls.Add(this.btSolicitar);
            this.gbInformacion.Controls.Add(this.tbMonto);
            this.gbInformacion.Controls.Add(this.tbSalario);
            this.gbInformacion.Controls.Add(this.tbName);
            this.gbInformacion.Controls.Add(this.tbID);
            this.gbInformacion.Controls.Add(this.lbMonto);
            this.gbInformacion.Controls.Add(this.lbSalario);
            this.gbInformacion.Controls.Add(this.lbName);
            this.gbInformacion.Controls.Add(this.lbID);
            this.gbInformacion.Font = new System.Drawing.Font("Segoe UI", 20.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.gbInformacion.Location = new System.Drawing.Point(25, 123);
            this.gbInformacion.Name = "gbInformacion";
            this.gbInformacion.Size = new System.Drawing.Size(1049, 457);
            this.gbInformacion.TabIndex = 1;
            this.gbInformacion.TabStop = false;
            this.gbInformacion.Text = "Informacion del solicitante";
            // 
            // btLimpiarDatos
            // 
            this.btLimpiarDatos.BackColor = System.Drawing.Color.Red;
            this.btLimpiarDatos.Font = new System.Drawing.Font("Segoe UI", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btLimpiarDatos.ForeColor = System.Drawing.SystemColors.ControlLightLight;
            this.btLimpiarDatos.Location = new System.Drawing.Point(311, 364);
            this.btLimpiarDatos.Name = "btLimpiarDatos";
            this.btLimpiarDatos.Size = new System.Drawing.Size(170, 56);
            this.btLimpiarDatos.TabIndex = 17;
            this.btLimpiarDatos.Text = "Limpiar Datos";
            this.btLimpiarDatos.UseVisualStyleBackColor = false;
            this.btLimpiarDatos.Click += new System.EventHandler(this.btLimpiarDatos_Click_1);
            // 
            // lbSolicitud
            // 
            this.lbSolicitud.AutoSize = true;
            this.lbSolicitud.Font = new System.Drawing.Font("Segoe UI", 15.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbSolicitud.Location = new System.Drawing.Point(654, 347);
            this.lbSolicitud.Name = "lbSolicitud";
            this.lbSolicitud.Size = new System.Drawing.Size(0, 30);
            this.lbSolicitud.TabIndex = 16;
            // 
            // lbCuota
            // 
            this.lbCuota.Font = new System.Drawing.Font("Segoe UI", 15.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbCuota.Location = new System.Drawing.Point(654, 230);
            this.lbCuota.Name = "lbCuota";
            this.lbCuota.Size = new System.Drawing.Size(301, 99);
            this.lbCuota.TabIndex = 15;
            // 
            // lbMontoSolicitado
            // 
            this.lbMontoSolicitado.AutoSize = true;
            this.lbMontoSolicitado.Font = new System.Drawing.Font("Segoe UI", 15.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbMontoSolicitado.Location = new System.Drawing.Point(654, 180);
            this.lbMontoSolicitado.Name = "lbMontoSolicitado";
            this.lbMontoSolicitado.Size = new System.Drawing.Size(0, 30);
            this.lbMontoSolicitado.TabIndex = 14;
            // 
            // lbSalarioNeto
            // 
            this.lbSalarioNeto.AutoSize = true;
            this.lbSalarioNeto.Font = new System.Drawing.Font("Segoe UI", 15.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbSalarioNeto.Location = new System.Drawing.Point(654, 110);
            this.lbSalarioNeto.Name = "lbSalarioNeto";
            this.lbSalarioNeto.Size = new System.Drawing.Size(0, 30);
            this.lbSalarioNeto.TabIndex = 13;
            // 
            // lbNameID
            // 
            this.lbNameID.AutoSize = true;
            this.lbNameID.Font = new System.Drawing.Font("Segoe UI", 15.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbNameID.Location = new System.Drawing.Point(654, 39);
            this.lbNameID.Name = "lbNameID";
            this.lbNameID.Size = new System.Drawing.Size(0, 30);
            this.lbNameID.TabIndex = 12;
            // 
            // cbPlazo
            // 
            this.cbPlazo.Font = new System.Drawing.Font("Segoe UI", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cbPlazo.FormattingEnabled = true;
            this.cbPlazo.Items.AddRange(new object[] {
            "12 meses",
            "24 meses",
            "36 meses"});
            this.cbPlazo.Location = new System.Drawing.Point(125, 277);
            this.cbPlazo.Name = "cbPlazo";
            this.cbPlazo.Size = new System.Drawing.Size(147, 33);
            this.cbPlazo.TabIndex = 11;
            this.cbPlazo.SelectedIndexChanged += new System.EventHandler(this.cbPlazo_SelectedIndexChanged_1);
            // 
            // lbPlazo
            // 
            this.lbPlazo.AutoSize = true;
            this.lbPlazo.Font = new System.Drawing.Font("Segoe UI", 15.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbPlazo.Location = new System.Drawing.Point(47, 277);
            this.lbPlazo.Name = "lbPlazo";
            this.lbPlazo.Size = new System.Drawing.Size(72, 30);
            this.lbPlazo.TabIndex = 10;
            this.lbPlazo.Text = "Plazo:";
            // 
            // btSolicitar
            // 
            this.btSolicitar.BackColor = System.Drawing.SystemColors.MenuHighlight;
            this.btSolicitar.Font = new System.Drawing.Font("Segoe UI", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btSolicitar.ForeColor = System.Drawing.SystemColors.ControlLightLight;
            this.btSolicitar.Location = new System.Drawing.Point(52, 364);
            this.btSolicitar.Name = "btSolicitar";
            this.btSolicitar.Size = new System.Drawing.Size(137, 56);
            this.btSolicitar.TabIndex = 9;
            this.btSolicitar.Text = "Solicitar";
            this.btSolicitar.UseVisualStyleBackColor = false;
            this.btSolicitar.Click += new System.EventHandler(this.btSolicitar_Click);
            // 
            // tbMonto
            // 
            this.tbMonto.Font = new System.Drawing.Font("Segoe UI Semibold", 15.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.tbMonto.Location = new System.Drawing.Point(363, 217);
            this.tbMonto.Name = "tbMonto";
            this.tbMonto.Size = new System.Drawing.Size(242, 35);
            this.tbMonto.TabIndex = 7;
            this.tbMonto.TextChanged += new System.EventHandler(this.tbMonto_TextChanged_1);
            // 
            // tbSalario
            // 
            this.tbSalario.Font = new System.Drawing.Font("Segoe UI Semibold", 15.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.tbSalario.Location = new System.Drawing.Point(311, 166);
            this.tbSalario.Name = "tbSalario";
            this.tbSalario.Size = new System.Drawing.Size(242, 35);
            this.tbSalario.TabIndex = 6;
            this.tbSalario.TextChanged += new System.EventHandler(this.tbSalario_TextChanged_1);
            // 
            // tbName
            // 
            this.tbName.Font = new System.Drawing.Font("Segoe UI Semibold", 15.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.tbName.Location = new System.Drawing.Point(278, 115);
            this.tbName.Name = "tbName";
            this.tbName.Size = new System.Drawing.Size(242, 35);
            this.tbName.TabIndex = 5;
            this.tbName.TextChanged += new System.EventHandler(this.tbName_TextChanged_1);
            // 
            // tbID
            // 
            this.tbID.Font = new System.Drawing.Font("Segoe UI Semibold", 15.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.tbID.Location = new System.Drawing.Point(126, 64);
            this.tbID.Name = "tbID";
            this.tbID.Size = new System.Drawing.Size(242, 35);
            this.tbID.TabIndex = 4;
            this.tbID.TextChanged += new System.EventHandler(this.tbID_TextChanged_1);
            // 
            // lbMonto
            // 
            this.lbMonto.AutoSize = true;
            this.lbMonto.Font = new System.Drawing.Font("Segoe UI", 15.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbMonto.Location = new System.Drawing.Point(47, 220);
            this.lbMonto.Name = "lbMonto";
            this.lbMonto.Size = new System.Drawing.Size(279, 30);
            this.lbMonto.TabIndex = 3;
            this.lbMonto.Text = "Monto solicitado a prestar:";
            // 
            // lbSalario
            // 
            this.lbSalario.AutoSize = true;
            this.lbSalario.Font = new System.Drawing.Font("Segoe UI", 15.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbSalario.Location = new System.Drawing.Point(47, 166);
            this.lbSalario.Name = "lbSalario";
            this.lbSalario.Size = new System.Drawing.Size(225, 30);
            this.lbSalario.TabIndex = 2;
            this.lbSalario.Text = "Salario mensual neto:";
            // 
            // lbName
            // 
            this.lbName.AutoSize = true;
            this.lbName.Font = new System.Drawing.Font("Segoe UI", 15.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbName.Location = new System.Drawing.Point(47, 115);
            this.lbName.Name = "lbName";
            this.lbName.Size = new System.Drawing.Size(199, 30);
            this.lbName.TabIndex = 1;
            this.lbName.Text = "Nombre completo:";
            // 
            // lbID
            // 
            this.lbID.AutoSize = true;
            this.lbID.Font = new System.Drawing.Font("Segoe UI", 15.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbID.Location = new System.Drawing.Point(47, 64);
            this.lbID.Name = "lbID";
            this.lbID.Size = new System.Drawing.Size(41, 30);
            this.lbID.TabIndex = 0;
            this.lbID.Text = "ID:";
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1098, 620);
            this.Controls.Add(this.gbInformacion);
            this.Controls.Add(this.lbTitulo);
            this.Name = "Form1";
            this.Text = "Form1";
            this.gbInformacion.ResumeLayout(false);
            this.gbInformacion.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Label lbTitulo;
        private System.Windows.Forms.GroupBox gbInformacion;
        private System.Windows.Forms.Label lbMonto;
        private System.Windows.Forms.Label lbSalario;
        private System.Windows.Forms.Label lbName;
        private System.Windows.Forms.Label lbID;
        private System.Windows.Forms.TextBox tbMonto;
        private System.Windows.Forms.TextBox tbSalario;
        private System.Windows.Forms.TextBox tbName;
        private System.Windows.Forms.TextBox tbID;
        private System.Windows.Forms.Button btSolicitar;
        private System.Windows.Forms.ComboBox cbPlazo;
        private System.Windows.Forms.Label lbPlazo;
        private System.Windows.Forms.Label lbSolicitud;
        private System.Windows.Forms.Label lbCuota;
        private System.Windows.Forms.Label lbMontoSolicitado;
        private System.Windows.Forms.Label lbSalarioNeto;
        private System.Windows.Forms.Label lbNameID;
        private System.Windows.Forms.Button btLimpiarDatos;
    }
}

