namespace CIS.CoreApp
{
	// Token: 0x02000008 RID: 8
	public partial class frm_ChuyenKhoaKCB : global::System.Windows.Forms.Form
	{
		// Token: 0x06000035 RID: 53 RVA: 0x00003450 File Offset: 0x00001650
		protected override void Dispose(bool disposing)
		{
			if (disposing && this.components != null)
			{
				this.components.Dispose();
			}
			base.Dispose(disposing);
		}

		// Token: 0x06000036 RID: 54 RVA: 0x00003488 File Offset: 0x00001688
		private void InitializeComponent()
		{
			this.components = new global::System.ComponentModel.Container();
			global::System.ComponentModel.ComponentResourceManager componentResourceManager = new global::System.ComponentModel.ComponentResourceManager(typeof(global::CIS.CoreApp.frm_ChuyenKhoaKCB));
			this.cmdLogin = new global::Janus.Windows.EditControls.UIButton();
			this.cmdExit = new global::Janus.Windows.EditControls.UIButton();
			this.label1 = new global::System.Windows.Forms.Label();
			this.backgroundWorker1 = new global::System.ComponentModel.BackgroundWorker();
			this.panel1 = new global::System.Windows.Forms.Panel();
			this.label4 = new global::System.Windows.Forms.Label();
			this.vbLine1 = new global::VNS.UCs.VBLine();
			this.lblMsg = new global::System.Windows.Forms.Label();
			this.toolTip1 = new global::System.Windows.Forms.ToolTip(this.components);
			this.cboKhoaKCB = new global::System.Windows.Forms.ComboBox();
			this.label6 = new global::System.Windows.Forms.Label();
			base.SuspendLayout();
			this.cmdLogin.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.cmdLogin.Location = new global::System.Drawing.Point(181, 213);
			this.cmdLogin.Name = "cmdLogin";
			this.cmdLogin.Size = new global::System.Drawing.Size(101, 28);
			this.cmdLogin.TabIndex = 3;
			this.cmdLogin.Text = "Chấp nhận";
			this.cmdLogin.VisualStyle = global::Janus.Windows.UI.VisualStyle.VS2005;
			this.cmdLogin.Click += new global::System.EventHandler(this.cmdLogin_Click);
			this.cmdExit.DialogResult = global::System.Windows.Forms.DialogResult.Cancel;
			this.cmdExit.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.cmdExit.ImageSize = new global::System.Drawing.Size(24, 24);
			this.cmdExit.Location = new global::System.Drawing.Point(288, 213);
			this.cmdExit.Name = "cmdExit";
			this.cmdExit.Size = new global::System.Drawing.Size(101, 28);
			this.cmdExit.TabIndex = 4;
			this.cmdExit.TabStop = false;
			this.cmdExit.Text = "Thoát(Esc)";
			this.cmdExit.VisualStyle = global::Janus.Windows.UI.VisualStyle.VS2005;
			this.cmdExit.Click += new global::System.EventHandler(this.cmdExit_Click);
			this.label1.AutoSize = true;
			this.label1.BackColor = global::System.Drawing.Color.Transparent;
			this.label1.Font = new global::System.Drawing.Font("Microsoft Sans Serif", 13f, global::System.Drawing.FontStyle.Bold, global::System.Drawing.GraphicsUnit.Point, 0);
			this.label1.ForeColor = global::System.Drawing.Color.FromArgb(64, 64, 64);
			this.label1.Location = new global::System.Drawing.Point(82, 8);
			this.label1.Name = "label1";
			this.label1.Size = new global::System.Drawing.Size(249, 22);
			this.label1.TabIndex = 7;
			this.label1.Text = "CHUYỂN KHOA LÀM VIỆC";
			this.panel1.BackgroundImage = (global::System.Drawing.Image)componentResourceManager.GetObject("panel1.BackgroundImage");
			this.panel1.BackgroundImageLayout = global::System.Windows.Forms.ImageLayout.Stretch;
			this.panel1.Location = new global::System.Drawing.Point(1, 3);
			this.panel1.Name = "panel1";
			this.panel1.Size = new global::System.Drawing.Size(69, 75);
			this.panel1.TabIndex = 8;
			this.label4.Font = new global::System.Drawing.Font("Arial", 9.75f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.label4.ForeColor = global::System.Drawing.Color.Navy;
			this.label4.Location = new global::System.Drawing.Point(96, 34);
			this.label4.Name = "label4";
			this.label4.Size = new global::System.Drawing.Size(448, 43);
			this.label4.TabIndex = 11;
			this.label4.Text = "Hệ thống sẽ tự động làm mới dữ liệu liên quan đến các chức năng đang mở liên quan đến khoa làm việc sau khi bạn nhấn nút chấp nhận";
			this.label4.TextAlign = global::System.Drawing.ContentAlignment.MiddleLeft;
			this.vbLine1._FontColor = global::System.Drawing.Color.FromArgb(64, 64, 64);
			this.vbLine1.Anchor = (global::System.Windows.Forms.AnchorStyles.Top | global::System.Windows.Forms.AnchorStyles.Left | global::System.Windows.Forms.AnchorStyles.Right);
			this.vbLine1.BackColor = global::System.Drawing.Color.Transparent;
			this.vbLine1.Font = new global::System.Drawing.Font("Arial", 9.75f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.vbLine1.FontText = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.vbLine1.ForeColor = global::System.Drawing.Color.FromArgb(64, 64, 64);
			this.vbLine1.Location = new global::System.Drawing.Point(1, 81);
			this.vbLine1.Margin = new global::System.Windows.Forms.Padding(4);
			this.vbLine1.Name = "vbLine1";
			this.vbLine1.Size = new global::System.Drawing.Size(543, 22);
			this.vbLine1.TabIndex = 12;
			this.vbLine1.YourText = "Chọn khoa làm việc";
			this.lblMsg.Dock = global::System.Windows.Forms.DockStyle.Bottom;
			this.lblMsg.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.lblMsg.Location = new global::System.Drawing.Point(0, 261);
			this.lblMsg.Name = "lblMsg";
			this.lblMsg.Size = new global::System.Drawing.Size(544, 19);
			this.lblMsg.TabIndex = 15;
			this.lblMsg.TextAlign = global::System.Drawing.ContentAlignment.MiddleLeft;
			this.toolTip1.IsBalloon = true;
			this.toolTip1.ToolTipTitle = "Trợ giúp";
			this.cboKhoaKCB.DropDownStyle = global::System.Windows.Forms.ComboBoxStyle.DropDownList;
			this.cboKhoaKCB.FormattingEnabled = true;
			this.cboKhoaKCB.Items.AddRange(new object[]
			{
				"Giao diện menu truyền thống",
				"Giao diện hòm thư Outlook"
			});
			this.cboKhoaKCB.Location = new global::System.Drawing.Point(146, 135);
			this.cboKhoaKCB.Name = "cboKhoaKCB";
			this.cboKhoaKCB.Size = new global::System.Drawing.Size(365, 21);
			this.cboKhoaKCB.TabIndex = 18;
			this.cboKhoaKCB.TabStop = false;
			this.label6.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.label6.Location = new global::System.Drawing.Point(7, 134);
			this.label6.Name = "label6";
			this.label6.Size = new global::System.Drawing.Size(135, 23);
			this.label6.TabIndex = 19;
			this.label6.Text = "Khoa khám bệnh";
			this.label6.TextAlign = global::System.Drawing.ContentAlignment.MiddleRight;
			base.AutoScaleMode = global::System.Windows.Forms.AutoScaleMode.None;
			base.CancelButton = this.cmdExit;
			base.ClientSize = new global::System.Drawing.Size(544, 280);
			base.ControlBox = false;
			base.Controls.Add(this.cboKhoaKCB);
			base.Controls.Add(this.label6);
			base.Controls.Add(this.lblMsg);
			base.Controls.Add(this.vbLine1);
			base.Controls.Add(this.label4);
			base.Controls.Add(this.panel1);
			base.Controls.Add(this.label1);
			base.Controls.Add(this.cmdExit);
			base.Controls.Add(this.cmdLogin);
			base.FormBorderStyle = global::System.Windows.Forms.FormBorderStyle.FixedDialog;
			base.KeyPreview = true;
			base.MaximizeBox = false;
			base.MinimizeBox = false;
			base.Name = "frm_ChuyenKhoaKCB";
			base.ShowIcon = false;
			base.StartPosition = global::System.Windows.Forms.FormStartPosition.CenterScreen;
			this.Text = "Chuyển khoa làm việc";
			base.TopMost = true;
			base.Load += new global::System.EventHandler(this.frm_ChuyenKhoaKCB_Load);
			base.KeyDown += new global::System.Windows.Forms.KeyEventHandler(this.frm_ChuyenKhoaKCB_KeyDown);
			base.ResumeLayout(false);
			base.PerformLayout();
		}

		// Token: 0x0400000F RID: 15
		private global::System.ComponentModel.IContainer components = null;

		// Token: 0x04000010 RID: 16
		private global::Janus.Windows.EditControls.UIButton cmdLogin;

		// Token: 0x04000011 RID: 17
		private global::Janus.Windows.EditControls.UIButton cmdExit;

		// Token: 0x04000012 RID: 18
		private global::System.Windows.Forms.Label label1;

		// Token: 0x04000013 RID: 19
		private global::System.ComponentModel.BackgroundWorker backgroundWorker1;

		// Token: 0x04000014 RID: 20
		private global::System.Windows.Forms.Panel panel1;

		// Token: 0x04000015 RID: 21
		private global::System.Windows.Forms.Label label4;

		// Token: 0x04000016 RID: 22
		private global::VNS.UCs.VBLine vbLine1;

		// Token: 0x04000017 RID: 23
		private global::System.Windows.Forms.Label lblMsg;

		// Token: 0x04000018 RID: 24
		private global::System.Windows.Forms.ToolTip toolTip1;

		// Token: 0x04000019 RID: 25
		private global::System.Windows.Forms.ComboBox cboKhoaKCB;

		// Token: 0x0400001A RID: 26
		private global::System.Windows.Forms.Label label6;
	}
}
