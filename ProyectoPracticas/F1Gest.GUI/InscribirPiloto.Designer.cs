namespace F1Gest.GUI
{
    partial class InscribirPiloto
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
            this.cbRaces = new System.Windows.Forms.ComboBox();
            this.lbAvailableDrivers = new System.Windows.Forms.ListBox();
            this.lbRegisteredDrivers = new System.Windows.Forms.ListBox();
            this.btnRegister = new System.Windows.Forms.Button();
            this.btnUnregister = new System.Windows.Forms.Button();
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.SuspendLayout();
            // 
            // cbRaces
            // 
            this.cbRaces.FormattingEnabled = true;
            this.cbRaces.Location = new System.Drawing.Point(31, 63);
            this.cbRaces.Name = "cbRaces";
            this.cbRaces.Size = new System.Drawing.Size(121, 24);
            this.cbRaces.TabIndex = 0;
            this.cbRaces.SelectedIndexChanged += new System.EventHandler(this.cbRaces_SelectedIndexChanged);
            // 
            // lbAvailableDrivers
            // 
            this.lbAvailableDrivers.FormattingEnabled = true;
            this.lbAvailableDrivers.ItemHeight = 16;
            this.lbAvailableDrivers.Location = new System.Drawing.Point(188, 63);
            this.lbAvailableDrivers.Name = "lbAvailableDrivers";
            this.lbAvailableDrivers.Size = new System.Drawing.Size(120, 84);
            this.lbAvailableDrivers.TabIndex = 1;
            // 
            // lbRegisteredDrivers
            // 
            this.lbRegisteredDrivers.FormattingEnabled = true;
            this.lbRegisteredDrivers.ItemHeight = 16;
            this.lbRegisteredDrivers.Location = new System.Drawing.Point(361, 63);
            this.lbRegisteredDrivers.Name = "lbRegisteredDrivers";
            this.lbRegisteredDrivers.Size = new System.Drawing.Size(120, 84);
            this.lbRegisteredDrivers.TabIndex = 2;
            // 
            // btnRegister
            // 
            this.btnRegister.Location = new System.Drawing.Point(188, 172);
            this.btnRegister.Name = "btnRegister";
            this.btnRegister.Size = new System.Drawing.Size(101, 23);
            this.btnRegister.TabIndex = 3;
            this.btnRegister.Text = "Inscribir ";
            this.btnRegister.UseVisualStyleBackColor = true;
            this.btnRegister.Click += new System.EventHandler(this.btnRegister_Click);
            // 
            // btnUnregister
            // 
            this.btnUnregister.Location = new System.Drawing.Point(361, 172);
            this.btnUnregister.Name = "btnUnregister";
            this.btnUnregister.Size = new System.Drawing.Size(113, 23);
            this.btnUnregister.TabIndex = 4;
            this.btnUnregister.Text = "Desinscribir";
            this.btnUnregister.UseVisualStyleBackColor = true;
            this.btnUnregister.Click += new System.EventHandler(this.btnUnregister_Click);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(185, 29);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(124, 16);
            this.label1.TabIndex = 5;
            this.label1.Text = "Pilotos disponibles:";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(358, 29);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(103, 16);
            this.label2.TabIndex = 6;
            this.label2.Text = "Pilotos inscritos:";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(28, 29);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(55, 16);
            this.label3.TabIndex = 7;
            this.label3.Text = "Carrera:";
            this.label3.Click += new System.EventHandler(this.label3_Click);
            // 
            // InscribirPiloto
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.btnUnregister);
            this.Controls.Add(this.btnRegister);
            this.Controls.Add(this.lbRegisteredDrivers);
            this.Controls.Add(this.lbAvailableDrivers);
            this.Controls.Add(this.cbRaces);
            this.Name = "InscribirPiloto";
            this.Text = "InscribirPiloto";
            this.Load += new System.EventHandler(this.InscribirPiloto_Load);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.ComboBox cbRaces;
        private System.Windows.Forms.ListBox lbAvailableDrivers;
        private System.Windows.Forms.ListBox lbRegisteredDrivers;
        private System.Windows.Forms.Button btnRegister;
        private System.Windows.Forms.Button btnUnregister;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label3;
    }
}