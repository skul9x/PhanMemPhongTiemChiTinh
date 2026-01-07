namespace VNS.HIS.UI.Forms.Cauhinh
{
	// Token: 0x020000F1 RID: 241
	public partial class frm_DSACH_BN_TKIEM : global::System.Windows.Forms.Form
	{
		// Token: 0x0600174F RID: 5967 RVA: 0x002DC398 File Offset: 0x002DA598
		protected override void Dispose(bool disposing)
		{
			if (disposing && this.components != null)
			{
				this.components.Dispose();
			}
			base.Dispose(disposing);
		}

		// Token: 0x06001750 RID: 5968 RVA: 0x002DC3D0 File Offset: 0x002DA5D0
		private void InitializeComponent()
		{
			global::Janus.Windows.EditControls.UIComboBoxItem uicomboBoxItem = new global::Janus.Windows.EditControls.UIComboBoxItem();
			global::Janus.Windows.EditControls.UIComboBoxItem uicomboBoxItem2 = new global::Janus.Windows.EditControls.UIComboBoxItem();
			global::Janus.Windows.EditControls.UIComboBoxItem uicomboBoxItem3 = new global::Janus.Windows.EditControls.UIComboBoxItem();
			global::Janus.Windows.EditControls.UIComboBoxItem uicomboBoxItem4 = new global::Janus.Windows.EditControls.UIComboBoxItem();
			global::Janus.Windows.EditControls.UIComboBoxItem uicomboBoxItem5 = new global::Janus.Windows.EditControls.UIComboBoxItem();
			global::Janus.Windows.EditControls.UIComboBoxItem uicomboBoxItem6 = new global::Janus.Windows.EditControls.UIComboBoxItem();
			global::Janus.Windows.EditControls.UIComboBoxItem uicomboBoxItem7 = new global::Janus.Windows.EditControls.UIComboBoxItem();
			global::System.ComponentModel.ComponentResourceManager componentResourceManager = new global::System.ComponentModel.ComponentResourceManager(typeof(global::VNS.HIS.UI.Forms.Cauhinh.frm_DSACH_BN_TKIEM));
			global::Janus.Windows.GridEX.GridEXLayout gridEXLayout = new global::Janus.Windows.GridEX.GridEXLayout();
			this.uiGroupBox1 = new global::Janus.Windows.EditControls.UIGroupBox();
			this.cboTrangthainoitru = new global::Janus.Windows.EditControls.UIComboBox();
			this.lblTrangthainoitru = new global::System.Windows.Forms.Label();
			this.label8 = new global::System.Windows.Forms.Label();
			this.txtDienthoai = new global::Janus.Windows.GridEX.EditControls.MaskedEditBox();
			this.label6 = new global::System.Windows.Forms.Label();
			this.txtCMT = new global::Janus.Windows.GridEX.EditControls.MaskedEditBox();
			this.pnlTrangthai = new global::System.Windows.Forms.Panel();
			this.radTatCa = new global::Janus.Windows.EditControls.UIRadioButton();
			this.radNgoaiTru = new global::Janus.Windows.EditControls.UIRadioButton();
			this.radNoiTru = new global::Janus.Windows.EditControls.UIRadioButton();
			this.label5 = new global::System.Windows.Forms.Label();
			this.cboObjectType = new global::Janus.Windows.EditControls.UIComboBox();
			this.label4 = new global::System.Windows.Forms.Label();
			this.txtPatientCode = new global::Janus.Windows.GridEX.EditControls.MaskedEditBox();
			this.label2 = new global::System.Windows.Forms.Label();
			this.txtPatient_ID = new global::Janus.Windows.GridEX.EditControls.MaskedEditBox();
			this.Label7 = new global::System.Windows.Forms.Label();
			this.txtPatientName = new global::Janus.Windows.GridEX.EditControls.EditBox();
			this.label3 = new global::System.Windows.Forms.Label();
			this.dtmTo = new global::Janus.Windows.CalendarCombo.CalendarCombo();
			this.dtmFrom = new global::Janus.Windows.CalendarCombo.CalendarCombo();
			this.chkByDate = new global::System.Windows.Forms.CheckBox();
			this.Label1 = new global::System.Windows.Forms.Label();
			this.cmdTimKiem = new global::Janus.Windows.EditControls.UIButton();
			this.grdPatient = new global::Janus.Windows.GridEX.GridEX();
			((global::System.ComponentModel.ISupportInitialize)this.uiGroupBox1).BeginInit();
			this.uiGroupBox1.SuspendLayout();
			this.pnlTrangthai.SuspendLayout();
			((global::System.ComponentModel.ISupportInitialize)this.grdPatient).BeginInit();
			base.SuspendLayout();
			this.uiGroupBox1.Controls.Add(this.cboTrangthainoitru);
			this.uiGroupBox1.Controls.Add(this.lblTrangthainoitru);
			this.uiGroupBox1.Controls.Add(this.label8);
			this.uiGroupBox1.Controls.Add(this.txtDienthoai);
			this.uiGroupBox1.Controls.Add(this.label6);
			this.uiGroupBox1.Controls.Add(this.txtCMT);
			this.uiGroupBox1.Controls.Add(this.pnlTrangthai);
			this.uiGroupBox1.Controls.Add(this.label5);
			this.uiGroupBox1.Controls.Add(this.cboObjectType);
			this.uiGroupBox1.Controls.Add(this.label4);
			this.uiGroupBox1.Controls.Add(this.txtPatientCode);
			this.uiGroupBox1.Controls.Add(this.label2);
			this.uiGroupBox1.Controls.Add(this.txtPatient_ID);
			this.uiGroupBox1.Controls.Add(this.Label7);
			this.uiGroupBox1.Controls.Add(this.txtPatientName);
			this.uiGroupBox1.Controls.Add(this.label3);
			this.uiGroupBox1.Controls.Add(this.dtmTo);
			this.uiGroupBox1.Controls.Add(this.dtmFrom);
			this.uiGroupBox1.Controls.Add(this.chkByDate);
			this.uiGroupBox1.Controls.Add(this.Label1);
			this.uiGroupBox1.Controls.Add(this.cmdTimKiem);
			this.uiGroupBox1.Dock = global::System.Windows.Forms.DockStyle.Top;
			this.uiGroupBox1.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.uiGroupBox1.Location = new global::System.Drawing.Point(0, 0);
			this.uiGroupBox1.Name = "uiGroupBox1";
			this.uiGroupBox1.Size = new global::System.Drawing.Size(1008, 131);
			this.uiGroupBox1.TabIndex = 2;
			uicomboBoxItem.FormatStyle.Alpha = 0;
			uicomboBoxItem.IsSeparator = false;
			uicomboBoxItem.Text = "Tất cả";
			uicomboBoxItem.Value = 100;
			uicomboBoxItem2.FormatStyle.Alpha = 0;
			uicomboBoxItem2.IsSeparator = false;
			uicomboBoxItem2.Text = "Ngoại trú";
			uicomboBoxItem2.Value = 0;
			uicomboBoxItem3.FormatStyle.Alpha = 0;
			uicomboBoxItem3.IsSeparator = false;
			uicomboBoxItem3.Text = "Nhập viện";
			uicomboBoxItem3.Value = 1;
			uicomboBoxItem4.FormatStyle.Alpha = 0;
			uicomboBoxItem4.IsSeparator = false;
			uicomboBoxItem4.Text = "Đang điều trị";
			uicomboBoxItem4.Value = 2;
			uicomboBoxItem5.FormatStyle.Alpha = 0;
			uicomboBoxItem5.IsSeparator = false;
			uicomboBoxItem5.Text = "Tổng hợp ra viện";
			uicomboBoxItem5.Value = 3;
			uicomboBoxItem6.FormatStyle.Alpha = 0;
			uicomboBoxItem6.IsSeparator = false;
			uicomboBoxItem6.Text = "Đã duyệt ra viện";
			uicomboBoxItem6.Value = 4;
			uicomboBoxItem7.FormatStyle.Alpha = 0;
			uicomboBoxItem7.IsSeparator = false;
			uicomboBoxItem7.Text = "Đã ra viện";
			uicomboBoxItem7.Value = 5;
			this.cboTrangthainoitru.Items.AddRange(new global::Janus.Windows.EditControls.UIComboBoxItem[]
			{
				uicomboBoxItem,
				uicomboBoxItem2,
				uicomboBoxItem3,
				uicomboBoxItem4,
				uicomboBoxItem5,
				uicomboBoxItem6,
				uicomboBoxItem7
			});
			this.cboTrangthainoitru.Location = new global::System.Drawing.Point(94, 102);
			this.cboTrangthainoitru.Name = "cboTrangthainoitru";
			this.cboTrangthainoitru.SelectedIndex = 0;
			this.cboTrangthainoitru.Size = new global::System.Drawing.Size(313, 21);
			this.cboTrangthainoitru.TabIndex = 529;
			this.cboTrangthainoitru.TabStop = false;
			this.cboTrangthainoitru.Text = "Tất cả";
			this.lblTrangthainoitru.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.lblTrangthainoitru.ForeColor = global::System.Drawing.Color.Black;
			this.lblTrangthainoitru.Location = new global::System.Drawing.Point(0, 97);
			this.lblTrangthainoitru.Name = "lblTrangthainoitru";
			this.lblTrangthainoitru.Size = new global::System.Drawing.Size(91, 32);
			this.lblTrangthainoitru.TabIndex = 528;
			this.lblTrangthainoitru.Text = "T.thái nội trú";
			this.lblTrangthainoitru.TextAlign = global::System.Drawing.ContentAlignment.MiddleRight;
			this.label8.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.label8.ForeColor = global::System.Drawing.Color.Black;
			this.label8.Location = new global::System.Drawing.Point(652, 43);
			this.label8.Name = "label8";
			this.label8.Size = new global::System.Drawing.Size(96, 19);
			this.label8.TabIndex = 527;
			this.label8.Text = "Điện thoại:";
			this.label8.TextAlign = global::System.Drawing.ContentAlignment.MiddleRight;
			this.txtDienthoai.Anchor = (global::System.Windows.Forms.AnchorStyles.Top | global::System.Windows.Forms.AnchorStyles.Left | global::System.Windows.Forms.AnchorStyles.Right);
			this.txtDienthoai.BackColor = global::System.Drawing.Color.White;
			this.txtDienthoai.Font = new global::System.Drawing.Font("Microsoft Sans Serif", 9f, global::System.Drawing.FontStyle.Bold, global::System.Drawing.GraphicsUnit.Point, 0);
			this.txtDienthoai.Location = new global::System.Drawing.Point(754, 40);
			this.txtDienthoai.Name = "txtDienthoai";
			this.txtDienthoai.Size = new global::System.Drawing.Size(119, 21);
			this.txtDienthoai.TabIndex = 6;
			this.txtDienthoai.TextAlignment = global::Janus.Windows.GridEX.TextAlignment.Center;
			this.label6.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.label6.ForeColor = global::System.Drawing.Color.Black;
			this.label6.Location = new global::System.Drawing.Point(465, 46);
			this.label6.Name = "label6";
			this.label6.Size = new global::System.Drawing.Size(44, 19);
			this.label6.TabIndex = 525;
			this.label6.Text = "CMT";
			this.label6.TextAlign = global::System.Drawing.ContentAlignment.MiddleRight;
			this.txtCMT.Anchor = (global::System.Windows.Forms.AnchorStyles.Top | global::System.Windows.Forms.AnchorStyles.Left | global::System.Windows.Forms.AnchorStyles.Right);
			this.txtCMT.BackColor = global::System.Drawing.Color.White;
			this.txtCMT.Font = new global::System.Drawing.Font("Microsoft Sans Serif", 9f, global::System.Drawing.FontStyle.Bold, global::System.Drawing.GraphicsUnit.Point, 0);
			this.txtCMT.Location = new global::System.Drawing.Point(515, 44);
			this.txtCMT.Name = "txtCMT";
			this.txtCMT.Numeric = true;
			this.txtCMT.Size = new global::System.Drawing.Size(131, 21);
			this.txtCMT.TabIndex = 5;
			this.txtCMT.TextAlignment = global::Janus.Windows.GridEX.TextAlignment.Center;
			this.pnlTrangthai.BorderStyle = global::System.Windows.Forms.BorderStyle.FixedSingle;
			this.pnlTrangthai.Controls.Add(this.radTatCa);
			this.pnlTrangthai.Controls.Add(this.radNgoaiTru);
			this.pnlTrangthai.Controls.Add(this.radNoiTru);
			this.pnlTrangthai.Location = new global::System.Drawing.Point(94, 67);
			this.pnlTrangthai.Name = "pnlTrangthai";
			this.pnlTrangthai.Size = new global::System.Drawing.Size(313, 31);
			this.pnlTrangthai.TabIndex = 523;
			this.radTatCa.Checked = true;
			this.radTatCa.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.radTatCa.ForeColor = global::System.Drawing.Color.Black;
			this.radTatCa.Location = new global::System.Drawing.Point(9, 3);
			this.radTatCa.Name = "radTatCa";
			this.radTatCa.Size = new global::System.Drawing.Size(74, 25);
			this.radTatCa.TabIndex = 7;
			this.radTatCa.TabStop = true;
			this.radTatCa.Text = "Tất cả";
			this.radNgoaiTru.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.radNgoaiTru.ForeColor = global::System.Drawing.Color.Black;
			this.radNgoaiTru.Location = new global::System.Drawing.Point(92, 3);
			this.radNgoaiTru.Name = "radNgoaiTru";
			this.radNgoaiTru.Size = new global::System.Drawing.Size(92, 25);
			this.radNgoaiTru.TabIndex = 7;
			this.radNgoaiTru.Text = "Ngoại trú";
			this.radNoiTru.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.radNoiTru.ForeColor = global::System.Drawing.Color.Black;
			this.radNoiTru.Location = new global::System.Drawing.Point(198, 3);
			this.radNoiTru.Name = "radNoiTru";
			this.radNoiTru.Size = new global::System.Drawing.Size(79, 25);
			this.radNoiTru.TabIndex = 7;
			this.radNoiTru.Text = "Nội trú";
			this.label5.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.label5.ForeColor = global::System.Drawing.Color.Black;
			this.label5.Location = new global::System.Drawing.Point(6, 72);
			this.label5.Name = "label5";
			this.label5.Size = new global::System.Drawing.Size(79, 21);
			this.label5.TabIndex = 522;
			this.label5.Text = "Trạng thái:";
			this.label5.TextAlign = global::System.Drawing.ContentAlignment.MiddleRight;
			this.cboObjectType.Anchor = (global::System.Windows.Forms.AnchorStyles.Top | global::System.Windows.Forms.AnchorStyles.Left | global::System.Windows.Forms.AnchorStyles.Right);
			this.cboObjectType.Location = new global::System.Drawing.Point(515, 70);
			this.cboObjectType.Name = "cboObjectType";
			this.cboObjectType.Size = new global::System.Drawing.Size(358, 21);
			this.cboObjectType.TabIndex = 8;
			this.cboObjectType.TabStop = false;
			this.cboObjectType.Text = "Đối tượng";
			this.label4.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.label4.ForeColor = global::System.Drawing.Color.Black;
			this.label4.Location = new global::System.Drawing.Point(652, 16);
			this.label4.Name = "label4";
			this.label4.Size = new global::System.Drawing.Size(96, 19);
			this.label4.TabIndex = 518;
			this.label4.Text = "Mã lượt khám:";
			this.label4.TextAlign = global::System.Drawing.ContentAlignment.MiddleRight;
			this.txtPatientCode.Anchor = (global::System.Windows.Forms.AnchorStyles.Top | global::System.Windows.Forms.AnchorStyles.Left | global::System.Windows.Forms.AnchorStyles.Right);
			this.txtPatientCode.BackColor = global::System.Drawing.Color.White;
			this.txtPatientCode.Font = new global::System.Drawing.Font("Microsoft Sans Serif", 9f, global::System.Drawing.FontStyle.Bold, global::System.Drawing.GraphicsUnit.Point, 0);
			this.txtPatientCode.Location = new global::System.Drawing.Point(754, 13);
			this.txtPatientCode.Name = "txtPatientCode";
			this.txtPatientCode.Size = new global::System.Drawing.Size(119, 21);
			this.txtPatientCode.TabIndex = 3;
			this.txtPatientCode.TextAlignment = global::Janus.Windows.GridEX.TextAlignment.Center;
			this.label2.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.label2.ForeColor = global::System.Drawing.Color.Black;
			this.label2.Location = new global::System.Drawing.Point(413, 17);
			this.label2.Name = "label2";
			this.label2.Size = new global::System.Drawing.Size(96, 19);
			this.label2.TabIndex = 516;
			this.label2.Text = "ID Bệnh nhân:";
			this.label2.TextAlign = global::System.Drawing.ContentAlignment.MiddleRight;
			this.txtPatient_ID.Anchor = (global::System.Windows.Forms.AnchorStyles.Top | global::System.Windows.Forms.AnchorStyles.Left | global::System.Windows.Forms.AnchorStyles.Right);
			this.txtPatient_ID.BackColor = global::System.Drawing.Color.White;
			this.txtPatient_ID.Font = new global::System.Drawing.Font("Microsoft Sans Serif", 9f, global::System.Drawing.FontStyle.Bold, global::System.Drawing.GraphicsUnit.Point, 0);
			this.txtPatient_ID.Location = new global::System.Drawing.Point(515, 16);
			this.txtPatient_ID.Name = "txtPatient_ID";
			this.txtPatient_ID.Numeric = true;
			this.txtPatient_ID.Size = new global::System.Drawing.Size(131, 21);
			this.txtPatient_ID.TabIndex = 2;
			this.txtPatient_ID.TextAlignment = global::Janus.Windows.GridEX.TextAlignment.Center;
			this.Label7.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.Label7.Location = new global::System.Drawing.Point(413, 71);
			this.Label7.Name = "Label7";
			this.Label7.Size = new global::System.Drawing.Size(96, 19);
			this.Label7.TabIndex = 514;
			this.Label7.Text = "Đối tượng:";
			this.Label7.TextAlign = global::System.Drawing.ContentAlignment.MiddleRight;
			this.txtPatientName.BackColor = global::System.Drawing.Color.White;
			this.txtPatientName.Font = new global::System.Drawing.Font("Microsoft Sans Serif", 10f, global::System.Drawing.FontStyle.Bold, global::System.Drawing.GraphicsUnit.Point, 0);
			this.txtPatientName.Location = new global::System.Drawing.Point(94, 41);
			this.txtPatientName.Name = "txtPatientName";
			this.txtPatientName.Size = new global::System.Drawing.Size(313, 23);
			this.txtPatientName.TabIndex = 4;
			this.label3.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.label3.ForeColor = global::System.Drawing.Color.Black;
			this.label3.Location = new global::System.Drawing.Point(6, 45);
			this.label3.Name = "label3";
			this.label3.Size = new global::System.Drawing.Size(79, 21);
			this.label3.TabIndex = 511;
			this.label3.Text = "Tên BN :";
			this.label3.TextAlign = global::System.Drawing.ContentAlignment.MiddleRight;
			this.dtmTo.CustomFormat = "dd/MM/yyyy";
			this.dtmTo.DateFormat = global::Janus.Windows.CalendarCombo.DateFormat.Custom;
			this.dtmTo.DropDownCalendar.Name = "";
			this.dtmTo.DropDownCalendar.VisualStyle = global::Janus.Windows.CalendarCombo.VisualStyle.Standard;
			this.dtmTo.Location = new global::System.Drawing.Point(277, 14);
			this.dtmTo.MinDate = new global::System.DateTime(1900, 2, 1, 0, 0, 0, 0);
			this.dtmTo.Name = "dtmTo";
			this.dtmTo.ShowUpDown = true;
			this.dtmTo.Size = new global::System.Drawing.Size(130, 21);
			this.dtmTo.TabIndex = 1;
			this.dtmTo.Value = new global::System.DateTime(2011, 10, 20, 0, 0, 0, 0);
			this.dtmFrom.CustomFormat = "dd/MM/yyyy";
			this.dtmFrom.DateFormat = global::Janus.Windows.CalendarCombo.DateFormat.Custom;
			this.dtmFrom.DropDownCalendar.Name = "";
			this.dtmFrom.DropDownCalendar.VisualStyle = global::Janus.Windows.CalendarCombo.VisualStyle.Standard;
			this.dtmFrom.Location = new global::System.Drawing.Point(94, 14);
			this.dtmFrom.MinDate = new global::System.DateTime(1900, 2, 1, 0, 0, 0, 0);
			this.dtmFrom.Name = "dtmFrom";
			this.dtmFrom.ShowUpDown = true;
			this.dtmFrom.Size = new global::System.Drawing.Size(117, 21);
			this.dtmFrom.TabIndex = 0;
			this.dtmFrom.Value = new global::System.DateTime(2011, 10, 20, 0, 0, 0, 0);
			this.chkByDate.AutoSize = true;
			this.chkByDate.Checked = true;
			this.chkByDate.CheckState = global::System.Windows.Forms.CheckState.Checked;
			this.chkByDate.Location = new global::System.Drawing.Point(15, 15);
			this.chkByDate.Name = "chkByDate";
			this.chkByDate.Size = new global::System.Drawing.Size(76, 19);
			this.chkByDate.TabIndex = 0;
			this.chkByDate.TabStop = false;
			this.chkByDate.Text = "Từ ngày :";
			this.chkByDate.UseVisualStyleBackColor = true;
			this.Label1.AutoSize = true;
			this.Label1.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.Label1.ForeColor = global::System.Drawing.Color.Black;
			this.Label1.Location = new global::System.Drawing.Point(217, 19);
			this.Label1.Name = "Label1";
			this.Label1.Size = new global::System.Drawing.Size(59, 15);
			this.Label1.TabIndex = 240;
			this.Label1.Text = "Đến ngày";
			this.cmdTimKiem.Anchor = (global::System.Windows.Forms.AnchorStyles.Top | global::System.Windows.Forms.AnchorStyles.Right);
			this.cmdTimKiem.Font = new global::System.Drawing.Font("Microsoft Sans Serif", 11f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.cmdTimKiem.Image = (global::System.Drawing.Image)componentResourceManager.GetObject("cmdTimKiem.Image");
			this.cmdTimKiem.ImageSize = new global::System.Drawing.Size(32, 32);
			this.cmdTimKiem.Location = new global::System.Drawing.Point(879, 15);
			this.cmdTimKiem.Name = "cmdTimKiem";
			this.cmdTimKiem.Size = new global::System.Drawing.Size(123, 71);
			this.cmdTimKiem.TabIndex = 9;
			this.cmdTimKiem.Text = "Tìm kiếm";
			this.grdPatient.AllowEdit = global::Janus.Windows.GridEX.InheritableBoolean.False;
			this.grdPatient.BackColor = global::System.Drawing.Color.Silver;
			this.grdPatient.BuiltInTextsData = "<LocalizableData ID=\"LocalizableStrings\" Collection=\"true\"><FilterRowInfoText>Lọc thông tin bệnh nhân</FilterRowInfoText></LocalizableData>";
			gridEXLayout.LayoutString = componentResourceManager.GetString("grdPatient_DesignTimeLayout.LayoutString");
			this.grdPatient.DesignTimeLayout = gridEXLayout;
			this.grdPatient.Dock = global::System.Windows.Forms.DockStyle.Fill;
			this.grdPatient.DynamicFiltering = true;
			this.grdPatient.FilterMode = global::Janus.Windows.GridEX.FilterMode.Automatic;
			this.grdPatient.FocusCellDisplayMode = global::Janus.Windows.GridEX.FocusCellDisplayMode.UseSelectedFormatStyle;
			this.grdPatient.FocusCellFormatStyle.BackColor = global::System.Drawing.Color.FromArgb(0, 192, 192);
			this.grdPatient.FocusCellFormatStyle.Font = new global::System.Drawing.Font("Microsoft Sans Serif", 9.75f, global::System.Drawing.FontStyle.Bold);
			this.grdPatient.FocusCellFormatStyle.FontBold = global::Janus.Windows.GridEX.TriState.True;
			this.grdPatient.Font = new global::System.Drawing.Font("Arial", 9f);
			this.grdPatient.FrozenColumns = 3;
			this.grdPatient.GroupByBoxVisible = false;
			this.grdPatient.HideSelection = global::Janus.Windows.GridEX.HideSelection.Highlight;
			this.grdPatient.Location = new global::System.Drawing.Point(0, 131);
			this.grdPatient.Name = "grdPatient";
			this.grdPatient.RecordNavigator = true;
			this.grdPatient.RowHeaders = global::Janus.Windows.GridEX.InheritableBoolean.True;
			this.grdPatient.SelectedFormatStyle.BackColor = global::System.Drawing.Color.SteelBlue;
			this.grdPatient.Size = new global::System.Drawing.Size(1008, 503);
			this.grdPatient.TabIndex = 10;
			this.grdPatient.TabStop = false;
			this.grdPatient.VisualStyle = global::Janus.Windows.GridEX.VisualStyle.VS2005;
			base.AutoScaleDimensions = new global::System.Drawing.SizeF(6f, 13f);
			base.AutoScaleMode = global::System.Windows.Forms.AutoScaleMode.Font;
			base.ClientSize = new global::System.Drawing.Size(1008, 634);
			base.Controls.Add(this.grdPatient);
			base.Controls.Add(this.uiGroupBox1);
			base.KeyPreview = true;
			base.Name = "frm_DSACH_BN_TKIEM";
			base.ShowIcon = false;
			base.StartPosition = global::System.Windows.Forms.FormStartPosition.CenterParent;
			this.Text = "Danh sách Bệnh nhân";
			base.Load += new global::System.EventHandler(this.frm_DSACH_BN_TKIEM_Load);
			((global::System.ComponentModel.ISupportInitialize)this.uiGroupBox1).EndInit();
			this.uiGroupBox1.ResumeLayout(false);
			this.uiGroupBox1.PerformLayout();
			this.pnlTrangthai.ResumeLayout(false);
			((global::System.ComponentModel.ISupportInitialize)this.grdPatient).EndInit();
			base.ResumeLayout(false);
		}

		// Token: 0x04002725 RID: 10021
		private global::System.ComponentModel.IContainer components = null;

		// Token: 0x04002726 RID: 10022
		private global::Janus.Windows.EditControls.UIGroupBox uiGroupBox1;

		// Token: 0x04002727 RID: 10023
		private global::Janus.Windows.EditControls.UIComboBox cboObjectType;

		// Token: 0x04002728 RID: 10024
		private global::Janus.Windows.EditControls.UIRadioButton radTatCa;

		// Token: 0x04002729 RID: 10025
		private global::Janus.Windows.EditControls.UIRadioButton radNoiTru;

		// Token: 0x0400272A RID: 10026
		private global::Janus.Windows.EditControls.UIRadioButton radNgoaiTru;

		// Token: 0x0400272B RID: 10027
		internal global::System.Windows.Forms.Label label4;

		// Token: 0x0400272C RID: 10028
		private global::Janus.Windows.GridEX.EditControls.MaskedEditBox txtPatientCode;

		// Token: 0x0400272D RID: 10029
		internal global::System.Windows.Forms.Label label2;

		// Token: 0x0400272E RID: 10030
		private global::Janus.Windows.GridEX.EditControls.MaskedEditBox txtPatient_ID;

		// Token: 0x0400272F RID: 10031
		internal global::System.Windows.Forms.Label Label7;

		// Token: 0x04002730 RID: 10032
		private global::Janus.Windows.GridEX.EditControls.EditBox txtPatientName;

		// Token: 0x04002731 RID: 10033
		internal global::System.Windows.Forms.Label label3;

		// Token: 0x04002732 RID: 10034
		private global::Janus.Windows.CalendarCombo.CalendarCombo dtmTo;

		// Token: 0x04002733 RID: 10035
		private global::Janus.Windows.CalendarCombo.CalendarCombo dtmFrom;

		// Token: 0x04002734 RID: 10036
		private global::System.Windows.Forms.CheckBox chkByDate;

		// Token: 0x04002735 RID: 10037
		internal global::System.Windows.Forms.Label Label1;

		// Token: 0x04002736 RID: 10038
		private global::Janus.Windows.EditControls.UIButton cmdTimKiem;

		// Token: 0x04002737 RID: 10039
		private global::System.Windows.Forms.Panel pnlTrangthai;

		// Token: 0x04002738 RID: 10040
		internal global::System.Windows.Forms.Label label5;

		// Token: 0x04002739 RID: 10041
		private global::Janus.Windows.GridEX.GridEX grdPatient;

		// Token: 0x0400273A RID: 10042
		internal global::System.Windows.Forms.Label label8;

		// Token: 0x0400273B RID: 10043
		private global::Janus.Windows.GridEX.EditControls.MaskedEditBox txtDienthoai;

		// Token: 0x0400273C RID: 10044
		internal global::System.Windows.Forms.Label label6;

		// Token: 0x0400273D RID: 10045
		private global::Janus.Windows.GridEX.EditControls.MaskedEditBox txtCMT;

		// Token: 0x0400273E RID: 10046
		private global::Janus.Windows.EditControls.UIComboBox cboTrangthainoitru;

		// Token: 0x0400273F RID: 10047
		internal global::System.Windows.Forms.Label lblTrangthainoitru;
	}
}
