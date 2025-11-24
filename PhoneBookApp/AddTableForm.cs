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
    public partial class AddTableForm : Form
    {
        public AddTableForm()
        {
            InitializeComponent();
        }

        private void AddTableForm_Load(object sender, EventArgs e)
        {

        }
        public string TableName { get; private set; }
        public string TablePhone { get; private set; }

        private void buttonOK_Click(object sender, EventArgs e)
        {
            TableName = textBoxName.Text;
            TablePhone = textBoxPhone.Text;
            this.DialogResult = DialogResult.OK;
            this.Close();
        }

        private void buttonCancel_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Cancel;
            this.Close();
        }
    }
}
