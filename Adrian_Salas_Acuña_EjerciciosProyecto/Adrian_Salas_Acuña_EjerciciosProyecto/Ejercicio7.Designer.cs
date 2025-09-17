namespace Adrian_Salas_Acuña_EjerciciosProyecto
{
    partial class Ejercicio7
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
            this.panelPrincipal = new System.Windows.Forms.Panel();
            this.panelResultados = new System.Windows.Forms.Panel();
            this.txtHistorial = new System.Windows.Forms.TextBox();
            this.lblHistorial = new System.Windows.Forms.Label();
            this.panelProceso = new System.Windows.Forms.Panel();
            this.txtResultado = new System.Windows.Forms.TextBox();
            this.lblResultado = new System.Windows.Forms.Label();
            this.txtSegundaEntrada = new System.Windows.Forms.TextBox();
            this.lblSegundaEntrada = new System.Windows.Forms.Label();
            this.panelBotones = new System.Windows.Forms.Panel();
            this.btnLimpiar = new System.Windows.Forms.Button();
            this.btnProcesar = new System.Windows.Forms.Button();
            this.btnAnalizar = new System.Windows.Forms.Button();
            this.panelInfo = new System.Windows.Forms.Panel();
            this.lblConteoVocales = new System.Windows.Forms.Label();
            this.lblTipoVocales = new System.Windows.Forms.Label();
            this.txtPalabra = new System.Windows.Forms.TextBox();
            this.lblPalabra = new System.Windows.Forms.Label();
            this.lblTitulo = new System.Windows.Forms.Label();
            this.panelPrincipal.SuspendLayout();
            this.panelResultados.SuspendLayout();
            this.panelProceso.SuspendLayout();
            this.panelBotones.SuspendLayout();
            this.panelInfo.SuspendLayout();
            this.SuspendLayout();
            // 
            // panelPrincipal
            // 
            this.panelPrincipal.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(240)))), ((int)(((byte)(248)))), ((int)(((byte)(255)))));
            this.panelPrincipal.Controls.Add(this.panelResultados);
            this.panelPrincipal.Controls.Add(this.panelProceso);
            this.panelPrincipal.Controls.Add(this.panelBotones);
            this.panelPrincipal.Controls.Add(this.panelInfo);
            this.panelPrincipal.Controls.Add(this.txtPalabra);
            this.panelPrincipal.Controls.Add(this.lblPalabra);
            this.panelPrincipal.Controls.Add(this.lblTitulo);
            this.panelPrincipal.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panelPrincipal.Location = new System.Drawing.Point(0, 0);
            this.panelPrincipal.Name = "panelPrincipal";
            this.panelPrincipal.Padding = new System.Windows.Forms.Padding(30);
            this.panelPrincipal.Size = new System.Drawing.Size(900, 650);
            this.panelPrincipal.TabIndex = 0;
            // 
            // panelResultados
            // 
            this.panelResultados.BackColor = System.Drawing.Color.White;
            this.panelResultados.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.panelResultados.Controls.Add(this.txtHistorial);
            this.panelResultados.Controls.Add(this.lblHistorial);
            this.panelResultados.Location = new System.Drawing.Point(30, 450);
            this.panelResultados.Name = "panelResultados";
            this.panelResultados.Padding = new System.Windows.Forms.Padding(15);
            this.panelResultados.Size = new System.Drawing.Size(840, 170);
            this.panelResultados.TabIndex = 6;
            // 
            // txtHistorial
            // 
            this.txtHistorial.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(248)))), ((int)(((byte)(249)))), ((int)(((byte)(250)))));
            this.txtHistorial.Font = new System.Drawing.Font("Consolas", 10F);
            this.txtHistorial.Location = new System.Drawing.Point(15, 45);
            this.txtHistorial.Multiline = true;
            this.txtHistorial.Name = "txtHistorial";
            this.txtHistorial.ReadOnly = true;
            this.txtHistorial.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.txtHistorial.Size = new System.Drawing.Size(808, 108);
            this.txtHistorial.TabIndex = 1;
            // 
            // lblHistorial
            // 
            this.lblHistorial.AutoSize = true;
            this.lblHistorial.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.lblHistorial.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(52)))), ((int)(((byte)(58)))), ((int)(((byte)(64)))));
            this.lblHistorial.Location = new System.Drawing.Point(15, 15);
            this.lblHistorial.Name = "lblHistorial";
            this.lblHistorial.Size = new System.Drawing.Size(173, 21);
            this.lblHistorial.TabIndex = 0;
            this.lblHistorial.Text = "Historial de Procesos:";
            // 
            // panelProceso
            // 
            this.panelProceso.BackColor = System.Drawing.Color.White;
            this.panelProceso.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.panelProceso.Controls.Add(this.txtResultado);
            this.panelProceso.Controls.Add(this.lblResultado);
            this.panelProceso.Controls.Add(this.txtSegundaEntrada);
            this.panelProceso.Controls.Add(this.lblSegundaEntrada);
            this.panelProceso.Location = new System.Drawing.Point(30, 280);
            this.panelProceso.Name = "panelProceso";
            this.panelProceso.Padding = new System.Windows.Forms.Padding(15);
            this.panelProceso.Size = new System.Drawing.Size(840, 120);
            this.panelProceso.TabIndex = 5;
            // 
            // txtResultado
            // 
            this.txtResultado.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(230)))), ((int)(((byte)(247)))), ((int)(((byte)(255)))));
            this.txtResultado.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.txtResultado.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(13)))), ((int)(((byte)(110)))), ((int)(((byte)(253)))));
            this.txtResultado.Location = new System.Drawing.Point(420, 75);
            this.txtResultado.Name = "txtResultado";
            this.txtResultado.ReadOnly = true;
            this.txtResultado.Size = new System.Drawing.Size(400, 27);
            this.txtResultado.TabIndex = 3;
            // 
            // lblResultado
            // 
            this.lblResultado.AutoSize = true;
            this.lblResultado.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblResultado.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(13)))), ((int)(((byte)(110)))), ((int)(((byte)(253)))));
            this.lblResultado.Location = new System.Drawing.Point(420, 50);
            this.lblResultado.Name = "lblResultado";
            this.lblResultado.Size = new System.Drawing.Size(79, 19);
            this.lblResultado.TabIndex = 2;
            this.lblResultado.Text = "Resultado:";
            // 
            // txtSegundaEntrada
            // 
            this.txtSegundaEntrada.Font = new System.Drawing.Font("Segoe UI", 11F);
            this.txtSegundaEntrada.Location = new System.Drawing.Point(15, 45);
            this.txtSegundaEntrada.Name = "txtSegundaEntrada";
            this.txtSegundaEntrada.Size = new System.Drawing.Size(380, 27);
            this.txtSegundaEntrada.TabIndex = 1;
            this.txtSegundaEntrada.Visible = false;
            // 
            // lblSegundaEntrada
            // 
            this.lblSegundaEntrada.AutoSize = true;
            this.lblSegundaEntrada.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblSegundaEntrada.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(52)))), ((int)(((byte)(58)))), ((int)(((byte)(64)))));
            this.lblSegundaEntrada.Location = new System.Drawing.Point(15, 15);
            this.lblSegundaEntrada.Name = "lblSegundaEntrada";
            this.lblSegundaEntrada.Size = new System.Drawing.Size(178, 19);
            this.lblSegundaEntrada.TabIndex = 0;
            this.lblSegundaEntrada.Text = "Ingrese segunda entrada:";
            this.lblSegundaEntrada.Visible = false;
            // 
            // panelBotones
            // 
            this.panelBotones.Controls.Add(this.btnLimpiar);
            this.panelBotones.Controls.Add(this.btnProcesar);
            this.panelBotones.Controls.Add(this.btnAnalizar);
            this.panelBotones.Location = new System.Drawing.Point(30, 210);
            this.panelBotones.Name = "panelBotones";
            this.panelBotones.Size = new System.Drawing.Size(840, 60);
            this.panelBotones.TabIndex = 4;
            // 
            // btnLimpiar
            // 
            this.btnLimpiar.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(108)))), ((int)(((byte)(117)))), ((int)(((byte)(125)))));
            this.btnLimpiar.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnLimpiar.FlatAppearance.BorderSize = 0;
            this.btnLimpiar.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnLimpiar.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.btnLimpiar.ForeColor = System.Drawing.Color.White;
            this.btnLimpiar.Location = new System.Drawing.Point(350, 10);
            this.btnLimpiar.Name = "btnLimpiar";
            this.btnLimpiar.Size = new System.Drawing.Size(120, 40);
            this.btnLimpiar.TabIndex = 2;
            this.btnLimpiar.Text = "LIMPIAR TODO";
            this.btnLimpiar.UseVisualStyleBackColor = false;
            this.btnLimpiar.Click += new System.EventHandler(this.BtnLimpiar_Click);
            // 
            // btnProcesar
            // 
            this.btnProcesar.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(167)))), ((int)(((byte)(69)))));
            this.btnProcesar.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnProcesar.Enabled = false;
            this.btnProcesar.FlatAppearance.BorderSize = 0;
            this.btnProcesar.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnProcesar.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.btnProcesar.ForeColor = System.Drawing.Color.White;
            this.btnProcesar.Location = new System.Drawing.Point(180, 10);
            this.btnProcesar.Name = "btnProcesar";
            this.btnProcesar.Size = new System.Drawing.Size(150, 40);
            this.btnProcesar.TabIndex = 1;
            this.btnProcesar.Text = "PROCESAR ENTRADA";
            this.btnProcesar.UseVisualStyleBackColor = false;
            this.btnProcesar.Click += new System.EventHandler(this.BtnProcesar_Click);
            // 
            // btnAnalizar
            // 
            this.btnAnalizar.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(13)))), ((int)(((byte)(110)))), ((int)(((byte)(253)))));
            this.btnAnalizar.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnAnalizar.FlatAppearance.BorderSize = 0;
            this.btnAnalizar.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnAnalizar.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.btnAnalizar.ForeColor = System.Drawing.Color.White;
            this.btnAnalizar.Location = new System.Drawing.Point(20, 10);
            this.btnAnalizar.Name = "btnAnalizar";
            this.btnAnalizar.Size = new System.Drawing.Size(140, 40);
            this.btnAnalizar.TabIndex = 0;
            this.btnAnalizar.Text = "ANALIZAR PALABRA";
            this.btnAnalizar.UseVisualStyleBackColor = false;
            this.btnAnalizar.Click += new System.EventHandler(this.BtnAnalizar_Click);
            // 
            // panelInfo
            // 
            this.panelInfo.BackColor = System.Drawing.Color.White;
            this.panelInfo.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.panelInfo.Controls.Add(this.lblConteoVocales);
            this.panelInfo.Controls.Add(this.lblTipoVocales);
            this.panelInfo.Location = new System.Drawing.Point(450, 120);
            this.panelInfo.Name = "panelInfo";
            this.panelInfo.Padding = new System.Windows.Forms.Padding(20);
            this.panelInfo.Size = new System.Drawing.Size(420, 80);
            this.panelInfo.TabIndex = 3;
            // 
            // lblConteoVocales
            // 
            this.lblConteoVocales.AutoSize = true;
            this.lblConteoVocales.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.lblConteoVocales.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(220)))), ((int)(((byte)(53)))), ((int)(((byte)(69)))));
            this.lblConteoVocales.Location = new System.Drawing.Point(20, 45);
            this.lblConteoVocales.Name = "lblConteoVocales";
            this.lblConteoVocales.Size = new System.Drawing.Size(142, 21);
            this.lblConteoVocales.TabIndex = 1;
            this.lblConteoVocales.Text = "Vocales: 0 (Pares)";
            // 
            // lblTipoVocales
            // 
            this.lblTipoVocales.AutoSize = true;
            this.lblTipoVocales.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblTipoVocales.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(52)))), ((int)(((byte)(58)))), ((int)(((byte)(64)))));
            this.lblTipoVocales.Location = new System.Drawing.Point(20, 15);
            this.lblTipoVocales.Name = "lblTipoVocales";
            this.lblTipoVocales.Size = new System.Drawing.Size(138, 19);
            this.lblTipoVocales.TabIndex = 0;
            this.lblTipoVocales.Text = "Análisis de Vocales:";
            // 
            // txtPalabra
            // 
            this.txtPalabra.Font = new System.Drawing.Font("Segoe UI", 12F);
            this.txtPalabra.Location = new System.Drawing.Point(30, 160);
            this.txtPalabra.Name = "txtPalabra";
            this.txtPalabra.Size = new System.Drawing.Size(400, 29);
            this.txtPalabra.TabIndex = 2;
            this.txtPalabra.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.TxtPalabra_KeyPress);
            // 
            // lblPalabra
            // 
            this.lblPalabra.AutoSize = true;
            this.lblPalabra.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.lblPalabra.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(52)))), ((int)(((byte)(58)))), ((int)(((byte)(64)))));
            this.lblPalabra.Location = new System.Drawing.Point(30, 130);
            this.lblPalabra.Name = "lblPalabra";
            this.lblPalabra.Size = new System.Drawing.Size(195, 20);
            this.lblPalabra.TabIndex = 1;
            this.lblPalabra.Text = "Ingrese una palabra inicial:";
            // 
            // lblTitulo
            // 
            this.lblTitulo.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblTitulo.Font = new System.Drawing.Font("Segoe UI", 18F, System.Drawing.FontStyle.Bold);
            this.lblTitulo.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(13)))), ((int)(((byte)(110)))), ((int)(((byte)(253)))));
            this.lblTitulo.Location = new System.Drawing.Point(30, 30);
            this.lblTitulo.Name = "lblTitulo";
            this.lblTitulo.Size = new System.Drawing.Size(840, 80);
            this.lblTitulo.TabIndex = 0;
            this.lblTitulo.Text = "CONTADOR DE VOCALES Y PROCESADOR DE TEXTO\r\nEjercicio 7 - Análisis Interactivo";
            this.lblTitulo.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.lblTitulo.Click += new System.EventHandler(this.lblTitulo_Click);
            // 
            // Ejercicio7
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(240)))), ((int)(((byte)(248)))), ((int)(((byte)(255)))));
            this.ClientSize = new System.Drawing.Size(900, 650);
            this.Controls.Add(this.panelPrincipal);
            this.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.Name = "Ejercicio7";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Contador de Vocales - Ejercicio 7";
            this.Load += new System.EventHandler(this.Ejercicio7_Load);
            this.panelPrincipal.ResumeLayout(false);
            this.panelPrincipal.PerformLayout();
            this.panelResultados.ResumeLayout(false);
            this.panelResultados.PerformLayout();
            this.panelProceso.ResumeLayout(false);
            this.panelProceso.PerformLayout();
            this.panelBotones.ResumeLayout(false);
            this.panelInfo.ResumeLayout(false);
            this.panelInfo.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel panelPrincipal;
        private System.Windows.Forms.Label lblTitulo;
        private System.Windows.Forms.Label lblPalabra;
        private System.Windows.Forms.TextBox txtPalabra;
        private System.Windows.Forms.Panel panelInfo;
        private System.Windows.Forms.Label lblTipoVocales;
        private System.Windows.Forms.Label lblConteoVocales;
        private System.Windows.Forms.Panel panelBotones;
        private System.Windows.Forms.Button btnAnalizar;
        private System.Windows.Forms.Button btnProcesar;
        private System.Windows.Forms.Button btnLimpiar;
        private System.Windows.Forms.Panel panelProceso;
        private System.Windows.Forms.Label lblSegundaEntrada;
        private System.Windows.Forms.TextBox txtSegundaEntrada;
        private System.Windows.Forms.Label lblResultado;
        private System.Windows.Forms.TextBox txtResultado;
        private System.Windows.Forms.Panel panelResultados;
        private System.Windows.Forms.Label lblHistorial;
        private System.Windows.Forms.TextBox txtHistorial;
    }
}