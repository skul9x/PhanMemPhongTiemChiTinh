namespace VNS.HIS.UI.THANHTOAN
{
	// Token: 0x02000126 RID: 294
	public partial class frm_DanhSach_Phoi_BHYT : global::System.Windows.Forms.Form
	{
		// Token: 0x06001F55 RID: 8021 RVA: 0x003D4544 File Offset: 0x003D2744
		protected override void Dispose(bool disposing)
		{
			if (disposing && this.components != null)
			{
				this.components.Dispose();
			}
			base.Dispose(disposing);
		}

		// Token: 0x06001F56 RID: 8022 RVA: 0x003D457C File Offset: 0x003D277C
		private void InitializeComponent()
		{
			this.components = new global::System.ComponentModel.Container();
			global::Janus.Windows.GridEX.GridEXLayout gridEXLayout = new global::Janus.Windows.GridEX.GridEXLayout();
			global::System.ComponentModel.ComponentResourceManager componentResourceManager = new global::System.ComponentModel.ComponentResourceManager(typeof(global::VNS.HIS.UI.THANHTOAN.frm_DanhSach_Phoi_BHYT));
			this.uiGroupBox1 = new global::Janus.Windows.EditControls.UIGroupBox();
			this.lblChuaKetThuc = new global::System.Windows.Forms.Label();
			this.lblDaKetThuc = new global::System.Windows.Forms.Label();
			this.cmdXuatExcel = new global::Janus.Windows.EditControls.UIButton();
			this.radNoiTru = new global::Janus.Windows.EditControls.UIRadioButton();
			this.radNgoaiTru = new global::Janus.Windows.EditControls.UIRadioButton();
			this.label1 = new global::System.Windows.Forms.Label();
			this.panel1 = new global::System.Windows.Forms.Panel();
			this.dtToDate = new global::Janus.Windows.CalendarCombo.CalendarCombo();
			this.chkByDate = new global::Janus.Windows.EditControls.UICheckBox();
			this.chkChuaKetThuc = new global::Janus.Windows.EditControls.UICheckBox();
			this.cmdTimKiem = new global::Janus.Windows.EditControls.UIButton();
			this.label2 = new global::System.Windows.Forms.Label();
			this.txtMaLanKham = new global::Janus.Windows.GridEX.EditControls.EditBox();
			this.dtFromDate = new global::Janus.Windows.CalendarCombo.CalendarCombo();
			this.grdList = new global::Janus.Windows.GridEX.GridEX();
			this.saveFileDialog1 = new global::System.Windows.Forms.SaveFileDialog();
			this.gridEXExporter1 = new global::Janus.Windows.GridEX.Export.GridEXExporter(this.components);
			((global::System.ComponentModel.ISupportInitialize)this.uiGroupBox1).BeginInit();
			this.uiGroupBox1.SuspendLayout();
			((global::System.ComponentModel.ISupportInitialize)this.grdList).BeginInit();
			base.SuspendLayout();
			this.uiGroupBox1.Controls.Add(this.lblChuaKetThuc);
			this.uiGroupBox1.Controls.Add(this.lblDaKetThuc);
			this.uiGroupBox1.Controls.Add(this.cmdXuatExcel);
			this.uiGroupBox1.Controls.Add(this.radNoiTru);
			this.uiGroupBox1.Controls.Add(this.radNgoaiTru);
			this.uiGroupBox1.Controls.Add(this.label1);
			this.uiGroupBox1.Controls.Add(this.panel1);
			this.uiGroupBox1.Controls.Add(this.dtToDate);
			this.uiGroupBox1.Controls.Add(this.chkByDate);
			this.uiGroupBox1.Controls.Add(this.chkChuaKetThuc);
			this.uiGroupBox1.Controls.Add(this.cmdTimKiem);
			this.uiGroupBox1.Controls.Add(this.label2);
			this.uiGroupBox1.Controls.Add(this.txtMaLanKham);
			this.uiGroupBox1.Controls.Add(this.dtFromDate);
			this.uiGroupBox1.Dock = global::System.Windows.Forms.DockStyle.Top;
			this.uiGroupBox1.Location = new global::System.Drawing.Point(0, 0);
			this.uiGroupBox1.Name = "uiGroupBox1";
			this.uiGroupBox1.Size = new global::System.Drawing.Size(843, 104);
			this.uiGroupBox1.TabIndex = 0;
			this.uiGroupBox1.Text = "&Thông tin tìm kiếm";
			this.lblChuaKetThuc.AutoSize = true;
			this.lblChuaKetThuc.Font = new global::System.Drawing.Font("Microsoft Sans Serif", 9f, global::System.Drawing.FontStyle.Italic, global::System.Drawing.GraphicsUnit.Point, 0);
			this.lblChuaKetThuc.ForeColor = global::System.Drawing.Color.Navy;
			this.lblChuaKetThuc.Location = new global::System.Drawing.Point(292, 82);
			this.lblChuaKetThuc.Name = "lblChuaKetThuc";
			this.lblChuaKetThuc.Size = new global::System.Drawing.Size(94, 15);
			this.lblChuaKetThuc.TabIndex = 14;
			this.lblChuaKetThuc.Text = "lblChuaKetThuc";
			this.lblChuaKetThuc.Visible = false;
			this.lblDaKetThuc.AutoSize = true;
			this.lblDaKetThuc.Font = new global::System.Drawing.Font("Microsoft Sans Serif", 9f, global::System.Drawing.FontStyle.Italic, global::System.Drawing.GraphicsUnit.Point, 0);
			this.lblDaKetThuc.ForeColor = global::System.Drawing.Color.Navy;
			this.lblDaKetThuc.Location = new global::System.Drawing.Point(12, 82);
			this.lblDaKetThuc.Name = "lblDaKetThuc";
			this.lblDaKetThuc.Size = new global::System.Drawing.Size(81, 15);
			this.lblDaKetThuc.TabIndex = 13;
			this.lblDaKetThuc.Text = "lblDaKetThuc";
			this.lblDaKetThuc.Visible = false;
			this.cmdXuatExcel.Location = new global::System.Drawing.Point(756, 14);
			this.cmdXuatExcel.Name = "cmdXuatExcel";
			this.cmdXuatExcel.Size = new global::System.Drawing.Size(81, 28);
			this.cmdXuatExcel.TabIndex = 12;
			this.cmdXuatExcel.Text = "&Xuất Excel";
			this.cmdXuatExcel.Click += new global::System.EventHandler(this.cmdXuatExcel_Click);
			this.radNoiTru.Location = new global::System.Drawing.Point(425, 48);
			this.radNoiTru.Name = "radNoiTru";
			this.radNoiTru.Size = new global::System.Drawing.Size(72, 23);
			this.radNoiTru.TabIndex = 11;
			this.radNoiTru.Text = "&Nội trú";
			this.radNgoaiTru.Checked = true;
			this.radNgoaiTru.Location = new global::System.Drawing.Point(425, 19);
			this.radNgoaiTru.Name = "radNgoaiTru";
			this.radNgoaiTru.Size = new global::System.Drawing.Size(72, 23);
			this.radNgoaiTru.TabIndex = 10;
			this.radNgoaiTru.TabStop = true;
			this.radNgoaiTru.Text = "&Ngoại trú";
			this.label1.AutoSize = true;
			this.label1.Location = new global::System.Drawing.Point(763, 58);
			this.label1.Name = "label1";
			this.label1.Size = new global::System.Drawing.Size(74, 13);
			this.label1.TabIndex = 9;
			this.label1.Text = "&Chưa kết thúc";
			this.panel1.BackColor = global::System.Drawing.Color.Red;
			this.panel1.Location = new global::System.Drawing.Point(727, 55);
			this.panel1.Name = "panel1";
			this.panel1.Size = new global::System.Drawing.Size(30, 21);
			this.panel1.TabIndex = 8;
			this.dtToDate.CustomFormat = "dd/MM/yyyy";
			this.dtToDate.DateFormat = global::Janus.Windows.CalendarCombo.DateFormat.Custom;
			this.dtToDate.DropDownCalendar.Name = "";
			this.dtToDate.Enabled = false;
			this.dtToDate.Location = new global::System.Drawing.Point(251, 54);
			this.dtToDate.Name = "dtToDate";
			this.dtToDate.ShowUpDown = true;
			this.dtToDate.Size = new global::System.Drawing.Size(159, 20);
			this.dtToDate.TabIndex = 7;
			this.chkByDate.Checked = true;
			this.chkByDate.CheckState = global::System.Windows.Forms.CheckState.Checked;
			this.chkByDate.Location = new global::System.Drawing.Point(15, 53);
			this.chkByDate.Name = "chkByDate";
			this.chkByDate.Size = new global::System.Drawing.Size(60, 23);
			this.chkByDate.TabIndex = 6;
			this.chkByDate.Text = "&Từ ngày";
			this.chkByDate.CheckedChanged += new global::System.EventHandler(this.chkByDate_CheckedChanged);
			this.chkChuaKetThuc.Font = new global::System.Drawing.Font("Microsoft Sans Serif", 10f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.chkChuaKetThuc.Location = new global::System.Drawing.Point(295, 24);
			this.chkChuaKetThuc.Name = "chkChuaKetThuc";
			this.chkChuaKetThuc.Size = new global::System.Drawing.Size(115, 23);
			this.chkChuaKetThuc.TabIndex = 5;
			this.chkChuaKetThuc.Text = "&Chưa kết thúc";
			this.chkChuaKetThuc.CheckedChanged += new global::System.EventHandler(this.chkChuaKetThuc_CheckedChanged);
			this.cmdTimKiem.Font = new global::System.Drawing.Font("Microsoft Sans Serif", 10f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.cmdTimKiem.Location = new global::System.Drawing.Point(527, 19);
			this.cmdTimKiem.Name = "cmdTimKiem";
			this.cmdTimKiem.Size = new global::System.Drawing.Size(131, 55);
			this.cmdTimKiem.TabIndex = 4;
			this.cmdTimKiem.Text = "&Tìm kiếm";
			this.cmdTimKiem.Click += new global::System.EventHandler(this.cmdTimKiem_Click);
			this.label2.AutoSize = true;
			this.label2.Location = new global::System.Drawing.Point(12, 24);
			this.label2.Name = "label2";
			this.label2.Size = new global::System.Drawing.Size(68, 13);
			this.label2.TabIndex = 3;
			this.label2.Text = "&Mã lần khám";
			this.txtMaLanKham.BackColor = global::System.Drawing.Color.FromArgb(0, 192, 192);
			this.txtMaLanKham.Font = new global::System.Drawing.Font("Microsoft Sans Serif", 12f, global::System.Drawing.FontStyle.Bold, global::System.Drawing.GraphicsUnit.Point, 0);
			this.txtMaLanKham.Location = new global::System.Drawing.Point(86, 19);
			this.txtMaLanKham.Name = "txtMaLanKham";
			this.txtMaLanKham.Size = new global::System.Drawing.Size(159, 26);
			this.txtMaLanKham.TabIndex = 2;
			this.txtMaLanKham.TextAlignment = global::Janus.Windows.GridEX.TextAlignment.Center;
			this.txtMaLanKham.TextChanged += new global::System.EventHandler(this.txtMaLanKham_TextChanged);
			this.dtFromDate.CustomFormat = "dd/MM/yyyy";
			this.dtFromDate.DateFormat = global::Janus.Windows.CalendarCombo.DateFormat.Custom;
			this.dtFromDate.DropDownCalendar.Name = "";
			this.dtFromDate.Enabled = false;
			this.dtFromDate.Location = new global::System.Drawing.Point(86, 54);
			this.dtFromDate.Name = "dtFromDate";
			this.dtFromDate.ShowUpDown = true;
			this.dtFromDate.Size = new global::System.Drawing.Size(159, 20);
			this.dtFromDate.TabIndex = 0;
			this.grdList.BuiltInTextsData = "<LocalizableData ID=\"LocalizableStrings\" Collection=\"true\"><FilterRowInfoText>Lọc thông tin tìm kiếm trên lưới</FilterRowInfoText></LocalizableData>";
			gridEXLayout.LayoutString = componentResourceManager.GetString("grdList_DesignTimeLayout.LayoutString");
			this.grdList.DesignTimeLayout = gridEXLayout;
			this.grdList.Dock = global::System.Windows.Forms.DockStyle.Fill;
			this.grdList.GroupByBoxVisible = false;
			this.grdList.HideSelection = global::Janus.Windows.GridEX.HideSelection.Highlight;
			this.grdList.Location = new global::System.Drawing.Point(0, 104);
			this.grdList.Name = "grdList";
			this.grdList.RecordNavigator = true;
			this.grdList.RowHeaders = global::Janus.Windows.GridEX.InheritableBoolean.True;
			this.grdList.Size = new global::System.Drawing.Size(843, 562);
			this.grdList.TabIndex = 1;
			this.gridEXExporter1.GridEX = this.grdList;
			base.AutoScaleDimensions = new global::System.Drawing.SizeF(6f, 13f);
			base.AutoScaleMode = global::System.Windows.Forms.AutoScaleMode.Font;
			base.ClientSize = new global::System.Drawing.Size(843, 666);
			base.Controls.Add(this.grdList);
			base.Controls.Add(this.uiGroupBox1);
			base.KeyPreview = true;
			base.MaximizeBox = false;
			base.MinimizeBox = false;
			base.Name = "frm_DanhSach_Phoi_BHYT";
			base.StartPosition = global::System.Windows.Forms.FormStartPosition.CenterScreen;
			this.Text = "Danh sách thông tin phôi bảo hiểm y tế";
			base.Load += new global::System.EventHandler(this.frm_DanhSach_Phoi_BHYT_Load);
			base.KeyDown += new global::System.Windows.Forms.KeyEventHandler(this.frm_DanhSach_Phoi_BHYT_KeyDown);
			((global::System.ComponentModel.ISupportInitialize)this.uiGroupBox1).EndInit();
			this.uiGroupBox1.ResumeLayout(false);
			this.uiGroupBox1.PerformLayout();
			((global::System.ComponentModel.ISupportInitialize)this.grdList).EndInit();
			base.ResumeLayout(false);
		}

		// Token: 0x040032EF RID: 13039
		private global::System.ComponentModel.IContainer components = null;

		// Token: 0x040032F0 RID: 13040
		private global::Janus.Windows.EditControls.UIGroupBox uiGroupBox1;

		// Token: 0x040032F1 RID: 13041
		private global::Janus.Windows.CalendarCombo.CalendarCombo dtFromDate;

		// Token: 0x040032F2 RID: 13042
		private global::Janus.Windows.GridEX.EditControls.EditBox txtMaLanKham;

		// Token: 0x040032F3 RID: 13043
		private global::System.Windows.Forms.Label label2;

		// Token: 0x040032F4 RID: 13044
		private global::Janus.Windows.EditControls.UICheckBox chkChuaKetThuc;

		// Token: 0x040032F5 RID: 13045
		private global::Janus.Windows.EditControls.UIButton cmdTimKiem;

		// Token: 0x040032F6 RID: 13046
		private global::Janus.Windows.GridEX.GridEX grdList;

		// Token: 0x040032F7 RID: 13047
		private global::Janus.Windows.EditControls.UICheckBox chkByDate;

		// Token: 0x040032F8 RID: 13048
		private global::Janus.Windows.CalendarCombo.CalendarCombo dtToDate;

		// Token: 0x040032F9 RID: 13049
		private global::System.Windows.Forms.Label label1;

		// Token: 0x040032FA RID: 13050
		private global::System.Windows.Forms.Panel panel1;

		// Token: 0x040032FB RID: 13051
		private global::Janus.Windows.EditControls.UIRadioButton radNoiTru;

		// Token: 0x040032FC RID: 13052
		private global::Janus.Windows.EditControls.UIRadioButton radNgoaiTru;

		// Token: 0x040032FD RID: 13053
		private global::Janus.Windows.EditControls.UIButton cmdXuatExcel;

		// Token: 0x040032FE RID: 13054
		private global::System.Windows.Forms.SaveFileDialog saveFileDialog1;

		// Token: 0x040032FF RID: 13055
		private global::Janus.Windows.GridEX.Export.GridEXExporter gridEXExporter1;

		// Token: 0x04003300 RID: 13056
		private global::System.Windows.Forms.Label lblChuaKetThuc;

		// Token: 0x04003301 RID: 13057
		private global::System.Windows.Forms.Label lblDaKetThuc;
	}
}
