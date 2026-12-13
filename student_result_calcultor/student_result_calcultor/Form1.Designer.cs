namespace student_result_calcultor
{
    partial class Form1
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
            this.lblstudentResult = new System.Windows.Forms.Label();
            this.lbldatabase = new System.Windows.Forms.Label();
            this.lblprograming = new System.Windows.Forms.Label();
            this.lblname = new System.Windows.Forms.Label();
            this.lblnetwoking = new System.Windows.Forms.Label();
            this.txtNetwoking = new System.Windows.Forms.TextBox();
            this.txtDatebase = new System.Windows.Forms.TextBox();
            this.txtProgramming = new System.Windows.Forms.TextBox();
            this.txtStudentName = new System.Windows.Forms.TextBox();
            this.btnCalculate = new System.Windows.Forms.Button();
            this.panel1 = new System.Windows.Forms.Panel();
            this.lblStatus = new System.Windows.Forms.Label();
            this.llbGrade = new System.Windows.Forms.Label();
            this.lblAvarage = new System.Windows.Forms.Label();
            this.lblTotal = new System.Windows.Forms.Label();
            this.lblresultStatus = new System.Windows.Forms.Label();
            this.lblgr = new System.Windows.Forms.Label();
            this.lblAverage = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.panel1.SuspendLayout();
            this.SuspendLayout();
            // 
            // lblstudentResult
            // 
            this.lblstudentResult.AutoSize = true;
            this.lblstudentResult.Location = new System.Drawing.Point(234, 19);
            this.lblstudentResult.Name = "lblstudentResult";
            this.lblstudentResult.Size = new System.Drawing.Size(252, 20);
            this.lblstudentResult.TabIndex = 0;
            this.lblstudentResult.Text = "STUDENT RESULT CALCULTOR";
            // 
            // lbldatabase
            // 
            this.lbldatabase.AutoSize = true;
            this.lbldatabase.Location = new System.Drawing.Point(125, 225);
            this.lbldatabase.Name = "lbldatabase";
            this.lbldatabase.Size = new System.Drawing.Size(130, 20);
            this.lbldatabase.TabIndex = 1;
            this.lbldatabase.Text = "Database Marks:";
            // 
            // lblprograming
            // 
            this.lblprograming.AutoSize = true;
            this.lblprograming.Location = new System.Drawing.Point(125, 180);
            this.lblprograming.Name = "lblprograming";
            this.lblprograming.Size = new System.Drawing.Size(141, 20);
            this.lblprograming.TabIndex = 2;
            this.lblprograming.Text = "Programing Marks:";
            // 
            // lblname
            // 
            this.lblname.AutoSize = true;
            this.lblname.Location = new System.Drawing.Point(125, 124);
            this.lblname.Name = "lblname";
            this.lblname.Size = new System.Drawing.Size(116, 20);
            this.lblname.TabIndex = 3;
            this.lblname.Text = "Student Name:";
            // 
            // lblnetwoking
            // 
            this.lblnetwoking.AutoSize = true;
            this.lblnetwoking.Location = new System.Drawing.Point(125, 290);
            this.lblnetwoking.Name = "lblnetwoking";
            this.lblnetwoking.Size = new System.Drawing.Size(139, 20);
            this.lblnetwoking.TabIndex = 4;
            this.lblnetwoking.Text = "Networking Marks:";
            this.lblnetwoking.Click += new System.EventHandler(this.label5_Click);
            // 
            // txtNetwoking
            // 
            this.txtNetwoking.Location = new System.Drawing.Point(334, 284);
            this.txtNetwoking.Name = "txtNetwoking";
            this.txtNetwoking.Size = new System.Drawing.Size(230, 26);
            this.txtNetwoking.TabIndex = 3;
            // 
            // txtDatebase
            // 
            this.txtDatebase.Location = new System.Drawing.Point(334, 239);
            this.txtDatebase.Name = "txtDatebase";
            this.txtDatebase.Size = new System.Drawing.Size(230, 26);
            this.txtDatebase.TabIndex = 2;
            // 
            // txtProgramming
            // 
            this.txtProgramming.Location = new System.Drawing.Point(334, 177);
            this.txtProgramming.Name = "txtProgramming";
            this.txtProgramming.Size = new System.Drawing.Size(230, 26);
            this.txtProgramming.TabIndex = 1;
            this.txtProgramming.TextChanged += new System.EventHandler(this.textBox3_TextChanged);
            // 
            // txtStudentName
            // 
            this.txtStudentName.Location = new System.Drawing.Point(334, 124);
            this.txtStudentName.Name = "txtStudentName";
            this.txtStudentName.Size = new System.Drawing.Size(230, 26);
            this.txtStudentName.TabIndex = 0;
            // 
            // btnCalculate
            // 
            this.btnCalculate.Location = new System.Drawing.Point(282, 356);
            this.btnCalculate.Name = "btnCalculate";
            this.btnCalculate.Size = new System.Drawing.Size(219, 39);
            this.btnCalculate.TabIndex = 9;
            this.btnCalculate.Text = "Calculate Result";
            this.btnCalculate.UseVisualStyleBackColor = true;
            this.btnCalculate.Click += new System.EventHandler(this.btnCalculate_Click);
            // 
            // panel1
            // 
            this.panel1.BackColor = System.Drawing.SystemColors.Info;
            this.panel1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.panel1.Controls.Add(this.lblStatus);
            this.panel1.Controls.Add(this.llbGrade);
            this.panel1.Controls.Add(this.lblAvarage);
            this.panel1.Controls.Add(this.lblTotal);
            this.panel1.Controls.Add(this.lblresultStatus);
            this.panel1.Controls.Add(this.lblgr);
            this.panel1.Controls.Add(this.lblAverage);
            this.panel1.Controls.Add(this.label1);
            this.panel1.Location = new System.Drawing.Point(102, 429);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(525, 111);
            this.panel1.TabIndex = 10;
            this.panel1.Paint += new System.Windows.Forms.PaintEventHandler(this.panel1_Paint);
            // 
            // lblStatus
            // 
            this.lblStatus.BackColor = System.Drawing.SystemColors.ControlLightLight;
            this.lblStatus.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.lblStatus.Location = new System.Drawing.Point(208, 89);
            this.lblStatus.Name = "lblStatus";
            this.lblStatus.Size = new System.Drawing.Size(190, 20);
            this.lblStatus.TabIndex = 7;
            // 
            // llbGrade
            // 
            this.llbGrade.BackColor = System.Drawing.SystemColors.ControlLightLight;
            this.llbGrade.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.llbGrade.Location = new System.Drawing.Point(208, 59);
            this.llbGrade.Name = "llbGrade";
            this.llbGrade.Size = new System.Drawing.Size(190, 20);
            this.llbGrade.TabIndex = 6;
            // 
            // lblAvarage
            // 
            this.lblAvarage.BackColor = System.Drawing.SystemColors.ControlLightLight;
            this.lblAvarage.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.lblAvarage.Location = new System.Drawing.Point(208, 32);
            this.lblAvarage.Name = "lblAvarage";
            this.lblAvarage.Size = new System.Drawing.Size(190, 20);
            this.lblAvarage.TabIndex = 5;
            // 
            // lblTotal
            // 
            this.lblTotal.BackColor = System.Drawing.SystemColors.ControlLightLight;
            this.lblTotal.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.lblTotal.Location = new System.Drawing.Point(208, 0);
            this.lblTotal.Name = "lblTotal";
            this.lblTotal.Size = new System.Drawing.Size(190, 23);
            this.lblTotal.TabIndex = 4;
            // 
            // lblresultStatus
            // 
            this.lblresultStatus.AutoSize = true;
            this.lblresultStatus.Location = new System.Drawing.Point(3, 90);
            this.lblresultStatus.Name = "lblresultStatus";
            this.lblresultStatus.Size = new System.Drawing.Size(103, 20);
            this.lblresultStatus.TabIndex = 3;
            this.lblresultStatus.Text = "Result status";
            this.lblresultStatus.Click += new System.EventHandler(this.label4_Click);
            // 
            // lblgr
            // 
            this.lblgr.AutoSize = true;
            this.lblgr.Location = new System.Drawing.Point(22, 59);
            this.lblgr.Name = "lblgr";
            this.lblgr.Size = new System.Drawing.Size(54, 20);
            this.lblgr.TabIndex = 2;
            this.lblgr.Text = "Grade";
            // 
            // lblAverage
            // 
            this.lblAverage.AutoSize = true;
            this.lblAverage.Location = new System.Drawing.Point(22, 33);
            this.lblAverage.Name = "lblAverage";
            this.lblAverage.Size = new System.Drawing.Size(68, 20);
            this.lblAverage.TabIndex = 1;
            this.lblAverage.Text = "Average";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(22, 13);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(95, 20);
            this.label1.TabIndex = 0;
            this.label1.Text = "Total Marks:";
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 599);
            this.Controls.Add(this.panel1);
            this.Controls.Add(this.btnCalculate);
            this.Controls.Add(this.txtStudentName);
            this.Controls.Add(this.txtProgramming);
            this.Controls.Add(this.txtDatebase);
            this.Controls.Add(this.txtNetwoking);
            this.Controls.Add(this.lblnetwoking);
            this.Controls.Add(this.lblname);
            this.Controls.Add(this.lblprograming);
            this.Controls.Add(this.lbldatabase);
            this.Controls.Add(this.lblstudentResult);
            this.Name = "Form1";
            this.Text = "Form1";
            this.Load += new System.EventHandler(this.Form1_Load);
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lblstudentResult;
        private System.Windows.Forms.Label lbldatabase;
        private System.Windows.Forms.Label lblprograming;
        private System.Windows.Forms.Label lblname;
        private System.Windows.Forms.Label lblnetwoking;
        private System.Windows.Forms.TextBox txtNetwoking;
        private System.Windows.Forms.TextBox txtDatebase;
        private System.Windows.Forms.TextBox txtProgramming;
        private System.Windows.Forms.TextBox txtStudentName;
        private System.Windows.Forms.Button btnCalculate;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Label lblresultStatus;
        private System.Windows.Forms.Label lblgr;
        private System.Windows.Forms.Label lblAverage;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label lblStatus;
        private System.Windows.Forms.Label llbGrade;
        private System.Windows.Forms.Label lblAvarage;
        private System.Windows.Forms.Label lblTotal;
    }
}

