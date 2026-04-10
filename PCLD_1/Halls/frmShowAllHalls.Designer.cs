namespace PCLD_1.Halls
{
    partial class frmShowAllHalls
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
            this.btnClose = new System.Windows.Forms.Button();
            this.label2 = new System.Windows.Forms.Label();
            this.lblRecordsCount = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.dgvHalls = new System.Windows.Forms.DataGridView();
            this.contextMenuStrip1 = new System.Windows.Forms.ContextMenuStrip(this.components);
            this.تعديلالمجموعةToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.اضافةمجموعةToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            this.errorProvider1 = new System.Windows.Forms.ErrorProvider(this.components);
            this.عرضمواعيدالمجموعةToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            ((System.ComponentModel.ISupportInitialize)(this.dgvHalls)).BeginInit();
            this.contextMenuStrip1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.errorProvider1)).BeginInit();
            this.SuspendLayout();
            // 
            // btnClose
            // 
            this.btnClose.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnClose.Location = new System.Drawing.Point(18, 550);
            this.btnClose.Name = "btnClose";
            this.btnClose.Size = new System.Drawing.Size(75, 42);
            this.btnClose.TabIndex = 11;
            this.btnClose.Text = "اغلاق";
            this.btnClose.UseVisualStyleBackColor = true;
            this.btnClose.Click += new System.EventHandler(this.btnClose_Click);
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 18F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.Location = new System.Drawing.Point(123, 9);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(155, 36);
            this.label2.TabIndex = 9;
            this.label2.Text = "جميع القاعات";
            // 
            // lblRecordsCount
            // 
            this.lblRecordsCount.AutoSize = true;
            this.lblRecordsCount.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblRecordsCount.Location = new System.Drawing.Point(249, 561);
            this.lblRecordsCount.Name = "lblRecordsCount";
            this.lblRecordsCount.Size = new System.Drawing.Size(29, 20);
            this.lblRecordsCount.TabIndex = 8;
            this.lblRecordsCount.Text = "؟؟";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(284, 561);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(87, 20);
            this.label1.TabIndex = 7;
            this.label1.Text = "عدد القاعات";
            // 
            // dgvHalls
            // 
            this.dgvHalls.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvHalls.ContextMenuStrip = this.contextMenuStrip1;
            this.dgvHalls.Location = new System.Drawing.Point(18, 241);
            this.dgvHalls.Name = "dgvHalls";
            this.dgvHalls.RowHeadersWidth = 51;
            this.dgvHalls.RowTemplate.Height = 24;
            this.dgvHalls.Size = new System.Drawing.Size(368, 303);
            this.dgvHalls.TabIndex = 6;
            // 
            // contextMenuStrip1
            // 
            this.contextMenuStrip1.Font = new System.Drawing.Font("Segoe UI", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.contextMenuStrip1.ImageScalingSize = new System.Drawing.Size(20, 20);
            this.contextMenuStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.تعديلالمجموعةToolStripMenuItem,
            this.اضافةمجموعةToolStripMenuItem,
            this.عرضمواعيدالمجموعةToolStripMenuItem});
            this.contextMenuStrip1.Name = "contextMenuStrip1";
            this.contextMenuStrip1.Size = new System.Drawing.Size(250, 116);
            // 
            // تعديلالمجموعةToolStripMenuItem
            // 
            this.تعديلالمجموعةToolStripMenuItem.Image = global::PCLD_1.Properties.Resources.tool_pen_point_add;
            this.تعديلالمجموعةToolStripMenuItem.Name = "تعديلالمجموعةToolStripMenuItem";
            this.تعديلالمجموعةToolStripMenuItem.Size = new System.Drawing.Size(249, 28);
            this.تعديلالمجموعةToolStripMenuItem.Text = "تعديل القاعة";
            this.تعديلالمجموعةToolStripMenuItem.Click += new System.EventHandler(this.تعديلالمجموعةToolStripMenuItem_Click);
            // 
            // اضافةمجموعةToolStripMenuItem
            // 
            this.اضافةمجموعةToolStripMenuItem.Image = global::PCLD_1.Properties.Resources.button_circle_add;
            this.اضافةمجموعةToolStripMenuItem.Name = "اضافةمجموعةToolStripMenuItem";
            this.اضافةمجموعةToolStripMenuItem.Size = new System.Drawing.Size(249, 28);
            this.اضافةمجموعةToolStripMenuItem.Text = "اضافة قاعة";
            this.اضافةمجموعةToolStripMenuItem.Click += new System.EventHandler(this.اضافةمجموعةToolStripMenuItem_Click);
            // 
            // pictureBox1
            // 
            this.pictureBox1.Image = global::PCLD_1.Properties.Resources.courthouse_746811;
            this.pictureBox1.Location = new System.Drawing.Point(113, 63);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new System.Drawing.Size(179, 172);
            this.pictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pictureBox1.TabIndex = 10;
            this.pictureBox1.TabStop = false;
            // 
            // errorProvider1
            // 
            this.errorProvider1.ContainerControl = this;
            // 
            // عرضمواعيدالمجموعةToolStripMenuItem
            // 
            this.عرضمواعيدالمجموعةToolStripMenuItem.Name = "عرضمواعيدالمجموعةToolStripMenuItem";
            this.عرضمواعيدالمجموعةToolStripMenuItem.Size = new System.Drawing.Size(249, 28);
            this.عرضمواعيدالمجموعةToolStripMenuItem.Text = "عرض مواعيد المجموعة";
            this.عرضمواعيدالمجموعةToolStripMenuItem.Click += new System.EventHandler(this.عرضمواعيدالمجموعةToolStripMenuItem_Click);
            // 
            // frmShowAllHalls
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(406, 607);
            this.Controls.Add(this.btnClose);
            this.Controls.Add(this.pictureBox1);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.lblRecordsCount);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.dgvHalls);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.SizableToolWindow;
            this.Name = "frmShowAllHalls";
            this.Text = "عرض جميع القاعات";
            this.Load += new System.EventHandler(this.frmShowAllHalls_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dgvHalls)).EndInit();
            this.contextMenuStrip1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.errorProvider1)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Button btnClose;
        private System.Windows.Forms.PictureBox pictureBox1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label lblRecordsCount;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.DataGridView dgvHalls;
        private System.Windows.Forms.ContextMenuStrip contextMenuStrip1;
        private System.Windows.Forms.ToolStripMenuItem تعديلالمجموعةToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem اضافةمجموعةToolStripMenuItem;
        private System.Windows.Forms.ErrorProvider errorProvider1;
        private System.Windows.Forms.ToolStripMenuItem عرضمواعيدالمجموعةToolStripMenuItem;
    }
}