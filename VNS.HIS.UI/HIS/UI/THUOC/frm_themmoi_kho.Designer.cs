namespace VNS.HIS.UI.THUOC
{
	// Token: 0x020000A6 RID: 166
	public partial class frm_themmoi_kho : global::System.Windows.Forms.Form
	{
		// Token: 0x06000D67 RID: 3431 RVA: 0x001A8560 File Offset: 0x001A6760
		protected override void Dispose(bool disposing)
		{
			if (disposing && this.components != null)
			{
				this.components.Dispose();
			}
			base.Dispose(disposing);
		}

		// Token: 0x06000D68 RID: 3432 RVA: 0x001A8598 File Offset: 0x001A6798
		private void InitializeComponent()
		{
			this.components = new global::System.ComponentModel.Container();
			global::System.ComponentModel.ComponentResourceManager componentResourceManager = new global::System.ComponentModel.ComponentResourceManager(typeof(global::VNS.HIS.UI.THUOC.frm_themmoi_kho));
			global::Janus.Windows.GridEX.GridEXLayout gridEXLayout = new global::Janus.Windows.GridEX.GridEXLayout();
			global::Janus.Windows.UI.StatusBar.UIStatusBarPanel uistatusBarPanel = new global::Janus.Windows.UI.StatusBar.UIStatusBarPanel();
			global::Janus.Windows.UI.StatusBar.UIStatusBarPanel uistatusBarPanel2 = new global::Janus.Windows.UI.StatusBar.UIStatusBarPanel();
			global::Janus.Windows.UI.StatusBar.UIStatusBarPanel uistatusBarPanel3 = new global::Janus.Windows.UI.StatusBar.UIStatusBarPanel();
			global::Janus.Windows.UI.StatusBar.UIStatusBarPanel uistatusBarPanel4 = new global::Janus.Windows.UI.StatusBar.UIStatusBarPanel();
			this.grpControl = new global::Janus.Windows.EditControls.UIGroupBox();
			this.txtKhoanoitru = new global::VNS.HIS.UCs.AutoCompleteTextbox();
			this.uiGroupBox4 = new global::Janus.Windows.EditControls.UIGroupBox();
			this.optKhoAo = new global::Janus.Windows.EditControls.UIRadioButton();
			this.optKhothuong = new global::Janus.Windows.EditControls.UIRadioButton();
			this.label11 = new global::System.Windows.Forms.Label();
			this.txtTEN = new global::Janus.Windows.GridEX.EditControls.EditBox();
			this.uiGroupBox3 = new global::Janus.Windows.EditControls.UIGroupBox();
			this.optChanle = new global::Janus.Windows.EditControls.UIRadioButton();
			this.radKhoChan = new global::Janus.Windows.EditControls.UIRadioButton();
			this.radKhoLe = new global::Janus.Windows.EditControls.UIRadioButton();
			this.label4 = new global::System.Windows.Forms.Label();
			this.txtKieubiendong = new global::VNS.HIS.UCs.AutoCompleteTextbox_Danhmucchung();
			this.chkChongiakhikedon = new global::Janus.Windows.EditControls.UICheckBox();
			this.uiGroupBox2 = new global::Janus.Windows.EditControls.UIGroupBox();
			this.optThuocVT = new global::Janus.Windows.EditControls.UIRadioButton();
			this.optThuoc = new global::Janus.Windows.EditControls.UIRadioButton();
			this.optVT = new global::Janus.Windows.EditControls.UIRadioButton();
			this.chkHienThi = new global::Janus.Windows.EditControls.UICheckBox();
			this.uiGroupBox1 = new global::Janus.Windows.EditControls.UIGroupBox();
			this.radTatCa = new global::Janus.Windows.EditControls.UIRadioButton();
			this.radNoiTru = new global::Janus.Windows.EditControls.UIRadioButton();
			this.radNgoaiTru = new global::Janus.Windows.EditControls.UIRadioButton();
			this.label10 = new global::System.Windows.Forms.Label();
			this.label9 = new global::System.Windows.Forms.Label();
			this.chkTuThuoc = new global::Janus.Windows.EditControls.UICheckBox();
			this.grdDoiTuong = new global::Janus.Windows.GridEX.GridEX();
			this.chkKhoBan = new global::Janus.Windows.EditControls.UICheckBox();
			this.txtGhiChu = new global::Janus.Windows.GridEX.EditControls.EditBox();
			this.label8 = new global::System.Windows.Forms.Label();
			this.chkSoLuongTon = new global::Janus.Windows.EditControls.UICheckBox();
			this.label7 = new global::System.Windows.Forms.Label();
			this.label6 = new global::System.Windows.Forms.Label();
			this.label5 = new global::System.Windows.Forms.Label();
			this.txtIDKHO = new global::Janus.Windows.GridEX.EditControls.EditBox();
			this.label3 = new global::System.Windows.Forms.Label();
			this.txt_STT_HTHI = new global::Janus.Windows.GridEX.EditControls.IntegerUpDown();
			this.label2 = new global::System.Windows.Forms.Label();
			this.label1 = new global::System.Windows.Forms.Label();
			this.txtMa = new global::Janus.Windows.GridEX.EditControls.EditBox();
			this.chkTrangThaiForm = new global::Janus.Windows.EditControls.UICheckBox();
			this.uiStatusBar1 = new global::Janus.Windows.UI.StatusBar.UIStatusBar();
			this.cmdExit = new global::Janus.Windows.EditControls.UIButton();
			this.cmdSave = new global::Janus.Windows.EditControls.UIButton();
			this.toolTip1 = new global::System.Windows.Forms.ToolTip(this.components);
			this.errorProvider3 = new global::System.Windows.Forms.ErrorProvider(this.components);
			this.chkchophepkedon = new global::Janus.Windows.EditControls.UICheckBox();
			((global::System.ComponentModel.ISupportInitialize)this.grpControl).BeginInit();
			this.grpControl.SuspendLayout();
			((global::System.ComponentModel.ISupportInitialize)this.uiGroupBox4).BeginInit();
			this.uiGroupBox4.SuspendLayout();
			((global::System.ComponentModel.ISupportInitialize)this.uiGroupBox3).BeginInit();
			this.uiGroupBox3.SuspendLayout();
			((global::System.ComponentModel.ISupportInitialize)this.uiGroupBox2).BeginInit();
			this.uiGroupBox2.SuspendLayout();
			((global::System.ComponentModel.ISupportInitialize)this.uiGroupBox1).BeginInit();
			this.uiGroupBox1.SuspendLayout();
			((global::System.ComponentModel.ISupportInitialize)this.grdDoiTuong).BeginInit();
			((global::System.ComponentModel.ISupportInitialize)this.errorProvider3).BeginInit();
			base.SuspendLayout();
			this.grpControl.Controls.Add(this.chkchophepkedon);
			this.grpControl.Controls.Add(this.txtKhoanoitru);
			this.grpControl.Controls.Add(this.uiGroupBox4);
			this.grpControl.Controls.Add(this.label11);
			this.grpControl.Controls.Add(this.txtTEN);
			this.grpControl.Controls.Add(this.uiGroupBox3);
			this.grpControl.Controls.Add(this.label4);
			this.grpControl.Controls.Add(this.txtKieubiendong);
			this.grpControl.Controls.Add(this.chkChongiakhikedon);
			this.grpControl.Controls.Add(this.uiGroupBox2);
			this.grpControl.Controls.Add(this.chkHienThi);
			this.grpControl.Controls.Add(this.uiGroupBox1);
			this.grpControl.Controls.Add(this.label10);
			this.grpControl.Controls.Add(this.label9);
			this.grpControl.Controls.Add(this.chkTuThuoc);
			this.grpControl.Controls.Add(this.grdDoiTuong);
			this.grpControl.Controls.Add(this.chkKhoBan);
			this.grpControl.Controls.Add(this.txtGhiChu);
			this.grpControl.Controls.Add(this.label8);
			this.grpControl.Controls.Add(this.chkSoLuongTon);
			this.grpControl.Controls.Add(this.label7);
			this.grpControl.Controls.Add(this.label6);
			this.grpControl.Controls.Add(this.label5);
			this.grpControl.Controls.Add(this.txtIDKHO);
			this.grpControl.Controls.Add(this.label3);
			this.grpControl.Controls.Add(this.txt_STT_HTHI);
			this.grpControl.Controls.Add(this.label2);
			this.grpControl.Controls.Add(this.label1);
			this.grpControl.Controls.Add(this.txtMa);
			this.grpControl.Dock = global::System.Windows.Forms.DockStyle.Top;
			this.grpControl.Font = new global::System.Drawing.Font("Microsoft Sans Serif", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.grpControl.Location = new global::System.Drawing.Point(0, 0);
			this.grpControl.Name = "grpControl";
			this.grpControl.Size = new global::System.Drawing.Size(712, 527);
			this.grpControl.TabIndex = 1;
			this.grpControl.Text = "Thông tin kho thuốc-vật tư";
			this.grpControl.Click += new global::System.EventHandler(this.grpControl_Click);
			this.txtKhoanoitru._backcolor = global::System.Drawing.Color.WhiteSmoke;
			this.txtKhoanoitru._Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.txtKhoanoitru._TextAlign = global::System.Windows.Forms.HorizontalAlignment.Left;
			this.txtKhoanoitru.AutoCompleteList = (global::System.Collections.Generic.List<string>)componentResourceManager.GetObject("txtKhoanoitru.AutoCompleteList");
			this.txtKhoanoitru.BorderStyle = global::System.Windows.Forms.BorderStyle.FixedSingle;
			this.txtKhoanoitru.CaseSensitive = false;
			this.txtKhoanoitru.CompareNoID = true;
			this.txtKhoanoitru.DefaultCode = "-1";
			this.txtKhoanoitru.DefaultID = "-1";
			this.txtKhoanoitru.Drug_ID = null;
			this.txtKhoanoitru.ExtraWidth = 0;
			this.txtKhoanoitru.FillValueAfterSelect = false;
			this.txtKhoanoitru.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.txtKhoanoitru.Location = new global::System.Drawing.Point(100, 171);
			this.txtKhoanoitru.MaxHeight = 289;
			this.txtKhoanoitru.MinTypedCharacters = 2;
			this.txtKhoanoitru.MyCode = "-1";
			this.txtKhoanoitru.MyID = "-1";
			this.txtKhoanoitru.MyText = "";
			this.txtKhoanoitru.Name = "txtKhoanoitru";
			this.txtKhoanoitru.RaiseEvent = true;
			this.txtKhoanoitru.RaiseEventEnter = true;
			this.txtKhoanoitru.RaiseEventEnterWhenEmpty = true;
			this.txtKhoanoitru.SelectedIndex = -1;
			this.txtKhoanoitru.Size = new global::System.Drawing.Size(574, 21);
			this.txtKhoanoitru.splitChar = '@';
			this.txtKhoanoitru.splitCharIDAndCode = '#';
			this.txtKhoanoitru.TabIndex = 7;
			this.txtKhoanoitru.TakeCode = false;
			this.txtKhoanoitru.txtMyCode = null;
			this.txtKhoanoitru.txtMyCode_Edit = null;
			this.txtKhoanoitru.txtMyID = null;
			this.txtKhoanoitru.txtMyID_Edit = null;
			this.txtKhoanoitru.txtMyName = null;
			this.txtKhoanoitru.txtMyName_Edit = null;
			this.txtKhoanoitru.txtNext = null;
			this.uiGroupBox4.Controls.Add(this.optKhoAo);
			this.uiGroupBox4.Controls.Add(this.optKhothuong);
			this.uiGroupBox4.Location = new global::System.Drawing.Point(443, 125);
			this.uiGroupBox4.Name = "uiGroupBox4";
			this.uiGroupBox4.Size = new global::System.Drawing.Size(231, 35);
			this.uiGroupBox4.TabIndex = 90;
			this.optKhoAo.Location = new global::System.Drawing.Point(121, 10);
			this.optKhoAo.Name = "optKhoAo";
			this.optKhoAo.Size = new global::System.Drawing.Size(104, 23);
			this.optKhoAo.TabIndex = 80;
			this.optKhoAo.Tag = "5";
			this.optKhoAo.Text = "Kho ảo";
			this.optKhothuong.Checked = true;
			this.optKhothuong.Location = new global::System.Drawing.Point(8, 11);
			this.optKhothuong.Name = "optKhothuong";
			this.optKhothuong.Size = new global::System.Drawing.Size(95, 23);
			this.optKhothuong.TabIndex = 78;
			this.optKhothuong.TabStop = true;
			this.optKhothuong.Tag = "5";
			this.optKhothuong.Text = "Kho thường";
			this.label11.ForeColor = global::System.Drawing.Color.Red;
			this.label11.Location = new global::System.Drawing.Point(374, 137);
			this.label11.Name = "label11";
			this.label11.Size = new global::System.Drawing.Size(67, 15);
			this.label11.TabIndex = 89;
			this.label11.Text = "Kiểu kho";
			this.label11.TextAlign = global::System.Drawing.ContentAlignment.MiddleRight;
			this.txtTEN.Location = new global::System.Drawing.Point(344, 48);
			this.txtTEN.Name = "txtTEN";
			this.txtTEN.Size = new global::System.Drawing.Size(330, 21);
			this.txtTEN.TabIndex = 1;
			this.uiGroupBox3.Controls.Add(this.optChanle);
			this.uiGroupBox3.Controls.Add(this.radKhoChan);
			this.uiGroupBox3.Controls.Add(this.radKhoLe);
			this.uiGroupBox3.Location = new global::System.Drawing.Point(100, 95);
			this.uiGroupBox3.Name = "uiGroupBox3";
			this.uiGroupBox3.Size = new global::System.Drawing.Size(267, 35);
			this.uiGroupBox3.TabIndex = 85;
			this.optChanle.Location = new global::System.Drawing.Point(175, 8);
			this.optChanle.Name = "optChanle";
			this.optChanle.Size = new global::System.Drawing.Size(74, 23);
			this.optChanle.TabIndex = 5;
			this.optChanle.Tag = "3";
			this.optChanle.Text = "Cả hai";
			this.radKhoChan.Location = new global::System.Drawing.Point(9, 8);
			this.radKhoChan.Name = "radKhoChan";
			this.radKhoChan.Size = new global::System.Drawing.Size(74, 23);
			this.radKhoChan.TabIndex = 3;
			this.radKhoChan.Tag = "2";
			this.radKhoChan.Text = "Kho chẵn";
			this.radKhoLe.Checked = true;
			this.radKhoLe.Location = new global::System.Drawing.Point(95, 8);
			this.radKhoLe.Name = "radKhoLe";
			this.radKhoLe.Size = new global::System.Drawing.Size(74, 23);
			this.radKhoLe.TabIndex = 3;
			this.radKhoLe.TabStop = true;
			this.radKhoLe.Tag = "5";
			this.radKhoLe.Text = "Kho lẻ";
			this.label4.Location = new global::System.Drawing.Point(0, 313);
			this.label4.Name = "label4";
			this.label4.Size = new global::System.Drawing.Size(97, 15);
			this.label4.TabIndex = 88;
			this.label4.Text = "Kiểu biến động";
			this.label4.TextAlign = global::System.Drawing.ContentAlignment.MiddleRight;
			this.txtKieubiendong._backcolor = global::System.Drawing.SystemColors.Control;
			this.txtKieubiendong._Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Bold, global::System.Drawing.GraphicsUnit.Point, 0);
			this.txtKieubiendong._TextAlign = global::System.Windows.Forms.HorizontalAlignment.Left;
			this.txtKieubiendong.AddValues = true;
			this.txtKieubiendong.AutoCompleteList = (global::System.Collections.Generic.List<string>)componentResourceManager.GetObject("txtKieubiendong.AutoCompleteList");
			this.txtKieubiendong.BorderStyle = global::System.Windows.Forms.BorderStyle.FixedSingle;
			this.txtKieubiendong.CaseSensitive = false;
			this.txtKieubiendong.CompareNoID = true;
			this.txtKieubiendong.DefaultCode = "-1";
			this.txtKieubiendong.DefaultID = "-1";
			this.txtKieubiendong.Drug_ID = null;
			this.txtKieubiendong.ExtraWidth = 0;
			this.txtKieubiendong.FillValueAfterSelect = false;
			this.txtKieubiendong.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.txtKieubiendong.LOAI_DANHMUC = "KIEUBIENDONG";
			this.txtKieubiendong.Location = new global::System.Drawing.Point(100, 310);
			this.txtKieubiendong.MaxHeight = -1;
			this.txtKieubiendong.MinTypedCharacters = 2;
			this.txtKieubiendong.MyCode = "-1";
			this.txtKieubiendong.MyID = "-1";
			this.txtKieubiendong.Name = "txtKieubiendong";
			this.txtKieubiendong.RaiseEvent = false;
			this.txtKieubiendong.RaiseEventEnter = false;
			this.txtKieubiendong.RaiseEventEnterWhenEmpty = false;
			this.txtKieubiendong.SelectedIndex = -1;
			this.txtKieubiendong.Size = new global::System.Drawing.Size(574, 21);
			this.txtKieubiendong.splitChar = '@';
			this.txtKieubiendong.splitCharIDAndCode = '#';
			this.txtKieubiendong.TabIndex = 10;
			this.txtKieubiendong.TakeCode = false;
			this.txtKieubiendong.txtMyCode = null;
			this.txtKieubiendong.txtMyCode_Edit = null;
			this.txtKieubiendong.txtMyID = null;
			this.txtKieubiendong.txtMyID_Edit = null;
			this.txtKieubiendong.txtMyName = null;
			this.txtKieubiendong.txtMyName_Edit = null;
			this.txtKieubiendong.txtNext = null;
			this.chkChongiakhikedon.Font = new global::System.Drawing.Font("Arial", 9.75f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.chkChongiakhikedon.Location = new global::System.Drawing.Point(449, 364);
			this.chkChongiakhikedon.Name = "chkChongiakhikedon";
			this.chkChongiakhikedon.Size = new global::System.Drawing.Size(225, 23);
			this.chkChongiakhikedon.TabIndex = 86;
			this.chkChongiakhikedon.Text = "Chọn giá thuốc khi kê đơn?";
			this.toolTip1.SetToolTip(this.chkChongiakhikedon, "Chọn mục này nếu muốn cho phép kê đơn thuốc nhiều giá khi thuốc đó tồn tại 2 giá bán khác nhau trong kho( Chỉ nên dùng đối với quầy thuốc)");
			this.uiGroupBox2.Controls.Add(this.optThuocVT);
			this.uiGroupBox2.Controls.Add(this.optThuoc);
			this.uiGroupBox2.Controls.Add(this.optVT);
			this.uiGroupBox2.Location = new global::System.Drawing.Point(100, 125);
			this.uiGroupBox2.Name = "uiGroupBox2";
			this.uiGroupBox2.Size = new global::System.Drawing.Size(267, 35);
			this.uiGroupBox2.TabIndex = 84;
			this.optThuocVT.Location = new global::System.Drawing.Point(175, 11);
			this.optThuocVT.Name = "optThuocVT";
			this.optThuocVT.Size = new global::System.Drawing.Size(63, 23);
			this.optThuocVT.TabIndex = 6;
			this.optThuocVT.TabStop = true;
			this.optThuocVT.Tag = "4";
			this.optThuocVT.Text = "Cả hai";
			this.optThuoc.Checked = true;
			this.optThuoc.Location = new global::System.Drawing.Point(8, 11);
			this.optThuoc.Name = "optThuoc";
			this.optThuoc.Size = new global::System.Drawing.Size(66, 23);
			this.optThuoc.TabIndex = 6;
			this.optThuoc.TabStop = true;
			this.optThuoc.Tag = "4";
			this.optThuoc.Text = "Thuốc";
			this.optVT.Location = new global::System.Drawing.Point(95, 11);
			this.optVT.Name = "optVT";
			this.optVT.Size = new global::System.Drawing.Size(65, 23);
			this.optVT.TabIndex = 6;
			this.optVT.TabStop = true;
			this.optVT.Tag = "4";
			this.optVT.Text = "Vật tư";
			this.chkHienThi.Checked = true;
			this.chkHienThi.CheckState = global::System.Windows.Forms.CheckState.Checked;
			this.chkHienThi.Font = new global::System.Drawing.Font("Arial", 9.75f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.chkHienThi.Location = new global::System.Drawing.Point(100, 393);
			this.chkHienThi.Name = "chkHienThi";
			this.chkHienThi.Size = new global::System.Drawing.Size(225, 23);
			this.chkHienThi.TabIndex = 83;
			this.chkHienThi.Text = "Trạng thái hiệu lực?";
			this.uiGroupBox1.Controls.Add(this.radTatCa);
			this.uiGroupBox1.Controls.Add(this.radNoiTru);
			this.uiGroupBox1.Controls.Add(this.radNgoaiTru);
			this.uiGroupBox1.Location = new global::System.Drawing.Point(100, 258);
			this.uiGroupBox1.Name = "uiGroupBox1";
			this.uiGroupBox1.Size = new global::System.Drawing.Size(409, 46);
			this.uiGroupBox1.TabIndex = 82;
			this.radTatCa.Location = new global::System.Drawing.Point(26, 17);
			this.radTatCa.Name = "radTatCa";
			this.radTatCa.Size = new global::System.Drawing.Size(74, 23);
			this.radTatCa.TabIndex = 78;
			this.radTatCa.Tag = "2";
			this.radTatCa.Text = "Tất Cả";
			this.radNoiTru.Location = new global::System.Drawing.Point(266, 17);
			this.radNoiTru.Name = "radNoiTru";
			this.radNoiTru.Size = new global::System.Drawing.Size(74, 23);
			this.radNoiTru.TabIndex = 81;
			this.radNoiTru.Tag = "5";
			this.radNoiTru.Text = "Nội Trú";
			this.radNgoaiTru.Checked = true;
			this.radNgoaiTru.Location = new global::System.Drawing.Point(130, 17);
			this.radNgoaiTru.Name = "radNgoaiTru";
			this.radNgoaiTru.Size = new global::System.Drawing.Size(74, 23);
			this.radNgoaiTru.TabIndex = 79;
			this.radNgoaiTru.TabStop = true;
			this.radNgoaiTru.Tag = "5";
			this.radNgoaiTru.Text = "Ngoại Trú";
			this.label10.Location = new global::System.Drawing.Point(6, 279);
			this.label10.Name = "label10";
			this.label10.Size = new global::System.Drawing.Size(88, 15);
			this.label10.TabIndex = 80;
			this.label10.Text = "Áp Dụng";
			this.label10.TextAlign = global::System.Drawing.ContentAlignment.MiddleRight;
			this.label9.Location = new global::System.Drawing.Point(6, 172);
			this.label9.Name = "label9";
			this.label9.Size = new global::System.Drawing.Size(88, 15);
			this.label9.TabIndex = 77;
			this.label9.Text = "Thuộc Khoa";
			this.label9.TextAlign = global::System.Drawing.ContentAlignment.MiddleRight;
			this.chkTuThuoc.Location = new global::System.Drawing.Point(100, 207);
			this.chkTuThuoc.Name = "chkTuThuoc";
			this.chkTuThuoc.Size = new global::System.Drawing.Size(304, 23);
			this.chkTuThuoc.TabIndex = 8;
			this.chkTuThuoc.Text = "Là tủ thuốc khoa nội trú?";
			this.grdDoiTuong.AutomaticSort = false;
			gridEXLayout.LayoutString = componentResourceManager.GetString("grdDoiTuong_DesignTimeLayout.LayoutString");
			this.grdDoiTuong.DesignTimeLayout = gridEXLayout;
			this.grdDoiTuong.Font = new global::System.Drawing.Font("Microsoft Sans Serif", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.grdDoiTuong.GroupByBoxVisible = false;
			this.grdDoiTuong.HideSelection = global::Janus.Windows.GridEX.HideSelection.Highlight;
			this.grdDoiTuong.Location = new global::System.Drawing.Point(-3, 438);
			this.grdDoiTuong.Name = "grdDoiTuong";
			this.grdDoiTuong.RowHeaders = global::Janus.Windows.GridEX.InheritableBoolean.True;
			this.grdDoiTuong.Size = new global::System.Drawing.Size(709, 83);
			this.grdDoiTuong.TabIndex = 12;
			this.grdDoiTuong.VisualStyle = global::Janus.Windows.GridEX.VisualStyle.VS2005;
			this.chkKhoBan.Font = new global::System.Drawing.Font("Arial", 9.75f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.chkKhoBan.Location = new global::System.Drawing.Point(100, 364);
			this.chkKhoBan.Name = "chkKhoBan";
			this.chkKhoBan.Size = new global::System.Drawing.Size(409, 23);
			this.chkKhoBan.TabIndex = 11;
			this.chkKhoBan.Text = "Là quầy thuốc(Cho phép bán khách vãng lai) ?";
			this.txtGhiChu.Location = new global::System.Drawing.Point(100, 337);
			this.txtGhiChu.Name = "txtGhiChu";
			this.txtGhiChu.Size = new global::System.Drawing.Size(574, 21);
			this.txtGhiChu.TabIndex = 10;
			this.label8.Location = new global::System.Drawing.Point(6, 339);
			this.label8.Name = "label8";
			this.label8.Size = new global::System.Drawing.Size(88, 15);
			this.label8.TabIndex = 18;
			this.label8.Text = "Ghi chú";
			this.label8.TextAlign = global::System.Drawing.ContentAlignment.MiddleRight;
			this.chkSoLuongTon.Location = new global::System.Drawing.Point(100, 236);
			this.chkSoLuongTon.Name = "chkSoLuongTon";
			this.chkSoLuongTon.Size = new global::System.Drawing.Size(304, 23);
			this.chkSoLuongTon.TabIndex = 9;
			this.chkSoLuongTon.Text = "Kiểm tra số lượng tồn khi kê đơn?";
			this.label7.ForeColor = global::System.Drawing.Color.Red;
			this.label7.Location = new global::System.Drawing.Point(24, 137);
			this.label7.Name = "label7";
			this.label7.Size = new global::System.Drawing.Size(67, 15);
			this.label7.TabIndex = 16;
			this.label7.Text = "Loại kho";
			this.label7.TextAlign = global::System.Drawing.ContentAlignment.MiddleRight;
			this.label6.ForeColor = global::System.Drawing.Color.Red;
			this.label6.Location = new global::System.Drawing.Point(6, 108);
			this.label6.Name = "label6";
			this.label6.Size = new global::System.Drawing.Size(88, 15);
			this.label6.TabIndex = 15;
			this.label6.Text = "Tính chất:";
			this.label6.TextAlign = global::System.Drawing.ContentAlignment.MiddleRight;
			this.label5.ForeColor = global::System.Drawing.Color.Red;
			this.label5.Location = new global::System.Drawing.Point(6, 21);
			this.label5.Name = "label5";
			this.label5.Size = new global::System.Drawing.Size(88, 23);
			this.label5.TabIndex = 9;
			this.label5.Text = "ID kho";
			this.label5.TextAlign = global::System.Drawing.ContentAlignment.MiddleRight;
			this.txtIDKHO.CharacterCasing = global::System.Windows.Forms.CharacterCasing.Upper;
			this.txtIDKHO.Enabled = false;
			this.txtIDKHO.Font = new global::System.Drawing.Font("Microsoft Sans Serif", 9f, global::System.Drawing.FontStyle.Bold, global::System.Drawing.GraphicsUnit.Point, 0);
			this.txtIDKHO.Location = new global::System.Drawing.Point(100, 21);
			this.txtIDKHO.Name = "txtIDKHO";
			this.txtIDKHO.Size = new global::System.Drawing.Size(164, 21);
			this.txtIDKHO.TabIndex = 8;
			this.txtIDKHO.TabStop = false;
			this.label3.Location = new global::System.Drawing.Point(6, 76);
			this.label3.Name = "label3";
			this.label3.Size = new global::System.Drawing.Size(88, 15);
			this.label3.TabIndex = 5;
			this.label3.Text = "STT. Hiển thị";
			this.label3.TextAlign = global::System.Drawing.ContentAlignment.MiddleRight;
			this.txt_STT_HTHI.Location = new global::System.Drawing.Point(100, 75);
			this.txt_STT_HTHI.Maximum = 1000;
			this.txt_STT_HTHI.Name = "txt_STT_HTHI";
			this.txt_STT_HTHI.Size = new global::System.Drawing.Size(164, 21);
			this.txt_STT_HTHI.TabIndex = 2;
			this.label2.ForeColor = global::System.Drawing.Color.Red;
			this.label2.Location = new global::System.Drawing.Point(270, 51);
			this.label2.Name = "label2";
			this.label2.Size = new global::System.Drawing.Size(68, 15);
			this.label2.TabIndex = 3;
			this.label2.Text = "Tên kho";
			this.label2.TextAlign = global::System.Drawing.ContentAlignment.MiddleRight;
			this.label1.ForeColor = global::System.Drawing.Color.Red;
			this.label1.Location = new global::System.Drawing.Point(6, 48);
			this.label1.Name = "label1";
			this.label1.Size = new global::System.Drawing.Size(88, 15);
			this.label1.TabIndex = 1;
			this.label1.Text = "Mã kho";
			this.label1.TextAlign = global::System.Drawing.ContentAlignment.MiddleRight;
			this.txtMa.CharacterCasing = global::System.Windows.Forms.CharacterCasing.Upper;
			this.txtMa.Location = new global::System.Drawing.Point(100, 48);
			this.txtMa.Name = "txtMa";
			this.txtMa.Size = new global::System.Drawing.Size(164, 21);
			this.txtMa.TabIndex = 0;
			this.chkTrangThaiForm.Font = new global::System.Drawing.Font("Microsoft Sans Serif", 10f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.chkTrangThaiForm.Location = new global::System.Drawing.Point(4, 541);
			this.chkTrangThaiForm.Name = "chkTrangThaiForm";
			this.chkTrangThaiForm.Size = new global::System.Drawing.Size(204, 23);
			this.chkTrangThaiForm.TabIndex = 78;
			this.chkTrangThaiForm.Text = "Thoát form ngay sau khi Lưu kho";
			this.chkTrangThaiForm.CheckedChanged += new global::System.EventHandler(this.chkTrangThaiForm_CheckedChanged);
			this.uiStatusBar1.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.uiStatusBar1.Location = new global::System.Drawing.Point(0, 578);
			this.uiStatusBar1.Name = "uiStatusBar1";
			uistatusBarPanel.AutoSize = global::System.Windows.Forms.StatusBarPanelAutoSize.Contents;
			uistatusBarPanel.BorderColor = global::System.Drawing.Color.Empty;
			uistatusBarPanel.Key = "";
			uistatusBarPanel.ProgressBarValue = 0;
			uistatusBarPanel.Text = "Bắt buộc nhập thông tin ";
			uistatusBarPanel.Width = 147;
			uistatusBarPanel2.AutoSize = global::System.Windows.Forms.StatusBarPanelAutoSize.Contents;
			uistatusBarPanel2.BorderColor = global::System.Drawing.Color.Empty;
			uistatusBarPanel2.Key = "";
			uistatusBarPanel2.ProgressBarValue = 0;
			uistatusBarPanel2.Text = "Ctrl+S: Lưu thông tin ";
			uistatusBarPanel2.Width = 130;
			uistatusBarPanel3.AutoSize = global::System.Windows.Forms.StatusBarPanelAutoSize.Contents;
			uistatusBarPanel3.BorderColor = global::System.Drawing.Color.Empty;
			uistatusBarPanel3.Key = "";
			uistatusBarPanel3.ProgressBarValue = 0;
			uistatusBarPanel3.Text = "Esc:Thoát Form ";
			uistatusBarPanel3.Width = 105;
			uistatusBarPanel4.AutoSize = global::System.Windows.Forms.StatusBarPanelAutoSize.Contents;
			uistatusBarPanel4.BorderColor = global::System.Drawing.Color.Empty;
			uistatusBarPanel4.Key = "";
			uistatusBarPanel4.ProgressBarValue = 0;
			uistatusBarPanel4.Text = "F5: Thêm mới";
			uistatusBarPanel4.Width = 92;
			this.uiStatusBar1.Panels.AddRange(new global::Janus.Windows.UI.StatusBar.UIStatusBarPanel[]
			{
				uistatusBarPanel,
				uistatusBarPanel2,
				uistatusBarPanel3,
				uistatusBarPanel4
			});
			this.uiStatusBar1.Size = new global::System.Drawing.Size(712, 23);
			this.uiStatusBar1.TabIndex = 5;
			this.uiStatusBar1.VisualStyle = global::Janus.Windows.UI.VisualStyle.OfficeXP;
			this.cmdExit.Font = new global::System.Drawing.Font("Microsoft Sans Serif", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.cmdExit.Image = (global::System.Drawing.Image)componentResourceManager.GetObject("cmdExit.Image");
			this.cmdExit.ImageSize = new global::System.Drawing.Size(24, 24);
			this.cmdExit.Location = new global::System.Drawing.Point(348, 535);
			this.cmdExit.Name = "cmdExit";
			this.cmdExit.Size = new global::System.Drawing.Size(120, 37);
			this.cmdExit.TabIndex = 7;
			this.cmdExit.Text = "Thoát(Esc)";
			this.cmdExit.Click += new global::System.EventHandler(this.cmdExit_Click);
			this.cmdSave.Font = new global::System.Drawing.Font("Microsoft Sans Serif", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.cmdSave.Image = (global::System.Drawing.Image)componentResourceManager.GetObject("cmdSave.Image");
			this.cmdSave.ImageSize = new global::System.Drawing.Size(24, 24);
			this.cmdSave.Location = new global::System.Drawing.Point(221, 535);
			this.cmdSave.Name = "cmdSave";
			this.cmdSave.Size = new global::System.Drawing.Size(121, 37);
			this.cmdSave.TabIndex = 13;
			this.cmdSave.Text = "Lưu lại";
			this.cmdSave.Click += new global::System.EventHandler(this.cmdSave_Click);
			this.errorProvider3.ContainerControl = this;
			this.chkchophepkedon.Font = new global::System.Drawing.Font("Arial", 9.75f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.chkchophepkedon.Location = new global::System.Drawing.Point(449, 393);
			this.chkchophepkedon.Name = "chkchophepkedon";
			this.chkchophepkedon.Size = new global::System.Drawing.Size(225, 23);
			this.chkchophepkedon.TabIndex = 91;
			this.chkchophepkedon.Text = "Cho phép kê đơn";
			this.toolTip1.SetToolTip(this.chkchophepkedon, "Chọn mục này nếu muốn cho phép kê đơn thuốc nhiều giá khi thuốc đó tồn tại 2 giá bán khác nhau trong kho( Chỉ nên dùng đối với quầy thuốc)");
			base.AutoScaleDimensions = new global::System.Drawing.SizeF(6f, 13f);
			base.AutoScaleMode = global::System.Windows.Forms.AutoScaleMode.Font;
			base.ClientSize = new global::System.Drawing.Size(712, 601);
			base.Controls.Add(this.chkTrangThaiForm);
			base.Controls.Add(this.cmdExit);
			base.Controls.Add(this.cmdSave);
			base.Controls.Add(this.uiStatusBar1);
			base.Controls.Add(this.grpControl);
			base.KeyPreview = true;
			base.MaximizeBox = false;
			base.MinimizeBox = false;
			base.Name = "frm_themmoi_kho";
			base.ShowIcon = false;
			base.StartPosition = global::System.Windows.Forms.FormStartPosition.CenterParent;
			this.Text = "Thông tin kho thuốc-vật tư";
			base.Load += new global::System.EventHandler(this.frm_themmoi_kho_Load);
			((global::System.ComponentModel.ISupportInitialize)this.grpControl).EndInit();
			this.grpControl.ResumeLayout(false);
			this.grpControl.PerformLayout();
			((global::System.ComponentModel.ISupportInitialize)this.uiGroupBox4).EndInit();
			this.uiGroupBox4.ResumeLayout(false);
			((global::System.ComponentModel.ISupportInitialize)this.uiGroupBox3).EndInit();
			this.uiGroupBox3.ResumeLayout(false);
			((global::System.ComponentModel.ISupportInitialize)this.uiGroupBox2).EndInit();
			this.uiGroupBox2.ResumeLayout(false);
			((global::System.ComponentModel.ISupportInitialize)this.uiGroupBox1).EndInit();
			this.uiGroupBox1.ResumeLayout(false);
			((global::System.ComponentModel.ISupportInitialize)this.grdDoiTuong).EndInit();
			((global::System.ComponentModel.ISupportInitialize)this.errorProvider3).EndInit();
			base.ResumeLayout(false);
		}

		// Token: 0x040016EC RID: 5868
		private global::System.ComponentModel.IContainer components = null;

		// Token: 0x040016ED RID: 5869
		private global::Janus.Windows.EditControls.UIGroupBox grpControl;

		// Token: 0x040016EE RID: 5870
		private global::System.Windows.Forms.Label label3;

		// Token: 0x040016EF RID: 5871
		private global::Janus.Windows.GridEX.EditControls.IntegerUpDown txt_STT_HTHI;

		// Token: 0x040016F0 RID: 5872
		private global::System.Windows.Forms.Label label2;

		// Token: 0x040016F1 RID: 5873
		private global::Janus.Windows.GridEX.EditControls.EditBox txtTEN;

		// Token: 0x040016F2 RID: 5874
		private global::System.Windows.Forms.Label label1;

		// Token: 0x040016F3 RID: 5875
		internal global::Janus.Windows.GridEX.EditControls.EditBox txtMa;

		// Token: 0x040016F4 RID: 5876
		private global::Janus.Windows.UI.StatusBar.UIStatusBar uiStatusBar1;

		// Token: 0x040016F5 RID: 5877
		private global::Janus.Windows.EditControls.UIButton cmdExit;

		// Token: 0x040016F6 RID: 5878
		private global::Janus.Windows.EditControls.UIButton cmdSave;

		// Token: 0x040016F7 RID: 5879
		private global::System.Windows.Forms.Label label5;

		// Token: 0x040016F8 RID: 5880
		internal global::Janus.Windows.GridEX.EditControls.EditBox txtIDKHO;

		// Token: 0x040016F9 RID: 5881
		private global::System.Windows.Forms.Label label7;

		// Token: 0x040016FA RID: 5882
		private global::System.Windows.Forms.Label label6;

		// Token: 0x040016FB RID: 5883
		private global::Janus.Windows.EditControls.UIRadioButton radKhoChan;

		// Token: 0x040016FC RID: 5884
		private global::Janus.Windows.EditControls.UIRadioButton radKhoLe;

		// Token: 0x040016FD RID: 5885
		private global::Janus.Windows.EditControls.UICheckBox chkSoLuongTon;

		// Token: 0x040016FE RID: 5886
		private global::Janus.Windows.GridEX.EditControls.EditBox txtGhiChu;

		// Token: 0x040016FF RID: 5887
		private global::System.Windows.Forms.Label label8;

		// Token: 0x04001700 RID: 5888
		private global::Janus.Windows.EditControls.UICheckBox chkKhoBan;

		// Token: 0x04001701 RID: 5889
		private global::Janus.Windows.GridEX.GridEX grdDoiTuong;

		// Token: 0x04001702 RID: 5890
		private global::Janus.Windows.EditControls.UICheckBox chkTuThuoc;

		// Token: 0x04001703 RID: 5891
		private global::System.Windows.Forms.Label label9;

		// Token: 0x04001704 RID: 5892
		private global::Janus.Windows.EditControls.UICheckBox chkTrangThaiForm;

		// Token: 0x04001705 RID: 5893
		private global::Janus.Windows.EditControls.UIRadioButton radNoiTru;

		// Token: 0x04001706 RID: 5894
		private global::System.Windows.Forms.Label label10;

		// Token: 0x04001707 RID: 5895
		private global::Janus.Windows.EditControls.UIRadioButton radTatCa;

		// Token: 0x04001708 RID: 5896
		private global::Janus.Windows.EditControls.UIRadioButton radNgoaiTru;

		// Token: 0x04001709 RID: 5897
		private global::Janus.Windows.EditControls.UIGroupBox uiGroupBox1;

		// Token: 0x0400170A RID: 5898
		private global::Janus.Windows.EditControls.UICheckBox chkHienThi;

		// Token: 0x0400170B RID: 5899
		private global::Janus.Windows.EditControls.UIGroupBox uiGroupBox3;

		// Token: 0x0400170C RID: 5900
		private global::Janus.Windows.EditControls.UIGroupBox uiGroupBox2;

		// Token: 0x0400170D RID: 5901
		private global::Janus.Windows.EditControls.UIRadioButton optThuoc;

		// Token: 0x0400170E RID: 5902
		private global::Janus.Windows.EditControls.UIRadioButton optVT;

		// Token: 0x0400170F RID: 5903
		private global::Janus.Windows.EditControls.UIRadioButton optChanle;

		// Token: 0x04001710 RID: 5904
		private global::Janus.Windows.EditControls.UIRadioButton optThuocVT;

		// Token: 0x04001711 RID: 5905
		private global::Janus.Windows.EditControls.UICheckBox chkChongiakhikedon;

		// Token: 0x04001712 RID: 5906
		private global::System.Windows.Forms.ToolTip toolTip1;

		// Token: 0x04001713 RID: 5907
		private global::System.Windows.Forms.Label label4;

		// Token: 0x04001714 RID: 5908
		private global::VNS.HIS.UCs.AutoCompleteTextbox_Danhmucchung txtKieubiendong;

		// Token: 0x04001715 RID: 5909
		private global::System.Windows.Forms.ErrorProvider errorProvider3;

		// Token: 0x04001716 RID: 5910
		private global::Janus.Windows.EditControls.UIGroupBox uiGroupBox4;

		// Token: 0x04001717 RID: 5911
		private global::Janus.Windows.EditControls.UIRadioButton optKhoAo;

		// Token: 0x04001718 RID: 5912
		private global::Janus.Windows.EditControls.UIRadioButton optKhothuong;

		// Token: 0x04001719 RID: 5913
		private global::System.Windows.Forms.Label label11;

		// Token: 0x0400171A RID: 5914
		private global::VNS.HIS.UCs.AutoCompleteTextbox txtKhoanoitru;

		// Token: 0x0400171B RID: 5915
		private global::Janus.Windows.EditControls.UICheckBox chkchophepkedon;
	}
}
