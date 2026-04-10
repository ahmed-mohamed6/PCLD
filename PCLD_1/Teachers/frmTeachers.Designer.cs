namespace PCLD_1.Teachers
{
    partial class frmTeachers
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
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            this.btnAddNewTeacher = new System.Windows.Forms.Button();
            this.btnShowAllTeachers = new System.Windows.Forms.Button();
            this.btnFindTeacher = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            this.SuspendLayout();
            // 
            // pictureBox1
            // 
            this.pictureBox1.BackColor = System.Drawing.Color.Black;
            this.pictureBox1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pictureBox1.Image = global::PCLD_1.Properties.Resources.training;
            this.pictureBox1.Location = new System.Drawing.Point(0, 0);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new System.Drawing.Size(1009, 566);
            this.pictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pictureBox1.TabIndex = 0;
            this.pictureBox1.TabStop = false;
            // 
            // btnAddNewTeacher
            // 
            this.btnAddNewTeacher.BackColor = System.Drawing.SystemColors.ControlDark;
            this.btnAddNewTeacher.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnAddNewTeacher.Location = new System.Drawing.Point(97, 132);
            this.btnAddNewTeacher.Name = "btnAddNewTeacher";
            this.btnAddNewTeacher.Size = new System.Drawing.Size(111, 48);
            this.btnAddNewTeacher.TabIndex = 1;
            this.btnAddNewTeacher.Text = "اضافة معلم";
            this.btnAddNewTeacher.UseVisualStyleBackColor = false;
            this.btnAddNewTeacher.Click += new System.EventHandler(this.button1_Click);
            // 
            // btnShowAllTeachers
            // 
            this.btnShowAllTeachers.BackColor = System.Drawing.SystemColors.ButtonShadow;
            this.btnShowAllTeachers.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnShowAllTeachers.Location = new System.Drawing.Point(97, 221);
            this.btnShowAllTeachers.Name = "btnShowAllTeachers";
            this.btnShowAllTeachers.Size = new System.Drawing.Size(111, 50);
            this.btnShowAllTeachers.TabIndex = 2;
            this.btnShowAllTeachers.Text = "عرض المعلمين";
            this.btnShowAllTeachers.UseVisualStyleBackColor = false;
            this.btnShowAllTeachers.Click += new System.EventHandler(this.button2_Click);
            // 
            // btnFindTeacher
            // 
            this.btnFindTeacher.BackColor = System.Drawing.SystemColors.ButtonShadow;
            this.btnFindTeacher.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnFindTeacher.Location = new System.Drawing.Point(97, 303);
            this.btnFindTeacher.Name = "btnFindTeacher";
            this.btnFindTeacher.Size = new System.Drawing.Size(111, 50);
            this.btnFindTeacher.TabIndex = 3;
            this.btnFindTeacher.Text = "بحث عن معلم";
            this.btnFindTeacher.UseVisualStyleBackColor = false;
            this.btnFindTeacher.Click += new System.EventHandler(this.btnFindTeacher_Click);
            // 
            // frmTeachers
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.AutoValidate = System.Windows.Forms.AutoValidate.EnableAllowFocusChange;
            this.ClientSize = new System.Drawing.Size(1009, 566);
            this.Controls.Add(this.btnFindTeacher);
            this.Controls.Add(this.btnShowAllTeachers);
            this.Controls.Add(this.btnAddNewTeacher);
            this.Controls.Add(this.pictureBox1);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.SizableToolWindow;
            this.Name = "frmTeachers";
            this.Text = "المعلمين";
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.PictureBox pictureBox1;
        private System.Windows.Forms.Button btnAddNewTeacher;
        private System.Windows.Forms.Button btnShowAllTeachers;
        private System.Windows.Forms.Button btnFindTeacher;
    }
}