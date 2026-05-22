using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Practice_Prac6
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            // TODO: This line of code loads data into the 'ist3dnDataSet.Book' table. You can move, or remove it, as needed.
            this.bookTableAdapter.Fill(this.ist3dnDataSet.Book);

        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            
        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {
            bookTableAdapter.FillBySearchBook(ist3dnDataSet.Book, textBox1.Text);
        }

        private void button1_Click(object sender, EventArgs e)
        {
            bookTableAdapter.UpdateQuery(int.Parse(textBox2.Text), dataGridView1.CurrentRow.Cells[0].Value.ToString());
            bookTableAdapter.Fill(ist3dnDataSet.Book);
        }

        private void dataGridView1_CellContentDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            dataGridView2.Rows.Add(
                dataGridView1.CurrentRow.Cells[0].Value.ToString(),
                dataGridView1.CurrentRow.Cells[1].Value.ToString());

            decimal total = 0;
            foreach (DataGridViewRow row in dataGridView2.Rows)
            {
                if (row.Cells[1].Value != null)
                {
                    total += Convert.ToDecimal(row.Cells[1].Value);
                }
            }
            textBox3.Text = total.ToString("C2");
               
        }
    }
}
