namespace VNS.HIS.UI.BaoCao.Form_BaoCao
{
	// Token: 0x02000021 RID: 33
	public partial class frm_baocao_tonghopthuoc_hangngay : global::System.Windows.Forms.Form
	{
		// Token: 0x060001DE RID: 478 RVA: 0x0003A568 File Offset: 0x00038768
		protected override void Dispose(bool disposing)
		{
			if (disposing && this.components != null)
			{
				this.components.Dispose();
			}
			base.Dispose(disposing);
		}

		// Token: 0x060001DF RID: 479 RVA: 0x0003A5A0 File Offset: 0x000387A0
		private void InitializeComponent()
		{
			this.components = new global::System.ComponentModel.Container();
			global::System.ComponentModel.ComponentResourceManager componentResourceManager = new global::System.ComponentModel.ComponentResourceManager(typeof(global::VNS.HIS.UI.BaoCao.Form_BaoCao.frm_baocao_tonghopthuoc_hangngay));
			global::Janus.Windows.EditControls.UIComboBoxItem uicomboBoxItem = new global::Janus.Windows.EditControls.UIComboBoxItem();
			global::Janus.Windows.EditControls.UIComboBoxItem uicomboBoxItem2 = new global::Janus.Windows.EditControls.UIComboBoxItem();
			global::Janus.Windows.EditControls.UIComboBoxItem uicomboBoxItem3 = new global::Janus.Windows.EditControls.UIComboBoxItem();
			global::Janus.Windows.GridEX.GridEXLayout gridEXLayout = new global::Janus.Windows.GridEX.GridEXLayout();
			this.panel1 = new global::System.Windows.Forms.Panel();
			this.baocaO_TIEUDE1 = new global::VNS.HIS.UI.FORMs.BAOCAO.BHYT.UserControls.BAOCAO_TIEUDE();
			this.uiGroupBox2 = new global::Janus.Windows.EditControls.UIGroupBox();
			this.label2 = new global::System.Windows.Forms.Label();
			this.cbotinhtrang = new global::Janus.Windows.EditControls.UIComboBox();
			this.cboStock = new global::Janus.Windows.EditControls.UIComboBox();
			this.label8 = new global::System.Windows.Forms.Label();
			this.cboDoiTuong = new global::Janus.Windows.EditControls.UIComboBox();
			this.lblMoneyCharacter = new global::System.Windows.Forms.Label();
			this.label5 = new global::System.Windows.Forms.Label();
			this.grdList = new global::Janus.Windows.GridEX.GridEX();
			this.label1 = new global::System.Windows.Forms.Label();
			this.dtToDate = new global::Janus.Windows.CalendarCombo.CalendarCombo();
			this.dtFromDate = new global::Janus.Windows.CalendarCombo.CalendarCombo();
			this.chkByDate = new global::Janus.Windows.EditControls.UICheckBox();
			this.cmdExportToExcel = new global::Janus.Windows.EditControls.UIButton();
			this.dtNgayInPhieu = new global::Janus.Windows.CalendarCombo.CalendarCombo();
			this.label3 = new global::System.Windows.Forms.Label();
			this.cmdInPhieuXN = new global::Janus.Windows.EditControls.UIButton();
			this.cmdExit = new global::Janus.Windows.EditControls.UIButton();
			this.saveFileDialog1 = new global::System.Windows.Forms.SaveFileDialog();
			this.gridEXExporter1 = new global::Janus.Windows.GridEX.Export.GridEXExporter(this.components);
			this.printDialog1 = new global::System.Windows.Forms.PrintDialog();
			this.panel1.SuspendLayout();
			((global::System.ComponentModel.ISupportInitialize)this.uiGroupBox2).BeginInit();
			this.uiGroupBox2.SuspendLayout();
			((global::System.ComponentModel.ISupportInitialize)this.grdList).BeginInit();
			base.SuspendLayout();
			this.panel1.BackColor = global::System.Drawing.SystemColors.Control;
			this.panel1.Controls.Add(this.baocaO_TIEUDE1);
			this.panel1.Dock = global::System.Windows.Forms.DockStyle.Top;
			this.panel1.Location = new global::System.Drawing.Point(0, 0);
			this.panel1.Name = "panel1";
			this.panel1.Size = new global::System.Drawing.Size(1003, 68);
			this.panel1.TabIndex = 84;
			this.baocaO_TIEUDE1.BackColor = global::System.Drawing.SystemColors.Control;
			this.baocaO_TIEUDE1.Dock = global::System.Windows.Forms.DockStyle.Fill;
			this.baocaO_TIEUDE1.Location = new global::System.Drawing.Point(0, 0);
			this.baocaO_TIEUDE1.MA_BAOCAO = "THUOC_BCDSACH_BNHANLINHTHUOC";
			this.baocaO_TIEUDE1.Name = "baocaO_TIEUDE1";
			this.baocaO_TIEUDE1.Phimtat = "Bạn có thể sử dụng phím tắt";
			this.baocaO_TIEUDE1.PicImg = (global::System.Drawing.Image)componentResourceManager.GetObject("baocaO_TIEUDE1.PicImg");
			this.baocaO_TIEUDE1.ShortcutAlignment = global::System.Drawing.ContentAlignment.MiddleCenter;
			this.baocaO_TIEUDE1.ShortcutFont = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.baocaO_TIEUDE1.showHelp = false;
			this.baocaO_TIEUDE1.Size = new global::System.Drawing.Size(1003, 68);
			this.baocaO_TIEUDE1.TabIndex = 0;
			this.baocaO_TIEUDE1.TIEUDE = "BÁO CÁO CẤP PHÁT THUỐC BỆNH NHÂN";
			this.baocaO_TIEUDE1.TitleFont = new global::System.Drawing.Font("Arial", 12f, global::System.Drawing.FontStyle.Bold, global::System.Drawing.GraphicsUnit.Point, 0);
			this.uiGroupBox2.Controls.Add(this.label2);
			this.uiGroupBox2.Controls.Add(this.cbotinhtrang);
			this.uiGroupBox2.Controls.Add(this.cboStock);
			this.uiGroupBox2.Controls.Add(this.label8);
			this.uiGroupBox2.Controls.Add(this.cboDoiTuong);
			this.uiGroupBox2.Controls.Add(this.lblMoneyCharacter);
			this.uiGroupBox2.Controls.Add(this.label5);
			this.uiGroupBox2.Controls.Add(this.grdList);
			this.uiGroupBox2.Controls.Add(this.label1);
			this.uiGroupBox2.Controls.Add(this.dtToDate);
			this.uiGroupBox2.Controls.Add(this.dtFromDate);
			this.uiGroupBox2.Controls.Add(this.chkByDate);
			this.uiGroupBox2.Dock = global::System.Windows.Forms.DockStyle.Top;
			this.uiGroupBox2.Font = new global::System.Drawing.Font("Arial", 9f);
			this.uiGroupBox2.Image = (global::System.Drawing.Image)componentResourceManager.GetObject("uiGroupBox2.Image");
			this.uiGroupBox2.Location = new global::System.Drawing.Point(0, 68);
			this.uiGroupBox2.Name = "uiGroupBox2";
			this.uiGroupBox2.Size = new global::System.Drawing.Size(1003, 446);
			this.uiGroupBox2.TabIndex = 85;
			this.uiGroupBox2.Text = "Thông tin tìm kiếm";
			this.uiGroupBox2.VisualStyle = global::Janus.Windows.UI.Dock.PanelVisualStyle.Office2003;
			this.label2.AutoSize = true;
			this.label2.Font = new global::System.Drawing.Font("Arial", 9f);
			this.label2.Location = new global::System.Drawing.Point(534, 24);
			this.label2.Name = "label2";
			this.label2.Size = new global::System.Drawing.Size(43, 15);
			this.label2.TabIndex = 35;
			this.label2.Text = "Nội trú";
			this.cbotinhtrang.Font = new global::System.Drawing.Font("Arial", 9f);
			uicomboBoxItem.FormatStyle.Alpha = 0;
			uicomboBoxItem.IsSeparator = false;
			uicomboBoxItem.Text = "Tất cả";
			uicomboBoxItem.Value = -1;
			uicomboBoxItem2.FormatStyle.Alpha = 0;
			uicomboBoxItem2.IsSeparator = false;
			uicomboBoxItem2.Text = "Ngoại trú";
			uicomboBoxItem2.Value = 0;
			uicomboBoxItem3.FormatStyle.Alpha = 0;
			uicomboBoxItem3.IsSeparator = false;
			uicomboBoxItem3.Text = "Nội trú";
			uicomboBoxItem3.Value = 1;
			this.cbotinhtrang.Items.AddRange(new global::Janus.Windows.EditControls.UIComboBoxItem[]
			{
				uicomboBoxItem,
				uicomboBoxItem2,
				uicomboBoxItem3
			});
			this.cbotinhtrang.ItemsFormatStyle.FontBold = global::Janus.Windows.UI.TriState.True;
			this.cbotinhtrang.Location = new global::System.Drawing.Point(583, 21);
			this.cbotinhtrang.Name = "cbotinhtrang";
			this.cbotinhtrang.SelectInDataSource = true;
			this.cbotinhtrang.Size = new global::System.Drawing.Size(221, 21);
			this.cbotinhtrang.TabIndex = 34;
			this.cbotinhtrang.Text = "Tất cả";
			this.cbotinhtrang.VisualStyle = global::Janus.Windows.UI.VisualStyle.Office2003;
			this.cboStock.Font = new global::System.Drawing.Font("Arial", 9f);
			this.cboStock.ItemsFormatStyle.FontBold = global::Janus.Windows.UI.TriState.True;
			this.cboStock.Location = new global::System.Drawing.Point(583, 48);
			this.cboStock.Name = "cboStock";
			this.cboStock.SelectInDataSource = true;
			this.cboStock.Size = new global::System.Drawing.Size(221, 21);
			this.cboStock.TabIndex = 33;
			this.cboStock.Text = "Kho thuốc";
			this.cboStock.VisualStyle = global::Janus.Windows.UI.VisualStyle.Office2003;
			this.label8.AutoSize = true;
			this.label8.Font = new global::System.Drawing.Font("Arial", 9f);
			this.label8.Location = new global::System.Drawing.Point(515, 52);
			this.label8.Name = "label8";
			this.label8.Size = new global::System.Drawing.Size(62, 15);
			this.label8.TabIndex = 32;
			this.label8.Text = "Kho thuốc";
			this.cboDoiTuong.Font = new global::System.Drawing.Font("Arial", 9f);
			this.cboDoiTuong.ItemsFormatStyle.FontBold = global::Janus.Windows.UI.TriState.True;
			this.cboDoiTuong.Location = new global::System.Drawing.Point(265, 48);
			this.cboDoiTuong.Name = "cboDoiTuong";
			this.cboDoiTuong.SelectInDataSource = true;
			this.cboDoiTuong.Size = new global::System.Drawing.Size(244, 21);
			this.cboDoiTuong.TabIndex = 27;
			this.cboDoiTuong.Text = "Đối tượng";
			this.cboDoiTuong.VisualStyle = global::Janus.Windows.UI.VisualStyle.Office2003;
			this.lblMoneyCharacter.Anchor = (global::System.Windows.Forms.AnchorStyles.Bottom | global::System.Windows.Forms.AnchorStyles.Left);
			this.lblMoneyCharacter.AutoSize = true;
			this.lblMoneyCharacter.Font = new global::System.Drawing.Font("Microsoft Sans Serif", 9f, global::System.Drawing.FontStyle.Bold | global::System.Drawing.FontStyle.Italic, global::System.Drawing.GraphicsUnit.Point, 0);
			this.lblMoneyCharacter.ForeColor = global::System.Drawing.Color.FromArgb(0, 0, 64);
			this.lblMoneyCharacter.Location = new global::System.Drawing.Point(85, 424);
			this.lblMoneyCharacter.Name = "lblMoneyCharacter";
			this.lblMoneyCharacter.Size = new global::System.Drawing.Size(15, 15);
			this.lblMoneyCharacter.TabIndex = 24;
			this.lblMoneyCharacter.Text = "0";
			this.label5.Anchor = (global::System.Windows.Forms.AnchorStyles.Bottom | global::System.Windows.Forms.AnchorStyles.Left);
			this.label5.AutoSize = true;
			this.label5.Font = new global::System.Drawing.Font("Arial", 9f);
			this.label5.Location = new global::System.Drawing.Point(9, 424);
			this.label5.Name = "label5";
			this.label5.Size = new global::System.Drawing.Size(66, 15);
			this.label5.TabIndex = 23;
			this.label5.Text = "Bằng chữ :";
			this.grdList.AllowEdit = global::Janus.Windows.GridEX.InheritableBoolean.False;
			this.grdList.Anchor = (global::System.Windows.Forms.AnchorStyles.Top | global::System.Windows.Forms.AnchorStyles.Bottom | global::System.Windows.Forms.AnchorStyles.Left | global::System.Windows.Forms.AnchorStyles.Right);
			gridEXLayout.LayoutString = componentResourceManager.GetString("grdList_DesignTimeLayout.LayoutString");
			this.grdList.DesignTimeLayout = gridEXLayout;
			this.grdList.Font = new global::System.Drawing.Font("Arial", 9f);
			this.grdList.GroupByBoxVisible = false;
			this.grdList.HideSelection = global::Janus.Windows.GridEX.HideSelection.Highlight;
			this.grdList.Location = new global::System.Drawing.Point(3, 88);
			this.grdList.Name = "grdList";
			this.grdList.RowHeaders = global::Janus.Windows.GridEX.InheritableBoolean.True;
			this.grdList.Size = new global::System.Drawing.Size(994, 327);
			this.grdList.TabIndex = 20;
			this.grdList.TotalRow = global::Janus.Windows.GridEX.InheritableBoolean.True;
			this.grdList.TotalRowFormatStyle.Font = new global::System.Drawing.Font("Microsoft Sans Serif", 9.75f, global::System.Drawing.FontStyle.Bold);
			this.grdList.TotalRowFormatStyle.FontBold = global::Janus.Windows.GridEX.TriState.True;
			this.grdList.TotalRowPosition = global::Janus.Windows.GridEX.TotalRowPosition.BottomFixed;
			this.grdList.Visible = false;
			this.grdList.VisualStyle = global::Janus.Windows.GridEX.VisualStyle.Office2007;
			this.label1.AutoSize = true;
			this.label1.Font = new global::System.Drawing.Font("Arial", 9f);
			this.label1.Location = new global::System.Drawing.Point(192, 52);
			this.label1.Name = "label1";
			this.label1.Size = new global::System.Drawing.Size(65, 15);
			this.label1.TabIndex = 16;
			this.label1.Text = "Đối tượng:";
			this.dtToDate.CustomFormat = "dd/MM/yyyy";
			this.dtToDate.DateFormat = global::Janus.Windows.CalendarCombo.DateFormat.Custom;
			this.dtToDate.DropDownCalendar.Name = "";
			this.dtToDate.DropDownCalendar.VisualStyle = global::Janus.Windows.CalendarCombo.VisualStyle.Office2003;
			this.dtToDate.Font = new global::System.Drawing.Font("Arial", 9f);
			this.dtToDate.Location = new global::System.Drawing.Point(392, 21);
			this.dtToDate.Name = "dtToDate";
			this.dtToDate.ShowUpDown = true;
			this.dtToDate.Size = new global::System.Drawing.Size(117, 21);
			this.dtToDate.TabIndex = 15;
			this.dtToDate.VisualStyle = global::Janus.Windows.CalendarCombo.VisualStyle.Office2003;
			this.dtFromDate.CustomFormat = "dd/MM/yyyy";
			this.dtFromDate.DateFormat = global::Janus.Windows.CalendarCombo.DateFormat.Custom;
			this.dtFromDate.DropDownCalendar.Name = "";
			this.dtFromDate.DropDownCalendar.VisualStyle = global::Janus.Windows.CalendarCombo.VisualStyle.Office2003;
			this.dtFromDate.Font = new global::System.Drawing.Font("Arial", 9f);
			this.dtFromDate.Location = new global::System.Drawing.Point(265, 21);
			this.dtFromDate.Name = "dtFromDate";
			this.dtFromDate.ShowUpDown = true;
			this.dtFromDate.Size = new global::System.Drawing.Size(117, 21);
			this.dtFromDate.TabIndex = 14;
			this.dtFromDate.VisualStyle = global::Janus.Windows.CalendarCombo.VisualStyle.Office2003;
			this.chkByDate.Checked = true;
			this.chkByDate.CheckState = global::System.Windows.Forms.CheckState.Checked;
			this.chkByDate.Font = new global::System.Drawing.Font("Arial", 9f);
			this.chkByDate.Location = new global::System.Drawing.Point(175, 22);
			this.chkByDate.Name = "chkByDate";
			this.chkByDate.Size = new global::System.Drawing.Size(79, 23);
			this.chkByDate.TabIndex = 13;
			this.chkByDate.Text = "Ngày chốt:";
			this.cmdExportToExcel.Anchor = (global::System.Windows.Forms.AnchorStyles.Bottom | global::System.Windows.Forms.AnchorStyles.Right);
			this.cmdExportToExcel.Font = new global::System.Drawing.Font("Arial", 9f);
			this.cmdExportToExcel.Image = (global::System.Drawing.Image)componentResourceManager.GetObject("cmdExportToExcel.Image");
			this.cmdExportToExcel.ImageSize = new global::System.Drawing.Size(24, 24);
			this.cmdExportToExcel.Location = new global::System.Drawing.Point(360, 520);
			this.cmdExportToExcel.Name = "cmdExportToExcel";
			this.cmdExportToExcel.Size = new global::System.Drawing.Size(133, 30);
			this.cmdExportToExcel.TabIndex = 118;
			this.cmdExportToExcel.Text = "Xuất Excel";
			this.cmdExportToExcel.VisualStyle = global::Janus.Windows.UI.VisualStyle.Office2003;
			this.dtNgayInPhieu.Anchor = (global::System.Windows.Forms.AnchorStyles.Bottom | global::System.Windows.Forms.AnchorStyles.Left);
			this.dtNgayInPhieu.CustomFormat = "dd/MM/yyyy";
			this.dtNgayInPhieu.DateFormat = global::Janus.Windows.CalendarCombo.DateFormat.Custom;
			this.dtNgayInPhieu.DropDownCalendar.Name = "";
			this.dtNgayInPhieu.DropDownCalendar.VisualStyle = global::Janus.Windows.CalendarCombo.VisualStyle.Office2003;
			this.dtNgayInPhieu.Font = new global::System.Drawing.Font("Arial", 9f);
			this.dtNgayInPhieu.Location = new global::System.Drawing.Point(99, 526);
			this.dtNgayInPhieu.Name = "dtNgayInPhieu";
			this.dtNgayInPhieu.ShowUpDown = true;
			this.dtNgayInPhieu.Size = new global::System.Drawing.Size(200, 21);
			this.dtNgayInPhieu.TabIndex = 116;
			this.dtNgayInPhieu.VisualStyle = global::Janus.Windows.CalendarCombo.VisualStyle.Office2003;
			this.label3.Anchor = (global::System.Windows.Forms.AnchorStyles.Bottom | global::System.Windows.Forms.AnchorStyles.Left);
			this.label3.AutoSize = true;
			this.label3.Font = new global::System.Drawing.Font("Arial", 9f);
			this.label3.Location = new global::System.Drawing.Point(11, 531);
			this.label3.Name = "label3";
			this.label3.Size = new global::System.Drawing.Size(82, 15);
			this.label3.TabIndex = 115;
			this.label3.Text = "Ngày in phiếu";
			this.cmdInPhieuXN.Anchor = (global::System.Windows.Forms.AnchorStyles.Bottom | global::System.Windows.Forms.AnchorStyles.Right);
			this.cmdInPhieuXN.Font = new global::System.Drawing.Font("Arial", 9f);
			this.cmdInPhieuXN.Image = (global::System.Drawing.Image)componentResourceManager.GetObject("cmdInPhieuXN.Image");
			this.cmdInPhieuXN.Location = new global::System.Drawing.Point(638, 520);
			this.cmdInPhieuXN.Name = "cmdInPhieuXN";
			this.cmdInPhieuXN.Size = new global::System.Drawing.Size(133, 30);
			this.cmdInPhieuXN.TabIndex = 114;
			this.cmdInPhieuXN.Text = "In báo cáo";
			this.cmdInPhieuXN.Visible = false;
			this.cmdInPhieuXN.VisualStyle = global::Janus.Windows.UI.VisualStyle.Office2003;
			this.cmdInPhieuXN.Click += new global::System.EventHandler(this.cmdInPhieuXN_Click_1);
			this.cmdExit.Anchor = (global::System.Windows.Forms.AnchorStyles.Bottom | global::System.Windows.Forms.AnchorStyles.Right);
			this.cmdExit.Font = new global::System.Drawing.Font("Arial", 9f);
			this.cmdExit.Image = (global::System.Drawing.Image)componentResourceManager.GetObject("cmdExit.Image");
			this.cmdExit.ImageSize = new global::System.Drawing.Size(24, 24);
			this.cmdExit.Location = new global::System.Drawing.Point(499, 520);
			this.cmdExit.Name = "cmdExit";
			this.cmdExit.Size = new global::System.Drawing.Size(133, 30);
			this.cmdExit.TabIndex = 113;
			this.cmdExit.Text = "Thoát (Esc)";
			this.cmdExit.VisualStyle = global::Janus.Windows.UI.VisualStyle.Office2003;
			this.gridEXExporter1.GridEX = this.grdList;
			this.printDialog1.UseEXDialog = true;
			base.AutoScaleMode = global::System.Windows.Forms.AutoScaleMode.None;
			base.ClientSize = new global::System.Drawing.Size(1003, 562);
			base.Controls.Add(this.cmdExportToExcel);
			base.Controls.Add(this.dtNgayInPhieu);
			base.Controls.Add(this.label3);
			base.Controls.Add(this.cmdInPhieuXN);
			base.Controls.Add(this.cmdExit);
			base.Controls.Add(this.uiGroupBox2);
			base.Controls.Add(this.panel1);
			base.MaximizeBox = false;
			base.MinimizeBox = false;
			base.Name = "frm_baocao_tonghopthuoc_hangngay";
			base.ShowIcon = false;
			base.StartPosition = global::System.Windows.Forms.FormStartPosition.CenterScreen;
			this.Text = "THỐNG KÊ THUỐC ĐÃ PHÁT CHO BỆNH NHÂN";
			base.Load += new global::System.EventHandler(this.frm_baocao_tonghopthuoc_hangngay_Load);
			base.KeyDown += new global::System.Windows.Forms.KeyEventHandler(this.frm_baocao_tonghopthuoc_hangngay_KeyDown);
			this.panel1.ResumeLayout(false);
			((global::System.ComponentModel.ISupportInitialize)this.uiGroupBox2).EndInit();
			this.uiGroupBox2.ResumeLayout(false);
			this.uiGroupBox2.PerformLayout();
			((global::System.ComponentModel.ISupportInitialize)this.grdList).EndInit();
			base.ResumeLayout(false);
			base.PerformLayout();
		}

		// Token: 0x04000340 RID: 832
		private global::System.ComponentModel.IContainer components = null;

		// Token: 0x04000341 RID: 833
		private global::System.Windows.Forms.Panel panel1;

		// Token: 0x04000342 RID: 834
		private global::Janus.Windows.EditControls.UIGroupBox uiGroupBox2;

		// Token: 0x04000343 RID: 835
		private global::Janus.Windows.EditControls.UIComboBox cboStock;

		// Token: 0x04000344 RID: 836
		private global::System.Windows.Forms.Label label8;

		// Token: 0x04000345 RID: 837
		private global::Janus.Windows.EditControls.UIComboBox cboDoiTuong;

		// Token: 0x04000346 RID: 838
		private global::System.Windows.Forms.Label lblMoneyCharacter;

		// Token: 0x04000347 RID: 839
		private global::System.Windows.Forms.Label label5;

		// Token: 0x04000348 RID: 840
		private global::Janus.Windows.GridEX.GridEX grdList;

		// Token: 0x04000349 RID: 841
		private global::System.Windows.Forms.Label label1;

		// Token: 0x0400034A RID: 842
		private global::Janus.Windows.CalendarCombo.CalendarCombo dtToDate;

		// Token: 0x0400034B RID: 843
		private global::Janus.Windows.CalendarCombo.CalendarCombo dtFromDate;

		// Token: 0x0400034C RID: 844
		private global::Janus.Windows.EditControls.UICheckBox chkByDate;

		// Token: 0x0400034D RID: 845
		private global::Janus.Windows.EditControls.UIButton cmdExportToExcel;

		// Token: 0x0400034E RID: 846
		private global::Janus.Windows.CalendarCombo.CalendarCombo dtNgayInPhieu;

		// Token: 0x0400034F RID: 847
		private global::System.Windows.Forms.Label label3;

		// Token: 0x04000350 RID: 848
		private global::Janus.Windows.EditControls.UIButton cmdInPhieuXN;

		// Token: 0x04000351 RID: 849
		private global::Janus.Windows.EditControls.UIButton cmdExit;

		// Token: 0x04000352 RID: 850
		private global::System.Windows.Forms.SaveFileDialog saveFileDialog1;

		// Token: 0x04000353 RID: 851
		private global::Janus.Windows.GridEX.Export.GridEXExporter gridEXExporter1;

		// Token: 0x04000354 RID: 852
		private global::System.Windows.Forms.PrintDialog printDialog1;

		// Token: 0x04000355 RID: 853
		private global::VNS.HIS.UI.FORMs.BAOCAO.BHYT.UserControls.BAOCAO_TIEUDE baocaO_TIEUDE1;

		// Token: 0x04000356 RID: 854
		private global::System.Windows.Forms.Label label2;

		// Token: 0x04000357 RID: 855
		private global::Janus.Windows.EditControls.UIComboBox cbotinhtrang;
	}
}
