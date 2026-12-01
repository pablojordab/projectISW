namespace F1Gest.GUI
{
    partial class InvestigateAndPenalizeForm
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
            this.driverLabel = new System.Windows.Forms.Label();
            this.driversComboBox = new System.Windows.Forms.ComboBox();
            this.penaltyTypeLabel = new System.Windows.Forms.Label();
            this.penaltyTypeComboBox = new System.Windows.Forms.ComboBox();
            this.applicationLabel = new System.Windows.Forms.Label();
            this.applicationComboBox = new System.Windows.Forms.ComboBox();
            this.penalizeButton = new System.Windows.Forms.Button();
            this.noPenaltyButton = new System.Windows.Forms.Button();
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
            this.eventsDataGridView.SelectionChanged += new System.EventHandler(this.eventsDataGridView_SelectionChanged);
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
            // driverLabel
            //
            this.driverLabel.AutoSize = true;
            this.driverLabel.Location = new System.Drawing.Point(20, 335);
            this.driverLabel.Name = "driverLabel";
            this.driverLabel.Size = new System.Drawing.Size(39, 16);
            this.driverLabel.TabIndex = 3;
            this.driverLabel.Text = "Piloto";
            //
            // driversComboBox
            //
            this.driversComboBox.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.driversComboBox.FormattingEnabled = true;
            this.driversComboBox.Location = new System.Drawing.Point(20, 355);
            this.driversComboBox.Name = "driversComboBox";
            this.driversComboBox.Size = new System.Drawing.Size(200, 24);
            this.driversComboBox.TabIndex = 4;
            //
            // penaltyTypeLabel
            //
            this.penaltyTypeLabel.AutoSize = true;
            this.penaltyTypeLabel.Location = new System.Drawing.Point(240, 335);
            this.penaltyTypeLabel.Name = "penaltyTypeLabel";
            this.penaltyTypeLabel.Size = new System.Drawing.Size(105, 16);
            this.penaltyTypeLabel.TabIndex = 5;
            this.penaltyTypeLabel.Text = "Tipo de castigo";
            //
            // penaltyTypeComboBox
            //
            this.penaltyTypeComboBox.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.penaltyTypeComboBox.FormattingEnabled = true;
            this.penaltyTypeComboBox.Location = new System.Drawing.Point(240, 355);
            this.penaltyTypeComboBox.Name = "penaltyTypeComboBox";
            this.penaltyTypeComboBox.Size = new System.Drawing.Size(200, 24);
            this.penaltyTypeComboBox.TabIndex = 6;
            //
            // applicationLabel
            //
            this.applicationLabel.AutoSize = true;
            this.applicationLabel.Location = new System.Drawing.Point(460, 335);
            this.applicationLabel.Name = "applicationLabel";
            this.applicationLabel.Size = new System.Drawing.Size(62, 16);
            this.applicationLabel.TabIndex = 7;
            this.applicationLabel.Text = "Aplicar a";
            //
            // applicationComboBox
            //
            this.applicationComboBox.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.applicationComboBox.FormattingEnabled = true;
            this.applicationComboBox.Location = new System.Drawing.Point(460, 355);
            this.applicationComboBox.Name = "applicationComboBox";
            this.applicationComboBox.Size = new System.Drawing.Size(160, 24);
            this.applicationComboBox.TabIndex = 8;
            //
            // penalizeButton
            //
            this.penalizeButton.Location = new System.Drawing.Point(20, 400);
            this.penalizeButton.Name = "penalizeButton";
            this.penalizeButton.Size = new System.Drawing.Size(140, 32);
            this.penalizeButton.TabIndex = 9;
            this.penalizeButton.Text = "Sancionar";
            this.penalizeButton.UseVisualStyleBackColor = true;
            this.penalizeButton.Click += new System.EventHandler(this.penalizeButton_Click);
            //
            // noPenaltyButton
            //
            this.noPenaltyButton.Location = new System.Drawing.Point(175, 400);
            this.noPenaltyButton.Name = "noPenaltyButton";
            this.noPenaltyButton.Size = new System.Drawing.Size(140, 32);
            this.noPenaltyButton.TabIndex = 10;
            this.noPenaltyButton.Text = "Sin castigo";
            this.noPenaltyButton.UseVisualStyleBackColor = true;
            this.noPenaltyButton.Click += new System.EventHandler(this.noPenaltyButton_Click);
            //
            // InvestigateAndPenalizeForm
            //
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(740, 455);
            this.Controls.Add(this.noPenaltyButton);
            this.Controls.Add(this.penalizeButton);
            this.Controls.Add(this.applicationComboBox);
            this.Controls.Add(this.applicationLabel);
            this.Controls.Add(this.penaltyTypeComboBox);
            this.Controls.Add(this.penaltyTypeLabel);
            this.Controls.Add(this.driversComboBox);
            this.Controls.Add(this.driverLabel);
            this.Controls.Add(this.eventsDataGridView);
            this.Controls.Add(this.racesComboBox);
            this.Controls.Add(this.raceLabel);
            this.Name = "InvestigateAndPenalizeForm";
            this.Text = "Investigar evento";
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
        private System.Windows.Forms.Label driverLabel;
        private System.Windows.Forms.ComboBox driversComboBox;
        private System.Windows.Forms.Label penaltyTypeLabel;
        private System.Windows.Forms.ComboBox penaltyTypeComboBox;
        private System.Windows.Forms.Label applicationLabel;
        private System.Windows.Forms.ComboBox applicationComboBox;
        private System.Windows.Forms.Button penalizeButton;
        private System.Windows.Forms.Button noPenaltyButton;
    }
}
