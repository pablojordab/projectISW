namespace F1Gest.GUI
{
    partial class PenaltiesListForm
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
            this.components = new System.ComponentModel.Container();
            this.raceLabel = new System.Windows.Forms.Label();
            this.racesComboBox = new System.Windows.Forms.ComboBox();
            this.penaltiesDataGridView = new System.Windows.Forms.DataGridView();
            this.lapColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.timeColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.driverCodeColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.descriptionColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.applicationColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.penaltyTypeColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.servedColumn = new System.Windows.Forms.DataGridViewCheckBoxColumn();
            this.penaltiesBindingSource = new System.Windows.Forms.BindingSource(this.components);
            this.closeButton = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.penaltiesDataGridView)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.penaltiesBindingSource)).BeginInit();
            this.SuspendLayout();
            // 
            // raceLabel
            // 
            this.raceLabel.AutoSize = true;
            this.raceLabel.Location = new System.Drawing.Point(30, 30);
            this.raceLabel.Name = "raceLabel";
            this.raceLabel.Size = new System.Drawing.Size(176, 20);
            this.raceLabel.TabIndex = 0;
            this.raceLabel.Text = "Seleccione una carrera:";
            // 
            // racesComboBox
            // 
            this.racesComboBox.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.racesComboBox.FormattingEnabled = true;
            this.racesComboBox.Location = new System.Drawing.Point(220, 27);
            this.racesComboBox.Name = "racesComboBox";
            this.racesComboBox.Size = new System.Drawing.Size(350, 28);
            this.racesComboBox.TabIndex = 1;
            this.racesComboBox.SelectedIndexChanged += new System.EventHandler(this.RacesComboBox_SelectedIndexChanged);
            // 
            // penaltiesDataGridView
            // 
            this.penaltiesDataGridView.AllowUserToAddRows = false;
            this.penaltiesDataGridView.AllowUserToDeleteRows = false;
            this.penaltiesDataGridView.AllowUserToResizeColumns = false;
            this.penaltiesDataGridView.AutoGenerateColumns = false;
            this.penaltiesDataGridView.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.penaltiesDataGridView.BackgroundColor = System.Drawing.Color.White;
            this.penaltiesDataGridView.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.penaltiesDataGridView.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.lapColumn,
            this.timeColumn,
            this.driverCodeColumn,
            this.descriptionColumn,
            this.applicationColumn,
            this.penaltyTypeColumn,
            this.servedColumn});
            this.penaltiesDataGridView.DataSource = this.penaltiesBindingSource;
            this.penaltiesDataGridView.Location = new System.Drawing.Point(30, 85);
            this.penaltiesDataGridView.MultiSelect = false;
            this.penaltiesDataGridView.Name = "penaltiesDataGridView";
            this.penaltiesDataGridView.ReadOnly = true;
            this.penaltiesDataGridView.RowHeadersVisible = false;
            this.penaltiesDataGridView.RowHeadersWidth = 62;
            this.penaltiesDataGridView.RowTemplate.Height = 28;
            this.penaltiesDataGridView.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.penaltiesDataGridView.Size = new System.Drawing.Size(1010, 330);
            this.penaltiesDataGridView.TabIndex = 2;
            // 
            // lapColumn
            // 
            this.lapColumn.DataPropertyName = "Lap";
            this.lapColumn.HeaderText = "Vuelta";
            this.lapColumn.MinimumWidth = 8;
            this.lapColumn.Name = "lapColumn";
            this.lapColumn.ReadOnly = true;
            // 
            // timeColumn
            // 
            this.timeColumn.DataPropertyName = "TimeStamp";
            this.timeColumn.HeaderText = "Instante";
            this.timeColumn.MinimumWidth = 8;
            this.timeColumn.Name = "timeColumn";
            this.timeColumn.ReadOnly = true;
            // 
            // driverCodeColumn
            // 
            this.driverCodeColumn.DataPropertyName = "DriverCode";
            this.driverCodeColumn.HeaderText = "Código del piloto";
            this.driverCodeColumn.MinimumWidth = 8;
            this.driverCodeColumn.Name = "driverCodeColumn";
            this.driverCodeColumn.ReadOnly = true;
            // 
            // descriptionColumn
            // 
            this.descriptionColumn.DataPropertyName = "Description";
            this.descriptionColumn.HeaderText = "Descripción del evento";
            this.descriptionColumn.MinimumWidth = 8;
            this.descriptionColumn.Name = "descriptionColumn";
            this.descriptionColumn.ReadOnly = true;
            // 
            // applicationColumn
            // 
            this.applicationColumn.DataPropertyName = "Application";
            this.applicationColumn.HeaderText = "Aplicación";
            this.applicationColumn.MinimumWidth = 8;
            this.applicationColumn.Name = "applicationColumn";
            this.applicationColumn.ReadOnly = true;
            // 
            // penaltyTypeColumn
            // 
            this.penaltyTypeColumn.DataPropertyName = "PenaltyType";
            this.penaltyTypeColumn.HeaderText = "Tipo de castigo";
            this.penaltyTypeColumn.MinimumWidth = 8;
            this.penaltyTypeColumn.Name = "penaltyTypeColumn";
            this.penaltyTypeColumn.ReadOnly = true;
            // 
            // servedColumn
            // 
            this.servedColumn.DataPropertyName = "ServedDuringRace";
            this.servedColumn.HeaderText = "Cumplido en carrera";
            this.servedColumn.MinimumWidth = 8;
            this.servedColumn.Name = "servedColumn";
            this.servedColumn.ReadOnly = true;
            // 
            // closeButton
            // 
            this.closeButton.Location = new System.Drawing.Point(920, 435);
            this.closeButton.Name = "closeButton";
            this.closeButton.Size = new System.Drawing.Size(120, 35);
            this.closeButton.TabIndex = 3;
            this.closeButton.Text = "Cerrar";
            this.closeButton.UseVisualStyleBackColor = true;
            this.closeButton.Click += new System.EventHandler(this.CloseButton_Click);
            // 
            // PenaltiesListForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1078, 494);
            this.Controls.Add(this.closeButton);
            this.Controls.Add(this.penaltiesDataGridView);
            this.Controls.Add(this.racesComboBox);
            this.Controls.Add(this.raceLabel);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.Name = "PenaltiesListForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Listado de pilotos sancionados";
            this.Load += new System.EventHandler(this.PenaltiesListForm_Load);
            ((System.ComponentModel.ISupportInitialize)(this.penaltiesDataGridView)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.penaltiesBindingSource)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label raceLabel;
        private System.Windows.Forms.ComboBox racesComboBox;
        private System.Windows.Forms.DataGridView penaltiesDataGridView;
        private System.Windows.Forms.BindingSource penaltiesBindingSource;
        private System.Windows.Forms.Button closeButton;
        private System.Windows.Forms.DataGridViewTextBoxColumn lapColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn timeColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn driverCodeColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn descriptionColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn applicationColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn penaltyTypeColumn;
        private System.Windows.Forms.DataGridViewCheckBoxColumn servedColumn;
    }
}