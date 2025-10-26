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
    public partial class TAddSchedule : Form
    {
        public TAddSchedule()
        {
            InitializeComponent();
        }

        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
            cmbSec.Items.Clear();
            int Cname = Convert.ToInt32(cmbclass.SelectedItem.ToString());
            SqlDataReader reader = DAL.DBQuery.AddSec(Cname);
            while (reader.Read())
            {
                cmbSec.Items.Add(reader["Sec"].ToString());
            }
            reader.Close();


            

            cmbTest.Items.Clear();
            SqlDataReader r = DAL.DBQuery.AddTest(Cname);
            while (r.Read())
            {
                cmbTest.Items.Add(r["tName"].ToString());
            }
            r.Close();

        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            try
            {
                string Cname = cmbclass.Text;
                string sub = cmbSub.Text;
                string sec = cmbSec.Text;
                string date = dtp.Text;
                int pmark = Convert.ToInt16(txtPass.Text);
                int tmark = Convert.ToInt16(txtTotal.Text);
                string tname = cmbTest.Text;
               
                if (cmbclass.Text == "")
                {
                    MessageBox.Show("Something Went wrong!!!");
                }
                else if (cmbSub.Text == "")
                {
                    MessageBox.Show("Something Went wrong!!!");
                }
                else if (cmbSec.Text == "")
                {
                    MessageBox.Show("Something Went wrong!!!");
                }
                else if (dtp.Text == "")
                {
                    MessageBox.Show("Something Went wrong!!!");
                }
                else if (cmbTest.Text == "")
                {
                    MessageBox.Show("Something Went wrong!!!");
                }
                else if (txtPass.Text == "")
                {
                    MessageBox.Show("Something Went wrong!!!");
                }
                else if (txtTotal.Text == "")
                {
                    MessageBox.Show("Something Went wrong!!!");
                }
                else if (pmark <= 0 || pmark>tmark)
                {
                    MessageBox.Show("Something went Wrong!!");
                }
                else if (tmark <= 0)
                {
                    MessageBox.Show("Something went Wrong!!");
                }
                else
                {
                    DAL.DBQuery.AddSchedule(Cname, sec, sub, tname, date, tmark, pmark);
                    MessageBox.Show("Schedule Added Successfully");

                    cmbclass.Text = "";
                    cmbSec.Text = "";
                    cmbSub.Text = "";
                    cmbTest.Text = "";
                    txtPass.Text = "";
                    txtTotal.Text = "";
                }
            }
            catch (Exception)
            {
                MessageBox.Show("Something Went Wrong!!!");
            }
            
        }

        private void cmbSec_SelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {
                string sec = cmbSec.Text;
                int cname = Convert.ToInt16(cmbclass.Text);
                cmbSub.Items.Clear();
                SqlDataReader read = DAL.DBQuery.AddSub(cname, sec);
                while (read.Read())
                {
                    cmbSub.Items.Add(read["SubName"].ToString());
                }
                read.Close();
            }
            catch (Exception)
            {
                MessageBox.Show("Something Went Wrong!!!");
            }
            
        }

        private void button1_Click(object sender, EventArgs e)
        {
            TSchedule t = new TSchedule();
            t.Show();
            this.Hide();
        }

        private void button5_Click(object sender, EventArgs e)
        {
            TSchedule a = new TSchedule();
            a.Show();
            this.Hide();
        }

        private void txtTotal_TextChanged(object sender, EventArgs e)
        {

        }
    }
}
