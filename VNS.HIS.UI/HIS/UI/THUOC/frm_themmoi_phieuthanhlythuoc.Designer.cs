namespace VNS.HIS.UI.THUOC
{
	// Token: 0x02000098 RID: 152
	public partial class frm_themmoi_phieuthanhlythuoc : global::System.Windows.Forms.Form
	{
		// Token: 0x06000B6F RID: 2927 RVA: 0x001701D4 File Offset: 0x0016E3D4
		protected override void Dispose(bool disposing)
		{
			if (disposing && this.components != null)
			{
				this.components.Dispose();
			}
			base.Dispose(disposing);
		}

		// Token: 0x06000B70 RID: 2928 RVA: 0x0017020C File Offset: 0x0016E40C
		private void InitializeComponent()
		{
			this.components = new global::System.ComponentModel.Container();
			global::System.ComponentModel.ComponentResourceManager componentResourceManager = new global::System.ComponentModel.ComponentResourceManager(typeof(global::VNS.HIS.UI.THUOC.frm_themmoi_phieuthanhlythuoc));
			global::Janus.Windows.GridEX.GridEXLayout gridEXLayout = new global::Janus.Windows.GridEX.GridEXLayout();
			global::Janus.Windows.GridEX.GridEXLayout gridEXLayout2 = new global::Janus.Windows.GridEX.GridEXLayout();
			this.grpControl = new global::Janus.Windows.EditControls.UIGroupBox();
			this.label15 = new global::System.Windows.Forms.Label();
			this.label14 = new global::System.Windows.Forms.Label();
			this.dtpTo = new global::System.Windows.Forms.DateTimePicker();
			this.label12 = new global::System.Windows.Forms.Label();
			this.dtpFrom = new global::System.Windows.Forms.DateTimePicker();
			this.txtHoidong = new global::RicherTextBox.RicherTextBox();
			this.txtDongia = new global::MaskedTextBox.MaskedTextBox();
			this.label11 = new global::System.Windows.Forms.Label();
			this.lblMsg = new global::System.Windows.Forms.Label();
			this.cmdAddDetail = new global::Janus.Windows.EditControls.UIButton();
			this.groupBox1 = new global::System.Windows.Forms.GroupBox();
			this.txtSoluongdutru = new global::MaskedTextBox.MaskedTextBox();
			this.label10 = new global::System.Windows.Forms.Label();
			this.txtLydohuy = new global::VNS.HIS.UCs.AutoCompleteTextbox_Danhmucchung();
			this.label6 = new global::System.Windows.Forms.Label();
			this.txtMotathem = new global::Janus.Windows.GridEX.EditControls.EditBox();
			this.label7 = new global::System.Windows.Forms.Label();
			this.label4 = new global::System.Windows.Forms.Label();
			this.label13 = new global::System.Windows.Forms.Label();
			this.cboNhanVien = new global::Janus.Windows.EditControls.UIComboBox();
			this.txtthuoc = new global::VNS.HIS.UCs.AutoCompleteTextbox_Thuoc();
			this.cmdThemnguoinhuy = new global::Janus.Windows.EditControls.UIButton();
			this.txtDiadiem = new global::VNS.HIS.UCs.AutoCompleteTextbox_Danhmucchung();
			this.label8 = new global::System.Windows.Forms.Label();
			this.label5 = new global::System.Windows.Forms.Label();
			this.cboKhohuy = new global::Janus.Windows.EditControls.UIComboBox();
			this.txtIDPhieuNhapKho = new global::Janus.Windows.GridEX.EditControls.EditBox();
			this.label3 = new global::System.Windows.Forms.Label();
			this.dtNgayNhap = new global::System.Windows.Forms.DateTimePicker();
			this.label1 = new global::System.Windows.Forms.Label();
			this.txtMaPhieu = new global::Janus.Windows.GridEX.EditControls.EditBox();
			this.splitContainer1 = new global::System.Windows.Forms.SplitContainer();
			this.uiGroupBox1 = new global::Janus.Windows.EditControls.UIGroupBox();
			this.grdKhoXuat = new global::Janus.Windows.GridEX.GridEX();
			this.panel2 = new global::System.Windows.Forms.Panel();
			this.cmdPrevius = new global::Janus.Windows.EditControls.UIButton();
			this.cmdNext = new global::Janus.Windows.EditControls.UIButton();
			this.uiGroupBox4 = new global::Janus.Windows.EditControls.UIGroupBox();
			this.grdPhieuXuatChiTiet = new global::Janus.Windows.GridEX.GridEX();
			this.panel1 = new global::System.Windows.Forms.Panel();
			this.cmdInPhieuNhap = new global::Janus.Windows.EditControls.UIButton();
			this.cmdSave = new global::Janus.Windows.EditControls.UIButton();
			this.cmdExit = new global::Janus.Windows.EditControls.UIButton();
			this.toolTip1 = new global::System.Windows.Forms.ToolTip(this.components);
			((global::System.ComponentModel.ISupportInitialize)this.grpControl).BeginInit();
			this.grpControl.SuspendLayout();
			((global::System.ComponentModel.ISupportInitialize)this.splitContainer1).BeginInit();
			this.splitContainer1.Panel1.SuspendLayout();
			this.splitContainer1.Panel2.SuspendLayout();
			this.splitContainer1.SuspendLayout();
			((global::System.ComponentModel.ISupportInitialize)this.uiGroupBox1).BeginInit();
			this.uiGroupBox1.SuspendLayout();
			((global::System.ComponentModel.ISupportInitialize)this.grdKhoXuat).BeginInit();
			this.panel2.SuspendLayout();
			((global::System.ComponentModel.ISupportInitialize)this.uiGroupBox4).BeginInit();
			this.uiGroupBox4.SuspendLayout();
			((global::System.ComponentModel.ISupportInitialize)this.grdPhieuXuatChiTiet).BeginInit();
			this.panel1.SuspendLayout();
			base.SuspendLayout();
			this.grpControl.BackColor = global::System.Drawing.SystemColors.Control;
			this.grpControl.Controls.Add(this.label15);
			this.grpControl.Controls.Add(this.label14);
			this.grpControl.Controls.Add(this.dtpTo);
			this.grpControl.Controls.Add(this.label12);
			this.grpControl.Controls.Add(this.dtpFrom);
			this.grpControl.Controls.Add(this.txtHoidong);
			this.grpControl.Controls.Add(this.txtDongia);
			this.grpControl.Controls.Add(this.label11);
			this.grpControl.Controls.Add(this.lblMsg);
			this.grpControl.Controls.Add(this.cmdAddDetail);
			this.grpControl.Controls.Add(this.groupBox1);
			this.grpControl.Controls.Add(this.txtSoluongdutru);
			this.grpControl.Controls.Add(this.label10);
			this.grpControl.Controls.Add(this.txtLydohuy);
			this.grpControl.Controls.Add(this.label6);
			this.grpControl.Controls.Add(this.txtMotathem);
			this.grpControl.Controls.Add(this.label7);
			this.grpControl.Controls.Add(this.label4);
			this.grpControl.Controls.Add(this.label13);
			this.grpControl.Controls.Add(this.cboNhanVien);
			this.grpControl.Controls.Add(this.txtthuoc);
			this.grpControl.Controls.Add(this.cmdThemnguoinhuy);
			this.grpControl.Controls.Add(this.txtDiadiem);
			this.grpControl.Controls.Add(this.label8);
			this.grpControl.Controls.Add(this.label5);
			this.grpControl.Controls.Add(this.cboKhohuy);
			this.grpControl.Controls.Add(this.txtIDPhieuNhapKho);
			this.grpControl.Controls.Add(this.label3);
			this.grpControl.Controls.Add(this.dtNgayNhap);
			this.grpControl.Controls.Add(this.label1);
			this.grpControl.Controls.Add(this.txtMaPhieu);
			this.grpControl.Dock = global::System.Windows.Forms.DockStyle.Top;
			this.grpControl.Font = new global::System.Drawing.Font("Arial", 9.75f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.grpControl.Location = new global::System.Drawing.Point(0, 0);
			this.grpControl.Name = "grpControl";
			this.grpControl.Size = new global::System.Drawing.Size(1008, 305);
			this.grpControl.TabIndex = 1;
			this.grpControl.Text = "Thông tin phiếu thanh lý";
			this.label15.Font = new global::System.Drawing.Font("Arial", 9f);
			this.label15.ForeColor = global::System.Drawing.Color.FromArgb(192, 0, 0);
			this.label15.Location = new global::System.Drawing.Point(0, 212);
			this.label15.Name = "label15";
			this.label15.Size = new global::System.Drawing.Size(86, 20);
			this.label15.TabIndex = 490;
			this.label15.Text = "Ý kiến đề xuất";
			this.label15.TextAlign = global::System.Drawing.ContentAlignment.MiddleRight;
			this.label14.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.label14.ForeColor = global::System.Drawing.Color.FromArgb(192, 0, 0);
			this.label14.Location = new global::System.Drawing.Point(708, 100);
			this.label14.Name = "label14";
			this.label14.Size = new global::System.Drawing.Size(87, 20);
			this.label14.TabIndex = 489;
			this.label14.Text = "đến:";
			this.label14.TextAlign = global::System.Drawing.ContentAlignment.MiddleRight;
			this.dtpTo.CustomFormat = "dd/MM/yyyy HH:mm:ss";
			this.dtpTo.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.dtpTo.Format = global::System.Windows.Forms.DateTimePickerFormat.Custom;
			this.dtpTo.Location = new global::System.Drawing.Point(801, 100);
			this.dtpTo.Name = "dtpTo";
			this.dtpTo.Size = new global::System.Drawing.Size(160, 21);
			this.dtpTo.TabIndex = 6;
			this.label12.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.label12.ForeColor = global::System.Drawing.Color.FromArgb(192, 0, 0);
			this.label12.Location = new global::System.Drawing.Point(708, 73);
			this.label12.Name = "label12";
			this.label12.Size = new global::System.Drawing.Size(87, 20);
			this.label12.TabIndex = 487;
			this.label12.Text = "Thời gian từ:";
			this.label12.TextAlign = global::System.Drawing.ContentAlignment.MiddleRight;
			this.dtpFrom.CustomFormat = "dd/MM/yyyy HH:mm:ss";
			this.dtpFrom.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.dtpFrom.Format = global::System.Windows.Forms.DateTimePickerFormat.Custom;
			this.dtpFrom.Location = new global::System.Drawing.Point(801, 73);
			this.dtpFrom.Name = "dtpFrom";
			this.dtpFrom.Size = new global::System.Drawing.Size(160, 21);
			this.dtpFrom.TabIndex = 5;
			this.txtHoidong._AcceptsTab = true;
			this.txtHoidong._Multiline = true;
			this.txtHoidong._Readonly = false;
			this.txtHoidong.AlignCenterVisible = true;
			this.txtHoidong.AlignLeftVisible = true;
			this.txtHoidong.AlignRightVisible = true;
			this.txtHoidong.BoldVisible = true;
			this.txtHoidong.BorderStyle = global::System.Windows.Forms.BorderStyle.FixedSingle;
			this.txtHoidong.BulletsVisible = true;
			this.txtHoidong.ChooseFontVisible = true;
			this.txtHoidong.FindReplaceVisible = false;
			this.txtHoidong.FontColorVisible = true;
			this.txtHoidong.FontFamilyVisible = true;
			this.txtHoidong.FontSizeVisible = true;
			this.txtHoidong.GroupAlignmentVisible = true;
			this.txtHoidong.GroupBoldUnderlineItalicVisible = true;
			this.txtHoidong.GroupFontColorVisible = true;
			this.txtHoidong.GroupFontNameAndSizeVisible = true;
			this.txtHoidong.GroupIndentationAndBulletsVisible = true;
			this.txtHoidong.GroupInsertVisible = true;
			this.txtHoidong.GroupSaveAndLoadVisible = true;
			this.txtHoidong.GroupZoomVisible = false;
			this.txtHoidong.INDENT = 10;
			this.txtHoidong.IndentVisible = true;
			this.txtHoidong.InsertPictureVisible = true;
			this.txtHoidong.ItalicVisible = true;
			this.txtHoidong.LoadVisible = true;
			this.txtHoidong.Location = new global::System.Drawing.Point(88, 73);
			this.txtHoidong.Margin = new global::System.Windows.Forms.Padding(3, 7, 3, 7);
			this.txtHoidong.Name = "txtHoidong";
			this.txtHoidong.OutdentVisible = true;
			this.txtHoidong.Rtf = "{\\rtf1\\ansi\\ansicpg1252\\deff0\\deflang1033{\\fonttbl{\\f0\\fnil\\fcharset204 Microsoft Sans Serif;}}\r\n\\viewkind4\\uc1\\pard\\f0\\fs18\\par\r\n}\r\n";
			this.txtHoidong.SaveVisible = true;
			this.txtHoidong.SeparatorAlignVisible = true;
			this.txtHoidong.SeparatorBoldUnderlineItalicVisible = true;
			this.txtHoidong.SeparatorFontColorVisible = true;
			this.txtHoidong.SeparatorFontVisible = true;
			this.txtHoidong.SeparatorIndentAndBulletsVisible = true;
			this.txtHoidong.SeparatorInsertVisible = true;
			this.txtHoidong.SeparatorSaveLoadVisible = true;
			this.txtHoidong.Size = new global::System.Drawing.Size(615, 129);
			this.txtHoidong.TabIndex = 4;
			this.txtHoidong.ToolStripVisible = true;
			this.txtHoidong.UnderlineVisible = true;
			this.txtHoidong.WordWrapVisible = true;
			this.txtHoidong.ZoomFactorTextVisible = false;
			this.txtHoidong.ZoomInVisible = false;
			this.txtHoidong.ZoomOutVisible = false;
			this.txtDongia.BorderStyle = global::System.Windows.Forms.BorderStyle.FixedSingle;
			this.txtDongia.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Bold, global::System.Drawing.GraphicsUnit.Point, 0);
			this.txtDongia.Location = new global::System.Drawing.Point(559, 255);
			this.txtDongia.Masked = global::MaskedTextBox.Mask.Digit;
			this.txtDongia.Name = "txtDongia";
			this.txtDongia.Size = new global::System.Drawing.Size(92, 21);
			this.txtDongia.TabIndex = 10;
			this.txtDongia.TextAlign = global::System.Windows.Forms.HorizontalAlignment.Center;
			this.label11.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.label11.ForeColor = global::System.Drawing.Color.FromArgb(192, 0, 0);
			this.label11.Location = new global::System.Drawing.Point(480, 257);
			this.label11.Name = "label11";
			this.label11.Size = new global::System.Drawing.Size(76, 20);
			this.label11.TabIndex = 484;
			this.label11.Text = "Giá. thanh lý";
			this.label11.TextAlign = global::System.Drawing.ContentAlignment.MiddleRight;
			this.lblMsg.Dock = global::System.Windows.Forms.DockStyle.Bottom;
			this.lblMsg.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.lblMsg.Location = new global::System.Drawing.Point(3, 282);
			this.lblMsg.Name = "lblMsg";
			this.lblMsg.Size = new global::System.Drawing.Size(1002, 20);
			this.lblMsg.TabIndex = 482;
			this.lblMsg.TextAlign = global::System.Drawing.ContentAlignment.MiddleCenter;
			this.cmdAddDetail.Enabled = false;
			this.cmdAddDetail.Image = (global::System.Drawing.Image)componentResourceManager.GetObject("cmdAddDetail.Image");
			this.cmdAddDetail.ImageSize = new global::System.Drawing.Size(24, 24);
			this.cmdAddDetail.Location = new global::System.Drawing.Point(931, 248);
			this.cmdAddDetail.Name = "cmdAddDetail";
			this.cmdAddDetail.Size = new global::System.Drawing.Size(43, 30);
			this.cmdAddDetail.TabIndex = 12;
			this.toolTip1.SetToolTip(this.cmdAddDetail, "Nhấn vào đây để thực hiện chuyển thuốc");
			this.groupBox1.Anchor = (global::System.Windows.Forms.AnchorStyles.Top | global::System.Windows.Forms.AnchorStyles.Left | global::System.Windows.Forms.AnchorStyles.Right);
			this.groupBox1.Location = new global::System.Drawing.Point(6, 239);
			this.groupBox1.Name = "groupBox1";
			this.groupBox1.Size = new global::System.Drawing.Size(1020, 2);
			this.groupBox1.TabIndex = 481;
			this.groupBox1.TabStop = false;
			this.groupBox1.Text = "groupBox1";
			this.txtSoluongdutru.BorderStyle = global::System.Windows.Forms.BorderStyle.FixedSingle;
			this.txtSoluongdutru.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Bold, global::System.Drawing.GraphicsUnit.Point, 0);
			this.txtSoluongdutru.Location = new global::System.Drawing.Point(393, 255);
			this.txtSoluongdutru.Masked = global::MaskedTextBox.Mask.Digit;
			this.txtSoluongdutru.Name = "txtSoluongdutru";
			this.txtSoluongdutru.Size = new global::System.Drawing.Size(81, 21);
			this.txtSoluongdutru.TabIndex = 9;
			this.txtSoluongdutru.TextAlign = global::System.Windows.Forms.HorizontalAlignment.Center;
			this.label10.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.label10.ForeColor = global::System.Drawing.Color.FromArgb(192, 0, 0);
			this.label10.Location = new global::System.Drawing.Point(323, 257);
			this.label10.Name = "label10";
			this.label10.Size = new global::System.Drawing.Size(65, 20);
			this.label10.TabIndex = 66;
			this.label10.Text = "Số lượng:";
			this.label10.TextAlign = global::System.Drawing.ContentAlignment.MiddleRight;
			this.txtLydohuy._backcolor = global::System.Drawing.SystemColors.Control;
			this.txtLydohuy._Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Bold, global::System.Drawing.GraphicsUnit.Point, 0);
			this.txtLydohuy._TextAlign = global::System.Windows.Forms.HorizontalAlignment.Left;
			this.txtLydohuy.AutoCompleteList = (global::System.Collections.Generic.List<string>)componentResourceManager.GetObject("txtLydohuy.AutoCompleteList");
			this.txtLydohuy.BorderStyle = global::System.Windows.Forms.BorderStyle.FixedSingle;
			this.txtLydohuy.CaseSensitive = false;
			this.txtLydohuy.CompareNoID = true;
			this.txtLydohuy.DefaultCode = "-1";
			this.txtLydohuy.DefaultID = "-1";
			this.txtLydohuy.Drug_ID = null;
			this.txtLydohuy.ExtraWidth = 0;
			this.txtLydohuy.FillValueAfterSelect = false;
			this.txtLydohuy.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.txtLydohuy.LOAI_DANHMUC = "LYDOTHANHLY";
			this.txtLydohuy.Location = new global::System.Drawing.Point(708, 255);
			this.txtLydohuy.MaxHeight = 300;
			this.txtLydohuy.MinTypedCharacters = 2;
			this.txtLydohuy.MyCode = "-1";
			this.txtLydohuy.MyID = "-1";
			this.txtLydohuy.Name = "txtLydohuy";
			this.txtLydohuy.RaiseEvent = false;
			this.txtLydohuy.RaiseEventEnter = false;
			this.txtLydohuy.RaiseEventEnterWhenEmpty = false;
			this.txtLydohuy.SelectedIndex = -1;
			this.txtLydohuy.Size = new global::System.Drawing.Size(217, 21);
			this.txtLydohuy.splitChar = '@';
			this.txtLydohuy.splitCharIDAndCode = '#';
			this.txtLydohuy.TabIndex = 11;
			this.txtLydohuy.TakeCode = false;
			this.txtLydohuy.txtMyCode = null;
			this.txtLydohuy.txtMyCode_Edit = null;
			this.txtLydohuy.txtMyID = null;
			this.txtLydohuy.txtMyID_Edit = null;
			this.txtLydohuy.txtMyName = null;
			this.txtLydohuy.txtMyName_Edit = null;
			this.txtLydohuy.txtNext = null;
			this.label6.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.label6.ForeColor = global::System.Drawing.Color.FromArgb(192, 0, 0);
			this.label6.Location = new global::System.Drawing.Point(637, 254);
			this.label6.Name = "label6";
			this.label6.Size = new global::System.Drawing.Size(65, 20);
			this.label6.TabIndex = 64;
			this.label6.Text = "Ghi chú";
			this.label6.TextAlign = global::System.Drawing.ContentAlignment.MiddleRight;
			this.txtMotathem.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.txtMotathem.Location = new global::System.Drawing.Point(88, 212);
			this.txtMotathem.Name = "txtMotathem";
			this.txtMotathem.Size = new global::System.Drawing.Size(889, 21);
			this.txtMotathem.TabIndex = 7;
			this.label7.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.label7.ForeColor = global::System.Drawing.Color.FromArgb(192, 0, 0);
			this.label7.Location = new global::System.Drawing.Point(9, 256);
			this.label7.Name = "label7";
			this.label7.Size = new global::System.Drawing.Size(65, 20);
			this.label7.TabIndex = 65;
			this.label7.Text = "Tên thuốc:";
			this.label7.TextAlign = global::System.Drawing.ContentAlignment.MiddleRight;
			this.label4.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Bold, global::System.Drawing.GraphicsUnit.Point, 0);
			this.label4.ForeColor = global::System.Drawing.Color.FromArgb(192, 0, 0);
			this.label4.Location = new global::System.Drawing.Point(5, 73);
			this.label4.Name = "label4";
			this.label4.Size = new global::System.Drawing.Size(77, 48);
			this.label4.TabIndex = 479;
			this.label4.Text = "Hội đồng thanh lý";
			this.label4.TextAlign = global::System.Drawing.ContentAlignment.MiddleRight;
			this.label13.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.label13.Location = new global::System.Drawing.Point(381, 20);
			this.label13.Name = "label13";
			this.label13.Size = new global::System.Drawing.Size(73, 20);
			this.label13.TabIndex = 478;
			this.label13.Text = "Người lập:";
			this.label13.TextAlign = global::System.Drawing.ContentAlignment.MiddleRight;
			this.cboNhanVien.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.cboNhanVien.Location = new global::System.Drawing.Point(460, 20);
			this.cboNhanVien.Name = "cboNhanVien";
			this.cboNhanVien.Size = new global::System.Drawing.Size(243, 21);
			this.cboNhanVien.TabIndex = 0;
			this.cboNhanVien.Text = "Người lập";
			this.txtthuoc._backcolor = global::System.Drawing.SystemColors.Control;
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
			this.txtthuoc.FillValueAfterSelect = true;
			this.txtthuoc.Font = new global::System.Drawing.Font("Arial", 9f);
			this.txtthuoc.GridView = false;
			this.txtthuoc.Location = new global::System.Drawing.Point(85, 255);
			this.txtthuoc.MaxHeight = 300;
			this.txtthuoc.MinTypedCharacters = 2;
			this.txtthuoc.MyCode = "-1";
			this.txtthuoc.MyID = "-1";
			this.txtthuoc.Name = "txtthuoc";
			this.txtthuoc.RaiseEvent = true;
			this.txtthuoc.RaiseEventEnter = true;
			this.txtthuoc.RaiseEventEnterWhenEmpty = true;
			this.txtthuoc.SelectedIndex = -1;
			this.txtthuoc.Size = new global::System.Drawing.Size(233, 21);
			this.txtthuoc.splitChar = '@';
			this.txtthuoc.splitCharIDAndCode = '#';
			this.txtthuoc.TabIndex = 8;
			this.txtthuoc.txtMyCode = null;
			this.txtthuoc.txtMyCode_Edit = null;
			this.txtthuoc.txtMyID = null;
			this.txtthuoc.txtMyID_Edit = null;
			this.txtthuoc.txtMyName = null;
			this.txtthuoc.txtMyName_Edit = null;
			this.txtthuoc.txtNext = null;
			this.cmdThemnguoinhuy.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.cmdThemnguoinhuy.Image = (global::System.Drawing.Image)componentResourceManager.GetObject("cmdThemnguoinhuy.Image");
			this.cmdThemnguoinhuy.Location = new global::System.Drawing.Point(967, 45);
			this.cmdThemnguoinhuy.Name = "cmdThemnguoinhuy";
			this.cmdThemnguoinhuy.Size = new global::System.Drawing.Size(29, 21);
			this.cmdThemnguoinhuy.TabIndex = 8;
			this.cmdThemnguoinhuy.TabStop = false;
			this.toolTip1.SetToolTip(this.cmdThemnguoinhuy, "Nhấn vào đây để thêm hoặc sửa đơn vị tính");
			this.txtDiadiem._backcolor = global::System.Drawing.SystemColors.Control;
			this.txtDiadiem._Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Bold, global::System.Drawing.GraphicsUnit.Point, 0);
			this.txtDiadiem._TextAlign = global::System.Windows.Forms.HorizontalAlignment.Left;
			this.txtDiadiem.AutoCompleteList = (global::System.Collections.Generic.List<string>)componentResourceManager.GetObject("txtDiadiem.AutoCompleteList");
			this.txtDiadiem.BorderStyle = global::System.Windows.Forms.BorderStyle.FixedSingle;
			this.txtDiadiem.CaseSensitive = false;
			this.txtDiadiem.CompareNoID = true;
			this.txtDiadiem.DefaultCode = "\"\"";
			this.txtDiadiem.DefaultID = "-1";
			this.txtDiadiem.Drug_ID = null;
			this.txtDiadiem.ExtraWidth = 0;
			this.txtDiadiem.FillValueAfterSelect = false;
			this.txtDiadiem.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.txtDiadiem.LOAI_DANHMUC = "DIADIEMTHANHLY";
			this.txtDiadiem.Location = new global::System.Drawing.Point(460, 45);
			this.txtDiadiem.MaxHeight = 300;
			this.txtDiadiem.MinTypedCharacters = 2;
			this.txtDiadiem.MyCode = "-1";
			this.txtDiadiem.MyID = "-1";
			this.txtDiadiem.Name = "txtDiadiem";
			this.txtDiadiem.RaiseEvent = false;
			this.txtDiadiem.RaiseEventEnter = false;
			this.txtDiadiem.RaiseEventEnterWhenEmpty = false;
			this.txtDiadiem.SelectedIndex = -1;
			this.txtDiadiem.Size = new global::System.Drawing.Size(501, 21);
			this.txtDiadiem.splitChar = '@';
			this.txtDiadiem.splitCharIDAndCode = '#';
			this.txtDiadiem.TabIndex = 3;
			this.txtDiadiem.TakeCode = false;
			this.txtDiadiem.txtMyCode = null;
			this.txtDiadiem.txtMyCode_Edit = null;
			this.txtDiadiem.txtMyID = null;
			this.txtDiadiem.txtMyID_Edit = null;
			this.txtDiadiem.txtMyName = null;
			this.txtDiadiem.txtMyName_Edit = null;
			this.txtDiadiem.txtNext = null;
			this.label8.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.label8.ForeColor = global::System.Drawing.Color.FromArgb(192, 0, 0);
			this.label8.Location = new global::System.Drawing.Point(344, 46);
			this.label8.Name = "label8";
			this.label8.Size = new global::System.Drawing.Size(110, 20);
			this.label8.TabIndex = 470;
			this.label8.Text = "Địa điểm thanh lý:";
			this.label8.TextAlign = global::System.Drawing.ContentAlignment.MiddleRight;
			this.label5.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Bold, global::System.Drawing.GraphicsUnit.Point, 0);
			this.label5.ForeColor = global::System.Drawing.Color.FromArgb(192, 0, 0);
			this.label5.Location = new global::System.Drawing.Point(9, 46);
			this.label5.Name = "label5";
			this.label5.Size = new global::System.Drawing.Size(77, 20);
			this.label5.TabIndex = 46;
			this.label5.Text = "Kho thanh lý";
			this.label5.TextAlign = global::System.Drawing.ContentAlignment.MiddleRight;
			this.cboKhohuy.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.cboKhohuy.Location = new global::System.Drawing.Point(88, 45);
			this.cboKhohuy.MaxDropDownItems = 15;
			this.cboKhohuy.Name = "cboKhohuy";
			this.cboKhohuy.Size = new global::System.Drawing.Size(250, 21);
			this.cboKhohuy.TabIndex = 2;
			this.cboKhohuy.Text = "Kho thanh lý";
			this.txtIDPhieuNhapKho.Enabled = false;
			this.txtIDPhieuNhapKho.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.txtIDPhieuNhapKho.Location = new global::System.Drawing.Point(88, 20);
			this.txtIDPhieuNhapKho.Name = "txtIDPhieuNhapKho";
			this.txtIDPhieuNhapKho.Size = new global::System.Drawing.Size(57, 21);
			this.txtIDPhieuNhapKho.TabIndex = 0;
			this.txtIDPhieuNhapKho.TabStop = false;
			this.label3.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.label3.ForeColor = global::System.Drawing.Color.FromArgb(192, 0, 0);
			this.label3.Location = new global::System.Drawing.Point(708, 21);
			this.label3.Name = "label3";
			this.label3.Size = new global::System.Drawing.Size(87, 20);
			this.label3.TabIndex = 31;
			this.label3.Text = "Ngày lập:";
			this.label3.TextAlign = global::System.Drawing.ContentAlignment.MiddleRight;
			this.dtNgayNhap.CustomFormat = "dd/MM/yyyy HH:mm:ss";
			this.dtNgayNhap.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.dtNgayNhap.Format = global::System.Windows.Forms.DateTimePickerFormat.Custom;
			this.dtNgayNhap.Location = new global::System.Drawing.Point(801, 21);
			this.dtNgayNhap.Name = "dtNgayNhap";
			this.dtNgayNhap.Size = new global::System.Drawing.Size(160, 21);
			this.dtNgayNhap.TabIndex = 1;
			this.label1.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.label1.Location = new global::System.Drawing.Point(9, 20);
			this.label1.Name = "label1";
			this.label1.Size = new global::System.Drawing.Size(73, 20);
			this.label1.TabIndex = 25;
			this.label1.Text = "Mã phiếu:";
			this.label1.TextAlign = global::System.Drawing.ContentAlignment.MiddleRight;
			this.txtMaPhieu.Enabled = false;
			this.txtMaPhieu.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.txtMaPhieu.Location = new global::System.Drawing.Point(146, 20);
			this.txtMaPhieu.Name = "txtMaPhieu";
			this.txtMaPhieu.Size = new global::System.Drawing.Size(192, 21);
			this.txtMaPhieu.TabIndex = 1;
			this.txtMaPhieu.TabStop = false;
			this.txtMaPhieu.Text = "Tự sinh.....";
			this.splitContainer1.Dock = global::System.Windows.Forms.DockStyle.Fill;
			this.splitContainer1.Location = new global::System.Drawing.Point(0, 305);
			this.splitContainer1.Name = "splitContainer1";
			this.splitContainer1.Panel1.Controls.Add(this.uiGroupBox1);
			this.splitContainer1.Panel1.Controls.Add(this.panel2);
			this.splitContainer1.Panel2.Controls.Add(this.uiGroupBox4);
			this.splitContainer1.Panel2.Controls.Add(this.panel1);
			this.splitContainer1.Size = new global::System.Drawing.Size(1008, 377);
			this.splitContainer1.SplitterDistance = 568;
			this.splitContainer1.TabIndex = 69;
			this.uiGroupBox1.Controls.Add(this.grdKhoXuat);
			this.uiGroupBox1.Dock = global::System.Windows.Forms.DockStyle.Fill;
			this.uiGroupBox1.Font = new global::System.Drawing.Font("Arial", 9.75f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.uiGroupBox1.Location = new global::System.Drawing.Point(0, 0);
			this.uiGroupBox1.Name = "uiGroupBox1";
			this.uiGroupBox1.Size = new global::System.Drawing.Size(518, 377);
			this.uiGroupBox1.TabIndex = 1;
			this.uiGroupBox1.Text = "Danh sách thuốc trong kho thanh lý";
			this.grdKhoXuat.CellSelectionMode = global::Janus.Windows.GridEX.CellSelectionMode.SingleCell;
			gridEXLayout.LayoutString = componentResourceManager.GetString("grdKhoXuat_DesignTimeLayout.LayoutString");
			this.grdKhoXuat.DesignTimeLayout = gridEXLayout;
			this.grdKhoXuat.Dock = global::System.Windows.Forms.DockStyle.Fill;
			this.grdKhoXuat.DynamicFiltering = true;
			this.grdKhoXuat.FilterMode = global::Janus.Windows.GridEX.FilterMode.Automatic;
			this.grdKhoXuat.FilterRowFormatStyle.BackColor = global::System.Drawing.Color.FromArgb(192, 255, 192);
			this.grdKhoXuat.FilterRowUpdateMode = global::Janus.Windows.GridEX.FilterRowUpdateMode.WhenValueChanges;
			this.grdKhoXuat.FlatBorderColor = global::System.Drawing.Color.FromArgb(255, 128, 0);
			this.grdKhoXuat.FocusCellFormatStyle.BackColor = global::System.Drawing.Color.FromArgb(255, 128, 0);
			this.grdKhoXuat.FocusCellFormatStyle.FontBold = global::Janus.Windows.GridEX.TriState.True;
			this.grdKhoXuat.FocusStyle = global::Janus.Windows.GridEX.FocusStyle.Solid;
			this.grdKhoXuat.Font = new global::System.Drawing.Font("Arial", 9f);
			this.grdKhoXuat.FrozenColumns = 2;
			this.grdKhoXuat.GroupByBoxVisible = false;
			this.grdKhoXuat.GroupTotals = global::Janus.Windows.GridEX.GroupTotals.Always;
			this.grdKhoXuat.HideSelection = global::Janus.Windows.GridEX.HideSelection.Highlight;
			this.grdKhoXuat.Location = new global::System.Drawing.Point(3, 18);
			this.grdKhoXuat.Name = "grdKhoXuat";
			this.grdKhoXuat.RecordNavigator = true;
			this.grdKhoXuat.RowHeaders = global::Janus.Windows.GridEX.InheritableBoolean.True;
			this.grdKhoXuat.Size = new global::System.Drawing.Size(512, 356);
			this.grdKhoXuat.TabIndex = 2;
			this.toolTip1.SetToolTip(this.grdKhoXuat, "Nếu chọn nhập trên lưới thì sau khi nhập xong có thể nhấn tổ hợp phím Ctrl+Enter để chuyển thuốc hủy sang lưới chi tiết");
			this.grdKhoXuat.TotalRow = global::Janus.Windows.GridEX.InheritableBoolean.True;
			this.grdKhoXuat.TotalRowPosition = global::Janus.Windows.GridEX.TotalRowPosition.BottomFixed;
			this.grdKhoXuat.VisualStyle = global::Janus.Windows.GridEX.VisualStyle.VS2005;
			this.panel2.Controls.Add(this.cmdPrevius);
			this.panel2.Controls.Add(this.cmdNext);
			this.panel2.Dock = global::System.Windows.Forms.DockStyle.Right;
			this.panel2.Location = new global::System.Drawing.Point(518, 0);
			this.panel2.Name = "panel2";
			this.panel2.Size = new global::System.Drawing.Size(50, 377);
			this.panel2.TabIndex = 0;
			this.cmdPrevius.Anchor = (global::System.Windows.Forms.AnchorStyles.Top | global::System.Windows.Forms.AnchorStyles.Left | global::System.Windows.Forms.AnchorStyles.Right);
			this.cmdPrevius.Image = (global::System.Drawing.Image)componentResourceManager.GetObject("cmdPrevius.Image");
			this.cmdPrevius.ImageSize = new global::System.Drawing.Size(32, 32);
			this.cmdPrevius.Location = new global::System.Drawing.Point(5, 202);
			this.cmdPrevius.Name = "cmdPrevius";
			this.cmdPrevius.Size = new global::System.Drawing.Size(39, 101);
			this.cmdPrevius.TabIndex = 17;
			this.cmdPrevius.TabStop = false;
			this.toolTip1.SetToolTip(this.cmdPrevius, "Nhấn nút này khi cần hủy chuyển các thuốc được chọn trên lưới bên tay phải( phím tắt Ctrl+Delete)");
			this.cmdNext.Anchor = (global::System.Windows.Forms.AnchorStyles.Top | global::System.Windows.Forms.AnchorStyles.Left | global::System.Windows.Forms.AnchorStyles.Right);
			this.cmdNext.Image = (global::System.Drawing.Image)componentResourceManager.GetObject("cmdNext.Image");
			this.cmdNext.ImageSize = new global::System.Drawing.Size(32, 32);
			this.cmdNext.Location = new global::System.Drawing.Point(5, 102);
			this.cmdNext.Name = "cmdNext";
			this.cmdNext.Size = new global::System.Drawing.Size(39, 94);
			this.cmdNext.TabIndex = 16;
			this.cmdNext.TabStop = false;
			this.toolTip1.SetToolTip(this.cmdNext, "Sau khi nhập số lượng thuốc cần hủy thì nhấn nút này để chuyển sang phần chi tiết");
			this.uiGroupBox4.Controls.Add(this.grdPhieuXuatChiTiet);
			this.uiGroupBox4.Dock = global::System.Windows.Forms.DockStyle.Fill;
			this.uiGroupBox4.Font = new global::System.Drawing.Font("Arial", 9.75f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.uiGroupBox4.Location = new global::System.Drawing.Point(0, 0);
			this.uiGroupBox4.Name = "uiGroupBox4";
			this.uiGroupBox4.Size = new global::System.Drawing.Size(436, 328);
			this.uiGroupBox4.TabIndex = 69;
			this.uiGroupBox4.Text = "Chi tiết phiếu thanh lý";
			this.grdPhieuXuatChiTiet.AlternatingColors = true;
			this.grdPhieuXuatChiTiet.CellSelectionMode = global::Janus.Windows.GridEX.CellSelectionMode.SingleCell;
			gridEXLayout2.LayoutString = componentResourceManager.GetString("grdPhieuXuatChiTiet_DesignTimeLayout.LayoutString");
			this.grdPhieuXuatChiTiet.DesignTimeLayout = gridEXLayout2;
			this.grdPhieuXuatChiTiet.Dock = global::System.Windows.Forms.DockStyle.Fill;
			this.grdPhieuXuatChiTiet.DynamicFiltering = true;
			this.grdPhieuXuatChiTiet.FilterMode = global::Janus.Windows.GridEX.FilterMode.Automatic;
			this.grdPhieuXuatChiTiet.FilterRowFormatStyle.BackColor = global::System.Drawing.Color.FromArgb(192, 255, 192);
			this.grdPhieuXuatChiTiet.Font = new global::System.Drawing.Font("Arial", 9f);
			this.grdPhieuXuatChiTiet.FrozenColumns = 1;
			this.grdPhieuXuatChiTiet.GroupByBoxVisible = false;
			this.grdPhieuXuatChiTiet.GroupTotals = global::Janus.Windows.GridEX.GroupTotals.Always;
			this.grdPhieuXuatChiTiet.HideSelection = global::Janus.Windows.GridEX.HideSelection.Highlight;
			this.grdPhieuXuatChiTiet.Location = new global::System.Drawing.Point(3, 18);
			this.grdPhieuXuatChiTiet.Name = "grdPhieuXuatChiTiet";
			this.grdPhieuXuatChiTiet.RecordNavigator = true;
			this.grdPhieuXuatChiTiet.RowHeaders = global::Janus.Windows.GridEX.InheritableBoolean.True;
			this.grdPhieuXuatChiTiet.Size = new global::System.Drawing.Size(430, 307);
			this.grdPhieuXuatChiTiet.TabIndex = 0;
			this.grdPhieuXuatChiTiet.TabStop = false;
			this.grdPhieuXuatChiTiet.TotalRow = global::Janus.Windows.GridEX.InheritableBoolean.True;
			this.grdPhieuXuatChiTiet.TotalRowPosition = global::Janus.Windows.GridEX.TotalRowPosition.BottomFixed;
			this.grdPhieuXuatChiTiet.VisualStyle = global::Janus.Windows.GridEX.VisualStyle.VS2005;
			this.panel1.Controls.Add(this.cmdInPhieuNhap);
			this.panel1.Controls.Add(this.cmdSave);
			this.panel1.Controls.Add(this.cmdExit);
			this.panel1.Dock = global::System.Windows.Forms.DockStyle.Bottom;
			this.panel1.Location = new global::System.Drawing.Point(0, 328);
			this.panel1.Name = "panel1";
			this.panel1.Size = new global::System.Drawing.Size(436, 49);
			this.panel1.TabIndex = 70;
			this.cmdInPhieuNhap.Anchor = (global::System.Windows.Forms.AnchorStyles.Top | global::System.Windows.Forms.AnchorStyles.Right);
			this.cmdInPhieuNhap.Font = new global::System.Drawing.Font("Arial", 9.75f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.cmdInPhieuNhap.Image = (global::System.Drawing.Image)componentResourceManager.GetObject("cmdInPhieuNhap.Image");
			this.cmdInPhieuNhap.ImageSize = new global::System.Drawing.Size(24, 24);
			this.cmdInPhieuNhap.Location = new global::System.Drawing.Point(74, 7);
			this.cmdInPhieuNhap.Name = "cmdInPhieuNhap";
			this.cmdInPhieuNhap.Size = new global::System.Drawing.Size(127, 33);
			this.cmdInPhieuNhap.TabIndex = 14;
			this.cmdInPhieuNhap.Text = "In phiếu ";
			this.toolTip1.SetToolTip(this.cmdInPhieuNhap, "Nhấn nút này để in phiếu hủy");
			this.cmdSave.Anchor = (global::System.Windows.Forms.AnchorStyles.Top | global::System.Windows.Forms.AnchorStyles.Right);
			this.cmdSave.Font = new global::System.Drawing.Font("Arial", 9.75f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.cmdSave.Image = (global::System.Drawing.Image)componentResourceManager.GetObject("cmdSave.Image");
			this.cmdSave.ImageSize = new global::System.Drawing.Size(24, 24);
			this.cmdSave.Location = new global::System.Drawing.Point(204, 7);
			this.cmdSave.Name = "cmdSave";
			this.cmdSave.Size = new global::System.Drawing.Size(118, 33);
			this.cmdSave.TabIndex = 13;
			this.cmdSave.Text = "Ghi";
			this.toolTip1.SetToolTip(this.cmdSave, "Nhấn nút này để Ghi");
			this.cmdExit.Anchor = (global::System.Windows.Forms.AnchorStyles.Top | global::System.Windows.Forms.AnchorStyles.Right);
			this.cmdExit.Font = new global::System.Drawing.Font("Arial", 9.75f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.cmdExit.Image = (global::System.Drawing.Image)componentResourceManager.GetObject("cmdExit.Image");
			this.cmdExit.ImageSize = new global::System.Drawing.Size(24, 24);
			this.cmdExit.Location = new global::System.Drawing.Point(323, 7);
			this.cmdExit.Name = "cmdExit";
			this.cmdExit.Size = new global::System.Drawing.Size(110, 33);
			this.cmdExit.TabIndex = 15;
			this.cmdExit.TabStop = false;
			this.cmdExit.Text = "Thoát Form";
			this.toolTip1.SetToolTip(this.cmdExit, "Nhấn nút này để thoát khỏi chức năng");
			base.AutoScaleMode = global::System.Windows.Forms.AutoScaleMode.None;
			base.ClientSize = new global::System.Drawing.Size(1008, 682);
			base.Controls.Add(this.splitContainer1);
			base.Controls.Add(this.grpControl);
			base.KeyPreview = true;
			base.MaximizeBox = false;
			base.MinimizeBox = false;
			base.Name = "frm_themmoi_phieuthanhlythuoc";
			base.ShowIcon = false;
			base.StartPosition = global::System.Windows.Forms.FormStartPosition.CenterScreen;
			this.Text = "Lập biên bản thanh lý thuốc";
			((global::System.ComponentModel.ISupportInitialize)this.grpControl).EndInit();
			this.grpControl.ResumeLayout(false);
			this.grpControl.PerformLayout();
			this.splitContainer1.Panel1.ResumeLayout(false);
			this.splitContainer1.Panel2.ResumeLayout(false);
			((global::System.ComponentModel.ISupportInitialize)this.splitContainer1).EndInit();
			this.splitContainer1.ResumeLayout(false);
			((global::System.ComponentModel.ISupportInitialize)this.uiGroupBox1).EndInit();
			this.uiGroupBox1.ResumeLayout(false);
			((global::System.ComponentModel.ISupportInitialize)this.grdKhoXuat).EndInit();
			this.panel2.ResumeLayout(false);
			((global::System.ComponentModel.ISupportInitialize)this.uiGroupBox4).EndInit();
			this.uiGroupBox4.ResumeLayout(false);
			((global::System.ComponentModel.ISupportInitialize)this.grdPhieuXuatChiTiet).EndInit();
			this.panel1.ResumeLayout(false);
			base.ResumeLayout(false);
		}

		// Token: 0x040013FD RID: 5117
		private global::System.ComponentModel.IContainer components = null;

		// Token: 0x040013FE RID: 5118
		private global::Janus.Windows.EditControls.UIGroupBox grpControl;

		// Token: 0x04001400 RID: 5120
		private global::Janus.Windows.EditControls.UIComboBox cboKhohuy;

		// Token: 0x04001401 RID: 5121
		internal global::Janus.Windows.GridEX.EditControls.EditBox txtIDPhieuNhapKho;

		// Token: 0x04001403 RID: 5123
		private global::System.Windows.Forms.Label label3;

		// Token: 0x04001404 RID: 5124
		private global::System.Windows.Forms.DateTimePicker dtNgayNhap;

		// Token: 0x04001405 RID: 5125
		private global::System.Windows.Forms.Label label1;

		// Token: 0x04001406 RID: 5126
		private global::Janus.Windows.GridEX.EditControls.EditBox txtMaPhieu;

		// Token: 0x04001407 RID: 5127
		private global::System.Windows.Forms.SplitContainer splitContainer1;

		// Token: 0x04001408 RID: 5128
		private global::Janus.Windows.EditControls.UIGroupBox uiGroupBox4;

		// Token: 0x04001409 RID: 5129
		private global::Janus.Windows.GridEX.GridEX grdPhieuXuatChiTiet;

		// Token: 0x0400140A RID: 5130
		private global::System.Windows.Forms.Panel panel1;

		// Token: 0x0400140B RID: 5131
		private global::Janus.Windows.EditControls.UIButton cmdInPhieuNhap;

		// Token: 0x0400140C RID: 5132
		private global::Janus.Windows.EditControls.UIButton cmdSave;

		// Token: 0x0400140D RID: 5133
		private global::Janus.Windows.EditControls.UIButton cmdExit;

		// Token: 0x0400140E RID: 5134
		private global::Janus.Windows.EditControls.UIGroupBox uiGroupBox1;

		// Token: 0x0400140F RID: 5135
		private global::System.Windows.Forms.Panel panel2;

		// Token: 0x04001410 RID: 5136
		private global::Janus.Windows.EditControls.UIButton cmdPrevius;

		// Token: 0x04001411 RID: 5137
		private global::Janus.Windows.EditControls.UIButton cmdNext;

		// Token: 0x04001412 RID: 5138
		private global::Janus.Windows.GridEX.GridEX grdKhoXuat;

		// Token: 0x04001413 RID: 5139
		private global::System.Windows.Forms.Label label5;

		// Token: 0x04001414 RID: 5140
		private global::System.Windows.Forms.ToolTip toolTip1;

		// Token: 0x04001415 RID: 5141
		private global::Janus.Windows.EditControls.UIButton cmdThemnguoinhuy;

		// Token: 0x04001416 RID: 5142
		private global::VNS.HIS.UCs.AutoCompleteTextbox_Danhmucchung txtDiadiem;

		// Token: 0x04001417 RID: 5143
		private global::System.Windows.Forms.Label label8;

		// Token: 0x04001418 RID: 5144
		private global::System.Windows.Forms.Label label13;

		// Token: 0x04001419 RID: 5145
		private global::Janus.Windows.EditControls.UIComboBox cboNhanVien;

		// Token: 0x0400141A RID: 5146
		private global::VNS.HIS.UCs.AutoCompleteTextbox_Thuoc txtthuoc;

		// Token: 0x0400141B RID: 5147
		private global::System.Windows.Forms.Label label10;

		// Token: 0x0400141C RID: 5148
		private global::System.Windows.Forms.Label label7;

		// Token: 0x0400141D RID: 5149
		private global::System.Windows.Forms.Label label6;

		// Token: 0x0400141E RID: 5150
		private global::VNS.HIS.UCs.AutoCompleteTextbox_Danhmucchung txtLydohuy;

		// Token: 0x0400141F RID: 5151
		private global::MaskedTextBox.MaskedTextBox txtSoluongdutru;

		// Token: 0x04001420 RID: 5152
		private global::System.Windows.Forms.Label label4;

		// Token: 0x04001421 RID: 5153
		internal global::Janus.Windows.GridEX.EditControls.EditBox txtMotathem;

		// Token: 0x04001422 RID: 5154
		private global::System.Windows.Forms.GroupBox groupBox1;

		// Token: 0x04001423 RID: 5155
		private global::Janus.Windows.EditControls.UIButton cmdAddDetail;

		// Token: 0x04001424 RID: 5156
		private global::System.Windows.Forms.Label lblMsg;

		// Token: 0x04001425 RID: 5157
		private global::MaskedTextBox.MaskedTextBox txtDongia;

		// Token: 0x04001426 RID: 5158
		private global::System.Windows.Forms.Label label11;

		// Token: 0x04001427 RID: 5159
		private global::System.Windows.Forms.Label label15;

		// Token: 0x04001428 RID: 5160
		private global::System.Windows.Forms.Label label14;

		// Token: 0x04001429 RID: 5161
		private global::System.Windows.Forms.DateTimePicker dtpTo;

		// Token: 0x0400142A RID: 5162
		private global::System.Windows.Forms.Label label12;

		// Token: 0x0400142B RID: 5163
		private global::System.Windows.Forms.DateTimePicker dtpFrom;

		// Token: 0x0400142C RID: 5164
		private global::RicherTextBox.RicherTextBox txtHoidong;
	}
}
