namespace F1Gest.GUI
{
    partial class ReviewEventForm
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
            this.components = new System.ComponentModel.Container();
            this.raceLabel = new System.Windows.Forms.Label();
            this.racesComboBox = new System.Windows.Forms.ComboBox();
            this.eventsDataGridView = new System.Windows.Forms.DataGridView();
            this.lapColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.timeColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.typeColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.descriptionColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.driversColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.eventsBindingSource = new System.Windows.Forms.BindingSource(this.components);
            this.investigateButton = new System.Windows.Forms.Button();
            this.notNecessaryButton = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.eventsDataGridView)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.eventsBindingSource)).BeginInit();
            this.SuspendLayout();
            //
            // raceLabel
            //
            this.raceLabel.AutoSize = true;
            this.raceLabel.Location = new System.Drawing.Point(20, 23);
            this.raceLabel.Name = "raceLabel";
            this.raceLabel.Size = new System.Drawing.Size(55, 16);
            this.raceLabel.TabIndex = 0;
            this.raceLabel.Text = "Carrera";
            //
            // racesComboBox
            //
            this.racesComboBox.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.racesComboBox.FormattingEnabled = true;
            this.racesComboBox.Location = new System.Drawing.Point(90, 20);
            this.racesComboBox.Name = "racesComboBox";
            this.racesComboBox.Size = new System.Drawing.Size(300, 24);
            this.racesComboBox.TabIndex = 1;
            this.racesComboBox.SelectedIndexChanged += new System.EventHandler(this.racesComboBox_SelectedIndexChanged);
            //
            // eventsDataGridView
            //
            this.eventsDataGridView.AllowUserToAddRows = false;
            this.eventsDataGridView.AllowUserToDeleteRows = false;
            this.eventsDataGridView.AutoGenerateColumns = false;
            this.eventsDataGridView.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.eventsDataGridView.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.lapColumn,
            this.timeColumn,
            this.typeColumn,
            this.descriptionColumn,
            this.driversColumn});
            this.eventsDataGridView.DataSource = this.eventsBindingSource;
            this.eventsDataGridView.Location = new System.Drawing.Point(20, 60);
            this.eventsDataGridView.MultiSelect = false;
            this.eventsDataGridView.Name = "eventsDataGridView";
            this.eventsDataGridView.ReadOnly = true;
            this.eventsDataGridView.RowHeadersWidth = 51;
            this.eventsDataGridView.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.eventsDataGridView.Size = new System.Drawing.Size(700, 260);
            this.eventsDataGridView.TabIndex = 2;
            //
            // lapColumn
            //
            this.lapColumn.DataPropertyName = "ds_Lap";
            this.lapColumn.HeaderText = "Vuelta";
            this.lapColumn.MinimumWidth = 6;
            this.lapColumn.Name = "lapColumn";
            this.lapColumn.ReadOnly = true;
            this.lapColumn.Width = 125;
            //
            // timeColumn
            //
            this.timeColumn.DataPropertyName = "ds_Time";
            this.timeColumn.HeaderText = "Instante";
            this.timeColumn.MinimumWidth = 6;
            this.timeColumn.Name = "timeColumn";
            this.timeColumn.ReadOnly = true;
            this.timeColumn.Width = 125;
            //
            // typeColumn
            //
            this.typeColumn.DataPropertyName = "ds_Type";
            this.typeColumn.HeaderText = "Tipo";
            this.typeColumn.MinimumWidth = 6;
            this.typeColumn.Name = "typeColumn";
            this.typeColumn.ReadOnly = true;
            this.typeColumn.Width = 125;
            //
            // descriptionColumn
            //
            this.descriptionColumn.DataPropertyName = "ds_Description";
            this.descriptionColumn.HeaderText = "Descripción";
            this.descriptionColumn.MinimumWidth = 6;
            this.descriptionColumn.Name = "descriptionColumn";
            this.descriptionColumn.ReadOnly = true;
            this.descriptionColumn.Width = 125;
            //
            // driversColumn
            //
            this.driversColumn.DataPropertyName = "ds_Drivers";
            this.driversColumn.HeaderText = "Pilotos";
            this.driversColumn.MinimumWidth = 6;
            this.driversColumn.Name = "driversColumn";
            this.driversColumn.ReadOnly = true;
            this.driversColumn.Width = 125;
            //
            // investigateButton
            //
            this.investigateButton.Location = new System.Drawing.Point(20, 340);
            this.investigateButton.Name = "investigateButton";
            this.investigateButton.Size = new System.Drawing.Size(140, 32);
            this.investigateButton.TabIndex = 3;
            this.investigateButton.Text = "Investigar";
            this.investigateButton.UseVisualStyleBackColor = true;
            this.investigateButton.Click += new System.EventHandler(this.investigateButton_Click);
            //
            // notNecessaryButton
            //
            this.notNecessaryButton.Location = new System.Drawing.Point(175, 340);
            this.notNecessaryButton.Name = "notNecessaryButton";
            this.notNecessaryButton.Size = new System.Drawing.Size(140, 32);
            this.notNecessaryButton.TabIndex = 4;
            this.notNecessaryButton.Text = "No investigar";
            this.notNecessaryButton.UseVisualStyleBackColor = true;
            this.notNecessaryButton.Click += new System.EventHandler(this.notNecessaryButton_Click);
            //
            // ReviewEventForm
            //
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(740, 395);
            this.Controls.Add(this.notNecessaryButton);
            this.Controls.Add(this.investigateButton);
            this.Controls.Add(this.eventsDataGridView);
            this.Controls.Add(this.racesComboBox);
            this.Controls.Add(this.raceLabel);
            this.Name = "ReviewEventForm";
            this.Text = "Revisar evento";
            ((System.ComponentModel.ISupportInitialize)(this.eventsDataGridView)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.eventsBindingSource)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label raceLabel;
        private System.Windows.Forms.ComboBox racesComboBox;
        private System.Windows.Forms.DataGridView eventsDataGridView;
        private System.Windows.Forms.DataGridViewTextBoxColumn lapColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn timeColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn typeColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn descriptionColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn driversColumn;
        private System.Windows.Forms.BindingSource eventsBindingSource;
        private System.Windows.Forms.Button investigateButton;
        private System.Windows.Forms.Button notNecessaryButton;
    }
}
