using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace SQL_Server___Basic_Operations_in_CSharp
{
    public partial class formDatabaseManagement : Form
    {
        public formDatabaseManagement()
        {
            InitializeComponent();
            ShowDatabases();
        }

        
        #region Basic Functions

        private void buttonCreate_Click(object sender, EventArgs e)
        {
            if (!String.IsNullOrEmpty(textDatabaseName.Text))
            {
                classDatabaseEditor classDatabaseEditor = new classDatabaseEditor();
                classDatabaseEditor.CreateDatabase(textDatabaseName.Text);
                MessageBox.Show(string.Format("The database '{0}' has been created successfully.", textDatabaseName.Text), "Create database", MessageBoxButtons.OK, MessageBoxIcon.Information);
                comboDatabase.DataSource = classDatabaseEditor.GetDatabaseList();
                comboDatabase.SelectedIndex = comboDatabase.Items.IndexOf(textDatabaseName.Text);
                comboDatabase.Enabled = buttonSelect.Enabled = !(labelDatabaseName.Enabled = textDatabaseName.Enabled = buttonCreate.Enabled = false);
                buttonNew.Text = "New";
                textDatabaseName.Text = null;
                ShowDatabases();
            }
            else
            {
                MessageBox.Show("The database name field is empty.", "Create database", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void buttonDrop_Click(object sender, EventArgs e)
        {
            classDatabaseEditor classDatabaseEditor = new classDatabaseEditor();
            classDatabaseEditor.DropDatabase(comboDatabase.SelectedItem.ToString());
            MessageBox.Show(string.Format("The database '{0}' has been removed completely from server.", comboDatabase.SelectedItem.ToString()), "Database control", MessageBoxButtons.OK, MessageBoxIcon.Information);
            groupTables.Enabled = buttonDrop.Enabled = !(buttonNew.Enabled = comboDatabase.Enabled = !comboDatabase.Enabled);
            buttonSelect.Text = (comboDatabase.Enabled) ? "Select" : "Unselect";
            comboDatabase.DataSource = null;
            ShowDatabases();
        }

        private void buttonTableTruncate_Click(object sender, EventArgs e)
        {
            classDatabaseEditor classDatabaseEditor = new classDatabaseEditor();
            classDatabaseEditor.TruncateTable(comboDatabase.SelectedItem.ToString(), comboTables.SelectedItem.ToString());
            MessageBox.Show(string.Format("The table '{0}' has been truncated completely.", comboTables.SelectedItem.ToString()), "Table control", MessageBoxButtons.OK, MessageBoxIcon.Information);
            buttonTableDrop.Enabled = buttonTableTruncate.Enabled = !buttonTableTruncate.Enabled;
            ShowTables(comboTables.SelectedItem.ToString());
        }

        private void buttonTableDrop_Click(object sender, EventArgs e)
        {
            classDatabaseEditor classDatabaseEditor = new classDatabaseEditor();
            classDatabaseEditor.DropTable(comboDatabase.SelectedItem.ToString(), comboTables.SelectedItem.ToString());
            MessageBox.Show(string.Format("The table '{0}' has been removed completely from server.", comboTables.SelectedItem.ToString()), "Table control", MessageBoxButtons.OK, MessageBoxIcon.Information);
            buttonTableDrop.Enabled = buttonTableTruncate.Enabled = !buttonTableTruncate.Enabled;
            ShowTables(comboTables.SelectedItem.ToString());
            comboTables.DataSource = null;
        }

        private void buttonTableCreate_Click(object sender, EventArgs e)
        {
            classDatabaseEditor classDatabaseEditor = new classDatabaseEditor();
            List<List<string>> listValues = new List<List<string>>();
            bool isAnError = false;
            try
            {
                for (int rowCell = 0; rowCell < dataValues.Rows.Count; rowCell++)
                {
                    List<string> listRowValues = new List<string>();
                    for (int columnCell = 0; columnCell < dataValues.Columns.Count; columnCell++)
                    {
                        if (string.IsNullOrEmpty(textTableName.Text))
                        {
                            MessageBox.Show("The field table name is empty.", "An error ocurred while creating table.", MessageBoxButtons.OK, MessageBoxIcon.Error);
                            isAnError = true;
                            break;
                        }
                        else if ((dataValues.Rows[rowCell].Cells[0].Value == null && columnCell == 0) ||
                            (dataValues.Rows[rowCell].Cells[1].Value == null && columnCell == 1))
                        {
                            MessageBox.Show("A field in column is empty.", "An error ocurred while creating table.", MessageBoxButtons.OK, MessageBoxIcon.Error);
                            isAnError = true;
                            break;
                        }
                        else if ((dataValues.Rows[rowCell].Cells[2].Value == null && columnCell == 2) ||
                            (dataValues.Rows[rowCell].Cells[6].Value == null && columnCell == 6))
                        {
                            listRowValues.Add("");
                        }
                        else if ((dataValues.Rows[rowCell].Cells[3].Value == null && columnCell == 3) ||
                            (dataValues.Rows[rowCell].Cells[4].Value == null && columnCell == 4) ||
                            (dataValues.Rows[rowCell].Cells[5].Value == null && columnCell == 5))
                        {
                            listRowValues.Add("false");
                        }
                        else if ((dataValues.Rows[rowCell].Cells[3].Value != null && columnCell == 3) ||
                            (dataValues.Rows[rowCell].Cells[4].Value != null && columnCell == 4) ||
                            (dataValues.Rows[rowCell].Cells[5].Value != null && columnCell == 5))
                        {
                            listRowValues.Add("true");
                        }
                        else if (dataValues.Rows[rowCell].Cells[2].Value != null && columnCell == 2)
                        {
                            listRowValues.Add(string.Format("({0})", dataValues.Rows[rowCell].Cells[columnCell].Value.ToString()));
                        }
                        else
                        {
                            listRowValues.Add(dataValues.Rows[rowCell].Cells[columnCell].Value.ToString());
                        }
                    }
                    if (isAnError)
                    {
                        break;
                    }
                    listValues.Add(listRowValues);
                }
                classDatabaseEditor.CreateTable(listValues, comboDatabase.SelectedItem.ToString(), textTableName.Text); ;
                if (!isAnError)
                {
                    MessageBox.Show(string.Format("The table '{0}' has been created successfully.", textTableName.Text), "Create database", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    ShowTables(textTableName.Text);
                    textTableName.Text = "";
                    dataValues.Rows.Clear();
                }

            }
            catch (Exception) { }
        }

        private void buttonAlter_Click(object sender, EventArgs e)
        {
            classDatabaseEditor classDatabaseEditor = new classDatabaseEditor();
            if (labelType.Text != "")
            {
                classDatabaseEditor.AlterColumn(comboDatabase.SelectedItem.ToString(), comboTables.SelectedItem.ToString(), comboColumn.SelectedItem.ToString(), labelType.Text);
                MessageBox.Show(string.Format("The column ['{0}'] from ['{1}'], has been changed to ['{2}'].", comboColumn.SelectedItem.ToString(), comboTables.SelectedItem.ToString(), labelType.Text), "Alter column", MessageBoxButtons.OK, MessageBoxIcon.Information);
                ShowColumn(comboDatabase.SelectedItem.ToString(), comboTables.SelectedItem.ToString());
            }
            else
            {
                MessageBox.Show("Select column data type.", "Alter column", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        #endregion

        #region Logic Function Buttons

        private void buttonSelect_Click(object sender, EventArgs e)
        {
            groupTables.Enabled = buttonDrop.Enabled = !(buttonNew.Enabled = comboDatabase.Enabled = !comboDatabase.Enabled);
            buttonSelect.Text = (comboDatabase.Enabled) ? "Select" : "Unselect";
            if (groupTables.Enabled)
            {
                ShowTables(comboDatabase.SelectedItem.ToString());
            }
            else
            {
                comboTables.SelectedIndex = -1;
                ShowDatabases();
            }
        }

        private void buttonNew_Click(object sender, EventArgs e)
        {
            if (buttonNew.Text != "New")
            {
                comboDatabase.Enabled = !(labelDatabaseName.Enabled = textDatabaseName.Enabled = buttonCreate.Enabled = false);
                buttonNew.Text = "New";
                textDatabaseName.Text = null;
            }
            else
            {
                comboDatabase.Enabled = buttonSelect.Enabled = !(labelDatabaseName.Enabled = textDatabaseName.Enabled = buttonCreate.Enabled = true);
                buttonNew.Text = "Cancel";
            }
        }

        private void buttonTableNew_Click(object sender, EventArgs e)
        {
            if (buttonTableNew.Text != "New")
            {
                comboTables.Enabled = !(numericValues.Enabled = labelTable.Enabled = textTableName.Enabled = buttonTableCreate.Enabled = false);
                buttonTableNew.Text = "New";
                dataValues.Rows.Clear();
                numericValues.Value = 2;
                textTableName.Text = null;
            }
            else
            {
                comboTables.Enabled = !(numericValues.Enabled = labelTable.Enabled = textTableName.Enabled = buttonTableCreate.Enabled = true);
                AddTypeValueComboBox();
                buttonTableNew.Text = "Cancel";
            }
        }

        private void buttonSelectTable_Click(object sender, EventArgs e)
        {
            classDatabaseEditor classDatabaseEditor = new classDatabaseEditor();
            groupColumnControl.Enabled = buttonTableDrop.Enabled = buttonTableTruncate.Enabled = !(groupDatabases.Enabled = groupDatabaseControl.Enabled = buttonTableNew.Enabled = comboTables.Enabled = !comboTables.Enabled);
            buttonSelectTable.Text = (comboTables.Enabled) ? "Select" : "Unselect";
            
            if (groupColumnControl.Enabled)
            {
                ShowColumn(comboDatabase.SelectedItem.ToString(), comboTables.SelectedItem.ToString());
            }
            else
            {
                ShowTables(comboDatabase.SelectedItem.ToString());
            }
        }

        #endregion

        #region Events

        private void comboDatabase_DropDown(object sender, EventArgs e)
        {
            classDatabaseEditor classDatabase = new classDatabaseEditor();
            comboDatabase.DataSource = classDatabase.GetDatabaseList();
            comboDatabase.SelectedIndex = -1;
        }

        private void comboDatabase_SelectedIndexChanged(object sender, EventArgs e)
        {
            buttonSelect.Enabled = (comboDatabase.SelectedIndex != -1) ? true : false;
        }

        private void comboTables_DropDown(object sender, EventArgs e)
        {
            classDatabaseEditor classDatabase = new classDatabaseEditor();
            comboTables.DataSource = classDatabase.GetTableList(comboDatabase.SelectedItem.ToString());
            comboTables.SelectedIndex = -1;
        }

        private void comboTables_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void numericValues_ValueChanged(object sender, EventArgs e)
        {
            AddTypeValueComboBox();
        }

        private void comboType_SelectedIndexChanged(object sender, EventArgs e)
        {
            numericLength.Value = 0;
            labelType.Text = (numericLength.Value != 0) ? string.Format("{0}({1})", comboType.SelectedItem.ToString(), numericLength.Value) : comboType.SelectedItem.ToString(); 
        }
        private void numericLength_ValueChanged(object sender, EventArgs e)
        {
            labelType.Text = (numericLength.Value != 0) ? string.Format("{0}({1})", comboType.SelectedItem.ToString(), numericLength.Value) : comboType.SelectedItem.ToString();
        }

        #endregion

        #region Methods

        public void ShowDatabases()
        {
            classDatabaseEditor classDatabaseEditor = new classDatabaseEditor();
            dataVisualServer.DataSource = classDatabaseEditor.GetDatabaseList().Select(x => new { Value = x }).ToList();
            dataVisualServer.Columns[0].HeaderText = "Databases";
            dataVisualServer.Columns[0].AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            groupServerVisual.Text = "Server";
        }

        public void ShowTables(string TableName)
        {
            classDatabaseEditor classDatabaseEditor = new classDatabaseEditor();
            dataVisualServer.DataSource = classDatabaseEditor.GetTableList(TableName).Select(x => new { Value = x }).ToList();
            groupServerVisual.Text = string.Format("Showing tables from [{0}]", (dataVisualServer.Columns[0].HeaderText = TableName));
            dataVisualServer.Columns[0].AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
        }

        public void ShowColumn(string DatabaseName, string ColumnName)
        {
            classDatabaseEditor classDatabaseEditor = new classDatabaseEditor();
            dataVisualServer.DataSource = classDatabaseEditor.GetColumnList(DatabaseName, ColumnName).Select(x => new { Value = x }).ToList();
            comboColumn.DataSource = classDatabaseEditor.GetComboColumnList(DatabaseName, ColumnName);
            groupServerVisual.Text = string.Format("Showing tables from [{0}]", (dataVisualServer.Columns[0].HeaderText = ColumnName));
            dataVisualServer.Columns[0].AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
        }

        public void AddTypeValueComboBox()
        {
            dataValues.Rows.Clear();
            for (int i = 0; i < numericValues.Value; i++)
            {
                dataValues.Rows.Add();
            }
        }



        #endregion

    }
}
