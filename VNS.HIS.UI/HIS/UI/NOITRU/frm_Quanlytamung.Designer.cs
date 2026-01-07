namespace VNS.HIS.UI.NOITRU
{
	// Token: 0x020000D8 RID: 216
	public partial class frm_Quanlytamung : global::System.Windows.Forms.Form
	{
		// Token: 0x06001447 RID: 5191 RVA: 0x00287300 File Offset: 0x00285500
		protected override void Dispose(bool disposing)
		{
			if (disposing && this.components != null)
			{
				this.components.Dispose();
			}
			base.Dispose(disposing);
		}

		// Token: 0x06001448 RID: 5192 RVA: 0x00287338 File Offset: 0x00285538
		private void InitializeComponent()
		{
			this.components = new global::System.ComponentModel.Container();
			global::System.ComponentModel.ComponentResourceManager componentResourceManager = new global::System.ComponentModel.ComponentResourceManager(typeof(global::VNS.HIS.UI.NOITRU.frm_Quanlytamung));
			global::Janus.Windows.GridEX.GridEXLayout gridEXLayout = new global::Janus.Windows.GridEX.GridEXLayout();
			global::Janus.Windows.GridEX.GridEXLayout gridEXLayout2 = new global::Janus.Windows.GridEX.GridEXLayout();
			this.uiGroupBox1 = new global::Janus.Windows.EditControls.UIGroupBox();
			this.cmdTimKiem = new global::Janus.Windows.EditControls.UIButton();
			this.label11 = new global::System.Windows.Forms.Label();
			this.cboKhoaChuyenDen = new global::Janus.Windows.EditControls.UIComboBox();
			this.label2 = new global::System.Windows.Forms.Label();
			this.txtPatientName = new global::Janus.Windows.GridEX.EditControls.EditBox();
			this.label1 = new global::System.Windows.Forms.Label();
			this.txtPatientCode = new global::Janus.Windows.GridEX.EditControls.EditBox();
			this.dtToDate = new global::Janus.Windows.CalendarCombo.CalendarCombo();
			this.chkByDate = new global::Janus.Windows.EditControls.UICheckBox();
			this.dtFromDate = new global::Janus.Windows.CalendarCombo.CalendarCombo();
			this.panel1 = new global::System.Windows.Forms.Panel();
			this.cmdConfig = new global::Janus.Windows.EditControls.UIButton();
			this.grdTamung = new global::Janus.Windows.GridEX.GridEX();
			this.lblTongtien = new global::System.Windows.Forms.Label();
			this.panel2 = new global::System.Windows.Forms.Panel();
			this.chkPrintPreview = new global::System.Windows.Forms.CheckBox();
			this.chkSaveAndPrint = new global::System.Windows.Forms.CheckBox();
			this.lblMsg = new global::System.Windows.Forms.Label();
			this.cmdSua = new global::Janus.Windows.EditControls.UIButton();
			this.cmdthemmoi = new global::Janus.Windows.EditControls.UIButton();
			this.label4 = new global::System.Windows.Forms.Label();
			this.label3 = new global::System.Windows.Forms.Label();
			this.label6 = new global::System.Windows.Forms.Label();
			this.label5 = new global::System.Windows.Forms.Label();
			this.dtpNgaythu = new global::Janus.Windows.CalendarCombo.CalendarCombo();
			this.txtID = new global::Janus.Windows.GridEX.EditControls.EditBox();
			this.cmdxoa = new global::Janus.Windows.EditControls.UIButton();
			this.cmdGhi = new global::Janus.Windows.EditControls.UIButton();
			this.cmdIn = new global::Janus.Windows.EditControls.UIButton();
			this.cmdHuy = new global::Janus.Windows.EditControls.UIButton();
			this.label7 = new global::System.Windows.Forms.Label();
			this.grdList = new global::Janus.Windows.GridEX.GridEX();
			this.txtNguoithu = new global::VNS.HIS.UCs.AutoCompleteTextbox();
			this.txtLydo = new global::VNS.HIS.UCs.AutoCompleteTextbox_Danhmucchung();
			this.txtSotien = new global::MaskedTextBox.MaskedTextBox();
			((global::System.ComponentModel.ISupportInitialize)this.uiGroupBox1).BeginInit();
			this.uiGroupBox1.SuspendLayout();
			this.panel1.SuspendLayout();
			((global::System.ComponentModel.ISupportInitialize)this.grdTamung).BeginInit();
			this.panel2.SuspendLayout();
			((global::System.ComponentModel.ISupportInitialize)this.grdList).BeginInit();
			base.SuspendLayout();
			this.uiGroupBox1.Controls.Add(this.cmdTimKiem);
			this.uiGroupBox1.Controls.Add(this.label11);
			this.uiGroupBox1.Controls.Add(this.cboKhoaChuyenDen);
			this.uiGroupBox1.Controls.Add(this.label2);
			this.uiGroupBox1.Controls.Add(this.txtPatientName);
			this.uiGroupBox1.Controls.Add(this.label1);
			this.uiGroupBox1.Controls.Add(this.txtPatientCode);
			this.uiGroupBox1.Controls.Add(this.dtToDate);
			this.uiGroupBox1.Controls.Add(this.chkByDate);
			this.uiGroupBox1.Controls.Add(this.dtFromDate);
			this.uiGroupBox1.Dock = global::System.Windows.Forms.DockStyle.Top;
			this.uiGroupBox1.Font = new global::System.Drawing.Font("Arial", 9f);
			this.uiGroupBox1.Location = new global::System.Drawing.Point(0, 0);
			this.uiGroupBox1.Name = "uiGroupBox1";
			this.uiGroupBox1.Size = new global::System.Drawing.Size(1018, 68);
			this.uiGroupBox1.TabIndex = 5;
			this.cmdTimKiem.Anchor = (global::System.Windows.Forms.AnchorStyles.Top | global::System.Windows.Forms.AnchorStyles.Right);
			this.cmdTimKiem.Font = new global::System.Drawing.Font("Microsoft Sans Serif", 11f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.cmdTimKiem.Image = (global::System.Drawing.Image)componentResourceManager.GetObject("cmdTimKiem.Image");
			this.cmdTimKiem.ImageSize = new global::System.Drawing.Size(24, 24);
			this.cmdTimKiem.Location = new global::System.Drawing.Point(827, 11);
			this.cmdTimKiem.Name = "cmdTimKiem";
			this.cmdTimKiem.Size = new global::System.Drawing.Size(181, 43);
			this.cmdTimKiem.TabIndex = 18;
			this.cmdTimKiem.Text = "Tìm kiếm(F3)";
			this.label11.AutoSize = true;
			this.label11.Location = new global::System.Drawing.Point(390, 45);
			this.label11.Name = "label11";
			this.label11.Size = new global::System.Drawing.Size(76, 15);
			this.label11.TabIndex = 17;
			this.label11.Text = "Khoa nội trú:";
			this.cboKhoaChuyenDen.Anchor = (global::System.Windows.Forms.AnchorStyles.Top | global::System.Windows.Forms.AnchorStyles.Left | global::System.Windows.Forms.AnchorStyles.Right);
			this.cboKhoaChuyenDen.ComboStyle = global::Janus.Windows.EditControls.ComboStyle.DropDownList;
			this.cboKhoaChuyenDen.Location = new global::System.Drawing.Point(472, 42);
			this.cboKhoaChuyenDen.Name = "cboKhoaChuyenDen";
			this.cboKhoaChuyenDen.Size = new global::System.Drawing.Size(349, 21);
			this.cboKhoaChuyenDen.TabIndex = 5;
			this.cboKhoaChuyenDen.Text = "Khoa nội trú";
			this.label2.AutoSize = true;
			this.label2.Location = new global::System.Drawing.Point(373, 16);
			this.label2.Name = "label2";
			this.label2.Size = new global::System.Drawing.Size(93, 15);
			this.label2.TabIndex = 6;
			this.label2.Text = "Tên bệnh nhân:";
			this.txtPatientName.Anchor = (global::System.Windows.Forms.AnchorStyles.Top | global::System.Windows.Forms.AnchorStyles.Left | global::System.Windows.Forms.AnchorStyles.Right);
			this.txtPatientName.Location = new global::System.Drawing.Point(472, 12);
			this.txtPatientName.Name = "txtPatientName";
			this.txtPatientName.Size = new global::System.Drawing.Size(349, 21);
			this.txtPatientName.TabIndex = 1;
			this.label1.AutoSize = true;
			this.label1.Location = new global::System.Drawing.Point(7, 18);
			this.label1.Name = "label1";
			this.label1.Size = new global::System.Drawing.Size(85, 15);
			this.label1.TabIndex = 4;
			this.label1.Text = "Mã lượt khám:";
			this.txtPatientCode.BackColor = global::System.Drawing.Color.White;
			this.txtPatientCode.Font = new global::System.Drawing.Font("Microsoft Sans Serif", 12f, global::System.Drawing.FontStyle.Bold, global::System.Drawing.GraphicsUnit.Point, 0);
			this.txtPatientCode.Location = new global::System.Drawing.Point(99, 12);
			this.txtPatientCode.Name = "txtPatientCode";
			this.txtPatientCode.Size = new global::System.Drawing.Size(133, 26);
			this.txtPatientCode.TabIndex = 0;
			this.txtPatientCode.TextAlignment = global::Janus.Windows.GridEX.TextAlignment.Center;
			this.txtPatientCode.KeyDown += new global::System.Windows.Forms.KeyEventHandler(this.txtPatientCode_KeyDown);
			this.dtToDate.CustomFormat = "dd/MM/yyyy";
			this.dtToDate.DateFormat = global::Janus.Windows.CalendarCombo.DateFormat.Custom;
			this.dtToDate.DropDownCalendar.Name = "";
			this.dtToDate.Enabled = false;
			this.dtToDate.Location = new global::System.Drawing.Point(239, 42);
			this.dtToDate.Name = "dtToDate";
			this.dtToDate.ShowUpDown = true;
			this.dtToDate.Size = new global::System.Drawing.Size(133, 21);
			this.dtToDate.TabIndex = 3;
			this.chkByDate.Location = new global::System.Drawing.Point(9, 40);
			this.chkByDate.Name = "chkByDate";
			this.chkByDate.Size = new global::System.Drawing.Size(83, 27);
			this.chkByDate.TabIndex = 2;
			this.chkByDate.Text = "Từ ngày:";
			this.chkByDate.CheckedChanged += new global::System.EventHandler(this.chkByDate_CheckedChanged);
			this.dtFromDate.CustomFormat = "dd/MM/yyyy";
			this.dtFromDate.DateFormat = global::Janus.Windows.CalendarCombo.DateFormat.Custom;
			this.dtFromDate.DropDownCalendar.Name = "";
			this.dtFromDate.Enabled = false;
			this.dtFromDate.Location = new global::System.Drawing.Point(99, 42);
			this.dtFromDate.Name = "dtFromDate";
			this.dtFromDate.ShowUpDown = true;
			this.dtFromDate.Size = new global::System.Drawing.Size(133, 21);
			this.dtFromDate.TabIndex = 3;
			this.panel1.Controls.Add(this.cmdConfig);
			this.panel1.Controls.Add(this.grdTamung);
			this.panel1.Controls.Add(this.lblTongtien);
			this.panel1.Controls.Add(this.panel2);
			this.panel1.Dock = global::System.Windows.Forms.DockStyle.Right;
			this.panel1.Location = new global::System.Drawing.Point(556, 68);
			this.panel1.Name = "panel1";
			this.panel1.Size = new global::System.Drawing.Size(462, 472);
			this.panel1.TabIndex = 31;
			this.cmdConfig.Anchor = (global::System.Windows.Forms.AnchorStyles.Bottom | global::System.Windows.Forms.AnchorStyles.Right);
			this.cmdConfig.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.cmdConfig.Image = (global::System.Drawing.Image)componentResourceManager.GetObject("cmdConfig.Image");
			this.cmdConfig.ImageSize = new global::System.Drawing.Size(24, 24);
			this.cmdConfig.Location = new global::System.Drawing.Point(424, 449);
			this.cmdConfig.Name = "cmdConfig";
			this.cmdConfig.Size = new global::System.Drawing.Size(34, 24);
			this.cmdConfig.TabIndex = 31;
			this.cmdConfig.TabStop = false;
			this.cmdConfig.Visible = false;
			this.grdTamung.AllowEdit = global::Janus.Windows.GridEX.InheritableBoolean.False;
			this.grdTamung.BackColor = global::System.Drawing.Color.Silver;
			this.grdTamung.BuiltInTextsData = "<LocalizableData ID=\"LocalizableStrings\" Collection=\"true\"><FilterRowInfoText>Lọc thông tin tiền tạm ứng</FilterRowInfoText></LocalizableData>";
			gridEXLayout.LayoutString = componentResourceManager.GetString("grdTamung_DesignTimeLayout.LayoutString");
			this.grdTamung.DesignTimeLayout = gridEXLayout;
			this.grdTamung.Dock = global::System.Windows.Forms.DockStyle.Fill;
			this.grdTamung.FilterMode = global::Janus.Windows.GridEX.FilterMode.Automatic;
			this.grdTamung.FilterRowFormatStyle.BackColor = global::System.Drawing.Color.FromArgb(192, 255, 192);
			this.grdTamung.FilterRowUpdateMode = global::Janus.Windows.GridEX.FilterRowUpdateMode.WhenValueChanges;
			this.grdTamung.FocusCellDisplayMode = global::Janus.Windows.GridEX.FocusCellDisplayMode.UseSelectedFormatStyle;
			this.grdTamung.FocusCellFormatStyle.BackColor = global::System.Drawing.Color.FromArgb(0, 192, 192);
			this.grdTamung.FocusCellFormatStyle.Font = new global::System.Drawing.Font("Microsoft Sans Serif", 9.75f, global::System.Drawing.FontStyle.Bold);
			this.grdTamung.FocusCellFormatStyle.FontBold = global::Janus.Windows.GridEX.TriState.True;
			this.grdTamung.Font = new global::System.Drawing.Font("Arial", 8.5f);
			this.grdTamung.GroupByBoxVisible = false;
			this.grdTamung.HideSelection = global::Janus.Windows.GridEX.HideSelection.Highlight;
			this.grdTamung.Location = new global::System.Drawing.Point(0, 168);
			this.grdTamung.Name = "grdTamung";
			this.grdTamung.RecordNavigator = true;
			this.grdTamung.RowHeaders = global::Janus.Windows.GridEX.InheritableBoolean.True;
			this.grdTamung.Size = new global::System.Drawing.Size(462, 280);
			this.grdTamung.TabIndex = 37;
			this.grdTamung.TabStop = false;
			this.grdTamung.TotalRow = global::Janus.Windows.GridEX.InheritableBoolean.True;
			this.grdTamung.TotalRowPosition = global::Janus.Windows.GridEX.TotalRowPosition.BottomFixed;
			this.grdTamung.VisualStyle = global::Janus.Windows.GridEX.VisualStyle.VS2005;
			this.lblTongtien.Dock = global::System.Windows.Forms.DockStyle.Bottom;
			this.lblTongtien.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Bold, global::System.Drawing.GraphicsUnit.Point, 0);
			this.lblTongtien.ForeColor = global::System.Drawing.Color.FromArgb(0, 0, 192);
			this.lblTongtien.Location = new global::System.Drawing.Point(0, 448);
			this.lblTongtien.Name = "lblTongtien";
			this.lblTongtien.Size = new global::System.Drawing.Size(462, 24);
			this.lblTongtien.TabIndex = 36;
			this.lblTongtien.Text = "Tổng tiền:";
			this.lblTongtien.TextAlign = global::System.Drawing.ContentAlignment.MiddleCenter;
			this.panel2.Controls.Add(this.chkPrintPreview);
			this.panel2.Controls.Add(this.chkSaveAndPrint);
			this.panel2.Controls.Add(this.lblMsg);
			this.panel2.Controls.Add(this.cmdSua);
			this.panel2.Controls.Add(this.cmdthemmoi);
			this.panel2.Controls.Add(this.label4);
			this.panel2.Controls.Add(this.label3);
			this.panel2.Controls.Add(this.label6);
			this.panel2.Controls.Add(this.txtNguoithu);
			this.panel2.Controls.Add(this.txtLydo);
			this.panel2.Controls.Add(this.label5);
			this.panel2.Controls.Add(this.txtSotien);
			this.panel2.Controls.Add(this.dtpNgaythu);
			this.panel2.Controls.Add(this.txtID);
			this.panel2.Controls.Add(this.cmdIn);
			this.panel2.Controls.Add(this.cmdHuy);
			this.panel2.Controls.Add(this.cmdxoa);
			this.panel2.Controls.Add(this.cmdGhi);
			this.panel2.Dock = global::System.Windows.Forms.DockStyle.Top;
			this.panel2.Location = new global::System.Drawing.Point(0, 0);
			this.panel2.Name = "panel2";
			this.panel2.Size = new global::System.Drawing.Size(462, 168);
			this.panel2.TabIndex = 9;
			this.chkPrintPreview.AutoSize = true;
			this.chkPrintPreview.Location = new global::System.Drawing.Point(190, 87);
			this.chkPrintPreview.Name = "chkPrintPreview";
			this.chkPrintPreview.Size = new global::System.Drawing.Size(122, 19);
			this.chkPrintPreview.TabIndex = 12;
			this.chkPrintPreview.TabStop = false;
			this.chkPrintPreview.Text = "Xem trước khi in?";
			this.chkPrintPreview.UseVisualStyleBackColor = true;
			this.chkSaveAndPrint.AutoSize = true;
			this.chkSaveAndPrint.Location = new global::System.Drawing.Point(78, 89);
			this.chkSaveAndPrint.Name = "chkSaveAndPrint";
			this.chkSaveAndPrint.Size = new global::System.Drawing.Size(83, 19);
			this.chkSaveAndPrint.TabIndex = 11;
			this.chkSaveAndPrint.TabStop = false;
			this.chkSaveAndPrint.Text = "Lưu và In?";
			this.chkSaveAndPrint.UseVisualStyleBackColor = true;
			this.lblMsg.Anchor = (global::System.Windows.Forms.AnchorStyles.Bottom | global::System.Windows.Forms.AnchorStyles.Left | global::System.Windows.Forms.AnchorStyles.Right);
			this.lblMsg.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Bold, global::System.Drawing.GraphicsUnit.Point, 0);
			this.lblMsg.Location = new global::System.Drawing.Point(6, 109);
			this.lblMsg.Name = "lblMsg";
			this.lblMsg.Size = new global::System.Drawing.Size(446, 20);
			this.lblMsg.TabIndex = 35;
			this.lblMsg.Text = "Msg";
			this.lblMsg.TextAlign = global::System.Drawing.ContentAlignment.MiddleCenter;
			this.cmdSua.Anchor = (global::System.Windows.Forms.AnchorStyles.Bottom | global::System.Windows.Forms.AnchorStyles.Right);
			this.cmdSua.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.cmdSua.Image = (global::System.Drawing.Image)componentResourceManager.GetObject("cmdSua.Image");
			this.cmdSua.Location = new global::System.Drawing.Point(210, 136);
			this.cmdSua.Name = "cmdSua";
			this.cmdSua.Size = new global::System.Drawing.Size(76, 26);
			this.cmdSua.TabIndex = 12;
			this.cmdSua.Text = "Sửa";
			this.cmdthemmoi.Anchor = (global::System.Windows.Forms.AnchorStyles.Bottom | global::System.Windows.Forms.AnchorStyles.Right);
			this.cmdthemmoi.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.cmdthemmoi.Image = (global::System.Drawing.Image)componentResourceManager.GetObject("cmdthemmoi.Image");
			this.cmdthemmoi.Location = new global::System.Drawing.Point(126, 136);
			this.cmdthemmoi.Name = "cmdthemmoi";
			this.cmdthemmoi.Size = new global::System.Drawing.Size(76, 26);
			this.cmdthemmoi.TabIndex = 11;
			this.cmdthemmoi.Text = "Thêm";
			this.label4.Anchor = (global::System.Windows.Forms.AnchorStyles.Bottom | global::System.Windows.Forms.AnchorStyles.Right);
			this.label4.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.label4.Location = new global::System.Drawing.Point(217, 15);
			this.label4.Name = "label4";
			this.label4.Size = new global::System.Drawing.Size(56, 20);
			this.label4.TabIndex = 27;
			this.label4.Text = "Số tiền";
			this.label4.TextAlign = global::System.Drawing.ContentAlignment.MiddleRight;
			this.label3.Anchor = (global::System.Windows.Forms.AnchorStyles.Bottom | global::System.Windows.Forms.AnchorStyles.Right);
			this.label3.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.label3.Location = new global::System.Drawing.Point(3, 15);
			this.label3.Name = "label3";
			this.label3.Size = new global::System.Drawing.Size(69, 20);
			this.label3.TabIndex = 26;
			this.label3.Text = "Ngày thu";
			this.label3.TextAlign = global::System.Drawing.ContentAlignment.MiddleRight;
			this.label6.Anchor = (global::System.Windows.Forms.AnchorStyles.Bottom | global::System.Windows.Forms.AnchorStyles.Right);
			this.label6.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.label6.ForeColor = global::System.Drawing.Color.Red;
			this.label6.Location = new global::System.Drawing.Point(0, 38);
			this.label6.Name = "label6";
			this.label6.Size = new global::System.Drawing.Size(72, 20);
			this.label6.TabIndex = 25;
			this.label6.Text = "Lý do";
			this.label6.TextAlign = global::System.Drawing.ContentAlignment.MiddleRight;
			this.label5.Anchor = (global::System.Windows.Forms.AnchorStyles.Bottom | global::System.Windows.Forms.AnchorStyles.Right);
			this.label5.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.label5.ForeColor = global::System.Drawing.Color.Red;
			this.label5.Location = new global::System.Drawing.Point(4, 65);
			this.label5.Name = "label5";
			this.label5.Size = new global::System.Drawing.Size(66, 20);
			this.label5.TabIndex = 20;
			this.label5.Text = "Người thu";
			this.label5.TextAlign = global::System.Drawing.ContentAlignment.MiddleRight;
			this.dtpNgaythu.Anchor = (global::System.Windows.Forms.AnchorStyles.Bottom | global::System.Windows.Forms.AnchorStyles.Right);
			this.dtpNgaythu.CustomFormat = "dd/MM/yyyy";
			this.dtpNgaythu.DateFormat = global::Janus.Windows.CalendarCombo.DateFormat.Custom;
			this.dtpNgaythu.DropDownCalendar.Name = "";
			this.dtpNgaythu.Enabled = false;
			this.dtpNgaythu.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.dtpNgaythu.Location = new global::System.Drawing.Point(78, 13);
			this.dtpNgaythu.Name = "dtpNgaythu";
			this.dtpNgaythu.ShowUpDown = true;
			this.dtpNgaythu.Size = new global::System.Drawing.Size(133, 21);
			this.dtpNgaythu.TabIndex = 7;
			this.txtID.Location = new global::System.Drawing.Point(6, 16);
			this.txtID.Name = "txtID";
			this.txtID.Size = new global::System.Drawing.Size(31, 21);
			this.txtID.TabIndex = 33;
			this.txtID.TabStop = false;
			this.txtID.Visible = false;
			this.cmdxoa.Anchor = (global::System.Windows.Forms.AnchorStyles.Bottom | global::System.Windows.Forms.AnchorStyles.Right);
			this.cmdxoa.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.cmdxoa.Image = (global::System.Drawing.Image)componentResourceManager.GetObject("cmdxoa.Image");
			this.cmdxoa.Location = new global::System.Drawing.Point(294, 136);
			this.cmdxoa.Name = "cmdxoa";
			this.cmdxoa.Size = new global::System.Drawing.Size(76, 26);
			this.cmdxoa.TabIndex = 13;
			this.cmdxoa.Text = "Xóa";
			this.cmdGhi.Anchor = (global::System.Windows.Forms.AnchorStyles.Bottom | global::System.Windows.Forms.AnchorStyles.Right);
			this.cmdGhi.Enabled = false;
			this.cmdGhi.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.cmdGhi.Image = (global::System.Drawing.Image)componentResourceManager.GetObject("cmdGhi.Image");
			this.cmdGhi.Location = new global::System.Drawing.Point(294, 136);
			this.cmdGhi.Name = "cmdGhi";
			this.cmdGhi.Size = new global::System.Drawing.Size(76, 26);
			this.cmdGhi.TabIndex = 13;
			this.cmdGhi.Text = "Ghi";
			this.cmdIn.Anchor = (global::System.Windows.Forms.AnchorStyles.Bottom | global::System.Windows.Forms.AnchorStyles.Right);
			this.cmdIn.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.cmdIn.Image = (global::System.Drawing.Image)componentResourceManager.GetObject("cmdIn.Image");
			this.cmdIn.ImageSize = new global::System.Drawing.Size(20, 20);
			this.cmdIn.Location = new global::System.Drawing.Point(376, 136);
			this.cmdIn.Name = "cmdIn";
			this.cmdIn.Size = new global::System.Drawing.Size(76, 26);
			this.cmdIn.TabIndex = 14;
			this.cmdIn.Text = "In phiếu";
			this.cmdHuy.Anchor = (global::System.Windows.Forms.AnchorStyles.Bottom | global::System.Windows.Forms.AnchorStyles.Right);
			this.cmdHuy.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.cmdHuy.Image = (global::System.Drawing.Image)componentResourceManager.GetObject("cmdHuy.Image");
			this.cmdHuy.ImageSize = new global::System.Drawing.Size(20, 20);
			this.cmdHuy.Location = new global::System.Drawing.Point(376, 136);
			this.cmdHuy.Name = "cmdHuy";
			this.cmdHuy.Size = new global::System.Drawing.Size(76, 26);
			this.cmdHuy.TabIndex = 16;
			this.cmdHuy.Text = "Hủy";
			this.label7.Dock = global::System.Windows.Forms.DockStyle.Top;
			this.label7.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.label7.ForeColor = global::System.Drawing.Color.Red;
			this.label7.Location = new global::System.Drawing.Point(0, 68);
			this.label7.Name = "label7";
			this.label7.Size = new global::System.Drawing.Size(556, 20);
			this.label7.TabIndex = 36;
			this.label7.Text = "Chú ý: Bệnh nhân Dịch vụ phải đóng hết tiền ngoại trú mới được nộp Tạm ứng";
			this.label7.TextAlign = global::System.Drawing.ContentAlignment.MiddleLeft;
			this.grdList.AllowEdit = global::Janus.Windows.GridEX.InheritableBoolean.False;
			this.grdList.BackColor = global::System.Drawing.Color.Silver;
			this.grdList.BuiltInTextsData = "<LocalizableData ID=\"LocalizableStrings\" Collection=\"true\"><FilterRowInfoText>Lọc thông tin bệnh nhân</FilterRowInfoText></LocalizableData>";
			gridEXLayout2.LayoutString = componentResourceManager.GetString("grdList_DesignTimeLayout.LayoutString");
			this.grdList.DesignTimeLayout = gridEXLayout2;
			this.grdList.Dock = global::System.Windows.Forms.DockStyle.Fill;
			this.grdList.FilterMode = global::Janus.Windows.GridEX.FilterMode.Automatic;
			this.grdList.FilterRowFormatStyle.BackColor = global::System.Drawing.Color.FromArgb(192, 255, 192);
			this.grdList.FilterRowUpdateMode = global::Janus.Windows.GridEX.FilterRowUpdateMode.WhenValueChanges;
			this.grdList.FocusCellDisplayMode = global::Janus.Windows.GridEX.FocusCellDisplayMode.UseSelectedFormatStyle;
			this.grdList.FocusCellFormatStyle.BackColor = global::System.Drawing.Color.FromArgb(0, 192, 192);
			this.grdList.FocusCellFormatStyle.Font = new global::System.Drawing.Font("Microsoft Sans Serif", 9.75f, global::System.Drawing.FontStyle.Bold);
			this.grdList.FocusCellFormatStyle.FontBold = global::Janus.Windows.GridEX.TriState.True;
			this.grdList.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.grdList.GroupByBoxVisible = false;
			this.grdList.HideSelection = global::Janus.Windows.GridEX.HideSelection.Highlight;
			this.grdList.Location = new global::System.Drawing.Point(0, 88);
			this.grdList.Name = "grdList";
			this.grdList.RecordNavigator = true;
			this.grdList.RowHeaders = global::Janus.Windows.GridEX.InheritableBoolean.True;
			this.grdList.Size = new global::System.Drawing.Size(556, 452);
			this.grdList.TabIndex = 37;
			this.grdList.TabStop = false;
			this.grdList.TotalRow = global::Janus.Windows.GridEX.InheritableBoolean.True;
			this.grdList.TotalRowPosition = global::Janus.Windows.GridEX.TotalRowPosition.BottomFixed;
			this.grdList.VisualStyle = global::Janus.Windows.GridEX.VisualStyle.VS2005;
			this.txtNguoithu._backcolor = global::System.Drawing.SystemColors.Control;
			this.txtNguoithu._Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.txtNguoithu.Anchor = (global::System.Windows.Forms.AnchorStyles.Bottom | global::System.Windows.Forms.AnchorStyles.Right);
			this.txtNguoithu.AutoCompleteList = (global::System.Collections.Generic.List<string>)componentResourceManager.GetObject("txtNguoithu.AutoCompleteList");
			this.txtNguoithu.BorderStyle = global::System.Windows.Forms.BorderStyle.FixedSingle;
			this.txtNguoithu.CaseSensitive = false;
			this.txtNguoithu.CompareNoID = true;
			this.txtNguoithu.DefaultCode = "-1";
			this.txtNguoithu.DefaultID = "-1";
			this.txtNguoithu.Drug_ID = null;
			this.txtNguoithu.ExtraWidth = 0;
			this.txtNguoithu.FillValueAfterSelect = false;
			this.txtNguoithu.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.txtNguoithu.Location = new global::System.Drawing.Point(78, 62);
			this.txtNguoithu.MaxHeight = 289;
			this.txtNguoithu.MinTypedCharacters = 2;
			this.txtNguoithu.MyCode = "-1";
			this.txtNguoithu.MyID = "-1";
			this.txtNguoithu.Name = "txtNguoithu";
			this.txtNguoithu.RaiseEvent = true;
			this.txtNguoithu.RaiseEventEnter = true;
			this.txtNguoithu.RaiseEventEnterWhenEmpty = true;
			this.txtNguoithu.SelectedIndex = -1;
			this.txtNguoithu.Size = new global::System.Drawing.Size(374, 21);
			this.txtNguoithu.splitChar = '@';
			this.txtNguoithu.splitCharIDAndCode = '#';
			this.txtNguoithu.TabIndex = 10;
			this.txtNguoithu.TakeCode = false;
			this.txtNguoithu.txtMyCode = null;
			this.txtNguoithu.txtMyCode_Edit = null;
			this.txtNguoithu.txtMyID = null;
			this.txtNguoithu.txtMyID_Edit = null;
			this.txtNguoithu.txtMyName = null;
			this.txtNguoithu.txtMyName_Edit = null;
			this.txtNguoithu.txtNext = this.cmdGhi;
			this.txtLydo._backcolor = global::System.Drawing.SystemColors.Control;
			this.txtLydo._Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Bold, global::System.Drawing.GraphicsUnit.Point, 0);
			this.txtLydo.Anchor = (global::System.Windows.Forms.AnchorStyles.Bottom | global::System.Windows.Forms.AnchorStyles.Right);
			this.txtLydo.AutoCompleteList = (global::System.Collections.Generic.List<string>)componentResourceManager.GetObject("txtLydo.AutoCompleteList");
			this.txtLydo.BorderStyle = global::System.Windows.Forms.BorderStyle.FixedSingle;
			this.txtLydo.CaseSensitive = false;
			this.txtLydo.CompareNoID = true;
			this.txtLydo.DefaultCode = "\"\"";
			this.txtLydo.DefaultID = "-1";
			this.txtLydo.Drug_ID = null;
			this.txtLydo.ExtraWidth = 0;
			this.txtLydo.FillValueAfterSelect = false;
			this.txtLydo.LOAI_DANHMUC = "LYDOTAMUNG";
			this.txtLydo.Location = new global::System.Drawing.Point(78, 37);
			this.txtLydo.MaxHeight = 300;
			this.txtLydo.MinTypedCharacters = 2;
			this.txtLydo.MyCode = "-1";
			this.txtLydo.MyID = "-1";
			this.txtLydo.Name = "txtLydo";
			this.txtLydo.RaiseEvent = false;
			this.txtLydo.RaiseEventEnter = false;
			this.txtLydo.RaiseEventEnterWhenEmpty = false;
			this.txtLydo.SelectedIndex = -1;
			this.txtLydo.Size = new global::System.Drawing.Size(374, 21);
			this.txtLydo.splitChar = '@';
			this.txtLydo.splitCharIDAndCode = '#';
			this.txtLydo.TabIndex = 9;
			this.txtLydo.TakeCode = false;
			this.txtLydo.txtMyCode = null;
			this.txtLydo.txtMyCode_Edit = null;
			this.txtLydo.txtMyID = null;
			this.txtLydo.txtMyID_Edit = null;
			this.txtLydo.txtMyName = null;
			this.txtLydo.txtMyName_Edit = null;
			this.txtLydo.txtNext = this.txtNguoithu;
			this.txtSotien.Anchor = (global::System.Windows.Forms.AnchorStyles.Bottom | global::System.Windows.Forms.AnchorStyles.Right);
			this.txtSotien.BorderStyle = global::System.Windows.Forms.BorderStyle.FixedSingle;
			this.txtSotien.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Bold, global::System.Drawing.GraphicsUnit.Point, 0);
			this.txtSotien.Location = new global::System.Drawing.Point(279, 13);
			this.txtSotien.Masked = global::MaskedTextBox.Mask.Digit;
			this.txtSotien.Name = "txtSotien";
			this.txtSotien.Size = new global::System.Drawing.Size(173, 21);
			this.txtSotien.TabIndex = 8;
			this.txtSotien.TextAlign = global::System.Windows.Forms.HorizontalAlignment.Center;
			base.AutoScaleDimensions = new global::System.Drawing.SizeF(7f, 15f);
			base.AutoScaleMode = global::System.Windows.Forms.AutoScaleMode.Font;
			base.ClientSize = new global::System.Drawing.Size(1018, 540);
			base.Controls.Add(this.grdList);
			base.Controls.Add(this.label7);
			base.Controls.Add(this.panel1);
			base.Controls.Add(this.uiGroupBox1);
			this.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			base.FormBorderStyle = global::System.Windows.Forms.FormBorderStyle.FixedSingle;
			base.KeyPreview = true;
			base.MaximizeBox = false;
			base.MinimizeBox = false;
			base.Name = "frm_Quanlytamung";
			base.ShowIcon = false;
			base.StartPosition = global::System.Windows.Forms.FormStartPosition.CenterScreen;
			this.Text = "Quản lý nộp tiền tạm ứng";
			base.WindowState = global::System.Windows.Forms.FormWindowState.Maximized;
			base.Load += new global::System.EventHandler(this.frm_Quanlytamung_Load);
			base.KeyDown += new global::System.Windows.Forms.KeyEventHandler(this.frm_Quanlytamung_KeyDown);
			((global::System.ComponentModel.ISupportInitialize)this.uiGroupBox1).EndInit();
			this.uiGroupBox1.ResumeLayout(false);
			this.uiGroupBox1.PerformLayout();
			this.panel1.ResumeLayout(false);
			((global::System.ComponentModel.ISupportInitialize)this.grdTamung).EndInit();
			this.panel2.ResumeLayout(false);
			this.panel2.PerformLayout();
			((global::System.ComponentModel.ISupportInitialize)this.grdList).EndInit();
			base.ResumeLayout(false);
		}

		// Token: 0x0400229F RID: 8863
		private global::System.ComponentModel.IContainer components = null;

		// Token: 0x040022A0 RID: 8864
		private global::Janus.Windows.EditControls.UIGroupBox uiGroupBox1;

		// Token: 0x040022A1 RID: 8865
		private global::Janus.Windows.CalendarCombo.CalendarCombo dtToDate;

		// Token: 0x040022A2 RID: 8866
		private global::Janus.Windows.EditControls.UICheckBox chkByDate;

		// Token: 0x040022A3 RID: 8867
		private global::Janus.Windows.CalendarCombo.CalendarCombo dtFromDate;

		// Token: 0x040022A4 RID: 8868
		private global::System.Windows.Forms.Label label2;

		// Token: 0x040022A5 RID: 8869
		private global::Janus.Windows.GridEX.EditControls.EditBox txtPatientName;

		// Token: 0x040022A6 RID: 8870
		private global::System.Windows.Forms.Label label1;

		// Token: 0x040022A7 RID: 8871
		private global::Janus.Windows.GridEX.EditControls.EditBox txtPatientCode;

		// Token: 0x040022A8 RID: 8872
		private global::System.Windows.Forms.Label label11;

		// Token: 0x040022A9 RID: 8873
		private global::Janus.Windows.EditControls.UIComboBox cboKhoaChuyenDen;

		// Token: 0x040022AA RID: 8874
		private global::System.Windows.Forms.Panel panel1;

		// Token: 0x040022AB RID: 8875
		private global::System.Windows.Forms.Panel panel2;

		// Token: 0x040022AC RID: 8876
		private global::System.Windows.Forms.Label lblMsg;

		// Token: 0x040022AD RID: 8877
		private global::Janus.Windows.EditControls.UIButton cmdSua;

		// Token: 0x040022AE RID: 8878
		private global::Janus.Windows.EditControls.UIButton cmdthemmoi;

		// Token: 0x040022AF RID: 8879
		private global::System.Windows.Forms.Label label4;

		// Token: 0x040022B0 RID: 8880
		private global::System.Windows.Forms.Label label3;

		// Token: 0x040022B1 RID: 8881
		private global::System.Windows.Forms.Label label6;

		// Token: 0x040022B2 RID: 8882
		private global::VNS.HIS.UCs.AutoCompleteTextbox txtNguoithu;

		// Token: 0x040022B3 RID: 8883
		private global::VNS.HIS.UCs.AutoCompleteTextbox_Danhmucchung txtLydo;

		// Token: 0x040022B4 RID: 8884
		private global::System.Windows.Forms.Label label5;

		// Token: 0x040022B5 RID: 8885
		private global::MaskedTextBox.MaskedTextBox txtSotien;

		// Token: 0x040022B6 RID: 8886
		private global::Janus.Windows.CalendarCombo.CalendarCombo dtpNgaythu;

		// Token: 0x040022B7 RID: 8887
		private global::Janus.Windows.EditControls.UIButton cmdxoa;

		// Token: 0x040022B8 RID: 8888
		private global::Janus.Windows.EditControls.UIButton cmdGhi;

		// Token: 0x040022B9 RID: 8889
		private global::Janus.Windows.EditControls.UIButton cmdIn;

		// Token: 0x040022BA RID: 8890
		private global::Janus.Windows.EditControls.UIButton cmdHuy;

		// Token: 0x040022BB RID: 8891
		private global::Janus.Windows.GridEX.EditControls.EditBox txtID;

		// Token: 0x040022BC RID: 8892
		private global::Janus.Windows.GridEX.GridEX grdTamung;

		// Token: 0x040022BD RID: 8893
		private global::System.Windows.Forms.Label lblTongtien;

		// Token: 0x040022BE RID: 8894
		private global::System.Windows.Forms.Label label7;

		// Token: 0x040022BF RID: 8895
		private global::Janus.Windows.GridEX.GridEX grdList;

		// Token: 0x040022C0 RID: 8896
		private global::System.Windows.Forms.CheckBox chkSaveAndPrint;

		// Token: 0x040022C1 RID: 8897
		private global::Janus.Windows.EditControls.UIButton cmdTimKiem;

		// Token: 0x040022C2 RID: 8898
		private global::Janus.Windows.EditControls.UIButton cmdConfig;

		// Token: 0x040022C3 RID: 8899
		private global::System.Windows.Forms.CheckBox chkPrintPreview;
	}
}
