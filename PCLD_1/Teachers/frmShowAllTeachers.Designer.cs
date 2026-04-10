namespace PCLD_1.Teachers
{
    partial class frmShowAllTeachers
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
            this.components = new System.ComponentModel.Container();
            this.dgvTeachers = new System.Windows.Forms.DataGridView();
            this.contextMenuStrip1 = new System.Windows.Forms.ContextMenuStrip(this.components);
            this.عرضمعلوماتالمجموعةToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.تعديلالمجموعةToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.حذفالمجموعةToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.اضافةمجموعةToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.label1 = new System.Windows.Forms.Label();
            this.lblRecordsCount = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            this.cbFilterBy = new System.Windows.Forms.ComboBox();
            this.txtFilterBy = new System.Windows.Forms.TextBox();
            ((System.ComponentModel.ISupportInitialize)(this.dgvTeachers)).BeginInit();
            this.contextMenuStrip1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            this.SuspendLayout();
            // 
            // dgvTeachers
            // 
            this.dgvTeachers.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvTeachers.ContextMenuStrip = this.contextMenuStrip1;
            this.dgvTeachers.Location = new System.Drawing.Point(20, 254);
            this.dgvTeachers.Name = "dgvTeachers";
            this.dgvTeachers.RowHeadersWidth = 51;
            this.dgvTeachers.RowTemplate.Height = 24;
            this.dgvTeachers.Size = new System.Drawing.Size(956, 356);
            this.dgvTeachers.TabIndex = 0;
            // 
            // contextMenuStrip1
            // 
            this.contextMenuStrip1.Font = new System.Drawing.Font("Segoe UI", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.contextMenuStrip1.ImageScalingSize = new System.Drawing.Size(20, 20);
            this.contextMenuStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.عرضمعلوماتالمجموعةToolStripMenuItem,
            this.تعديلالمجموعةToolStripMenuItem,
            this.حذفالمجموعةToolStripMenuItem,
            this.اضافةمجموعةToolStripMenuItem});
            this.contextMenuStrip1.Name = "contextMenuStrip1";
            this.contextMenuStrip1.Size = new System.Drawing.Size(245, 116);
            // 
            // عرضمعلوماتالمجموعةToolStripMenuItem
            // 
            this.عرضمعلوماتالمجموعةToolStripMenuItem.Image = global::PCLD_1.Properties.Resources.mentoring;
            this.عرضمعلوماتالمجموعةToolStripMenuItem.Name = "عرضمعلوماتالمجموعةToolStripMenuItem";
            this.عرضمعلوماتالمجموعةToolStripMenuItem.Size = new System.Drawing.Size(244, 28);
            this.عرضمعلوماتالمجموعةToolStripMenuItem.Text = "عرض معلومات المعلم";
            this.عرضمعلوماتالمجموعةToolStripMenuItem.Click += new System.EventHandler(this.عرضمعلوماتالمجموعةToolStripMenuItem_Click);
            // 
            // تعديلالمجموعةToolStripMenuItem
            // 
            this.تعديلالمجموعةToolStripMenuItem.Image = global::PCLD_1.Properties.Resources.tool_pen_point_add;
            this.تعديلالمجموعةToolStripMenuItem.Name = "تعديلالمجموعةToolStripMenuItem";
            this.تعديلالمجموعةToolStripMenuItem.Size = new System.Drawing.Size(244, 28);
            this.تعديلالمجموعةToolStripMenuItem.Text = "تعديل المعلم";
            this.تعديلالمجموعةToolStripMenuItem.Click += new System.EventHandler(this.تعديلالمجموعةToolStripMenuItem_Click);
            // 
            // حذفالمجموعةToolStripMenuItem
            // 
            this.حذفالمجموعةToolStripMenuItem.Image = global::PCLD_1.Properties.Resources.symbol_delete;
            this.حذفالمجموعةToolStripMenuItem.Name = "حذفالمجموعةToolStripMenuItem";
            this.حذفالمجموعةToolStripMenuItem.Size = new System.Drawing.Size(244, 28);
            this.حذفالمجموعةToolStripMenuItem.Text = "حذف المعلم";
            this.حذفالمجموعةToolStripMenuItem.Click += new System.EventHandler(this.حذفالمجموعةToolStripMenuItem_Click);
            // 
            // اضافةمجموعةToolStripMenuItem
            // 
            this.اضافةمجموعةToolStripMenuItem.Image = global::PCLD_1.Properties.Resources.button_circle_add;
            this.اضافةمجموعةToolStripMenuItem.Name = "اضافةمجموعةToolStripMenuItem";
            this.اضافةمجموعةToolStripMenuItem.Size = new System.Drawing.Size(244, 28);
            this.اضافةمجموعةToolStripMenuItem.Text = "اضافة معلم";
            this.اضافةمجموعةToolStripMenuItem.Click += new System.EventHandler(this.اضافةمجموعةToolStripMenuItem_Click);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(858, 613);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(93, 20);
            this.label1.TabIndex = 1;
            this.label1.Text = "عدد المعلمين";
            // 
            // lblRecordsCount
            // 
            this.lblRecordsCount.AutoSize = true;
            this.lblRecordsCount.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblRecordsCount.Location = new System.Drawing.Point(823, 613);
            this.lblRecordsCount.Name = "lblRecordsCount";
            this.lblRecordsCount.Size = new System.Drawing.Size(29, 20);
            this.lblRecordsCount.TabIndex = 2;
            this.lblRecordsCount.Text = "؟؟";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Microsoft Sans Serif", 19.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.Location = new System.Drawing.Point(443, 6);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(179, 38);
            this.label3.TabIndex = 3;
            this.label3.Text = "جميع المعلمين";
            // 
            // pictureBox1
            // 
            this.pictureBox1.Image = global::PCLD_1.Properties.Resources.Teacher__1_;
            this.pictureBox1.Location = new System.Drawing.Point(423, 47);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new System.Drawing.Size(225, 196);
            this.pictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pictureBox1.TabIndex = 4;
            this.pictureBox1.TabStop = false;
            // 
            // cbFilterBy
            // 
            this.cbFilterBy.FormattingEnabled = true;
            this.cbFilterBy.Items.AddRange(new object[] {
            "None",
            "Teacher ID",
            "Teacher Name",
            "Phone",
            "Address",
            "Gendor"});
            this.cbFilterBy.Location = new System.Drawing.Point(36, 219);
            this.cbFilterBy.Name = "cbFilterBy";
            this.cbFilterBy.Size = new System.Drawing.Size(142, 24);
            this.cbFilterBy.TabIndex = 5;
            this.cbFilterBy.SelectedIndexChanged += new System.EventHandler(this.cbFilterBy_SelectedIndexChanged);
            // 
            // txtFilterBy
            // 
            this.txtFilterBy.Location = new System.Drawing.Point(200, 221);
            this.txtFilterBy.Name = "txtFilterBy";
            this.txtFilterBy.Size = new System.Drawing.Size(141, 22);
            this.txtFilterBy.TabIndex = 6;
            this.txtFilterBy.TextChanged += new System.EventHandler(this.txtFilterBy_TextChanged);
            this.txtFilterBy.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.txtFilterBy_KeyPress);
            // 
            // frmShowAllTeachers
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(988, 646);
            this.Controls.Add(this.txtFilterBy);
            this.Controls.Add(this.cbFilterBy);
            this.Controls.Add(this.pictureBox1);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.lblRecordsCount);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.dgvTeachers);
            this.Name = "frmShowAllTeachers";
            this.Text = "جميع المعلمين";
            this.Load += new System.EventHandler(this.frmShowAllTeachers_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dgvTeachers)).EndInit();
            this.contextMenuStrip1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.DataGridView dgvTeachers;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label lblRecordsCount;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.PictureBox pictureBox1;
        private System.Windows.Forms.ComboBox cbFilterBy;
        private System.Windows.Forms.TextBox txtFilterBy;
        private System.Windows.Forms.ContextMenuStrip contextMenuStrip1;
        private System.Windows.Forms.ToolStripMenuItem عرضمعلوماتالمجموعةToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem تعديلالمجموعةToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem حذفالمجموعةToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem اضافةمجموعةToolStripMenuItem;
    }
}