namespace VietBaIT.HISLink.SystemManagement
{
	// Token: 0x02000023 RID: 35
	public partial class Frm_XuatMenuExcel : global::System.Windows.Forms.Form
	{
		// Token: 0x06000556 RID: 1366 RVA: 0x00035EA0 File Offset: 0x000342A0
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

		// Token: 0x06000567 RID: 1383 RVA: 0x0003619C File Offset: 0x0003459C
		[global::System.Diagnostics.DebuggerStepThrough]
		private void InitializeComponent()
		{
			this.components = new global::System.ComponentModel.Container();
			global::System.Resources.ResourceManager resources = new global::System.Resources.ResourceManager(typeof(global::VietBaIT.HISLink.SystemManagement.Frm_XuatMenuExcel));
			this.tvwQT = new global::System.Windows.Forms.TreeView();
			this.imlQuanTri = new global::System.Windows.Forms.ImageList(this.components);
			this.cmdExcel = new global::System.Windows.Forms.Button();
			this.cmdClose = new global::System.Windows.Forms.Button();
			this.chkVisible = new global::System.Windows.Forms.CheckBox();
			this.pgrBar = new global::System.Windows.Forms.ProgressBar();
			this.lblPercent = new global::System.Windows.Forms.Label();
			this.imgAdminnistration = new global::System.Windows.Forms.ImageList(this.components);
			this.SuspendLayout();
			this.tvwQT.Anchor = (global::System.Windows.Forms.AnchorStyles.Top | global::System.Windows.Forms.AnchorStyles.Bottom | global::System.Windows.Forms.AnchorStyles.Left | global::System.Windows.Forms.AnchorStyles.Right);
			this.tvwQT.Font = new global::System.Drawing.Font("Arial", 9.75f, global::System.Drawing.FontStyle.Bold, global::System.Drawing.GraphicsUnit.Point, 0);
			this.tvwQT.FullRowSelect = true;
			this.tvwQT.HideSelection = false;
			this.tvwQT.ImageList = this.imgAdminnistration;
			global::System.Windows.Forms.Control tvwQT = this.tvwQT;
			global::System.Drawing.Point location = new global::System.Drawing.Point(0, 3);
			tvwQT.Location = location;
			this.tvwQT.Name = "tvwQT";
			global::System.Windows.Forms.Control tvwQT2 = this.tvwQT;
			global::System.Drawing.Size size = new global::System.Drawing.Size(547, 303);
			tvwQT2.Size = size;
			this.tvwQT.TabIndex = 1;
			this.imlQuanTri.ColorDepth = global::System.Windows.Forms.ColorDepth.Depth32Bit;
			global::System.Windows.Forms.ImageList imlQuanTri = this.imlQuanTri;
			size = new global::System.Drawing.Size(16, 16);
			imlQuanTri.ImageSize = size;
			this.imlQuanTri.ImageStream = (global::System.Windows.Forms.ImageListStreamer)resources.GetObject("imlQuanTri.ImageStream");
			this.imlQuanTri.TransparentColor = global::System.Drawing.Color.Transparent;
			this.cmdExcel.Anchor = (global::System.Windows.Forms.AnchorStyles.Bottom | global::System.Windows.Forms.AnchorStyles.Right);
			this.cmdExcel.Font = new global::System.Drawing.Font("Arial", 9.75f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			global::System.Windows.Forms.Control cmdExcel = this.cmdExcel;
			location = new global::System.Drawing.Point(375, 315);
			cmdExcel.Location = location;
			this.cmdExcel.Name = "cmdExcel";
			global::System.Windows.Forms.Control cmdExcel2 = this.cmdExcel;
			size = new global::System.Drawing.Size(84, 23);
			cmdExcel2.Size = size;
			this.cmdExcel.TabIndex = 2;
			this.cmdExcel.Text = "&Xuất Menu";
			this.cmdClose.Anchor = (global::System.Windows.Forms.AnchorStyles.Bottom | global::System.Windows.Forms.AnchorStyles.Right);
			this.cmdClose.Font = new global::System.Drawing.Font("Arial", 9.75f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			global::System.Windows.Forms.Control cmdClose = this.cmdClose;
			location = new global::System.Drawing.Point(465, 315);
			cmdClose.Location = location;
			this.cmdClose.Name = "cmdClose";
			this.cmdClose.TabIndex = 3;
			this.cmdClose.Text = "&Thoát";
			this.chkVisible.Anchor = (global::System.Windows.Forms.AnchorStyles.Bottom | global::System.Windows.Forms.AnchorStyles.Left);
			this.chkVisible.Checked = true;
			this.chkVisible.CheckState = global::System.Windows.Forms.CheckState.Checked;
			this.chkVisible.Font = new global::System.Drawing.Font("Arial", 9.75f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			global::System.Windows.Forms.Control chkVisible = this.chkVisible;
			location = new global::System.Drawing.Point(3, 315);
			chkVisible.Location = location;
			this.chkVisible.Name = "chkVisible";
			global::System.Windows.Forms.Control chkVisible2 = this.chkVisible;
			size = new global::System.Drawing.Size(252, 24);
			chkVisible2.Size = size;
			this.chkVisible.TabIndex = 4;
			this.chkVisible.Text = "Hiển thị quá trình xuất ra file Excel";
			this.pgrBar.Anchor = (global::System.Windows.Forms.AnchorStyles.Bottom | global::System.Windows.Forms.AnchorStyles.Left | global::System.Windows.Forms.AnchorStyles.Right);
			global::System.Windows.Forms.Control pgrBar = this.pgrBar;
			location = new global::System.Drawing.Point(3, 342);
			pgrBar.Location = location;
			this.pgrBar.Name = "pgrBar";
			global::System.Windows.Forms.Control pgrBar2 = this.pgrBar;
			size = new global::System.Drawing.Size(483, 18);
			pgrBar2.Size = size;
			this.pgrBar.Step = 1;
			this.pgrBar.TabIndex = 0;
			this.lblPercent.Anchor = (global::System.Windows.Forms.AnchorStyles.Bottom | global::System.Windows.Forms.AnchorStyles.Right);
			this.lblPercent.BorderStyle = global::System.Windows.Forms.BorderStyle.Fixed3D;
			global::System.Windows.Forms.Control lblPercent = this.lblPercent;
			location = new global::System.Drawing.Point(486, 342);
			lblPercent.Location = location;
			this.lblPercent.Name = "lblPercent";
			global::System.Windows.Forms.Control lblPercent2 = this.lblPercent;
			size = new global::System.Drawing.Size(60, 18);
			lblPercent2.Size = size;
			this.lblPercent.TabIndex = 5;
			this.lblPercent.TextAlign = global::System.Drawing.ContentAlignment.MiddleCenter;
			this.imgAdminnistration.ColorDepth = global::System.Windows.Forms.ColorDepth.Depth32Bit;
			global::System.Windows.Forms.ImageList imgAdminnistration = this.imgAdminnistration;
			size = new global::System.Drawing.Size(16, 16);
			imgAdminnistration.ImageSize = size;
			this.imgAdminnistration.ImageStream = (global::System.Windows.Forms.ImageListStreamer)resources.GetObject("imgAdminnistration.ImageStream");
			this.imgAdminnistration.TransparentColor = global::System.Drawing.Color.Transparent;
			size = new global::System.Drawing.Size(5, 13);
			this.AutoScaleBaseSize = size;
			size = new global::System.Drawing.Size(547, 360);
			this.ClientSize = size;
			this.Controls.Add(this.lblPercent);
			this.Controls.Add(this.chkVisible);
			this.Controls.Add(this.cmdClose);
			this.Controls.Add(this.cmdExcel);
			this.Controls.Add(this.tvwQT);
			this.Controls.Add(this.pgrBar);
			this.FormBorderStyle = global::System.Windows.Forms.FormBorderStyle.FixedSingle;
			this.Icon = (global::System.Drawing.Icon)resources.GetObject("$this.Icon");
			this.KeyPreview = true;
			this.MaximizeBox = false;
			this.MinimizeBox = false;
			this.Name = "Frm_XuatMenuExcel";
			this.ShowInTaskbar = false;
			this.SizeGripStyle = global::System.Windows.Forms.SizeGripStyle.Hide;
			this.StartPosition = global::System.Windows.Forms.FormStartPosition.CenterScreen;
			this.Text = "Xuất danh sách Menu ra file Excel";
			this.ResumeLayout(false);
		}

		// Token: 0x0400026B RID: 619
		private global::System.ComponentModel.IContainer components;
	}
}
