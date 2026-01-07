namespace VietBaIT.HISLink.SystemManagement
{
	// Token: 0x02000028 RID: 40
	public partial class frmSearchFunctions : global::System.Windows.Forms.Form
	{
		// Token: 0x0600091D RID: 2333 RVA: 0x00068480 File Offset: 0x00066880
		protected override void Dispose(bool disposing)
		{
			if (disposing)
			{
				bool flag = this.components != null;
				if (flag)
				{
					this.components.Dispose();
				}
			}
			base.Dispose(disposing);
		}

		// Token: 0x0600092C RID: 2348 RVA: 0x000686DC File Offset: 0x00066ADC
		[global::System.Diagnostics.DebuggerStepThrough]
		private void InitializeComponent()
		{
			global::System.Resources.ResourceManager resources = new global::System.Resources.ResourceManager(typeof(global::VietBaIT.HISLink.SystemManagement.frmSearchFunctions));
			this.cmdSearch = new global::System.Windows.Forms.Button();
			this.lblStatus = new global::System.Windows.Forms.Label();
			this.PictureBox1 = new global::System.Windows.Forms.PictureBox();
			this.cboDLL = new global::System.Windows.Forms.ComboBox();
			this.Label1 = new global::System.Windows.Forms.Label();
			this.Label2 = new global::System.Windows.Forms.Label();
			this.cboFunction = new global::System.Windows.Forms.ComboBox();
			this.SuspendLayout();
			this.cmdSearch.Font = new global::System.Drawing.Font("Microsoft Sans Serif", 8.25f, global::System.Drawing.FontStyle.Bold, global::System.Drawing.GraphicsUnit.Point, 0);
			this.cmdSearch.ForeColor = global::System.Drawing.Color.FromArgb(0, 0, 64);
			global::System.Windows.Forms.Control cmdSearch = this.cmdSearch;
			global::System.Drawing.Point location = new global::System.Drawing.Point(93, 114);
			cmdSearch.Location = location;
			this.cmdSearch.Name = "cmdSearch";
			global::System.Windows.Forms.Control cmdSearch2 = this.cmdSearch;
			global::System.Drawing.Size size = new global::System.Drawing.Size(90, 27);
			cmdSearch2.Size = size;
			this.cmdSearch.TabIndex = 2;
			this.cmdSearch.Text = "&Tìm kiếm(F3)";
			this.lblStatus.Font = new global::System.Drawing.Font("Arial", 12f, global::System.Drawing.FontStyle.Bold, global::System.Drawing.GraphicsUnit.Point, 0);
			this.lblStatus.ForeColor = global::System.Drawing.Color.FromArgb(0, 0, 64);
			global::System.Windows.Forms.Control lblStatus = this.lblStatus;
			location = new global::System.Drawing.Point(75, 3);
			lblStatus.Location = location;
			this.lblStatus.Name = "lblStatus";
			global::System.Windows.Forms.Control lblStatus2 = this.lblStatus;
			size = new global::System.Drawing.Size(201, 36);
			lblStatus2.Size = size;
			this.lblStatus.TabIndex = 5;
			this.lblStatus.Text = "Nhập các giá trị tìm kiếm";
			this.lblStatus.TextAlign = global::System.Drawing.ContentAlignment.MiddleCenter;
			this.PictureBox1.Image = (global::System.Drawing.Image)resources.GetObject("PictureBox1.Image");
			global::System.Windows.Forms.Control pictureBox = this.PictureBox1;
			location = new global::System.Drawing.Point(6, 3);
			pictureBox.Location = location;
			this.PictureBox1.Name = "PictureBox1";
			global::System.Windows.Forms.Control pictureBox2 = this.PictureBox1;
			size = new global::System.Drawing.Size(42, 36);
			pictureBox2.Size = size;
			this.PictureBox1.SizeMode = global::System.Windows.Forms.PictureBoxSizeMode.StretchImage;
			this.PictureBox1.TabIndex = 8;
			this.PictureBox1.TabStop = false;
			global::System.Windows.Forms.Control cboDLL = this.cboDLL;
			location = new global::System.Drawing.Point(75, 51);
			cboDLL.Location = location;
			this.cboDLL.Name = "cboDLL";
			global::System.Windows.Forms.Control cboDLL2 = this.cboDLL;
			size = new global::System.Drawing.Size(201, 21);
			cboDLL2.Size = size;
			this.cboDLL.TabIndex = 0;
			this.Label1.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			global::System.Windows.Forms.Control label = this.Label1;
			location = new global::System.Drawing.Point(3, 51);
			label.Location = location;
			this.Label1.Name = "Label1";
			global::System.Windows.Forms.Control label2 = this.Label1;
			size = new global::System.Drawing.Size(69, 21);
			label2.Size = size;
			this.Label1.TabIndex = 9;
			this.Label1.Text = "Tên DLL";
			this.Label2.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			global::System.Windows.Forms.Control label3 = this.Label2;
			location = new global::System.Drawing.Point(3, 81);
			label3.Location = location;
			this.Label2.Name = "Label2";
			global::System.Windows.Forms.Control label4 = this.Label2;
			size = new global::System.Drawing.Size(69, 21);
			label4.Size = size;
			this.Label2.TabIndex = 11;
			this.Label2.Text = "Tên hàm";
			global::System.Windows.Forms.Control cboFunction = this.cboFunction;
			location = new global::System.Drawing.Point(75, 81);
			cboFunction.Location = location;
			this.cboFunction.Name = "cboFunction";
			global::System.Windows.Forms.Control cboFunction2 = this.cboFunction;
			size = new global::System.Drawing.Size(201, 21);
			cboFunction2.Size = size;
			this.cboFunction.TabIndex = 1;
			this.AcceptButton = this.cmdSearch;
			size = new global::System.Drawing.Size(5, 13);
			this.AutoScaleBaseSize = size;
			size = new global::System.Drawing.Size(279, 152);
			this.ClientSize = size;
			this.Controls.Add(this.Label2);
			this.Controls.Add(this.cboFunction);
			this.Controls.Add(this.Label1);
			this.Controls.Add(this.cboDLL);
			this.Controls.Add(this.PictureBox1);
			this.Controls.Add(this.lblStatus);
			this.Controls.Add(this.cmdSearch);
			this.FormBorderStyle = global::System.Windows.Forms.FormBorderStyle.FixedSingle;
			this.Icon = (global::System.Drawing.Icon)resources.GetObject("$this.Icon");
			this.KeyPreview = true;
			this.MaximizeBox = false;
			this.Name = "frmSearchFunctions";
			this.ShowInTaskbar = false;
			this.SizeGripStyle = global::System.Windows.Forms.SizeGripStyle.Hide;
			this.StartPosition = global::System.Windows.Forms.FormStartPosition.CenterScreen;
			this.Text = "Tìm kiếm chức năng";
			this.ResumeLayout(false);
		}

		// Token: 0x040003FF RID: 1023
		private global::System.ComponentModel.IContainer components;
	}
}
