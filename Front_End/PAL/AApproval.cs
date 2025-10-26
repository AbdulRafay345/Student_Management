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
    public partial class AApproval : Form
    {
        public AApproval()
        {
            InitializeComponent();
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

        private void button3_Click(object sender, EventArgs e)
        {

            ADashBoard a = new ADashBoard();
            a.Show();
            this.Hide();
        }

        private void button1_Click(object sender, EventArgs e)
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

                DataTable result = DAL.DBQuery.LoadForEmail(classId, section, testName,"Unproved");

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

        private void button2_Click(object sender, EventArgs e)
        {
            try
            {
                int classId = Convert.ToInt32(cmbclass.SelectedItem);
                string section = cmbsec.SelectedItem.ToString();
                string test = cmbtest.SelectedItem.ToString();

                DataTable dt = DAL.DBQuery.GetStudentResultsForEmail(classId, section, test);

                foreach (DataRow row in dt.Rows)
                {
                    string name = row["SName"].ToString();
                    string email = row["Email"].ToString();
                    string subject = "Your Test Result";
                    string body = $"Dear {name},\n\n" +
                                  $"Subject: {row["Subject_Name"]}\n" +
                                  $"Test: {row["Test_Name"]}\n" +
                                  $"Gained Marks: {row["Gain_Marks"]}/{row["Passing_Marks"]}\n" +
                                  $"Percentage: {row["Percentage"]}\n" +
                                  $"Regards,\nExcutive Science Academy";

                    try
                    {
                        BAL.EmailHelper.SendEmail(email, subject, body);
                        DAL.DBQuery.UpdateStatus(classId, test, "Approved");

                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("Failed to send to " + email + ": " + ex.Message);
                    }
                }
                MessageBox.Show("Send Successfully");
            }
            catch (Exception)
            {
                MessageBox.Show("Something Went wrong!!!");
            }
        }

        private void AApproval_Load(object sender, EventArgs e)
        {

        }
    }
}
