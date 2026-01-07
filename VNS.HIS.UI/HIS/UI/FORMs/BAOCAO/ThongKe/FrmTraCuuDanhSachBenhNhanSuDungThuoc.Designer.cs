namespace VNS.HIS.UI.Forms.Baocao.ThongKe
{
	// Token: 0x0200004C RID: 76
	public partial class FrmTraCuuDanhSachBenhNhanSuDungThuoc : global::System.Windows.Forms.Form
	{
		// Token: 0x06000507 RID: 1287 RVA: 0x000A801C File Offset: 0x000A621C
		protected override void Dispose(bool disposing)
		{
			if (disposing && this.components != null)
			{
				this.components.Dispose();
			}
			base.Dispose(disposing);
		}

		// Token: 0x06000508 RID: 1288 RVA: 0x000A8054 File Offset: 0x000A6254
		private void InitializeComponent()
		{
			this.components = new global::System.ComponentModel.Container();
			global::System.ComponentModel.ComponentResourceManager componentResourceManager = new global::System.ComponentModel.ComponentResourceManager(typeof(global::VNS.HIS.UI.Forms.Baocao.ThongKe.FrmTraCuuDanhSachBenhNhanSuDungThuoc));
			global::Janus.Windows.GridEX.GridEXLayout gridEXLayout = new global::Janus.Windows.GridEX.GridEXLayout();
			this.uiStatusBar1 = new global::Janus.Windows.UI.StatusBar.UIStatusBar();
			this.splitContainer1 = new global::System.Windows.Forms.SplitContainer();
			this.splitContainer2 = new global::System.Windows.Forms.SplitContainer();
			this.uiGroupBox2 = new global::Janus.Windows.EditControls.UIGroupBox();
			this.cboDoituongKCB = new global::Janus.Windows.EditControls.UIComboBox();
			this.label3 = new global::System.Windows.Forms.Label();
			this.label6 = new global::System.Windows.Forms.Label();
			this.txtthuoc = new global::VNS.HIS.UCs.AutoCompleteTextbox_Thuoc();
			this.dtToDate = new global::Janus.Windows.CalendarCombo.CalendarCombo();
			this.dtFromDate = new global::Janus.Windows.CalendarCombo.CalendarCombo();
			this.label2 = new global::System.Windows.Forms.Label();
			this.label1 = new global::System.Windows.Forms.Label();
			this.cmdExit = new global::System.Windows.Forms.Button();
			this.cmdExportToExcel = new global::System.Windows.Forms.Button();
			this.cmdSearch = new global::System.Windows.Forms.Button();
			this.uiGroupBox1 = new global::Janus.Windows.EditControls.UIGroupBox();
			this.grdResult = new global::Janus.Windows.GridEX.GridEX();
			((global::System.ComponentModel.ISupportInitialize)this.splitContainer1).BeginInit();
			this.splitContainer1.Panel1.SuspendLayout();
			this.splitContainer1.Panel2.SuspendLayout();
			this.splitContainer1.SuspendLayout();
			((global::System.ComponentModel.ISupportInitialize)this.splitContainer2).BeginInit();
			this.splitContainer2.Panel1.SuspendLayout();
			this.splitContainer2.Panel2.SuspendLayout();
			this.splitContainer2.SuspendLayout();
			((global::System.ComponentModel.ISupportInitialize)this.uiGroupBox2).BeginInit();
			this.uiGroupBox2.SuspendLayout();
			((global::System.ComponentModel.ISupportInitialize)this.uiGroupBox1).BeginInit();
			this.uiGroupBox1.SuspendLayout();
			((global::System.ComponentModel.ISupportInitialize)this.grdResult).BeginInit();
			base.SuspendLayout();
			this.uiStatusBar1.Location = new global::System.Drawing.Point(0, 580);
			this.uiStatusBar1.Name = "uiStatusBar1";
			this.uiStatusBar1.Size = new global::System.Drawing.Size(978, 25);
			this.uiStatusBar1.TabIndex = 0;
			this.splitContainer1.Dock = global::System.Windows.Forms.DockStyle.Fill;
			this.splitContainer1.FixedPanel = global::System.Windows.Forms.FixedPanel.Panel1;
			this.splitContainer1.IsSplitterFixed = true;
			this.splitContainer1.Location = new global::System.Drawing.Point(0, 0);
			this.splitContainer1.Name = "splitContainer1";
			this.splitContainer1.Panel1.Controls.Add(this.splitContainer2);
			this.splitContainer1.Panel2.Controls.Add(this.uiGroupBox1);
			this.splitContainer1.Size = new global::System.Drawing.Size(978, 580);
			this.splitContainer1.SplitterDistance = 271;
			this.splitContainer1.TabIndex = 1;
			this.splitContainer2.Dock = global::System.Windows.Forms.DockStyle.Fill;
			this.splitContainer2.FixedPanel = global::System.Windows.Forms.FixedPanel.Panel1;
			this.splitContainer2.IsSplitterFixed = true;
			this.splitContainer2.Location = new global::System.Drawing.Point(0, 0);
			this.splitContainer2.Name = "splitContainer2";
			this.splitContainer2.Orientation = global::System.Windows.Forms.Orientation.Horizontal;
			this.splitContainer2.Panel1.Controls.Add(this.uiGroupBox2);
			this.splitContainer2.Panel2.Controls.Add(this.cmdExit);
			this.splitContainer2.Panel2.Controls.Add(this.cmdExportToExcel);
			this.splitContainer2.Panel2.Controls.Add(this.cmdSearch);
			this.splitContainer2.Size = new global::System.Drawing.Size(271, 580);
			this.splitContainer2.SplitterDistance = 285;
			this.splitContainer2.TabIndex = 0;
			this.uiGroupBox2.Controls.Add(this.cboDoituongKCB);
			this.uiGroupBox2.Controls.Add(this.label3);
			this.uiGroupBox2.Controls.Add(this.label6);
			this.uiGroupBox2.Controls.Add(this.txtthuoc);
			this.uiGroupBox2.Controls.Add(this.dtToDate);
			this.uiGroupBox2.Controls.Add(this.dtFromDate);
			this.uiGroupBox2.Controls.Add(this.label2);
			this.uiGroupBox2.Controls.Add(this.label1);
			this.uiGroupBox2.Dock = global::System.Windows.Forms.DockStyle.Fill;
			this.uiGroupBox2.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.uiGroupBox2.Image = (global::System.Drawing.Image)componentResourceManager.GetObject("uiGroupBox2.Image");
			this.uiGroupBox2.Location = new global::System.Drawing.Point(0, 0);
			this.uiGroupBox2.Name = "uiGroupBox2";
			this.uiGroupBox2.Size = new global::System.Drawing.Size(271, 285);
			this.uiGroupBox2.TabIndex = 1;
			this.uiGroupBox2.Text = "Thông tin tìm kiếm";
			this.cboDoituongKCB.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.cboDoituongKCB.ItemsFormatStyle.FontBold = global::Janus.Windows.UI.TriState.True;
			this.cboDoituongKCB.Location = new global::System.Drawing.Point(88, 79);
			this.cboDoituongKCB.Name = "cboDoituongKCB";
			this.cboDoituongKCB.SelectInDataSource = true;
			this.cboDoituongKCB.Size = new global::System.Drawing.Size(144, 21);
			this.cboDoituongKCB.TabIndex = 35;
			this.cboDoituongKCB.Text = "Đối tượng";
			this.cboDoituongKCB.VisualStyle = global::Janus.Windows.UI.VisualStyle.Office2003;
			this.label3.Location = new global::System.Drawing.Point(5, 85);
			this.label3.Name = "label3";
			this.label3.Size = new global::System.Drawing.Size(77, 15);
			this.label3.TabIndex = 36;
			this.label3.Text = "- Đối tượng:";
			this.label3.TextAlign = global::System.Drawing.ContentAlignment.MiddleLeft;
			this.label6.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Bold, global::System.Drawing.GraphicsUnit.Point, 0);
			this.label6.Location = new global::System.Drawing.Point(6, 123);
			this.label6.Name = "label6";
			this.label6.Size = new global::System.Drawing.Size(263, 20);
			this.label6.TabIndex = 34;
			this.label6.Text = "Chọn thuốc muốn lọc";
			this.label6.TextAlign = global::System.Drawing.ContentAlignment.MiddleCenter;
			this.txtthuoc._backcolor = global::System.Drawing.Color.FromArgb(192, 255, 255);
			this.txtthuoc._Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Bold, global::System.Drawing.GraphicsUnit.Point, 0);
			this.txtthuoc.AllowedSelectPrice = false;
			this.txtthuoc.AutoCompleteList = (global::System.Collections.Generic.List<string>)componentResourceManager.GetObject("txtthuoc.AutoCompleteList");
			this.txtthuoc.BorderStyle = global::System.Windows.Forms.BorderStyle.FixedSingle;
			this.txtthuoc.CaseSensitive = false;
			this.txtthuoc.CompareNoID = true;
			this.txtthuoc.DefaultCode = "-1";
			this.txtthuoc.DefaultID = "-1";
			this.txtthuoc.Drug_ID = null;
			this.txtthuoc.ExtraWidth = 0;
			this.txtthuoc.ExtraWidth_Pre = 0;
			this.txtthuoc.FillValueAfterSelect = false;
			this.txtthuoc.GridView = false;
			this.txtthuoc.Location = new global::System.Drawing.Point(7, 149);
			this.txtthuoc.MaxHeight = 278;
			this.txtthuoc.MinTypedCharacters = 2;
			this.txtthuoc.MyCode = "-1";
			this.txtthuoc.MyID = "-1";
			this.txtthuoc.MyText = "";
			this.txtthuoc.Name = "txtthuoc";
			this.txtthuoc.RaiseEvent = false;
			this.txtthuoc.RaiseEventEnter = false;
			this.txtthuoc.RaiseEventEnterWhenEmpty = false;
			this.txtthuoc.SelectedIndex = -1;
			this.txtthuoc.Size = new global::System.Drawing.Size(262, 21);
			this.txtthuoc.splitChar = '@';
			this.txtthuoc.splitCharIDAndCode = '#';
			this.txtthuoc.TabIndex = 8;
			this.txtthuoc.TakeCode = false;
			this.txtthuoc.txtMyCode = null;
			this.txtthuoc.txtMyCode_Edit = null;
			this.txtthuoc.txtMyID = null;
			this.txtthuoc.txtMyID_Edit = null;
			this.txtthuoc.txtMyName = null;
			this.txtthuoc.txtMyName_Edit = null;
			this.txtthuoc.txtNext = null;
			this.dtToDate.CustomFormat = "dd/MM/yyyy";
			this.dtToDate.DateFormat = global::Janus.Windows.CalendarCombo.DateFormat.Custom;
			this.dtToDate.DropDownCalendar.Name = "";
			this.dtToDate.DropDownCalendar.VisualStyle = global::Janus.Windows.CalendarCombo.VisualStyle.Office2003;
			this.dtToDate.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.dtToDate.Location = new global::System.Drawing.Point(88, 52);
			this.dtToDate.Name = "dtToDate";
			this.dtToDate.ShowUpDown = true;
			this.dtToDate.Size = new global::System.Drawing.Size(144, 21);
			this.dtToDate.TabIndex = 7;
			this.dtToDate.Value = new global::System.DateTime(2014, 9, 28, 0, 0, 0, 0);
			this.dtToDate.VisualStyle = global::Janus.Windows.CalendarCombo.VisualStyle.Office2003;
			this.dtFromDate.CustomFormat = "dd/MM/yyyy";
			this.dtFromDate.DateFormat = global::Janus.Windows.CalendarCombo.DateFormat.Custom;
			this.dtFromDate.DropDownCalendar.Name = "";
			this.dtFromDate.DropDownCalendar.VisualStyle = global::Janus.Windows.CalendarCombo.VisualStyle.Office2003;
			this.dtFromDate.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.dtFromDate.Location = new global::System.Drawing.Point(88, 21);
			this.dtFromDate.Name = "dtFromDate";
			this.dtFromDate.ShowUpDown = true;
			this.dtFromDate.Size = new global::System.Drawing.Size(144, 21);
			this.dtFromDate.TabIndex = 6;
			this.dtFromDate.Value = new global::System.DateTime(2014, 9, 28, 0, 0, 0, 0);
			this.dtFromDate.VisualStyle = global::Janus.Windows.CalendarCombo.VisualStyle.Office2003;
			this.label2.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.label2.Location = new global::System.Drawing.Point(5, 57);
			this.label2.Name = "label2";
			this.label2.Size = new global::System.Drawing.Size(77, 15);
			this.label2.TabIndex = 4;
			this.label2.Text = "- Đến ngày";
			this.label2.TextAlign = global::System.Drawing.ContentAlignment.MiddleLeft;
			this.label1.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.label1.Location = new global::System.Drawing.Point(5, 25);
			this.label1.Name = "label1";
			this.label1.Size = new global::System.Drawing.Size(77, 15);
			this.label1.TabIndex = 3;
			this.label1.Text = "- Từ ngày";
			this.label1.TextAlign = global::System.Drawing.ContentAlignment.MiddleLeft;
			this.cmdExit.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.cmdExit.Image = (global::System.Drawing.Image)componentResourceManager.GetObject("cmdExit.Image");
			this.cmdExit.ImageAlign = global::System.Drawing.ContentAlignment.MiddleLeft;
			this.cmdExit.Location = new global::System.Drawing.Point(58, 98);
			this.cmdExit.Name = "cmdExit";
			this.cmdExit.Size = new global::System.Drawing.Size(138, 34);
			this.cmdExit.TabIndex = 5;
			this.cmdExit.Text = "Thoát (Esc)";
			this.cmdExit.UseVisualStyleBackColor = true;
			this.cmdExit.Click += new global::System.EventHandler(this.cmdExit_Click);
			this.cmdExportToExcel.Enabled = false;
			this.cmdExportToExcel.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.cmdExportToExcel.Image = (global::System.Drawing.Image)componentResourceManager.GetObject("cmdExportToExcel.Image");
			this.cmdExportToExcel.ImageAlign = global::System.Drawing.ContentAlignment.MiddleLeft;
			this.cmdExportToExcel.Location = new global::System.Drawing.Point(58, 58);
			this.cmdExportToExcel.Name = "cmdExportToExcel";
			this.cmdExportToExcel.Size = new global::System.Drawing.Size(138, 34);
			this.cmdExportToExcel.TabIndex = 4;
			this.cmdExportToExcel.Text = "Xuất Excel (F4)";
			this.cmdExportToExcel.UseVisualStyleBackColor = true;
			this.cmdExportToExcel.Click += new global::System.EventHandler(this.cmdExportToExcel_Click);
			this.cmdSearch.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.cmdSearch.Image = (global::System.Drawing.Image)componentResourceManager.GetObject("cmdSearch.Image");
			this.cmdSearch.ImageAlign = global::System.Drawing.ContentAlignment.MiddleLeft;
			this.cmdSearch.Location = new global::System.Drawing.Point(58, 18);
			this.cmdSearch.Name = "cmdSearch";
			this.cmdSearch.Size = new global::System.Drawing.Size(138, 34);
			this.cmdSearch.TabIndex = 3;
			this.cmdSearch.Text = "Tìm kiếm (F3)";
			this.cmdSearch.UseVisualStyleBackColor = true;
			this.cmdSearch.Click += new global::System.EventHandler(this.cmdSearch_Click);
			this.uiGroupBox1.Controls.Add(this.grdResult);
			this.uiGroupBox1.Dock = global::System.Windows.Forms.DockStyle.Fill;
			this.uiGroupBox1.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.uiGroupBox1.Image = (global::System.Drawing.Image)componentResourceManager.GetObject("uiGroupBox1.Image");
			this.uiGroupBox1.Location = new global::System.Drawing.Point(0, 0);
			this.uiGroupBox1.Name = "uiGroupBox1";
			this.uiGroupBox1.Size = new global::System.Drawing.Size(703, 580);
			this.uiGroupBox1.TabIndex = 1;
			this.uiGroupBox1.Text = "Danh sách thông tin";
			this.grdResult.AllowEdit = global::Janus.Windows.GridEX.InheritableBoolean.False;
			gridEXLayout.LayoutString = componentResourceManager.GetString("grdResult_DesignTimeLayout.LayoutString");
			this.grdResult.DesignTimeLayout = gridEXLayout;
			this.grdResult.Dock = global::System.Windows.Forms.DockStyle.Fill;
			this.grdResult.Font = new global::System.Drawing.Font("Arial", 9f);
			this.grdResult.GroupByBoxVisible = false;
			this.grdResult.HideSelection = global::Janus.Windows.GridEX.HideSelection.Highlight;
			this.grdResult.Location = new global::System.Drawing.Point(3, 18);
			this.grdResult.Name = "grdResult";
			this.grdResult.RecordNavigator = true;
			this.grdResult.RowHeaderContent = global::Janus.Windows.GridEX.RowHeaderContent.RowIndex;
			this.grdResult.RowHeaders = global::Janus.Windows.GridEX.InheritableBoolean.True;
			this.grdResult.Size = new global::System.Drawing.Size(697, 559);
			this.grdResult.TabIndex = 23;
			this.grdResult.TabStop = false;
			this.grdResult.TotalRow = global::Janus.Windows.GridEX.InheritableBoolean.True;
			this.grdResult.TotalRowFormatStyle.BackColor = global::System.Drawing.Color.FromArgb(255, 255, 192);
			this.grdResult.TotalRowPosition = global::Janus.Windows.GridEX.TotalRowPosition.BottomFixed;
			this.grdResult.VisualStyle = global::Janus.Windows.GridEX.VisualStyle.VS2005;
			base.AutoScaleDimensions = new global::System.Drawing.SizeF(7f, 15f);
			base.AutoScaleMode = global::System.Windows.Forms.AutoScaleMode.Font;
			base.ClientSize = new global::System.Drawing.Size(978, 605);
			base.Controls.Add(this.splitContainer1);
			base.Controls.Add(this.uiStatusBar1);
			this.Font = new global::System.Drawing.Font("Arial", 9f);
			base.Name = "FrmTraCuuDanhSachBenhNhanSuDungThuoc";
			this.Text = "Tra cứu sử dụng thuốc";
			base.Load += new global::System.EventHandler(this.FrmTraCuuDanhSachBenhNhanSuDungThuoc_Load);
			this.splitContainer1.Panel1.ResumeLayout(false);
			this.splitContainer1.Panel2.ResumeLayout(false);
			((global::System.ComponentModel.ISupportInitialize)this.splitContainer1).EndInit();
			this.splitContainer1.ResumeLayout(false);
			this.splitContainer2.Panel1.ResumeLayout(false);
			this.splitContainer2.Panel2.ResumeLayout(false);
			((global::System.ComponentModel.ISupportInitialize)this.splitContainer2).EndInit();
			this.splitContainer2.ResumeLayout(false);
			((global::System.ComponentModel.ISupportInitialize)this.uiGroupBox2).EndInit();
			this.uiGroupBox2.ResumeLayout(false);
			this.uiGroupBox2.PerformLayout();
			((global::System.ComponentModel.ISupportInitialize)this.uiGroupBox1).EndInit();
			this.uiGroupBox1.ResumeLayout(false);
			((global::System.ComponentModel.ISupportInitialize)this.grdResult).EndInit();
			base.ResumeLayout(false);
		}

		// Token: 0x0400089E RID: 2206
		private global::System.ComponentModel.IContainer components = null;

		// Token: 0x0400089F RID: 2207
		private global::Janus.Windows.UI.StatusBar.UIStatusBar uiStatusBar1;

		// Token: 0x040008A0 RID: 2208
		private global::System.Windows.Forms.SplitContainer splitContainer1;

		// Token: 0x040008A1 RID: 2209
		private global::System.Windows.Forms.SplitContainer splitContainer2;

		// Token: 0x040008A2 RID: 2210
		private global::Janus.Windows.EditControls.UIGroupBox uiGroupBox2;

		// Token: 0x040008A3 RID: 2211
		private global::System.Windows.Forms.Label label2;

		// Token: 0x040008A4 RID: 2212
		private global::System.Windows.Forms.Label label1;

		// Token: 0x040008A5 RID: 2213
		private global::Janus.Windows.CalendarCombo.CalendarCombo dtFromDate;

		// Token: 0x040008A6 RID: 2214
		private global::Janus.Windows.CalendarCombo.CalendarCombo dtToDate;

		// Token: 0x040008A7 RID: 2215
		private global::VNS.HIS.UCs.AutoCompleteTextbox_Thuoc txtthuoc;

		// Token: 0x040008A8 RID: 2216
		private global::System.Windows.Forms.Label label6;

		// Token: 0x040008A9 RID: 2217
		private global::System.Windows.Forms.Button cmdExit;

		// Token: 0x040008AA RID: 2218
		private global::System.Windows.Forms.Button cmdExportToExcel;

		// Token: 0x040008AB RID: 2219
		private global::System.Windows.Forms.Button cmdSearch;

		// Token: 0x040008AC RID: 2220
		private global::Janus.Windows.EditControls.UIGroupBox uiGroupBox1;

		// Token: 0x040008AD RID: 2221
		private global::Janus.Windows.GridEX.GridEX grdResult;

		// Token: 0x040008AE RID: 2222
		private global::Janus.Windows.EditControls.UIComboBox cboDoituongKCB;

		// Token: 0x040008AF RID: 2223
		private global::System.Windows.Forms.Label label3;
	}
}
