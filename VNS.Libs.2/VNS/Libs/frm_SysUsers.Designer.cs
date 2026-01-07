namespace VNS.Libs
{
	// Token: 0x020000A1 RID: 161
	public partial class frm_SysUsers : global::System.Windows.Forms.Form
	{
		// Token: 0x060006F4 RID: 1780 RVA: 0x00026D2C File Offset: 0x00024F2C
		protected override void Dispose(bool disposing)
		{
			if (disposing && this.components != null)
			{
				this.components.Dispose();
			}
			base.Dispose(disposing);
		}

		// Token: 0x060006F5 RID: 1781 RVA: 0x00026D64 File Offset: 0x00024F64
		private void InitializeComponent()
		{
			global::Janus.Windows.GridEX.GridEXLayout gridEXLayout = new global::Janus.Windows.GridEX.GridEXLayout();
			global::System.ComponentModel.ComponentResourceManager componentResourceManager = new global::System.ComponentModel.ComponentResourceManager(typeof(global::VNS.Libs.frm_SysUsers));
			this.uiGroupBox1 = new global::Janus.Windows.EditControls.UIGroupBox();
			this.grdSysUser = new global::Janus.Windows.GridEX.GridEX();
			this.cmdUpdateAllUser = new global::Janus.Windows.EditControls.UIButton();
			this.cmdExit = new global::Janus.Windows.EditControls.UIButton();
			this.chkOverUser = new global::Janus.Windows.EditControls.UICheckBox();
			((global::System.ComponentModel.ISupportInitialize)this.uiGroupBox1).BeginInit();
			this.uiGroupBox1.SuspendLayout();
			((global::System.ComponentModel.ISupportInitialize)this.grdSysUser).BeginInit();
			base.SuspendLayout();
			this.uiGroupBox1.Anchor = (global::System.Windows.Forms.AnchorStyles.Top | global::System.Windows.Forms.AnchorStyles.Bottom | global::System.Windows.Forms.AnchorStyles.Left | global::System.Windows.Forms.AnchorStyles.Right);
			this.uiGroupBox1.Controls.Add(this.grdSysUser);
			this.uiGroupBox1.Location = new global::System.Drawing.Point(0, 0);
			this.uiGroupBox1.Name = "uiGroupBox1";
			this.uiGroupBox1.Size = new global::System.Drawing.Size(633, 549);
			this.uiGroupBox1.TabIndex = 0;
			this.uiGroupBox1.Text = "&Thông tin các tài khoản";
			this.grdSysUser.AlternatingColors = true;
			this.grdSysUser.BuiltInTextsData = "<LocalizableData ID=\"LocalizableStrings\" Collection=\"true\"><FilterRowInfoText>Lọc thông tin của Users</FilterRowInfoText></LocalizableData>";
			this.grdSysUser.ColumnAutoResize = true;
			gridEXLayout.LayoutString = componentResourceManager.GetString("grdSysUser_DesignTimeLayout.LayoutString");
			this.grdSysUser.DesignTimeLayout = gridEXLayout;
			this.grdSysUser.Dock = global::System.Windows.Forms.DockStyle.Fill;
			this.grdSysUser.FilterMode = global::Janus.Windows.GridEX.FilterMode.Automatic;
			this.grdSysUser.FilterRowButtonStyle = global::Janus.Windows.GridEX.FilterRowButtonStyle.ConditionOperatorDropDown;
			this.grdSysUser.FilterRowFormatStyle.BackColor = global::System.Drawing.Color.FromArgb(255, 192, 192);
			this.grdSysUser.FilterRowUpdateMode = global::Janus.Windows.GridEX.FilterRowUpdateMode.WhenValueChanges;
			this.grdSysUser.GroupByBoxVisible = false;
			this.grdSysUser.HideSelection = global::Janus.Windows.GridEX.HideSelection.Highlight;
			this.grdSysUser.Location = new global::System.Drawing.Point(3, 16);
			this.grdSysUser.Name = "grdSysUser";
			this.grdSysUser.RecordNavigator = true;
			this.grdSysUser.RowHeaders = global::Janus.Windows.GridEX.InheritableBoolean.True;
			this.grdSysUser.Size = new global::System.Drawing.Size(627, 530);
			this.grdSysUser.TabIndex = 0;
			this.cmdUpdateAllUser.Anchor = global::System.Windows.Forms.AnchorStyles.Bottom;
			this.cmdUpdateAllUser.Location = new global::System.Drawing.Point(185, 561);
			this.cmdUpdateAllUser.Name = "cmdUpdateAllUser";
			this.cmdUpdateAllUser.Size = new global::System.Drawing.Size(116, 23);
			this.cmdUpdateAllUser.TabIndex = 16;
			this.cmdUpdateAllUser.Text = "&Update All User";
			this.cmdUpdateAllUser.Click += new global::System.EventHandler(this.cmdUpdateAllUser_Click);
			this.cmdExit.Anchor = global::System.Windows.Forms.AnchorStyles.Bottom;
			this.cmdExit.Location = new global::System.Drawing.Point(316, 560);
			this.cmdExit.Name = "cmdExit";
			this.cmdExit.Size = new global::System.Drawing.Size(116, 23);
			this.cmdExit.TabIndex = 17;
			this.cmdExit.Text = "&Thoát(Esc)";
			this.cmdExit.Click += new global::System.EventHandler(this.cmdExit_Click);
			this.chkOverUser.Anchor = (global::System.Windows.Forms.AnchorStyles.Bottom | global::System.Windows.Forms.AnchorStyles.Right);
			this.chkOverUser.Location = new global::System.Drawing.Point(15, 560);
			this.chkOverUser.Name = "chkOverUser";
			this.chkOverUser.Size = new global::System.Drawing.Size(164, 23);
			this.chkOverUser.TabIndex = 1;
			this.chkOverUser.Text = "Update lên những cái có sẵn";
			base.AutoScaleDimensions = new global::System.Drawing.SizeF(6f, 13f);
			base.AutoScaleMode = global::System.Windows.Forms.AutoScaleMode.Font;
			base.ClientSize = new global::System.Drawing.Size(633, 590);
			base.Controls.Add(this.chkOverUser);
			base.Controls.Add(this.cmdExit);
			base.Controls.Add(this.cmdUpdateAllUser);
			base.Controls.Add(this.uiGroupBox1);
			base.KeyPreview = true;
			base.Name = "frm_SysUsers";
			base.ShowInTaskbar = false;
			base.StartPosition = global::System.Windows.Forms.FormStartPosition.CenterScreen;
			this.Text = "Thông tin tài khoản";
			base.Load += new global::System.EventHandler(this.frm_SysUsers_Load);
			base.ResizeEnd += new global::System.EventHandler(this.frm_SysUsers_ResizeEnd);
			((global::System.ComponentModel.ISupportInitialize)this.uiGroupBox1).EndInit();
			this.uiGroupBox1.ResumeLayout(false);
			((global::System.ComponentModel.ISupportInitialize)this.grdSysUser).EndInit();
			base.ResumeLayout(false);
		}

		// Token: 0x040003CD RID: 973
		private global::System.ComponentModel.IContainer components = null;

		// Token: 0x040003CE RID: 974
		private global::Janus.Windows.EditControls.UIGroupBox uiGroupBox1;

		// Token: 0x040003CF RID: 975
		private global::Janus.Windows.EditControls.UIButton cmdUpdateAllUser;

		// Token: 0x040003D0 RID: 976
		private global::Janus.Windows.EditControls.UIButton cmdExit;

		// Token: 0x040003D1 RID: 977
		private global::Janus.Windows.GridEX.GridEX grdSysUser;

		// Token: 0x040003D2 RID: 978
		private global::Janus.Windows.EditControls.UICheckBox chkOverUser;
	}
}
