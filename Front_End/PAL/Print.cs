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
    public partial class Print : Form
    {
        DataGridViewRow _selectedRowToPrint;

        public Print()
        {
            InitializeComponent();
        }

        private void btnView_Click(object sender, EventArgs e)
        {
            try
            {
                int? studentId = null;
                if (!string.IsNullOrWhiteSpace(txtid.Text))
                    studentId = Convert.ToInt32(txtid.Text);

                // Student Name le lo
                string studentName = txtname.Text;

                // DataTable le aao
                DataTable dt = DAL.DBQuery.GetStudentResultsByStudent(studentId, studentName);

                // DataGridView mein show karo
                dataGridView1.DataSource = dt;
            }
            catch (Exception)
            {
                MessageBox.Show("Something Went wrong!!!");
            }
            
        }

        private void button2_Click(object sender, EventArgs e)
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

        private void printDocument1_PrintPage(object sender, System.Drawing.Printing.PrintPageEventArgs e)
        {
             if (_selectedRowToPrint == null)
                {
                    e.Cancel = true;
                    return;
                }

                // Fonts
                Font titleFont = new Font("Arial", 20, FontStyle.Bold);
                Font subTitleFont = new Font("Arial", 14, FontStyle.Bold);
                Font labelFont = new Font("Arial", 12, FontStyle.Bold);
                Font bodyFont = new Font("Arial", 12);
                Brush brush = Brushes.Black;

                int pageWidth = e.PageBounds.Width;
                int y = 60;

                // Centered Title
                string title = "Executive Science Academy";
                SizeF titleSize = e.Graphics.MeasureString(title, titleFont);
                e.Graphics.DrawString(title, titleFont, brush, (pageWidth - titleSize.Width) / 2, y);
                y += 40;

                string subTitle = "STUDENT RESULT CARD";
                SizeF subSize = e.Graphics.MeasureString(subTitle, subTitleFont);
                e.Graphics.DrawString(subTitle, subTitleFont, brush, (pageWidth - subSize.Width) / 2, y);
                y += 50;

                // Student Info
                int xLeft = 100;

                e.Graphics.DrawString($"Student ID: {_selectedRowToPrint.Cells["Student_ID"].Value}", labelFont, brush, xLeft, y);
                y += 25;
                e.Graphics.DrawString($"Student Name: {_selectedRowToPrint.Cells["Student_Name"].Value}", labelFont, brush, xLeft, y);
                y += 25;
                e.Graphics.DrawString($"Class: {_selectedRowToPrint.Cells["Class"].Value}", labelFont, brush, xLeft, y);
                y += 25;
                e.Graphics.DrawString($"Section: {_selectedRowToPrint.Cells["Section"].Value}", labelFont, brush, xLeft, y);
                y += 35;

                // Horizontal Line
                e.Graphics.DrawLine(Pens.Black, 80, y, pageWidth - 80, y);
                y += 10;

                // Table Headers
                int xTest = 100;
                int xGained = 300;
                int xTotal = 450;
                int xPerc = 600;

                e.Graphics.DrawString("Test Name", labelFont, brush, xTest, y);
                e.Graphics.DrawString("Gained Marks", labelFont, brush, xGained, y);
                e.Graphics.DrawString("Total Marks", labelFont, brush, xTotal, y);
                e.Graphics.DrawString("Percentage", labelFont, brush, xPerc, y);
                y += 25;

                e.Graphics.DrawLine(Pens.Black, 80, y, pageWidth - 80, y);
                y += 10;

                // Data Row
                string testName = _selectedRowToPrint.Cells["Test_Name"].Value.ToString();
                string gainedMarks = _selectedRowToPrint.Cells["Total_Gain_Marks"].Value.ToString();
                string totalMarks = _selectedRowToPrint.Cells["Total_Marks"].Value.ToString();
                string percentage = _selectedRowToPrint.Cells["Percentage"].Value.ToString() + "%";

                e.Graphics.DrawString(testName, bodyFont, brush, xTest, y);
                e.Graphics.DrawString(gainedMarks, bodyFont, brush, xGained, y);
                e.Graphics.DrawString(totalMarks, bodyFont, brush, xTotal, y);
                e.Graphics.DrawString(percentage, bodyFont, brush, xPerc, y);
                y += 30;

                // Bottom Line
                e.Graphics.DrawLine(Pens.Black, 80, y, pageWidth - 80, y);
                y += 30;

                // Footer
                e.Graphics.DrawString($"Printed on: {DateTime.Now.ToShortDateString()}", bodyFont, brush, xLeft, y);
        }

        private void Print_Load(object sender, EventArgs e)
        {

        }

        private void btnPrint_Click(object sender, EventArgs e)
        {
            if (dataGridView1.SelectedRows.Count == 0)
            {
                MessageBox.Show("Please select a row to print.");
                return;
            }

            // Get selected row
            _selectedRowToPrint = dataGridView1.SelectedRows[0];

            // Attach print document
            printPreviewDialog1.Document = printDocument1;

            // Set zoom
            foreach (Control control in printPreviewDialog1.Controls)
            {
                if (control is PrintPreviewControl previewControl)
                {
                    previewControl.Zoom = 1.5; // Zoom level
                    break;
                }
            }

            // Show preview
            printPreviewDialog1.ShowDialog();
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
