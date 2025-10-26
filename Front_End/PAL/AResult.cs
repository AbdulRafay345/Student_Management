using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Front_End.PAL
{
    public partial class AResult : Form
    {
        public AResult()
        {
            InitializeComponent();
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            ATestvise a = new ATestvise();
            a.Show();
            this.Hide();
        }

        private void button5_Click(object sender, EventArgs e)
        {
            if (BAL.LogTname.Type == "Teacher")
            {
                TDashBoard t = new TDashBoard();
                t.Show();
                this.Hide();
            }
            else
            {
                ADashBoard a = new ADashBoard();
                a.Show();
                this.Hide();
            }
            
        }

        private void button3_Click(object sender, EventArgs e)
        {
            ASectionvise a = new ASectionvise();
            a.Show();
            this.Hide();
        }

        private void button4_Click(object sender, EventArgs e)
        {
            ASubjectVise a = new ASubjectVise();
            a.Show();
            this.Hide();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            AStudentvise a = new AStudentvise();
            a.Show();
            this.Hide();
        }

        private void AResult_Load(object sender, EventArgs e)
        {

        }
    }
}
