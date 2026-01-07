namespace VietBaIT.HISLink.SystemManagement
{
	// Token: 0x0200001D RID: 29
	public partial class frm_ListUpdateVersion : global::System.Windows.Forms.Form
	{
		// Token: 0x060002F4 RID: 756 RVA: 0x0001FCCC File Offset: 0x0001E0CC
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

		// Token: 0x06000331 RID: 817 RVA: 0x000201E8 File Offset: 0x0001E5E8
		[global::System.Diagnostics.DebuggerStepThrough]
		private void InitializeComponent()
		{
			this.components = new global::System.ComponentModel.Container();
			global::System.ComponentModel.ComponentResourceManager resources = new global::System.ComponentModel.ComponentResourceManager(typeof(global::VietBaIT.HISLink.SystemManagement.frm_ListUpdateVersion));
			this.StatusBar1 = new global::System.Windows.Forms.StatusBar();
			this.StatusBarPanel1 = new global::System.Windows.Forms.StatusBarPanel();
			this.StatusBarPanel2 = new global::System.Windows.Forms.StatusBarPanel();
			this.StatusBarPanel3 = new global::System.Windows.Forms.StatusBarPanel();
			this.StatusBarPanel4 = new global::System.Windows.Forms.StatusBarPanel();
			this.StatusBarPanel6 = new global::System.Windows.Forms.StatusBarPanel();
			this.StatusBarPanel5 = new global::System.Windows.Forms.StatusBarPanel();
			this.ToolBar1 = new global::System.Windows.Forms.ToolBar();
			this.ToolBarButton1 = new global::System.Windows.Forms.ToolBarButton();
			this.ToolBarButton2 = new global::System.Windows.Forms.ToolBarButton();
			this.ToolBarButton3 = new global::System.Windows.Forms.ToolBarButton();
			this.ToolBarButton4 = new global::System.Windows.Forms.ToolBarButton();
			this.ToolBarButton5 = new global::System.Windows.Forms.ToolBarButton();
			this.ToolBarButton7 = new global::System.Windows.Forms.ToolBarButton();
			this.ToolBarButton6 = new global::System.Windows.Forms.ToolBarButton();
			this.ImageList1 = new global::System.Windows.Forms.ImageList(this.components);
			this.grdList = new global::System.Windows.Forms.DataGrid();
			this.Sys_VERSION = new global::System.Windows.Forms.DataGridTableStyle();
			this.DataGridTextBoxColumn10 = new global::System.Windows.Forms.DataGridTextBoxColumn();
			this.DataGridTextBoxColumn1 = new global::System.Windows.Forms.DataGridTextBoxColumn();
			this.DataGridTextBoxColumn2 = new global::System.Windows.Forms.DataGridTextBoxColumn();
			this.DataGridTextBoxColumn7 = new global::System.Windows.Forms.DataGridTextBoxColumn();
			this.DataGridTextBoxColumn3 = new global::System.Windows.Forms.DataGridTextBoxColumn();
			this.DataGridTextBoxColumn6 = new global::System.Windows.Forms.DataGridTextBoxColumn();
			this.DataGridTextBoxColumn8 = new global::System.Windows.Forms.DataGridTextBoxColumn();
			this.DataGridTextBoxColumn9 = new global::System.Windows.Forms.DataGridTextBoxColumn();
			this.DataGridTextBoxColumn4 = new global::System.Windows.Forms.DataGridTextBoxColumn();
			this.DataGridTextBoxColumn5 = new global::System.Windows.Forms.DataGridTextBoxColumn();
			this.DataGridTextBoxColumn11 = new global::System.Windows.Forms.DataGridTextBoxColumn();
			this.DataGridTextBoxColumn12 = new global::System.Windows.Forms.DataGridTextBoxColumn();
			((global::System.ComponentModel.ISupportInitialize)this.StatusBarPanel1).BeginInit();
			((global::System.ComponentModel.ISupportInitialize)this.StatusBarPanel2).BeginInit();
			((global::System.ComponentModel.ISupportInitialize)this.StatusBarPanel3).BeginInit();
			((global::System.ComponentModel.ISupportInitialize)this.StatusBarPanel4).BeginInit();
			((global::System.ComponentModel.ISupportInitialize)this.StatusBarPanel6).BeginInit();
			((global::System.ComponentModel.ISupportInitialize)this.StatusBarPanel5).BeginInit();
			((global::System.ComponentModel.ISupportInitialize)this.grdList).BeginInit();
			this.SuspendLayout();
			global::System.Windows.Forms.Control statusBar = this.StatusBar1;
			global::System.Drawing.Point location = new global::System.Drawing.Point(0, 422);
			statusBar.Location = location;
			this.StatusBar1.Name = "StatusBar1";
			this.StatusBar1.Panels.AddRange(new global::System.Windows.Forms.StatusBarPanel[]
			{
				this.StatusBarPanel1,
				this.StatusBarPanel2,
				this.StatusBarPanel3,
				this.StatusBarPanel4,
				this.StatusBarPanel6,
				this.StatusBarPanel5
			});
			this.StatusBar1.ShowPanels = true;
			global::System.Windows.Forms.Control statusBar2 = this.StatusBar1;
			global::System.Drawing.Size size = new global::System.Drawing.Size(664, 22);
			statusBar2.Size = size;
			this.StatusBar1.SizingGrip = false;
			this.StatusBar1.TabIndex = 0;
			this.StatusBar1.Text = "StatusBar1";
			this.StatusBarPanel1.AutoSize = global::System.Windows.Forms.StatusBarPanelAutoSize.Spring;
			this.StatusBarPanel1.Name = "StatusBarPanel1";
			this.StatusBarPanel1.Text = "Thêm mới : Ctr+I";
			this.StatusBarPanel1.Width = 110;
			this.StatusBarPanel2.AutoSize = global::System.Windows.Forms.StatusBarPanelAutoSize.Spring;
			this.StatusBarPanel2.Name = "StatusBarPanel2";
			this.StatusBarPanel2.Text = "Cập nhật : Ctr+U";
			this.StatusBarPanel2.Width = 110;
			this.StatusBarPanel3.AutoSize = global::System.Windows.Forms.StatusBarPanelAutoSize.Spring;
			this.StatusBarPanel3.Name = "StatusBarPanel3";
			this.StatusBarPanel3.Text = "Xóa : Ctr+D";
			this.StatusBarPanel3.Width = 110;
			this.StatusBarPanel4.AutoSize = global::System.Windows.Forms.StatusBarPanelAutoSize.Spring;
			this.StatusBarPanel4.Name = "StatusBarPanel4";
			this.StatusBarPanel4.Text = "In danh sách : Ctr+P";
			this.StatusBarPanel4.Width = 110;
			this.StatusBarPanel6.AutoSize = global::System.Windows.Forms.StatusBarPanelAutoSize.Spring;
			this.StatusBarPanel6.Name = "StatusBarPanel6";
			this.StatusBarPanel6.Text = "In chi tiết : Alt+P";
			this.StatusBarPanel6.Width = 110;
			this.StatusBarPanel5.AutoSize = global::System.Windows.Forms.StatusBarPanelAutoSize.Spring;
			this.StatusBarPanel5.Name = "StatusBarPanel5";
			this.StatusBarPanel5.Text = "Thoát : Esc";
			this.StatusBarPanel5.Width = 110;
			this.ToolBar1.Buttons.AddRange(new global::System.Windows.Forms.ToolBarButton[]
			{
				this.ToolBarButton1,
				this.ToolBarButton2,
				this.ToolBarButton3,
				this.ToolBarButton4,
				this.ToolBarButton5,
				this.ToolBarButton7,
				this.ToolBarButton6
			});
			this.ToolBar1.DropDownArrows = true;
			this.ToolBar1.ImageList = this.ImageList1;
			global::System.Windows.Forms.Control toolBar = this.ToolBar1;
			location = new global::System.Drawing.Point(0, 0);
			toolBar.Location = location;
			this.ToolBar1.Name = "ToolBar1";
			this.ToolBar1.ShowToolTips = true;
			global::System.Windows.Forms.Control toolBar2 = this.ToolBar1;
			size = new global::System.Drawing.Size(664, 28);
			toolBar2.Size = size;
			this.ToolBar1.TabIndex = 1;
			this.ToolBarButton1.ImageIndex = 0;
			this.ToolBarButton1.Name = "ToolBarButton1";
			this.ToolBarButton1.Tag = "0";
			this.ToolBarButton1.ToolTipText = "Thêm mới (Ctr+I)";
			this.ToolBarButton2.ImageIndex = 1;
			this.ToolBarButton2.Name = "ToolBarButton2";
			this.ToolBarButton2.Tag = "1";
			this.ToolBarButton2.ToolTipText = "Cập nhật (Ctr+U)";
			this.ToolBarButton3.ImageIndex = 2;
			this.ToolBarButton3.Name = "ToolBarButton3";
			this.ToolBarButton3.Tag = "2";
			this.ToolBarButton3.ToolTipText = "Xóa (Ctr+D)";
			this.ToolBarButton4.ImageIndex = 3;
			this.ToolBarButton4.Name = "ToolBarButton4";
			this.ToolBarButton4.Tag = "3";
			this.ToolBarButton4.ToolTipText = "In danh sách (Ctr+P)";
			this.ToolBarButton5.ImageIndex = 4;
			this.ToolBarButton5.Name = "ToolBarButton5";
			this.ToolBarButton5.Tag = "4";
			this.ToolBarButton5.ToolTipText = "In chi tiết lịch sử từng phiên bản (Alt+P)";
			this.ToolBarButton7.ImageIndex = 6;
			this.ToolBarButton7.Name = "ToolBarButton7";
			this.ToolBarButton7.Tag = "6";
			this.ToolBarButton6.ImageIndex = 5;
			this.ToolBarButton6.Name = "ToolBarButton6";
			this.ToolBarButton6.Tag = "5";
			this.ToolBarButton6.ToolTipText = "Thoát (Escape)";
			this.ImageList1.ImageStream = (global::System.Windows.Forms.ImageListStreamer)resources.GetObject("ImageList1.ImageStream");
			this.ImageList1.TransparentColor = global::System.Drawing.Color.Transparent;
			this.ImageList1.Images.SetKeyName(0, "");
			this.ImageList1.Images.SetKeyName(1, "");
			this.ImageList1.Images.SetKeyName(2, "");
			this.ImageList1.Images.SetKeyName(3, "");
			this.ImageList1.Images.SetKeyName(4, "");
			this.ImageList1.Images.SetKeyName(5, "");
			this.ImageList1.Images.SetKeyName(6, "OK.PNG");
			this.grdList.BackgroundColor = global::System.Drawing.Color.White;
			this.grdList.CaptionVisible = false;
			this.grdList.DataMember = "";
			this.grdList.Dock = global::System.Windows.Forms.DockStyle.Fill;
			this.grdList.HeaderForeColor = global::System.Drawing.SystemColors.ControlText;
			global::System.Windows.Forms.Control grdList = this.grdList;
			location = new global::System.Drawing.Point(0, 28);
			grdList.Location = location;
			this.grdList.Name = "grdList";
			this.grdList.RowHeaderWidth = 5;
			global::System.Windows.Forms.Control grdList2 = this.grdList;
			size = new global::System.Drawing.Size(664, 394);
			grdList2.Size = size;
			this.grdList.TabIndex = 2;
			this.grdList.TableStyles.AddRange(new global::System.Windows.Forms.DataGridTableStyle[]
			{
				this.Sys_VERSION
			});
			this.Sys_VERSION.DataGrid = this.grdList;
			this.Sys_VERSION.GridColumnStyles.AddRange(new global::System.Windows.Forms.DataGridColumnStyle[]
			{
				this.DataGridTextBoxColumn10,
				this.DataGridTextBoxColumn1,
				this.DataGridTextBoxColumn2,
				this.DataGridTextBoxColumn7,
				this.DataGridTextBoxColumn3,
				this.DataGridTextBoxColumn6,
				this.DataGridTextBoxColumn8,
				this.DataGridTextBoxColumn9,
				this.DataGridTextBoxColumn4,
				this.DataGridTextBoxColumn5,
				this.DataGridTextBoxColumn11,
				this.DataGridTextBoxColumn12
			});
			this.Sys_VERSION.HeaderForeColor = global::System.Drawing.SystemColors.ControlText;
			this.Sys_VERSION.RowHeaderWidth = 5;
			this.Sys_VERSION.SelectionBackColor = global::System.Drawing.Color.MediumSlateBlue;
			this.DataGridTextBoxColumn10.Format = "";
			this.DataGridTextBoxColumn10.FormatInfo = null;
			this.DataGridTextBoxColumn10.NullText = "";
			this.DataGridTextBoxColumn10.Width = 0;
			this.DataGridTextBoxColumn1.Format = "";
			this.DataGridTextBoxColumn1.FormatInfo = null;
			this.DataGridTextBoxColumn1.MappingName = "PK_intID";
			this.DataGridTextBoxColumn1.Width = 0;
			this.DataGridTextBoxColumn2.Format = "";
			this.DataGridTextBoxColumn2.FormatInfo = null;
			this.DataGridTextBoxColumn2.HeaderText = "Tên File";
			this.DataGridTextBoxColumn2.MappingName = "sFileName";
			this.DataGridTextBoxColumn2.NullText = "";
			this.DataGridTextBoxColumn2.Width = 110;
			this.DataGridTextBoxColumn7.Format = "";
			this.DataGridTextBoxColumn7.FormatInfo = null;
			this.DataGridTextBoxColumn7.HeaderText = "Tên File nén";
			this.DataGridTextBoxColumn7.MappingName = "sRarFileName";
			this.DataGridTextBoxColumn7.NullText = "";
			this.DataGridTextBoxColumn7.Width = 110;
			this.DataGridTextBoxColumn3.Format = "";
			this.DataGridTextBoxColumn3.FormatInfo = null;
			this.DataGridTextBoxColumn3.HeaderText = "Số phiên bản";
			this.DataGridTextBoxColumn3.MappingName = "sVersion";
			this.DataGridTextBoxColumn3.NullText = "";
			this.DataGridTextBoxColumn3.Width = 110;
			this.DataGridTextBoxColumn6.Format = "";
			this.DataGridTextBoxColumn6.FormatInfo = null;
			this.DataGridTextBoxColumn6.HeaderText = "Dung lượng(Byte)";
			this.DataGridTextBoxColumn6.MappingName = "dblCapacity";
			this.DataGridTextBoxColumn6.NullText = "";
			this.DataGridTextBoxColumn6.Width = 110;
			this.DataGridTextBoxColumn8.Format = "";
			this.DataGridTextBoxColumn8.FormatInfo = null;
			this.DataGridTextBoxColumn8.MappingName = "intRar";
			this.DataGridTextBoxColumn8.NullText = "";
			this.DataGridTextBoxColumn8.Width = 0;
			this.DataGridTextBoxColumn9.Format = "";
			this.DataGridTextBoxColumn9.FormatInfo = null;
			this.DataGridTextBoxColumn9.MappingName = "intPatch";
			this.DataGridTextBoxColumn9.NullText = "";
			this.DataGridTextBoxColumn9.Width = 0;
			this.DataGridTextBoxColumn4.Format = "";
			this.DataGridTextBoxColumn4.FormatInfo = null;
			this.DataGridTextBoxColumn4.HeaderText = "Ngày cập nhật";
			this.DataGridTextBoxColumn4.MappingName = "tUpdatedDate";
			this.DataGridTextBoxColumn4.NullText = "";
			this.DataGridTextBoxColumn4.Width = 101;
			this.DataGridTextBoxColumn5.Format = "";
			this.DataGridTextBoxColumn5.FormatInfo = null;
			this.DataGridTextBoxColumn5.HeaderText = "Mô tả thêm";
			this.DataGridTextBoxColumn5.MappingName = "sDesc";
			this.DataGridTextBoxColumn5.NullText = "";
			this.DataGridTextBoxColumn5.Width = 250;
			this.DataGridTextBoxColumn11.Format = "";
			this.DataGridTextBoxColumn11.FormatInfo = null;
			this.DataGridTextBoxColumn11.HeaderText = "Cập nhật";
			this.DataGridTextBoxColumn11.MappingName = "bytConfirmed";
			this.DataGridTextBoxColumn11.ReadOnly = true;
			this.DataGridTextBoxColumn11.Width = 75;
			this.DataGridTextBoxColumn12.Format = "";
			this.DataGridTextBoxColumn12.FormatInfo = null;
			this.DataGridTextBoxColumn12.HeaderText = "Folder";
			this.DataGridTextBoxColumn12.MappingName = "sFolder";
			this.DataGridTextBoxColumn12.Width = 75;
			size = new global::System.Drawing.Size(5, 13);
			this.AutoScaleBaseSize = size;
			size = new global::System.Drawing.Size(664, 444);
			this.ClientSize = size;
			this.Controls.Add(this.grdList);
			this.Controls.Add(this.ToolBar1);
			this.Controls.Add(this.StatusBar1);
			this.Icon = (global::System.Drawing.Icon)resources.GetObject("$this.Icon");
			this.KeyPreview = true;
			this.Name = "frm_ListUpdateVersion";
			this.StartPosition = global::System.Windows.Forms.FormStartPosition.CenterScreen;
			this.Text = "Danh sách các File cần cập nhật";
			((global::System.ComponentModel.ISupportInitialize)this.StatusBarPanel1).EndInit();
			((global::System.ComponentModel.ISupportInitialize)this.StatusBarPanel2).EndInit();
			((global::System.ComponentModel.ISupportInitialize)this.StatusBarPanel3).EndInit();
			((global::System.ComponentModel.ISupportInitialize)this.StatusBarPanel4).EndInit();
			((global::System.ComponentModel.ISupportInitialize)this.StatusBarPanel6).EndInit();
			((global::System.ComponentModel.ISupportInitialize)this.StatusBarPanel5).EndInit();
			((global::System.ComponentModel.ISupportInitialize)this.grdList).EndInit();
			this.ResumeLayout(false);
			this.PerformLayout();
		}

		// Token: 0x0400013C RID: 316
		private global::System.ComponentModel.IContainer components;
	}
}
