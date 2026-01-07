namespace VNS.HIS.UI.Forms.Baocao.ThongKe
{
	// Token: 0x02000050 RID: 80
	public partial class frm_baocao_soketquacls : global::System.Windows.Forms.Form
	{
		// Token: 0x06000537 RID: 1335 RVA: 0x000B0CFC File Offset: 0x000AEEFC
		protected override void Dispose(bool disposing)
		{
			if (disposing && this.components != null)
			{
				this.components.Dispose();
			}
			base.Dispose(disposing);
		}

		// Token: 0x06000538 RID: 1336 RVA: 0x000B0D34 File Offset: 0x000AEF34
		private void InitializeComponent()
		{
			global::System.ComponentModel.ComponentResourceManager componentResourceManager = new global::System.ComponentModel.ComponentResourceManager(typeof(global::VNS.HIS.UI.Forms.Baocao.ThongKe.frm_baocao_soketquacls));
			global::Janus.Windows.EditControls.UIComboBoxItem uicomboBoxItem = new global::Janus.Windows.EditControls.UIComboBoxItem();
			global::Janus.Windows.EditControls.UIComboBoxItem uicomboBoxItem2 = new global::Janus.Windows.EditControls.UIComboBoxItem();
			global::Janus.Windows.EditControls.UIComboBoxItem uicomboBoxItem3 = new global::Janus.Windows.EditControls.UIComboBoxItem();
			global::Janus.Windows.EditControls.UIComboBoxItem uicomboBoxItem4 = new global::Janus.Windows.EditControls.UIComboBoxItem();
			global::Janus.Windows.EditControls.UIComboBoxItem uicomboBoxItem5 = new global::Janus.Windows.EditControls.UIComboBoxItem();
			global::Janus.Windows.GridEX.GridEXLayout gridEXLayout = new global::Janus.Windows.GridEX.GridEXLayout();
			this.panel1 = new global::System.Windows.Forms.Panel();
			this.splitContainer1 = new global::System.Windows.Forms.SplitContainer();
			this.splitContainer2 = new global::System.Windows.Forms.SplitContainer();
			this.uiGroupBox2 = new global::Janus.Windows.EditControls.UIGroupBox();
			this.dtFromDate = new global::Janus.Windows.CalendarCombo.CalendarCombo();
			this.label5 = new global::System.Windows.Forms.Label();
			this.cboDoiTuong = new global::Janus.Windows.EditControls.UIComboBox();
			this.chkTinhTrang = new global::Janus.Windows.EditControls.UICheckBox();
			this.label3 = new global::System.Windows.Forms.Label();
			this.label2 = new global::System.Windows.Forms.Label();
			this.label1 = new global::System.Windows.Forms.Label();
			this.cboLoaiSo = new global::Janus.Windows.EditControls.UIComboBox();
			this.dtpToDate = new global::System.Windows.Forms.DateTimePicker();
			this.dtpFromDate = new global::System.Windows.Forms.DateTimePicker();
			this.uiGroupBox3 = new global::Janus.Windows.EditControls.UIGroupBox();
			this.cmdNhapketqua = new global::System.Windows.Forms.Button();
			this.label4 = new global::System.Windows.Forms.Label();
			this.cmdExit = new global::System.Windows.Forms.Button();
			this.cmdExportToExcel = new global::System.Windows.Forms.Button();
			this.cmdSearch = new global::System.Windows.Forms.Button();
			this.uiGroupBox1 = new global::Janus.Windows.EditControls.UIGroupBox();
			this.grdResult = new global::Janus.Windows.GridEX.GridEX();
			this.panel1.SuspendLayout();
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
			((global::System.ComponentModel.ISupportInitialize)this.uiGroupBox3).BeginInit();
			this.uiGroupBox3.SuspendLayout();
			((global::System.ComponentModel.ISupportInitialize)this.uiGroupBox1).BeginInit();
			this.uiGroupBox1.SuspendLayout();
			((global::System.ComponentModel.ISupportInitialize)this.grdResult).BeginInit();
			base.SuspendLayout();
			this.panel1.Controls.Add(this.splitContainer1);
			this.panel1.Dock = global::System.Windows.Forms.DockStyle.Fill;
			this.panel1.Location = new global::System.Drawing.Point(0, 0);
			this.panel1.Name = "panel1";
			this.panel1.Size = new global::System.Drawing.Size(1035, 540);
			this.panel1.TabIndex = 0;
			this.splitContainer1.Dock = global::System.Windows.Forms.DockStyle.Fill;
			this.splitContainer1.FixedPanel = global::System.Windows.Forms.FixedPanel.Panel1;
			this.splitContainer1.IsSplitterFixed = true;
			this.splitContainer1.Location = new global::System.Drawing.Point(0, 0);
			this.splitContainer1.Name = "splitContainer1";
			this.splitContainer1.Panel1.Controls.Add(this.splitContainer2);
			this.splitContainer1.Panel2.Controls.Add(this.uiGroupBox1);
			this.splitContainer1.Size = new global::System.Drawing.Size(1035, 540);
			this.splitContainer1.SplitterDistance = 233;
			this.splitContainer1.TabIndex = 0;
			this.splitContainer2.Dock = global::System.Windows.Forms.DockStyle.Fill;
			this.splitContainer2.Location = new global::System.Drawing.Point(0, 0);
			this.splitContainer2.Name = "splitContainer2";
			this.splitContainer2.Orientation = global::System.Windows.Forms.Orientation.Horizontal;
			this.splitContainer2.Panel1.Controls.Add(this.uiGroupBox2);
			this.splitContainer2.Panel2.Controls.Add(this.uiGroupBox3);
			this.splitContainer2.Size = new global::System.Drawing.Size(233, 540);
			this.splitContainer2.SplitterDistance = 220;
			this.splitContainer2.TabIndex = 0;
			this.uiGroupBox2.Controls.Add(this.dtFromDate);
			this.uiGroupBox2.Controls.Add(this.label5);
			this.uiGroupBox2.Controls.Add(this.cboDoiTuong);
			this.uiGroupBox2.Controls.Add(this.chkTinhTrang);
			this.uiGroupBox2.Controls.Add(this.label3);
			this.uiGroupBox2.Controls.Add(this.label2);
			this.uiGroupBox2.Controls.Add(this.label1);
			this.uiGroupBox2.Controls.Add(this.cboLoaiSo);
			this.uiGroupBox2.Controls.Add(this.dtpToDate);
			this.uiGroupBox2.Controls.Add(this.dtpFromDate);
			this.uiGroupBox2.Dock = global::System.Windows.Forms.DockStyle.Fill;
			this.uiGroupBox2.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.uiGroupBox2.Image = (global::System.Drawing.Image)componentResourceManager.GetObject("uiGroupBox2.Image");
			this.uiGroupBox2.Location = new global::System.Drawing.Point(0, 0);
			this.uiGroupBox2.Name = "uiGroupBox2";
			this.uiGroupBox2.Size = new global::System.Drawing.Size(233, 220);
			this.uiGroupBox2.TabIndex = 0;
			this.uiGroupBox2.Text = "Thông tin tìm kiếm";
			this.dtFromDate.CustomFormat = "dd/MM/yyyy";
			this.dtFromDate.DateFormat = global::Janus.Windows.CalendarCombo.DateFormat.Custom;
			this.dtFromDate.DropDownCalendar.Name = "";
			this.dtFromDate.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.dtFromDate.Location = new global::System.Drawing.Point(78, 190);
			this.dtFromDate.Name = "dtFromDate";
			this.dtFromDate.ShowUpDown = true;
			this.dtFromDate.Size = new global::System.Drawing.Size(110, 21);
			this.dtFromDate.TabIndex = 9;
			this.dtFromDate.Value = new global::System.DateTime(2014, 9, 28, 0, 0, 0, 0);
			this.label5.AutoSize = true;
			this.label5.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.label5.Location = new global::System.Drawing.Point(4, 41);
			this.label5.Name = "label5";
			this.label5.Size = new global::System.Drawing.Size(69, 15);
			this.label5.TabIndex = 8;
			this.label5.Text = "- Đối tượng";
			this.cboDoiTuong.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.cboDoiTuong.Location = new global::System.Drawing.Point(79, 38);
			this.cboDoiTuong.Name = "cboDoiTuong";
			this.cboDoiTuong.Size = new global::System.Drawing.Size(148, 21);
			this.cboDoiTuong.TabIndex = 0;
			this.cboDoiTuong.Text = "Chọn sổ kết quả";
			this.chkTinhTrang.Checked = true;
			this.chkTinhTrang.CheckState = global::System.Windows.Forms.CheckState.Checked;
			this.chkTinhTrang.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.chkTinhTrang.Location = new global::System.Drawing.Point(79, 161);
			this.chkTinhTrang.Name = "chkTinhTrang";
			this.chkTinhTrang.Size = new global::System.Drawing.Size(148, 23);
			this.chkTinhTrang.TabIndex = 6;
			this.chkTinhTrang.Text = "Trạng thái kết quả";
			this.chkTinhTrang.Visible = false;
			this.label3.AutoSize = true;
			this.label3.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.label3.Location = new global::System.Drawing.Point(5, 133);
			this.label3.Name = "label3";
			this.label3.Size = new global::System.Drawing.Size(55, 15);
			this.label3.TabIndex = 5;
			this.label3.Text = "- Loại sổ";
			this.label2.AutoSize = true;
			this.label2.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.label2.Location = new global::System.Drawing.Point(4, 105);
			this.label2.Name = "label2";
			this.label2.Size = new global::System.Drawing.Size(66, 15);
			this.label2.TabIndex = 4;
			this.label2.Text = "- Đến ngày";
			this.label1.AutoSize = true;
			this.label1.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.label1.Location = new global::System.Drawing.Point(6, 73);
			this.label1.Name = "label1";
			this.label1.Size = new global::System.Drawing.Size(58, 15);
			this.label1.TabIndex = 3;
			this.label1.Text = "- Từ ngày";
			this.cboLoaiSo.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			uicomboBoxItem.FormatStyle.Alpha = 0;
			uicomboBoxItem.IsSeparator = false;
			uicomboBoxItem.Text = "Tất cả";
			uicomboBoxItem.Value = -1;
			uicomboBoxItem2.FormatStyle.Alpha = 0;
			uicomboBoxItem2.IsSeparator = false;
			uicomboBoxItem2.Text = "Huyết học";
			uicomboBoxItem2.Value = 1;
			uicomboBoxItem3.FormatStyle.Alpha = 0;
			uicomboBoxItem3.IsSeparator = false;
			uicomboBoxItem3.Text = "Sinh hóa - miễn dịch";
			uicomboBoxItem3.Value = 2;
			uicomboBoxItem4.FormatStyle.Alpha = 0;
			uicomboBoxItem4.IsSeparator = false;
			uicomboBoxItem4.Text = "Nước tiểu";
			uicomboBoxItem4.Value = 3;
			uicomboBoxItem5.FormatStyle.Alpha = 0;
			uicomboBoxItem5.IsSeparator = false;
			uicomboBoxItem5.Text = "Vi sinh";
			uicomboBoxItem5.Value = 4;
			this.cboLoaiSo.Items.AddRange(new global::Janus.Windows.EditControls.UIComboBoxItem[]
			{
				uicomboBoxItem,
				uicomboBoxItem2,
				uicomboBoxItem3,
				uicomboBoxItem4,
				uicomboBoxItem5
			});
			this.cboLoaiSo.Location = new global::System.Drawing.Point(79, 131);
			this.cboLoaiSo.Name = "cboLoaiSo";
			this.cboLoaiSo.Size = new global::System.Drawing.Size(148, 21);
			this.cboLoaiSo.TabIndex = 3;
			this.cboLoaiSo.Text = "Chọn sổ kết quả";
			this.dtpToDate.CustomFormat = "dd/MM/yyyy";
			this.dtpToDate.Font = new global::System.Drawing.Font("Arial", 10f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.dtpToDate.Format = global::System.Windows.Forms.DateTimePickerFormat.Custom;
			this.dtpToDate.Location = new global::System.Drawing.Point(79, 101);
			this.dtpToDate.Name = "dtpToDate";
			this.dtpToDate.Size = new global::System.Drawing.Size(148, 23);
			this.dtpToDate.TabIndex = 2;
			this.dtpFromDate.CustomFormat = "dd/MM/yyyy";
			this.dtpFromDate.Font = new global::System.Drawing.Font("Arial", 10f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.dtpFromDate.Format = global::System.Windows.Forms.DateTimePickerFormat.Custom;
			this.dtpFromDate.Location = new global::System.Drawing.Point(79, 69);
			this.dtpFromDate.Name = "dtpFromDate";
			this.dtpFromDate.Size = new global::System.Drawing.Size(148, 23);
			this.dtpFromDate.TabIndex = 1;
			this.dtpFromDate.ValueChanged += new global::System.EventHandler(this.dtpFromDate_ValueChanged);
			this.uiGroupBox3.Controls.Add(this.cmdNhapketqua);
			this.uiGroupBox3.Controls.Add(this.label4);
			this.uiGroupBox3.Controls.Add(this.cmdExit);
			this.uiGroupBox3.Controls.Add(this.cmdExportToExcel);
			this.uiGroupBox3.Controls.Add(this.cmdSearch);
			this.uiGroupBox3.Dock = global::System.Windows.Forms.DockStyle.Fill;
			this.uiGroupBox3.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.uiGroupBox3.Image = (global::System.Drawing.Image)componentResourceManager.GetObject("uiGroupBox3.Image");
			this.uiGroupBox3.Location = new global::System.Drawing.Point(0, 0);
			this.uiGroupBox3.Name = "uiGroupBox3";
			this.uiGroupBox3.Size = new global::System.Drawing.Size(233, 316);
			this.uiGroupBox3.TabIndex = 1;
			this.uiGroupBox3.Text = "Chức năng";
			this.cmdNhapketqua.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.cmdNhapketqua.Image = (global::System.Drawing.Image)componentResourceManager.GetObject("cmdNhapketqua.Image");
			this.cmdNhapketqua.ImageAlign = global::System.Drawing.ContentAlignment.MiddleLeft;
			this.cmdNhapketqua.Location = new global::System.Drawing.Point(50, 122);
			this.cmdNhapketqua.Name = "cmdNhapketqua";
			this.cmdNhapketqua.Size = new global::System.Drawing.Size(138, 34);
			this.cmdNhapketqua.TabIndex = 6;
			this.cmdNhapketqua.Text = "Nhập kết quả";
			this.cmdNhapketqua.UseVisualStyleBackColor = true;
			this.cmdNhapketqua.Click += new global::System.EventHandler(this.cmdNhapketqua_Click);
			this.label4.BackColor = global::System.Drawing.Color.FromArgb(192, 255, 255);
			this.label4.Dock = global::System.Windows.Forms.DockStyle.Bottom;
			this.label4.Font = new global::System.Drawing.Font("Arial", 24f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.label4.Location = new global::System.Drawing.Point(3, 236);
			this.label4.Name = "label4";
			this.label4.Size = new global::System.Drawing.Size(227, 77);
			this.label4.TabIndex = 5;
			this.label4.Text = "SỔ KẾT QUẢ";
			this.label4.TextAlign = global::System.Drawing.ContentAlignment.MiddleCenter;
			this.cmdExit.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.cmdExit.Image = (global::System.Drawing.Image)componentResourceManager.GetObject("cmdExit.Image");
			this.cmdExit.ImageAlign = global::System.Drawing.ContentAlignment.MiddleLeft;
			this.cmdExit.Location = new global::System.Drawing.Point(50, 162);
			this.cmdExit.Name = "cmdExit";
			this.cmdExit.Size = new global::System.Drawing.Size(138, 34);
			this.cmdExit.TabIndex = 2;
			this.cmdExit.Text = "Thoát (Esc)";
			this.cmdExit.UseVisualStyleBackColor = true;
			this.cmdExit.Click += new global::System.EventHandler(this.cmdExit_Click);
			this.cmdExportToExcel.Enabled = false;
			this.cmdExportToExcel.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.cmdExportToExcel.Image = (global::System.Drawing.Image)componentResourceManager.GetObject("cmdExportToExcel.Image");
			this.cmdExportToExcel.ImageAlign = global::System.Drawing.ContentAlignment.MiddleLeft;
			this.cmdExportToExcel.Location = new global::System.Drawing.Point(50, 82);
			this.cmdExportToExcel.Name = "cmdExportToExcel";
			this.cmdExportToExcel.Size = new global::System.Drawing.Size(138, 34);
			this.cmdExportToExcel.TabIndex = 1;
			this.cmdExportToExcel.Text = "Xuất Excel (F4)";
			this.cmdExportToExcel.UseVisualStyleBackColor = true;
			this.cmdExportToExcel.Click += new global::System.EventHandler(this.cmdExportToExcel_Click);
			this.cmdSearch.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.cmdSearch.Image = (global::System.Drawing.Image)componentResourceManager.GetObject("cmdSearch.Image");
			this.cmdSearch.ImageAlign = global::System.Drawing.ContentAlignment.MiddleLeft;
			this.cmdSearch.Location = new global::System.Drawing.Point(50, 42);
			this.cmdSearch.Name = "cmdSearch";
			this.cmdSearch.Size = new global::System.Drawing.Size(138, 34);
			this.cmdSearch.TabIndex = 0;
			this.cmdSearch.Text = "Tìm kiếm (F3)";
			this.cmdSearch.UseVisualStyleBackColor = true;
			this.cmdSearch.Click += new global::System.EventHandler(this.cmdSearch_Click);
			this.uiGroupBox1.Controls.Add(this.grdResult);
			this.uiGroupBox1.Dock = global::System.Windows.Forms.DockStyle.Fill;
			this.uiGroupBox1.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.uiGroupBox1.Image = (global::System.Drawing.Image)componentResourceManager.GetObject("uiGroupBox1.Image");
			this.uiGroupBox1.Location = new global::System.Drawing.Point(0, 0);
			this.uiGroupBox1.Name = "uiGroupBox1";
			this.uiGroupBox1.Size = new global::System.Drawing.Size(798, 540);
			this.uiGroupBox1.TabIndex = 0;
			this.uiGroupBox1.Text = "Thông tin kết quả CLS";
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
			this.grdResult.Size = new global::System.Drawing.Size(792, 519);
			this.grdResult.TabIndex = 23;
			this.grdResult.TabStop = false;
			this.grdResult.TotalRow = global::Janus.Windows.GridEX.InheritableBoolean.True;
			this.grdResult.TotalRowFormatStyle.BackColor = global::System.Drawing.Color.FromArgb(255, 255, 192);
			this.grdResult.TotalRowPosition = global::Janus.Windows.GridEX.TotalRowPosition.BottomFixed;
			this.grdResult.VisualStyle = global::Janus.Windows.GridEX.VisualStyle.VS2005;
			this.grdResult.FormattingRow += new global::Janus.Windows.GridEX.RowLoadEventHandler(this.grdResult_FormattingRow);
			base.AutoScaleDimensions = new global::System.Drawing.SizeF(6f, 14f);
			base.AutoScaleMode = global::System.Windows.Forms.AutoScaleMode.Font;
			base.ClientSize = new global::System.Drawing.Size(1035, 540);
			base.Controls.Add(this.panel1);
			this.Font = new global::System.Drawing.Font("Arial", 8.25f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			base.Icon = (global::System.Drawing.Icon)componentResourceManager.GetObject("$this.Icon");
			base.KeyPreview = true;
			base.Name = "frm_baocao_soketquacls";
			this.Text = "BÁO CÁO KẾT QUẢ CLS";
			base.Load += new global::System.EventHandler(this.frm_baocao_soketquacls_Load);
			base.KeyDown += new global::System.Windows.Forms.KeyEventHandler(this.frm_baocao_soketquacls_KeyDown);
			this.panel1.ResumeLayout(false);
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
			((global::System.ComponentModel.ISupportInitialize)this.uiGroupBox3).EndInit();
			this.uiGroupBox3.ResumeLayout(false);
			((global::System.ComponentModel.ISupportInitialize)this.uiGroupBox1).EndInit();
			this.uiGroupBox1.ResumeLayout(false);
			((global::System.ComponentModel.ISupportInitialize)this.grdResult).EndInit();
			base.ResumeLayout(false);
		}

		// Token: 0x0400090F RID: 2319
		private global::System.ComponentModel.IContainer components = null;

		// Token: 0x04000910 RID: 2320
		private global::System.Windows.Forms.Panel panel1;

		// Token: 0x04000911 RID: 2321
		private global::System.Windows.Forms.SplitContainer splitContainer1;

		// Token: 0x04000912 RID: 2322
		private global::System.Windows.Forms.SplitContainer splitContainer2;

		// Token: 0x04000913 RID: 2323
		private global::Janus.Windows.EditControls.UIGroupBox uiGroupBox2;

		// Token: 0x04000914 RID: 2324
		private global::Janus.Windows.EditControls.UIGroupBox uiGroupBox3;

		// Token: 0x04000915 RID: 2325
		private global::Janus.Windows.EditControls.UIGroupBox uiGroupBox1;

		// Token: 0x04000916 RID: 2326
		private global::System.Windows.Forms.Label label3;

		// Token: 0x04000917 RID: 2327
		private global::System.Windows.Forms.Label label2;

		// Token: 0x04000918 RID: 2328
		private global::System.Windows.Forms.Label label1;

		// Token: 0x04000919 RID: 2329
		private global::Janus.Windows.EditControls.UIComboBox cboLoaiSo;

		// Token: 0x0400091A RID: 2330
		private global::System.Windows.Forms.DateTimePicker dtpToDate;

		// Token: 0x0400091B RID: 2331
		private global::System.Windows.Forms.DateTimePicker dtpFromDate;

		// Token: 0x0400091C RID: 2332
		private global::System.Windows.Forms.Button cmdSearch;

		// Token: 0x0400091D RID: 2333
		private global::Janus.Windows.GridEX.GridEX grdResult;

		// Token: 0x0400091E RID: 2334
		private global::Janus.Windows.EditControls.UICheckBox chkTinhTrang;

		// Token: 0x0400091F RID: 2335
		private global::System.Windows.Forms.Button cmdExit;

		// Token: 0x04000920 RID: 2336
		private global::System.Windows.Forms.Button cmdExportToExcel;

		// Token: 0x04000921 RID: 2337
		private global::System.Windows.Forms.Label label4;

		// Token: 0x04000922 RID: 2338
		private global::System.Windows.Forms.Label label5;

		// Token: 0x04000923 RID: 2339
		private global::Janus.Windows.EditControls.UIComboBox cboDoiTuong;

		// Token: 0x04000924 RID: 2340
		private global::System.Windows.Forms.Button cmdNhapketqua;

		// Token: 0x04000925 RID: 2341
		private global::Janus.Windows.CalendarCombo.CalendarCombo dtFromDate;
	}
}
