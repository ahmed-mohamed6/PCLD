namespace PCLD_1.Group
{
    partial class frmShowAllGroups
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
            this.dgvAllGroups = new System.Windows.Forms.DataGridView();
            this.contextMenuStrip1 = new System.Windows.Forms.ContextMenuStrip(this.components);
            this.عرضمعلوماتالمجموعةToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.تعديلالمجموعةToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.حذفالمجموعةToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.اضافةمجموعةToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.lbl = new System.Windows.Forms.Label();
            this.lblRecordsCount = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.cbFilterBy = new System.Windows.Forms.ComboBox();
            this.txtFilterValue = new System.Windows.Forms.TextBox();
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            this.عرضالمواعيدToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            ((System.ComponentModel.ISupportInitialize)(this.dgvAllGroups)).BeginInit();
            this.contextMenuStrip1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            this.SuspendLayout();
            // 
            // dgvAllGroups
            // 
            this.dgvAllGroups.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvAllGroups.ContextMenuStrip = this.contextMenuStrip1;
            this.dgvAllGroups.Location = new System.Drawing.Point(12, 336);
            this.dgvAllGroups.Name = "dgvAllGroups";
            this.dgvAllGroups.RowHeadersWidth = 51;
            this.dgvAllGroups.RowTemplate.Height = 24;
            this.dgvAllGroups.Size = new System.Drawing.Size(604, 332);
            this.dgvAllGroups.TabIndex = 0;
            this.dgvAllGroups.DoubleClick += new System.EventHandler(this.dgvAllGroups_DoubleClick);
            // 
            // contextMenuStrip1
            // 
            this.contextMenuStrip1.Font = new System.Drawing.Font("Segoe UI", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.contextMenuStrip1.ImageScalingSize = new System.Drawing.Size(20, 20);
            this.contextMenuStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.عرضمعلوماتالمجموعةToolStripMenuItem,
            this.تعديلالمجموعةToolStripMenuItem,
            this.حذفالمجموعةToolStripMenuItem,
            this.اضافةمجموعةToolStripMenuItem,
            this.عرضالمواعيدToolStripMenuItem});
            this.contextMenuStrip1.Name = "contextMenuStrip1";
            this.contextMenuStrip1.Size = new System.Drawing.Size(267, 172);
            // 
            // عرضمعلوماتالمجموعةToolStripMenuItem
            // 
            this.عرضمعلوماتالمجموعةToolStripMenuItem.Image = global::PCLD_1.Properties.Resources.mentoring;
            this.عرضمعلوماتالمجموعةToolStripMenuItem.Name = "عرضمعلوماتالمجموعةToolStripMenuItem";
            this.عرضمعلوماتالمجموعةToolStripMenuItem.Size = new System.Drawing.Size(266, 28);
            this.عرضمعلوماتالمجموعةToolStripMenuItem.Text = "عرض معلومات المجموعة";
            this.عرضمعلوماتالمجموعةToolStripMenuItem.Click += new System.EventHandler(this.عرضمعلوماتالمجموعةToolStripMenuItem_Click);
            // 
            // تعديلالمجموعةToolStripMenuItem
            // 
            this.تعديلالمجموعةToolStripMenuItem.Image = global::PCLD_1.Properties.Resources.tool_pen_point_add;
            this.تعديلالمجموعةToolStripMenuItem.Name = "تعديلالمجموعةToolStripMenuItem";
            this.تعديلالمجموعةToolStripMenuItem.Size = new System.Drawing.Size(266, 28);
            this.تعديلالمجموعةToolStripMenuItem.Text = "تعديل المجموعة";
            this.تعديلالمجموعةToolStripMenuItem.Click += new System.EventHandler(this.تعديلالمجموعةToolStripMenuItem_Click);
            // 
            // حذفالمجموعةToolStripMenuItem
            // 
            this.حذفالمجموعةToolStripMenuItem.Image = global::PCLD_1.Properties.Resources.symbol_delete;
            this.حذفالمجموعةToolStripMenuItem.Name = "حذفالمجموعةToolStripMenuItem";
            this.حذفالمجموعةToolStripMenuItem.Size = new System.Drawing.Size(266, 28);
            this.حذفالمجموعةToolStripMenuItem.Text = "حذف المجموعة";
            this.حذفالمجموعةToolStripMenuItem.Click += new System.EventHandler(this.حذفالمجموعةToolStripMenuItem_Click);
            // 
            // اضافةمجموعةToolStripMenuItem
            // 
            this.اضافةمجموعةToolStripMenuItem.Image = global::PCLD_1.Properties.Resources.button_circle_add;
            this.اضافةمجموعةToolStripMenuItem.Name = "اضافةمجموعةToolStripMenuItem";
            this.اضافةمجموعةToolStripMenuItem.Size = new System.Drawing.Size(266, 28);
            this.اضافةمجموعةToolStripMenuItem.Text = "اضافة مجموعة";
            this.اضافةمجموعةToolStripMenuItem.Click += new System.EventHandler(this.اضافةمجموعةToolStripMenuItem_Click);
            // 
            // lbl
            // 
            this.lbl.AutoSize = true;
            this.lbl.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl.Location = new System.Drawing.Point(499, 675);
            this.lbl.Name = "lbl";
            this.lbl.Size = new System.Drawing.Size(117, 20);
            this.lbl.TabIndex = 2;
            this.lbl.Text = ":عدد المجموعات";
            // 
            // lblRecordsCount
            // 
            this.lblRecordsCount.AutoSize = true;
            this.lblRecordsCount.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblRecordsCount.Location = new System.Drawing.Point(464, 673);
            this.lblRecordsCount.Name = "lblRecordsCount";
            this.lblRecordsCount.Size = new System.Drawing.Size(29, 20);
            this.lblRecordsCount.TabIndex = 3;
            this.lblRecordsCount.Text = "؟؟";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 25.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.Location = new System.Drawing.Point(211, 18);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(275, 51);
            this.label2.TabIndex = 5;
            this.label2.Text = "جميع المجموعات";
            // 
            // cbFilterBy
            // 
            this.cbFilterBy.FormattingEnabled = true;
            this.cbFilterBy.Items.AddRange(new object[] {
            "None",
            "Group ID",
            "Group Name",
            "Teacher ID",
            "Course ID"});
            this.cbFilterBy.Location = new System.Drawing.Point(12, 304);
            this.cbFilterBy.Name = "cbFilterBy";
            this.cbFilterBy.Size = new System.Drawing.Size(127, 26);
            this.cbFilterBy.TabIndex = 7;
            this.cbFilterBy.SelectedIndexChanged += new System.EventHandler(this.cbFilterBy_SelectedIndexChanged);
            // 
            // txtFilterValue
            // 
            this.txtFilterValue.Location = new System.Drawing.Point(159, 306);
            this.txtFilterValue.Name = "txtFilterValue";
            this.txtFilterValue.Size = new System.Drawing.Size(164, 24);
            this.txtFilterValue.TabIndex = 8;
            this.txtFilterValue.TextChanged += new System.EventHandler(this.txtFilterValue_TextChanged);
            this.txtFilterValue.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.txtFilterValue_KeyPress);
            // 
            // pictureBox1
            // 
            this.pictureBox1.Image = global::PCLD_1.Properties.Resources.mentoring;
            this.pictureBox1.Location = new System.Drawing.Point(108, 88);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new System.Drawing.Size(444, 200);
            this.pictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pictureBox1.TabIndex = 6;
            this.pictureBox1.TabStop = false;
            // 
            // عرضالمواعيدToolStripMenuItem
            // 
            this.عرضالمواعيدToolStripMenuItem.Name = "عرضالمواعيدToolStripMenuItem";
            this.عرضالمواعيدToolStripMenuItem.Size = new System.Drawing.Size(266, 28);
            this.عرضالمواعيدToolStripMenuItem.Text = "عرض المواعيد";
            this.عرضالمواعيدToolStripMenuItem.Click += new System.EventHandler(this.عرضالمواعيدToolStripMenuItem_Click);
            // 
            // frmShowAllGroups
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 18F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(626, 702);
            this.Controls.Add(this.txtFilterValue);
            this.Controls.Add(this.cbFilterBy);
            this.Controls.Add(this.pictureBox1);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.lblRecordsCount);
            this.Controls.Add(this.lbl);
            this.Controls.Add(this.dgvAllGroups);
            this.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.SizableToolWindow;
            this.Name = "frmShowAllGroups";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "جميع المجموعات";
            this.Load += new System.EventHandler(this.frmShowAllGroups_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dgvAllGroups)).EndInit();
            this.contextMenuStrip1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.DataGridView dgvAllGroups;
        private System.Windows.Forms.Label lbl;
        private System.Windows.Forms.Label lblRecordsCount;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.PictureBox pictureBox1;
        private System.Windows.Forms.ComboBox cbFilterBy;
        private System.Windows.Forms.TextBox txtFilterValue;
        private System.Windows.Forms.ContextMenuStrip contextMenuStrip1;
        private System.Windows.Forms.ToolStripMenuItem عرضمعلوماتالمجموعةToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem تعديلالمجموعةToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem حذفالمجموعةToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem اضافةمجموعةToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem عرضالمواعيدToolStripMenuItem;
    }
}