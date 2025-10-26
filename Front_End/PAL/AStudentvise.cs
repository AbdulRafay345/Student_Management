using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Data.SqlClient;
namespace Front_End.PAL
{
    public partial class AStudentvise : Form
    {
        public AStudentvise()
        {
            InitializeComponent();
        }

        private void label4_Click(object sender, EventArgs e)
        {

        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void button2_Click(object sender, EventArgs e)
        {
            AResult a = new AResult();
            a.Show();
            this.Hide();
        }

        private void btnView_Click(object sender, EventArgs e)
        {
            try
            {
                if (txtrno == null || txtsname == null)
                {
                    MessageBox.Show("Please select Student_ID and Student Name.");
                    return;
                }

                int SId = Convert.ToInt32(txtrno.Text);
                string sname = txtsname.Text;
                

                DataTable result = DAL.DBQuery.Studentvise(SId,sname);

                if (result.Rows.Count > 0)
                {
                    dataGridView1.DataSource = result;
                }
                else
                {
                    MessageBox.Show("No records found.");
                    dataGridView1.DataSource = null;
                }
            }
            catch (Exception)
            {
                MessageBox.Show("Error!!!");
            }
        }
    }
}
