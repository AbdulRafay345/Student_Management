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
    public partial class PSection : Form
    {
        public PSection()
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
            cmbsec.Items.Clear();
            int Cname = Convert.ToInt32(cmbclass.SelectedItem.ToString());
            SqlDataReader reader = DAL.DBQuery.AddSec(Cname);
            while (reader.Read())
            {
                cmbsec.Items.Add(reader["Sec"].ToString());
            }
            reader.Close();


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
            if (cmbclass.SelectedItem == null ||
        cmbtest.SelectedItem == null ||
        cmbsec.SelectedItem == null)
            {
                MessageBox.Show("Please select Class, Test Name, and Section.");
                return;
            }

            int classId = Convert.ToInt32(cmbclass.SelectedItem.ToString());
            string testName = cmbtest.SelectedItem.ToString();
            string section = cmbsec.SelectedItem.ToString();

            DataTable dt = DAL.DBQuery.GetStudentResultsSeparate(classId, testName, section);

            dataGridView1.DataSource = dt;
        }

        private void button1_Click(object sender, EventArgs e)
        {

            Postion p = new Postion();
            p.Show();
            this.Hide();
        }
    }
}
