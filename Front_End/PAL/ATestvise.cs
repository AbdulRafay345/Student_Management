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
    public partial class ATestvise : Form
    {
        public ATestvise()
        {
            InitializeComponent();
        }

        private void comboBox2_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            AResult a = new AResult();
            a.Show();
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
            try
            {
                if (cmbclass.SelectedItem == null || cmbsec.SelectedItem == null || cmbtest.SelectedItem == null)
                {
                    MessageBox.Show("Please select Class, Section, and Test.");
                    return;
                }

                int classId = Convert.ToInt32(cmbclass.SelectedItem.ToString());
                string section = cmbsec.SelectedItem.ToString();
                string testName = cmbtest.SelectedItem.ToString();

                DataTable result = DAL.DBQuery.Testvise(classId, section, testName);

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

        private void ATestvise_Load(object sender, EventArgs e)
        {

        }
    }
}
