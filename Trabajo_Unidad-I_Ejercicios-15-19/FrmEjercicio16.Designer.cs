namespace Trabajo_Unidad_I_Ejercicios_15_19
{
    partial class FrmEjercicio16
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
            this.btnReservarAsiento = new System.Windows.Forms.Button();
            this.btnCancelarReserva = new System.Windows.Forms.Button();
            this.btnCambiarAsiento = new System.Windows.Forms.Button();
            this.btnMostrarEstado = new System.Windows.Forms.Button();
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.lblOcupados = new System.Windows.Forms.Label();
            this.lblLibres = new System.Windows.Forms.Label();
            this.lblPorcentaje = new System.Windows.Forms.Label();
            this.lblEstado = new System.Windows.Forms.Label();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.label5 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.btnEjercicio17 = new System.Windows.Forms.Button();
            this.groupBox1.SuspendLayout();
            this.SuspendLayout();
            // 
            // btnReservarAsiento
            // 
            this.btnReservarAsiento.Location = new System.Drawing.Point(175, 334);
            this.btnReservarAsiento.Name = "btnReservarAsiento";
            this.btnReservarAsiento.Size = new System.Drawing.Size(75, 40);
            this.btnReservarAsiento.TabIndex = 0;
            this.btnReservarAsiento.Text = "Reservar Asiento";
            this.btnReservarAsiento.UseVisualStyleBackColor = true;
            this.btnReservarAsiento.Click += new System.EventHandler(this.btnReservarAsiento_Click);
            // 
            // btnCancelarReserva
            // 
            this.btnCancelarReserva.Location = new System.Drawing.Point(285, 334);
            this.btnCancelarReserva.Name = "btnCancelarReserva";
            this.btnCancelarReserva.Size = new System.Drawing.Size(75, 40);
            this.btnCancelarReserva.TabIndex = 1;
            this.btnCancelarReserva.Text = "Cancelar Reserva";
            this.btnCancelarReserva.UseVisualStyleBackColor = true;
            this.btnCancelarReserva.Click += new System.EventHandler(this.btnCancelarReserva_Click);
            // 
            // btnCambiarAsiento
            // 
            this.btnCambiarAsiento.Location = new System.Drawing.Point(395, 334);
            this.btnCambiarAsiento.Name = "btnCambiarAsiento";
            this.btnCambiarAsiento.Size = new System.Drawing.Size(75, 40);
            this.btnCambiarAsiento.TabIndex = 2;
            this.btnCambiarAsiento.Text = "Cambiar Asiento";
            this.btnCambiarAsiento.UseVisualStyleBackColor = true;
            this.btnCambiarAsiento.Click += new System.EventHandler(this.btnCambiarAsiento_Click);
            // 
            // btnMostrarEstado
            // 
            this.btnMostrarEstado.Location = new System.Drawing.Point(513, 334);
            this.btnMostrarEstado.Name = "btnMostrarEstado";
            this.btnMostrarEstado.Size = new System.Drawing.Size(75, 40);
            this.btnMostrarEstado.TabIndex = 3;
            this.btnMostrarEstado.Text = "Mostrar Estado";
            this.btnMostrarEstado.UseVisualStyleBackColor = true;
            this.btnMostrarEstado.Click += new System.EventHandler(this.btnMostrarEstado_Click);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 18F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(197, 22);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(391, 29);
            this.label1.TabIndex = 4;
            this.label1.Text = "Sistema de Reserva de Asientos";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(90, 86);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(94, 13);
            this.label2.TabIndex = 5;
            this.label2.Text = "Asientos del Avión";
            // 
            // lblOcupados
            // 
            this.lblOcupados.AutoSize = true;
            this.lblOcupados.Location = new System.Drawing.Point(123, 149);
            this.lblOcupados.Name = "lblOcupados";
            this.lblOcupados.Size = new System.Drawing.Size(109, 13);
            this.lblOcupados.TabIndex = 6;
            this.lblOcupados.Text = "Asientos ocupados: 0";
            // 
            // lblLibres
            // 
            this.lblLibres.AutoSize = true;
            this.lblLibres.Location = new System.Drawing.Point(126, 190);
            this.lblLibres.Name = "lblLibres";
            this.lblLibres.Size = new System.Drawing.Size(92, 13);
            this.lblLibres.TabIndex = 7;
            this.lblLibres.Text = "Asientos libres: 75";
            // 
            // lblPorcentaje
            // 
            this.lblPorcentaje.AutoSize = true;
            this.lblPorcentaje.Location = new System.Drawing.Point(126, 232);
            this.lblPorcentaje.Name = "lblPorcentaje";
            this.lblPorcentaje.Size = new System.Drawing.Size(88, 13);
            this.lblPorcentaje.TabIndex = 8;
            this.lblPorcentaje.Text = "Ocupación: 0.0%";
            // 
            // lblEstado
            // 
            this.lblEstado.AutoSize = true;
            this.lblEstado.Location = new System.Drawing.Point(126, 271);
            this.lblEstado.Name = "lblEstado";
            this.lblEstado.Size = new System.Drawing.Size(86, 13);
            this.lblEstado.TabIndex = 9;
            this.lblEstado.Text = "Listo para operar";
            // 
            // groupBox1
            // 
            this.groupBox1.Controls.Add(this.label5);
            this.groupBox1.Controls.Add(this.label4);
            this.groupBox1.Controls.Add(this.label3);
            this.groupBox1.Location = new System.Drawing.Point(439, 129);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(216, 133);
            this.groupBox1.TabIndex = 10;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "Leyenda";
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Location = new System.Drawing.Point(47, 103);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(120, 13);
            this.label5.TabIndex = 2;
            this.label5.Text = "Amarillo = Seleccionado";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(50, 60);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(85, 13);
            this.label4.TabIndex = 1;
            this.label4.Text = "Rojo = Ocupado";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(47, 20);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(70, 13);
            this.label3.TabIndex = 0;
            this.label3.Text = "Verde = Libre";
            // 
            // btnEjercicio17
            // 
            this.btnEjercicio17.Location = new System.Drawing.Point(713, 12);
            this.btnEjercicio17.Name = "btnEjercicio17";
            this.btnEjercicio17.Size = new System.Drawing.Size(75, 23);
            this.btnEjercicio17.TabIndex = 11;
            this.btnEjercicio17.Text = "Ejercicio17";
            this.btnEjercicio17.UseVisualStyleBackColor = true;
            this.btnEjercicio17.Click += new System.EventHandler(this.btnEjercicio17_Click);
            // 
            // FrmEjercicio16
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.btnEjercicio17);
            this.Controls.Add(this.groupBox1);
            this.Controls.Add(this.lblEstado);
            this.Controls.Add(this.lblPorcentaje);
            this.Controls.Add(this.lblLibres);
            this.Controls.Add(this.lblOcupados);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.btnMostrarEstado);
            this.Controls.Add(this.btnCambiarAsiento);
            this.Controls.Add(this.btnCancelarReserva);
            this.Controls.Add(this.btnReservarAsiento);
            this.Name = "FrmEjercicio16";
            this.Text = "FrmEjercicio16";
            this.Load += new System.EventHandler(this.FrmEjercicio16_Load);
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Button btnReservarAsiento;
        private System.Windows.Forms.Button btnCancelarReserva;
        private System.Windows.Forms.Button btnCambiarAsiento;
        private System.Windows.Forms.Button btnMostrarEstado;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label lblOcupados;
        private System.Windows.Forms.Label lblLibres;
        private System.Windows.Forms.Label lblPorcentaje;
        private System.Windows.Forms.Label lblEstado;
        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Button btnEjercicio17;
    }
}