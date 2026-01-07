namespace VNS.HIS.UI.Forms.Baocao.ThongKe
{
	// Token: 0x02000042 RID: 66
	public partial class frm_BHYT_baocao_tonghop_chiphitangthem : global::System.Windows.Forms.Form
	{
		// Token: 0x060003F3 RID: 1011 RVA: 0x0007D03C File Offset: 0x0007B23C
		protected override void Dispose(bool disposing)
		{
			if (disposing && this.components != null)
			{
				this.components.Dispose();
			}
			base.Dispose(disposing);
		}

		// Token: 0x060003F4 RID: 1012 RVA: 0x0007D074 File Offset: 0x0007B274
		private void InitializeComponent()
		{
			this.components = new global::System.ComponentModel.Container();
			global::System.ComponentModel.ComponentResourceManager componentResourceManager = new global::System.ComponentModel.ComponentResourceManager(typeof(global::VNS.HIS.UI.Forms.Baocao.ThongKe.frm_BHYT_baocao_tonghop_chiphitangthem));
			global::Janus.Windows.GridEX.GridEXLayout gridEXLayout = new global::Janus.Windows.GridEX.GridEXLayout();
			this.cmdExportToExcel = new global::Janus.Windows.EditControls.UIButton();
			this.dtNgayInPhieu = new global::Janus.Windows.CalendarCombo.CalendarCombo();
			this.label3 = new global::System.Windows.Forms.Label();
			this.cmdExit = new global::Janus.Windows.EditControls.UIButton();
			this.uiGroupBox2 = new global::Janus.Windows.EditControls.UIGroupBox();
			this.cmdInPhieu = new global::Janus.Windows.EditControls.UIButton();
			this.grdResult = new global::Janus.Windows.GridEX.GridEX();
			this.uiGroupBox3 = new global::Janus.Windows.EditControls.UIGroupBox();
			this.baocaO_TIEUDE1 = new global::VNS.HIS.UI.FORMs.BAOCAO.BHYT.UserControls.BAOCAO_TIEUDE();
			this.dtToDate = new global::Janus.Windows.CalendarCombo.CalendarCombo();
			this.dtFromDate = new global::Janus.Windows.CalendarCombo.CalendarCombo();
			this.chkByDate = new global::Janus.Windows.EditControls.UICheckBox();
			this.cboKhoa = new global::Janus.Windows.EditControls.UIComboBox();
			this.label4 = new global::System.Windows.Forms.Label();
			this.uiGroupBox1 = new global::Janus.Windows.EditControls.UIGroupBox();
			this.splitContainer1 = new global::System.Windows.Forms.SplitContainer();
			this.panel1 = new global::System.Windows.Forms.Panel();
			this.toolStripStatusLabel1 = new global::System.Windows.Forms.ToolStripStatusLabel();
			this.statusStrip1 = new global::System.Windows.Forms.StatusStrip();
			this.saveFileDialog1 = new global::System.Windows.Forms.SaveFileDialog();
			this.printDialog1 = new global::System.Windows.Forms.PrintDialog();
			this.gridEXExporter1 = new global::Janus.Windows.GridEX.Export.GridEXExporter(this.components);
			((global::System.ComponentModel.ISupportInitialize)this.uiGroupBox2).BeginInit();
			this.uiGroupBox2.SuspendLayout();
			((global::System.ComponentModel.ISupportInitialize)this.grdResult).BeginInit();
			((global::System.ComponentModel.ISupportInitialize)this.uiGroupBox3).BeginInit();
			this.uiGroupBox3.SuspendLayout();
			((global::System.ComponentModel.ISupportInitialize)this.uiGroupBox1).BeginInit();
			this.uiGroupBox1.SuspendLayout();
			((global::System.ComponentModel.ISupportInitialize)this.splitContainer1).BeginInit();
			this.splitContainer1.Panel1.SuspendLayout();
			this.splitContainer1.Panel2.SuspendLayout();
			this.splitContainer1.SuspendLayout();
			this.panel1.SuspendLayout();
			this.statusStrip1.SuspendLayout();
			base.SuspendLayout();
			this.cmdExportToExcel.Anchor = (global::System.Windows.Forms.AnchorStyles.Bottom | global::System.Windows.Forms.AnchorStyles.Left);
			this.cmdExportToExcel.Font = new global::System.Drawing.Font("Arial", 9f);
			this.cmdExportToExcel.Image = (global::System.Drawing.Image)componentResourceManager.GetObject("cmdExportToExcel.Image");
			this.cmdExportToExcel.ImageSize = new global::System.Drawing.Size(24, 24);
			this.cmdExportToExcel.Location = new global::System.Drawing.Point(462, 22);
			this.cmdExportToExcel.Name = "cmdExportToExcel";
			this.cmdExportToExcel.Size = new global::System.Drawing.Size(133, 30);
			this.cmdExportToExcel.TabIndex = 123;
			this.cmdExportToExcel.Text = "Xuất Excel";
			this.cmdExportToExcel.ToolTipText = "Bạn nhấn nút in phiếu để thực hiện in phiếu xét nghiệm cho bệnh nhân";
			this.cmdExportToExcel.Click += new global::System.EventHandler(this.cmdExportToExcel_Click);
			this.dtNgayInPhieu.Anchor = (global::System.Windows.Forms.AnchorStyles.Bottom | global::System.Windows.Forms.AnchorStyles.Left);
			this.dtNgayInPhieu.CustomFormat = "dd/MM/yyyy";
			this.dtNgayInPhieu.DateFormat = global::Janus.Windows.CalendarCombo.DateFormat.Custom;
			this.dtNgayInPhieu.DropDownCalendar.Name = "";
			this.dtNgayInPhieu.Font = new global::System.Drawing.Font("Arial", 9f);
			this.dtNgayInPhieu.Location = new global::System.Drawing.Point(77, 27);
			this.dtNgayInPhieu.Name = "dtNgayInPhieu";
			this.dtNgayInPhieu.ShowUpDown = true;
			this.dtNgayInPhieu.Size = new global::System.Drawing.Size(141, 21);
			this.dtNgayInPhieu.TabIndex = 125;
			this.dtNgayInPhieu.TabStop = false;
			this.dtNgayInPhieu.Value = new global::System.DateTime(2014, 9, 28, 0, 0, 0, 0);
			this.label3.Anchor = (global::System.Windows.Forms.AnchorStyles.Bottom | global::System.Windows.Forms.AnchorStyles.Left);
			this.label3.AutoSize = true;
			this.label3.Font = new global::System.Drawing.Font("Arial", 9f);
			this.label3.Location = new global::System.Drawing.Point(22, 30);
			this.label3.Name = "label3";
			this.label3.Size = new global::System.Drawing.Size(51, 15);
			this.label3.TabIndex = 126;
			this.label3.Text = "Ngày in:";
			this.cmdExit.Anchor = (global::System.Windows.Forms.AnchorStyles.Bottom | global::System.Windows.Forms.AnchorStyles.Left);
			this.cmdExit.Font = new global::System.Drawing.Font("Arial", 9f);
			this.cmdExit.Image = (global::System.Drawing.Image)componentResourceManager.GetObject("cmdExit.Image");
			this.cmdExit.ImageSize = new global::System.Drawing.Size(24, 24);
			this.cmdExit.Location = new global::System.Drawing.Point(740, 22);
			this.cmdExit.Name = "cmdExit";
			this.cmdExit.Size = new global::System.Drawing.Size(133, 30);
			this.cmdExit.TabIndex = 124;
			this.cmdExit.Text = "Thoát (Esc)";
			this.uiGroupBox2.Controls.Add(this.cmdExportToExcel);
			this.uiGroupBox2.Controls.Add(this.dtNgayInPhieu);
			this.uiGroupBox2.Controls.Add(this.label3);
			this.uiGroupBox2.Controls.Add(this.cmdInPhieu);
			this.uiGroupBox2.Controls.Add(this.cmdExit);
			this.uiGroupBox2.Dock = global::System.Windows.Forms.DockStyle.Bottom;
			this.uiGroupBox2.Location = new global::System.Drawing.Point(0, 269);
			this.uiGroupBox2.Name = "uiGroupBox2";
			this.uiGroupBox2.Size = new global::System.Drawing.Size(912, 65);
			this.uiGroupBox2.TabIndex = 0;
			this.uiGroupBox2.Text = "Chức năng";
			this.cmdInPhieu.Anchor = (global::System.Windows.Forms.AnchorStyles.Bottom | global::System.Windows.Forms.AnchorStyles.Left);
			this.cmdInPhieu.Font = new global::System.Drawing.Font("Arial", 9f);
			this.cmdInPhieu.Image = (global::System.Drawing.Image)componentResourceManager.GetObject("cmdInPhieu.Image");
			this.cmdInPhieu.ImageSize = new global::System.Drawing.Size(24, 24);
			this.cmdInPhieu.Location = new global::System.Drawing.Point(601, 22);
			this.cmdInPhieu.Name = "cmdInPhieu";
			this.cmdInPhieu.Size = new global::System.Drawing.Size(133, 30);
			this.cmdInPhieu.TabIndex = 122;
			this.cmdInPhieu.Text = "In báo cáo";
			this.cmdInPhieu.ToolTipText = "Bạn nhấn nút in phiếu để thực hiện in phiếu xét nghiệm cho bệnh nhân";
			this.cmdInPhieu.Click += new global::System.EventHandler(this.cmdInPhieu_Click);
			this.grdResult.AllowEdit = global::Janus.Windows.GridEX.InheritableBoolean.False;
			gridEXLayout.LayoutString = componentResourceManager.GetString("grdResult_DesignTimeLayout.LayoutString");
			this.grdResult.DesignTimeLayout = gridEXLayout;
			this.grdResult.Dock = global::System.Windows.Forms.DockStyle.Fill;
			this.grdResult.Font = new global::System.Drawing.Font("Arial", 9f);
			this.grdResult.GroupByBoxVisible = false;
			this.grdResult.HideSelection = global::Janus.Windows.GridEX.HideSelection.Highlight;
			this.grdResult.Location = new global::System.Drawing.Point(3, 16);
			this.grdResult.Name = "grdResult";
			this.grdResult.RowHeaders = global::Janus.Windows.GridEX.InheritableBoolean.True;
			this.grdResult.Size = new global::System.Drawing.Size(906, 250);
			this.grdResult.TabIndex = 22;
			this.grdResult.TabStop = false;
			this.grdResult.TotalRow = global::Janus.Windows.GridEX.InheritableBoolean.True;
			this.grdResult.TotalRowPosition = global::Janus.Windows.GridEX.TotalRowPosition.BottomFixed;
			this.grdResult.VisualStyle = global::Janus.Windows.GridEX.VisualStyle.VS2005;
			this.uiGroupBox3.Controls.Add(this.grdResult);
			this.uiGroupBox3.Dock = global::System.Windows.Forms.DockStyle.Fill;
			this.uiGroupBox3.Location = new global::System.Drawing.Point(0, 0);
			this.uiGroupBox3.Name = "uiGroupBox3";
			this.uiGroupBox3.Size = new global::System.Drawing.Size(912, 269);
			this.uiGroupBox3.TabIndex = 1;
			this.uiGroupBox3.Text = "Kết quả tìm kiếm";
			this.baocaO_TIEUDE1.BackColor = global::System.Drawing.SystemColors.Control;
			this.baocaO_TIEUDE1.Dock = global::System.Windows.Forms.DockStyle.Top;
			this.baocaO_TIEUDE1.Location = new global::System.Drawing.Point(0, 0);
			this.baocaO_TIEUDE1.MA_BAOCAO = "baocao_tonghopchiphitangthem_theothongtu37";
			this.baocaO_TIEUDE1.Name = "baocaO_TIEUDE1";
			this.baocaO_TIEUDE1.Phimtat = "Bạn có thể sử dụng phím tắt";
			this.baocaO_TIEUDE1.PicImg = (global::System.Drawing.Image)componentResourceManager.GetObject("baocaO_TIEUDE1.PicImg");
			this.baocaO_TIEUDE1.ShortcutAlignment = global::System.Drawing.ContentAlignment.MiddleCenter;
			this.baocaO_TIEUDE1.ShortcutFont = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.baocaO_TIEUDE1.showHelp = false;
			this.baocaO_TIEUDE1.Size = new global::System.Drawing.Size(912, 47);
			this.baocaO_TIEUDE1.TabIndex = 123;
			this.baocaO_TIEUDE1.TIEUDE = "TỔNG HỢP CHI PHÍ TĂNG THÊM DO ÁP DỤNG GIÁ DỊCH VỤ Y TẾ MỚI THEO TTTL 37";
			this.baocaO_TIEUDE1.TitleFont = new global::System.Drawing.Font("Arial", 12f, global::System.Drawing.FontStyle.Bold, global::System.Drawing.GraphicsUnit.Point, 0);
			this.dtToDate.CustomFormat = "dd/MM/yyyy";
			this.dtToDate.DateFormat = global::Janus.Windows.CalendarCombo.DateFormat.Custom;
			this.dtToDate.DropDownCalendar.Name = "";
			this.dtToDate.DropDownCalendar.Visible = false;
			this.dtToDate.Font = new global::System.Drawing.Font("Arial", 10f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.dtToDate.Location = new global::System.Drawing.Point(392, 54);
			this.dtToDate.Name = "dtToDate";
			this.dtToDate.ShowUpDown = true;
			this.dtToDate.Size = new global::System.Drawing.Size(200, 23);
			this.dtToDate.TabIndex = 51;
			this.dtToDate.Value = new global::System.DateTime(2014, 9, 28, 0, 0, 0, 0);
			this.dtFromDate.CustomFormat = "dd/MM/yyyy";
			this.dtFromDate.DateFormat = global::Janus.Windows.CalendarCombo.DateFormat.Custom;
			this.dtFromDate.DropDownCalendar.Name = "";
			this.dtFromDate.DropDownCalendar.Visible = false;
			this.dtFromDate.Font = new global::System.Drawing.Font("Arial", 10f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.dtFromDate.Location = new global::System.Drawing.Point(184, 54);
			this.dtFromDate.Name = "dtFromDate";
			this.dtFromDate.ShowUpDown = true;
			this.dtFromDate.Size = new global::System.Drawing.Size(200, 23);
			this.dtFromDate.TabIndex = 50;
			this.dtFromDate.Value = new global::System.DateTime(2014, 9, 28, 0, 0, 0, 0);
			this.chkByDate.Checked = true;
			this.chkByDate.CheckState = global::System.Windows.Forms.CheckState.Checked;
			this.chkByDate.Location = new global::System.Drawing.Point(109, 54);
			this.chkByDate.Name = "chkByDate";
			this.chkByDate.Size = new global::System.Drawing.Size(69, 23);
			this.chkByDate.TabIndex = 49;
			this.chkByDate.Text = "Từ ngày";
			this.cboKhoa.Font = new global::System.Drawing.Font("Arial", 10f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.cboKhoa.ItemsFormatStyle.FontBold = global::Janus.Windows.UI.TriState.True;
			this.cboKhoa.Location = new global::System.Drawing.Point(184, 20);
			this.cboKhoa.Name = "cboKhoa";
			this.cboKhoa.SelectInDataSource = true;
			this.cboKhoa.Size = new global::System.Drawing.Size(408, 23);
			this.cboKhoa.TabIndex = 45;
			this.cboKhoa.Text = "Khoa thực hiện";
			this.label4.Location = new global::System.Drawing.Point(74, 23);
			this.label4.Name = "label4";
			this.label4.Size = new global::System.Drawing.Size(104, 15);
			this.label4.TabIndex = 48;
			this.label4.Text = "Khoa KCB";
			this.label4.TextAlign = global::System.Drawing.ContentAlignment.MiddleRight;
			this.uiGroupBox1.Controls.Add(this.dtToDate);
			this.uiGroupBox1.Controls.Add(this.dtFromDate);
			this.uiGroupBox1.Controls.Add(this.chkByDate);
			this.uiGroupBox1.Controls.Add(this.cboKhoa);
			this.uiGroupBox1.Controls.Add(this.label4);
			this.uiGroupBox1.Dock = global::System.Windows.Forms.DockStyle.Fill;
			this.uiGroupBox1.Location = new global::System.Drawing.Point(0, 47);
			this.uiGroupBox1.Name = "uiGroupBox1";
			this.uiGroupBox1.Size = new global::System.Drawing.Size(912, 131);
			this.uiGroupBox1.TabIndex = 124;
			this.uiGroupBox1.Text = "Điều kiện tìm kiếm";
			this.splitContainer1.Dock = global::System.Windows.Forms.DockStyle.Fill;
			this.splitContainer1.FixedPanel = global::System.Windows.Forms.FixedPanel.Panel1;
			this.splitContainer1.IsSplitterFixed = true;
			this.splitContainer1.Location = new global::System.Drawing.Point(0, 0);
			this.splitContainer1.Name = "splitContainer1";
			this.splitContainer1.Orientation = global::System.Windows.Forms.Orientation.Horizontal;
			this.splitContainer1.Panel1.Controls.Add(this.uiGroupBox1);
			this.splitContainer1.Panel1.Controls.Add(this.baocaO_TIEUDE1);
			this.splitContainer1.Panel2.Controls.Add(this.uiGroupBox3);
			this.splitContainer1.Panel2.Controls.Add(this.uiGroupBox2);
			this.splitContainer1.Size = new global::System.Drawing.Size(912, 516);
			this.splitContainer1.SplitterDistance = 178;
			this.splitContainer1.TabIndex = 0;
			this.panel1.Controls.Add(this.splitContainer1);
			this.panel1.Dock = global::System.Windows.Forms.DockStyle.Fill;
			this.panel1.Location = new global::System.Drawing.Point(0, 0);
			this.panel1.Name = "panel1";
			this.panel1.Size = new global::System.Drawing.Size(912, 516);
			this.panel1.TabIndex = 3;
			this.toolStripStatusLabel1.Name = "toolStripStatusLabel1";
			this.toolStripStatusLabel1.Size = new global::System.Drawing.Size(118, 17);
			this.toolStripStatusLabel1.Text = "toolStripStatusLabel1";
			this.statusStrip1.Items.AddRange(new global::System.Windows.Forms.ToolStripItem[]
			{
				this.toolStripStatusLabel1
			});
			this.statusStrip1.Location = new global::System.Drawing.Point(0, 516);
			this.statusStrip1.Name = "statusStrip1";
			this.statusStrip1.Size = new global::System.Drawing.Size(912, 22);
			this.statusStrip1.TabIndex = 2;
			this.statusStrip1.Text = "statusStrip1";
			this.printDialog1.UseEXDialog = true;
			base.AutoScaleDimensions = new global::System.Drawing.SizeF(6f, 13f);
			base.AutoScaleMode = global::System.Windows.Forms.AutoScaleMode.Font;
			base.ClientSize = new global::System.Drawing.Size(912, 538);
			base.Controls.Add(this.panel1);
			base.Controls.Add(this.statusStrip1);
			base.Name = "frm_BHYT_baocao_tonghop_chiphitangthem";
			this.Text = "DANH SÁCH BỆNH NHÂN THỰC HIỆN SIÊU ÂM";
			base.Load += new global::System.EventHandler(this.frm_thongke_danhsachbenhnhanh_sieuam_Load);
			((global::System.ComponentModel.ISupportInitialize)this.uiGroupBox2).EndInit();
			this.uiGroupBox2.ResumeLayout(false);
			this.uiGroupBox2.PerformLayout();
			((global::System.ComponentModel.ISupportInitialize)this.grdResult).EndInit();
			((global::System.ComponentModel.ISupportInitialize)this.uiGroupBox3).EndInit();
			this.uiGroupBox3.ResumeLayout(false);
			((global::System.ComponentModel.ISupportInitialize)this.uiGroupBox1).EndInit();
			this.uiGroupBox1.ResumeLayout(false);
			this.uiGroupBox1.PerformLayout();
			this.splitContainer1.Panel1.ResumeLayout(false);
			this.splitContainer1.Panel2.ResumeLayout(false);
			((global::System.ComponentModel.ISupportInitialize)this.splitContainer1).EndInit();
			this.splitContainer1.ResumeLayout(false);
			this.panel1.ResumeLayout(false);
			this.statusStrip1.ResumeLayout(false);
			this.statusStrip1.PerformLayout();
			base.ResumeLayout(false);
			base.PerformLayout();
		}

		// Token: 0x040006E2 RID: 1762
		private global::System.ComponentModel.IContainer components = null;

		// Token: 0x040006E3 RID: 1763
		private global::Janus.Windows.EditControls.UIButton cmdExportToExcel;

		// Token: 0x040006E4 RID: 1764
		private global::Janus.Windows.CalendarCombo.CalendarCombo dtNgayInPhieu;

		// Token: 0x040006E5 RID: 1765
		private global::System.Windows.Forms.Label label3;

		// Token: 0x040006E6 RID: 1766
		private global::Janus.Windows.EditControls.UIButton cmdExit;

		// Token: 0x040006E7 RID: 1767
		private global::Janus.Windows.EditControls.UIGroupBox uiGroupBox2;

		// Token: 0x040006E8 RID: 1768
		private global::Janus.Windows.EditControls.UIButton cmdInPhieu;

		// Token: 0x040006E9 RID: 1769
		private global::Janus.Windows.GridEX.GridEX grdResult;

		// Token: 0x040006EA RID: 1770
		private global::Janus.Windows.EditControls.UIGroupBox uiGroupBox3;

		// Token: 0x040006EB RID: 1771
		private global::VNS.HIS.UI.FORMs.BAOCAO.BHYT.UserControls.BAOCAO_TIEUDE baocaO_TIEUDE1;

		// Token: 0x040006EC RID: 1772
		private global::Janus.Windows.CalendarCombo.CalendarCombo dtToDate;

		// Token: 0x040006ED RID: 1773
		private global::Janus.Windows.CalendarCombo.CalendarCombo dtFromDate;

		// Token: 0x040006EE RID: 1774
		private global::Janus.Windows.EditControls.UICheckBox chkByDate;

		// Token: 0x040006EF RID: 1775
		private global::Janus.Windows.EditControls.UIComboBox cboKhoa;

		// Token: 0x040006F0 RID: 1776
		private global::System.Windows.Forms.Label label4;

		// Token: 0x040006F1 RID: 1777
		private global::Janus.Windows.EditControls.UIGroupBox uiGroupBox1;

		// Token: 0x040006F2 RID: 1778
		private global::System.Windows.Forms.SplitContainer splitContainer1;

		// Token: 0x040006F3 RID: 1779
		private global::System.Windows.Forms.Panel panel1;

		// Token: 0x040006F4 RID: 1780
		private global::System.Windows.Forms.ToolStripStatusLabel toolStripStatusLabel1;

		// Token: 0x040006F5 RID: 1781
		private global::System.Windows.Forms.StatusStrip statusStrip1;

		// Token: 0x040006F6 RID: 1782
		private global::System.Windows.Forms.SaveFileDialog saveFileDialog1;

		// Token: 0x040006F7 RID: 1783
		private global::System.Windows.Forms.PrintDialog printDialog1;

		// Token: 0x040006F8 RID: 1784
		private global::Janus.Windows.GridEX.Export.GridEXExporter gridEXExporter1;
	}
}
