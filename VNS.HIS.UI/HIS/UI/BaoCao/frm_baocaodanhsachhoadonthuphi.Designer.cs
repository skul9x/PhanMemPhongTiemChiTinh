namespace VNS.HIS.UI.Baocao
{
	// Token: 0x0200001B RID: 27
	public partial class frm_baocaodanhsachhoadonthuphi : global::System.Windows.Forms.Form
	{
		// Token: 0x06000189 RID: 393 RVA: 0x0002CEC4 File Offset: 0x0002B0C4
		protected override void Dispose(bool disposing)
		{
			if (disposing && this.components != null)
			{
				this.components.Dispose();
			}
			base.Dispose(disposing);
		}

		// Token: 0x0600018A RID: 394 RVA: 0x0002CEFC File Offset: 0x0002B0FC
		private void InitializeComponent()
		{
			this.components = new global::System.ComponentModel.Container();
			global::System.ComponentModel.ComponentResourceManager componentResourceManager = new global::System.ComponentModel.ComponentResourceManager(typeof(global::VNS.HIS.UI.Baocao.frm_baocaodanhsachhoadonthuphi));
			global::Janus.Windows.EditControls.UIComboBoxItem uicomboBoxItem = new global::Janus.Windows.EditControls.UIComboBoxItem();
			global::Janus.Windows.EditControls.UIComboBoxItem uicomboBoxItem2 = new global::Janus.Windows.EditControls.UIComboBoxItem();
			global::Janus.Windows.EditControls.UIComboBoxItem uicomboBoxItem3 = new global::Janus.Windows.EditControls.UIComboBoxItem();
			global::Janus.Windows.EditControls.UIComboBoxItem uicomboBoxItem4 = new global::Janus.Windows.EditControls.UIComboBoxItem();
			global::Janus.Windows.EditControls.UIComboBoxItem uicomboBoxItem5 = new global::Janus.Windows.EditControls.UIComboBoxItem();
			global::Janus.Windows.EditControls.UIComboBoxItem uicomboBoxItem6 = new global::Janus.Windows.EditControls.UIComboBoxItem();
			global::Janus.Windows.GridEX.GridEXLayout gridEXLayout = new global::Janus.Windows.GridEX.GridEXLayout();
			this.gridEXExporter1 = new global::Janus.Windows.GridEX.Export.GridEXExporter(this.components);
			this.printDialog1 = new global::System.Windows.Forms.PrintDialog();
			this.saveFileDialog1 = new global::System.Windows.Forms.SaveFileDialog();
			this.cmdExportToExcel = new global::Janus.Windows.EditControls.UIButton();
			this.dtNgayInPhieu = new global::Janus.Windows.CalendarCombo.CalendarCombo();
			this.label3 = new global::System.Windows.Forms.Label();
			this.cmdPrint = new global::Janus.Windows.EditControls.UIButton();
			this.cmdExit = new global::Janus.Windows.EditControls.UIButton();
			this.uiGroupBox2 = new global::Janus.Windows.EditControls.UIGroupBox();
			this.cboHoadon = new global::Janus.Windows.EditControls.UIComboBox();
			this.label4 = new global::System.Windows.Forms.Label();
			this.chkLoaitimkiem = new global::Janus.Windows.EditControls.UICheckBox();
			this.cboNTNT = new global::Janus.Windows.EditControls.UIComboBox();
			this.label1 = new global::System.Windows.Forms.Label();
			this.label2 = new global::System.Windows.Forms.Label();
			this.panel1 = new global::System.Windows.Forms.Panel();
			this.grdList = new global::Janus.Windows.GridEX.GridEX();
			this.cboDoituongKCB = new global::Janus.Windows.EditControls.UIComboBox();
			this.label10 = new global::System.Windows.Forms.Label();
			this.cbokhoa = new global::Janus.Windows.EditControls.UIComboBox();
			this.label11 = new global::System.Windows.Forms.Label();
			this.cbonhanvien = new global::Janus.Windows.EditControls.UIComboBox();
			this.label8 = new global::System.Windows.Forms.Label();
			this.dtToDate = new global::Janus.Windows.CalendarCombo.CalendarCombo();
			this.dtFromDate = new global::Janus.Windows.CalendarCombo.CalendarCombo();
			this.chkByDate = new global::Janus.Windows.EditControls.UICheckBox();
			this.toolTip1 = new global::System.Windows.Forms.ToolTip(this.components);
			this.cboQuyen = new global::Janus.Windows.EditControls.UIComboBox();
			this.label5 = new global::System.Windows.Forms.Label();
			this.label6 = new global::System.Windows.Forms.Label();
			this.txtfromSerie = new global::MaskedTextBox.MaskedTextBox();
			this.txtToserie = new global::MaskedTextBox.MaskedTextBox();
			this.lblMsg = new global::System.Windows.Forms.Label();
			this.baocaO_TIEUDE1 = new global::VNS.HIS.UI.FORMs.BAOCAO.BHYT.UserControls.BAOCAO_TIEUDE();
			this.pnlQuyen = new global::System.Windows.Forms.Panel();
			this.chkMaQuyen = new global::Janus.Windows.EditControls.UICheckBox();
			((global::System.ComponentModel.ISupportInitialize)this.uiGroupBox2).BeginInit();
			this.uiGroupBox2.SuspendLayout();
			this.panel1.SuspendLayout();
			((global::System.ComponentModel.ISupportInitialize)this.grdList).BeginInit();
			this.pnlQuyen.SuspendLayout();
			base.SuspendLayout();
			this.printDialog1.UseEXDialog = true;
			this.cmdExportToExcel.Anchor = (global::System.Windows.Forms.AnchorStyles.Bottom | global::System.Windows.Forms.AnchorStyles.Left);
			this.cmdExportToExcel.Font = new global::System.Drawing.Font("Arial", 9f);
			this.cmdExportToExcel.Image = (global::System.Drawing.Image)componentResourceManager.GetObject("cmdExportToExcel.Image");
			this.cmdExportToExcel.ImageSize = new global::System.Drawing.Size(24, 24);
			this.cmdExportToExcel.Location = new global::System.Drawing.Point(395, 532);
			this.cmdExportToExcel.Name = "cmdExportToExcel";
			this.cmdExportToExcel.Size = new global::System.Drawing.Size(119, 30);
			this.cmdExportToExcel.TabIndex = 13;
			this.cmdExportToExcel.Text = "Xuất Excel";
			this.cmdExportToExcel.ToolTipText = "Bạn nhấn nút in phiếu để thực hiện in phiếu xét nghiệm cho bệnh nhân";
			this.dtNgayInPhieu.Anchor = (global::System.Windows.Forms.AnchorStyles.Bottom | global::System.Windows.Forms.AnchorStyles.Left);
			this.dtNgayInPhieu.CustomFormat = "dd/MM/yyyy";
			this.dtNgayInPhieu.DateFormat = global::Janus.Windows.CalendarCombo.DateFormat.Custom;
			this.dtNgayInPhieu.DropDownCalendar.Name = "";
			this.dtNgayInPhieu.Font = new global::System.Drawing.Font("Arial", 9f);
			this.dtNgayInPhieu.Location = new global::System.Drawing.Point(82, 539);
			this.dtNgayInPhieu.Name = "dtNgayInPhieu";
			this.dtNgayInPhieu.ShowUpDown = true;
			this.dtNgayInPhieu.Size = new global::System.Drawing.Size(200, 21);
			this.dtNgayInPhieu.TabIndex = 15;
			this.dtNgayInPhieu.Value = new global::System.DateTime(2014, 9, 27, 0, 0, 0, 0);
			this.label3.Anchor = (global::System.Windows.Forms.AnchorStyles.Bottom | global::System.Windows.Forms.AnchorStyles.Left);
			this.label3.AutoSize = true;
			this.label3.Font = new global::System.Drawing.Font("Arial", 9f);
			this.label3.Location = new global::System.Drawing.Point(4, 543);
			this.label3.Name = "label3";
			this.label3.Size = new global::System.Drawing.Size(48, 15);
			this.label3.TabIndex = 88;
			this.label3.Text = "Ngày in";
			this.cmdPrint.Anchor = (global::System.Windows.Forms.AnchorStyles.Bottom | global::System.Windows.Forms.AnchorStyles.Left);
			this.cmdPrint.Font = new global::System.Drawing.Font("Arial", 9f);
			this.cmdPrint.Image = (global::System.Drawing.Image)componentResourceManager.GetObject("cmdPrint.Image");
			this.cmdPrint.ImageSize = new global::System.Drawing.Size(24, 24);
			this.cmdPrint.Location = new global::System.Drawing.Point(520, 532);
			this.cmdPrint.Name = "cmdPrint";
			this.cmdPrint.Size = new global::System.Drawing.Size(119, 30);
			this.cmdPrint.TabIndex = 12;
			this.cmdPrint.Text = "In báo cáo";
			this.cmdPrint.ToolTipText = "Bạn nhấn nút in phiếu để thực hiện in phiếu xét nghiệm cho bệnh nhân";
			this.cmdExit.Anchor = (global::System.Windows.Forms.AnchorStyles.Bottom | global::System.Windows.Forms.AnchorStyles.Left);
			this.cmdExit.Font = new global::System.Drawing.Font("Arial", 9f);
			this.cmdExit.Image = (global::System.Drawing.Image)componentResourceManager.GetObject("cmdExit.Image");
			this.cmdExit.ImageSize = new global::System.Drawing.Size(24, 24);
			this.cmdExit.Location = new global::System.Drawing.Point(645, 532);
			this.cmdExit.Name = "cmdExit";
			this.cmdExit.Size = new global::System.Drawing.Size(119, 30);
			this.cmdExit.TabIndex = 14;
			this.cmdExit.Text = "&Thoát(Esc)";
			this.uiGroupBox2.Anchor = (global::System.Windows.Forms.AnchorStyles.Top | global::System.Windows.Forms.AnchorStyles.Bottom | global::System.Windows.Forms.AnchorStyles.Left | global::System.Windows.Forms.AnchorStyles.Right);
			this.uiGroupBox2.Controls.Add(this.chkMaQuyen);
			this.uiGroupBox2.Controls.Add(this.pnlQuyen);
			this.uiGroupBox2.Controls.Add(this.lblMsg);
			this.uiGroupBox2.Controls.Add(this.cboHoadon);
			this.uiGroupBox2.Controls.Add(this.label4);
			this.uiGroupBox2.Controls.Add(this.chkLoaitimkiem);
			this.uiGroupBox2.Controls.Add(this.cboNTNT);
			this.uiGroupBox2.Controls.Add(this.label1);
			this.uiGroupBox2.Controls.Add(this.label2);
			this.uiGroupBox2.Controls.Add(this.panel1);
			this.uiGroupBox2.Controls.Add(this.cboDoituongKCB);
			this.uiGroupBox2.Controls.Add(this.label10);
			this.uiGroupBox2.Controls.Add(this.cbokhoa);
			this.uiGroupBox2.Controls.Add(this.label11);
			this.uiGroupBox2.Controls.Add(this.cbonhanvien);
			this.uiGroupBox2.Controls.Add(this.label8);
			this.uiGroupBox2.Controls.Add(this.dtToDate);
			this.uiGroupBox2.Controls.Add(this.dtFromDate);
			this.uiGroupBox2.Controls.Add(this.chkByDate);
			this.uiGroupBox2.Font = new global::System.Drawing.Font("Arial", 9f);
			this.uiGroupBox2.Location = new global::System.Drawing.Point(0, 59);
			this.uiGroupBox2.Name = "uiGroupBox2";
			this.uiGroupBox2.Size = new global::System.Drawing.Size(776, 466);
			this.uiGroupBox2.TabIndex = 115;
			this.uiGroupBox2.Text = "Thông tin tìm kiếm";
			this.cboHoadon.ComboStyle = global::Janus.Windows.EditControls.ComboStyle.DropDownList;
			uicomboBoxItem.FormatStyle.Alpha = 0;
			uicomboBoxItem.IsSeparator = false;
			uicomboBoxItem.Text = "Tất cả";
			uicomboBoxItem.Value = -1;
			uicomboBoxItem2.FormatStyle.Alpha = 0;
			uicomboBoxItem2.IsSeparator = false;
			uicomboBoxItem2.Text = "Không lấy hóa đơn";
			uicomboBoxItem2.Value = 0;
			uicomboBoxItem3.FormatStyle.Alpha = 0;
			uicomboBoxItem3.IsSeparator = false;
			uicomboBoxItem3.Text = "Có lấy hóa đơn";
			uicomboBoxItem3.Value = 1;
			this.cboHoadon.Items.AddRange(new global::Janus.Windows.EditControls.UIComboBoxItem[]
			{
				uicomboBoxItem,
				uicomboBoxItem2,
				uicomboBoxItem3
			});
			this.cboHoadon.Location = new global::System.Drawing.Point(535, 75);
			this.cboHoadon.Name = "cboHoadon";
			this.cboHoadon.Size = new global::System.Drawing.Size(229, 21);
			this.cboHoadon.TabIndex = 4;
			this.label4.Location = new global::System.Drawing.Point(423, 79);
			this.label4.Name = "label4";
			this.label4.Size = new global::System.Drawing.Size(106, 16);
			this.label4.TabIndex = 272;
			this.label4.Text = "Trạng thái HĐ:";
			this.label4.TextAlign = global::System.Drawing.ContentAlignment.MiddleRight;
			this.chkLoaitimkiem.Checked = true;
			this.chkLoaitimkiem.CheckState = global::System.Windows.Forms.CheckState.Checked;
			this.chkLoaitimkiem.Location = new global::System.Drawing.Point(535, 130);
			this.chkLoaitimkiem.Name = "chkLoaitimkiem";
			this.chkLoaitimkiem.Size = new global::System.Drawing.Size(189, 23);
			this.chkLoaitimkiem.TabIndex = 11;
			this.chkLoaitimkiem.Text = "Tìm theo ngày thanh toán?";
			this.toolTip1.SetToolTip(this.chkLoaitimkiem, "Bỏ check sẽ tìm theo ngày chốt viện phí");
			this.cboNTNT.ComboStyle = global::Janus.Windows.EditControls.ComboStyle.DropDownList;
			uicomboBoxItem4.FormatStyle.Alpha = 0;
			uicomboBoxItem4.IsSeparator = false;
			uicomboBoxItem4.Text = "Tất cả";
			uicomboBoxItem4.Value = -1;
			uicomboBoxItem5.FormatStyle.Alpha = 0;
			uicomboBoxItem5.IsSeparator = false;
			uicomboBoxItem5.Text = "Ngoại trú";
			uicomboBoxItem5.Value = 0;
			uicomboBoxItem6.FormatStyle.Alpha = 0;
			uicomboBoxItem6.IsSeparator = false;
			uicomboBoxItem6.Text = "Nội trú";
			uicomboBoxItem6.Value = 1;
			this.cboNTNT.Items.AddRange(new global::Janus.Windows.EditControls.UIComboBoxItem[]
			{
				uicomboBoxItem4,
				uicomboBoxItem5,
				uicomboBoxItem6
			});
			this.cboNTNT.Location = new global::System.Drawing.Point(138, 48);
			this.cboNTNT.Name = "cboNTNT";
			this.cboNTNT.Size = new global::System.Drawing.Size(279, 21);
			this.cboNTNT.TabIndex = 1;
			this.label1.Location = new global::System.Drawing.Point(11, 50);
			this.label1.Name = "label1";
			this.label1.Size = new global::System.Drawing.Size(121, 16);
			this.label1.TabIndex = 269;
			this.label1.Text = "Loại điều trị";
			this.label1.TextAlign = global::System.Drawing.ContentAlignment.MiddleRight;
			this.label2.AutoSize = true;
			this.label2.Location = new global::System.Drawing.Point(270, 132);
			this.label2.Name = "label2";
			this.label2.Size = new global::System.Drawing.Size(28, 15);
			this.label2.TabIndex = 58;
			this.label2.Text = "đến";
			this.panel1.Anchor = (global::System.Windows.Forms.AnchorStyles.Top | global::System.Windows.Forms.AnchorStyles.Bottom | global::System.Windows.Forms.AnchorStyles.Left);
			this.panel1.Controls.Add(this.grdList);
			this.panel1.Location = new global::System.Drawing.Point(6, 181);
			this.panel1.Name = "panel1";
			this.panel1.Size = new global::System.Drawing.Size(758, 279);
			this.panel1.TabIndex = 56;
			this.grdList.AllowEdit = global::Janus.Windows.GridEX.InheritableBoolean.False;
			gridEXLayout.LayoutString = componentResourceManager.GetString("grdList_DesignTimeLayout.LayoutString");
			this.grdList.DesignTimeLayout = gridEXLayout;
			this.grdList.Dock = global::System.Windows.Forms.DockStyle.Fill;
			this.grdList.Font = new global::System.Drawing.Font("Arial", 9f);
			this.grdList.GroupByBoxVisible = false;
			this.grdList.GroupRowFormatStyle.FontBold = global::Janus.Windows.GridEX.TriState.True;
			this.grdList.GroupTotalRowFormatStyle.FontItalic = global::Janus.Windows.GridEX.TriState.True;
			this.grdList.GroupTotalRowFormatStyle.TextAlignment = global::Janus.Windows.GridEX.TextAlignment.Far;
			this.grdList.GroupTotals = global::Janus.Windows.GridEX.GroupTotals.Always;
			this.grdList.HideSelection = global::Janus.Windows.GridEX.HideSelection.Highlight;
			this.grdList.Location = new global::System.Drawing.Point(0, 0);
			this.grdList.Name = "grdList";
			this.grdList.RowHeaders = global::Janus.Windows.GridEX.InheritableBoolean.True;
			this.grdList.Size = new global::System.Drawing.Size(758, 279);
			this.grdList.TabIndex = 16;
			this.grdList.TabStop = false;
			this.grdList.TotalRow = global::Janus.Windows.GridEX.InheritableBoolean.True;
			this.grdList.TotalRowFormatStyle.FontBold = global::Janus.Windows.GridEX.TriState.True;
			this.grdList.TotalRowPosition = global::Janus.Windows.GridEX.TotalRowPosition.BottomFixed;
			this.grdList.VisualStyle = global::Janus.Windows.GridEX.VisualStyle.VS2005;
			this.grdList.FormattingRow += new global::Janus.Windows.GridEX.RowLoadEventHandler(this.grdList_FormattingRow);
			this.cboDoituongKCB.Font = new global::System.Drawing.Font("Microsoft Sans Serif", 9f, global::System.Drawing.FontStyle.Bold, global::System.Drawing.GraphicsUnit.Point, 0);
			this.cboDoituongKCB.ItemsFormatStyle.FontBold = global::Janus.Windows.UI.TriState.True;
			this.cboDoituongKCB.Location = new global::System.Drawing.Point(535, 48);
			this.cboDoituongKCB.Name = "cboDoituongKCB";
			this.cboDoituongKCB.SelectInDataSource = true;
			this.cboDoituongKCB.Size = new global::System.Drawing.Size(229, 21);
			this.cboDoituongKCB.TabIndex = 2;
			this.cboDoituongKCB.Text = "Chọn loại đối tượng KCB";
			this.label10.Location = new global::System.Drawing.Point(423, 54);
			this.label10.Name = "label10";
			this.label10.Size = new global::System.Drawing.Size(106, 15);
			this.label10.TabIndex = 54;
			this.label10.Text = "Đối tượng KCB:";
			this.label10.TextAlign = global::System.Drawing.ContentAlignment.MiddleRight;
			this.cbokhoa.Font = new global::System.Drawing.Font("Microsoft Sans Serif", 9f, global::System.Drawing.FontStyle.Bold, global::System.Drawing.GraphicsUnit.Point, 0);
			this.cbokhoa.ItemsFormatStyle.FontBold = global::Janus.Windows.UI.TriState.True;
			this.cbokhoa.Location = new global::System.Drawing.Point(138, 22);
			this.cbokhoa.Name = "cbokhoa";
			this.cbokhoa.SelectInDataSource = true;
			this.cbokhoa.Size = new global::System.Drawing.Size(626, 21);
			this.cbokhoa.TabIndex = 0;
			this.cbokhoa.Text = "Chọn khoa KCB";
			this.label11.Location = new global::System.Drawing.Point(11, 25);
			this.label11.Name = "label11";
			this.label11.Size = new global::System.Drawing.Size(121, 15);
			this.label11.TabIndex = 52;
			this.label11.Text = "Khoa KCB:";
			this.label11.TextAlign = global::System.Drawing.ContentAlignment.MiddleRight;
			this.cbonhanvien.Font = new global::System.Drawing.Font("Microsoft Sans Serif", 9f, global::System.Drawing.FontStyle.Bold, global::System.Drawing.GraphicsUnit.Point, 0);
			this.cbonhanvien.ItemsFormatStyle.FontBold = global::Janus.Windows.UI.TriState.True;
			this.cbonhanvien.Location = new global::System.Drawing.Point(138, 75);
			this.cbonhanvien.Name = "cbonhanvien";
			this.cbonhanvien.SelectInDataSource = true;
			this.cbonhanvien.Size = new global::System.Drawing.Size(279, 21);
			this.cbonhanvien.TabIndex = 3;
			this.cbonhanvien.Text = "Chọn thu ngân viên";
			this.label8.Location = new global::System.Drawing.Point(11, 79);
			this.label8.Name = "label8";
			this.label8.Size = new global::System.Drawing.Size(121, 15);
			this.label8.TabIndex = 36;
			this.label8.Text = "Thu ngân viên:";
			this.label8.TextAlign = global::System.Drawing.ContentAlignment.MiddleRight;
			this.dtToDate.CustomFormat = "dd/MM/yyyy";
			this.dtToDate.DateFormat = global::Janus.Windows.CalendarCombo.DateFormat.Custom;
			this.dtToDate.DropDownCalendar.Name = "";
			this.dtToDate.Location = new global::System.Drawing.Point(304, 130);
			this.dtToDate.Name = "dtToDate";
			this.dtToDate.ShowUpDown = true;
			this.dtToDate.Size = new global::System.Drawing.Size(113, 21);
			this.dtToDate.TabIndex = 10;
			this.dtToDate.Value = new global::System.DateTime(2014, 9, 27, 0, 0, 0, 0);
			this.dtFromDate.CustomFormat = "dd/MM/yyyy";
			this.dtFromDate.DateFormat = global::Janus.Windows.CalendarCombo.DateFormat.Custom;
			this.dtFromDate.DropDownCalendar.Name = "";
			this.dtFromDate.Location = new global::System.Drawing.Point(138, 130);
			this.dtFromDate.Name = "dtFromDate";
			this.dtFromDate.ShowUpDown = true;
			this.dtFromDate.Size = new global::System.Drawing.Size(126, 21);
			this.dtFromDate.TabIndex = 9;
			this.dtFromDate.Value = new global::System.DateTime(2014, 9, 27, 0, 0, 0, 0);
			this.chkByDate.Checked = true;
			this.chkByDate.CheckState = global::System.Windows.Forms.CheckState.Checked;
			this.chkByDate.Location = new global::System.Drawing.Point(48, 130);
			this.chkByDate.Name = "chkByDate";
			this.chkByDate.Size = new global::System.Drawing.Size(84, 23);
			this.chkByDate.TabIndex = 8;
			this.chkByDate.Text = "Từ ngày";
			this.toolTip1.IsBalloon = true;
			this.toolTip1.ToolTipTitle = "Trợ giúp";
			this.cboQuyen.ComboStyle = global::Janus.Windows.EditControls.ComboStyle.DropDownList;
			this.cboQuyen.Location = new global::System.Drawing.Point(5, 3);
			this.cboQuyen.Name = "cboQuyen";
			this.cboQuyen.Size = new global::System.Drawing.Size(279, 21);
			this.cboQuyen.TabIndex = 0;
			this.label5.AutoSize = true;
			this.label5.Location = new global::System.Drawing.Point(346, 8);
			this.label5.Name = "label5";
			this.label5.Size = new global::System.Drawing.Size(50, 15);
			this.label5.TabIndex = 295;
			this.label5.Text = "Serie từ";
			this.label6.AutoSize = true;
			this.label6.Location = new global::System.Drawing.Point(506, 6);
			this.label6.Name = "label6";
			this.label6.Size = new global::System.Drawing.Size(30, 15);
			this.label6.TabIndex = 293;
			this.label6.Text = "Đến";
			this.txtfromSerie.BorderStyle = global::System.Windows.Forms.BorderStyle.FixedSingle;
			this.txtfromSerie.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.txtfromSerie.Location = new global::System.Drawing.Point(402, 2);
			this.txtfromSerie.Masked = global::MaskedTextBox.Mask.Digit;
			this.txtfromSerie.MaxLength = 12;
			this.txtfromSerie.Name = "txtfromSerie";
			this.txtfromSerie.Size = new global::System.Drawing.Size(89, 21);
			this.txtfromSerie.TabIndex = 1;
			this.txtfromSerie.TextAlign = global::System.Windows.Forms.HorizontalAlignment.Center;
			this.txtToserie.BorderStyle = global::System.Windows.Forms.BorderStyle.FixedSingle;
			this.txtToserie.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.txtToserie.Location = new global::System.Drawing.Point(542, 2);
			this.txtToserie.Masked = global::MaskedTextBox.Mask.Digit;
			this.txtToserie.MaxLength = 12;
			this.txtToserie.Name = "txtToserie";
			this.txtToserie.Size = new global::System.Drawing.Size(89, 21);
			this.txtToserie.TabIndex = 2;
			this.txtToserie.TextAlign = global::System.Windows.Forms.HorizontalAlignment.Center;
			this.lblMsg.Location = new global::System.Drawing.Point(12, 162);
			this.lblMsg.Name = "lblMsg";
			this.lblMsg.Size = new global::System.Drawing.Size(752, 15);
			this.lblMsg.TabIndex = 300;
			this.lblMsg.Text = "Msg";
			this.lblMsg.TextAlign = global::System.Drawing.ContentAlignment.MiddleRight;
			this.baocaO_TIEUDE1.BackColor = global::System.Drawing.SystemColors.Control;
			this.baocaO_TIEUDE1.Dock = global::System.Windows.Forms.DockStyle.Top;
			this.baocaO_TIEUDE1.Location = new global::System.Drawing.Point(0, 0);
			this.baocaO_TIEUDE1.MA_BAOCAO = "THUOC_BCDSACH_BNHANLINHTHUOC";
			this.baocaO_TIEUDE1.Name = "baocaO_TIEUDE1";
			this.baocaO_TIEUDE1.Phimtat = "Bạn có thể sử dụng phím tắt";
			this.baocaO_TIEUDE1.PicImg = (global::System.Drawing.Image)componentResourceManager.GetObject("baocaO_TIEUDE1.PicImg");
			this.baocaO_TIEUDE1.ShortcutAlignment = global::System.Drawing.ContentAlignment.MiddleCenter;
			this.baocaO_TIEUDE1.ShortcutFont = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.baocaO_TIEUDE1.showHelp = false;
			this.baocaO_TIEUDE1.Size = new global::System.Drawing.Size(776, 53);
			this.baocaO_TIEUDE1.TabIndex = 114;
			this.baocaO_TIEUDE1.TIEUDE = "BÁO CÁO DANH SÁCH HÓA ĐƠN THU PHÍ";
			this.baocaO_TIEUDE1.TitleFont = new global::System.Drawing.Font("Arial", 12f, global::System.Drawing.FontStyle.Bold, global::System.Drawing.GraphicsUnit.Point, 0);
			this.pnlQuyen.Controls.Add(this.cboQuyen);
			this.pnlQuyen.Controls.Add(this.label5);
			this.pnlQuyen.Controls.Add(this.label6);
			this.pnlQuyen.Controls.Add(this.txtToserie);
			this.pnlQuyen.Controls.Add(this.txtfromSerie);
			this.pnlQuyen.Location = new global::System.Drawing.Point(133, 99);
			this.pnlQuyen.Name = "pnlQuyen";
			this.pnlQuyen.Size = new global::System.Drawing.Size(636, 27);
			this.pnlQuyen.TabIndex = 5;
			this.pnlQuyen.TabStop = true;
			this.chkMaQuyen.Checked = true;
			this.chkMaQuyen.CheckState = global::System.Windows.Forms.CheckState.Checked;
			this.chkMaQuyen.Location = new global::System.Drawing.Point(48, 101);
			this.chkMaQuyen.Name = "chkMaQuyen";
			this.chkMaQuyen.Size = new global::System.Drawing.Size(84, 23);
			this.chkMaQuyen.TabIndex = 4;
			this.chkMaQuyen.Text = "Mã Quyển:";
			base.AutoScaleDimensions = new global::System.Drawing.SizeF(6f, 13f);
			base.AutoScaleMode = global::System.Windows.Forms.AutoScaleMode.Font;
			base.ClientSize = new global::System.Drawing.Size(776, 573);
			base.Controls.Add(this.uiGroupBox2);
			base.Controls.Add(this.baocaO_TIEUDE1);
			base.Controls.Add(this.cmdExportToExcel);
			base.Controls.Add(this.dtNgayInPhieu);
			base.Controls.Add(this.label3);
			base.Controls.Add(this.cmdPrint);
			base.Controls.Add(this.cmdExit);
			base.KeyPreview = true;
			base.MaximizeBox = false;
			base.MinimizeBox = false;
			base.Name = "frm_baocaodanhsachhoadonthuphi";
			base.ShowIcon = false;
			base.StartPosition = global::System.Windows.Forms.FormStartPosition.CenterScreen;
			this.Text = "Báo cáo danh sách hóa đơn thu phí";
			((global::System.ComponentModel.ISupportInitialize)this.uiGroupBox2).EndInit();
			this.uiGroupBox2.ResumeLayout(false);
			this.uiGroupBox2.PerformLayout();
			this.panel1.ResumeLayout(false);
			((global::System.ComponentModel.ISupportInitialize)this.grdList).EndInit();
			this.pnlQuyen.ResumeLayout(false);
			this.pnlQuyen.PerformLayout();
			base.ResumeLayout(false);
			base.PerformLayout();
		}

		// Token: 0x04000250 RID: 592
		private global::System.ComponentModel.IContainer components = null;

		// Token: 0x04000251 RID: 593
		private global::Janus.Windows.GridEX.Export.GridEXExporter gridEXExporter1;

		// Token: 0x04000252 RID: 594
		private global::System.Windows.Forms.PrintDialog printDialog1;

		// Token: 0x04000253 RID: 595
		private global::System.Windows.Forms.SaveFileDialog saveFileDialog1;

		// Token: 0x04000254 RID: 596
		private global::Janus.Windows.EditControls.UIButton cmdExportToExcel;

		// Token: 0x04000255 RID: 597
		private global::Janus.Windows.CalendarCombo.CalendarCombo dtNgayInPhieu;

		// Token: 0x04000256 RID: 598
		private global::System.Windows.Forms.Label label3;

		// Token: 0x04000257 RID: 599
		private global::Janus.Windows.EditControls.UIButton cmdPrint;

		// Token: 0x04000258 RID: 600
		private global::Janus.Windows.EditControls.UIButton cmdExit;

		// Token: 0x04000259 RID: 601
		private global::VNS.HIS.UI.FORMs.BAOCAO.BHYT.UserControls.BAOCAO_TIEUDE baocaO_TIEUDE1;

		// Token: 0x0400025A RID: 602
		private global::Janus.Windows.EditControls.UIGroupBox uiGroupBox2;

		// Token: 0x0400025B RID: 603
		private global::Janus.Windows.EditControls.UIComboBox cboDoituongKCB;

		// Token: 0x0400025C RID: 604
		private global::System.Windows.Forms.Label label10;

		// Token: 0x0400025D RID: 605
		private global::Janus.Windows.EditControls.UIComboBox cbokhoa;

		// Token: 0x0400025E RID: 606
		private global::System.Windows.Forms.Label label11;

		// Token: 0x0400025F RID: 607
		private global::Janus.Windows.EditControls.UIComboBox cbonhanvien;

		// Token: 0x04000260 RID: 608
		private global::System.Windows.Forms.Label label8;

		// Token: 0x04000261 RID: 609
		private global::Janus.Windows.GridEX.GridEX grdList;

		// Token: 0x04000262 RID: 610
		private global::Janus.Windows.CalendarCombo.CalendarCombo dtToDate;

		// Token: 0x04000263 RID: 611
		private global::Janus.Windows.CalendarCombo.CalendarCombo dtFromDate;

		// Token: 0x04000264 RID: 612
		private global::Janus.Windows.EditControls.UICheckBox chkByDate;

		// Token: 0x04000265 RID: 613
		private global::System.Windows.Forms.Panel panel1;

		// Token: 0x04000266 RID: 614
		private global::System.Windows.Forms.Label label2;

		// Token: 0x04000267 RID: 615
		private global::Janus.Windows.EditControls.UIComboBox cboNTNT;

		// Token: 0x04000268 RID: 616
		private global::System.Windows.Forms.Label label1;

		// Token: 0x04000269 RID: 617
		private global::Janus.Windows.EditControls.UICheckBox chkLoaitimkiem;

		// Token: 0x0400026A RID: 618
		private global::System.Windows.Forms.ToolTip toolTip1;

		// Token: 0x0400026B RID: 619
		private global::Janus.Windows.EditControls.UIComboBox cboHoadon;

		// Token: 0x0400026C RID: 620
		private global::System.Windows.Forms.Label label4;

		// Token: 0x0400026D RID: 621
		private global::Janus.Windows.EditControls.UIComboBox cboQuyen;

		// Token: 0x0400026E RID: 622
		private global::System.Windows.Forms.Label label5;

		// Token: 0x0400026F RID: 623
		private global::System.Windows.Forms.Label label6;

		// Token: 0x04000270 RID: 624
		private global::MaskedTextBox.MaskedTextBox txtToserie;

		// Token: 0x04000271 RID: 625
		private global::MaskedTextBox.MaskedTextBox txtfromSerie;

		// Token: 0x04000272 RID: 626
		private global::System.Windows.Forms.Label lblMsg;

		// Token: 0x04000273 RID: 627
		private global::Janus.Windows.EditControls.UICheckBox chkMaQuyen;

		// Token: 0x04000274 RID: 628
		private global::System.Windows.Forms.Panel pnlQuyen;
	}
}
