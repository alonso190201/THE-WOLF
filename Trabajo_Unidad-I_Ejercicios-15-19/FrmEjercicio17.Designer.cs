namespace Trabajo_Unidad_I_Ejercicios_15_19
{
    partial class FrmEjercicio17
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
            this.btnCrearMatriz = new System.Windows.Forms.Button();
            this.TxtCelda = new System.Windows.Forms.TextBox();
            this.label1 = new System.Windows.Forms.Label();
            this.btnLlenarMatriz = new System.Windows.Forms.Button();
            this.btnBuscarNumero = new System.Windows.Forms.Button();
            this.btnLimpiarBusqueda = new System.Windows.Forms.Button();
            this.btnMostrarMatriz = new System.Windows.Forms.Button();
            this.label2 = new System.Windows.Forms.Label();
            this.txtColumnas = new System.Windows.Forms.TextBox();
            this.txtFilas = new System.Windows.Forms.TextBox();
            this.label3 = new System.Windows.Forms.Label();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.groupBox2 = new System.Windows.Forms.GroupBox();
            this.txtNumeroBuscar = new System.Windows.Forms.TextBox();
            this.label4 = new System.Windows.Forms.Label();
            this.lblEstado = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.btnEjercicio18 = new System.Windows.Forms.Button();
            this.groupBox1.SuspendLayout();
            this.groupBox2.SuspendLayout();
            this.SuspendLayout();
            // 
            // btnCrearMatriz
            // 
            this.btnCrearMatriz.Location = new System.Drawing.Point(20, 163);
            this.btnCrearMatriz.Name = "btnCrearMatriz";
            this.btnCrearMatriz.Size = new System.Drawing.Size(75, 37);
            this.btnCrearMatriz.TabIndex = 0;
            this.btnCrearMatriz.Text = "Crear Matriz";
            this.btnCrearMatriz.UseVisualStyleBackColor = true;
            this.btnCrearMatriz.Click += new System.EventHandler(this.btnCrearMatriz_Click);
            // 
            // TxtCelda
            // 
            this.TxtCelda.Location = new System.Drawing.Point(105, 122);
            this.TxtCelda.Name = "TxtCelda";
            this.TxtCelda.Size = new System.Drawing.Size(100, 20);
            this.TxtCelda.TabIndex = 1;
            this.TxtCelda.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.TxtCelda_KeyPress);
            this.TxtCelda.Leave += new System.EventHandler(this.TxtCelda_Leave);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(45, 128);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(34, 13);
            this.label1.TabIndex = 2;
            this.label1.Text = "Celda";
            // 
            // btnLlenarMatriz
            // 
            this.btnLlenarMatriz.Location = new System.Drawing.Point(147, 162);
            this.btnLlenarMatriz.Name = "btnLlenarMatriz";
            this.btnLlenarMatriz.Size = new System.Drawing.Size(75, 38);
            this.btnLlenarMatriz.TabIndex = 3;
            this.btnLlenarMatriz.Text = "Llenar Matriz";
            this.btnLlenarMatriz.UseVisualStyleBackColor = true;
            this.btnLlenarMatriz.Click += new System.EventHandler(this.btnLlenarMatriz_Click);
            // 
            // btnBuscarNumero
            // 
            this.btnBuscarNumero.Location = new System.Drawing.Point(18, 115);
            this.btnBuscarNumero.Name = "btnBuscarNumero";
            this.btnBuscarNumero.Size = new System.Drawing.Size(75, 38);
            this.btnBuscarNumero.TabIndex = 4;
            this.btnBuscarNumero.Text = "Buscar Numero";
            this.btnBuscarNumero.UseVisualStyleBackColor = true;
            this.btnBuscarNumero.Click += new System.EventHandler(this.btnBuscarNumero_Click);
            // 
            // btnLimpiarBusqueda
            // 
            this.btnLimpiarBusqueda.Location = new System.Drawing.Point(112, 115);
            this.btnLimpiarBusqueda.Name = "btnLimpiarBusqueda";
            this.btnLimpiarBusqueda.Size = new System.Drawing.Size(75, 38);
            this.btnLimpiarBusqueda.TabIndex = 5;
            this.btnLimpiarBusqueda.Text = "Limpiar Busqueda";
            this.btnLimpiarBusqueda.UseVisualStyleBackColor = true;
            this.btnLimpiarBusqueda.Click += new System.EventHandler(this.btnLimpiarBusqueda_Click);
            // 
            // btnMostrarMatriz
            // 
            this.btnMostrarMatriz.Location = new System.Drawing.Point(202, 115);
            this.btnMostrarMatriz.Name = "btnMostrarMatriz";
            this.btnMostrarMatriz.Size = new System.Drawing.Size(75, 38);
            this.btnMostrarMatriz.TabIndex = 6;
            this.btnMostrarMatriz.Text = "Mostrar Matriz";
            this.btnMostrarMatriz.UseVisualStyleBackColor = true;
            this.btnMostrarMatriz.Click += new System.EventHandler(this.btnMostrarMatriz_Click);
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(37, 84);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(53, 13);
            this.label2.TabIndex = 7;
            this.label2.Text = "Columnas";
            // 
            // txtColumnas
            // 
            this.txtColumnas.Location = new System.Drawing.Point(105, 81);
            this.txtColumnas.Name = "txtColumnas";
            this.txtColumnas.Size = new System.Drawing.Size(100, 20);
            this.txtColumnas.TabIndex = 8;
            // 
            // txtFilas
            // 
            this.txtFilas.Location = new System.Drawing.Point(105, 45);
            this.txtFilas.Name = "txtFilas";
            this.txtFilas.Size = new System.Drawing.Size(100, 20);
            this.txtFilas.TabIndex = 9;
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(62, 45);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(28, 13);
            this.label3.TabIndex = 10;
            this.label3.Text = "Filas";
            // 
            // groupBox1
            // 
            this.groupBox1.Controls.Add(this.txtColumnas);
            this.groupBox1.Controls.Add(this.label3);
            this.groupBox1.Controls.Add(this.TxtCelda);
            this.groupBox1.Controls.Add(this.txtFilas);
            this.groupBox1.Controls.Add(this.btnLlenarMatriz);
            this.groupBox1.Controls.Add(this.btnCrearMatriz);
            this.groupBox1.Controls.Add(this.label1);
            this.groupBox1.Controls.Add(this.label2);
            this.groupBox1.Location = new System.Drawing.Point(86, 101);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(245, 219);
            this.groupBox1.TabIndex = 11;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "Configuración de la Matriz";
            // 
            // groupBox2
            // 
            this.groupBox2.Controls.Add(this.label4);
            this.groupBox2.Controls.Add(this.txtNumeroBuscar);
            this.groupBox2.Controls.Add(this.btnMostrarMatriz);
            this.groupBox2.Controls.Add(this.btnLimpiarBusqueda);
            this.groupBox2.Controls.Add(this.btnBuscarNumero);
            this.groupBox2.Location = new System.Drawing.Point(401, 115);
            this.groupBox2.Name = "groupBox2";
            this.groupBox2.Size = new System.Drawing.Size(296, 186);
            this.groupBox2.TabIndex = 12;
            this.groupBox2.TabStop = false;
            this.groupBox2.Text = "Búsqueda de Números";
            // 
            // txtNumeroBuscar
            // 
            this.txtNumeroBuscar.Location = new System.Drawing.Point(131, 42);
            this.txtNumeroBuscar.Name = "txtNumeroBuscar";
            this.txtNumeroBuscar.Size = new System.Drawing.Size(100, 20);
            this.txtNumeroBuscar.TabIndex = 0;
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(44, 45);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(81, 13);
            this.label4.TabIndex = 1;
            this.label4.Text = "Buscar número:";
            // 
            // lblEstado
            // 
            this.lblEstado.AutoSize = true;
            this.lblEstado.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblEstado.Location = new System.Drawing.Point(300, 368);
            this.lblEstado.Name = "lblEstado";
            this.lblEstado.Size = new System.Drawing.Size(166, 20);
            this.lblEstado.TabIndex = 13;
            this.lblEstado.Text = "Listo para crear matriz";
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Font = new System.Drawing.Font("Microsoft Sans Serif", 18F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label5.Location = new System.Drawing.Point(196, 38);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(406, 29);
            this.label5.TabIndex = 14;
            this.label5.Text = "Matriz con Busqueda de Números";
            // 
            // btnEjercicio18
            // 
            this.btnEjercicio18.Location = new System.Drawing.Point(713, 12);
            this.btnEjercicio18.Name = "btnEjercicio18";
            this.btnEjercicio18.Size = new System.Drawing.Size(75, 23);
            this.btnEjercicio18.TabIndex = 15;
            this.btnEjercicio18.Text = "Ejercicio18";
            this.btnEjercicio18.UseVisualStyleBackColor = true;
            this.btnEjercicio18.Click += new System.EventHandler(this.btnEjercicio18_Click);
            // 
            // FrmEjercicio17
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 478);
            this.Controls.Add(this.btnEjercicio18);
            this.Controls.Add(this.label5);
            this.Controls.Add(this.lblEstado);
            this.Controls.Add(this.groupBox2);
            this.Controls.Add(this.groupBox1);
            this.Name = "FrmEjercicio17";
            this.Text = "FrmEjercicio17";
            this.Load += new System.EventHandler(this.FrmEjercicio17_Load);
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            this.groupBox2.ResumeLayout(false);
            this.groupBox2.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Button btnCrearMatriz;
        private System.Windows.Forms.TextBox TxtCelda;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Button btnLlenarMatriz;
        private System.Windows.Forms.Button btnBuscarNumero;
        private System.Windows.Forms.Button btnLimpiarBusqueda;
        private System.Windows.Forms.Button btnMostrarMatriz;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.TextBox txtColumnas;
        private System.Windows.Forms.TextBox txtFilas;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.GroupBox groupBox2;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.TextBox txtNumeroBuscar;
        private System.Windows.Forms.Label lblEstado;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Button btnEjercicio18;
    }
}