namespace VNS.HIS.UI.DANHMUC
{
	// Token: 0x02000100 RID: 256
	public partial class frm_themmoi_dichvucls_chitiet : global::System.Windows.Forms.Form
	{
		// Token: 0x06001AF0 RID: 6896 RVA: 0x0034DAA8 File Offset: 0x0034BCA8
		protected override void Dispose(bool disposing)
		{
			if (disposing && this.components != null)
			{
				this.components.Dispose();
			}
			base.Dispose(disposing);
		}

		// Token: 0x06001AF1 RID: 6897 RVA: 0x0034DAE0 File Offset: 0x0034BCE0
		private void InitializeComponent()
		{
			this.components = new global::System.ComponentModel.Container();
			global::System.ComponentModel.ComponentResourceManager componentResourceManager = new global::System.ComponentModel.ComponentResourceManager(typeof(global::VNS.HIS.UI.DANHMUC.frm_themmoi_dichvucls_chitiet));
			global::Janus.Windows.GridEX.GridEXLayout gridEXLayout = new global::Janus.Windows.GridEX.GridEXLayout();
			global::Janus.Windows.GridEX.GridEXLayout gridEXLayout2 = new global::Janus.Windows.GridEX.GridEXLayout();
			this.grpControl = new global::System.Windows.Forms.GroupBox();
			this.label35 = new global::System.Windows.Forms.Label();
			this.label34 = new global::System.Windows.Forms.Label();
			this.label33 = new global::System.Windows.Forms.Label();
			this.label32 = new global::System.Windows.Forms.Label();
			this.txtmamay = new global::System.Windows.Forms.TextBox();
			this.txtmachiso = new global::System.Windows.Forms.TextBox();
			this.txttenchiso = new global::System.Windows.Forms.TextBox();
			this.txtmadichvu = new global::System.Windows.Forms.TextBox();
			this.label30 = new global::System.Windows.Forms.Label();
			this.label29 = new global::System.Windows.Forms.Label();
			this.label28 = new global::System.Windows.Forms.Label();
			this.dtpNgayKetthuc = new global::Janus.Windows.CalendarCombo.CalendarCombo();
			this.lblMsg = new global::System.Windows.Forms.Label();
			this.dtpNgayHieuLuc = new global::Janus.Windows.CalendarCombo.CalendarCombo();
			this.dtpNgayCongBo = new global::Janus.Windows.CalendarCombo.CalendarCombo();
			this.label27 = new global::System.Windows.Forms.Label();
			this.label26 = new global::System.Windows.Forms.Label();
			this.txtppvocam = new global::VNS.HIS.UCs.AutoCompleteTextbox_Danhmucchung();
			this.txtloaipttt = new global::VNS.HIS.UCs.AutoCompleteTextbox_Danhmucchung();
			this.label25 = new global::System.Windows.Forms.Label();
			this.txtsttbhyt = new global::System.Windows.Forms.TextBox();
			this.txtmaqd = new global::System.Windows.Forms.TextBox();
			this.label24 = new global::System.Windows.Forms.Label();
			this.txtNhominphoiBHYT = new global::VNS.HIS.UCs.AutoCompleteTextbox_Danhmucchung();
			this.uiTab1 = new global::Janus.Windows.UI.Tab.UITab();
			this.uiTabPage3 = new global::Janus.Windows.UI.Tab.UITabPage();
			this.txtMauKQ = new global::VNS.HIS.UCs.AutoCompleteTextbox_Danhmucchung();
			this.grdMauKQ = new global::Janus.Windows.GridEX.GridEX();
			this.ctxMauKQ = new global::System.Windows.Forms.ContextMenuStrip(this.components);
			this.mnuMacdinh = new global::System.Windows.Forms.ToolStripMenuItem();
			this.tabPhieuDieuTri = new global::Janus.Windows.UI.Tab.UITabPage();
			this.txtDichvu = new global::VNS.HIS.UCs.AutoCompleteTextbox();
			this.vbLine2 = new global::VNS.UCs.VBLine();
			this.grdDanhsachCamChidinhChungphieu = new global::Janus.Windows.GridEX.GridEX();
			this.uiTabPage1 = new global::Janus.Windows.UI.Tab.UITabPage();
			this.txtServiceDetailName = new global::System.Windows.Forms.TextBox();
			this.lblServiceDetail = new global::System.Windows.Forms.Label();
			this.txtServiceDetailCode = new global::System.Windows.Forms.TextBox();
			this.label1 = new global::System.Windows.Forms.Label();
			this.chkKiemnghiem = new global::System.Windows.Forms.CheckBox();
			this.txtMaBhyt = new global::System.Windows.Forms.TextBox();
			this.label22 = new global::System.Windows.Forms.Label();
			this.txtLoaiDichvu = new global::VNS.HIS.UCs.AutoCompleteTextbox();
			this.txtDichvuCha = new global::VNS.HIS.UCs.AutoCompleteTextbox();
			this.chkSingle = new global::System.Windows.Forms.CheckBox();
			this.label21 = new global::System.Windows.Forms.Label();
			this.txtKihieuDat = new global::System.Windows.Forms.TextBox();
			this.label19 = new global::System.Windows.Forms.Label();
			this.label20 = new global::System.Windows.Forms.Label();
			this.vbLine1 = new global::VNS.UCs.VBLine();
			this.txtPhuongphapthu = new global::VNS.HIS.UCs.AutoCompleteTextbox_Danhmucchung();
			this.txtsoluongchitieu = new global::MaskedTextBox.MaskedTextBox();
			this.chkLachiphithem = new global::System.Windows.Forms.CheckBox();
			this.cboDepartment = new global::System.Windows.Forms.ComboBox();
			this.cboPhongthuchien = new global::System.Windows.Forms.ComboBox();
			this.label16 = new global::System.Windows.Forms.Label();
			this.chkCochitiet = new global::System.Windows.Forms.CheckBox();
			this.txtGiaBHYT = new global::MaskedTextBox.MaskedTextBox();
			this.label15 = new global::System.Windows.Forms.Label();
			this.txtDongia = new global::MaskedTextBox.MaskedTextBox();
			this.txtPTDT = new global::MaskedTextBox.MaskedTextBox();
			this.txtPTTT = new global::MaskedTextBox.MaskedTextBox();
			this.label17 = new global::System.Windows.Forms.Label();
			this.label18 = new global::System.Windows.Forms.Label();
			this.chkTutuc = new global::Janus.Windows.EditControls.UICheckBox();
			this.txtTenBHYT = new global::System.Windows.Forms.TextBox();
			this.label13 = new global::System.Windows.Forms.Label();
			this.chkTrangthai = new global::System.Windows.Forms.CheckBox();
			this.label6 = new global::System.Windows.Forms.Label();
			this.txtBTNam = new global::System.Windows.Forms.TextBox();
			this.txtBTNu = new global::System.Windows.Forms.TextBox();
			this.txtMotathem = new global::System.Windows.Forms.TextBox();
			this.txtDonvitinh = new global::VNS.HIS.UCs.AutoCompleteTextbox_Danhmucchung();
			this.txtchidan = new global::System.Windows.Forms.TextBox();
			this.label10 = new global::System.Windows.Forms.Label();
			this.label11 = new global::System.Windows.Forms.Label();
			this.label12 = new global::System.Windows.Forms.Label();
			this.cbonhombaocao = new global::System.Windows.Forms.ComboBox();
			this.label4 = new global::System.Windows.Forms.Label();
			this.label7 = new global::System.Windows.Forms.Label();
			this.txtID = new global::System.Windows.Forms.TextBox();
			this.label14 = new global::System.Windows.Forms.Label();
			this.txtIntOrder = new global::System.Windows.Forms.NumericUpDown();
			this.label9 = new global::System.Windows.Forms.Label();
			this.label3 = new global::System.Windows.Forms.Label();
			this.chkHienThi = new global::System.Windows.Forms.CheckBox();
			this.label2 = new global::System.Windows.Forms.Label();
			this.label5 = new global::System.Windows.Forms.Label();
			this.label8 = new global::System.Windows.Forms.Label();
			this.label23 = new global::System.Windows.Forms.Label();
			this.label31 = new global::System.Windows.Forms.Label();
			this.vbLine3 = new global::VNS.UCs.VBLine();
			this.btnNew = new global::Janus.Windows.EditControls.UIButton();
			this.cmdExit = new global::Janus.Windows.EditControls.UIButton();
			this.toolTip1 = new global::System.Windows.Forms.ToolTip(this.components);
			this.chkThemmoilientuc = new global::Janus.Windows.EditControls.UICheckBox();
			this.grpControl.SuspendLayout();
			((global::System.ComponentModel.ISupportInitialize)this.uiTab1).BeginInit();
			this.uiTab1.SuspendLayout();
			this.uiTabPage3.SuspendLayout();
			((global::System.ComponentModel.ISupportInitialize)this.grdMauKQ).BeginInit();
			this.ctxMauKQ.SuspendLayout();
			this.tabPhieuDieuTri.SuspendLayout();
			((global::System.ComponentModel.ISupportInitialize)this.grdDanhsachCamChidinhChungphieu).BeginInit();
			((global::System.ComponentModel.ISupportInitialize)this.txtIntOrder).BeginInit();
			base.SuspendLayout();
			this.grpControl.Controls.Add(this.label35);
			this.grpControl.Controls.Add(this.label34);
			this.grpControl.Controls.Add(this.label33);
			this.grpControl.Controls.Add(this.label32);
			this.grpControl.Controls.Add(this.txtmamay);
			this.grpControl.Controls.Add(this.txtmachiso);
			this.grpControl.Controls.Add(this.txttenchiso);
			this.grpControl.Controls.Add(this.txtmadichvu);
			this.grpControl.Controls.Add(this.label30);
			this.grpControl.Controls.Add(this.label29);
			this.grpControl.Controls.Add(this.label28);
			this.grpControl.Controls.Add(this.dtpNgayKetthuc);
			this.grpControl.Controls.Add(this.lblMsg);
			this.grpControl.Controls.Add(this.dtpNgayHieuLuc);
			this.grpControl.Controls.Add(this.dtpNgayCongBo);
			this.grpControl.Controls.Add(this.label27);
			this.grpControl.Controls.Add(this.label26);
			this.grpControl.Controls.Add(this.txtppvocam);
			this.grpControl.Controls.Add(this.txtloaipttt);
			this.grpControl.Controls.Add(this.label25);
			this.grpControl.Controls.Add(this.txtsttbhyt);
			this.grpControl.Controls.Add(this.txtmaqd);
			this.grpControl.Controls.Add(this.label24);
			this.grpControl.Controls.Add(this.txtNhominphoiBHYT);
			this.grpControl.Controls.Add(this.uiTab1);
			this.grpControl.Controls.Add(this.txtServiceDetailName);
			this.grpControl.Controls.Add(this.lblServiceDetail);
			this.grpControl.Controls.Add(this.txtServiceDetailCode);
			this.grpControl.Controls.Add(this.label1);
			this.grpControl.Controls.Add(this.chkKiemnghiem);
			this.grpControl.Controls.Add(this.txtMaBhyt);
			this.grpControl.Controls.Add(this.label22);
			this.grpControl.Controls.Add(this.txtLoaiDichvu);
			this.grpControl.Controls.Add(this.txtDichvuCha);
			this.grpControl.Controls.Add(this.chkSingle);
			this.grpControl.Controls.Add(this.label21);
			this.grpControl.Controls.Add(this.txtKihieuDat);
			this.grpControl.Controls.Add(this.label19);
			this.grpControl.Controls.Add(this.label20);
			this.grpControl.Controls.Add(this.vbLine1);
			this.grpControl.Controls.Add(this.txtPhuongphapthu);
			this.grpControl.Controls.Add(this.txtsoluongchitieu);
			this.grpControl.Controls.Add(this.chkLachiphithem);
			this.grpControl.Controls.Add(this.cboDepartment);
			this.grpControl.Controls.Add(this.cboPhongthuchien);
			this.grpControl.Controls.Add(this.label16);
			this.grpControl.Controls.Add(this.chkCochitiet);
			this.grpControl.Controls.Add(this.txtGiaBHYT);
			this.grpControl.Controls.Add(this.label15);
			this.grpControl.Controls.Add(this.txtDongia);
			this.grpControl.Controls.Add(this.txtPTDT);
			this.grpControl.Controls.Add(this.txtPTTT);
			this.grpControl.Controls.Add(this.label17);
			this.grpControl.Controls.Add(this.label18);
			this.grpControl.Controls.Add(this.chkTutuc);
			this.grpControl.Controls.Add(this.txtTenBHYT);
			this.grpControl.Controls.Add(this.label13);
			this.grpControl.Controls.Add(this.chkTrangthai);
			this.grpControl.Controls.Add(this.label6);
			this.grpControl.Controls.Add(this.txtBTNam);
			this.grpControl.Controls.Add(this.txtBTNu);
			this.grpControl.Controls.Add(this.txtMotathem);
			this.grpControl.Controls.Add(this.txtDonvitinh);
			this.grpControl.Controls.Add(this.txtchidan);
			this.grpControl.Controls.Add(this.label10);
			this.grpControl.Controls.Add(this.label11);
			this.grpControl.Controls.Add(this.label12);
			this.grpControl.Controls.Add(this.cbonhombaocao);
			this.grpControl.Controls.Add(this.label4);
			this.grpControl.Controls.Add(this.label7);
			this.grpControl.Controls.Add(this.txtID);
			this.grpControl.Controls.Add(this.label14);
			this.grpControl.Controls.Add(this.txtIntOrder);
			this.grpControl.Controls.Add(this.label9);
			this.grpControl.Controls.Add(this.label3);
			this.grpControl.Controls.Add(this.chkHienThi);
			this.grpControl.Controls.Add(this.label2);
			this.grpControl.Controls.Add(this.label5);
			this.grpControl.Controls.Add(this.label8);
			this.grpControl.Controls.Add(this.label23);
			this.grpControl.Controls.Add(this.label31);
			this.grpControl.Controls.Add(this.vbLine3);
			this.grpControl.Dock = global::System.Windows.Forms.DockStyle.Top;
			this.grpControl.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.grpControl.Location = new global::System.Drawing.Point(0, 0);
			this.grpControl.Name = "grpControl";
			this.grpControl.Size = new global::System.Drawing.Size(1063, 517);
			this.grpControl.TabIndex = 0;
			this.grpControl.TabStop = false;
			this.grpControl.Text = "Thông tin chi tiết";
			this.label35.Location = new global::System.Drawing.Point(-2, 362);
			this.label35.Name = "label35";
			this.label35.Size = new global::System.Drawing.Size(104, 23);
			this.label35.TabIndex = 1675;
			this.label35.Text = "Mã dịch vụ:";
			this.label35.TextAlign = global::System.Drawing.ContentAlignment.MiddleRight;
			this.label34.Location = new global::System.Drawing.Point(317, 362);
			this.label34.Name = "label34";
			this.label34.Size = new global::System.Drawing.Size(104, 23);
			this.label34.TabIndex = 1674;
			this.label34.Text = "Tên chỉ số:";
			this.label34.TextAlign = global::System.Drawing.ContentAlignment.MiddleRight;
			this.label33.Location = new global::System.Drawing.Point(320, 392);
			this.label33.Name = "label33";
			this.label33.Size = new global::System.Drawing.Size(104, 23);
			this.label33.TabIndex = 1673;
			this.label33.Text = "Mã máy:";
			this.label33.TextAlign = global::System.Drawing.ContentAlignment.MiddleRight;
			this.label32.Location = new global::System.Drawing.Point(-3, 390);
			this.label32.Name = "label32";
			this.label32.Size = new global::System.Drawing.Size(104, 23);
			this.label32.TabIndex = 1672;
			this.label32.Text = "Mã chỉ số:";
			this.label32.TextAlign = global::System.Drawing.ContentAlignment.MiddleRight;
			this.txtmamay.BackColor = global::System.Drawing.Color.White;
			this.txtmamay.BorderStyle = global::System.Windows.Forms.BorderStyle.FixedSingle;
			this.txtmamay.CharacterCasing = global::System.Windows.Forms.CharacterCasing.Upper;
			this.txtmamay.Location = new global::System.Drawing.Point(425, 392);
			this.txtmamay.Name = "txtmamay";
			this.txtmamay.Size = new global::System.Drawing.Size(267, 21);
			this.txtmamay.TabIndex = 1669;
			this.txtmachiso.BackColor = global::System.Drawing.Color.White;
			this.txtmachiso.BorderStyle = global::System.Windows.Forms.BorderStyle.FixedSingle;
			this.txtmachiso.CharacterCasing = global::System.Windows.Forms.CharacterCasing.Upper;
			this.txtmachiso.Location = new global::System.Drawing.Point(104, 392);
			this.txtmachiso.Name = "txtmachiso";
			this.txtmachiso.Size = new global::System.Drawing.Size(211, 21);
			this.txtmachiso.TabIndex = 1668;
			this.txttenchiso.BackColor = global::System.Drawing.Color.White;
			this.txttenchiso.BorderStyle = global::System.Windows.Forms.BorderStyle.FixedSingle;
			this.txttenchiso.CharacterCasing = global::System.Windows.Forms.CharacterCasing.Upper;
			this.txttenchiso.Location = new global::System.Drawing.Point(425, 364);
			this.txttenchiso.Name = "txttenchiso";
			this.txttenchiso.Size = new global::System.Drawing.Size(267, 21);
			this.txttenchiso.TabIndex = 1667;
			this.txtmadichvu.BackColor = global::System.Drawing.Color.White;
			this.txtmadichvu.BorderStyle = global::System.Windows.Forms.BorderStyle.FixedSingle;
			this.txtmadichvu.CharacterCasing = global::System.Windows.Forms.CharacterCasing.Upper;
			this.txtmadichvu.Location = new global::System.Drawing.Point(104, 364);
			this.txtmadichvu.Name = "txtmadichvu";
			this.txtmadichvu.Size = new global::System.Drawing.Size(211, 21);
			this.txtmadichvu.TabIndex = 1666;
			this.label30.Location = new global::System.Drawing.Point(521, 131);
			this.label30.Name = "label30";
			this.label30.Size = new global::System.Drawing.Size(58, 23);
			this.label30.TabIndex = 1665;
			this.label30.Text = "Kết thúc:";
			this.label30.TextAlign = global::System.Drawing.ContentAlignment.MiddleRight;
			this.label29.Location = new global::System.Drawing.Point(521, 107);
			this.label29.Name = "label29";
			this.label29.Size = new global::System.Drawing.Size(58, 23);
			this.label29.TabIndex = 1664;
			this.label29.Text = "Hiệu lực:";
			this.label29.TextAlign = global::System.Drawing.ContentAlignment.MiddleRight;
			this.label28.Location = new global::System.Drawing.Point(521, 83);
			this.label28.Name = "label28";
			this.label28.Size = new global::System.Drawing.Size(58, 23);
			this.label28.TabIndex = 1663;
			this.label28.Text = "Công bố:";
			this.label28.TextAlign = global::System.Drawing.ContentAlignment.MiddleRight;
			this.dtpNgayKetthuc.CustomFormat = "dd/MM/yyyy";
			this.dtpNgayKetthuc.DateFormat = global::Janus.Windows.CalendarCombo.DateFormat.Custom;
			this.dtpNgayKetthuc.DropDownCalendar.Name = "";
			this.dtpNgayKetthuc.DropDownCalendar.VisualStyle = global::Janus.Windows.CalendarCombo.VisualStyle.Office2007;
			this.dtpNgayKetthuc.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.dtpNgayKetthuc.IsNullDate = true;
			this.dtpNgayKetthuc.Location = new global::System.Drawing.Point(583, 134);
			this.dtpNgayKetthuc.Name = "dtpNgayKetthuc";
			this.dtpNgayKetthuc.ShowUpDown = true;
			this.dtpNgayKetthuc.Size = new global::System.Drawing.Size(110, 21);
			this.dtpNgayKetthuc.TabIndex = 1662;
			this.dtpNgayKetthuc.VisualStyle = global::Janus.Windows.CalendarCombo.VisualStyle.Office2007;
			this.lblMsg.Font = new global::System.Drawing.Font("Arial", 9.75f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.lblMsg.Location = new global::System.Drawing.Point(217, 486);
			this.lblMsg.Name = "lblMsg";
			this.lblMsg.Size = new global::System.Drawing.Size(475, 29);
			this.lblMsg.TabIndex = 125;
			this.lblMsg.TextAlign = global::System.Drawing.ContentAlignment.MiddleLeft;
			this.dtpNgayHieuLuc.CustomFormat = "dd/MM/yyyy";
			this.dtpNgayHieuLuc.DateFormat = global::Janus.Windows.CalendarCombo.DateFormat.Custom;
			this.dtpNgayHieuLuc.DropDownCalendar.Name = "";
			this.dtpNgayHieuLuc.DropDownCalendar.VisualStyle = global::Janus.Windows.CalendarCombo.VisualStyle.Office2007;
			this.dtpNgayHieuLuc.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.dtpNgayHieuLuc.Location = new global::System.Drawing.Point(583, 110);
			this.dtpNgayHieuLuc.Name = "dtpNgayHieuLuc";
			this.dtpNgayHieuLuc.ShowUpDown = true;
			this.dtpNgayHieuLuc.Size = new global::System.Drawing.Size(110, 21);
			this.dtpNgayHieuLuc.TabIndex = 1661;
			this.dtpNgayHieuLuc.Value = new global::System.DateTime(2014, 9, 28, 0, 0, 0, 0);
			this.dtpNgayHieuLuc.VisualStyle = global::Janus.Windows.CalendarCombo.VisualStyle.Office2007;
			this.dtpNgayCongBo.CustomFormat = "dd/MM/yyyy";
			this.dtpNgayCongBo.DateFormat = global::Janus.Windows.CalendarCombo.DateFormat.Custom;
			this.dtpNgayCongBo.DropDownCalendar.Name = "";
			this.dtpNgayCongBo.DropDownCalendar.VisualStyle = global::Janus.Windows.CalendarCombo.VisualStyle.Office2007;
			this.dtpNgayCongBo.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.dtpNgayCongBo.Location = new global::System.Drawing.Point(583, 85);
			this.dtpNgayCongBo.Name = "dtpNgayCongBo";
			this.dtpNgayCongBo.ShowUpDown = true;
			this.dtpNgayCongBo.Size = new global::System.Drawing.Size(110, 21);
			this.dtpNgayCongBo.TabIndex = 1660;
			this.dtpNgayCongBo.Value = new global::System.DateTime(2014, 9, 28, 0, 0, 0, 0);
			this.dtpNgayCongBo.VisualStyle = global::Janus.Windows.CalendarCombo.VisualStyle.Office2007;
			this.label27.Location = new global::System.Drawing.Point(321, 319);
			this.label27.Name = "label27";
			this.label27.Size = new global::System.Drawing.Size(104, 23);
			this.label27.TabIndex = 1659;
			this.label27.Text = "PP vô cảm:";
			this.label27.TextAlign = global::System.Drawing.ContentAlignment.MiddleRight;
			this.label26.Location = new global::System.Drawing.Point(-11, 317);
			this.label26.Name = "label26";
			this.label26.Size = new global::System.Drawing.Size(113, 23);
			this.label26.TabIndex = 1658;
			this.label26.Text = "Loại  PTTT:";
			this.label26.TextAlign = global::System.Drawing.ContentAlignment.MiddleRight;
			this.txtppvocam._backcolor = global::System.Drawing.SystemColors.Control;
			this.txtppvocam._Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Bold, global::System.Drawing.GraphicsUnit.Point, 0);
			this.txtppvocam._TextAlign = global::System.Windows.Forms.HorizontalAlignment.Left;
			this.txtppvocam.AddValues = true;
			this.txtppvocam.AutoCompleteList = (global::System.Collections.Generic.List<string>)componentResourceManager.GetObject("txtppvocam.AutoCompleteList");
			this.txtppvocam.BorderStyle = global::System.Windows.Forms.BorderStyle.FixedSingle;
			this.txtppvocam.CaseSensitive = false;
			this.txtppvocam.CompareNoID = true;
			this.txtppvocam.DefaultCode = "-1";
			this.txtppvocam.DefaultID = "-1";
			this.txtppvocam.Drug_ID = null;
			this.txtppvocam.ExtraWidth = 0;
			this.txtppvocam.FillValueAfterSelect = false;
			this.txtppvocam.Font = new global::System.Drawing.Font("Arial", 9f);
			this.txtppvocam.LOAI_DANHMUC = "PPVOCAM";
			this.txtppvocam.Location = new global::System.Drawing.Point(428, 319);
			this.txtppvocam.MaxHeight = 170;
			this.txtppvocam.MinTypedCharacters = 2;
			this.txtppvocam.MyCode = "-1";
			this.txtppvocam.MyID = "-1";
			this.txtppvocam.Name = "txtppvocam";
			this.txtppvocam.RaiseEvent = false;
			this.txtppvocam.RaiseEventEnter = false;
			this.txtppvocam.RaiseEventEnterWhenEmpty = false;
			this.txtppvocam.SelectedIndex = -1;
			this.txtppvocam.Size = new global::System.Drawing.Size(265, 21);
			this.txtppvocam.splitChar = '@';
			this.txtppvocam.splitCharIDAndCode = '#';
			this.txtppvocam.TabIndex = 1657;
			this.txtppvocam.TakeCode = false;
			this.txtppvocam.txtMyCode = null;
			this.txtppvocam.txtMyCode_Edit = null;
			this.txtppvocam.txtMyID = null;
			this.txtppvocam.txtMyID_Edit = null;
			this.txtppvocam.txtMyName = null;
			this.txtppvocam.txtMyName_Edit = null;
			this.txtppvocam.txtNext = null;
			this.txtloaipttt._backcolor = global::System.Drawing.Color.FromArgb(192, 255, 255);
			this.txtloaipttt._Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Bold, global::System.Drawing.GraphicsUnit.Point, 0);
			this.txtloaipttt._TextAlign = global::System.Windows.Forms.HorizontalAlignment.Left;
			this.txtloaipttt.AddValues = true;
			this.txtloaipttt.AutoCompleteList = (global::System.Collections.Generic.List<string>)componentResourceManager.GetObject("txtloaipttt.AutoCompleteList");
			this.txtloaipttt.BorderStyle = global::System.Windows.Forms.BorderStyle.FixedSingle;
			this.txtloaipttt.CaseSensitive = false;
			this.txtloaipttt.CompareNoID = true;
			this.txtloaipttt.DefaultCode = "-1";
			this.txtloaipttt.DefaultID = "-1";
			this.txtloaipttt.Drug_ID = null;
			this.txtloaipttt.ExtraWidth = 0;
			this.txtloaipttt.FillValueAfterSelect = false;
			this.txtloaipttt.Font = new global::System.Drawing.Font("Arial", 9.75f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.txtloaipttt.LOAI_DANHMUC = "LOAIPTTT";
			this.txtloaipttt.Location = new global::System.Drawing.Point(104, 318);
			this.txtloaipttt.MaxHeight = 170;
			this.txtloaipttt.MinTypedCharacters = 2;
			this.txtloaipttt.MyCode = "-1";
			this.txtloaipttt.MyID = "-1";
			this.txtloaipttt.Name = "txtloaipttt";
			this.txtloaipttt.RaiseEvent = false;
			this.txtloaipttt.RaiseEventEnter = false;
			this.txtloaipttt.RaiseEventEnterWhenEmpty = false;
			this.txtloaipttt.SelectedIndex = -1;
			this.txtloaipttt.Size = new global::System.Drawing.Size(211, 22);
			this.txtloaipttt.splitChar = '@';
			this.txtloaipttt.splitCharIDAndCode = '#';
			this.txtloaipttt.TabIndex = 1656;
			this.txtloaipttt.TakeCode = false;
			this.txtloaipttt.txtMyCode = null;
			this.txtloaipttt.txtMyCode_Edit = null;
			this.txtloaipttt.txtMyID = null;
			this.txtloaipttt.txtMyID_Edit = null;
			this.txtloaipttt.txtMyName = null;
			this.txtloaipttt.txtMyName_Edit = null;
			this.txtloaipttt.txtNext = null;
			this.label25.ForeColor = global::System.Drawing.Color.Red;
			this.label25.Location = new global::System.Drawing.Point(529, 37);
			this.label25.Name = "label25";
			this.label25.Size = new global::System.Drawing.Size(50, 23);
			this.label25.TabIndex = 1655;
			this.label25.Text = "Mã giá:";
			this.label25.TextAlign = global::System.Drawing.ContentAlignment.MiddleRight;
			this.txtsttbhyt.BackColor = global::System.Drawing.Color.White;
			this.txtsttbhyt.BorderStyle = global::System.Windows.Forms.BorderStyle.FixedSingle;
			this.txtsttbhyt.CharacterCasing = global::System.Windows.Forms.CharacterCasing.Upper;
			this.txtsttbhyt.Location = new global::System.Drawing.Point(583, 37);
			this.txtsttbhyt.Name = "txtsttbhyt";
			this.txtsttbhyt.Size = new global::System.Drawing.Size(110, 21);
			this.txtsttbhyt.TabIndex = 3;
			this.txtmaqd.BackColor = global::System.Drawing.Color.White;
			this.txtmaqd.BorderStyle = global::System.Windows.Forms.BorderStyle.FixedSingle;
			this.txtmaqd.CharacterCasing = global::System.Windows.Forms.CharacterCasing.Upper;
			this.txtmaqd.Location = new global::System.Drawing.Point(220, 37);
			this.txtmaqd.Name = "txtmaqd";
			this.txtmaqd.Size = new global::System.Drawing.Size(95, 21);
			this.txtmaqd.TabIndex = 1;
			this.label24.ForeColor = global::System.Drawing.Color.Red;
			this.label24.Location = new global::System.Drawing.Point(174, 37);
			this.label24.Name = "label24";
			this.label24.Size = new global::System.Drawing.Size(48, 23);
			this.label24.TabIndex = 1652;
			this.label24.Text = "Mã QĐ:";
			this.label24.TextAlign = global::System.Drawing.ContentAlignment.MiddleLeft;
			this.txtNhominphoiBHYT._backcolor = global::System.Drawing.SystemColors.Control;
			this.txtNhominphoiBHYT._Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Bold, global::System.Drawing.GraphicsUnit.Point, 0);
			this.txtNhominphoiBHYT._TextAlign = global::System.Windows.Forms.HorizontalAlignment.Left;
			this.txtNhominphoiBHYT.AddValues = true;
			this.txtNhominphoiBHYT.AutoCompleteList = (global::System.Collections.Generic.List<string>)componentResourceManager.GetObject("txtNhominphoiBHYT.AutoCompleteList");
			this.txtNhominphoiBHYT.BorderStyle = global::System.Windows.Forms.BorderStyle.FixedSingle;
			this.txtNhominphoiBHYT.CaseSensitive = false;
			this.txtNhominphoiBHYT.CompareNoID = true;
			this.txtNhominphoiBHYT.DefaultCode = "-1";
			this.txtNhominphoiBHYT.DefaultID = "-1";
			this.txtNhominphoiBHYT.Drug_ID = null;
			this.txtNhominphoiBHYT.ExtraWidth = 0;
			this.txtNhominphoiBHYT.FillValueAfterSelect = false;
			this.txtNhominphoiBHYT.Font = new global::System.Drawing.Font("Arial", 9f);
			this.txtNhominphoiBHYT.LOAI_DANHMUC = "NHOMINPHOIBHYT";
			this.txtNhominphoiBHYT.Location = new global::System.Drawing.Point(427, 236);
			this.txtNhominphoiBHYT.MaxHeight = 170;
			this.txtNhominphoiBHYT.MinTypedCharacters = 2;
			this.txtNhominphoiBHYT.MyCode = "-1";
			this.txtNhominphoiBHYT.MyID = "-1";
			this.txtNhominphoiBHYT.Name = "txtNhominphoiBHYT";
			this.txtNhominphoiBHYT.RaiseEvent = false;
			this.txtNhominphoiBHYT.RaiseEventEnter = false;
			this.txtNhominphoiBHYT.RaiseEventEnterWhenEmpty = false;
			this.txtNhominphoiBHYT.SelectedIndex = -1;
			this.txtNhominphoiBHYT.Size = new global::System.Drawing.Size(265, 21);
			this.txtNhominphoiBHYT.splitChar = '@';
			this.txtNhominphoiBHYT.splitCharIDAndCode = '#';
			this.txtNhominphoiBHYT.TabIndex = 17;
			this.txtNhominphoiBHYT.TakeCode = false;
			this.txtNhominphoiBHYT.txtMyCode = null;
			this.txtNhominphoiBHYT.txtMyCode_Edit = null;
			this.txtNhominphoiBHYT.txtMyID = null;
			this.txtNhominphoiBHYT.txtMyID_Edit = null;
			this.txtNhominphoiBHYT.txtMyName = null;
			this.txtNhominphoiBHYT.txtMyName_Edit = null;
			this.txtNhominphoiBHYT.txtNext = null;
			this.uiTab1.FlatBorderColor = global::System.Drawing.SystemColors.HotTrack;
			this.uiTab1.Font = new global::System.Drawing.Font("Arial", 8.25f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.uiTab1.Location = new global::System.Drawing.Point(698, 33);
			this.uiTab1.Name = "uiTab1";
			this.uiTab1.Size = new global::System.Drawing.Size(359, 484);
			this.uiTab1.TabIndex = 1649;
			this.uiTab1.TabPages.AddRange(new global::Janus.Windows.UI.Tab.UITabPage[]
			{
				this.uiTabPage3,
				this.tabPhieuDieuTri,
				this.uiTabPage1
			});
			this.uiTab1.VisualStyle = global::Janus.Windows.UI.Tab.TabVisualStyle.Office2007;
			this.uiTabPage3.Controls.Add(this.txtMauKQ);
			this.uiTabPage3.Controls.Add(this.grdMauKQ);
			this.uiTabPage3.Location = new global::System.Drawing.Point(1, 22);
			this.uiTabPage3.Name = "uiTabPage3";
			this.uiTabPage3.Size = new global::System.Drawing.Size(357, 461);
			this.uiTabPage3.TabStop = true;
			this.uiTabPage3.Text = "Mẫu KQ";
			this.txtMauKQ._backcolor = global::System.Drawing.SystemColors.Control;
			this.txtMauKQ._Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Bold, global::System.Drawing.GraphicsUnit.Point, 0);
			this.txtMauKQ._TextAlign = global::System.Windows.Forms.HorizontalAlignment.Left;
			this.txtMauKQ.AddValues = true;
			this.txtMauKQ.AutoCompleteList = (global::System.Collections.Generic.List<string>)componentResourceManager.GetObject("txtMauKQ.AutoCompleteList");
			this.txtMauKQ.BorderStyle = global::System.Windows.Forms.BorderStyle.FixedSingle;
			this.txtMauKQ.CaseSensitive = false;
			this.txtMauKQ.CompareNoID = true;
			this.txtMauKQ.DefaultCode = "-1";
			this.txtMauKQ.DefaultID = "-1";
			this.txtMauKQ.Drug_ID = null;
			this.txtMauKQ.ExtraWidth = 0;
			this.txtMauKQ.FillValueAfterSelect = false;
			this.txtMauKQ.Font = new global::System.Drawing.Font("Arial", 9.75f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.txtMauKQ.LOAI_DANHMUC = "MAUKETQUA";
			this.txtMauKQ.Location = new global::System.Drawing.Point(4, 3);
			this.txtMauKQ.MaxHeight = -1;
			this.txtMauKQ.MinTypedCharacters = 2;
			this.txtMauKQ.MyCode = "-1";
			this.txtMauKQ.MyID = "-1";
			this.txtMauKQ.Name = "txtMauKQ";
			this.txtMauKQ.RaiseEvent = false;
			this.txtMauKQ.RaiseEventEnter = false;
			this.txtMauKQ.RaiseEventEnterWhenEmpty = false;
			this.txtMauKQ.SelectedIndex = -1;
			this.txtMauKQ.Size = new global::System.Drawing.Size(445, 22);
			this.txtMauKQ.splitChar = '@';
			this.txtMauKQ.splitCharIDAndCode = '#';
			this.txtMauKQ.TabIndex = 0;
			this.txtMauKQ.TabStop = false;
			this.txtMauKQ.TakeCode = false;
			this.txtMauKQ.txtMyCode = null;
			this.txtMauKQ.txtMyCode_Edit = null;
			this.txtMauKQ.txtMyID = null;
			this.txtMauKQ.txtMyID_Edit = null;
			this.txtMauKQ.txtMyName = null;
			this.txtMauKQ.txtMyName_Edit = null;
			this.txtMauKQ.txtNext = null;
			this.grdMauKQ.ContextMenuStrip = this.ctxMauKQ;
			gridEXLayout.LayoutString = componentResourceManager.GetString("grdMauKQ_DesignTimeLayout.LayoutString");
			this.grdMauKQ.DesignTimeLayout = gridEXLayout;
			this.grdMauKQ.DynamicFiltering = true;
			this.grdMauKQ.FilterMode = global::Janus.Windows.GridEX.FilterMode.Automatic;
			this.grdMauKQ.FilterRowButtonStyle = global::Janus.Windows.GridEX.FilterRowButtonStyle.ConditionOperatorDropDown;
			this.grdMauKQ.FilterRowFormatStyle.BackColor = global::System.Drawing.Color.FromArgb(192, 255, 192);
			this.grdMauKQ.FilterRowUpdateMode = global::Janus.Windows.GridEX.FilterRowUpdateMode.WhenValueChanges;
			this.grdMauKQ.Font = new global::System.Drawing.Font("Arial", 8.25f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.grdMauKQ.GroupByBoxVisible = false;
			this.grdMauKQ.HideSelection = global::Janus.Windows.GridEX.HideSelection.Highlight;
			this.grdMauKQ.Location = new global::System.Drawing.Point(4, 32);
			this.grdMauKQ.Name = "grdMauKQ";
			this.grdMauKQ.Size = new global::System.Drawing.Size(348, 424);
			this.grdMauKQ.TabIndex = 26;
			this.grdMauKQ.TabStop = false;
			this.grdMauKQ.VisualStyle = global::Janus.Windows.GridEX.VisualStyle.Office2007;
			this.ctxMauKQ.Items.AddRange(new global::System.Windows.Forms.ToolStripItem[]
			{
				this.mnuMacdinh
			});
			this.ctxMauKQ.Name = "ctxMauKQ";
			this.ctxMauKQ.Size = new global::System.Drawing.Size(256, 26);
			this.mnuMacdinh.Name = "mnuMacdinh";
			this.mnuMacdinh.Size = new global::System.Drawing.Size(255, 22);
			this.mnuMacdinh.Text = "Đặt mẫu đang chọn làm mặc định";
			this.tabPhieuDieuTri.Controls.Add(this.txtDichvu);
			this.tabPhieuDieuTri.Controls.Add(this.vbLine2);
			this.tabPhieuDieuTri.Controls.Add(this.grdDanhsachCamChidinhChungphieu);
			this.tabPhieuDieuTri.Location = new global::System.Drawing.Point(1, 22);
			this.tabPhieuDieuTri.Name = "tabPhieuDieuTri";
			this.tabPhieuDieuTri.Size = new global::System.Drawing.Size(357, 461);
			this.tabPhieuDieuTri.TabStop = true;
			this.tabPhieuDieuTri.Text = "Quan hệ chỉ định";
			this.txtDichvu._backcolor = global::System.Drawing.Color.WhiteSmoke;
			this.txtDichvu._Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.txtDichvu._TextAlign = global::System.Windows.Forms.HorizontalAlignment.Left;
			this.txtDichvu.AutoCompleteList = (global::System.Collections.Generic.List<string>)componentResourceManager.GetObject("txtDichvu.AutoCompleteList");
			this.txtDichvu.BorderStyle = global::System.Windows.Forms.BorderStyle.FixedSingle;
			this.txtDichvu.CaseSensitive = false;
			this.txtDichvu.CompareNoID = true;
			this.txtDichvu.DefaultCode = "-1";
			this.txtDichvu.DefaultID = "-1";
			this.txtDichvu.Drug_ID = null;
			this.txtDichvu.ExtraWidth = 0;
			this.txtDichvu.FillValueAfterSelect = false;
			this.txtDichvu.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.txtDichvu.Location = new global::System.Drawing.Point(4, 32);
			this.txtDichvu.MaxHeight = 289;
			this.txtDichvu.MinTypedCharacters = 2;
			this.txtDichvu.MyCode = "-1";
			this.txtDichvu.MyID = "-1";
			this.txtDichvu.MyText = "";
			this.txtDichvu.Name = "txtDichvu";
			this.txtDichvu.RaiseEvent = true;
			this.txtDichvu.RaiseEventEnter = true;
			this.txtDichvu.RaiseEventEnterWhenEmpty = true;
			this.txtDichvu.SelectedIndex = -1;
			this.txtDichvu.Size = new global::System.Drawing.Size(440, 21);
			this.txtDichvu.splitChar = '@';
			this.txtDichvu.splitCharIDAndCode = '#';
			this.txtDichvu.TabIndex = 0;
			this.txtDichvu.TabStop = false;
			this.txtDichvu.TakeCode = false;
			this.txtDichvu.txtMyCode = null;
			this.txtDichvu.txtMyCode_Edit = null;
			this.txtDichvu.txtMyID = null;
			this.txtDichvu.txtMyID_Edit = null;
			this.txtDichvu.txtMyName = null;
			this.txtDichvu.txtMyName_Edit = null;
			this.txtDichvu.txtNext = null;
			this.vbLine2._FontColor = global::System.Drawing.Color.FromArgb(64, 64, 64);
			this.vbLine2.BackColor = global::System.Drawing.Color.Transparent;
			this.vbLine2.Font = new global::System.Drawing.Font("Microsoft Sans Serif", 9f);
			this.vbLine2.FontText = new global::System.Drawing.Font("Arial", 8f, global::System.Drawing.FontStyle.Bold);
			this.vbLine2.ForeColor = global::System.Drawing.Color.FromArgb(64, 64, 64);
			this.vbLine2.Location = new global::System.Drawing.Point(4, 6);
			this.vbLine2.Margin = new global::System.Windows.Forms.Padding(4);
			this.vbLine2.Name = "vbLine2";
			this.vbLine2.Size = new global::System.Drawing.Size(440, 22);
			this.vbLine2.TabIndex = 1641;
			this.vbLine2.TabStop = false;
			this.vbLine2.YourText = "Cấm chỉ định cùng các dịch vụ sau:";
			gridEXLayout2.LayoutString = componentResourceManager.GetString("grdDanhsachCamChidinhChungphieu_DesignTimeLayout.LayoutString");
			this.grdDanhsachCamChidinhChungphieu.DesignTimeLayout = gridEXLayout2;
			this.grdDanhsachCamChidinhChungphieu.DynamicFiltering = true;
			this.grdDanhsachCamChidinhChungphieu.FilterMode = global::Janus.Windows.GridEX.FilterMode.Automatic;
			this.grdDanhsachCamChidinhChungphieu.FilterRowFormatStyle.BackColor = global::System.Drawing.Color.FromArgb(192, 255, 192);
			this.grdDanhsachCamChidinhChungphieu.FilterRowUpdateMode = global::Janus.Windows.GridEX.FilterRowUpdateMode.WhenValueChanges;
			this.grdDanhsachCamChidinhChungphieu.Font = new global::System.Drawing.Font("Arial", 8.25f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.grdDanhsachCamChidinhChungphieu.GroupByBoxVisible = false;
			this.grdDanhsachCamChidinhChungphieu.HideSelection = global::Janus.Windows.GridEX.HideSelection.Highlight;
			this.grdDanhsachCamChidinhChungphieu.Location = new global::System.Drawing.Point(4, 59);
			this.grdDanhsachCamChidinhChungphieu.Name = "grdDanhsachCamChidinhChungphieu";
			this.grdDanhsachCamChidinhChungphieu.Size = new global::System.Drawing.Size(335, 399);
			this.grdDanhsachCamChidinhChungphieu.TabIndex = 25;
			this.grdDanhsachCamChidinhChungphieu.TabStop = false;
			this.grdDanhsachCamChidinhChungphieu.VisualStyle = global::Janus.Windows.GridEX.VisualStyle.Office2007;
			this.uiTabPage1.Location = new global::System.Drawing.Point(1, 22);
			this.uiTabPage1.Name = "uiTabPage1";
			this.uiTabPage1.Size = new global::System.Drawing.Size(357, 461);
			this.uiTabPage1.TabStop = true;
			this.uiTabPage1.Text = "Định mức";
			this.txtServiceDetailName.BackColor = global::System.Drawing.Color.White;
			this.txtServiceDetailName.BorderStyle = global::System.Windows.Forms.BorderStyle.FixedSingle;
			this.txtServiceDetailName.Location = new global::System.Drawing.Point(104, 109);
			this.txtServiceDetailName.Name = "txtServiceDetailName";
			this.txtServiceDetailName.Size = new global::System.Drawing.Size(416, 21);
			this.txtServiceDetailName.TabIndex = 7;
			this.lblServiceDetail.ForeColor = global::System.Drawing.Color.Red;
			this.lblServiceDetail.Location = new global::System.Drawing.Point(-11, 108);
			this.lblServiceDetail.Name = "lblServiceDetail";
			this.lblServiceDetail.Size = new global::System.Drawing.Size(113, 23);
			this.lblServiceDetail.TabIndex = 1648;
			this.lblServiceDetail.Text = "Tên dịch vụ:";
			this.lblServiceDetail.TextAlign = global::System.Drawing.ContentAlignment.MiddleRight;
			this.txtServiceDetailCode.BackColor = global::System.Drawing.Color.White;
			this.txtServiceDetailCode.BorderStyle = global::System.Windows.Forms.BorderStyle.FixedSingle;
			this.txtServiceDetailCode.CharacterCasing = global::System.Windows.Forms.CharacterCasing.Upper;
			this.txtServiceDetailCode.Location = new global::System.Drawing.Point(104, 37);
			this.txtServiceDetailCode.Name = "txtServiceDetailCode";
			this.txtServiceDetailCode.Size = new global::System.Drawing.Size(64, 21);
			this.txtServiceDetailCode.TabIndex = 0;
			this.label1.ForeColor = global::System.Drawing.Color.Red;
			this.label1.Location = new global::System.Drawing.Point(26, 37);
			this.label1.Name = "label1";
			this.label1.Size = new global::System.Drawing.Size(76, 23);
			this.label1.TabIndex = 1646;
			this.label1.Text = "Mã dịch vụ:";
			this.label1.TextAlign = global::System.Drawing.ContentAlignment.MiddleRight;
			this.chkKiemnghiem.AutoSize = true;
			this.chkKiemnghiem.Font = new global::System.Drawing.Font("Arial", 9f);
			this.chkKiemnghiem.Location = new global::System.Drawing.Point(4, 419);
			this.chkKiemnghiem.Name = "chkKiemnghiem";
			this.chkKiemnghiem.Size = new global::System.Drawing.Size(312, 19);
			this.chkKiemnghiem.TabIndex = 17;
			this.chkKiemnghiem.Text = "Thông tin kiểm nghiệm(Nếu là dịch vụ kiểm nghiệm)";
			this.chkKiemnghiem.UseVisualStyleBackColor = true;
			this.txtMaBhyt.BackColor = global::System.Drawing.Color.White;
			this.txtMaBhyt.BorderStyle = global::System.Windows.Forms.BorderStyle.FixedSingle;
			this.txtMaBhyt.CharacterCasing = global::System.Windows.Forms.CharacterCasing.Upper;
			this.txtMaBhyt.Location = new global::System.Drawing.Point(425, 37);
			this.txtMaBhyt.Name = "txtMaBhyt";
			this.txtMaBhyt.Size = new global::System.Drawing.Size(95, 21);
			this.txtMaBhyt.TabIndex = 2;
			this.txtMaBhyt.TextChanged += new global::System.EventHandler(this.txtMaBhyt_TextChanged);
			this.label22.ForeColor = global::System.Drawing.Color.Red;
			this.label22.Location = new global::System.Drawing.Point(321, 37);
			this.label22.Name = "label22";
			this.label22.Size = new global::System.Drawing.Size(103, 23);
			this.label22.TabIndex = 1644;
			this.label22.Text = "Mã tương đương:";
			this.label22.TextAlign = global::System.Drawing.ContentAlignment.MiddleRight;
			this.txtLoaiDichvu._backcolor = global::System.Drawing.Color.WhiteSmoke;
			this.txtLoaiDichvu._Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.txtLoaiDichvu._TextAlign = global::System.Windows.Forms.HorizontalAlignment.Left;
			this.txtLoaiDichvu.Anchor = (global::System.Windows.Forms.AnchorStyles.Top | global::System.Windows.Forms.AnchorStyles.Left | global::System.Windows.Forms.AnchorStyles.Right);
			this.txtLoaiDichvu.AutoCompleteList = (global::System.Collections.Generic.List<string>)componentResourceManager.GetObject("txtLoaiDichvu.AutoCompleteList");
			this.txtLoaiDichvu.BorderStyle = global::System.Windows.Forms.BorderStyle.FixedSingle;
			this.txtLoaiDichvu.CaseSensitive = false;
			this.txtLoaiDichvu.CompareNoID = true;
			this.txtLoaiDichvu.DefaultCode = "-1";
			this.txtLoaiDichvu.DefaultID = "-1";
			this.txtLoaiDichvu.Drug_ID = null;
			this.txtLoaiDichvu.ExtraWidth = 0;
			this.txtLoaiDichvu.FillValueAfterSelect = false;
			this.txtLoaiDichvu.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.txtLoaiDichvu.Location = new global::System.Drawing.Point(104, 60);
			this.txtLoaiDichvu.MaxHeight = 289;
			this.txtLoaiDichvu.MinTypedCharacters = 2;
			this.txtLoaiDichvu.MyCode = "-1";
			this.txtLoaiDichvu.MyID = "-1";
			this.txtLoaiDichvu.MyText = "";
			this.txtLoaiDichvu.Name = "txtLoaiDichvu";
			this.txtLoaiDichvu.RaiseEvent = true;
			this.txtLoaiDichvu.RaiseEventEnter = true;
			this.txtLoaiDichvu.RaiseEventEnterWhenEmpty = true;
			this.txtLoaiDichvu.SelectedIndex = -1;
			this.txtLoaiDichvu.Size = new global::System.Drawing.Size(416, 21);
			this.txtLoaiDichvu.splitChar = '@';
			this.txtLoaiDichvu.splitCharIDAndCode = '#';
			this.txtLoaiDichvu.TabIndex = 4;
			this.txtLoaiDichvu.TakeCode = false;
			this.txtLoaiDichvu.txtMyCode = null;
			this.txtLoaiDichvu.txtMyCode_Edit = null;
			this.txtLoaiDichvu.txtMyID = null;
			this.txtLoaiDichvu.txtMyID_Edit = null;
			this.txtLoaiDichvu.txtMyName = null;
			this.txtLoaiDichvu.txtMyName_Edit = null;
			this.txtLoaiDichvu.txtNext = null;
			this.txtDichvuCha._backcolor = global::System.Drawing.Color.WhiteSmoke;
			this.txtDichvuCha._Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.txtDichvuCha._TextAlign = global::System.Windows.Forms.HorizontalAlignment.Left;
			this.txtDichvuCha.Anchor = (global::System.Windows.Forms.AnchorStyles.Top | global::System.Windows.Forms.AnchorStyles.Left | global::System.Windows.Forms.AnchorStyles.Right);
			this.txtDichvuCha.AutoCompleteList = (global::System.Collections.Generic.List<string>)componentResourceManager.GetObject("txtDichvuCha.AutoCompleteList");
			this.txtDichvuCha.BorderStyle = global::System.Windows.Forms.BorderStyle.FixedSingle;
			this.txtDichvuCha.CaseSensitive = false;
			this.txtDichvuCha.CompareNoID = true;
			this.txtDichvuCha.DefaultCode = "-1";
			this.txtDichvuCha.DefaultID = "-1";
			this.txtDichvuCha.Drug_ID = null;
			this.txtDichvuCha.ExtraWidth = 0;
			this.txtDichvuCha.FillValueAfterSelect = false;
			this.txtDichvuCha.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.txtDichvuCha.Location = new global::System.Drawing.Point(104, 85);
			this.txtDichvuCha.MaxHeight = 289;
			this.txtDichvuCha.MinTypedCharacters = 2;
			this.txtDichvuCha.MyCode = "-1";
			this.txtDichvuCha.MyID = "-1";
			this.txtDichvuCha.MyText = "";
			this.txtDichvuCha.Name = "txtDichvuCha";
			this.txtDichvuCha.RaiseEvent = true;
			this.txtDichvuCha.RaiseEventEnter = true;
			this.txtDichvuCha.RaiseEventEnterWhenEmpty = true;
			this.txtDichvuCha.SelectedIndex = -1;
			this.txtDichvuCha.Size = new global::System.Drawing.Size(416, 21);
			this.txtDichvuCha.splitChar = '@';
			this.txtDichvuCha.splitCharIDAndCode = '#';
			this.txtDichvuCha.TabIndex = 6;
			this.txtDichvuCha.TakeCode = false;
			this.txtDichvuCha.txtMyCode = null;
			this.txtDichvuCha.txtMyCode_Edit = null;
			this.txtDichvuCha.txtMyID = null;
			this.txtDichvuCha.txtMyID_Edit = null;
			this.txtDichvuCha.txtMyName = null;
			this.txtDichvuCha.txtMyName_Edit = null;
			this.txtDichvuCha.txtNext = null;
			this.chkSingle.AutoSize = true;
			this.chkSingle.Location = new global::System.Drawing.Point(446, 465);
			this.chkSingle.Name = "chkSingle";
			this.chkSingle.Size = new global::System.Drawing.Size(104, 19);
			this.chkSingle.TabIndex = 1642;
			this.chkSingle.TabStop = false;
			this.chkSingle.Text = "Dịch vụ đơn lẻ";
			this.toolTip1.SetToolTip(this.chkSingle, "Chọn mục này nếu muốn Dịch vụ này không được phép kê cùng các dịch vụ khác và ngược lại");
			this.chkSingle.UseVisualStyleBackColor = true;
			this.label21.Location = new global::System.Drawing.Point(528, 439);
			this.label21.Name = "label21";
			this.label21.Size = new global::System.Drawing.Size(78, 23);
			this.label21.TabIndex = 1639;
			this.label21.Text = "Kí hiệu đạt:";
			this.label21.TextAlign = global::System.Drawing.ContentAlignment.MiddleRight;
			this.txtKihieuDat.BackColor = global::System.Drawing.Color.White;
			this.txtKihieuDat.BorderStyle = global::System.Windows.Forms.BorderStyle.FixedSingle;
			this.txtKihieuDat.CharacterCasing = global::System.Windows.Forms.CharacterCasing.Upper;
			this.txtKihieuDat.Enabled = false;
			this.txtKihieuDat.Location = new global::System.Drawing.Point(612, 441);
			this.txtKihieuDat.Name = "txtKihieuDat";
			this.txtKihieuDat.Size = new global::System.Drawing.Size(80, 21);
			this.txtKihieuDat.TabIndex = 19;
			this.label19.Font = new global::System.Drawing.Font("Arial", 9.75f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.label19.Location = new global::System.Drawing.Point(197, 441);
			this.label19.Name = "label19";
			this.label19.Size = new global::System.Drawing.Size(122, 23);
			this.label19.TabIndex = 1637;
			this.label19.Text = "Phương pháp thử:";
			this.label19.TextAlign = global::System.Drawing.ContentAlignment.MiddleRight;
			this.label20.Font = new global::System.Drawing.Font("Arial", 9.75f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.label20.Location = new global::System.Drawing.Point(-15, 440);
			this.label20.Name = "label20";
			this.label20.Size = new global::System.Drawing.Size(113, 23);
			this.label20.TabIndex = 1636;
			this.label20.Text = "SL chỉ tiêu:";
			this.label20.TextAlign = global::System.Drawing.ContentAlignment.MiddleRight;
			this.vbLine1._FontColor = global::System.Drawing.Color.FromArgb(64, 64, 64);
			this.vbLine1.BackColor = global::System.Drawing.Color.Transparent;
			this.vbLine1.Font = new global::System.Drawing.Font("Microsoft Sans Serif", 9.75f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.vbLine1.FontText = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.vbLine1.ForeColor = global::System.Drawing.Color.FromArgb(64, 64, 64);
			this.vbLine1.Location = new global::System.Drawing.Point(309, 416);
			this.vbLine1.Margin = new global::System.Windows.Forms.Padding(4);
			this.vbLine1.Name = "vbLine1";
			this.vbLine1.Size = new global::System.Drawing.Size(383, 22);
			this.vbLine1.TabIndex = 1635;
			this.vbLine1.TabStop = false;
			this.vbLine1.YourText = "";
			this.txtPhuongphapthu._backcolor = global::System.Drawing.SystemColors.Control;
			this.txtPhuongphapthu._Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Bold, global::System.Drawing.GraphicsUnit.Point, 0);
			this.txtPhuongphapthu._TextAlign = global::System.Windows.Forms.HorizontalAlignment.Left;
			this.txtPhuongphapthu.AddValues = true;
			this.txtPhuongphapthu.AutoCompleteList = (global::System.Collections.Generic.List<string>)componentResourceManager.GetObject("txtPhuongphapthu.AutoCompleteList");
			this.txtPhuongphapthu.BorderStyle = global::System.Windows.Forms.BorderStyle.FixedSingle;
			this.txtPhuongphapthu.CaseSensitive = false;
			this.txtPhuongphapthu.CompareNoID = true;
			this.txtPhuongphapthu.DefaultCode = "-1";
			this.txtPhuongphapthu.DefaultID = "-1";
			this.txtPhuongphapthu.Drug_ID = null;
			this.txtPhuongphapthu.Enabled = false;
			this.txtPhuongphapthu.ExtraWidth = 0;
			this.txtPhuongphapthu.FillValueAfterSelect = false;
			this.txtPhuongphapthu.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.txtPhuongphapthu.LOAI_DANHMUC = "PHUONGPHAPTHUMAU";
			this.txtPhuongphapthu.Location = new global::System.Drawing.Point(325, 441);
			this.txtPhuongphapthu.MaxHeight = 170;
			this.txtPhuongphapthu.MinTypedCharacters = 2;
			this.txtPhuongphapthu.MyCode = "-1";
			this.txtPhuongphapthu.MyID = "-1";
			this.txtPhuongphapthu.Name = "txtPhuongphapthu";
			this.txtPhuongphapthu.RaiseEvent = false;
			this.txtPhuongphapthu.RaiseEventEnter = false;
			this.txtPhuongphapthu.RaiseEventEnterWhenEmpty = false;
			this.txtPhuongphapthu.SelectedIndex = -1;
			this.txtPhuongphapthu.Size = new global::System.Drawing.Size(197, 21);
			this.txtPhuongphapthu.splitChar = '@';
			this.txtPhuongphapthu.splitCharIDAndCode = '#';
			this.txtPhuongphapthu.TabIndex = 18;
			this.txtPhuongphapthu.TakeCode = false;
			this.txtPhuongphapthu.txtMyCode = null;
			this.txtPhuongphapthu.txtMyCode_Edit = null;
			this.txtPhuongphapthu.txtMyID = null;
			this.txtPhuongphapthu.txtMyID_Edit = null;
			this.txtPhuongphapthu.txtMyName = null;
			this.txtPhuongphapthu.txtMyName_Edit = null;
			this.txtPhuongphapthu.txtNext = null;
			this.txtsoluongchitieu.BorderStyle = global::System.Windows.Forms.BorderStyle.FixedSingle;
			this.txtsoluongchitieu.Enabled = false;
			this.txtsoluongchitieu.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.txtsoluongchitieu.Location = new global::System.Drawing.Point(104, 441);
			this.txtsoluongchitieu.Masked = global::MaskedTextBox.Mask.Digit;
			this.txtsoluongchitieu.Name = "txtsoluongchitieu";
			this.txtsoluongchitieu.Size = new global::System.Drawing.Size(87, 21);
			this.txtsoluongchitieu.TabIndex = 17;
			this.txtsoluongchitieu.TextAlign = global::System.Windows.Forms.HorizontalAlignment.Center;
			this.chkLachiphithem.AutoSize = true;
			this.chkLachiphithem.Location = new global::System.Drawing.Point(579, 465);
			this.chkLachiphithem.Name = "chkLachiphithem";
			this.chkLachiphithem.Size = new global::System.Drawing.Size(113, 19);
			this.chkLachiphithem.TabIndex = 23;
			this.chkLachiphithem.TabStop = false;
			this.chkLachiphithem.Text = "là chi phí thêm?";
			this.chkLachiphithem.UseVisualStyleBackColor = true;
			this.cboDepartment.DropDownStyle = global::System.Windows.Forms.ComboBoxStyle.DropDownList;
			this.cboDepartment.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.cboDepartment.FormattingEnabled = true;
			this.cboDepartment.Location = new global::System.Drawing.Point(104, 264);
			this.cboDepartment.Name = "cboDepartment";
			this.cboDepartment.Size = new global::System.Drawing.Size(211, 23);
			this.cboDepartment.TabIndex = 18;
			this.cboPhongthuchien.DropDownStyle = global::System.Windows.Forms.ComboBoxStyle.DropDownList;
			this.cboPhongthuchien.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.cboPhongthuchien.FormattingEnabled = true;
			this.cboPhongthuchien.Location = new global::System.Drawing.Point(427, 263);
			this.cboPhongthuchien.Name = "cboPhongthuchien";
			this.cboPhongthuchien.Size = new global::System.Drawing.Size(265, 23);
			this.cboPhongthuchien.TabIndex = 19;
			this.label16.ForeColor = global::System.Drawing.Color.Black;
			this.label16.Location = new global::System.Drawing.Point(-11, 85);
			this.label16.Name = "label16";
			this.label16.Size = new global::System.Drawing.Size(113, 23);
			this.label16.TabIndex = 1631;
			this.label16.Text = "Chi tiết cha:";
			this.label16.TextAlign = global::System.Drawing.ContentAlignment.MiddleRight;
			this.chkCochitiet.AutoSize = true;
			this.chkCochitiet.Location = new global::System.Drawing.Point(104, 494);
			this.chkCochitiet.Name = "chkCochitiet";
			this.chkCochitiet.Size = new global::System.Drawing.Size(87, 19);
			this.chkCochitiet.TabIndex = 24;
			this.chkCochitiet.TabStop = false;
			this.chkCochitiet.Text = "Có chi tiết?";
			this.chkCochitiet.UseVisualStyleBackColor = true;
			this.txtGiaBHYT.BorderStyle = global::System.Windows.Forms.BorderStyle.FixedSingle;
			this.txtGiaBHYT.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.txtGiaBHYT.Location = new global::System.Drawing.Point(427, 185);
			this.txtGiaBHYT.Masked = global::MaskedTextBox.Mask.Decimal;
			this.txtGiaBHYT.Name = "txtGiaBHYT";
			this.txtGiaBHYT.Size = new global::System.Drawing.Size(265, 21);
			this.txtGiaBHYT.TabIndex = 13;
			this.txtGiaBHYT.TextAlign = global::System.Windows.Forms.HorizontalAlignment.Right;
			this.label15.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.label15.Location = new global::System.Drawing.Point(330, 190);
			this.label15.Name = "label15";
			this.label15.Size = new global::System.Drawing.Size(97, 15);
			this.label15.TabIndex = 1628;
			this.label15.Text = "Giá BHYT:";
			this.label15.TextAlign = global::System.Drawing.ContentAlignment.MiddleRight;
			this.txtDongia.BorderStyle = global::System.Windows.Forms.BorderStyle.FixedSingle;
			this.txtDongia.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.txtDongia.Location = new global::System.Drawing.Point(104, 185);
			this.txtDongia.Masked = global::MaskedTextBox.Mask.Decimal;
			this.txtDongia.Name = "txtDongia";
			this.txtDongia.Size = new global::System.Drawing.Size(211, 21);
			this.txtDongia.TabIndex = 12;
			this.txtDongia.TextAlign = global::System.Windows.Forms.HorizontalAlignment.Right;
			this.txtPTDT.BorderStyle = global::System.Windows.Forms.BorderStyle.FixedSingle;
			this.txtPTDT.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.txtPTDT.Location = new global::System.Drawing.Point(104, 212);
			this.txtPTDT.Masked = global::MaskedTextBox.Mask.Decimal;
			this.txtPTDT.Name = "txtPTDT";
			this.txtPTDT.Size = new global::System.Drawing.Size(211, 21);
			this.txtPTDT.TabIndex = 14;
			this.txtPTDT.TextAlign = global::System.Windows.Forms.HorizontalAlignment.Right;
			this.txtPTTT.BorderStyle = global::System.Windows.Forms.BorderStyle.FixedSingle;
			this.txtPTTT.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.txtPTTT.Location = new global::System.Drawing.Point(427, 210);
			this.txtPTTT.Masked = global::MaskedTextBox.Mask.Decimal;
			this.txtPTTT.Name = "txtPTTT";
			this.txtPTTT.Size = new global::System.Drawing.Size(265, 21);
			this.txtPTTT.TabIndex = 15;
			this.txtPTTT.TextAlign = global::System.Windows.Forms.HorizontalAlignment.Right;
			this.label17.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.label17.Location = new global::System.Drawing.Point(330, 214);
			this.label17.Name = "label17";
			this.label17.Size = new global::System.Drawing.Size(97, 15);
			this.label17.TabIndex = 1627;
			this.label17.Text = "Phụ thu TT:";
			this.label17.TextAlign = global::System.Drawing.ContentAlignment.MiddleRight;
			this.label18.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.label18.Location = new global::System.Drawing.Point(-11, 214);
			this.label18.Name = "label18";
			this.label18.Size = new global::System.Drawing.Size(113, 15);
			this.label18.TabIndex = 1626;
			this.label18.Text = "Phụ thu ĐT:";
			this.label18.TextAlign = global::System.Drawing.ContentAlignment.MiddleRight;
			this.chkTutuc.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.chkTutuc.Location = new global::System.Drawing.Point(299, 465);
			this.chkTutuc.Name = "chkTutuc";
			this.chkTutuc.Size = new global::System.Drawing.Size(122, 23);
			this.chkTutuc.TabIndex = 22;
			this.chkTutuc.TabStop = false;
			this.chkTutuc.Text = "Dịch vụ tự túc?";
			this.toolTip1.SetToolTip(this.chkTutuc, "Chọn mục này nếu muốn đánh dấu chi tiết CLS này luôn coi là tự túc đối với đối tượng BHYT cho dù có được áp quan hệ giá hay không!");
			this.txtTenBHYT.BackColor = global::System.Drawing.Color.White;
			this.txtTenBHYT.BorderStyle = global::System.Windows.Forms.BorderStyle.FixedSingle;
			this.txtTenBHYT.Location = new global::System.Drawing.Point(104, 133);
			this.txtTenBHYT.Name = "txtTenBHYT";
			this.txtTenBHYT.Size = new global::System.Drawing.Size(416, 21);
			this.txtTenBHYT.TabIndex = 8;
			this.label13.ForeColor = global::System.Drawing.Color.Red;
			this.label13.Location = new global::System.Drawing.Point(-11, 132);
			this.label13.Name = "label13";
			this.label13.Size = new global::System.Drawing.Size(113, 23);
			this.label13.TabIndex = 124;
			this.label13.Text = "Tên QĐ 29:";
			this.label13.TextAlign = global::System.Drawing.ContentAlignment.MiddleRight;
			this.chkTrangthai.AutoSize = true;
			this.chkTrangthai.Checked = true;
			this.chkTrangthai.CheckState = global::System.Windows.Forms.CheckState.Checked;
			this.chkTrangthai.Location = new global::System.Drawing.Point(104, 469);
			this.chkTrangthai.Name = "chkTrangthai";
			this.chkTrangthai.Size = new global::System.Drawing.Size(79, 19);
			this.chkTrangthai.TabIndex = 20;
			this.chkTrangthai.TabStop = false;
			this.chkTrangthai.Text = "Hiệu lực?";
			this.chkTrangthai.UseVisualStyleBackColor = true;
			this.label6.Location = new global::System.Drawing.Point(524, 159);
			this.label6.Name = "label6";
			this.label6.Size = new global::System.Drawing.Size(50, 23);
			this.label6.TabIndex = 121;
			this.label6.Text = "BT.Nữ:";
			this.label6.TextAlign = global::System.Drawing.ContentAlignment.MiddleRight;
			this.txtBTNam.BackColor = global::System.Drawing.Color.White;
			this.txtBTNam.BorderStyle = global::System.Windows.Forms.BorderStyle.FixedSingle;
			this.txtBTNam.CharacterCasing = global::System.Windows.Forms.CharacterCasing.Upper;
			this.txtBTNam.Location = new global::System.Drawing.Point(427, 161);
			this.txtBTNam.Name = "txtBTNam";
			this.txtBTNam.Size = new global::System.Drawing.Size(95, 21);
			this.txtBTNam.TabIndex = 10;
			this.txtBTNu.BackColor = global::System.Drawing.Color.White;
			this.txtBTNu.BorderStyle = global::System.Windows.Forms.BorderStyle.FixedSingle;
			this.txtBTNu.CharacterCasing = global::System.Windows.Forms.CharacterCasing.Upper;
			this.txtBTNu.Location = new global::System.Drawing.Point(583, 161);
			this.txtBTNu.Name = "txtBTNu";
			this.txtBTNu.Size = new global::System.Drawing.Size(109, 21);
			this.txtBTNu.TabIndex = 11;
			this.txtMotathem.BorderStyle = global::System.Windows.Forms.BorderStyle.FixedSingle;
			this.txtMotathem.Font = new global::System.Drawing.Font("Arial", 10f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.txtMotathem.Location = new global::System.Drawing.Point(428, 294);
			this.txtMotathem.Multiline = true;
			this.txtMotathem.Name = "txtMotathem";
			this.txtMotathem.Size = new global::System.Drawing.Size(265, 22);
			this.txtMotathem.TabIndex = 21;
			this.txtDonvitinh._backcolor = global::System.Drawing.Color.FromArgb(192, 255, 255);
			this.txtDonvitinh._Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Bold, global::System.Drawing.GraphicsUnit.Point, 0);
			this.txtDonvitinh._TextAlign = global::System.Windows.Forms.HorizontalAlignment.Left;
			this.txtDonvitinh.AddValues = true;
			this.txtDonvitinh.AutoCompleteList = (global::System.Collections.Generic.List<string>)componentResourceManager.GetObject("txtDonvitinh.AutoCompleteList");
			this.txtDonvitinh.BorderStyle = global::System.Windows.Forms.BorderStyle.FixedSingle;
			this.txtDonvitinh.CaseSensitive = false;
			this.txtDonvitinh.CompareNoID = true;
			this.txtDonvitinh.DefaultCode = "-1";
			this.txtDonvitinh.DefaultID = "-1";
			this.txtDonvitinh.Drug_ID = null;
			this.txtDonvitinh.ExtraWidth = 0;
			this.txtDonvitinh.FillValueAfterSelect = false;
			this.txtDonvitinh.Font = new global::System.Drawing.Font("Arial", 9.75f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.txtDonvitinh.LOAI_DANHMUC = "DONVITINH";
			this.txtDonvitinh.Location = new global::System.Drawing.Point(104, 160);
			this.txtDonvitinh.MaxHeight = 170;
			this.txtDonvitinh.MinTypedCharacters = 2;
			this.txtDonvitinh.MyCode = "-1";
			this.txtDonvitinh.MyID = "-1";
			this.txtDonvitinh.Name = "txtDonvitinh";
			this.txtDonvitinh.RaiseEvent = false;
			this.txtDonvitinh.RaiseEventEnter = false;
			this.txtDonvitinh.RaiseEventEnterWhenEmpty = false;
			this.txtDonvitinh.SelectedIndex = -1;
			this.txtDonvitinh.Size = new global::System.Drawing.Size(211, 22);
			this.txtDonvitinh.splitChar = '@';
			this.txtDonvitinh.splitCharIDAndCode = '#';
			this.txtDonvitinh.TabIndex = 9;
			this.txtDonvitinh.TakeCode = false;
			this.txtDonvitinh.txtMyCode = null;
			this.txtDonvitinh.txtMyCode_Edit = null;
			this.txtDonvitinh.txtMyID = null;
			this.txtDonvitinh.txtMyID_Edit = null;
			this.txtDonvitinh.txtMyName = null;
			this.txtDonvitinh.txtMyName_Edit = null;
			this.txtDonvitinh.txtNext = null;
			this.txtchidan.BorderStyle = global::System.Windows.Forms.BorderStyle.FixedSingle;
			this.txtchidan.Font = new global::System.Drawing.Font("Arial", 10f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.txtchidan.Location = new global::System.Drawing.Point(104, 294);
			this.txtchidan.Multiline = true;
			this.txtchidan.Name = "txtchidan";
			this.txtchidan.Size = new global::System.Drawing.Size(211, 21);
			this.txtchidan.TabIndex = 20;
			this.label10.Font = new global::System.Drawing.Font("Arial", 9.75f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.label10.Location = new global::System.Drawing.Point(-11, 293);
			this.label10.Name = "label10";
			this.label10.Size = new global::System.Drawing.Size(113, 23);
			this.label10.TabIndex = 111;
			this.label10.Text = "Chỉ dẫn thêm:";
			this.label10.TextAlign = global::System.Drawing.ContentAlignment.MiddleRight;
			this.label11.Font = new global::System.Drawing.Font("Arial", 9.75f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.label11.Location = new global::System.Drawing.Point(-11, 265);
			this.label11.Name = "label11";
			this.label11.Size = new global::System.Drawing.Size(113, 23);
			this.label11.TabIndex = 110;
			this.label11.Text = "Khoa thực hiện:";
			this.label11.TextAlign = global::System.Drawing.ContentAlignment.MiddleRight;
			this.label12.Font = new global::System.Drawing.Font("Arial", 9.75f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.label12.Location = new global::System.Drawing.Point(-9, 239);
			this.label12.Name = "label12";
			this.label12.Size = new global::System.Drawing.Size(113, 23);
			this.label12.TabIndex = 108;
			this.label12.Text = "Nhóm báo cáo:";
			this.label12.TextAlign = global::System.Drawing.ContentAlignment.MiddleRight;
			this.cbonhombaocao.DropDownStyle = global::System.Windows.Forms.ComboBoxStyle.DropDownList;
			this.cbonhombaocao.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.cbonhombaocao.FormattingEnabled = true;
			this.cbonhombaocao.Location = new global::System.Drawing.Point(104, 237);
			this.cbonhombaocao.Name = "cbonhombaocao";
			this.cbonhombaocao.Size = new global::System.Drawing.Size(211, 23);
			this.cbonhombaocao.TabIndex = 16;
			this.label4.Location = new global::System.Drawing.Point(314, 294);
			this.label4.Name = "label4";
			this.label4.Size = new global::System.Drawing.Size(113, 23);
			this.label4.TabIndex = 67;
			this.label4.Text = "Mô tả:";
			this.label4.TextAlign = global::System.Drawing.ContentAlignment.MiddleRight;
			this.label7.ForeColor = global::System.Drawing.Color.Red;
			this.label7.Location = new global::System.Drawing.Point(-11, 160);
			this.label7.Name = "label7";
			this.label7.Size = new global::System.Drawing.Size(113, 23);
			this.label7.TabIndex = 64;
			this.label7.Text = "Đơn vị tính:";
			this.label7.TextAlign = global::System.Drawing.ContentAlignment.MiddleRight;
			this.txtID.BorderStyle = global::System.Windows.Forms.BorderStyle.FixedSingle;
			this.txtID.Enabled = false;
			this.txtID.Location = new global::System.Drawing.Point(17, 19);
			this.txtID.Name = "txtID";
			this.txtID.Size = new global::System.Drawing.Size(10, 21);
			this.txtID.TabIndex = 0;
			this.txtID.TabStop = false;
			this.txtID.Visible = false;
			this.label14.ForeColor = global::System.Drawing.Color.Red;
			this.label14.Location = new global::System.Drawing.Point(12, 17);
			this.label14.Name = "label14";
			this.label14.Size = new global::System.Drawing.Size(10, 23);
			this.label14.TabIndex = 58;
			this.label14.Text = "ID";
			this.label14.TextAlign = global::System.Drawing.ContentAlignment.MiddleRight;
			this.label14.Visible = false;
			this.txtIntOrder.BorderStyle = global::System.Windows.Forms.BorderStyle.FixedSingle;
			this.txtIntOrder.Location = new global::System.Drawing.Point(583, 60);
			global::System.Windows.Forms.NumericUpDown numericUpDown = this.txtIntOrder;
			int[] array = new int[4];
			array[0] = 10000;
			numericUpDown.Maximum = new decimal(array);
			this.txtIntOrder.Name = "txtIntOrder";
			this.txtIntOrder.Size = new global::System.Drawing.Size(110, 21);
			this.txtIntOrder.TabIndex = 5;
			this.txtIntOrder.TabStop = false;
			this.txtIntOrder.TextAlign = global::System.Windows.Forms.HorizontalAlignment.Right;
			this.label9.AutoSize = true;
			this.label9.Location = new global::System.Drawing.Point(547, 65);
			this.label9.Name = "label9";
			this.label9.Size = new global::System.Drawing.Size(31, 15);
			this.label9.TabIndex = 51;
			this.label9.Text = "STT:";
			this.label3.Location = new global::System.Drawing.Point(-11, 183);
			this.label3.Name = "label3";
			this.label3.Size = new global::System.Drawing.Size(113, 23);
			this.label3.TabIndex = 33;
			this.label3.Text = "Giá dịch vụ:";
			this.label3.TextAlign = global::System.Drawing.ContentAlignment.MiddleRight;
			this.chkHienThi.AutoSize = true;
			this.chkHienThi.Checked = true;
			this.chkHienThi.CheckState = global::System.Windows.Forms.CheckState.Checked;
			this.chkHienThi.Location = new global::System.Drawing.Point(203, 469);
			this.chkHienThi.Name = "chkHienThi";
			this.chkHienThi.Size = new global::System.Drawing.Size(68, 19);
			this.chkHienThi.TabIndex = 21;
			this.chkHienThi.TabStop = false;
			this.chkHienThi.Text = "Hiển thị";
			this.chkHienThi.UseVisualStyleBackColor = true;
			this.chkHienThi.Visible = false;
			this.label2.ForeColor = global::System.Drawing.Color.Red;
			this.label2.Location = new global::System.Drawing.Point(-11, 60);
			this.label2.Name = "label2";
			this.label2.Size = new global::System.Drawing.Size(113, 23);
			this.label2.TabIndex = 31;
			this.label2.Text = "Loại dịch vụ:";
			this.label2.TextAlign = global::System.Drawing.ContentAlignment.MiddleRight;
			this.label5.Location = new global::System.Drawing.Point(330, 161);
			this.label5.Name = "label5";
			this.label5.Size = new global::System.Drawing.Size(97, 23);
			this.label5.TabIndex = 120;
			this.label5.Text = "BT.Nam:";
			this.label5.TextAlign = global::System.Drawing.ContentAlignment.MiddleRight;
			this.label8.Font = new global::System.Drawing.Font("Arial", 9.75f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.label8.Location = new global::System.Drawing.Point(316, 264);
			this.label8.Name = "label8";
			this.label8.Size = new global::System.Drawing.Size(111, 23);
			this.label8.TabIndex = 114;
			this.label8.Text = "Phòng thực hiện:";
			this.label8.TextAlign = global::System.Drawing.ContentAlignment.MiddleRight;
			this.label23.Font = new global::System.Drawing.Font("Arial", 9f);
			this.label23.ForeColor = global::System.Drawing.Color.Red;
			this.label23.Location = new global::System.Drawing.Point(331, 234);
			this.label23.Name = "label23";
			this.label23.Size = new global::System.Drawing.Size(96, 23);
			this.label23.TabIndex = 1651;
			this.label23.Text = "Nhóm in phơi:";
			this.label23.TextAlign = global::System.Drawing.ContentAlignment.MiddleRight;
			this.label31.Font = new global::System.Drawing.Font("Arial", 9.75f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.label31.Location = new global::System.Drawing.Point(4, 342);
			this.label31.Name = "label31";
			this.label31.Size = new global::System.Drawing.Size(267, 23);
			this.label31.TabIndex = 1670;
			this.label31.Text = "Thông tin về liên kết với hệ thống Lis - BHYT";
			this.label31.TextAlign = global::System.Drawing.ContentAlignment.MiddleRight;
			this.vbLine3._FontColor = global::System.Drawing.Color.FromArgb(64, 64, 64);
			this.vbLine3.BackColor = global::System.Drawing.Color.Transparent;
			this.vbLine3.Font = new global::System.Drawing.Font("Microsoft Sans Serif", 9.75f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.vbLine3.FontText = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.vbLine3.ForeColor = global::System.Drawing.Color.FromArgb(64, 64, 64);
			this.vbLine3.Location = new global::System.Drawing.Point(246, 343);
			this.vbLine3.Margin = new global::System.Windows.Forms.Padding(4);
			this.vbLine3.Name = "vbLine3";
			this.vbLine3.Size = new global::System.Drawing.Size(454, 22);
			this.vbLine3.TabIndex = 1671;
			this.vbLine3.TabStop = false;
			this.vbLine3.YourText = "";
			this.btnNew.Font = new global::System.Drawing.Font("Arial", 10f);
			this.btnNew.Image = (global::System.Drawing.Image)componentResourceManager.GetObject("btnNew.Image");
			this.btnNew.ImageSize = new global::System.Drawing.Size(24, 24);
			this.btnNew.Location = new global::System.Drawing.Point(386, 523);
			this.btnNew.Name = "btnNew";
			this.btnNew.Size = new global::System.Drawing.Size(138, 35);
			this.btnNew.TabIndex = 0;
			this.btnNew.Text = "Ghi (Ctrl+S)";
			this.btnNew.VisualStyle = global::Janus.Windows.UI.VisualStyle.Office2007;
			this.btnNew.Click += new global::System.EventHandler(this.btnNew_Click_1);
			this.cmdExit.Font = new global::System.Drawing.Font("Arial", 10f);
			this.cmdExit.Image = (global::System.Drawing.Image)componentResourceManager.GetObject("cmdExit.Image");
			this.cmdExit.ImageSize = new global::System.Drawing.Size(24, 24);
			this.cmdExit.Location = new global::System.Drawing.Point(533, 523);
			this.cmdExit.Name = "cmdExit";
			this.cmdExit.Size = new global::System.Drawing.Size(129, 35);
			this.cmdExit.TabIndex = 31;
			this.cmdExit.Text = "Thoát(Esc)";
			this.cmdExit.VisualStyle = global::Janus.Windows.UI.VisualStyle.Office2007;
			this.toolTip1.IsBalloon = true;
			this.toolTip1.ToolTipTitle = "Trợ giúp";
			this.chkThemmoilientuc.Checked = true;
			this.chkThemmoilientuc.CheckState = global::System.Windows.Forms.CheckState.Checked;
			this.chkThemmoilientuc.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.chkThemmoilientuc.Location = new global::System.Drawing.Point(11, 532);
			this.chkThemmoilientuc.Name = "chkThemmoilientuc";
			this.chkThemmoilientuc.Size = new global::System.Drawing.Size(184, 23);
			this.chkThemmoilientuc.TabIndex = 27;
			this.chkThemmoilientuc.TabStop = false;
			this.chkThemmoilientuc.Text = "Thêm mới liên tục?";
			this.toolTip1.SetToolTip(this.chkThemmoilientuc, "Chọn mục này nếu muốn đánh dấu chi tiết CLS này luôn coi là tự túc đối với đối tượng BHYT cho dù có được áp quan hệ giá hay không!");
			this.chkThemmoilientuc.VisualStyle = global::Janus.Windows.UI.VisualStyle.VS2005;
			this.chkThemmoilientuc.CheckedChanged += new global::System.EventHandler(this.chkThemmoilientuc_CheckedChanged);
			base.AutoScaleDimensions = new global::System.Drawing.SizeF(6f, 13f);
			base.AutoScaleMode = global::System.Windows.Forms.AutoScaleMode.Font;
			this.BackColor = global::System.Drawing.SystemColors.Control;
			base.ClientSize = new global::System.Drawing.Size(1063, 562);
			base.Controls.Add(this.chkThemmoilientuc);
			base.Controls.Add(this.grpControl);
			base.Controls.Add(this.btnNew);
			base.Controls.Add(this.cmdExit);
			base.FormBorderStyle = global::System.Windows.Forms.FormBorderStyle.FixedSingle;
			base.KeyPreview = true;
			base.MaximizeBox = false;
			base.MinimizeBox = false;
			base.Name = "frm_themmoi_dichvucls_chitiet";
			base.ShowIcon = false;
			base.StartPosition = global::System.Windows.Forms.FormStartPosition.CenterScreen;
			this.Text = "Thông tin  chi tiết dịch vụ";
			base.Load += new global::System.EventHandler(this.frmServiceDetail_Load);
			base.KeyDown += new global::System.Windows.Forms.KeyEventHandler(this.frmServiceDetail_KeyDown);
			this.grpControl.ResumeLayout(false);
			this.grpControl.PerformLayout();
			((global::System.ComponentModel.ISupportInitialize)this.uiTab1).EndInit();
			this.uiTab1.ResumeLayout(false);
			this.uiTabPage3.ResumeLayout(false);
			this.uiTabPage3.PerformLayout();
			((global::System.ComponentModel.ISupportInitialize)this.grdMauKQ).EndInit();
			this.ctxMauKQ.ResumeLayout(false);
			this.tabPhieuDieuTri.ResumeLayout(false);
			this.tabPhieuDieuTri.PerformLayout();
			((global::System.ComponentModel.ISupportInitialize)this.grdDanhsachCamChidinhChungphieu).EndInit();
			((global::System.ComponentModel.ISupportInitialize)this.txtIntOrder).EndInit();
			base.ResumeLayout(false);
		}

		// Token: 0x04002BB6 RID: 11190
		private global::System.ComponentModel.IContainer components = null;

		// Token: 0x04002BB8 RID: 11192
		private global::System.Windows.Forms.GroupBox grpControl;

		// Token: 0x04002BB9 RID: 11193
		private global::System.Windows.Forms.Label label2;

		// Token: 0x04002BBA RID: 11194
		private global::System.Windows.Forms.Label label3;

		// Token: 0x04002BBB RID: 11195
		private global::System.Windows.Forms.CheckBox chkHienThi;

		// Token: 0x04002BBC RID: 11196
		private global::System.Windows.Forms.Label label9;

		// Token: 0x04002BBD RID: 11197
		private global::System.Windows.Forms.NumericUpDown txtIntOrder;

		// Token: 0x04002BBE RID: 11198
		private global::System.Windows.Forms.Label label14;

		// Token: 0x04002BBF RID: 11199
		private global::Janus.Windows.EditControls.UIButton cmdExit;

		// Token: 0x04002BC0 RID: 11200
		private global::Janus.Windows.EditControls.UIButton btnNew;

		// Token: 0x04002BC1 RID: 11201
		private global::System.Windows.Forms.Label label7;

		// Token: 0x04002BC2 RID: 11202
		internal global::System.Windows.Forms.TextBox txtID;

		// Token: 0x04002BC3 RID: 11203
		private global::System.Windows.Forms.Label label4;

		// Token: 0x04002BC4 RID: 11204
		private global::System.Windows.Forms.Label label8;

		// Token: 0x04002BC5 RID: 11205
		private global::System.Windows.Forms.TextBox txtchidan;

		// Token: 0x04002BC6 RID: 11206
		private global::System.Windows.Forms.Label label10;

		// Token: 0x04002BC7 RID: 11207
		private global::System.Windows.Forms.Label label11;

		// Token: 0x04002BC8 RID: 11208
		private global::System.Windows.Forms.Label label12;

		// Token: 0x04002BC9 RID: 11209
		private global::System.Windows.Forms.ComboBox cbonhombaocao;

		// Token: 0x04002BCA RID: 11210
		private global::VNS.HIS.UCs.AutoCompleteTextbox_Danhmucchung txtDonvitinh;

		// Token: 0x04002BCB RID: 11211
		private global::System.Windows.Forms.TextBox txtMotathem;

		// Token: 0x04002BCC RID: 11212
		private global::System.Windows.Forms.Label label6;

		// Token: 0x04002BCD RID: 11213
		private global::System.Windows.Forms.Label label5;

		// Token: 0x04002BCE RID: 11214
		private global::System.Windows.Forms.TextBox txtBTNam;

		// Token: 0x04002BCF RID: 11215
		private global::System.Windows.Forms.TextBox txtBTNu;

		// Token: 0x04002BD0 RID: 11216
		private global::System.Windows.Forms.CheckBox chkTrangthai;

		// Token: 0x04002BD1 RID: 11217
		private global::System.Windows.Forms.TextBox txtTenBHYT;

		// Token: 0x04002BD2 RID: 11218
		private global::System.Windows.Forms.Label label13;

		// Token: 0x04002BD3 RID: 11219
		private global::Janus.Windows.EditControls.UICheckBox chkTutuc;

		// Token: 0x04002BD4 RID: 11220
		private global::System.Windows.Forms.ToolTip toolTip1;

		// Token: 0x04002BD5 RID: 11221
		private global::MaskedTextBox.MaskedTextBox txtGiaBHYT;

		// Token: 0x04002BD6 RID: 11222
		internal global::System.Windows.Forms.Label label15;

		// Token: 0x04002BD7 RID: 11223
		private global::MaskedTextBox.MaskedTextBox txtDongia;

		// Token: 0x04002BD8 RID: 11224
		private global::MaskedTextBox.MaskedTextBox txtPTDT;

		// Token: 0x04002BD9 RID: 11225
		private global::MaskedTextBox.MaskedTextBox txtPTTT;

		// Token: 0x04002BDA RID: 11226
		internal global::System.Windows.Forms.Label label17;

		// Token: 0x04002BDB RID: 11227
		internal global::System.Windows.Forms.Label label18;

		// Token: 0x04002BDC RID: 11228
		private global::System.Windows.Forms.CheckBox chkCochitiet;

		// Token: 0x04002BDD RID: 11229
		private global::Janus.Windows.EditControls.UICheckBox chkThemmoilientuc;

		// Token: 0x04002BDE RID: 11230
		private global::System.Windows.Forms.Label label16;

		// Token: 0x04002BDF RID: 11231
		private global::System.Windows.Forms.ComboBox cboDepartment;

		// Token: 0x04002BE0 RID: 11232
		private global::System.Windows.Forms.ComboBox cboPhongthuchien;

		// Token: 0x04002BE1 RID: 11233
		private global::System.Windows.Forms.CheckBox chkLachiphithem;

		// Token: 0x04002BE2 RID: 11234
		private global::System.Windows.Forms.Label label21;

		// Token: 0x04002BE3 RID: 11235
		private global::System.Windows.Forms.TextBox txtKihieuDat;

		// Token: 0x04002BE4 RID: 11236
		private global::System.Windows.Forms.Label label19;

		// Token: 0x04002BE5 RID: 11237
		private global::System.Windows.Forms.Label label20;

		// Token: 0x04002BE6 RID: 11238
		private global::VNS.UCs.VBLine vbLine1;

		// Token: 0x04002BE7 RID: 11239
		private global::VNS.HIS.UCs.AutoCompleteTextbox_Danhmucchung txtPhuongphapthu;

		// Token: 0x04002BE8 RID: 11240
		private global::MaskedTextBox.MaskedTextBox txtsoluongchitieu;

		// Token: 0x04002BE9 RID: 11241
		private global::VNS.UCs.VBLine vbLine2;

		// Token: 0x04002BEA RID: 11242
		private global::VNS.HIS.UCs.AutoCompleteTextbox txtDichvu;

		// Token: 0x04002BEB RID: 11243
		private global::Janus.Windows.GridEX.GridEX grdDanhsachCamChidinhChungphieu;

		// Token: 0x04002BEC RID: 11244
		private global::System.Windows.Forms.CheckBox chkSingle;

		// Token: 0x04002BED RID: 11245
		private global::VNS.HIS.UCs.AutoCompleteTextbox txtLoaiDichvu;

		// Token: 0x04002BEE RID: 11246
		private global::VNS.HIS.UCs.AutoCompleteTextbox txtDichvuCha;

		// Token: 0x04002BEF RID: 11247
		private global::System.Windows.Forms.TextBox txtMaBhyt;

		// Token: 0x04002BF0 RID: 11248
		private global::System.Windows.Forms.Label label22;

		// Token: 0x04002BF1 RID: 11249
		private global::System.Windows.Forms.CheckBox chkKiemnghiem;

		// Token: 0x04002BF2 RID: 11250
		private global::System.Windows.Forms.TextBox txtServiceDetailName;

		// Token: 0x04002BF3 RID: 11251
		private global::System.Windows.Forms.Label lblServiceDetail;

		// Token: 0x04002BF4 RID: 11252
		private global::System.Windows.Forms.TextBox txtServiceDetailCode;

		// Token: 0x04002BF5 RID: 11253
		private global::System.Windows.Forms.Label label1;

		// Token: 0x04002BF6 RID: 11254
		private global::Janus.Windows.UI.Tab.UITab uiTab1;

		// Token: 0x04002BF7 RID: 11255
		private global::Janus.Windows.UI.Tab.UITabPage tabPhieuDieuTri;

		// Token: 0x04002BF8 RID: 11256
		private global::Janus.Windows.UI.Tab.UITabPage uiTabPage3;

		// Token: 0x04002BF9 RID: 11257
		private global::Janus.Windows.GridEX.GridEX grdMauKQ;

		// Token: 0x04002BFA RID: 11258
		private global::System.Windows.Forms.ContextMenuStrip ctxMauKQ;

		// Token: 0x04002BFB RID: 11259
		private global::System.Windows.Forms.ToolStripMenuItem mnuMacdinh;

		// Token: 0x04002BFC RID: 11260
		private global::VNS.HIS.UCs.AutoCompleteTextbox_Danhmucchung txtMauKQ;

		// Token: 0x04002BFD RID: 11261
		private global::VNS.HIS.UCs.AutoCompleteTextbox_Danhmucchung txtNhominphoiBHYT;

		// Token: 0x04002BFE RID: 11262
		private global::System.Windows.Forms.Label label23;

		// Token: 0x04002BFF RID: 11263
		private global::System.Windows.Forms.TextBox txtmaqd;

		// Token: 0x04002C00 RID: 11264
		private global::System.Windows.Forms.Label label24;

		// Token: 0x04002C01 RID: 11265
		private global::System.Windows.Forms.Label label25;

		// Token: 0x04002C02 RID: 11266
		private global::System.Windows.Forms.TextBox txtsttbhyt;

		// Token: 0x04002C03 RID: 11267
		private global::System.Windows.Forms.Label label27;

		// Token: 0x04002C04 RID: 11268
		private global::System.Windows.Forms.Label label26;

		// Token: 0x04002C05 RID: 11269
		private global::VNS.HIS.UCs.AutoCompleteTextbox_Danhmucchung txtppvocam;

		// Token: 0x04002C06 RID: 11270
		private global::VNS.HIS.UCs.AutoCompleteTextbox_Danhmucchung txtloaipttt;

		// Token: 0x04002C07 RID: 11271
		private global::System.Windows.Forms.Label label30;

		// Token: 0x04002C08 RID: 11272
		private global::System.Windows.Forms.Label label29;

		// Token: 0x04002C09 RID: 11273
		private global::System.Windows.Forms.Label label28;

		// Token: 0x04002C0A RID: 11274
		private global::Janus.Windows.CalendarCombo.CalendarCombo dtpNgayKetthuc;

		// Token: 0x04002C0B RID: 11275
		private global::Janus.Windows.CalendarCombo.CalendarCombo dtpNgayHieuLuc;

		// Token: 0x04002C0C RID: 11276
		private global::Janus.Windows.CalendarCombo.CalendarCombo dtpNgayCongBo;

		// Token: 0x04002C0D RID: 11277
		private global::Janus.Windows.UI.Tab.UITabPage uiTabPage1;

		// Token: 0x04002C0E RID: 11278
		private global::System.Windows.Forms.Label lblMsg;

		// Token: 0x04002C0F RID: 11279
		private global::System.Windows.Forms.TextBox txtmamay;

		// Token: 0x04002C10 RID: 11280
		private global::System.Windows.Forms.TextBox txtmachiso;

		// Token: 0x04002C11 RID: 11281
		private global::System.Windows.Forms.TextBox txttenchiso;

		// Token: 0x04002C12 RID: 11282
		private global::System.Windows.Forms.TextBox txtmadichvu;

		// Token: 0x04002C13 RID: 11283
		private global::System.Windows.Forms.Label label31;

		// Token: 0x04002C14 RID: 11284
		private global::VNS.UCs.VBLine vbLine3;

		// Token: 0x04002C15 RID: 11285
		private global::System.Windows.Forms.Label label35;

		// Token: 0x04002C16 RID: 11286
		private global::System.Windows.Forms.Label label34;

		// Token: 0x04002C17 RID: 11287
		private global::System.Windows.Forms.Label label33;

		// Token: 0x04002C18 RID: 11288
		private global::System.Windows.Forms.Label label32;
	}
}
