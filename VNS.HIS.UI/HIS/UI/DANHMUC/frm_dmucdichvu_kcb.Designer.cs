namespace VNS.HIS.UI.DANHMUC
{
	// Token: 0x0200010C RID: 268
	public partial class frm_dmucdichvu_kcb : global::System.Windows.Forms.Form
	{
		// Token: 0x06001C1F RID: 7199 RVA: 0x00373524 File Offset: 0x00371724
		protected override void Dispose(bool disposing)
		{
			if (disposing && this.components != null)
			{
				this.components.Dispose();
			}
			base.Dispose(disposing);
		}

		// Token: 0x06001C20 RID: 7200 RVA: 0x0037355C File Offset: 0x0037175C
		private void InitializeComponent()
		{
			global::System.ComponentModel.ComponentResourceManager componentResourceManager = new global::System.ComponentModel.ComponentResourceManager(typeof(global::VNS.HIS.UI.DANHMUC.frm_dmucdichvu_kcb));
			global::Janus.Windows.GridEX.GridEXLayout gridEXLayout = new global::Janus.Windows.GridEX.GridEXLayout();
			global::Janus.Windows.UI.StatusBar.UIStatusBarPanel uistatusBarPanel = new global::Janus.Windows.UI.StatusBar.UIStatusBarPanel();
			global::Janus.Windows.UI.StatusBar.UIStatusBarPanel uistatusBarPanel2 = new global::Janus.Windows.UI.StatusBar.UIStatusBarPanel();
			global::Janus.Windows.UI.StatusBar.UIStatusBarPanel uistatusBarPanel3 = new global::Janus.Windows.UI.StatusBar.UIStatusBarPanel();
			global::Janus.Windows.UI.StatusBar.UIStatusBarPanel uistatusBarPanel4 = new global::Janus.Windows.UI.StatusBar.UIStatusBarPanel();
			this.sysColor = new global::System.Windows.Forms.ToolStrip();
			this.cmdNew = new global::System.Windows.Forms.ToolStripButton();
			this.toolStripSeparator1 = new global::System.Windows.Forms.ToolStripSeparator();
			this.cmdEdit = new global::System.Windows.Forms.ToolStripButton();
			this.toolStripSeparator2 = new global::System.Windows.Forms.ToolStripSeparator();
			this.cmdDelete = new global::System.Windows.Forms.ToolStripButton();
			this.toolStripSeparator4 = new global::System.Windows.Forms.ToolStripSeparator();
			this.cmdSaveAll = new global::System.Windows.Forms.ToolStripButton();
			this.toolStripButton1 = new global::System.Windows.Forms.ToolStripButton();
			this.uiGroupBox1 = new global::Janus.Windows.EditControls.UIGroupBox();
			this.label5 = new global::System.Windows.Forms.Label();
			this.cboRoomDept = new global::System.Windows.Forms.ComboBox();
			this.label1 = new global::System.Windows.Forms.Label();
			this.cboBacsi = new global::System.Windows.Forms.ComboBox();
			this.label2 = new global::System.Windows.Forms.Label();
			this.cboPhongBan = new global::System.Windows.Forms.ComboBox();
			this.label4 = new global::System.Windows.Forms.Label();
			this.cboDoituong = new global::System.Windows.Forms.ComboBox();
			this.cmdSearch = new global::Janus.Windows.EditControls.UIButton();
			this.label3 = new global::System.Windows.Forms.Label();
			this.cboLoaiKham = new global::System.Windows.Forms.ComboBox();
			this.uiGroupBox2 = new global::Janus.Windows.EditControls.UIGroupBox();
			this.grd_Insurance_Objects = new global::Janus.Windows.GridEX.GridEX();
			this.uiStatusBar2 = new global::Janus.Windows.UI.StatusBar.UIStatusBar();
			this.sysColor.SuspendLayout();
			((global::System.ComponentModel.ISupportInitialize)this.uiGroupBox1).BeginInit();
			this.uiGroupBox1.SuspendLayout();
			((global::System.ComponentModel.ISupportInitialize)this.uiGroupBox2).BeginInit();
			this.uiGroupBox2.SuspendLayout();
			((global::System.ComponentModel.ISupportInitialize)this.grd_Insurance_Objects).BeginInit();
			base.SuspendLayout();
			this.sysColor.BackColor = global::System.Drawing.Color.AliceBlue;
			this.sysColor.Items.AddRange(new global::System.Windows.Forms.ToolStripItem[]
			{
				this.cmdNew,
				this.toolStripSeparator1,
				this.cmdEdit,
				this.toolStripSeparator2,
				this.cmdDelete,
				this.toolStripSeparator4,
				this.cmdSaveAll,
				this.toolStripButton1
			});
			this.sysColor.Location = new global::System.Drawing.Point(0, 0);
			this.sysColor.Name = "sysColor";
			this.sysColor.Size = new global::System.Drawing.Size(1008, 31);
			this.sysColor.TabIndex = 4;
			this.sysColor.Text = "toolStrip1";
			this.cmdNew.Font = new global::System.Drawing.Font("Microsoft Sans Serif", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.cmdNew.Image = (global::System.Drawing.Image)componentResourceManager.GetObject("cmdNew.Image");
			this.cmdNew.ImageScaling = global::System.Windows.Forms.ToolStripItemImageScaling.None;
			this.cmdNew.ImageTransparentColor = global::System.Drawing.Color.Magenta;
			this.cmdNew.Name = "cmdNew";
			this.cmdNew.Size = new global::System.Drawing.Size(136, 28);
			this.cmdNew.Text = "&Thêm mới (Ctrl+N)";
			this.cmdNew.Click += new global::System.EventHandler(this.cmdNew_Click);
			this.toolStripSeparator1.Name = "toolStripSeparator1";
			this.toolStripSeparator1.Size = new global::System.Drawing.Size(6, 31);
			this.cmdEdit.Font = new global::System.Drawing.Font("Microsoft Sans Serif", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.cmdEdit.Image = (global::System.Drawing.Image)componentResourceManager.GetObject("cmdEdit.Image");
			this.cmdEdit.ImageScaling = global::System.Windows.Forms.ToolStripItemImageScaling.None;
			this.cmdEdit.ImageTransparentColor = global::System.Drawing.Color.Magenta;
			this.cmdEdit.Name = "cmdEdit";
			this.cmdEdit.Size = new global::System.Drawing.Size(98, 28);
			this.cmdEdit.Text = "&Sửa(Ctrl+E)";
			this.cmdEdit.Click += new global::System.EventHandler(this.cmdEdit_Click);
			this.toolStripSeparator2.Name = "toolStripSeparator2";
			this.toolStripSeparator2.Size = new global::System.Drawing.Size(6, 31);
			this.cmdDelete.Font = new global::System.Drawing.Font("Microsoft Sans Serif", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.cmdDelete.Image = (global::System.Drawing.Image)componentResourceManager.GetObject("cmdDelete.Image");
			this.cmdDelete.ImageScaling = global::System.Windows.Forms.ToolStripItemImageScaling.None;
			this.cmdDelete.ImageTransparentColor = global::System.Drawing.Color.Magenta;
			this.cmdDelete.Name = "cmdDelete";
			this.cmdDelete.Size = new global::System.Drawing.Size(99, 28);
			this.cmdDelete.Text = "&Xoá(Ctrl+D)";
			this.cmdDelete.Click += new global::System.EventHandler(this.cmdDelete_Click);
			this.toolStripSeparator4.Name = "toolStripSeparator4";
			this.toolStripSeparator4.Size = new global::System.Drawing.Size(6, 31);
			this.cmdSaveAll.Font = new global::System.Drawing.Font("Microsoft Sans Serif", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.cmdSaveAll.Image = (global::System.Drawing.Image)componentResourceManager.GetObject("cmdSaveAll.Image");
			this.cmdSaveAll.ImageScaling = global::System.Windows.Forms.ToolStripItemImageScaling.None;
			this.cmdSaveAll.ImageTransparentColor = global::System.Drawing.Color.Magenta;
			this.cmdSaveAll.Name = "cmdSaveAll";
			this.cmdSaveAll.Size = new global::System.Drawing.Size(108, 36);
			this.cmdSaveAll.Text = "&Lưu toàn bộ";
			this.cmdSaveAll.Visible = false;
			this.cmdSaveAll.Click += new global::System.EventHandler(this.cmdSaveAll_Click);
			this.toolStripButton1.Font = new global::System.Drawing.Font("Microsoft Sans Serif", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.toolStripButton1.Image = (global::System.Drawing.Image)componentResourceManager.GetObject("toolStripButton1.Image");
			this.toolStripButton1.ImageScaling = global::System.Windows.Forms.ToolStripItemImageScaling.None;
			this.toolStripButton1.ImageTransparentColor = global::System.Drawing.Color.Magenta;
			this.toolStripButton1.Name = "toolStripButton1";
			this.toolStripButton1.Size = new global::System.Drawing.Size(94, 28);
			this.toolStripButton1.Text = "Thoát(Esc)";
			this.toolStripButton1.Click += new global::System.EventHandler(this.toolStripButton1_Click);
			this.uiGroupBox1.BackColor = global::System.Drawing.Color.AliceBlue;
			this.uiGroupBox1.Controls.Add(this.label5);
			this.uiGroupBox1.Controls.Add(this.cboRoomDept);
			this.uiGroupBox1.Controls.Add(this.label1);
			this.uiGroupBox1.Controls.Add(this.cboBacsi);
			this.uiGroupBox1.Controls.Add(this.label2);
			this.uiGroupBox1.Controls.Add(this.cboPhongBan);
			this.uiGroupBox1.Controls.Add(this.label4);
			this.uiGroupBox1.Controls.Add(this.cboDoituong);
			this.uiGroupBox1.Controls.Add(this.cmdSearch);
			this.uiGroupBox1.Controls.Add(this.label3);
			this.uiGroupBox1.Controls.Add(this.cboLoaiKham);
			this.uiGroupBox1.Dock = global::System.Windows.Forms.DockStyle.Top;
			this.uiGroupBox1.Font = new global::System.Drawing.Font("Microsoft Sans Serif", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.uiGroupBox1.Location = new global::System.Drawing.Point(0, 31);
			this.uiGroupBox1.Name = "uiGroupBox1";
			this.uiGroupBox1.Size = new global::System.Drawing.Size(1008, 91);
			this.uiGroupBox1.TabIndex = 5;
			this.uiGroupBox1.Text = "Thông tin tìm kiếm";
			this.uiGroupBox1.VisualStyle = global::Janus.Windows.UI.Dock.PanelVisualStyle.Office2003;
			this.label5.AutoSize = true;
			this.label5.Location = new global::System.Drawing.Point(28, 57);
			this.label5.Name = "label5";
			this.label5.Size = new global::System.Drawing.Size(43, 15);
			this.label5.TabIndex = 18;
			this.label5.Text = "Phòng";
			this.cboRoomDept.DropDownStyle = global::System.Windows.Forms.ComboBoxStyle.DropDownList;
			this.cboRoomDept.FormattingEnabled = true;
			this.cboRoomDept.Location = new global::System.Drawing.Point(97, 54);
			this.cboRoomDept.Name = "cboRoomDept";
			this.cboRoomDept.Size = new global::System.Drawing.Size(216, 23);
			this.cboRoomDept.TabIndex = 3;
			this.cboRoomDept.SelectedIndexChanged += new global::System.EventHandler(this.cboRoomDept_SelectedIndexChanged);
			this.label1.AutoSize = true;
			this.label1.Location = new global::System.Drawing.Point(337, 56);
			this.label1.Name = "label1";
			this.label1.Size = new global::System.Drawing.Size(40, 15);
			this.label1.TabIndex = 16;
			this.label1.Text = "Bác sĩ";
			this.cboBacsi.DropDownStyle = global::System.Windows.Forms.ComboBoxStyle.DropDownList;
			this.cboBacsi.FormattingEnabled = true;
			this.cboBacsi.Location = new global::System.Drawing.Point(427, 51);
			this.cboBacsi.Name = "cboBacsi";
			this.cboBacsi.Size = new global::System.Drawing.Size(216, 23);
			this.cboBacsi.TabIndex = 4;
			this.label2.AutoSize = true;
			this.label2.Location = new global::System.Drawing.Point(654, 23);
			this.label2.Name = "label2";
			this.label2.Size = new global::System.Drawing.Size(36, 15);
			this.label2.TabIndex = 14;
			this.label2.Text = "Khoa";
			this.cboPhongBan.Anchor = (global::System.Windows.Forms.AnchorStyles.Top | global::System.Windows.Forms.AnchorStyles.Right);
			this.cboPhongBan.DropDownStyle = global::System.Windows.Forms.ComboBoxStyle.DropDownList;
			this.cboPhongBan.FormattingEnabled = true;
			this.cboPhongBan.Location = new global::System.Drawing.Point(696, 19);
			this.cboPhongBan.Name = "cboPhongBan";
			this.cboPhongBan.Size = new global::System.Drawing.Size(300, 23);
			this.cboPhongBan.TabIndex = 2;
			this.cboPhongBan.SelectedIndexChanged += new global::System.EventHandler(this.comboBox2_SelectedIndexChanged);
			this.label4.AutoSize = true;
			this.label4.Location = new global::System.Drawing.Point(337, 25);
			this.label4.Name = "label4";
			this.label4.Size = new global::System.Drawing.Size(80, 15);
			this.label4.TabIndex = 12;
			this.label4.Text = "Đối tượng BN";
			this.cboDoituong.DropDownStyle = global::System.Windows.Forms.ComboBoxStyle.DropDownList;
			this.cboDoituong.FormattingEnabled = true;
			this.cboDoituong.Location = new global::System.Drawing.Point(427, 21);
			this.cboDoituong.Name = "cboDoituong";
			this.cboDoituong.Size = new global::System.Drawing.Size(216, 23);
			this.cboDoituong.TabIndex = 1;
			this.cmdSearch.Anchor = (global::System.Windows.Forms.AnchorStyles.Top | global::System.Windows.Forms.AnchorStyles.Right);
			this.cmdSearch.Font = new global::System.Drawing.Font("Microsoft Sans Serif", 9f, global::System.Drawing.FontStyle.Bold, global::System.Drawing.GraphicsUnit.Point, 0);
			this.cmdSearch.Image = (global::System.Drawing.Image)componentResourceManager.GetObject("cmdSearch.Image");
			this.cmdSearch.ImageSize = new global::System.Drawing.Size(24, 24);
			this.cmdSearch.Location = new global::System.Drawing.Point(828, 48);
			this.cmdSearch.Name = "cmdSearch";
			this.cmdSearch.Size = new global::System.Drawing.Size(168, 33);
			this.cmdSearch.TabIndex = 5;
			this.cmdSearch.Text = "&Tìm kiếm(F3)";
			this.cmdSearch.Click += new global::System.EventHandler(this.cmdSearch_Click);
			this.label3.AutoSize = true;
			this.label3.Location = new global::System.Drawing.Point(28, 27);
			this.label3.Name = "label3";
			this.label3.Size = new global::System.Drawing.Size(65, 15);
			this.label3.TabIndex = 5;
			this.label3.Text = "Loại khám";
			this.cboLoaiKham.DropDownStyle = global::System.Windows.Forms.ComboBoxStyle.DropDownList;
			this.cboLoaiKham.FormattingEnabled = true;
			this.cboLoaiKham.Location = new global::System.Drawing.Point(97, 24);
			this.cboLoaiKham.Name = "cboLoaiKham";
			this.cboLoaiKham.Size = new global::System.Drawing.Size(216, 23);
			this.cboLoaiKham.TabIndex = 0;
			this.uiGroupBox2.Controls.Add(this.grd_Insurance_Objects);
			this.uiGroupBox2.Controls.Add(this.uiStatusBar2);
			this.uiGroupBox2.Dock = global::System.Windows.Forms.DockStyle.Fill;
			this.uiGroupBox2.Font = new global::System.Drawing.Font("Microsoft Sans Serif", 8f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.uiGroupBox2.Image = (global::System.Drawing.Image)componentResourceManager.GetObject("uiGroupBox2.Image");
			this.uiGroupBox2.Location = new global::System.Drawing.Point(0, 122);
			this.uiGroupBox2.Name = "uiGroupBox2";
			this.uiGroupBox2.Size = new global::System.Drawing.Size(1008, 608);
			this.uiGroupBox2.TabIndex = 6;
			this.uiGroupBox2.Text = "&Thông tin hiển thị";
			this.uiGroupBox2.VisualStyle = global::Janus.Windows.UI.Dock.PanelVisualStyle.Office2003;
			gridEXLayout.LayoutString = componentResourceManager.GetString("grd_Insurance_Objects_DesignTimeLayout.LayoutString");
			this.grd_Insurance_Objects.DesignTimeLayout = gridEXLayout;
			this.grd_Insurance_Objects.Dock = global::System.Windows.Forms.DockStyle.Fill;
			this.grd_Insurance_Objects.FilterMode = global::Janus.Windows.GridEX.FilterMode.Automatic;
			this.grd_Insurance_Objects.FilterRowButtonStyle = global::Janus.Windows.GridEX.FilterRowButtonStyle.ConditionOperatorDropDown;
			this.grd_Insurance_Objects.FilterRowFormatStyle.BackColor = global::System.Drawing.Color.FromArgb(255, 255, 192);
			this.grd_Insurance_Objects.FilterRowUpdateMode = global::Janus.Windows.GridEX.FilterRowUpdateMode.WhenValueChanges;
			this.grd_Insurance_Objects.FocusStyle = global::Janus.Windows.GridEX.FocusStyle.Solid;
			this.grd_Insurance_Objects.Font = new global::System.Drawing.Font("Arial", 9f);
			this.grd_Insurance_Objects.GroupByBoxVisible = false;
			this.grd_Insurance_Objects.Location = new global::System.Drawing.Point(3, 18);
			this.grd_Insurance_Objects.Name = "grd_Insurance_Objects";
			this.grd_Insurance_Objects.RowHeaders = global::Janus.Windows.GridEX.InheritableBoolean.True;
			this.grd_Insurance_Objects.Size = new global::System.Drawing.Size(1002, 564);
			this.grd_Insurance_Objects.TabIndex = 13;
			this.grd_Insurance_Objects.TableHeaders = global::Janus.Windows.GridEX.InheritableBoolean.Default;
			this.grd_Insurance_Objects.VisualStyle = global::Janus.Windows.GridEX.VisualStyle.Office2007;
			this.grd_Insurance_Objects.CellUpdated += new global::Janus.Windows.GridEX.ColumnActionEventHandler(this.grd_Insurance_Objects_CellUpdated);
			this.grd_Insurance_Objects.UpdatingCell += new global::Janus.Windows.GridEX.UpdatingCellEventHandler(this.grd_Insurance_Objects_UpdatingCell);
			this.grd_Insurance_Objects.ApplyingFilter += new global::System.ComponentModel.CancelEventHandler(this.grd_Insurance_Objects_ApplyingFilter);
			this.uiStatusBar2.Font = new global::System.Drawing.Font("Microsoft Sans Serif", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.uiStatusBar2.Location = new global::System.Drawing.Point(3, 582);
			this.uiStatusBar2.Name = "uiStatusBar2";
			uistatusBarPanel.AutoSize = global::System.Windows.Forms.StatusBarPanelAutoSize.Contents;
			uistatusBarPanel.BorderColor = global::System.Drawing.Color.Empty;
			uistatusBarPanel.Key = "";
			uistatusBarPanel.ProgressBarValue = 0;
			uistatusBarPanel.Text = "Ctrl+N: thêm mới";
			uistatusBarPanel.Width = 107;
			uistatusBarPanel2.AutoSize = global::System.Windows.Forms.StatusBarPanelAutoSize.Contents;
			uistatusBarPanel2.BorderColor = global::System.Drawing.Color.Empty;
			uistatusBarPanel2.Key = "";
			uistatusBarPanel2.ProgressBarValue = 0;
			uistatusBarPanel2.Text = "Ctrl+E: sửa thông tin ";
			uistatusBarPanel2.Width = 127;
			uistatusBarPanel3.AutoSize = global::System.Windows.Forms.StatusBarPanelAutoSize.Contents;
			uistatusBarPanel3.BorderColor = global::System.Drawing.Color.Empty;
			uistatusBarPanel3.Key = "";
			uistatusBarPanel3.ProgressBarValue = 0;
			uistatusBarPanel3.Text = "Ctrl+D: xóa thông tin ";
			uistatusBarPanel3.Width = 128;
			uistatusBarPanel4.AutoSize = global::System.Windows.Forms.StatusBarPanelAutoSize.Contents;
			uistatusBarPanel4.BorderColor = global::System.Drawing.Color.Empty;
			uistatusBarPanel4.Key = "";
			uistatusBarPanel4.ProgressBarValue = 0;
			uistatusBarPanel4.Text = "Esc:Thoát Form hiện tại";
			uistatusBarPanel4.Width = 144;
			this.uiStatusBar2.Panels.AddRange(new global::Janus.Windows.UI.StatusBar.UIStatusBarPanel[]
			{
				uistatusBarPanel,
				uistatusBarPanel2,
				uistatusBarPanel3,
				uistatusBarPanel4
			});
			this.uiStatusBar2.Size = new global::System.Drawing.Size(1002, 23);
			this.uiStatusBar2.TabIndex = 12;
			this.uiStatusBar2.VisualStyle = global::Janus.Windows.UI.VisualStyle.Office2007;
			base.AutoScaleMode = global::System.Windows.Forms.AutoScaleMode.Inherit;
			base.ClientSize = new global::System.Drawing.Size(1008, 730);
			base.Controls.Add(this.uiGroupBox2);
			base.Controls.Add(this.uiGroupBox1);
			base.Controls.Add(this.sysColor);
			base.KeyPreview = true;
			base.Name = "frm_dmucdichvu_kcb";
			base.ShowIcon = false;
			base.ShowInTaskbar = false;
			base.StartPosition = global::System.Windows.Forms.FormStartPosition.CenterScreen;
			this.Text = "Danh mục dịch vụ khám chữa bệnh(kcb)";
			base.WindowState = global::System.Windows.Forms.FormWindowState.Maximized;
			base.Load += new global::System.EventHandler(this.frm_dmucdichvu_kcb_Load);
			this.sysColor.ResumeLayout(false);
			this.sysColor.PerformLayout();
			((global::System.ComponentModel.ISupportInitialize)this.uiGroupBox1).EndInit();
			this.uiGroupBox1.ResumeLayout(false);
			this.uiGroupBox1.PerformLayout();
			((global::System.ComponentModel.ISupportInitialize)this.uiGroupBox2).EndInit();
			this.uiGroupBox2.ResumeLayout(false);
			((global::System.ComponentModel.ISupportInitialize)this.grd_Insurance_Objects).EndInit();
			base.ResumeLayout(false);
			base.PerformLayout();
		}

		// Token: 0x04002DFA RID: 11770
		private global::System.ComponentModel.IContainer components = null;

		// Token: 0x04002DFB RID: 11771
		private global::System.Windows.Forms.ToolStrip sysColor;

		// Token: 0x04002DFC RID: 11772
		private global::System.Windows.Forms.ToolStripButton cmdNew;

		// Token: 0x04002DFD RID: 11773
		private global::System.Windows.Forms.ToolStripSeparator toolStripSeparator1;

		// Token: 0x04002DFE RID: 11774
		private global::System.Windows.Forms.ToolStripButton cmdEdit;

		// Token: 0x04002DFF RID: 11775
		private global::System.Windows.Forms.ToolStripSeparator toolStripSeparator2;

		// Token: 0x04002E00 RID: 11776
		private global::System.Windows.Forms.ToolStripButton cmdDelete;

		// Token: 0x04002E01 RID: 11777
		private global::System.Windows.Forms.ToolStripSeparator toolStripSeparator4;

		// Token: 0x04002E02 RID: 11778
		private global::System.Windows.Forms.ToolStripButton toolStripButton1;

		// Token: 0x04002E03 RID: 11779
		private global::Janus.Windows.EditControls.UIGroupBox uiGroupBox1;

		// Token: 0x04002E04 RID: 11780
		private global::Janus.Windows.EditControls.UIButton cmdSearch;

		// Token: 0x04002E05 RID: 11781
		private global::System.Windows.Forms.Label label3;

		// Token: 0x04002E06 RID: 11782
		private global::System.Windows.Forms.ComboBox cboLoaiKham;

		// Token: 0x04002E07 RID: 11783
		private global::Janus.Windows.EditControls.UIGroupBox uiGroupBox2;

		// Token: 0x04002E08 RID: 11784
		private global::System.Windows.Forms.Label label4;

		// Token: 0x04002E09 RID: 11785
		private global::System.Windows.Forms.ComboBox cboDoituong;

		// Token: 0x04002E0A RID: 11786
		private global::System.Windows.Forms.ToolStripButton cmdSaveAll;

		// Token: 0x04002E0B RID: 11787
		private global::System.Windows.Forms.Label label1;

		// Token: 0x04002E0C RID: 11788
		private global::System.Windows.Forms.ComboBox cboBacsi;

		// Token: 0x04002E0D RID: 11789
		private global::System.Windows.Forms.Label label2;

		// Token: 0x04002E0E RID: 11790
		private global::System.Windows.Forms.ComboBox cboPhongBan;

		// Token: 0x04002E0F RID: 11791
		private global::System.Windows.Forms.Label label5;

		// Token: 0x04002E10 RID: 11792
		private global::System.Windows.Forms.ComboBox cboRoomDept;

		// Token: 0x04002E11 RID: 11793
		private global::Janus.Windows.GridEX.GridEX grd_Insurance_Objects;

		// Token: 0x04002E12 RID: 11794
		private global::Janus.Windows.UI.StatusBar.UIStatusBar uiStatusBar2;
	}
}
