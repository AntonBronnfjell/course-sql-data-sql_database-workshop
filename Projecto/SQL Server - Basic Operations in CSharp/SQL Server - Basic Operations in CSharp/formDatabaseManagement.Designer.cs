namespace SQL_Server___Basic_Operations_in_CSharp
{
    partial class formDatabaseManagement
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
            this.splitContainer1 = new System.Windows.Forms.SplitContainer();
            this.groupDatabaseControl = new System.Windows.Forms.GroupBox();
            this.buttonDrop = new System.Windows.Forms.Button();
            this.groupDatabases = new System.Windows.Forms.GroupBox();
            this.labelDatabaseName = new System.Windows.Forms.Label();
            this.buttonCreate = new System.Windows.Forms.Button();
            this.textDatabaseName = new System.Windows.Forms.TextBox();
            this.buttonNew = new System.Windows.Forms.Button();
            this.buttonSelect = new System.Windows.Forms.Button();
            this.comboDatabase = new System.Windows.Forms.ComboBox();
            this.groupValues = new System.Windows.Forms.GroupBox();
            this.dataValues = new System.Windows.Forms.DataGridView();
            this.columnName = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.columnType = new System.Windows.Forms.DataGridViewComboBoxColumn();
            this.columnTypeLength = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.columnNull = new System.Windows.Forms.DataGridViewCheckBoxColumn();
            this.columnDefault = new System.Windows.Forms.DataGridViewCheckBoxColumn();
            this.columnIdentity = new System.Windows.Forms.DataGridViewCheckBoxColumn();
            this.columnKey = new System.Windows.Forms.DataGridViewComboBoxColumn();
            this.groupTables = new System.Windows.Forms.GroupBox();
            this.groupColumnControl = new System.Windows.Forms.GroupBox();
            this.labelType = new System.Windows.Forms.Label();
            this.comboType = new System.Windows.Forms.ComboBox();
            this.label2 = new System.Windows.Forms.Label();
            this.comboColumn = new System.Windows.Forms.ComboBox();
            this.label1 = new System.Windows.Forms.Label();
            this.buttonSelectTable = new System.Windows.Forms.Button();
            this.numericValues = new System.Windows.Forms.NumericUpDown();
            this.buttonTableCreate = new System.Windows.Forms.Button();
            this.textTableName = new System.Windows.Forms.TextBox();
            this.labelTable = new System.Windows.Forms.Label();
            this.buttonTableTruncate = new System.Windows.Forms.Button();
            this.buttonTableDrop = new System.Windows.Forms.Button();
            this.buttonTableNew = new System.Windows.Forms.Button();
            this.comboTables = new System.Windows.Forms.ComboBox();
            this.groupServerVisual = new System.Windows.Forms.GroupBox();
            this.dataVisualServer = new System.Windows.Forms.DataGridView();
            this.numericLength = new System.Windows.Forms.NumericUpDown();
            this.buttonAlter = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.splitContainer1)).BeginInit();
            this.splitContainer1.Panel1.SuspendLayout();
            this.splitContainer1.Panel2.SuspendLayout();
            this.splitContainer1.SuspendLayout();
            this.groupDatabaseControl.SuspendLayout();
            this.groupDatabases.SuspendLayout();
            this.groupValues.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dataValues)).BeginInit();
            this.groupTables.SuspendLayout();
            this.groupColumnControl.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numericValues)).BeginInit();
            this.groupServerVisual.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dataVisualServer)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numericLength)).BeginInit();
            this.SuspendLayout();
            // 
            // splitContainer1
            // 
            this.splitContainer1.Dock = System.Windows.Forms.DockStyle.Left;
            this.splitContainer1.Location = new System.Drawing.Point(0, 0);
            this.splitContainer1.Name = "splitContainer1";
            this.splitContainer1.Orientation = System.Windows.Forms.Orientation.Horizontal;
            // 
            // splitContainer1.Panel1
            // 
            this.splitContainer1.Panel1.Controls.Add(this.groupDatabaseControl);
            this.splitContainer1.Panel1.Controls.Add(this.groupDatabases);
            // 
            // splitContainer1.Panel2
            // 
            this.splitContainer1.Panel2.Controls.Add(this.groupValues);
            this.splitContainer1.Panel2.Controls.Add(this.groupTables);
            this.splitContainer1.Size = new System.Drawing.Size(534, 471);
            this.splitContainer1.SplitterDistance = 130;
            this.splitContainer1.TabIndex = 0;
            // 
            // groupDatabaseControl
            // 
            this.groupDatabaseControl.Controls.Add(this.buttonDrop);
            this.groupDatabaseControl.Dock = System.Windows.Forms.DockStyle.Fill;
            this.groupDatabaseControl.Location = new System.Drawing.Point(392, 0);
            this.groupDatabaseControl.Name = "groupDatabaseControl";
            this.groupDatabaseControl.Size = new System.Drawing.Size(142, 130);
            this.groupDatabaseControl.TabIndex = 1;
            this.groupDatabaseControl.TabStop = false;
            this.groupDatabaseControl.Text = "Database Control";
            // 
            // buttonDrop
            // 
            this.buttonDrop.Enabled = false;
            this.buttonDrop.Location = new System.Drawing.Point(6, 19);
            this.buttonDrop.Name = "buttonDrop";
            this.buttonDrop.Size = new System.Drawing.Size(130, 23);
            this.buttonDrop.TabIndex = 0;
            this.buttonDrop.Text = "Drop";
            this.buttonDrop.UseVisualStyleBackColor = true;
            this.buttonDrop.Click += new System.EventHandler(this.buttonDrop_Click);
            // 
            // groupDatabases
            // 
            this.groupDatabases.Controls.Add(this.labelDatabaseName);
            this.groupDatabases.Controls.Add(this.buttonCreate);
            this.groupDatabases.Controls.Add(this.textDatabaseName);
            this.groupDatabases.Controls.Add(this.buttonNew);
            this.groupDatabases.Controls.Add(this.buttonSelect);
            this.groupDatabases.Controls.Add(this.comboDatabase);
            this.groupDatabases.Dock = System.Windows.Forms.DockStyle.Left;
            this.groupDatabases.Location = new System.Drawing.Point(0, 0);
            this.groupDatabases.Name = "groupDatabases";
            this.groupDatabases.Size = new System.Drawing.Size(392, 130);
            this.groupDatabases.TabIndex = 0;
            this.groupDatabases.TabStop = false;
            this.groupDatabases.Text = "Databases";
            // 
            // labelDatabaseName
            // 
            this.labelDatabaseName.AutoSize = true;
            this.labelDatabaseName.Location = new System.Drawing.Point(6, 58);
            this.labelDatabaseName.Name = "labelDatabaseName";
            this.labelDatabaseName.Size = new System.Drawing.Size(84, 13);
            this.labelDatabaseName.TabIndex = 6;
            this.labelDatabaseName.Text = "Database Name";
            // 
            // buttonCreate
            // 
            this.buttonCreate.Enabled = false;
            this.buttonCreate.Location = new System.Drawing.Point(4, 81);
            this.buttonCreate.Name = "buttonCreate";
            this.buttonCreate.Size = new System.Drawing.Size(382, 38);
            this.buttonCreate.TabIndex = 5;
            this.buttonCreate.Text = "Create";
            this.buttonCreate.UseVisualStyleBackColor = true;
            this.buttonCreate.Click += new System.EventHandler(this.buttonCreate_Click);
            // 
            // textDatabaseName
            // 
            this.textDatabaseName.Enabled = false;
            this.textDatabaseName.Location = new System.Drawing.Point(96, 55);
            this.textDatabaseName.Name = "textDatabaseName";
            this.textDatabaseName.Size = new System.Drawing.Size(290, 20);
            this.textDatabaseName.TabIndex = 4;
            // 
            // buttonNew
            // 
            this.buttonNew.Location = new System.Drawing.Point(311, 19);
            this.buttonNew.Name = "buttonNew";
            this.buttonNew.Size = new System.Drawing.Size(75, 21);
            this.buttonNew.TabIndex = 3;
            this.buttonNew.Text = "New";
            this.buttonNew.UseVisualStyleBackColor = true;
            this.buttonNew.Click += new System.EventHandler(this.buttonNew_Click);
            // 
            // buttonSelect
            // 
            this.buttonSelect.Enabled = false;
            this.buttonSelect.Location = new System.Drawing.Point(230, 19);
            this.buttonSelect.Name = "buttonSelect";
            this.buttonSelect.Size = new System.Drawing.Size(75, 21);
            this.buttonSelect.TabIndex = 2;
            this.buttonSelect.Text = "Select";
            this.buttonSelect.UseVisualStyleBackColor = true;
            this.buttonSelect.Click += new System.EventHandler(this.buttonSelect_Click);
            // 
            // comboDatabase
            // 
            this.comboDatabase.FormattingEnabled = true;
            this.comboDatabase.Location = new System.Drawing.Point(6, 19);
            this.comboDatabase.Name = "comboDatabase";
            this.comboDatabase.Size = new System.Drawing.Size(218, 21);
            this.comboDatabase.TabIndex = 1;
            this.comboDatabase.DropDown += new System.EventHandler(this.comboDatabase_DropDown);
            this.comboDatabase.SelectedIndexChanged += new System.EventHandler(this.comboDatabase_SelectedIndexChanged);
            // 
            // groupValues
            // 
            this.groupValues.Controls.Add(this.dataValues);
            this.groupValues.Dock = System.Windows.Forms.DockStyle.Fill;
            this.groupValues.Location = new System.Drawing.Point(0, 136);
            this.groupValues.Name = "groupValues";
            this.groupValues.Size = new System.Drawing.Size(534, 201);
            this.groupValues.TabIndex = 1;
            this.groupValues.TabStop = false;
            this.groupValues.Text = "Values";
            // 
            // dataValues
            // 
            this.dataValues.AllowUserToAddRows = false;
            this.dataValues.AllowUserToDeleteRows = false;
            this.dataValues.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataValues.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.columnName,
            this.columnType,
            this.columnTypeLength,
            this.columnNull,
            this.columnDefault,
            this.columnIdentity,
            this.columnKey});
            this.dataValues.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dataValues.EditMode = System.Windows.Forms.DataGridViewEditMode.EditOnEnter;
            this.dataValues.Location = new System.Drawing.Point(3, 16);
            this.dataValues.Name = "dataValues";
            this.dataValues.Size = new System.Drawing.Size(528, 182);
            this.dataValues.TabIndex = 0;
            // 
            // columnName
            // 
            this.columnName.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.None;
            this.columnName.Frozen = true;
            this.columnName.HeaderText = "Name";
            this.columnName.Name = "columnName";
            this.columnName.Width = 68;
            // 
            // columnType
            // 
            this.columnType.Frozen = true;
            this.columnType.HeaderText = "Type";
            this.columnType.Items.AddRange(new object[] {
            "int",
            "decimal",
            "money",
            "float",
            "date",
            "text",
            "varchar"});
            this.columnType.Name = "columnType";
            this.columnType.Resizable = System.Windows.Forms.DataGridViewTriState.True;
            this.columnType.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.Automatic;
            // 
            // columnTypeLength
            // 
            this.columnTypeLength.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.AllCells;
            this.columnTypeLength.Frozen = true;
            this.columnTypeLength.HeaderText = "Type Length";
            this.columnTypeLength.Name = "columnTypeLength";
            this.columnTypeLength.Width = 92;
            // 
            // columnNull
            // 
            this.columnNull.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.AllCells;
            this.columnNull.FalseValue = "False";
            this.columnNull.Frozen = true;
            this.columnNull.HeaderText = "Null";
            this.columnNull.IndeterminateValue = "False";
            this.columnNull.Name = "columnNull";
            this.columnNull.TrueValue = "True";
            this.columnNull.Width = 31;
            // 
            // columnDefault
            // 
            this.columnDefault.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.AllCells;
            this.columnDefault.FalseValue = "False";
            this.columnDefault.Frozen = true;
            this.columnDefault.HeaderText = "Default";
            this.columnDefault.IndeterminateValue = "False";
            this.columnDefault.Name = "columnDefault";
            this.columnDefault.TrueValue = "True";
            this.columnDefault.Width = 47;
            // 
            // columnIdentity
            // 
            this.columnIdentity.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.AllCells;
            this.columnIdentity.FalseValue = "False";
            this.columnIdentity.HeaderText = "Identity";
            this.columnIdentity.IndeterminateValue = "False";
            this.columnIdentity.Name = "columnIdentity";
            this.columnIdentity.Resizable = System.Windows.Forms.DataGridViewTriState.True;
            this.columnIdentity.TrueValue = "True";
            this.columnIdentity.Width = 47;
            // 
            // columnKey
            // 
            this.columnKey.HeaderText = "Key";
            this.columnKey.Items.AddRange(new object[] {
            "",
            "candidate key",
            "primary key",
            "unique key",
            "alternate key",
            "composite key",
            "super key",
            "foreign key"});
            this.columnKey.Name = "columnKey";
            this.columnKey.Resizable = System.Windows.Forms.DataGridViewTriState.True;
            // 
            // groupTables
            // 
            this.groupTables.Controls.Add(this.groupColumnControl);
            this.groupTables.Controls.Add(this.buttonSelectTable);
            this.groupTables.Controls.Add(this.numericValues);
            this.groupTables.Controls.Add(this.buttonTableCreate);
            this.groupTables.Controls.Add(this.textTableName);
            this.groupTables.Controls.Add(this.labelTable);
            this.groupTables.Controls.Add(this.buttonTableTruncate);
            this.groupTables.Controls.Add(this.buttonTableDrop);
            this.groupTables.Controls.Add(this.buttonTableNew);
            this.groupTables.Controls.Add(this.comboTables);
            this.groupTables.Dock = System.Windows.Forms.DockStyle.Top;
            this.groupTables.Enabled = false;
            this.groupTables.Location = new System.Drawing.Point(0, 0);
            this.groupTables.Name = "groupTables";
            this.groupTables.Size = new System.Drawing.Size(534, 136);
            this.groupTables.TabIndex = 0;
            this.groupTables.TabStop = false;
            this.groupTables.Text = "Tables";
            // 
            // groupColumnControl
            // 
            this.groupColumnControl.Controls.Add(this.buttonAlter);
            this.groupColumnControl.Controls.Add(this.numericLength);
            this.groupColumnControl.Controls.Add(this.labelType);
            this.groupColumnControl.Controls.Add(this.comboType);
            this.groupColumnControl.Controls.Add(this.label2);
            this.groupColumnControl.Controls.Add(this.comboColumn);
            this.groupColumnControl.Controls.Add(this.label1);
            this.groupColumnControl.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.groupColumnControl.Enabled = false;
            this.groupColumnControl.Location = new System.Drawing.Point(3, 75);
            this.groupColumnControl.Name = "groupColumnControl";
            this.groupColumnControl.Size = new System.Drawing.Size(528, 58);
            this.groupColumnControl.TabIndex = 9;
            this.groupColumnControl.TabStop = false;
            this.groupColumnControl.Text = "Column Control [Alter]";
            // 
            // labelType
            // 
            this.labelType.AutoSize = true;
            this.labelType.Location = new System.Drawing.Point(377, 29);
            this.labelType.Name = "labelType";
            this.labelType.Size = new System.Drawing.Size(0, 13);
            this.labelType.TabIndex = 5;
            // 
            // comboType
            // 
            this.comboType.FormattingEnabled = true;
            this.comboType.Items.AddRange(new object[] {
            "int",
            "decimal",
            "money",
            "float",
            "date",
            "text",
            "varchar"});
            this.comboType.Location = new System.Drawing.Point(231, 26);
            this.comboType.Name = "comboType";
            this.comboType.Size = new System.Drawing.Size(84, 21);
            this.comboType.TabIndex = 3;
            this.comboType.SelectedIndexChanged += new System.EventHandler(this.comboType_SelectedIndexChanged);
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(186, 29);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(39, 13);
            this.label2.TabIndex = 2;
            this.label2.Text = "alter to";
            // 
            // comboColumn
            // 
            this.comboColumn.FormattingEnabled = true;
            this.comboColumn.Location = new System.Drawing.Point(57, 26);
            this.comboColumn.Name = "comboColumn";
            this.comboColumn.Size = new System.Drawing.Size(121, 21);
            this.comboColumn.TabIndex = 1;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(9, 29);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(42, 13);
            this.label1.TabIndex = 0;
            this.label1.Text = "Column";
            // 
            // buttonSelectTable
            // 
            this.buttonSelectTable.Location = new System.Drawing.Point(227, 20);
            this.buttonSelectTable.Name = "buttonSelectTable";
            this.buttonSelectTable.Size = new System.Drawing.Size(75, 20);
            this.buttonSelectTable.TabIndex = 8;
            this.buttonSelectTable.Text = "Select";
            this.buttonSelectTable.UseVisualStyleBackColor = true;
            this.buttonSelectTable.Click += new System.EventHandler(this.buttonSelectTable_Click);
            // 
            // numericValues
            // 
            this.numericValues.Enabled = false;
            this.numericValues.Location = new System.Drawing.Point(495, 20);
            this.numericValues.Minimum = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.numericValues.Name = "numericValues";
            this.numericValues.Size = new System.Drawing.Size(33, 20);
            this.numericValues.TabIndex = 7;
            this.numericValues.Value = new decimal(new int[] {
            2,
            0,
            0,
            0});
            this.numericValues.ValueChanged += new System.EventHandler(this.numericValues_ValueChanged);
            // 
            // buttonTableCreate
            // 
            this.buttonTableCreate.Enabled = false;
            this.buttonTableCreate.Location = new System.Drawing.Point(324, 46);
            this.buttonTableCreate.Name = "buttonTableCreate";
            this.buttonTableCreate.Size = new System.Drawing.Size(204, 23);
            this.buttonTableCreate.TabIndex = 6;
            this.buttonTableCreate.Text = "Create";
            this.buttonTableCreate.UseVisualStyleBackColor = true;
            this.buttonTableCreate.Click += new System.EventHandler(this.buttonTableCreate_Click);
            // 
            // textTableName
            // 
            this.textTableName.Enabled = false;
            this.textTableName.Location = new System.Drawing.Point(362, 20);
            this.textTableName.Name = "textTableName";
            this.textTableName.Size = new System.Drawing.Size(126, 20);
            this.textTableName.TabIndex = 5;
            // 
            // labelTable
            // 
            this.labelTable.AutoSize = true;
            this.labelTable.Enabled = false;
            this.labelTable.Location = new System.Drawing.Point(322, 23);
            this.labelTable.Name = "labelTable";
            this.labelTable.Size = new System.Drawing.Size(34, 13);
            this.labelTable.TabIndex = 4;
            this.labelTable.Text = "Table";
            // 
            // buttonTableTruncate
            // 
            this.buttonTableTruncate.Enabled = false;
            this.buttonTableTruncate.Location = new System.Drawing.Point(112, 46);
            this.buttonTableTruncate.Name = "buttonTableTruncate";
            this.buttonTableTruncate.Size = new System.Drawing.Size(109, 23);
            this.buttonTableTruncate.TabIndex = 3;
            this.buttonTableTruncate.Text = "Truncate";
            this.buttonTableTruncate.UseVisualStyleBackColor = true;
            this.buttonTableTruncate.Click += new System.EventHandler(this.buttonTableTruncate_Click);
            // 
            // buttonTableDrop
            // 
            this.buttonTableDrop.Enabled = false;
            this.buttonTableDrop.Location = new System.Drawing.Point(6, 46);
            this.buttonTableDrop.Name = "buttonTableDrop";
            this.buttonTableDrop.Size = new System.Drawing.Size(100, 23);
            this.buttonTableDrop.TabIndex = 2;
            this.buttonTableDrop.Text = "Drop";
            this.buttonTableDrop.UseVisualStyleBackColor = true;
            this.buttonTableDrop.Click += new System.EventHandler(this.buttonTableDrop_Click);
            // 
            // buttonTableNew
            // 
            this.buttonTableNew.Location = new System.Drawing.Point(227, 46);
            this.buttonTableNew.Name = "buttonTableNew";
            this.buttonTableNew.Size = new System.Drawing.Size(75, 23);
            this.buttonTableNew.TabIndex = 1;
            this.buttonTableNew.Text = "New";
            this.buttonTableNew.UseVisualStyleBackColor = true;
            this.buttonTableNew.Click += new System.EventHandler(this.buttonTableNew_Click);
            // 
            // comboTables
            // 
            this.comboTables.FormattingEnabled = true;
            this.comboTables.Location = new System.Drawing.Point(6, 19);
            this.comboTables.Name = "comboTables";
            this.comboTables.Size = new System.Drawing.Size(215, 21);
            this.comboTables.TabIndex = 0;
            this.comboTables.DropDown += new System.EventHandler(this.comboTables_DropDown);
            this.comboTables.SelectedIndexChanged += new System.EventHandler(this.comboTables_SelectedIndexChanged);
            // 
            // groupServerVisual
            // 
            this.groupServerVisual.Controls.Add(this.dataVisualServer);
            this.groupServerVisual.Dock = System.Windows.Forms.DockStyle.Right;
            this.groupServerVisual.Location = new System.Drawing.Point(537, 0);
            this.groupServerVisual.Name = "groupServerVisual";
            this.groupServerVisual.Size = new System.Drawing.Size(254, 471);
            this.groupServerVisual.TabIndex = 1;
            this.groupServerVisual.TabStop = false;
            this.groupServerVisual.Text = "Server";
            // 
            // dataVisualServer
            // 
            this.dataVisualServer.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataVisualServer.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dataVisualServer.Location = new System.Drawing.Point(3, 16);
            this.dataVisualServer.Name = "dataVisualServer";
            this.dataVisualServer.Size = new System.Drawing.Size(248, 452);
            this.dataVisualServer.TabIndex = 0;
            // 
            // numericLength
            // 
            this.numericLength.Location = new System.Drawing.Point(321, 26);
            this.numericLength.Name = "numericLength";
            this.numericLength.Size = new System.Drawing.Size(50, 20);
            this.numericLength.TabIndex = 6;
            this.numericLength.ValueChanged += new System.EventHandler(this.numericLength_ValueChanged);
            // 
            // buttonAlter
            // 
            this.buttonAlter.Location = new System.Drawing.Point(457, 23);
            this.buttonAlter.Name = "buttonAlter";
            this.buttonAlter.Size = new System.Drawing.Size(65, 23);
            this.buttonAlter.TabIndex = 7;
            this.buttonAlter.Text = "Alter";
            this.buttonAlter.UseVisualStyleBackColor = true;
            this.buttonAlter.Click += new System.EventHandler(this.buttonAlter_Click);
            // 
            // formDatabaseManagement
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(791, 471);
            this.Controls.Add(this.groupServerVisual);
            this.Controls.Add(this.splitContainer1);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedToolWindow;
            this.Name = "formDatabaseManagement";
            this.Text = "Taller de Base de Datos - Gestor de Base de Datos y Tablas";
            this.splitContainer1.Panel1.ResumeLayout(false);
            this.splitContainer1.Panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.splitContainer1)).EndInit();
            this.splitContainer1.ResumeLayout(false);
            this.groupDatabaseControl.ResumeLayout(false);
            this.groupDatabases.ResumeLayout(false);
            this.groupDatabases.PerformLayout();
            this.groupValues.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dataValues)).EndInit();
            this.groupTables.ResumeLayout(false);
            this.groupTables.PerformLayout();
            this.groupColumnControl.ResumeLayout(false);
            this.groupColumnControl.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numericValues)).EndInit();
            this.groupServerVisual.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dataVisualServer)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numericLength)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.SplitContainer splitContainer1;
        private System.Windows.Forms.GroupBox groupDatabases;
        private System.Windows.Forms.ComboBox comboDatabase;
        private System.Windows.Forms.Button buttonSelect;
        private System.Windows.Forms.GroupBox groupDatabaseControl;
        private System.Windows.Forms.Button buttonDrop;
        private System.Windows.Forms.Button buttonCreate;
        private System.Windows.Forms.TextBox textDatabaseName;
        private System.Windows.Forms.Button buttonNew;
        private System.Windows.Forms.Label labelDatabaseName;
        private System.Windows.Forms.GroupBox groupTables;
        private System.Windows.Forms.Button buttonTableCreate;
        private System.Windows.Forms.TextBox textTableName;
        private System.Windows.Forms.Label labelTable;
        private System.Windows.Forms.Button buttonTableTruncate;
        private System.Windows.Forms.Button buttonTableDrop;
        private System.Windows.Forms.Button buttonTableNew;
        private System.Windows.Forms.ComboBox comboTables;
        private System.Windows.Forms.GroupBox groupServerVisual;
        private System.Windows.Forms.DataGridView dataVisualServer;
        private System.Windows.Forms.GroupBox groupValues;
        private System.Windows.Forms.DataGridView dataValues;
        private System.Windows.Forms.NumericUpDown numericValues;
        private System.Windows.Forms.DataGridViewTextBoxColumn columnName;
        private System.Windows.Forms.DataGridViewComboBoxColumn columnType;
        private System.Windows.Forms.DataGridViewTextBoxColumn columnTypeLength;
        private System.Windows.Forms.DataGridViewCheckBoxColumn columnNull;
        private System.Windows.Forms.DataGridViewCheckBoxColumn columnDefault;
        private System.Windows.Forms.DataGridViewCheckBoxColumn columnIdentity;
        private System.Windows.Forms.DataGridViewComboBoxColumn columnKey;
        private System.Windows.Forms.Button buttonSelectTable;
        private System.Windows.Forms.GroupBox groupColumnControl;
        private System.Windows.Forms.Label labelType;
        private System.Windows.Forms.ComboBox comboType;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.ComboBox comboColumn;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Button buttonAlter;
        private System.Windows.Forms.NumericUpDown numericLength;
    }
}

