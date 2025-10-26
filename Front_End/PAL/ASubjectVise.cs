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
    public partial class ASubjectVise : Form
    {
        public ASubjectVise()
        {
            InitializeComponent();
        }

        private void panel1_Paint(object sender, PaintEventArgs e)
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

        private void btnView_Click(object sender, EventArgs e)
        {
            try
            {
                if (cmbclass.SelectedItem == null || cmbsec.SelectedItem == null || cmbsub.SelectedItem == null)
                {
                    MessageBox.Show("Please select Class, Section, and Test.");
                    return;
                }

                int classId = Convert.ToInt32(cmbclass.SelectedItem.ToString());
                string section = cmbsec.SelectedItem.ToString();
                string sub = cmbsub.SelectedItem.ToString();

                DataTable result = DAL.DBQuery.Subjectvise(classId, section, sub);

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
        }

        private void cmbsec_SelectedIndexChanged(object sender, EventArgs e)
        {
            string sec = cmbsec.Text;
            int cname = Convert.ToInt16(cmbclass.Text);
            cmbsub.Items.Clear();
            SqlDataReader read = DAL.DBQuery.AddSub(cname, sec);
            while (read.Read())
            {
                cmbsub.Items.Add(read["SubName"].ToString());
            }
            read.Close();
        }
    }
}
