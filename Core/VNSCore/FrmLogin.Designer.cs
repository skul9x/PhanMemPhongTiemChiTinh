namespace VNSCore
{
	// Token: 0x02000014 RID: 20
	public partial class FrmLogin : global::System.Windows.Forms.Form
	{
		// Token: 0x060000CD RID: 205 RVA: 0x0000D7D8 File Offset: 0x0000B9D8
		protected override void Dispose(bool disposing)
		{
			if (disposing && this.components != null)
			{
				this.components.Dispose();
			}
			base.Dispose(disposing);
		}

		// Token: 0x060000CE RID: 206 RVA: 0x0000D810 File Offset: 0x0000BA10
		private void InitializeComponent()
		{
			this.components = new global::System.ComponentModel.Container();
			global::System.ComponentModel.ComponentResourceManager componentResourceManager = new global::System.ComponentModel.ComponentResourceManager(typeof(global::VNSCore.FrmLogin));
			global::Janus.Windows.EditControls.UIComboBoxItem uicomboBoxItem = new global::Janus.Windows.EditControls.UIComboBoxItem();
			global::Janus.Windows.EditControls.UIComboBoxItem uicomboBoxItem2 = new global::Janus.Windows.EditControls.UIComboBoxItem();
			global::Janus.Windows.EditControls.UIComboBoxItem uicomboBoxItem3 = new global::Janus.Windows.EditControls.UIComboBoxItem();
			global::Janus.Windows.EditControls.UIComboBoxItem uicomboBoxItem4 = new global::Janus.Windows.EditControls.UIComboBoxItem();
			global::Janus.Windows.EditControls.UIComboBoxItem uicomboBoxItem5 = new global::Janus.Windows.EditControls.UIComboBoxItem();
			this.txtUserName = new global::Janus.Windows.GridEX.EditControls.EditBox();
			this.txtPassWord = new global::Janus.Windows.GridEX.EditControls.EditBox();
			this.cmdLogin = new global::Janus.Windows.EditControls.UIButton();
			this.cmdExit = new global::Janus.Windows.EditControls.UIButton();
			this.chkRemember = new global::Janus.Windows.EditControls.UICheckBox();
			this.label1 = new global::System.Windows.Forms.Label();
			this.backgroundWorker1 = new global::System.ComponentModel.BackgroundWorker();
			this.panel1 = new global::System.Windows.Forms.Panel();
			this.label2 = new global::System.Windows.Forms.Label();
			this.label3 = new global::System.Windows.Forms.Label();
			this.label4 = new global::System.Windows.Forms.Label();
			this.vbLine1 = new global::VNS.UCs.VBLine();
			this.progressBar1 = new global::System.Windows.Forms.ProgressBar();
			this.lblMsg = new global::System.Windows.Forms.Label();
			this.label5 = new global::System.Windows.Forms.Label();
			this.lnkHelp = new global::System.Windows.Forms.LinkLabel();
			this.toolTip1 = new global::System.Windows.Forms.ToolTip(this.components);
			this.cmdSettings = new global::Janus.Windows.EditControls.UIButton();
			this.label6 = new global::System.Windows.Forms.Label();
			this.cbogiaodien = new global::Janus.Windows.EditControls.UIComboBox();
			this.cboKhoaKCB = new global::Janus.Windows.EditControls.UIComboBox();
			base.SuspendLayout();
			this.txtUserName.BackColor = global::System.Drawing.Color.White;
			this.txtUserName.CharacterCasing = global::System.Windows.Forms.CharacterCasing.Upper;
			this.txtUserName.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.txtUserName.Location = new global::System.Drawing.Point(125, 132);
			this.txtUserName.MaxLength = 100;
			this.txtUserName.Name = "txtUserName";
			this.txtUserName.Size = new global::System.Drawing.Size(292, 21);
			this.txtUserName.TabIndex = 1;
			this.txtUserName.VisualStyle = global::Janus.Windows.GridEX.VisualStyle.Office2003;
			this.txtUserName.TextChanged += new global::System.EventHandler(this.txtUserName_TextChanged);
			this.txtPassWord.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.txtPassWord.Location = new global::System.Drawing.Point(125, 159);
			this.txtPassWord.MaxLength = 100;
			this.txtPassWord.Name = "txtPassWord";
			this.txtPassWord.PasswordChar = '*';
			this.txtPassWord.Size = new global::System.Drawing.Size(292, 21);
			this.txtPassWord.TabIndex = 2;
			this.txtPassWord.VisualStyle = global::Janus.Windows.GridEX.VisualStyle.Office2003;
			this.txtPassWord.KeyDown += new global::System.Windows.Forms.KeyEventHandler(this.txtPassWord_KeyDown);
			this.cmdLogin.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.cmdLogin.Location = new global::System.Drawing.Point(152, 220);
			this.cmdLogin.Name = "cmdLogin";
			this.cmdLogin.Size = new global::System.Drawing.Size(101, 34);
			this.cmdLogin.TabIndex = 3;
			this.cmdLogin.Text = "Đăng nhập";
			this.cmdLogin.VisualStyle = global::Janus.Windows.UI.VisualStyle.Office2007;
			this.cmdLogin.Click += new global::System.EventHandler(this.cmdLogin_Click);
			this.cmdExit.DialogResult = global::System.Windows.Forms.DialogResult.Cancel;
			this.cmdExit.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.cmdExit.ImageSize = new global::System.Drawing.Size(24, 24);
			this.cmdExit.Location = new global::System.Drawing.Point(268, 220);
			this.cmdExit.Name = "cmdExit";
			this.cmdExit.Size = new global::System.Drawing.Size(101, 34);
			this.cmdExit.TabIndex = 4;
			this.cmdExit.TabStop = false;
			this.cmdExit.Text = "&Thoát(Esc)";
			this.cmdExit.VisualStyle = global::Janus.Windows.UI.VisualStyle.Office2007;
			this.cmdExit.Click += new global::System.EventHandler(this.cmdExit_Click);
			this.chkRemember.BackColor = global::System.Drawing.Color.Transparent;
			this.chkRemember.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.chkRemember.Location = new global::System.Drawing.Point(126, 217);
			this.chkRemember.Name = "chkRemember";
			this.chkRemember.Size = new global::System.Drawing.Size(286, 23);
			this.chkRemember.TabIndex = 3;
			this.chkRemember.TabStop = false;
			this.chkRemember.Text = "Ghi lại thông tin cho lần đăng nhập kế tiếp?";
			this.chkRemember.Visible = false;
			this.chkRemember.VisualStyle = global::Janus.Windows.UI.VisualStyle.OfficeXP;
			this.chkRemember.CheckedChanged += new global::System.EventHandler(this.chkRemember_CheckedChanged);
			this.label1.BackColor = global::System.Drawing.Color.Transparent;
			this.label1.Font = new global::System.Drawing.Font("Arial", 16f, global::System.Drawing.FontStyle.Bold, global::System.Drawing.GraphicsUnit.Point, 0);
			this.label1.ForeColor = global::System.Drawing.Color.FromArgb(64, 64, 64);
			this.label1.Location = new global::System.Drawing.Point(114, 24);
			this.label1.Name = "label1";
			this.label1.Size = new global::System.Drawing.Size(303, 32);
			this.label1.TabIndex = 7;
			this.label1.Text = "ĐĂNG NHẬP HỆ THỐNG";
			this.label1.TextAlign = global::System.Drawing.ContentAlignment.MiddleCenter;
			this.panel1.BackgroundImage = (global::System.Drawing.Image)componentResourceManager.GetObject("panel1.BackgroundImage");
			this.panel1.BackgroundImageLayout = global::System.Windows.Forms.ImageLayout.Stretch;
			this.panel1.Location = new global::System.Drawing.Point(4, -1);
			this.panel1.Name = "panel1";
			this.panel1.Size = new global::System.Drawing.Size(104, 84);
			this.panel1.TabIndex = 8;
			this.label2.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.label2.Location = new global::System.Drawing.Point(27, 132);
			this.label2.Name = "label2";
			this.label2.Size = new global::System.Drawing.Size(95, 21);
			this.label2.TabIndex = 9;
			this.label2.Text = "Tên đăng nhập:";
			this.label2.TextAlign = global::System.Drawing.ContentAlignment.MiddleRight;
			this.label3.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.label3.Location = new global::System.Drawing.Point(27, 158);
			this.label3.Name = "label3";
			this.label3.Size = new global::System.Drawing.Size(95, 23);
			this.label3.TabIndex = 10;
			this.label3.Text = "Mật khẩu:";
			this.label3.TextAlign = global::System.Drawing.ContentAlignment.MiddleRight;
			this.label4.Font = new global::System.Drawing.Font("Arial", 9.75f, global::System.Drawing.FontStyle.Bold, global::System.Drawing.GraphicsUnit.Point, 0);
			this.label4.ForeColor = global::System.Drawing.SystemColors.HotTrack;
			this.label4.Location = new global::System.Drawing.Point(111, 51);
			this.label4.Name = "label4";
			this.label4.Size = new global::System.Drawing.Size(301, 26);
			this.label4.TabIndex = 11;
			this.label4.Text = "Mời bạn nhập Tên đăng nhập+mật khẩu";
			this.label4.TextAlign = global::System.Drawing.ContentAlignment.MiddleCenter;
			this.label4.Visible = false;
			this.vbLine1._FontColor = global::System.Drawing.SystemColors.HotTrack;
			this.vbLine1.Anchor = (global::System.Windows.Forms.AnchorStyles.Top | global::System.Windows.Forms.AnchorStyles.Left | global::System.Windows.Forms.AnchorStyles.Right);
			this.vbLine1.BackColor = global::System.Drawing.Color.Transparent;
			this.vbLine1.Font = new global::System.Drawing.Font("Arial", 9.75f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.vbLine1.FontText = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.vbLine1.ForeColor = global::System.Drawing.Color.FromArgb(64, 64, 64);
			this.vbLine1.Location = new global::System.Drawing.Point(0, 84);
			this.vbLine1.Margin = new global::System.Windows.Forms.Padding(4);
			this.vbLine1.Name = "vbLine1";
			this.vbLine1.Size = new global::System.Drawing.Size(509, 22);
			this.vbLine1.TabIndex = 12;
			this.vbLine1.YourText = "Thông tin đăng nhập";
			this.progressBar1.Dock = global::System.Windows.Forms.DockStyle.Bottom;
			this.progressBar1.Location = new global::System.Drawing.Point(0, 267);
			this.progressBar1.Name = "progressBar1";
			this.progressBar1.Size = new global::System.Drawing.Size(449, 16);
			this.progressBar1.TabIndex = 14;
			this.lblMsg.Dock = global::System.Windows.Forms.DockStyle.Bottom;
			this.lblMsg.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.lblMsg.Location = new global::System.Drawing.Point(0, 253);
			this.lblMsg.Name = "lblMsg";
			this.lblMsg.Size = new global::System.Drawing.Size(449, 14);
			this.lblMsg.TabIndex = 15;
			this.lblMsg.Text = "Msg";
			this.lblMsg.TextAlign = global::System.Drawing.ContentAlignment.MiddleLeft;
			this.label5.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.label5.Location = new global::System.Drawing.Point(27, 103);
			this.label5.Name = "label5";
			this.label5.Size = new global::System.Drawing.Size(95, 23);
			this.label5.TabIndex = 16;
			this.label5.Text = "Chọn giao diện:";
			this.label5.TextAlign = global::System.Drawing.ContentAlignment.MiddleRight;
			this.lnkHelp.AutoSize = true;
			this.lnkHelp.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.lnkHelp.Location = new global::System.Drawing.Point(394, 241);
			this.lnkHelp.Name = "lnkHelp";
			this.lnkHelp.Size = new global::System.Drawing.Size(53, 15);
			this.lnkHelp.TabIndex = 17;
			this.lnkHelp.TabStop = true;
			this.lnkHelp.Text = "Trợ giúp";
			this.lnkHelp.LinkClicked += new global::System.Windows.Forms.LinkLabelLinkClickedEventHandler(this.lnkHelp_LinkClicked);
			this.toolTip1.IsBalloon = true;
			this.toolTip1.ToolTipTitle = "Trợ giúp";
			this.cmdSettings.Anchor = (global::System.Windows.Forms.AnchorStyles.Top | global::System.Windows.Forms.AnchorStyles.Right);
			this.cmdSettings.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.cmdSettings.Image = (global::System.Drawing.Image)componentResourceManager.GetObject("cmdSettings.Image");
			this.cmdSettings.ImageHorizontalAlignment = global::Janus.Windows.EditControls.ImageHorizontalAlignment.Center;
			this.cmdSettings.ImageSize = new global::System.Drawing.Size(23, 23);
			this.cmdSettings.Location = new global::System.Drawing.Point(414, 0);
			this.cmdSettings.Name = "cmdSettings";
			this.cmdSettings.Office2007ColorScheme = global::Janus.Windows.UI.Office2007ColorScheme.Custom;
			this.cmdSettings.Office2007CustomColor = global::System.Drawing.Color.White;
			this.cmdSettings.Size = new global::System.Drawing.Size(35, 28);
			this.cmdSettings.TabIndex = 546;
			this.cmdSettings.TabStop = false;
			this.toolTip1.SetToolTip(this.cmdSettings, "Cấu hình ứng dụng");
			this.cmdSettings.ToolTipText = "Settings";
			this.cmdSettings.Visible = false;
			this.cmdSettings.VisualStyle = global::Janus.Windows.UI.VisualStyle.Office2007;
			this.cmdSettings.Click += new global::System.EventHandler(this.cmdSettings_Click_1);
			this.label6.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.label6.Location = new global::System.Drawing.Point(27, 184);
			this.label6.Name = "label6";
			this.label6.Size = new global::System.Drawing.Size(95, 23);
			this.label6.TabIndex = 19;
			this.label6.Text = "Khoa làm việc:";
			this.label6.TextAlign = global::System.Drawing.ContentAlignment.MiddleRight;
			this.cbogiaodien.BackColor = global::System.Drawing.SystemColors.Menu;
			this.cbogiaodien.BorderStyle = global::Janus.Windows.UI.BorderStyle.Flat;
			this.cbogiaodien.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Bold, global::System.Drawing.GraphicsUnit.Point, 0);
			uicomboBoxItem.FormatStyle.Alpha = 0;
			uicomboBoxItem.IsSeparator = false;
			uicomboBoxItem.Text = "Giao diện menu truyền thống";
			uicomboBoxItem.Value = 1;
			uicomboBoxItem2.FormatStyle.Alpha = 0;
			uicomboBoxItem2.IsSeparator = false;
			uicomboBoxItem2.Text = "Giao diện chức năng Outlook";
			uicomboBoxItem2.Value = 0;
			this.cbogiaodien.Items.AddRange(new global::Janus.Windows.EditControls.UIComboBoxItem[]
			{
				uicomboBoxItem,
				uicomboBoxItem2
			});
			this.cbogiaodien.Location = new global::System.Drawing.Point(125, 105);
			this.cbogiaodien.Name = "cbogiaodien";
			this.cbogiaodien.Size = new global::System.Drawing.Size(292, 21);
			this.cbogiaodien.TabIndex = 610;
			this.cbogiaodien.TabStop = false;
			this.cbogiaodien.Text = "Chọn giao diện hiển thị";
			this.cbogiaodien.VisualStyle = global::Janus.Windows.UI.VisualStyle.Office2003;
			this.cboKhoaKCB.BackColor = global::System.Drawing.SystemColors.Menu;
			this.cboKhoaKCB.BorderStyle = global::Janus.Windows.UI.BorderStyle.Flat;
			this.cboKhoaKCB.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Bold, global::System.Drawing.GraphicsUnit.Point, 0);
			uicomboBoxItem3.FormatStyle.Alpha = 0;
			uicomboBoxItem3.IsSeparator = false;
			uicomboBoxItem3.Text = "Nữ";
			uicomboBoxItem3.Value = 1;
			uicomboBoxItem4.FormatStyle.Alpha = 0;
			uicomboBoxItem4.IsSeparator = false;
			uicomboBoxItem4.Text = "Nam";
			uicomboBoxItem4.Value = 0;
			uicomboBoxItem5.FormatStyle.Alpha = 0;
			uicomboBoxItem5.IsSeparator = false;
			uicomboBoxItem5.Text = "Khác";
			uicomboBoxItem5.Value = 2;
			this.cboKhoaKCB.Items.AddRange(new global::Janus.Windows.EditControls.UIComboBoxItem[]
			{
				uicomboBoxItem3,
				uicomboBoxItem4,
				uicomboBoxItem5
			});
			this.cboKhoaKCB.Location = new global::System.Drawing.Point(125, 186);
			this.cboKhoaKCB.Name = "cboKhoaKCB";
			this.cboKhoaKCB.Size = new global::System.Drawing.Size(292, 21);
			this.cboKhoaKCB.TabIndex = 611;
			this.cboKhoaKCB.TabStop = false;
			this.cboKhoaKCB.Text = "Chọn khoa làm việc";
			this.cboKhoaKCB.VisualStyle = global::Janus.Windows.UI.VisualStyle.Office2003;
			base.AutoScaleMode = global::System.Windows.Forms.AutoScaleMode.None;
			base.ClientSize = new global::System.Drawing.Size(449, 283);
			base.ControlBox = false;
			base.Controls.Add(this.cmdExit);
			base.Controls.Add(this.cmdLogin);
			base.Controls.Add(this.cboKhoaKCB);
			base.Controls.Add(this.cbogiaodien);
			base.Controls.Add(this.cmdSettings);
			base.Controls.Add(this.label6);
			base.Controls.Add(this.lnkHelp);
			base.Controls.Add(this.label5);
			base.Controls.Add(this.lblMsg);
			base.Controls.Add(this.progressBar1);
			base.Controls.Add(this.vbLine1);
			base.Controls.Add(this.label3);
			base.Controls.Add(this.label2);
			base.Controls.Add(this.panel1);
			base.Controls.Add(this.label1);
			base.Controls.Add(this.txtPassWord);
			base.Controls.Add(this.txtUserName);
			base.Controls.Add(this.label4);
			base.Controls.Add(this.chkRemember);
			base.FormBorderStyle = global::System.Windows.Forms.FormBorderStyle.Fixed3D;
			base.KeyPreview = true;
			base.MaximizeBox = false;
			base.MinimizeBox = false;
			base.Name = "FrmLogin";
			base.ShowIcon = false;
			base.StartPosition = global::System.Windows.Forms.FormStartPosition.CenterScreen;
			this.Text = "Người dùng";
			base.TopMost = true;
			base.Load += new global::System.EventHandler(this.frm_Login_Load);
			base.KeyDown += new global::System.Windows.Forms.KeyEventHandler(this.frm_Login_KeyDown);
			base.ResumeLayout(false);
			base.PerformLayout();
		}

		// Token: 0x04000085 RID: 133
		private global::System.ComponentModel.IContainer components = null;

		// Token: 0x04000086 RID: 134
		private global::Janus.Windows.GridEX.EditControls.EditBox txtUserName;

		// Token: 0x04000087 RID: 135
		private global::Janus.Windows.GridEX.EditControls.EditBox txtPassWord;

		// Token: 0x04000088 RID: 136
		private global::Janus.Windows.EditControls.UIButton cmdLogin;

		// Token: 0x04000089 RID: 137
		private global::Janus.Windows.EditControls.UIButton cmdExit;

		// Token: 0x0400008A RID: 138
		private global::Janus.Windows.EditControls.UICheckBox chkRemember;

		// Token: 0x0400008B RID: 139
		private global::System.Windows.Forms.Label label1;

		// Token: 0x0400008C RID: 140
		private global::System.ComponentModel.BackgroundWorker backgroundWorker1;

		// Token: 0x0400008D RID: 141
		private global::System.Windows.Forms.Panel panel1;

		// Token: 0x0400008E RID: 142
		private global::System.Windows.Forms.Label label2;

		// Token: 0x0400008F RID: 143
		private global::System.Windows.Forms.Label label3;

		// Token: 0x04000090 RID: 144
		private global::System.Windows.Forms.Label label4;

		// Token: 0x04000091 RID: 145
		private global::VNS.UCs.VBLine vbLine1;

		// Token: 0x04000092 RID: 146
		private global::System.Windows.Forms.ProgressBar progressBar1;

		// Token: 0x04000093 RID: 147
		private global::System.Windows.Forms.Label lblMsg;

		// Token: 0x04000094 RID: 148
		private global::System.Windows.Forms.Label label5;

		// Token: 0x04000095 RID: 149
		private global::System.Windows.Forms.LinkLabel lnkHelp;

		// Token: 0x04000096 RID: 150
		private global::System.Windows.Forms.ToolTip toolTip1;

		// Token: 0x04000097 RID: 151
		private global::System.Windows.Forms.Label label6;

		// Token: 0x04000098 RID: 152
		private global::Janus.Windows.EditControls.UIButton cmdSettings;

		// Token: 0x04000099 RID: 153
		private global::Janus.Windows.EditControls.UIComboBox cbogiaodien;

		// Token: 0x0400009A RID: 154
		private global::Janus.Windows.EditControls.UIComboBox cboKhoaKCB;
	}
}
