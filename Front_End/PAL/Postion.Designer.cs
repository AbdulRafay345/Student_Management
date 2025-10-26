namespace Front_End.PAL
{
    partial class Postion
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.btnPclass = new System.Windows.Forms.Button();
            this.btnPsec = new System.Windows.Forms.Button();
            this.button1 = new System.Windows.Forms.Button();
            this.panel1 = new System.Windows.Forms.Panel();
            this.Position = new System.Windows.Forms.Label();
            this.panel1.SuspendLayout();
            this.SuspendLayout();
            // 
            // btnPclass
            // 
            this.btnPclass.BackColor = System.Drawing.Color.Navy;
            this.btnPclass.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnPclass.ForeColor = System.Drawing.Color.White;
            this.btnPclass.Location = new System.Drawing.Point(119, 204);
            this.btnPclass.Name = "btnPclass";
            this.btnPclass.Size = new System.Drawing.Size(219, 84);
            this.btnPclass.TabIndex = 0;
            this.btnPclass.Text = "Class Vise";
            this.btnPclass.UseVisualStyleBackColor = false;
            this.btnPclass.Click += new System.EventHandler(this.btnPclass_Click);
            // 
            // btnPsec
            // 
            this.btnPsec.BackColor = System.Drawing.Color.Navy;
            this.btnPsec.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnPsec.ForeColor = System.Drawing.Color.White;
            this.btnPsec.Location = new System.Drawing.Point(119, 371);
            this.btnPsec.Name = "btnPsec";
            this.btnPsec.Size = new System.Drawing.Size(219, 89);
            this.btnPsec.TabIndex = 1;
            this.btnPsec.Text = "Section Vise";
            this.btnPsec.UseVisualStyleBackColor = false;
            this.btnPsec.Click += new System.EventHandler(this.btnPsec_Click);
            // 
            // button1
            // 
            this.button1.BackColor = System.Drawing.Color.White;
            this.button1.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.button1.ForeColor = System.Drawing.Color.Red;
            this.button1.Location = new System.Drawing.Point(294, 639);
            this.button1.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(175, 56);
            this.button1.TabIndex = 11;
            this.button1.Text = "Back";
            this.button1.UseVisualStyleBackColor = false;
            this.button1.Click += new System.EventHandler(this.button1_Click);
            // 
            // panel1
            // 
            this.panel1.BackColor = System.Drawing.Color.RoyalBlue;
            this.panel1.Controls.Add(this.Position);
            this.panel1.Controls.Add(this.btnPclass);
            this.panel1.Controls.Add(this.button1);
            this.panel1.Controls.Add(this.btnPsec);
            this.panel1.Location = new System.Drawing.Point(0, 1);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(473, 707);
            this.panel1.TabIndex = 12;
            // 
            // Position
            // 
            this.Position.AutoSize = true;
            this.Position.BackColor = System.Drawing.Color.Navy;
            this.Position.Font = new System.Drawing.Font("Microsoft Sans Serif", 24F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Position.ForeColor = System.Drawing.Color.White;
            this.Position.Location = new System.Drawing.Point(127, 62);
            this.Position.Name = "Position";
            this.Position.Size = new System.Drawing.Size(202, 55);
            this.Position.TabIndex = 12;
            this.Position.Text = "Position";
            // 
            // Postion
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(473, 708);
            this.Controls.Add(this.panel1);
            this.Name = "Postion";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Postion";
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Button btnPclass;
        private System.Windows.Forms.Button btnPsec;
        private System.Windows.Forms.Button button1;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Label Position;
    }
}