namespace VNS.HIS.UI.DANHMUC
{
	// Token: 0x0200007F RID: 127
	public partial class DMUC_KIEUDMUC : global::System.Windows.Forms.Form
	{
		// Token: 0x060008DC RID: 2268 RVA: 0x00122B80 File Offset: 0x00120D80
		protected override void Dispose(bool disposing)
		{
			if (disposing && this.components != null)
			{
				this.components.Dispose();
			}
			base.Dispose(disposing);
		}

		// Token: 0x060008DD RID: 2269 RVA: 0x00122BB8 File Offset: 0x00120DB8
		private void InitializeComponent()
		{
			this.components = new global::System.ComponentModel.Container();
			global::Janus.Windows.GridEX.GridEXLayout gridEXLayout = new global::Janus.Windows.GridEX.GridEXLayout();
			global::System.ComponentModel.ComponentResourceManager componentResourceManager = new global::System.ComponentModel.ComponentResourceManager(typeof(global::VNS.HIS.UI.DANHMUC.DMUC_KIEUDMUC));
			this.pnlTOP = new global::System.Windows.Forms.Panel();
			this.ribbonStatusBar1 = new global::Janus.Windows.Ribbon.RibbonStatusBar();
			this.labelCommand1 = new global::Janus.Windows.Ribbon.LabelCommand();
			this.labelCommand2 = new global::Janus.Windows.Ribbon.LabelCommand();
			this.labelCommand3 = new global::Janus.Windows.Ribbon.LabelCommand();
			this.labelCommand4 = new global::Janus.Windows.Ribbon.LabelCommand();
			this.labelCommand5 = new global::Janus.Windows.Ribbon.LabelCommand();
			this.labelCommand6 = new global::Janus.Windows.Ribbon.LabelCommand();
			this.pnlBottom = new global::System.Windows.Forms.Panel();
			this.chkAutoNew = new global::Janus.Windows.EditControls.UICheckBox();
			this.cmdPrint = new global::Janus.Windows.EditControls.UIButton();
			this.cmdCancel = new global::Janus.Windows.EditControls.UIButton();
			this.cmdUpdate = new global::Janus.Windows.EditControls.UIButton();
			this.cmdNew = new global::Janus.Windows.EditControls.UIButton();
			this.cmdDelete = new global::Janus.Windows.EditControls.UIButton();
			this.cmdSave = new global::Janus.Windows.EditControls.UIButton();
			this.pnlView = new global::System.Windows.Forms.Panel();
			this.uiTab1 = new global::Janus.Windows.UI.Tab.UITab();
			this.uiTabPage1 = new global::Janus.Windows.UI.Tab.UITabPage();
			this.chkdungchung = new global::Janus.Windows.EditControls.UICheckBox();
			this.label2 = new global::System.Windows.Forms.Label();
			this.txtID = new global::Janus.Windows.GridEX.EditControls.EditBox();
			this.txtMotathem = new global::Janus.Windows.GridEX.EditControls.EditBox();
			this.label4 = new global::System.Windows.Forms.Label();
			this.lblMsg = new global::System.Windows.Forms.Label();
			this.chkTrangthai = new global::Janus.Windows.EditControls.UICheckBox();
			this.txtTen = new global::Janus.Windows.GridEX.EditControls.EditBox();
			this.lblTen = new global::System.Windows.Forms.Label();
			this.label1 = new global::System.Windows.Forms.Label();
			this.txtMa = new global::Janus.Windows.GridEX.EditControls.EditBox();
			this.grdList = new global::Janus.Windows.GridEX.GridEX();
			this.contextMenuStrip1 = new global::System.Windows.Forms.ContextMenuStrip(this.components);
			this.mnuInsert = new global::System.Windows.Forms.ToolStripMenuItem();
			this.mnuUpdate = new global::System.Windows.Forms.ToolStripMenuItem();
			this.mnuDelete = new global::System.Windows.Forms.ToolStripMenuItem();
			this.toolStripMenuItem1 = new global::System.Windows.Forms.ToolStripSeparator();
			this.mnuPrint = new global::System.Windows.Forms.ToolStripMenuItem();
			this.pnlBottom.SuspendLayout();
			this.pnlView.SuspendLayout();
			((global::System.ComponentModel.ISupportInitialize)this.uiTab1).BeginInit();
			this.uiTab1.SuspendLayout();
			this.uiTabPage1.SuspendLayout();
			((global::System.ComponentModel.ISupportInitialize)this.grdList).BeginInit();
			this.contextMenuStrip1.SuspendLayout();
			base.SuspendLayout();
			this.pnlTOP.Dock = global::System.Windows.Forms.DockStyle.Top;
			this.pnlTOP.Location = new global::System.Drawing.Point(0, 0);
			this.pnlTOP.Name = "pnlTOP";
			this.pnlTOP.Size = new global::System.Drawing.Size(784, 0);
			this.pnlTOP.TabIndex = 0;
			this.ribbonStatusBar1.ImageSize = new global::System.Drawing.Size(16, 16);
			this.ribbonStatusBar1.LeftPanelCommands.AddRange(new global::Janus.Windows.Ribbon.CommandBase[]
			{
				this.labelCommand1,
				this.labelCommand2,
				this.labelCommand3,
				this.labelCommand4,
				this.labelCommand5,
				this.labelCommand6
			});
			this.ribbonStatusBar1.Location = new global::System.Drawing.Point(0, 539);
			this.ribbonStatusBar1.Name = "ribbonStatusBar1";
			this.ribbonStatusBar1.Office2007ColorScheme = global::Janus.Windows.Ribbon.Office2007ColorScheme.Custom;
			this.ribbonStatusBar1.Office2007CustomColor = global::System.Drawing.Color.FromArgb(64, 64, 64);
			this.ribbonStatusBar1.ShowToolTips = false;
			this.ribbonStatusBar1.Size = new global::System.Drawing.Size(784, 23);
			this.ribbonStatusBar1.SuperTipComponent.AutoPopDelay = 2000;
			this.ribbonStatusBar1.SuperTipComponent.ImageList = null;
			this.ribbonStatusBar1.TabIndex = 1;
			this.ribbonStatusBar1.Text = "ribbonStatusBar1";
			this.ribbonStatusBar1.UseCompatibleTextRendering = false;
			this.labelCommand1.Key = "labelCommand1";
			this.labelCommand1.Name = "labelCommand1";
			this.labelCommand1.Text = "Thêm mới(Ctrl+N)";
			this.labelCommand2.Key = "labelCommand2";
			this.labelCommand2.Name = "labelCommand2";
			this.labelCommand2.Text = "Cập nhật(Ctrl+E)";
			this.labelCommand3.Key = "labelCommand3";
			this.labelCommand3.Name = "labelCommand3";
			this.labelCommand3.Text = "Xóa(Ctrl+D)";
			this.labelCommand4.Key = "labelCommand4";
			this.labelCommand4.Name = "labelCommand4";
			this.labelCommand4.Text = "Ghi(Ctrl+S)";
			this.labelCommand5.Key = "labelCommand5";
			this.labelCommand5.Name = "labelCommand5";
			this.labelCommand5.Text = "In(Ctrl+P)";
			this.labelCommand6.Key = "labelCommand6";
			this.labelCommand6.Name = "labelCommand6";
			this.labelCommand6.Text = "Thoát(Esc)";
			this.pnlBottom.Controls.Add(this.chkAutoNew);
			this.pnlBottom.Controls.Add(this.cmdPrint);
			this.pnlBottom.Controls.Add(this.cmdCancel);
			this.pnlBottom.Controls.Add(this.cmdUpdate);
			this.pnlBottom.Controls.Add(this.cmdNew);
			this.pnlBottom.Controls.Add(this.cmdDelete);
			this.pnlBottom.Controls.Add(this.cmdSave);
			this.pnlBottom.Dock = global::System.Windows.Forms.DockStyle.Bottom;
			this.pnlBottom.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.pnlBottom.Location = new global::System.Drawing.Point(0, 496);
			this.pnlBottom.Name = "pnlBottom";
			this.pnlBottom.Size = new global::System.Drawing.Size(784, 43);
			this.pnlBottom.TabIndex = 2;
			this.chkAutoNew.BackColor = global::System.Drawing.Color.Transparent;
			this.chkAutoNew.Location = new global::System.Drawing.Point(115, 9);
			this.chkAutoNew.Name = "chkAutoNew";
			this.chkAutoNew.Size = new global::System.Drawing.Size(214, 23);
			this.chkAutoNew.TabIndex = 12;
			this.chkAutoNew.TabStop = false;
			this.chkAutoNew.Text = "Cho phép thêm mới liên tục?";
			this.chkAutoNew.VisualStyle = global::Janus.Windows.UI.VisualStyle.VS2005;
			this.cmdPrint.Location = new global::System.Drawing.Point(9, 8);
			this.cmdPrint.Name = "cmdPrint";
			this.cmdPrint.Size = new global::System.Drawing.Size(89, 25);
			this.cmdPrint.TabIndex = 10;
			this.cmdPrint.Text = "Mở danh mục";
			this.cmdCancel.Location = new global::System.Drawing.Point(677, 8);
			this.cmdCancel.Name = "cmdCancel";
			this.cmdCancel.Size = new global::System.Drawing.Size(89, 25);
			this.cmdCancel.TabIndex = 9;
			this.cmdCancel.Text = "Thoát";
			this.cmdUpdate.Location = new global::System.Drawing.Point(487, 8);
			this.cmdUpdate.Name = "cmdUpdate";
			this.cmdUpdate.Size = new global::System.Drawing.Size(89, 25);
			this.cmdUpdate.TabIndex = 1;
			this.cmdUpdate.Text = "Cập nhật";
			this.cmdNew.Location = new global::System.Drawing.Point(392, 8);
			this.cmdNew.Name = "cmdNew";
			this.cmdNew.Size = new global::System.Drawing.Size(89, 25);
			this.cmdNew.TabIndex = 0;
			this.cmdNew.Text = "Thêm mới";
			this.cmdDelete.Location = new global::System.Drawing.Point(582, 8);
			this.cmdDelete.Name = "cmdDelete";
			this.cmdDelete.Size = new global::System.Drawing.Size(89, 25);
			this.cmdDelete.TabIndex = 2;
			this.cmdDelete.Text = "Xóa";
			this.cmdSave.Location = new global::System.Drawing.Point(582, 8);
			this.cmdSave.Name = "cmdSave";
			this.cmdSave.Size = new global::System.Drawing.Size(89, 25);
			this.cmdSave.TabIndex = 6;
			this.cmdSave.Text = "Ghi";
			this.cmdSave.Visible = false;
			this.pnlView.Controls.Add(this.uiTab1);
			this.pnlView.Dock = global::System.Windows.Forms.DockStyle.Bottom;
			this.pnlView.Location = new global::System.Drawing.Point(0, 348);
			this.pnlView.Name = "pnlView";
			this.pnlView.Size = new global::System.Drawing.Size(784, 148);
			this.pnlView.TabIndex = 3;
			this.uiTab1.Dock = global::System.Windows.Forms.DockStyle.Fill;
			this.uiTab1.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.uiTab1.Location = new global::System.Drawing.Point(0, 0);
			this.uiTab1.Name = "uiTab1";
			this.uiTab1.Size = new global::System.Drawing.Size(784, 148);
			this.uiTab1.TabIndex = 0;
			this.uiTab1.TabPages.AddRange(new global::Janus.Windows.UI.Tab.UITabPage[]
			{
				this.uiTabPage1
			});
			this.uiTab1.VisualStyle = global::Janus.Windows.UI.Tab.TabVisualStyle.VS2005;
			this.uiTabPage1.Controls.Add(this.chkdungchung);
			this.uiTabPage1.Controls.Add(this.label2);
			this.uiTabPage1.Controls.Add(this.txtID);
			this.uiTabPage1.Controls.Add(this.txtMotathem);
			this.uiTabPage1.Controls.Add(this.label4);
			this.uiTabPage1.Controls.Add(this.lblMsg);
			this.uiTabPage1.Controls.Add(this.chkTrangthai);
			this.uiTabPage1.Controls.Add(this.txtTen);
			this.uiTabPage1.Controls.Add(this.lblTen);
			this.uiTabPage1.Controls.Add(this.label1);
			this.uiTabPage1.Controls.Add(this.txtMa);
			this.uiTabPage1.Location = new global::System.Drawing.Point(1, 23);
			this.uiTabPage1.Name = "uiTabPage1";
			this.uiTabPage1.Size = new global::System.Drawing.Size(782, 124);
			this.uiTabPage1.TabStop = true;
			this.uiTabPage1.Text = "Thông tin";
			this.chkdungchung.BackColor = global::System.Drawing.Color.Transparent;
			this.chkdungchung.Checked = true;
			this.chkdungchung.CheckState = global::System.Windows.Forms.CheckState.Checked;
			this.chkdungchung.Location = new global::System.Drawing.Point(311, 95);
			this.chkdungchung.Name = "chkdungchung";
			this.chkdungchung.Size = new global::System.Drawing.Size(126, 23);
			this.chkdungchung.TabIndex = 13;
			this.chkdungchung.TabStop = false;
			this.chkdungchung.Text = "Dùng chung?";
			this.chkdungchung.VisualStyle = global::Janus.Windows.UI.VisualStyle.VS2005;
			this.label2.BackColor = global::System.Drawing.Color.Transparent;
			this.label2.ForeColor = global::System.Drawing.Color.FromArgb(192, 0, 0);
			this.label2.Location = new global::System.Drawing.Point(19, 11);
			this.label2.Name = "label2";
			this.label2.Size = new global::System.Drawing.Size(92, 23);
			this.label2.TabIndex = 12;
			this.label2.Text = "ID";
			this.label2.TextAlign = global::System.Drawing.ContentAlignment.MiddleRight;
			this.txtID.Enabled = false;
			this.txtID.Location = new global::System.Drawing.Point(114, 10);
			this.txtID.MaxLength = 20;
			this.txtID.Name = "txtID";
			this.txtID.Size = new global::System.Drawing.Size(147, 21);
			this.txtID.TabIndex = 11;
			this.txtID.Text = "(Tự sinh)";
			this.txtMotathem.Location = new global::System.Drawing.Point(114, 67);
			this.txtMotathem.MaxLength = 255;
			this.txtMotathem.Name = "txtMotathem";
			this.txtMotathem.Size = new global::System.Drawing.Size(651, 21);
			this.txtMotathem.TabIndex = 4;
			this.label4.BackColor = global::System.Drawing.Color.Transparent;
			this.label4.ForeColor = global::System.Drawing.Color.Black;
			this.label4.Location = new global::System.Drawing.Point(19, 72);
			this.label4.Name = "label4";
			this.label4.Size = new global::System.Drawing.Size(92, 16);
			this.label4.TabIndex = 10;
			this.label4.Text = "Mô tả thêm:";
			this.label4.TextAlign = global::System.Drawing.ContentAlignment.MiddleRight;
			this.lblMsg.BackColor = global::System.Drawing.Color.Transparent;
			this.lblMsg.Location = new global::System.Drawing.Point(413, 98);
			this.lblMsg.Name = "lblMsg";
			this.lblMsg.Size = new global::System.Drawing.Size(352, 23);
			this.lblMsg.TabIndex = 9;
			this.lblMsg.TextAlign = global::System.Drawing.ContentAlignment.MiddleRight;
			this.chkTrangthai.BackColor = global::System.Drawing.Color.Transparent;
			this.chkTrangthai.Checked = true;
			this.chkTrangthai.CheckState = global::System.Windows.Forms.CheckState.Checked;
			this.chkTrangthai.Location = new global::System.Drawing.Point(114, 95);
			this.chkTrangthai.Name = "chkTrangthai";
			this.chkTrangthai.Size = new global::System.Drawing.Size(126, 23);
			this.chkTrangthai.TabIndex = 5;
			this.chkTrangthai.TabStop = false;
			this.chkTrangthai.Text = "Đang sử dụng?";
			this.chkTrangthai.VisualStyle = global::Janus.Windows.UI.VisualStyle.VS2005;
			this.txtTen.Location = new global::System.Drawing.Point(311, 39);
			this.txtTen.MaxLength = 255;
			this.txtTen.Name = "txtTen";
			this.txtTen.Size = new global::System.Drawing.Size(454, 21);
			this.txtTen.TabIndex = 3;
			this.lblTen.BackColor = global::System.Drawing.Color.Transparent;
			this.lblTen.ForeColor = global::System.Drawing.Color.FromArgb(192, 0, 0);
			this.lblTen.Location = new global::System.Drawing.Point(267, 42);
			this.lblTen.Name = "lblTen";
			this.lblTen.Size = new global::System.Drawing.Size(40, 16);
			this.lblTen.TabIndex = 2;
			this.lblTen.Text = "Tên:";
			this.lblTen.TextAlign = global::System.Drawing.ContentAlignment.MiddleRight;
			this.label1.BackColor = global::System.Drawing.Color.Transparent;
			this.label1.ForeColor = global::System.Drawing.Color.FromArgb(192, 0, 0);
			this.label1.Location = new global::System.Drawing.Point(19, 39);
			this.label1.Name = "label1";
			this.label1.Size = new global::System.Drawing.Size(92, 23);
			this.label1.TabIndex = 1;
			this.label1.Text = "Mã :";
			this.label1.TextAlign = global::System.Drawing.ContentAlignment.MiddleRight;
			this.txtMa.Location = new global::System.Drawing.Point(114, 38);
			this.txtMa.MaxLength = 20;
			this.txtMa.Name = "txtMa";
			this.txtMa.Size = new global::System.Drawing.Size(147, 21);
			this.txtMa.TabIndex = 0;
			this.grdList.AutomaticSort = false;
			this.grdList.ContextMenuStrip = this.contextMenuStrip1;
			gridEXLayout.LayoutString = componentResourceManager.GetString("grdList_DesignTimeLayout.LayoutString");
			this.grdList.DesignTimeLayout = gridEXLayout;
			this.grdList.Dock = global::System.Windows.Forms.DockStyle.Fill;
			this.grdList.DynamicFiltering = true;
			this.grdList.EnterKeyBehavior = global::Janus.Windows.GridEX.EnterKeyBehavior.None;
			this.grdList.FilterMode = global::Janus.Windows.GridEX.FilterMode.Automatic;
			this.grdList.FilterRowUpdateMode = global::Janus.Windows.GridEX.FilterRowUpdateMode.WhenValueChanges;
			this.grdList.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.grdList.FrozenColumns = 2;
			this.grdList.GroupByBoxVisible = false;
			this.grdList.HideSelection = global::Janus.Windows.GridEX.HideSelection.Highlight;
			this.grdList.IncrementalSearchMode = global::Janus.Windows.GridEX.IncrementalSearchMode.FirstCharacter;
			this.grdList.Location = new global::System.Drawing.Point(0, 0);
			this.grdList.Name = "grdList";
			this.grdList.RecordNavigator = true;
			this.grdList.RowHeaders = global::Janus.Windows.GridEX.InheritableBoolean.True;
			this.grdList.Size = new global::System.Drawing.Size(784, 348);
			this.grdList.TabIndex = 5;
			this.grdList.TabStop = false;
			this.grdList.VisualStyle = global::Janus.Windows.GridEX.VisualStyle.VS2005;
			this.contextMenuStrip1.Items.AddRange(new global::System.Windows.Forms.ToolStripItem[]
			{
				this.mnuInsert,
				this.mnuUpdate,
				this.mnuDelete,
				this.toolStripMenuItem1,
				this.mnuPrint
			});
			this.contextMenuStrip1.Name = "contextMenuStrip1";
			this.contextMenuStrip1.Size = new global::System.Drawing.Size(142, 98);
			this.mnuInsert.Name = "mnuInsert";
			this.mnuInsert.Size = new global::System.Drawing.Size(141, 22);
			this.mnuInsert.Text = "Thêm mới";
			this.mnuUpdate.Name = "mnuUpdate";
			this.mnuUpdate.Size = new global::System.Drawing.Size(141, 22);
			this.mnuUpdate.Text = "Cập nhật";
			this.mnuDelete.Name = "mnuDelete";
			this.mnuDelete.Size = new global::System.Drawing.Size(141, 22);
			this.mnuDelete.Text = "Xóa";
			this.toolStripMenuItem1.Name = "toolStripMenuItem1";
			this.toolStripMenuItem1.Size = new global::System.Drawing.Size(138, 6);
			this.mnuPrint.Name = "mnuPrint";
			this.mnuPrint.Size = new global::System.Drawing.Size(141, 22);
			this.mnuPrint.Text = "In danh sách";
			base.AutoScaleDimensions = new global::System.Drawing.SizeF(6f, 13f);
			base.AutoScaleMode = global::System.Windows.Forms.AutoScaleMode.Font;
			base.ClientSize = new global::System.Drawing.Size(784, 562);
			base.Controls.Add(this.grdList);
			base.Controls.Add(this.pnlView);
			base.Controls.Add(this.pnlBottom);
			base.Controls.Add(this.ribbonStatusBar1);
			base.Controls.Add(this.pnlTOP);
			base.KeyPreview = true;
			base.MaximizeBox = false;
			base.Name = "DMUC_KIEUDMUC";
			base.ShowIcon = false;
			base.StartPosition = global::System.Windows.Forms.FormStartPosition.CenterScreen;
			this.Text = "Danh mục...";
			this.pnlBottom.ResumeLayout(false);
			this.pnlView.ResumeLayout(false);
			((global::System.ComponentModel.ISupportInitialize)this.uiTab1).EndInit();
			this.uiTab1.ResumeLayout(false);
			this.uiTabPage1.ResumeLayout(false);
			this.uiTabPage1.PerformLayout();
			((global::System.ComponentModel.ISupportInitialize)this.grdList).EndInit();
			this.contextMenuStrip1.ResumeLayout(false);
			base.ResumeLayout(false);
		}

		// Token: 0x04001046 RID: 4166
		private global::System.ComponentModel.IContainer components = null;

		// Token: 0x04001047 RID: 4167
		private global::System.Windows.Forms.Panel pnlTOP;

		// Token: 0x04001048 RID: 4168
		private global::Janus.Windows.Ribbon.RibbonStatusBar ribbonStatusBar1;

		// Token: 0x04001049 RID: 4169
		private global::System.Windows.Forms.Panel pnlBottom;

		// Token: 0x0400104A RID: 4170
		private global::System.Windows.Forms.Panel pnlView;

		// Token: 0x0400104B RID: 4171
		public global::Janus.Windows.GridEX.GridEX grdList;

		// Token: 0x0400104C RID: 4172
		private global::Janus.Windows.EditControls.UIButton cmdSave;

		// Token: 0x0400104D RID: 4173
		private global::Janus.Windows.EditControls.UIButton cmdCancel;

		// Token: 0x0400104E RID: 4174
		private global::Janus.Windows.EditControls.UIButton cmdDelete;

		// Token: 0x0400104F RID: 4175
		private global::Janus.Windows.EditControls.UIButton cmdUpdate;

		// Token: 0x04001050 RID: 4176
		private global::Janus.Windows.EditControls.UIButton cmdNew;

		// Token: 0x04001051 RID: 4177
		private global::Janus.Windows.UI.Tab.UITab uiTab1;

		// Token: 0x04001052 RID: 4178
		private global::Janus.Windows.UI.Tab.UITabPage uiTabPage1;

		// Token: 0x04001053 RID: 4179
		private global::Janus.Windows.EditControls.UIButton cmdPrint;

		// Token: 0x04001054 RID: 4180
		private global::Janus.Windows.Ribbon.LabelCommand labelCommand1;

		// Token: 0x04001055 RID: 4181
		private global::Janus.Windows.Ribbon.LabelCommand labelCommand2;

		// Token: 0x04001056 RID: 4182
		private global::Janus.Windows.GridEX.EditControls.EditBox txtTen;

		// Token: 0x04001057 RID: 4183
		private global::System.Windows.Forms.Label lblTen;

		// Token: 0x04001058 RID: 4184
		private global::System.Windows.Forms.Label label1;

		// Token: 0x04001059 RID: 4185
		private global::Janus.Windows.GridEX.EditControls.EditBox txtMa;

		// Token: 0x0400105A RID: 4186
		private global::Janus.Windows.Ribbon.LabelCommand labelCommand3;

		// Token: 0x0400105B RID: 4187
		private global::Janus.Windows.Ribbon.LabelCommand labelCommand4;

		// Token: 0x0400105C RID: 4188
		private global::Janus.Windows.Ribbon.LabelCommand labelCommand5;

		// Token: 0x0400105D RID: 4189
		private global::Janus.Windows.Ribbon.LabelCommand labelCommand6;

		// Token: 0x0400105E RID: 4190
		private global::Janus.Windows.EditControls.UICheckBox chkTrangthai;

		// Token: 0x0400105F RID: 4191
		private global::System.Windows.Forms.Label lblMsg;

		// Token: 0x04001060 RID: 4192
		private global::Janus.Windows.GridEX.EditControls.EditBox txtMotathem;

		// Token: 0x04001061 RID: 4193
		private global::System.Windows.Forms.Label label4;

		// Token: 0x04001062 RID: 4194
		private global::Janus.Windows.EditControls.UICheckBox chkAutoNew;

		// Token: 0x04001063 RID: 4195
		private global::System.Windows.Forms.ContextMenuStrip contextMenuStrip1;

		// Token: 0x04001064 RID: 4196
		private global::System.Windows.Forms.ToolStripMenuItem mnuInsert;

		// Token: 0x04001065 RID: 4197
		private global::System.Windows.Forms.ToolStripMenuItem mnuUpdate;

		// Token: 0x04001066 RID: 4198
		private global::System.Windows.Forms.ToolStripMenuItem mnuDelete;

		// Token: 0x04001067 RID: 4199
		private global::System.Windows.Forms.ToolStripSeparator toolStripMenuItem1;

		// Token: 0x04001068 RID: 4200
		private global::System.Windows.Forms.ToolStripMenuItem mnuPrint;

		// Token: 0x04001069 RID: 4201
		private global::System.Windows.Forms.Label label2;

		// Token: 0x0400106A RID: 4202
		private global::Janus.Windows.GridEX.EditControls.EditBox txtID;

		// Token: 0x0400106B RID: 4203
		private global::Janus.Windows.EditControls.UICheckBox chkdungchung;
	}
}
