namespace VNS.HIS.UI.Forms.Dungchung
{
	// Token: 0x02000082 RID: 130
	public partial class frm_QlyLsuthaydoiDoituongKCB : global::System.Windows.Forms.Form
	{
		// Token: 0x06000921 RID: 2337 RVA: 0x00129880 File Offset: 0x00127A80
		protected override void Dispose(bool disposing)
		{
			if (disposing && this.components != null)
			{
				this.components.Dispose();
			}
			base.Dispose(disposing);
		}

		// Token: 0x06000922 RID: 2338 RVA: 0x001298B8 File Offset: 0x00127AB8
		private void InitializeComponent()
		{
			this.components = new global::System.ComponentModel.Container();
			global::System.ComponentModel.ComponentResourceManager componentResourceManager = new global::System.ComponentModel.ComponentResourceManager(typeof(global::VNS.HIS.UI.Forms.Dungchung.frm_QlyLsuthaydoiDoituongKCB));
			global::Janus.Windows.EditControls.UIComboBoxItem uicomboBoxItem = new global::Janus.Windows.EditControls.UIComboBoxItem();
			global::Janus.Windows.EditControls.UIComboBoxItem uicomboBoxItem2 = new global::Janus.Windows.EditControls.UIComboBoxItem();
			global::Janus.Windows.EditControls.UIComboBoxItem uicomboBoxItem3 = new global::Janus.Windows.EditControls.UIComboBoxItem();
			global::Janus.Windows.GridEX.GridEXLayout gridEXLayout = new global::Janus.Windows.GridEX.GridEXLayout();
			global::Janus.Windows.EditControls.UIComboBoxItem uicomboBoxItem4 = new global::Janus.Windows.EditControls.UIComboBoxItem();
			global::Janus.Windows.EditControls.UIComboBoxItem uicomboBoxItem5 = new global::Janus.Windows.EditControls.UIComboBoxItem();
			global::Janus.Windows.EditControls.UIComboBoxItem uicomboBoxItem6 = new global::Janus.Windows.EditControls.UIComboBoxItem();
			this.pnlMain = new global::System.Windows.Forms.Panel();
			this.pnlRight = new global::System.Windows.Forms.Panel();
			this.panel2 = new global::System.Windows.Forms.Panel();
			this.pnlAct = new global::System.Windows.Forms.Panel();
			this.lblDoituongKCB = new global::System.Windows.Forms.Label();
			this.cmdHuy = new global::Janus.Windows.EditControls.UIButton();
			this.lblMsg = new global::System.Windows.Forms.Label();
			this.chkChuyenVien = new global::Janus.Windows.EditControls.UICheckBox();
			this.cmdGhi = new global::Janus.Windows.EditControls.UIButton();
			this.cboDoituongKCB = new global::Janus.Windows.EditControls.UIComboBox();
			this.cmdGetBV = new global::Janus.Windows.EditControls.UIButton();
			this.txtNoichuyenden = new global::VNS.HIS.UCs.AutoCompleteTextbox();
			this.dtFromDate = new global::Janus.Windows.CalendarCombo.CalendarCombo();
			this.label40 = new global::System.Windows.Forms.Label();
			this.dtToDate = new global::Janus.Windows.CalendarCombo.CalendarCombo();
			this.cmdSua = new global::Janus.Windows.EditControls.UIButton();
			this.label39 = new global::System.Windows.Forms.Label();
			this.cmdthemmoi = new global::Janus.Windows.EditControls.UIButton();
			this.cmdxoa = new global::Janus.Windows.EditControls.UIButton();
			this.grdList = new global::Janus.Windows.GridEX.GridEX();
			this.txtDiachi = new global::System.Windows.Forms.TextBox();
			this.label3 = new global::System.Windows.Forms.Label();
			this.dtCreateDate = new global::Janus.Windows.CalendarCombo.CalendarCombo();
			this.dtpInputDate = new global::Janus.Windows.CalendarCombo.CalendarCombo();
			this.panel1 = new global::System.Windows.Forms.Panel();
			this.pnlTieuDe = new global::System.Windows.Forms.Panel();
			this.label18 = new global::System.Windows.Forms.Label();
			this.panel4 = new global::System.Windows.Forms.Panel();
			this.vbLine1 = new global::VNS.UCs.VBLine();
			this.label14 = new global::System.Windows.Forms.Label();
			this.txtSolankham = new global::System.Windows.Forms.TextBox();
			this.txtMaLankham = new global::System.Windows.Forms.TextBox();
			this.txtMaBN = new global::System.Windows.Forms.TextBox();
			this.label1 = new global::System.Windows.Forms.Label();
			this.label2 = new global::System.Windows.Forms.Label();
			this.txtTEN_BN = new global::System.Windows.Forms.TextBox();
			this.txtNamSinh = new global::Janus.Windows.GridEX.EditControls.MaskedEditBox();
			this.dtpBOD = new global::Janus.Windows.CalendarCombo.CalendarCombo();
			this.lblHoten = new global::System.Windows.Forms.Label();
			this.label12 = new global::System.Windows.Forms.Label();
			this.label46 = new global::System.Windows.Forms.Label();
			this.txtCMT = new global::System.Windows.Forms.TextBox();
			this.txtTuoi = new global::Janus.Windows.GridEX.EditControls.MaskedEditBox();
			this.lblDiachiBN = new global::System.Windows.Forms.Label();
			this.label8 = new global::System.Windows.Forms.Label();
			this.cboPatientSex = new global::Janus.Windows.EditControls.UIComboBox();
			this.label11 = new global::System.Windows.Forms.Label();
			this.vbLine2 = new global::VNS.UCs.VBLine();
			this.pnlBottom = new global::System.Windows.Forms.Panel();
			this.chkTudongthemmoi = new global::System.Windows.Forms.CheckBox();
			this.cmdExit = new global::Janus.Windows.EditControls.UIButton();
			this.cmdSave = new global::Janus.Windows.EditControls.UIButton();
			this.toolTip1 = new global::System.Windows.Forms.ToolTip(this.components);
			this.errorProvider1 = new global::System.Windows.Forms.ErrorProvider(this.components);
			this.ucBHYT1 = new global::VNS.HIS.UI.Forms.Dungchung.UCs.ucBHYT();
			this.pnlMain.SuspendLayout();
			this.pnlRight.SuspendLayout();
			this.panel2.SuspendLayout();
			this.pnlAct.SuspendLayout();
			((global::System.ComponentModel.ISupportInitialize)this.grdList).BeginInit();
			this.panel1.SuspendLayout();
			this.pnlTieuDe.SuspendLayout();
			this.pnlBottom.SuspendLayout();
			((global::System.ComponentModel.ISupportInitialize)this.errorProvider1).BeginInit();
			base.SuspendLayout();
			this.pnlMain.Controls.Add(this.pnlRight);
			this.pnlMain.Controls.Add(this.pnlBottom);
			this.pnlMain.Dock = global::System.Windows.Forms.DockStyle.Fill;
			this.pnlMain.Location = new global::System.Drawing.Point(0, 0);
			this.pnlMain.Name = "pnlMain";
			this.pnlMain.Size = new global::System.Drawing.Size(1008, 730);
			this.pnlMain.TabIndex = 596;
			this.pnlRight.Controls.Add(this.panel2);
			this.pnlRight.Dock = global::System.Windows.Forms.DockStyle.Fill;
			this.pnlRight.Location = new global::System.Drawing.Point(0, 0);
			this.pnlRight.Name = "pnlRight";
			this.pnlRight.Size = new global::System.Drawing.Size(1008, 691);
			this.pnlRight.TabIndex = 597;
			this.panel2.Controls.Add(this.pnlAct);
			this.panel2.Controls.Add(this.grdList);
			this.panel2.Controls.Add(this.txtDiachi);
			this.panel2.Controls.Add(this.label3);
			this.panel2.Controls.Add(this.dtCreateDate);
			this.panel2.Controls.Add(this.dtpInputDate);
			this.panel2.Controls.Add(this.panel1);
			this.panel2.Controls.Add(this.vbLine1);
			this.panel2.Controls.Add(this.label14);
			this.panel2.Controls.Add(this.txtSolankham);
			this.panel2.Controls.Add(this.txtMaLankham);
			this.panel2.Controls.Add(this.txtMaBN);
			this.panel2.Controls.Add(this.label1);
			this.panel2.Controls.Add(this.label2);
			this.panel2.Controls.Add(this.txtTEN_BN);
			this.panel2.Controls.Add(this.txtNamSinh);
			this.panel2.Controls.Add(this.dtpBOD);
			this.panel2.Controls.Add(this.lblHoten);
			this.panel2.Controls.Add(this.label12);
			this.panel2.Controls.Add(this.label46);
			this.panel2.Controls.Add(this.txtCMT);
			this.panel2.Controls.Add(this.txtTuoi);
			this.panel2.Controls.Add(this.lblDiachiBN);
			this.panel2.Controls.Add(this.label8);
			this.panel2.Controls.Add(this.cboPatientSex);
			this.panel2.Controls.Add(this.label11);
			this.panel2.Controls.Add(this.vbLine2);
			this.panel2.Dock = global::System.Windows.Forms.DockStyle.Fill;
			this.panel2.Location = new global::System.Drawing.Point(0, 0);
			this.panel2.Name = "panel2";
			this.panel2.Size = new global::System.Drawing.Size(1008, 691);
			this.panel2.TabIndex = 600;
			this.pnlAct.Controls.Add(this.chkTudongthemmoi);
			this.pnlAct.Controls.Add(this.lblDoituongKCB);
			this.pnlAct.Controls.Add(this.cmdHuy);
			this.pnlAct.Controls.Add(this.ucBHYT1);
			this.pnlAct.Controls.Add(this.chkChuyenVien);
			this.pnlAct.Controls.Add(this.cboDoituongKCB);
			this.pnlAct.Controls.Add(this.cmdGetBV);
			this.pnlAct.Controls.Add(this.txtNoichuyenden);
			this.pnlAct.Controls.Add(this.dtFromDate);
			this.pnlAct.Controls.Add(this.label40);
			this.pnlAct.Controls.Add(this.dtToDate);
			this.pnlAct.Controls.Add(this.cmdSua);
			this.pnlAct.Controls.Add(this.label39);
			this.pnlAct.Controls.Add(this.cmdthemmoi);
			this.pnlAct.Controls.Add(this.cmdGhi);
			this.pnlAct.Controls.Add(this.cmdxoa);
			this.pnlAct.Dock = global::System.Windows.Forms.DockStyle.Bottom;
			this.pnlAct.Location = new global::System.Drawing.Point(0, 464);
			this.pnlAct.Name = "pnlAct";
			this.pnlAct.Size = new global::System.Drawing.Size(1008, 227);
			this.pnlAct.TabIndex = 641;
			this.lblDoituongKCB.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Bold, global::System.Drawing.GraphicsUnit.Point, 0);
			this.lblDoituongKCB.ForeColor = global::System.Drawing.Color.Red;
			this.lblDoituongKCB.Location = new global::System.Drawing.Point(47, 10);
			this.lblDoituongKCB.Name = "lblDoituongKCB";
			this.lblDoituongKCB.Size = new global::System.Drawing.Size(72, 21);
			this.lblDoituongKCB.TabIndex = 402;
			this.lblDoituongKCB.Text = "Đối tượng:";
			this.lblDoituongKCB.TextAlign = global::System.Drawing.ContentAlignment.MiddleRight;
			this.cmdHuy.Anchor = (global::System.Windows.Forms.AnchorStyles.Bottom | global::System.Windows.Forms.AnchorStyles.Left);
			this.cmdHuy.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.cmdHuy.Image = (global::System.Drawing.Image)componentResourceManager.GetObject("cmdHuy.Image");
			this.cmdHuy.ImageSize = new global::System.Drawing.Size(20, 20);
			this.cmdHuy.Location = new global::System.Drawing.Point(442, 187);
			this.cmdHuy.Name = "cmdHuy";
			this.cmdHuy.Size = new global::System.Drawing.Size(102, 30);
			this.cmdHuy.TabIndex = 6;
			this.cmdHuy.Text = "Hủy";
			this.lblMsg.Dock = global::System.Windows.Forms.DockStyle.Left;
			this.lblMsg.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Bold, global::System.Drawing.GraphicsUnit.Point, 0);
			this.lblMsg.Location = new global::System.Drawing.Point(0, 0);
			this.lblMsg.Name = "lblMsg";
			this.lblMsg.Size = new global::System.Drawing.Size(568, 39);
			this.lblMsg.TabIndex = 639;
			this.lblMsg.Text = "Msg";
			this.lblMsg.TextAlign = global::System.Drawing.ContentAlignment.MiddleLeft;
			this.chkChuyenVien.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.chkChuyenVien.Location = new global::System.Drawing.Point(480, 133);
			this.chkChuyenVien.Name = "chkChuyenVien";
			this.chkChuyenVien.Size = new global::System.Drawing.Size(111, 23);
			this.chkChuyenVien.TabIndex = 12;
			this.chkChuyenVien.TabStop = false;
			this.chkChuyenVien.Text = "BV chuyển đến";
			this.cmdGhi.Anchor = (global::System.Windows.Forms.AnchorStyles.Bottom | global::System.Windows.Forms.AnchorStyles.Left);
			this.cmdGhi.Enabled = false;
			this.cmdGhi.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.cmdGhi.Image = (global::System.Drawing.Image)componentResourceManager.GetObject("cmdGhi.Image");
			this.cmdGhi.ImageSize = new global::System.Drawing.Size(20, 20);
			this.cmdGhi.Location = new global::System.Drawing.Point(334, 187);
			this.cmdGhi.Name = "cmdGhi";
			this.cmdGhi.Size = new global::System.Drawing.Size(102, 30);
			this.cmdGhi.TabIndex = 5;
			this.cmdGhi.Text = "Ghi";
			this.cboDoituongKCB.ComboStyle = global::Janus.Windows.EditControls.ComboStyle.DropDownList;
			this.cboDoituongKCB.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Bold, global::System.Drawing.GraphicsUnit.Point, 0);
			uicomboBoxItem.FormatStyle.Alpha = 0;
			uicomboBoxItem.IsSeparator = false;
			uicomboBoxItem.Text = "Nữ";
			uicomboBoxItem.Value = 1;
			uicomboBoxItem2.FormatStyle.Alpha = 0;
			uicomboBoxItem2.IsSeparator = false;
			uicomboBoxItem2.Text = "Nam";
			uicomboBoxItem2.Value = 0;
			uicomboBoxItem3.FormatStyle.Alpha = 0;
			uicomboBoxItem3.IsSeparator = false;
			uicomboBoxItem3.Text = "Khác";
			uicomboBoxItem3.Value = 2;
			this.cboDoituongKCB.Items.AddRange(new global::Janus.Windows.EditControls.UIComboBoxItem[]
			{
				uicomboBoxItem,
				uicomboBoxItem2,
				uicomboBoxItem3
			});
			this.cboDoituongKCB.Location = new global::System.Drawing.Point(121, 10);
			this.cboDoituongKCB.Name = "cboDoituongKCB";
			this.cboDoituongKCB.Size = new global::System.Drawing.Size(200, 21);
			this.cboDoituongKCB.TabIndex = 1;
			this.cboDoituongKCB.Text = "Đối tượng KCB";
			this.cmdGetBV.Enabled = false;
			this.cmdGetBV.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.cmdGetBV.Image = (global::System.Drawing.Image)componentResourceManager.GetObject("cmdGetBV.Image");
			this.cmdGetBV.ImageSize = new global::System.Drawing.Size(20, 20);
			this.cmdGetBV.Location = new global::System.Drawing.Point(954, 129);
			this.cmdGetBV.Name = "cmdGetBV";
			this.cmdGetBV.Size = new global::System.Drawing.Size(25, 25);
			this.cmdGetBV.TabIndex = 540;
			this.cmdGetBV.TabStop = false;
			this.txtNoichuyenden._backcolor = global::System.Drawing.Color.WhiteSmoke;
			this.txtNoichuyenden._Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.txtNoichuyenden._TextAlign = global::System.Windows.Forms.HorizontalAlignment.Left;
			this.txtNoichuyenden.AutoCompleteList = (global::System.Collections.Generic.List<string>)componentResourceManager.GetObject("txtNoichuyenden.AutoCompleteList");
			this.txtNoichuyenden.BorderStyle = global::System.Windows.Forms.BorderStyle.FixedSingle;
			this.txtNoichuyenden.CaseSensitive = false;
			this.txtNoichuyenden.CompareNoID = true;
			this.txtNoichuyenden.DefaultCode = "-1";
			this.txtNoichuyenden.DefaultID = "-1";
			this.txtNoichuyenden.Drug_ID = null;
			this.txtNoichuyenden.Enabled = false;
			this.txtNoichuyenden.ExtraWidth = 0;
			this.txtNoichuyenden.FillValueAfterSelect = false;
			this.txtNoichuyenden.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.txtNoichuyenden.Location = new global::System.Drawing.Point(595, 132);
			this.txtNoichuyenden.MaxHeight = 289;
			this.txtNoichuyenden.MinTypedCharacters = 2;
			this.txtNoichuyenden.MyCode = "-1";
			this.txtNoichuyenden.MyID = "-1";
			this.txtNoichuyenden.MyText = "";
			this.txtNoichuyenden.Name = "txtNoichuyenden";
			this.txtNoichuyenden.RaiseEvent = true;
			this.txtNoichuyenden.RaiseEventEnter = true;
			this.txtNoichuyenden.RaiseEventEnterWhenEmpty = true;
			this.txtNoichuyenden.SelectedIndex = -1;
			this.txtNoichuyenden.Size = new global::System.Drawing.Size(357, 21);
			this.txtNoichuyenden.splitChar = '@';
			this.txtNoichuyenden.splitCharIDAndCode = '#';
			this.txtNoichuyenden.TabIndex = 12;
			this.txtNoichuyenden.TakeCode = false;
			this.txtNoichuyenden.txtMyCode = null;
			this.txtNoichuyenden.txtMyCode_Edit = null;
			this.txtNoichuyenden.txtMyID = null;
			this.txtNoichuyenden.txtMyID_Edit = null;
			this.txtNoichuyenden.txtMyName = null;
			this.txtNoichuyenden.txtMyName_Edit = null;
			this.txtNoichuyenden.txtNext = null;
			this.dtFromDate.CustomFormat = "dd/MM/yyyy";
			this.dtFromDate.DateFormat = global::Janus.Windows.CalendarCombo.DateFormat.Custom;
			this.dtFromDate.DropDownCalendar.Name = "";
			this.dtFromDate.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.dtFromDate.Location = new global::System.Drawing.Point(471, 8);
			this.dtFromDate.Name = "dtFromDate";
			this.dtFromDate.ShowUpDown = true;
			this.dtFromDate.Size = new global::System.Drawing.Size(112, 21);
			this.dtFromDate.TabIndex = 2;
			this.dtFromDate.Value = new global::System.DateTime(2013, 9, 23, 0, 0, 0, 0);
			this.label40.AutoSize = true;
			this.label40.BackColor = global::System.Drawing.SystemColors.Control;
			this.label40.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Bold, global::System.Drawing.GraphicsUnit.Point, 0);
			this.label40.ForeColor = global::System.Drawing.Color.Red;
			this.label40.Location = new global::System.Drawing.Point(605, 10);
			this.label40.Name = "label40";
			this.label40.Size = new global::System.Drawing.Size(58, 15);
			this.label40.TabIndex = 609;
			this.label40.Text = "đến ngày";
			this.dtToDate.CustomFormat = "dd/MM/yyyy";
			this.dtToDate.DateFormat = global::Janus.Windows.CalendarCombo.DateFormat.Custom;
			this.dtToDate.DropDownCalendar.Name = "";
			this.dtToDate.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.dtToDate.IsNullDate = true;
			this.dtToDate.Location = new global::System.Drawing.Point(664, 7);
			this.dtToDate.Name = "dtToDate";
			this.dtToDate.Nullable = true;
			this.dtToDate.ShowNullButton = true;
			this.dtToDate.ShowUpDown = true;
			this.dtToDate.Size = new global::System.Drawing.Size(154, 21);
			this.dtToDate.TabIndex = 3;
			this.cmdSua.Anchor = (global::System.Windows.Forms.AnchorStyles.Bottom | global::System.Windows.Forms.AnchorStyles.Left);
			this.cmdSua.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.cmdSua.Image = (global::System.Drawing.Image)componentResourceManager.GetObject("cmdSua.Image");
			this.cmdSua.Location = new global::System.Drawing.Point(229, 187);
			this.cmdSua.Name = "cmdSua";
			this.cmdSua.Size = new global::System.Drawing.Size(102, 30);
			this.cmdSua.TabIndex = 8;
			this.cmdSua.Text = "Sửa";
			this.label39.BackColor = global::System.Drawing.Color.Transparent;
			this.label39.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Bold, global::System.Drawing.GraphicsUnit.Point, 0);
			this.label39.ForeColor = global::System.Drawing.Color.Red;
			this.label39.Location = new global::System.Drawing.Point(353, 7);
			this.label39.Name = "label39";
			this.label39.Size = new global::System.Drawing.Size(115, 21);
			this.label39.TabIndex = 608;
			this.label39.Text = "Hiệu lực từ ngày :";
			this.label39.TextAlign = global::System.Drawing.ContentAlignment.MiddleRight;
			this.cmdthemmoi.Anchor = (global::System.Windows.Forms.AnchorStyles.Bottom | global::System.Windows.Forms.AnchorStyles.Left);
			this.cmdthemmoi.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.cmdthemmoi.Image = (global::System.Drawing.Image)componentResourceManager.GetObject("cmdthemmoi.Image");
			this.cmdthemmoi.Location = new global::System.Drawing.Point(121, 187);
			this.cmdthemmoi.Name = "cmdthemmoi";
			this.cmdthemmoi.Size = new global::System.Drawing.Size(102, 30);
			this.cmdthemmoi.TabIndex = 7;
			this.cmdthemmoi.Text = "Thêm";
			this.cmdxoa.Anchor = (global::System.Windows.Forms.AnchorStyles.Bottom | global::System.Windows.Forms.AnchorStyles.Left);
			this.cmdxoa.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.cmdxoa.Image = (global::System.Drawing.Image)componentResourceManager.GetObject("cmdxoa.Image");
			this.cmdxoa.Location = new global::System.Drawing.Point(334, 187);
			this.cmdxoa.Name = "cmdxoa";
			this.cmdxoa.Size = new global::System.Drawing.Size(102, 30);
			this.cmdxoa.TabIndex = 9;
			this.cmdxoa.Text = "Xóa";
			this.grdList.AllowEdit = global::Janus.Windows.GridEX.InheritableBoolean.False;
			this.grdList.Anchor = (global::System.Windows.Forms.AnchorStyles.Top | global::System.Windows.Forms.AnchorStyles.Bottom | global::System.Windows.Forms.AnchorStyles.Left | global::System.Windows.Forms.AnchorStyles.Right);
			this.grdList.BackColor = global::System.Drawing.Color.Silver;
			gridEXLayout.LayoutString = componentResourceManager.GetString("grdList_DesignTimeLayout.LayoutString");
			this.grdList.DesignTimeLayout = gridEXLayout;
			this.grdList.DynamicFiltering = true;
			this.grdList.FilterMode = global::Janus.Windows.GridEX.FilterMode.Automatic;
			this.grdList.FilterRowFormatStyle.BackColor = global::System.Drawing.Color.FromArgb(192, 255, 192);
			this.grdList.FocusCellDisplayMode = global::Janus.Windows.GridEX.FocusCellDisplayMode.UseSelectedFormatStyle;
			this.grdList.FocusCellFormatStyle.BackColor = global::System.Drawing.Color.FromArgb(0, 192, 192);
			this.grdList.FocusCellFormatStyle.Font = new global::System.Drawing.Font("Microsoft Sans Serif", 9.75f, global::System.Drawing.FontStyle.Bold);
			this.grdList.FocusCellFormatStyle.FontBold = global::Janus.Windows.GridEX.TriState.True;
			this.grdList.Font = new global::System.Drawing.Font("Arial", 9f);
			this.grdList.FrozenColumns = 3;
			this.grdList.GroupByBoxVisible = false;
			this.grdList.HideSelection = global::Janus.Windows.GridEX.HideSelection.Highlight;
			this.grdList.Location = new global::System.Drawing.Point(7, 174);
			this.grdList.Name = "grdList";
			this.grdList.RecordNavigator = true;
			this.grdList.RowHeaders = global::Janus.Windows.GridEX.InheritableBoolean.True;
			this.grdList.SelectedFormatStyle.BackColor = global::System.Drawing.Color.SteelBlue;
			this.grdList.Size = new global::System.Drawing.Size(989, 284);
			this.grdList.TabIndex = 617;
			this.grdList.TabStop = false;
			this.grdList.VisualStyle = global::Janus.Windows.GridEX.VisualStyle.VS2005;
			this.txtDiachi.Anchor = (global::System.Windows.Forms.AnchorStyles.Top | global::System.Windows.Forms.AnchorStyles.Left | global::System.Windows.Forms.AnchorStyles.Right);
			this.txtDiachi.BackColor = global::System.Drawing.SystemColors.Info;
			this.txtDiachi.BorderStyle = global::System.Windows.Forms.BorderStyle.FixedSingle;
			this.txtDiachi.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.txtDiachi.Location = new global::System.Drawing.Point(568, 118);
			this.txtDiachi.MaxLength = 30;
			this.txtDiachi.Name = "txtDiachi";
			this.txtDiachi.ReadOnly = true;
			this.txtDiachi.Size = new global::System.Drawing.Size(425, 21);
			this.txtDiachi.TabIndex = 616;
			this.txtDiachi.TabStop = false;
			this.label3.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.label3.ForeColor = global::System.Drawing.Color.Red;
			this.label3.Location = new global::System.Drawing.Point(683, 67);
			this.label3.Name = "label3";
			this.label3.Size = new global::System.Drawing.Size(85, 21);
			this.label3.TabIndex = 615;
			this.label3.Text = "Ngày khám:";
			this.label3.TextAlign = global::System.Drawing.ContentAlignment.MiddleRight;
			this.dtCreateDate.Anchor = (global::System.Windows.Forms.AnchorStyles.Top | global::System.Windows.Forms.AnchorStyles.Left | global::System.Windows.Forms.AnchorStyles.Right);
			this.dtCreateDate.BackColor = global::System.Drawing.SystemColors.Info;
			this.dtCreateDate.CustomFormat = "dd/MM/yyyy";
			this.dtCreateDate.DateFormat = global::Janus.Windows.CalendarCombo.DateFormat.Custom;
			this.dtCreateDate.DropDownCalendar.Name = "";
			this.dtCreateDate.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.dtCreateDate.Location = new global::System.Drawing.Point(774, 67);
			this.dtCreateDate.Name = "dtCreateDate";
			this.dtCreateDate.ReadOnly = true;
			this.dtCreateDate.ShowUpDown = true;
			this.dtCreateDate.Size = new global::System.Drawing.Size(219, 21);
			this.dtCreateDate.TabIndex = 613;
			this.dtCreateDate.TabStop = false;
			this.dtCreateDate.Value = new global::System.DateTime(2013, 9, 23, 0, 0, 0, 0);
			this.dtpInputDate.Anchor = (global::System.Windows.Forms.AnchorStyles.Top | global::System.Windows.Forms.AnchorStyles.Left | global::System.Windows.Forms.AnchorStyles.Right);
			this.dtpInputDate.BackColor = global::System.Drawing.Color.White;
			this.dtpInputDate.CustomFormat = "dd/MM/yyyy";
			this.dtpInputDate.DateFormat = global::Janus.Windows.CalendarCombo.DateFormat.Custom;
			this.dtpInputDate.DropDownCalendar.Name = "";
			this.dtpInputDate.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.dtpInputDate.Location = new global::System.Drawing.Point(774, 67);
			this.dtpInputDate.Name = "dtpInputDate";
			this.dtpInputDate.ReadOnly = true;
			this.dtpInputDate.ShowUpDown = true;
			this.dtpInputDate.Size = new global::System.Drawing.Size(219, 21);
			this.dtpInputDate.TabIndex = 614;
			this.dtpInputDate.TabStop = false;
			this.dtpInputDate.Value = new global::System.DateTime(2013, 9, 23, 0, 0, 0, 0);
			this.dtpInputDate.Visible = false;
			this.panel1.Controls.Add(this.pnlTieuDe);
			this.panel1.Dock = global::System.Windows.Forms.DockStyle.Top;
			this.panel1.Location = new global::System.Drawing.Point(0, 0);
			this.panel1.Name = "panel1";
			this.panel1.Size = new global::System.Drawing.Size(1008, 44);
			this.panel1.TabIndex = 599;
			this.pnlTieuDe.Controls.Add(this.label18);
			this.pnlTieuDe.Controls.Add(this.panel4);
			this.pnlTieuDe.Dock = global::System.Windows.Forms.DockStyle.Fill;
			this.pnlTieuDe.Location = new global::System.Drawing.Point(0, 0);
			this.pnlTieuDe.Name = "pnlTieuDe";
			this.pnlTieuDe.Size = new global::System.Drawing.Size(1008, 44);
			this.pnlTieuDe.TabIndex = 600;
			this.label18.Dock = global::System.Windows.Forms.DockStyle.Fill;
			this.label18.Font = new global::System.Drawing.Font("Arial", 18f, global::System.Drawing.FontStyle.Bold, global::System.Drawing.GraphicsUnit.Point, 0);
			this.label18.ForeColor = global::System.Drawing.Color.FromArgb(64, 64, 64);
			this.label18.Location = new global::System.Drawing.Point(73, 0);
			this.label18.Name = "label18";
			this.label18.Size = new global::System.Drawing.Size(935, 44);
			this.label18.TabIndex = 386;
			this.label18.Text = "QUẢN LÝ HỒ SƠ ĐỐI TƯỢNG KHÁM CHỮA BỆNH CỦA BỆNH NHÂN";
			this.label18.TextAlign = global::System.Drawing.ContentAlignment.MiddleCenter;
			this.panel4.BackgroundImage = (global::System.Drawing.Image)componentResourceManager.GetObject("panel4.BackgroundImage");
			this.panel4.BackgroundImageLayout = global::System.Windows.Forms.ImageLayout.Zoom;
			this.panel4.Dock = global::System.Windows.Forms.DockStyle.Left;
			this.panel4.Location = new global::System.Drawing.Point(0, 0);
			this.panel4.Name = "panel4";
			this.panel4.Size = new global::System.Drawing.Size(73, 44);
			this.panel4.TabIndex = 0;
			this.vbLine1._FontColor = global::System.Drawing.Color.FromArgb(64, 64, 64);
			this.vbLine1.Anchor = (global::System.Windows.Forms.AnchorStyles.Top | global::System.Windows.Forms.AnchorStyles.Left | global::System.Windows.Forms.AnchorStyles.Right);
			this.vbLine1.BackColor = global::System.Drawing.Color.Transparent;
			this.vbLine1.Font = new global::System.Drawing.Font("Microsoft Sans Serif", 9.75f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.vbLine1.FontText = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.vbLine1.ForeColor = global::System.Drawing.Color.FromArgb(64, 64, 64);
			this.vbLine1.Location = new global::System.Drawing.Point(7, 44);
			this.vbLine1.Margin = new global::System.Windows.Forms.Padding(4);
			this.vbLine1.Name = "vbLine1";
			this.vbLine1.Size = new global::System.Drawing.Size(994, 22);
			this.vbLine1.TabIndex = 596;
			this.vbLine1.TabStop = false;
			this.vbLine1.YourText = "Thông tin đăng ký KCB";
			this.label14.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.label14.Location = new global::System.Drawing.Point(479, 70);
			this.label14.Name = "label14";
			this.label14.Size = new global::System.Drawing.Size(87, 21);
			this.label14.TabIndex = 412;
			this.label14.Text = "Lần khám thứ:";
			this.txtSolankham.BackColor = global::System.Drawing.SystemColors.Info;
			this.txtSolankham.BorderStyle = global::System.Windows.Forms.BorderStyle.FixedSingle;
			this.txtSolankham.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Bold, global::System.Drawing.GraphicsUnit.Point, 0);
			this.txtSolankham.ForeColor = global::System.Drawing.Color.Black;
			this.txtSolankham.Location = new global::System.Drawing.Point(568, 68);
			this.txtSolankham.MaxLength = 8;
			this.txtSolankham.Name = "txtSolankham";
			this.txtSolankham.ReadOnly = true;
			this.txtSolankham.Size = new global::System.Drawing.Size(111, 21);
			this.txtSolankham.TabIndex = 0;
			this.txtSolankham.TabStop = false;
			this.txtSolankham.Text = "2";
			this.txtSolankham.TextAlign = global::System.Windows.Forms.HorizontalAlignment.Center;
			this.txtMaLankham.BorderStyle = global::System.Windows.Forms.BorderStyle.FixedSingle;
			this.txtMaLankham.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Bold, global::System.Drawing.GraphicsUnit.Point, 0);
			this.txtMaLankham.ForeColor = global::System.Drawing.Color.Black;
			this.txtMaLankham.Location = new global::System.Drawing.Point(336, 66);
			this.txtMaLankham.MaxLength = 8;
			this.txtMaLankham.Name = "txtMaLankham";
			this.txtMaLankham.Size = new global::System.Drawing.Size(137, 21);
			this.txtMaLankham.TabIndex = 0;
			this.txtMaLankham.TabStop = false;
			this.txtMaLankham.Text = "14000001";
			this.txtMaLankham.TextAlign = global::System.Windows.Forms.HorizontalAlignment.Center;
			this.txtMaBN.BorderStyle = global::System.Windows.Forms.BorderStyle.FixedSingle;
			this.txtMaBN.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Bold, global::System.Drawing.GraphicsUnit.Point, 0);
			this.txtMaBN.ForeColor = global::System.Drawing.Color.Black;
			this.txtMaBN.Location = new global::System.Drawing.Point(124, 69);
			this.txtMaBN.MaxLength = 10;
			this.txtMaBN.Name = "txtMaBN";
			this.txtMaBN.Size = new global::System.Drawing.Size(126, 21);
			this.txtMaBN.TabIndex = 0;
			this.txtMaBN.TabStop = false;
			this.txtMaBN.Text = "123456";
			this.txtMaBN.TextAlign = global::System.Windows.Forms.HorizontalAlignment.Center;
			this.label1.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Bold, global::System.Drawing.GraphicsUnit.Point, 0);
			this.label1.ForeColor = global::System.Drawing.Color.Black;
			this.label1.Location = new global::System.Drawing.Point(14, 69);
			this.label1.Name = "label1";
			this.label1.Size = new global::System.Drawing.Size(107, 21);
			this.label1.TabIndex = 0;
			this.label1.Text = "Mã Bệnh nhân :";
			this.label1.TextAlign = global::System.Drawing.ContentAlignment.MiddleRight;
			this.label2.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Bold, global::System.Drawing.GraphicsUnit.Point, 0);
			this.label2.ForeColor = global::System.Drawing.Color.Black;
			this.label2.Location = new global::System.Drawing.Point(261, 66);
			this.label2.Name = "label2";
			this.label2.Size = new global::System.Drawing.Size(72, 21);
			this.label2.TabIndex = 2;
			this.label2.Text = "Mã khám :";
			this.label2.TextAlign = global::System.Drawing.ContentAlignment.MiddleRight;
			this.txtTEN_BN.BackColor = global::System.Drawing.SystemColors.Info;
			this.txtTEN_BN.BorderStyle = global::System.Windows.Forms.BorderStyle.FixedSingle;
			this.txtTEN_BN.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Bold, global::System.Drawing.GraphicsUnit.Point, 0);
			this.txtTEN_BN.Location = new global::System.Drawing.Point(124, 93);
			this.txtTEN_BN.Name = "txtTEN_BN";
			this.txtTEN_BN.ReadOnly = true;
			this.txtTEN_BN.Size = new global::System.Drawing.Size(348, 21);
			this.txtTEN_BN.TabIndex = 13;
			this.txtTEN_BN.TabStop = false;
			this.txtNamSinh.BackColor = global::System.Drawing.SystemColors.Info;
			this.txtNamSinh.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.txtNamSinh.Location = new global::System.Drawing.Point(568, 93);
			this.txtNamSinh.MaxLength = 4;
			this.txtNamSinh.Name = "txtNamSinh";
			this.txtNamSinh.Numeric = true;
			this.txtNamSinh.ReadOnly = true;
			this.txtNamSinh.Size = new global::System.Drawing.Size(111, 21);
			this.txtNamSinh.TabIndex = 14;
			this.txtNamSinh.TabStop = false;
			this.txtNamSinh.TextAlignment = global::Janus.Windows.GridEX.TextAlignment.Center;
			this.dtpBOD.CustomFormat = "dd/MM/yyyy";
			this.dtpBOD.DateFormat = global::Janus.Windows.CalendarCombo.DateFormat.Custom;
			this.dtpBOD.DropDownCalendar.Name = "";
			this.dtpBOD.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Bold, global::System.Drawing.GraphicsUnit.Point, 0);
			this.dtpBOD.Location = new global::System.Drawing.Point(568, 93);
			this.dtpBOD.MinDate = new global::System.DateTime(1950, 2, 1, 0, 0, 0, 0);
			this.dtpBOD.Name = "dtpBOD";
			this.dtpBOD.ShowUpDown = true;
			this.dtpBOD.Size = new global::System.Drawing.Size(111, 21);
			this.dtpBOD.TabIndex = 14;
			this.dtpBOD.Value = new global::System.DateTime(2013, 9, 23, 0, 0, 0, 0);
			this.dtpBOD.Visible = false;
			this.lblHoten.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.lblHoten.ForeColor = global::System.Drawing.Color.Black;
			this.lblHoten.Location = new global::System.Drawing.Point(14, 92);
			this.lblHoten.Name = "lblHoten";
			this.lblHoten.Size = new global::System.Drawing.Size(108, 21);
			this.lblHoten.TabIndex = 387;
			this.lblHoten.Text = "Tên BN :";
			this.lblHoten.TextAlign = global::System.Drawing.ContentAlignment.MiddleRight;
			this.label12.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.label12.Location = new global::System.Drawing.Point(254, 117);
			this.label12.Name = "label12";
			this.label12.Size = new global::System.Drawing.Size(76, 21);
			this.label12.TabIndex = 407;
			this.label12.Text = "Số CMT:";
			this.label12.TextAlign = global::System.Drawing.ContentAlignment.MiddleRight;
			this.label46.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.label46.ForeColor = global::System.Drawing.Color.Black;
			this.label46.Location = new global::System.Drawing.Point(683, 93);
			this.label46.Name = "label46";
			this.label46.Size = new global::System.Drawing.Size(85, 15);
			this.label46.TabIndex = 4;
			this.label46.Text = "Tuổi";
			this.label46.TextAlign = global::System.Drawing.ContentAlignment.MiddleRight;
			this.txtCMT.BackColor = global::System.Drawing.SystemColors.Info;
			this.txtCMT.BorderStyle = global::System.Windows.Forms.BorderStyle.FixedSingle;
			this.txtCMT.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.txtCMT.Location = new global::System.Drawing.Point(336, 118);
			this.txtCMT.MaxLength = 30;
			this.txtCMT.Name = "txtCMT";
			this.txtCMT.ReadOnly = true;
			this.txtCMT.Size = new global::System.Drawing.Size(137, 21);
			this.txtCMT.TabIndex = 17;
			this.txtCMT.TabStop = false;
			this.txtTuoi.Anchor = (global::System.Windows.Forms.AnchorStyles.Top | global::System.Windows.Forms.AnchorStyles.Left | global::System.Windows.Forms.AnchorStyles.Right);
			this.txtTuoi.BackColor = global::System.Drawing.SystemColors.Info;
			this.txtTuoi.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Bold, global::System.Drawing.GraphicsUnit.Point, 0);
			this.txtTuoi.Location = new global::System.Drawing.Point(774, 92);
			this.txtTuoi.MaxLength = 3;
			this.txtTuoi.Name = "txtTuoi";
			this.txtTuoi.Numeric = true;
			this.txtTuoi.ReadOnly = true;
			this.txtTuoi.Size = new global::System.Drawing.Size(219, 21);
			this.txtTuoi.TabIndex = 15;
			this.txtTuoi.TabStop = false;
			this.txtTuoi.TextAlignment = global::Janus.Windows.GridEX.TextAlignment.Center;
			this.lblDiachiBN.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.lblDiachiBN.ForeColor = global::System.Drawing.Color.FromArgb(64, 64, 64);
			this.lblDiachiBN.Location = new global::System.Drawing.Point(483, 117);
			this.lblDiachiBN.Name = "lblDiachiBN";
			this.lblDiachiBN.Size = new global::System.Drawing.Size(85, 21);
			this.lblDiachiBN.TabIndex = 583;
			this.lblDiachiBN.Text = "Địa chỉ:";
			this.lblDiachiBN.TextAlign = global::System.Drawing.ContentAlignment.MiddleRight;
			this.label8.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.label8.ForeColor = global::System.Drawing.Color.Black;
			this.label8.Location = new global::System.Drawing.Point(483, 92);
			this.label8.Name = "label8";
			this.label8.Size = new global::System.Drawing.Size(85, 21);
			this.label8.TabIndex = 448;
			this.label8.Text = "Năm sinh:";
			this.label8.TextAlign = global::System.Drawing.ContentAlignment.MiddleRight;
			this.cboPatientSex.BackColor = global::System.Drawing.SystemColors.Info;
			this.cboPatientSex.ComboStyle = global::Janus.Windows.EditControls.ComboStyle.DropDownList;
			this.cboPatientSex.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Bold, global::System.Drawing.GraphicsUnit.Point, 0);
			uicomboBoxItem4.FormatStyle.Alpha = 0;
			uicomboBoxItem4.IsSeparator = false;
			uicomboBoxItem4.Text = "Nam";
			uicomboBoxItem4.Value = 0;
			uicomboBoxItem5.FormatStyle.Alpha = 0;
			uicomboBoxItem5.IsSeparator = false;
			uicomboBoxItem5.Text = "Nữ";
			uicomboBoxItem5.Value = 1;
			uicomboBoxItem6.FormatStyle.Alpha = 0;
			uicomboBoxItem6.IsSeparator = false;
			uicomboBoxItem6.Text = "Khác";
			uicomboBoxItem6.Value = 2;
			this.cboPatientSex.Items.AddRange(new global::Janus.Windows.EditControls.UIComboBoxItem[]
			{
				uicomboBoxItem4,
				uicomboBoxItem5,
				uicomboBoxItem6
			});
			this.cboPatientSex.Location = new global::System.Drawing.Point(124, 118);
			this.cboPatientSex.Name = "cboPatientSex";
			this.cboPatientSex.ReadOnly = true;
			this.cboPatientSex.Size = new global::System.Drawing.Size(126, 21);
			this.cboPatientSex.TabIndex = 16;
			this.cboPatientSex.TabStop = false;
			this.cboPatientSex.Text = "Giới tính";
			this.label11.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.label11.ForeColor = global::System.Drawing.Color.Black;
			this.label11.Location = new global::System.Drawing.Point(14, 117);
			this.label11.Name = "label11";
			this.label11.Size = new global::System.Drawing.Size(108, 21);
			this.label11.TabIndex = 404;
			this.label11.Text = "Giới tính";
			this.label11.TextAlign = global::System.Drawing.ContentAlignment.MiddleRight;
			this.vbLine2._FontColor = global::System.Drawing.Color.FromArgb(64, 64, 64);
			this.vbLine2.Anchor = (global::System.Windows.Forms.AnchorStyles.Top | global::System.Windows.Forms.AnchorStyles.Left | global::System.Windows.Forms.AnchorStyles.Right);
			this.vbLine2.BackColor = global::System.Drawing.Color.Transparent;
			this.vbLine2.Font = new global::System.Drawing.Font("Microsoft Sans Serif", 9.75f, global::System.Drawing.FontStyle.Bold, global::System.Drawing.GraphicsUnit.Point, 0);
			this.vbLine2.FontText = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Bold, global::System.Drawing.GraphicsUnit.Point, 0);
			this.vbLine2.ForeColor = global::System.Drawing.Color.FromArgb(64, 64, 64);
			this.vbLine2.Location = new global::System.Drawing.Point(3, 145);
			this.vbLine2.Margin = new global::System.Windows.Forms.Padding(4);
			this.vbLine2.Name = "vbLine2";
			this.vbLine2.Size = new global::System.Drawing.Size(998, 22);
			this.vbLine2.TabIndex = 597;
			this.vbLine2.TabStop = false;
			this.vbLine2.YourText = "Lịch sử thay đổi đối tượng KCB của Bệnh nhân";
			this.pnlBottom.Controls.Add(this.cmdExit);
			this.pnlBottom.Controls.Add(this.cmdSave);
			this.pnlBottom.Controls.Add(this.lblMsg);
			this.pnlBottom.Dock = global::System.Windows.Forms.DockStyle.Bottom;
			this.pnlBottom.Location = new global::System.Drawing.Point(0, 691);
			this.pnlBottom.Name = "pnlBottom";
			this.pnlBottom.Size = new global::System.Drawing.Size(1008, 39);
			this.pnlBottom.TabIndex = 596;
			this.chkTudongthemmoi.Anchor = (global::System.Windows.Forms.AnchorStyles.Bottom | global::System.Windows.Forms.AnchorStyles.Left);
			this.chkTudongthemmoi.AutoSize = true;
			this.chkTudongthemmoi.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.chkTudongthemmoi.Location = new global::System.Drawing.Point(568, 197);
			this.chkTudongthemmoi.Name = "chkTudongthemmoi";
			this.chkTudongthemmoi.Size = new global::System.Drawing.Size(177, 19);
			this.chkTudongthemmoi.TabIndex = 33;
			this.chkTudongthemmoi.TabStop = false;
			this.chkTudongthemmoi.Text = "Tự động thêm mới liên tục?";
			this.chkTudongthemmoi.UseVisualStyleBackColor = true;
			this.cmdExit.Anchor = (global::System.Windows.Forms.AnchorStyles.Bottom | global::System.Windows.Forms.AnchorStyles.Right);
			this.cmdExit.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.cmdExit.Image = (global::System.Drawing.Image)componentResourceManager.GetObject("cmdExit.Image");
			this.cmdExit.ImageSize = new global::System.Drawing.Size(24, 24);
			this.cmdExit.Location = new global::System.Drawing.Point(860, 3);
			this.cmdExit.Name = "cmdExit";
			this.cmdExit.Size = new global::System.Drawing.Size(136, 34);
			this.cmdExit.TabIndex = 11;
			this.cmdExit.Text = "Thoát (Esc)";
			this.cmdExit.ToolTipText = "Nhấn vào đây để thêm mới Bệnh nhân";
			this.cmdSave.Anchor = (global::System.Windows.Forms.AnchorStyles.Bottom | global::System.Windows.Forms.AnchorStyles.Right);
			this.cmdSave.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.cmdSave.Image = (global::System.Drawing.Image)componentResourceManager.GetObject("cmdSave.Image");
			this.cmdSave.ImageSize = new global::System.Drawing.Size(24, 24);
			this.cmdSave.Location = new global::System.Drawing.Point(709, 3);
			this.cmdSave.Name = "cmdSave";
			this.cmdSave.Size = new global::System.Drawing.Size(145, 34);
			this.cmdSave.TabIndex = 10;
			this.cmdSave.Text = "Chấp nhận (Ctrl+S)";
			this.cmdSave.ToolTipText = "Nhấn vào đây để lưu thông tin bệnh nhân";
			this.toolTip1.IsBalloon = true;
			this.toolTip1.ToolTipTitle = "Trợ giúp";
			this.errorProvider1.ContainerControl = this;
			this.ucBHYT1.Anchor = (global::System.Windows.Forms.AnchorStyles.Bottom | global::System.Windows.Forms.AnchorStyles.Left | global::System.Windows.Forms.AnchorStyles.Right);
			this.ucBHYT1.GetSoBHYT = "";
			this.ucBHYT1.IsBHYT = true;
			this.ucBHYT1.Location = new global::System.Drawing.Point(-2, 32);
			this.ucBHYT1.Name = "ucBHYT1";
			this.ucBHYT1.Size = new global::System.Drawing.Size(1002, 148);
			this.ucBHYT1.TabIndex = 4;
			base.AutoScaleDimensions = new global::System.Drawing.SizeF(6f, 13f);
			base.AutoScaleMode = global::System.Windows.Forms.AutoScaleMode.Font;
			base.ClientSize = new global::System.Drawing.Size(1008, 730);
			base.Controls.Add(this.pnlMain);
			base.KeyPreview = true;
			base.Name = "frm_QlyLsuthaydoiDoituongKCB";
			base.ShowIcon = false;
			this.Text = "Quản lý hồ sơ thay đổi đối tượng khám chữa bệnh của Bệnh nhân";
			this.pnlMain.ResumeLayout(false);
			this.pnlRight.ResumeLayout(false);
			this.panel2.ResumeLayout(false);
			this.panel2.PerformLayout();
			this.pnlAct.ResumeLayout(false);
			this.pnlAct.PerformLayout();
			((global::System.ComponentModel.ISupportInitialize)this.grdList).EndInit();
			this.panel1.ResumeLayout(false);
			this.pnlTieuDe.ResumeLayout(false);
			this.pnlBottom.ResumeLayout(false);
			((global::System.ComponentModel.ISupportInitialize)this.errorProvider1).EndInit();
			base.ResumeLayout(false);
		}

		// Token: 0x040010B7 RID: 4279
		private global::System.ComponentModel.IContainer components = null;

		// Token: 0x040010B8 RID: 4280
		private global::System.Windows.Forms.Panel pnlMain;

		// Token: 0x040010B9 RID: 4281
		private global::System.Windows.Forms.Panel pnlRight;

		// Token: 0x040010BA RID: 4282
		private global::System.Windows.Forms.Panel panel2;

		// Token: 0x040010BB RID: 4283
		private global::System.Windows.Forms.TextBox txtDiachi;

		// Token: 0x040010BC RID: 4284
		private global::System.Windows.Forms.Label label3;

		// Token: 0x040010BD RID: 4285
		private global::Janus.Windows.CalendarCombo.CalendarCombo dtCreateDate;

		// Token: 0x040010BE RID: 4286
		private global::Janus.Windows.CalendarCombo.CalendarCombo dtpInputDate;

		// Token: 0x040010BF RID: 4287
		private global::Janus.Windows.EditControls.UIButton cmdSua;

		// Token: 0x040010C0 RID: 4288
		private global::Janus.Windows.EditControls.UIButton cmdthemmoi;

		// Token: 0x040010C1 RID: 4289
		private global::Janus.Windows.EditControls.UIButton cmdxoa;

		// Token: 0x040010C2 RID: 4290
		private global::System.Windows.Forms.Label label39;

		// Token: 0x040010C3 RID: 4291
		public global::Janus.Windows.CalendarCombo.CalendarCombo dtToDate;

		// Token: 0x040010C4 RID: 4292
		private global::System.Windows.Forms.Label label40;

		// Token: 0x040010C5 RID: 4293
		public global::Janus.Windows.CalendarCombo.CalendarCombo dtFromDate;

		// Token: 0x040010C6 RID: 4294
		private global::VNS.HIS.UCs.AutoCompleteTextbox txtNoichuyenden;

		// Token: 0x040010C7 RID: 4295
		private global::Janus.Windows.EditControls.UIButton cmdGetBV;

		// Token: 0x040010C8 RID: 4296
		private global::Janus.Windows.EditControls.UIComboBox cboDoituongKCB;

		// Token: 0x040010C9 RID: 4297
		private global::System.Windows.Forms.Panel panel1;

		// Token: 0x040010CA RID: 4298
		private global::System.Windows.Forms.Panel pnlTieuDe;

		// Token: 0x040010CB RID: 4299
		private global::System.Windows.Forms.Label label18;

		// Token: 0x040010CC RID: 4300
		private global::System.Windows.Forms.Panel panel4;

		// Token: 0x040010CD RID: 4301
		private global::VNS.UCs.VBLine vbLine2;

		// Token: 0x040010CE RID: 4302
		private global::VNS.UCs.VBLine vbLine1;

		// Token: 0x040010CF RID: 4303
		private global::System.Windows.Forms.Label label14;

		// Token: 0x040010D0 RID: 4304
		private global::System.Windows.Forms.TextBox txtSolankham;

		// Token: 0x040010D1 RID: 4305
		private global::System.Windows.Forms.Label lblDoituongKCB;

		// Token: 0x040010D2 RID: 4306
		public global::System.Windows.Forms.TextBox txtMaLankham;

		// Token: 0x040010D3 RID: 4307
		public global::System.Windows.Forms.TextBox txtMaBN;

		// Token: 0x040010D4 RID: 4308
		private global::Janus.Windows.EditControls.UICheckBox chkChuyenVien;

		// Token: 0x040010D5 RID: 4309
		private global::System.Windows.Forms.Label label1;

		// Token: 0x040010D6 RID: 4310
		private global::System.Windows.Forms.Label label2;

		// Token: 0x040010D7 RID: 4311
		private global::System.Windows.Forms.TextBox txtTEN_BN;

		// Token: 0x040010D8 RID: 4312
		private global::Janus.Windows.GridEX.EditControls.MaskedEditBox txtNamSinh;

		// Token: 0x040010D9 RID: 4313
		private global::Janus.Windows.CalendarCombo.CalendarCombo dtpBOD;

		// Token: 0x040010DA RID: 4314
		private global::System.Windows.Forms.Label lblHoten;

		// Token: 0x040010DB RID: 4315
		private global::System.Windows.Forms.Label label12;

		// Token: 0x040010DC RID: 4316
		private global::System.Windows.Forms.Label label46;

		// Token: 0x040010DD RID: 4317
		private global::System.Windows.Forms.TextBox txtCMT;

		// Token: 0x040010DE RID: 4318
		private global::Janus.Windows.GridEX.EditControls.MaskedEditBox txtTuoi;

		// Token: 0x040010DF RID: 4319
		private global::System.Windows.Forms.Label lblDiachiBN;

		// Token: 0x040010E0 RID: 4320
		private global::System.Windows.Forms.Label label8;

		// Token: 0x040010E1 RID: 4321
		private global::Janus.Windows.EditControls.UIComboBox cboPatientSex;

		// Token: 0x040010E2 RID: 4322
		private global::System.Windows.Forms.Label label11;

		// Token: 0x040010E3 RID: 4323
		private global::VNS.HIS.UI.Forms.Dungchung.UCs.ucBHYT ucBHYT1;

		// Token: 0x040010E4 RID: 4324
		private global::System.Windows.Forms.Panel pnlBottom;

		// Token: 0x040010E5 RID: 4325
		private global::System.Windows.Forms.Label lblMsg;

		// Token: 0x040010E6 RID: 4326
		private global::System.Windows.Forms.CheckBox chkTudongthemmoi;

		// Token: 0x040010E7 RID: 4327
		private global::Janus.Windows.EditControls.UIButton cmdExit;

		// Token: 0x040010E8 RID: 4328
		private global::Janus.Windows.EditControls.UIButton cmdSave;

		// Token: 0x040010E9 RID: 4329
		private global::Janus.Windows.GridEX.GridEX grdList;

		// Token: 0x040010EA RID: 4330
		private global::System.Windows.Forms.ToolTip toolTip1;

		// Token: 0x040010EB RID: 4331
		private global::System.Windows.Forms.ErrorProvider errorProvider1;

		// Token: 0x040010EC RID: 4332
		private global::Janus.Windows.EditControls.UIButton cmdGhi;

		// Token: 0x040010ED RID: 4333
		private global::Janus.Windows.EditControls.UIButton cmdHuy;

		// Token: 0x040010EE RID: 4334
		private global::System.Windows.Forms.Panel pnlAct;
	}
}
