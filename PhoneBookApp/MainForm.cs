using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace PhoneBookApp
{
    public partial class MainForm : Form
    {
        public MainForm()
        {
            InitializeComponent();
        }

        private void MainForm_Load(object sender, EventArgs e)
        {
            // TODO: This line of code loads data into the 'phoneBookDataSet.Table' table. You can move, or remove it, as needed.
            this.tableTableAdapter.Fill(this.phoneBookDataSet.Table);

        }

        private void tableBindingNavigatorSaveItem_Click(object sender, EventArgs e)
        {
            this.Validate();
            this.tableBindingSource.EndEdit();
            this.tableAdapterManager.UpdateAll(this.phoneBookDataSet);

        }

        private void buttonSave_Click(object sender, EventArgs e)
        {
            this.Validate();
            tableBindingSource.EndEdit();
            tableAdapterManager.UpdateAll(phoneBookDataSet);
        }

        private void buttonDelete_Click(object sender, EventArgs e)
        {
            tableBindingSource.RemoveCurrent();
            tableBindingSource.EndEdit();
            tableAdapterManager.UpdateAll(phoneBookDataSet);
        }

        private void tableDataGridView_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void buttonAdd_Click(object sender, EventArgs e)
        {
            AddTableForm dlg = new AddTableForm();

            if (dlg.ShowDialog() == DialogResult.OK)
            {
                var newRow = phoneBookDataSet.Table.NewTableRow();
                newRow.Name = dlg.TableName;
                newRow.Phone = dlg.TablePhone;

                phoneBookDataSet.Table.AddTableRow(newRow);

                tableBindingSource.EndEdit();
                tableAdapterManager.UpdateAll(phoneBookDataSet);
            }
        }
    }
}
