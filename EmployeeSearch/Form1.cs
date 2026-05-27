using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace EmployeeSearch
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            // TODO: This line of code loads data into the 'personelDataSet.Table' table. You can move, or remove it, as needed.
            this.tableTableAdapter.Fill(this.personelDataSet.Table);

        }
        // Get the search term from the text box, reload the table data,
        // then filter the DataGridView to show only rows where the name
        // contains a full or partial match of the search term.
        private void Searchbutton_Click(object sender, EventArgs e)
        {
            string Name = Search.Text;
            this.tableTableAdapter.Fill(this.personelDataSet.Table);
            (this.personelDataSet.Table as System.Data.DataTable).DefaultView.RowFilter = "Name LIKE '%" + Name + "%'" ;
            dataGridView1.DataSource = (this.personelDataSet.Table as System.Data.DataTable).DefaultView;
        }
    }
}
