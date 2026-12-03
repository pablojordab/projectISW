namespace F1Gest.GUI
{
    partial class NewDriver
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
            this.nombre = new System.Windows.Forms.TextBox();
            this.codigo = new System.Windows.Forms.TextBox();
            this.nacionalidad = new System.Windows.Forms.TextBox();
            this.num = new System.Windows.Forms.TextBox();
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.botonAgregarPiloto = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // nombre
            // 
            this.nombre.Location = new System.Drawing.Point(129, 69);
            this.nombre.Name = "nombre";
            this.nombre.Size = new System.Drawing.Size(324, 26);
            this.nombre.TabIndex = 0;
            // 
            // codigo
            // 
            this.codigo.Location = new System.Drawing.Point(129, 137);
            this.codigo.Name = "codigo";
            this.codigo.Size = new System.Drawing.Size(162, 26);
            this.codigo.TabIndex = 1;
            // 
            // nacionalidad
            // 
            this.nacionalidad.Location = new System.Drawing.Point(129, 207);
            this.nacionalidad.Name = "nacionalidad";
            this.nacionalidad.Size = new System.Drawing.Size(213, 26);
            this.nacionalidad.TabIndex = 2;
            // 
            // num
            // 
            this.num.Location = new System.Drawing.Point(129, 276);
            this.num.Name = "num";
            this.num.Size = new System.Drawing.Size(130, 26);
            this.num.TabIndex = 3;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(129, 43);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(144, 20);
            this.label1.TabIndex = 4;
            this.label1.Text = "Nombre y Apellidos";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(129, 111);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(59, 20);
            this.label2.TabIndex = 5;
            this.label2.Text = "Código";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(129, 181);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(100, 20);
            this.label3.TabIndex = 6;
            this.label3.Text = "Nacionalidad";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(129, 250);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(112, 20);
            this.label4.TabIndex = 7;
            this.label4.Text = "Número dorsal";
            // 
            // botonAgregarPiloto
            // 
            this.botonAgregarPiloto.Location = new System.Drawing.Point(582, 358);
            this.botonAgregarPiloto.Name = "botonAgregarPiloto";
            this.botonAgregarPiloto.Size = new System.Drawing.Size(111, 41);
            this.botonAgregarPiloto.TabIndex = 8;
            this.botonAgregarPiloto.Tag = "";
            this.botonAgregarPiloto.Text = "añadir piloto";
            this.botonAgregarPiloto.UseVisualStyleBackColor = true;
            this.botonAgregarPiloto.Click += new System.EventHandler(this.botonAgregarPiloto_Click);
            // 
            // NewDriver
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.botonAgregarPiloto);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.num);
            this.Controls.Add(this.nacionalidad);
            this.Controls.Add(this.codigo);
            this.Controls.Add(this.nombre);
            this.Name = "NewDriver";
            this.Text = "NewDriver";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.TextBox nombre;
        private System.Windows.Forms.TextBox codigo;
        private System.Windows.Forms.TextBox nacionalidad;
        private System.Windows.Forms.TextBox num;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Button botonAgregarPiloto;
    }
}