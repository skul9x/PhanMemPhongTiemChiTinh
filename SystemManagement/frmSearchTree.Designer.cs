namespace VietBaIT.HISLink.SystemManagement
{
	// Token: 0x02000029 RID: 41
	public partial class frmSearchTree : global::System.Windows.Forms.Form
	{
		// Token: 0x06000937 RID: 2359 RVA: 0x00069098 File Offset: 0x00067498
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

		// Token: 0x06000944 RID: 2372 RVA: 0x000692D0 File Offset: 0x000676D0
		[global::System.Diagnostics.DebuggerStepThrough]
		private void InitializeComponent()
		{
			global::System.Resources.ResourceManager resources = new global::System.Resources.ResourceManager(typeof(global::VietBaIT.HISLink.SystemManagement.frmSearchTree));
			this.cmdSearch = new global::System.Windows.Forms.Button();
			this.chkSearchLike = new global::System.Windows.Forms.CheckBox();
			this.lblStatus = new global::System.Windows.Forms.Label();
			this.PictureBox1 = new global::System.Windows.Forms.PictureBox();
			this.chkSearchBranch = new global::System.Windows.Forms.CheckBox();
			this.cboValue = new global::System.Windows.Forms.ComboBox();
			this.SuspendLayout();
			this.cmdSearch.Font = new global::System.Drawing.Font("Microsoft Sans Serif", 8.25f, global::System.Drawing.FontStyle.Bold, global::System.Drawing.GraphicsUnit.Point, 0);
			this.cmdSearch.ForeColor = global::System.Drawing.Color.FromArgb(0, 0, 64);
			global::System.Windows.Forms.Control cmdSearch = this.cmdSearch;
			global::System.Drawing.Point location = new global::System.Drawing.Point(105, 105);
			cmdSearch.Location = location;
			this.cmdSearch.Name = "cmdSearch";
			global::System.Windows.Forms.Control cmdSearch2 = this.cmdSearch;
			global::System.Drawing.Size size = new global::System.Drawing.Size(90, 24);
			cmdSearch2.Size = size;
			this.cmdSearch.TabIndex = 3;
			this.cmdSearch.Text = "&Tìm kiếm(F3)";
			global::System.Windows.Forms.Control chkSearchLike = this.chkSearchLike;
			location = new global::System.Drawing.Point(6, 72);
			chkSearchLike.Location = location;
			this.chkSearchLike.Name = "chkSearchLike";
			global::System.Windows.Forms.Control chkSearchLike2 = this.chkSearchLike;
			size = new global::System.Drawing.Size(129, 24);
			chkSearchLike2.Size = size;
			this.chkSearchLike.TabIndex = 2;
			this.chkSearchLike.Text = "Tìm đúng theo giá trị";
			this.lblStatus.Font = new global::System.Drawing.Font("Arial", 14.25f, global::System.Drawing.FontStyle.Bold, global::System.Drawing.GraphicsUnit.Point, 0);
			this.lblStatus.ForeColor = global::System.Drawing.Color.FromArgb(0, 0, 64);
			global::System.Windows.Forms.Control lblStatus = this.lblStatus;
			location = new global::System.Drawing.Point(48, 3);
			lblStatus.Location = location;
			this.lblStatus.Name = "lblStatus";
			global::System.Windows.Forms.Control lblStatus2 = this.lblStatus;
			size = new global::System.Drawing.Size(228, 36);
			lblStatus2.Size = size;
			this.lblStatus.TabIndex = 5;
			this.lblStatus.Text = "Giá trị tìm kiếm";
			this.lblStatus.TextAlign = global::System.Drawing.ContentAlignment.MiddleCenter;
			this.PictureBox1.Image = (global::System.Drawing.Image)resources.GetObject("PictureBox1.Image");
			global::System.Windows.Forms.Control pictureBox = this.PictureBox1;
			location = new global::System.Drawing.Point(6, 3);
			pictureBox.Location = location;
			this.PictureBox1.Name = "PictureBox1";
			global::System.Windows.Forms.Control pictureBox2 = this.PictureBox1;
			size = new global::System.Drawing.Size(36, 36);
			pictureBox2.Size = size;
			this.PictureBox1.SizeMode = global::System.Windows.Forms.PictureBoxSizeMode.StretchImage;
			this.PictureBox1.TabIndex = 8;
			this.PictureBox1.TabStop = false;
			this.chkSearchBranch.Checked = true;
			this.chkSearchBranch.CheckState = global::System.Windows.Forms.CheckState.Checked;
			global::System.Windows.Forms.Control chkSearchBranch = this.chkSearchBranch;
			location = new global::System.Drawing.Point(141, 72);
			chkSearchBranch.Location = location;
			this.chkSearchBranch.Name = "chkSearchBranch";
			global::System.Windows.Forms.Control chkSearchBranch2 = this.chkSearchBranch;
			size = new global::System.Drawing.Size(165, 24);
			chkSearchBranch2.Size = size;
			this.chkSearchBranch.TabIndex = 1;
			this.chkSearchBranch.Text = "Tìm theo nhánh được chọn";
			global::System.Windows.Forms.Control cboValue = this.cboValue;
			location = new global::System.Drawing.Point(9, 45);
			cboValue.Location = location;
			this.cboValue.Name = "cboValue";
			global::System.Windows.Forms.Control cboValue2 = this.cboValue;
			size = new global::System.Drawing.Size(300, 21);
			cboValue2.Size = size;
			this.cboValue.TabIndex = 0;
			this.AcceptButton = this.cmdSearch;
			size = new global::System.Drawing.Size(5, 13);
			this.AutoScaleBaseSize = size;
			size = new global::System.Drawing.Size(309, 137);
			this.ClientSize = size;
			this.Controls.Add(this.cboValue);
			this.Controls.Add(this.chkSearchBranch);
			this.Controls.Add(this.PictureBox1);
			this.Controls.Add(this.lblStatus);
			this.Controls.Add(this.chkSearchLike);
			this.Controls.Add(this.cmdSearch);
			this.FormBorderStyle = global::System.Windows.Forms.FormBorderStyle.FixedSingle;
			this.Icon = (global::System.Drawing.Icon)resources.GetObject("$this.Icon");
			this.KeyPreview = true;
			this.MaximizeBox = false;
			this.Name = "frmSearchTree";
			this.ShowInTaskbar = false;
			this.SizeGripStyle = global::System.Windows.Forms.SizeGripStyle.Hide;
			this.StartPosition = global::System.Windows.Forms.FormStartPosition.CenterScreen;
			this.Text = "Tìm kiếm trên TreeView";
			this.ResumeLayout(false);
		}

		// Token: 0x0400040D RID: 1037
		private global::System.ComponentModel.IContainer components;
	}
}
