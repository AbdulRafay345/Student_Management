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
    public partial class Postion : Form
    {
        public Postion()
        {
            InitializeComponent();
        }

        private void btnPclass_Click(object sender, EventArgs e)
        {
            Pclass a = new Pclass();
            a.Show();
            this.Hide();
        }

        private void btnPsec_Click(object sender, EventArgs e)
        {
            PSection s = new PSection();
            s.Show();
            this.Hide();
        }

        private void btnback_Click(object sender, EventArgs e)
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

        private void button1_Click(object sender, EventArgs e)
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
    }
}
