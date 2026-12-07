namespace F1Gest.GUI
{
    partial class F1GestApp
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
            this.menuStrip1 = new System.Windows.Forms.MenuStrip();
            this.baseDeDatosToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.administradorToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.comisarioToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.reviewEventToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.investigateEventToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.lToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.menuStrip1.SuspendLayout();
            this.SuspendLayout();
            // 
            // menuStrip1
            // 
            this.menuStrip1.GripMargin = new System.Windows.Forms.Padding(2, 2, 0, 2);
            this.menuStrip1.ImageScalingSize = new System.Drawing.Size(20, 20);
            this.menuStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.baseDeDatosToolStripMenuItem,
            this.administradorToolStripMenuItem,
            this.comisarioToolStripMenuItem});
            this.menuStrip1.Location = new System.Drawing.Point(0, 0);
            this.menuStrip1.Name = "menuStrip1";
            this.menuStrip1.Padding = new System.Windows.Forms.Padding(7, 2, 0, 2);
            this.menuStrip1.Size = new System.Drawing.Size(1212, 33);
            this.menuStrip1.TabIndex = 0;
            this.menuStrip1.Text = "menuStrip1";
            // 
            // baseDeDatosToolStripMenuItem
            // 
            this.baseDeDatosToolStripMenuItem.Name = "baseDeDatosToolStripMenuItem";
            this.baseDeDatosToolStripMenuItem.Size = new System.Drawing.Size(139, 29);
            this.baseDeDatosToolStripMenuItem.Text = "Base de datos";
            // 
            // administradorToolStripMenuItem
            // 
            this.administradorToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.lToolStripMenuItem});
            this.administradorToolStripMenuItem.Name = "administradorToolStripMenuItem";
            this.administradorToolStripMenuItem.Size = new System.Drawing.Size(142, 29);
            this.administradorToolStripMenuItem.Text = "Administrador";
            this.administradorToolStripMenuItem.Click += new System.EventHandler(this.administradorToolStripMenuItem_Click);
            // 
            // comisarioToolStripMenuItem
            // 
            this.comisarioToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.reviewEventToolStripMenuItem,
            this.investigateEventToolStripMenuItem});
            this.comisarioToolStripMenuItem.Name = "comisarioToolStripMenuItem";
            this.comisarioToolStripMenuItem.Size = new System.Drawing.Size(108, 29);
            this.comisarioToolStripMenuItem.Text = "Comisario";
            // 
            // reviewEventToolStripMenuItem
            // 
            this.reviewEventToolStripMenuItem.Name = "reviewEventToolStripMenuItem";
            this.reviewEventToolStripMenuItem.Size = new System.Drawing.Size(250, 34);
            this.reviewEventToolStripMenuItem.Text = "Revisar evento";
            this.reviewEventToolStripMenuItem.Click += new System.EventHandler(this.reviewEventToolStripMenuItem_Click);
            // 
            // investigateEventToolStripMenuItem
            // 
            this.investigateEventToolStripMenuItem.Name = "investigateEventToolStripMenuItem";
            this.investigateEventToolStripMenuItem.Size = new System.Drawing.Size(250, 34);
            this.investigateEventToolStripMenuItem.Text = "Investigar evento";
            this.investigateEventToolStripMenuItem.Click += new System.EventHandler(this.investigateEventToolStripMenuItem_Click);
            // 
            // lToolStripMenuItem
            // 
            this.lToolStripMenuItem.Name = "lToolStripMenuItem";
            this.lToolStripMenuItem.Size = new System.Drawing.Size(360, 34);
            this.lToolStripMenuItem.Text = "Listado de pilotos sancionados";
            this.lToolStripMenuItem.Click += new System.EventHandler(this.lToolStripMenuItem_Click);
            // 
            // F1GestApp
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1212, 675);
            this.Controls.Add(this.menuStrip1);
            this.MainMenuStrip = this.menuStrip1;
            this.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.Name = "F1GestApp";
            this.Load += new System.EventHandler(this.F1GestApp_Load);
            this.menuStrip1.ResumeLayout(false);
            this.menuStrip1.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.MenuStrip menuStrip1;
        private System.Windows.Forms.ToolStripMenuItem baseDeDatosToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem administradorToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem comisarioToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem reviewEventToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem investigateEventToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem lToolStripMenuItem;
    }
}

