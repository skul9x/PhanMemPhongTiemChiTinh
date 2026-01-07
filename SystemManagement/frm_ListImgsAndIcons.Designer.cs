namespace VietBaIT.HISLink.SystemManagement
{
	// Token: 0x0200001B RID: 27
	public partial class frm_ListImgsAndIcons : global::System.Windows.Forms.Form
	{
		// Token: 0x060002AC RID: 684 RVA: 0x0001DBCC File Offset: 0x0001BFCC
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

		// Token: 0x060002CB RID: 715 RVA: 0x0001DECC File Offset: 0x0001C2CC
		[global::System.Diagnostics.DebuggerStepThrough]
		private void InitializeComponent()
		{
			this.components = new global::System.ComponentModel.Container();
			global::System.Resources.ResourceManager resources = new global::System.Resources.ResourceManager(typeof(global::VietBaIT.HISLink.SystemManagement.frm_ListImgsAndIcons));
			this.StatusBar1 = new global::System.Windows.Forms.StatusBar();
			this.StatusBarPanel1 = new global::System.Windows.Forms.StatusBarPanel();
			this.StatusBarPanel5 = new global::System.Windows.Forms.StatusBarPanel();
			this.ToolBar1 = new global::System.Windows.Forms.ToolBar();
			this.ToolBarButton1 = new global::System.Windows.Forms.ToolBarButton();
			this.ToolBarButton6 = new global::System.Windows.Forms.ToolBarButton();
			this.ImageList1 = new global::System.Windows.Forms.ImageList(this.components);
			this.grdList = new global::System.Windows.Forms.DataGrid();
			this.Sys_IMGANDICON = new global::System.Windows.Forms.DataGridTableStyle();
			this.DataGridTextBoxColumn10 = new global::System.Windows.Forms.DataGridTextBoxColumn();
			this.DataGridTextBoxColumn1 = new global::System.Windows.Forms.DataGridTextBoxColumn();
			this.DataGridTextBoxColumn2 = new global::System.Windows.Forms.DataGridTextBoxColumn();
			this.ToolBarButton2 = new global::System.Windows.Forms.ToolBarButton();
			this.StatusBarPanel2 = new global::System.Windows.Forms.StatusBarPanel();
			this.DataGridTextBoxColumn3 = new global::System.Windows.Forms.DataGridTextBoxColumn();
			((global::System.ComponentModel.ISupportInitialize)this.StatusBarPanel1).BeginInit();
			((global::System.ComponentModel.ISupportInitialize)this.StatusBarPanel5).BeginInit();
			((global::System.ComponentModel.ISupportInitialize)this.grdList).BeginInit();
			((global::System.ComponentModel.ISupportInitialize)this.StatusBarPanel2).BeginInit();
			this.SuspendLayout();
			global::System.Windows.Forms.Control statusBar = this.StatusBar1;
			global::System.Drawing.Point location = new global::System.Drawing.Point(0, 311);
			statusBar.Location = location;
			this.StatusBar1.Name = "StatusBar1";
			this.StatusBar1.Panels.AddRange(new global::System.Windows.Forms.StatusBarPanel[]
			{
				this.StatusBarPanel1,
				this.StatusBarPanel2,
				this.StatusBarPanel5
			});
			this.StatusBar1.ShowPanels = true;
			global::System.Windows.Forms.Control statusBar2 = this.StatusBar1;
			global::System.Drawing.Size size = new global::System.Drawing.Size(514, 22);
			statusBar2.Size = size;
			this.StatusBar1.SizingGrip = false;
			this.StatusBar1.TabIndex = 0;
			this.StatusBar1.Text = "StatusBar1";
			this.StatusBarPanel1.AutoSize = global::System.Windows.Forms.StatusBarPanelAutoSize.Contents;
			this.StatusBarPanel1.Text = "Thêm mới : Ctr+I";
			this.StatusBarPanel1.Width = 98;
			this.StatusBarPanel5.AutoSize = global::System.Windows.Forms.StatusBarPanelAutoSize.Contents;
			this.StatusBarPanel5.Text = "Thoát : Esc";
			this.StatusBarPanel5.Width = 71;
			this.ToolBar1.Buttons.AddRange(new global::System.Windows.Forms.ToolBarButton[]
			{
				this.ToolBarButton1,
				this.ToolBarButton2,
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
			size = new global::System.Drawing.Size(514, 28);
			toolBar2.Size = size;
			this.ToolBar1.TabIndex = 1;
			this.ToolBarButton1.ImageIndex = 0;
			this.ToolBarButton1.Tag = "0";
			this.ToolBarButton1.ToolTipText = "Thêm mới (Ctr+I)";
			this.ToolBarButton6.ImageIndex = 6;
			this.ToolBarButton6.Tag = "2";
			this.ToolBarButton6.ToolTipText = "Thoát (Escape)";
			global::System.Windows.Forms.ImageList imageList = this.ImageList1;
			size = new global::System.Drawing.Size(16, 16);
			imageList.ImageSize = size;
			this.ImageList1.ImageStream = (global::System.Windows.Forms.ImageListStreamer)resources.GetObject("ImageList1.ImageStream");
			this.ImageList1.TransparentColor = global::System.Drawing.Color.Transparent;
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
			size = new global::System.Drawing.Size(514, 283);
			grdList2.Size = size;
			this.grdList.TabIndex = 2;
			this.grdList.TableStyles.AddRange(new global::System.Windows.Forms.DataGridTableStyle[]
			{
				this.Sys_IMGANDICON
			});
			this.Sys_IMGANDICON.DataGrid = this.grdList;
			this.Sys_IMGANDICON.GridColumnStyles.AddRange(new global::System.Windows.Forms.DataGridColumnStyle[]
			{
				this.DataGridTextBoxColumn10,
				this.DataGridTextBoxColumn3,
				this.DataGridTextBoxColumn1,
				this.DataGridTextBoxColumn2
			});
			this.Sys_IMGANDICON.HeaderForeColor = global::System.Drawing.SystemColors.ControlText;
			this.Sys_IMGANDICON.MappingName = "";
			this.Sys_IMGANDICON.RowHeaderWidth = 5;
			this.Sys_IMGANDICON.SelectionBackColor = global::System.Drawing.Color.MediumSlateBlue;
			this.DataGridTextBoxColumn10.Format = "";
			this.DataGridTextBoxColumn10.FormatInfo = null;
			this.DataGridTextBoxColumn10.MappingName = "";
			this.DataGridTextBoxColumn10.NullText = "";
			this.DataGridTextBoxColumn10.Width = 0;
			this.DataGridTextBoxColumn1.Format = "";
			this.DataGridTextBoxColumn1.FormatInfo = null;
			this.DataGridTextBoxColumn1.HeaderText = "Tên File";
			this.DataGridTextBoxColumn1.MappingName = "sFileName";
			this.DataGridTextBoxColumn1.NullText = "";
			this.DataGridTextBoxColumn1.Width = 101;
			this.DataGridTextBoxColumn2.Format = "";
			this.DataGridTextBoxColumn2.FormatInfo = null;
			this.DataGridTextBoxColumn2.HeaderText = "Đường dẫn đầy đủ";
			this.DataGridTextBoxColumn2.MappingName = "sFilePath";
			this.DataGridTextBoxColumn2.NullText = "";
			this.DataGridTextBoxColumn2.Width = 301;
			this.ToolBarButton2.ImageIndex = 2;
			this.ToolBarButton2.Tag = "1";
			this.StatusBarPanel2.AutoSize = global::System.Windows.Forms.StatusBarPanelAutoSize.Contents;
			this.StatusBarPanel2.Text = "Xóa: Ctr+D";
			this.StatusBarPanel2.Width = 70;
			this.DataGridTextBoxColumn3.Format = "";
			this.DataGridTextBoxColumn3.FormatInfo = null;
			this.DataGridTextBoxColumn3.MappingName = "ID";
			this.DataGridTextBoxColumn3.NullText = "";
			this.DataGridTextBoxColumn3.Width = 0;
			size = new global::System.Drawing.Size(5, 13);
			this.AutoScaleBaseSize = size;
			size = new global::System.Drawing.Size(514, 333);
			this.ClientSize = size;
			this.Controls.Add(this.grdList);
			this.Controls.Add(this.ToolBar1);
			this.Controls.Add(this.StatusBar1);
			this.Icon = (global::System.Drawing.Icon)resources.GetObject("$this.Icon");
			this.KeyPreview = true;
			this.Name = "frm_ListImgsAndIcons";
			this.StartPosition = global::System.Windows.Forms.FormStartPosition.CenterScreen;
			this.Text = "Danh sách các File ảnh và Icon cần cập nhật";
			((global::System.ComponentModel.ISupportInitialize)this.StatusBarPanel1).EndInit();
			((global::System.ComponentModel.ISupportInitialize)this.StatusBarPanel5).EndInit();
			((global::System.ComponentModel.ISupportInitialize)this.grdList).EndInit();
			((global::System.ComponentModel.ISupportInitialize)this.StatusBarPanel2).EndInit();
			this.ResumeLayout(false);
		}

		// Token: 0x0400011F RID: 287
		private global::System.ComponentModel.IContainer components;
	}
}
