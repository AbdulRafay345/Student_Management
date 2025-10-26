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
    public partial class Pclass : Form
    {
        public Pclass()
        {
            InitializeComponent();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            Postion p = new Postion();
            p.Show();
            this.Hide();
        }

        private void cmbclass_SelectedIndexChanged(object sender, EventArgs e)
        {
            int Cname = Convert.ToInt32(cmbclass.SelectedItem.ToString());
            cmbtest.Items.Clear();
            SqlDataReader r = DAL.DBQuery.AddTest(Cname);
            while (r.Read())
            {
                cmbtest.Items.Add(r["tName"].ToString());
            }
            r.Close();
        }

        private void btnView_Click(object sender, EventArgs e)
        {
            // Validate selection
            if (cmbclass.SelectedItem == null || cmbtest.SelectedItem == null)
            {
                MessageBox.Show("Please select Class and Test Name.");
                return;
            }

            // Convert class to int
            int classId = Convert.ToInt32(cmbclass.SelectedItem.ToString());
            string testName = cmbtest.SelectedItem.ToString();

            // Fetch DataTable
            DataTable dt = DAL.DBQuery.GetStudentResultsSeparate(classId, testName);

            // Bind to GridView
            dataGridView1.DataSource = dt;
        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void label3_Click(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            Postion p = new Postion();
            p.Show();
            this.Hide();
        }
    }
}
