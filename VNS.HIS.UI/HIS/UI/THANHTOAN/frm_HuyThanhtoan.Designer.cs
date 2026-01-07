namespace VNS.HIS.UI.THANHTOAN
{
	// Token: 0x02000128 RID: 296
	public partial class frm_HuyThanhtoan : global::System.Windows.Forms.Form
	{
		// Token: 0x06001F76 RID: 8054 RVA: 0x003D6E84 File Offset: 0x003D5084
		protected override void Dispose(bool disposing)
		{
			if (disposing && this.components != null)
			{
				this.components.Dispose();
			}
			base.Dispose(disposing);
		}

		// Token: 0x06001F77 RID: 8055 RVA: 0x003D6EBC File Offset: 0x003D50BC
		private void InitializeComponent()
		{
			this.components = new global::System.ComponentModel.Container();
			global::System.ComponentModel.ComponentResourceManager componentResourceManager = new global::System.ComponentModel.ComponentResourceManager(typeof(global::VNS.HIS.UI.THANHTOAN.frm_HuyThanhtoan));
			global::Janus.Windows.GridEX.GridEXLayout gridEXLayout = new global::Janus.Windows.GridEX.GridEXLayout();
			this.cmdPrint = new global::Janus.Windows.EditControls.UIButton();
			this.cmdExit = new global::Janus.Windows.EditControls.UIButton();
			this.chkNoview = new global::System.Windows.Forms.CheckBox();
			this.toolTip1 = new global::System.Windows.Forms.ToolTip(this.components);
			this.cmdInhoadon = new global::Janus.Windows.EditControls.UIButton();
			this.cmdInBienlai = new global::Janus.Windows.EditControls.UIButton();
			this.cmdInBienlaiTonghop = new global::Janus.Windows.EditControls.UIButton();
			this.cmdInphieuDCT = new global::Janus.Windows.EditControls.UIButton();
			this.cmdInphoiBHYT = new global::Janus.Windows.EditControls.UIButton();
			this.txtDachietkhau = new global::Janus.Windows.GridEX.EditControls.EditBox();
			this.cmdClose1 = new global::Janus.Windows.EditControls.UIButton();
			this.pnlInfor = new global::System.Windows.Forms.Panel();
			this.label1 = new global::System.Windows.Forms.Label();
			this.dtmNgayInPhoiBHYT = new global::Janus.Windows.CalendarCombo.CalendarCombo();
			this.label38 = new global::System.Windows.Forms.Label();
			this.pnlActions = new global::System.Windows.Forms.Panel();
			this.pnlHuyThanhtoan = new global::System.Windows.Forms.Panel();
			this.pnlInhoadon = new global::System.Windows.Forms.Panel();
			this.flowLayoutPanel1 = new global::System.Windows.Forms.FlowLayoutPanel();
			this.txtSoTienCanNop = new global::Janus.Windows.GridEX.EditControls.EditBox();
			this.label9 = new global::System.Windows.Forms.Label();
			this.txtTongtienDCT = new global::Janus.Windows.GridEX.EditControls.EditBox();
			this.txtsotiendathu = new global::Janus.Windows.GridEX.EditControls.EditBox();
			this.lblNgaythanhtoan = new global::System.Windows.Forms.Label();
			this.txtBNPhaiTra = new global::Janus.Windows.GridEX.EditControls.EditBox();
			this.label37 = new global::System.Windows.Forms.Label();
			this.label14 = new global::System.Windows.Forms.Label();
			this.label15 = new global::System.Windows.Forms.Label();
			this.txtBNCT = new global::Janus.Windows.GridEX.EditControls.EditBox();
			this.txtBHCT = new global::Janus.Windows.GridEX.EditControls.EditBox();
			this.txtPtramBHChiTra = new global::Janus.Windows.GridEX.EditControls.EditBox();
			this.label13 = new global::System.Windows.Forms.Label();
			this.txtPhuThu = new global::Janus.Windows.GridEX.EditControls.EditBox();
			this.dtPaymentDate = new global::Janus.Windows.CalendarCombo.CalendarCombo();
			this.label10 = new global::System.Windows.Forms.Label();
			this.lblTongtien = new global::System.Windows.Forms.Label();
			this.label11 = new global::System.Windows.Forms.Label();
			this.txtTongChiPhi = new global::Janus.Windows.GridEX.EditControls.EditBox();
			this.txtTuTuc = new global::Janus.Windows.GridEX.EditControls.EditBox();
			this.uiGroupBox2 = new global::Janus.Windows.EditControls.UIGroupBox();
			this.grdPaymentDetail = new global::Janus.Windows.GridEX.GridEX();
			this.pnlInfor.SuspendLayout();
			this.pnlActions.SuspendLayout();
			this.pnlHuyThanhtoan.SuspendLayout();
			this.pnlInhoadon.SuspendLayout();
			this.flowLayoutPanel1.SuspendLayout();
			((global::System.ComponentModel.ISupportInitialize)this.uiGroupBox2).BeginInit();
			this.uiGroupBox2.SuspendLayout();
			((global::System.ComponentModel.ISupportInitialize)this.grdPaymentDetail).BeginInit();
			base.SuspendLayout();
			this.cmdPrint.Anchor = (global::System.Windows.Forms.AnchorStyles.Bottom | global::System.Windows.Forms.AnchorStyles.Left);
			this.cmdPrint.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.cmdPrint.Image = (global::System.Drawing.Image)componentResourceManager.GetObject("cmdPrint.Image");
			this.cmdPrint.ImageSize = new global::System.Drawing.Size(20, 20);
			this.cmdPrint.Location = new global::System.Drawing.Point(310, 3);
			this.cmdPrint.Name = "cmdPrint";
			this.cmdPrint.Size = new global::System.Drawing.Size(114, 30);
			this.cmdPrint.TabIndex = 4;
			this.cmdPrint.Text = "&Hủy thanh toán";
			this.toolTip1.SetToolTip(this.cmdPrint, "Nhấn vào đây để bắt đầu hủy thanh toán cho các mục được chọn trên lưới");
			this.cmdPrint.Click += new global::System.EventHandler(this.cmdPrint_Click);
			this.cmdExit.Anchor = (global::System.Windows.Forms.AnchorStyles.Bottom | global::System.Windows.Forms.AnchorStyles.Left);
			this.cmdExit.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.cmdExit.Image = (global::System.Drawing.Image)componentResourceManager.GetObject("cmdExit.Image");
			this.cmdExit.ImageSize = new global::System.Drawing.Size(20, 20);
			this.cmdExit.Location = new global::System.Drawing.Point(438, 3);
			this.cmdExit.Name = "cmdExit";
			this.cmdExit.Size = new global::System.Drawing.Size(106, 30);
			this.cmdExit.TabIndex = 5;
			this.cmdExit.Text = "&Thoát(Esc)";
			this.toolTip1.SetToolTip(this.cmdExit, "Nhấn vào đây để hủy bỏ việc hủy thanh toán và quay lại màn hình chính");
			this.cmdExit.Click += new global::System.EventHandler(this.cmdExit_Click);
			this.chkNoview.Anchor = (global::System.Windows.Forms.AnchorStyles.Bottom | global::System.Windows.Forms.AnchorStyles.Left);
			this.chkNoview.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.chkNoview.Location = new global::System.Drawing.Point(3, 9);
			this.chkNoview.Name = "chkNoview";
			this.chkNoview.Size = new global::System.Drawing.Size(303, 20);
			this.chkNoview.TabIndex = 7;
			this.chkNoview.Text = "Hiển thị thông tin cho người dùng trước khi hủy?";
			this.toolTip1.SetToolTip(this.chkNoview, componentResourceManager.GetString("chkNoview.ToolTip"));
			this.chkNoview.UseVisualStyleBackColor = true;
			this.toolTip1.IsBalloon = true;
			this.toolTip1.ToolTipTitle = "Trợ giúp nhanh:";
			this.cmdInhoadon.Anchor = (global::System.Windows.Forms.AnchorStyles.Bottom | global::System.Windows.Forms.AnchorStyles.Right);
			this.cmdInhoadon.ButtonStyle = global::Janus.Windows.EditControls.ButtonStyle.Button;
			this.cmdInhoadon.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.cmdInhoadon.Image = (global::System.Drawing.Image)componentResourceManager.GetObject("cmdInhoadon.Image");
			this.cmdInhoadon.ImageSize = new global::System.Drawing.Size(20, 20);
			this.cmdInhoadon.Location = new global::System.Drawing.Point(514, 6);
			this.cmdInhoadon.Name = "cmdInhoadon";
			this.cmdInhoadon.Office2007ColorScheme = global::Janus.Windows.UI.Office2007ColorScheme.Custom;
			this.cmdInhoadon.Office2007CustomColor = global::System.Drawing.Color.WhiteSmoke;
			this.cmdInhoadon.Size = new global::System.Drawing.Size(107, 27);
			this.cmdInhoadon.TabIndex = 19;
			this.cmdInhoadon.Text = "In hóa đơn";
			this.toolTip1.SetToolTip(this.cmdInhoadon, "Nhấn vào đây để in hóa đơn");
			this.cmdInBienlai.Anchor = (global::System.Windows.Forms.AnchorStyles.Bottom | global::System.Windows.Forms.AnchorStyles.Right);
			this.cmdInBienlai.ButtonStyle = global::Janus.Windows.EditControls.ButtonStyle.Button;
			this.cmdInBienlai.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.cmdInBienlai.Image = (global::System.Drawing.Image)componentResourceManager.GetObject("cmdInBienlai.Image");
			this.cmdInBienlai.ImageSize = new global::System.Drawing.Size(20, 20);
			this.cmdInBienlai.Location = new global::System.Drawing.Point(401, 6);
			this.cmdInBienlai.Name = "cmdInBienlai";
			this.cmdInBienlai.Office2007ColorScheme = global::Janus.Windows.UI.Office2007ColorScheme.Custom;
			this.cmdInBienlai.Office2007CustomColor = global::System.Drawing.Color.WhiteSmoke;
			this.cmdInBienlai.Size = new global::System.Drawing.Size(107, 27);
			this.cmdInBienlai.TabIndex = 21;
			this.cmdInBienlai.Text = "In phiếu";
			this.toolTip1.SetToolTip(this.cmdInBienlai, "Nhấn vào đây để in biên lai của lần thanh toán đang chọn");
			this.cmdInBienlaiTonghop.Anchor = (global::System.Windows.Forms.AnchorStyles.Bottom | global::System.Windows.Forms.AnchorStyles.Right);
			this.cmdInBienlaiTonghop.ButtonStyle = global::Janus.Windows.EditControls.ButtonStyle.Button;
			this.cmdInBienlaiTonghop.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.cmdInBienlaiTonghop.Image = (global::System.Drawing.Image)componentResourceManager.GetObject("cmdInBienlaiTonghop.Image");
			this.cmdInBienlaiTonghop.ImageSize = new global::System.Drawing.Size(20, 20);
			this.cmdInBienlaiTonghop.Location = new global::System.Drawing.Point(288, 6);
			this.cmdInBienlaiTonghop.Name = "cmdInBienlaiTonghop";
			this.cmdInBienlaiTonghop.Office2007ColorScheme = global::Janus.Windows.UI.Office2007ColorScheme.Custom;
			this.cmdInBienlaiTonghop.Office2007CustomColor = global::System.Drawing.Color.WhiteSmoke;
			this.cmdInBienlaiTonghop.Size = new global::System.Drawing.Size(107, 27);
			this.cmdInBienlaiTonghop.TabIndex = 20;
			this.cmdInBienlaiTonghop.Text = "In tổng hợp";
			this.toolTip1.SetToolTip(this.cmdInBienlaiTonghop, "Nhấn vào đây để in biên lai tổng hợp của tất cả các lần thanh toán");
			this.cmdInphieuDCT.Anchor = (global::System.Windows.Forms.AnchorStyles.Bottom | global::System.Windows.Forms.AnchorStyles.Right);
			this.cmdInphieuDCT.ButtonStyle = global::Janus.Windows.EditControls.ButtonStyle.Button;
			this.cmdInphieuDCT.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.cmdInphieuDCT.Image = (global::System.Drawing.Image)componentResourceManager.GetObject("cmdInphieuDCT.Image");
			this.cmdInphieuDCT.ImageSize = new global::System.Drawing.Size(20, 20);
			this.cmdInphieuDCT.Location = new global::System.Drawing.Point(165, 6);
			this.cmdInphieuDCT.Name = "cmdInphieuDCT";
			this.cmdInphieuDCT.Office2007ColorScheme = global::Janus.Windows.UI.Office2007ColorScheme.Custom;
			this.cmdInphieuDCT.Office2007CustomColor = global::System.Drawing.Color.WhiteSmoke;
			this.cmdInphieuDCT.Size = new global::System.Drawing.Size(117, 27);
			this.cmdInphieuDCT.TabIndex = 22;
			this.cmdInphieuDCT.Text = "In phiếu ĐCT";
			this.toolTip1.SetToolTip(this.cmdInphieuDCT, "Nhấn vào đây để in phiếu Đồng chi trả cho Bệnh nhân");
			this.cmdInphoiBHYT.Anchor = (global::System.Windows.Forms.AnchorStyles.Bottom | global::System.Windows.Forms.AnchorStyles.Right);
			this.cmdInphoiBHYT.ButtonStyle = global::Janus.Windows.EditControls.ButtonStyle.Button;
			this.cmdInphoiBHYT.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.cmdInphoiBHYT.Image = (global::System.Drawing.Image)componentResourceManager.GetObject("cmdInphoiBHYT.Image");
			this.cmdInphoiBHYT.ImageSize = new global::System.Drawing.Size(20, 20);
			this.cmdInphoiBHYT.Location = new global::System.Drawing.Point(42, 6);
			this.cmdInphoiBHYT.Name = "cmdInphoiBHYT";
			this.cmdInphoiBHYT.Office2007ColorScheme = global::Janus.Windows.UI.Office2007ColorScheme.Custom;
			this.cmdInphoiBHYT.Office2007CustomColor = global::System.Drawing.Color.WhiteSmoke;
			this.cmdInphoiBHYT.Size = new global::System.Drawing.Size(117, 27);
			this.cmdInphoiBHYT.TabIndex = 13;
			this.cmdInphoiBHYT.Text = "In phôi BHYT";
			this.toolTip1.SetToolTip(this.cmdInphoiBHYT, "Nhấn vào đây để in phôi BHYT");
			this.txtDachietkhau.BackColor = global::System.Drawing.Color.White;
			this.txtDachietkhau.ButtonFont = new global::System.Drawing.Font("Arial", 14.25f, global::System.Drawing.FontStyle.Bold);
			this.txtDachietkhau.Font = new global::System.Drawing.Font("Arial", 14.25f, global::System.Drawing.FontStyle.Bold);
			this.txtDachietkhau.ForeColor = global::System.Drawing.Color.FromArgb(0, 0, 64);
			this.txtDachietkhau.Location = new global::System.Drawing.Point(572, 69);
			this.txtDachietkhau.Name = "txtDachietkhau";
			this.txtDachietkhau.ReadOnly = true;
			this.txtDachietkhau.Size = new global::System.Drawing.Size(200, 29);
			this.txtDachietkhau.TabIndex = 377;
			this.txtDachietkhau.Tag = "NO";
			this.txtDachietkhau.TextAlignment = global::Janus.Windows.GridEX.TextAlignment.Far;
			this.toolTip1.SetToolTip(this.txtDachietkhau, "Tổng tiền chiết khấu");
			this.txtDachietkhau.VisualStyle = global::Janus.Windows.GridEX.VisualStyle.Office2003;
			this.cmdClose1.Anchor = (global::System.Windows.Forms.AnchorStyles.Bottom | global::System.Windows.Forms.AnchorStyles.Left);
			this.cmdClose1.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.cmdClose1.Image = (global::System.Drawing.Image)componentResourceManager.GetObject("cmdClose1.Image");
			this.cmdClose1.ImageSize = new global::System.Drawing.Size(20, 20);
			this.cmdClose1.Location = new global::System.Drawing.Point(627, 3);
			this.cmdClose1.Name = "cmdClose1";
			this.cmdClose1.Size = new global::System.Drawing.Size(106, 30);
			this.cmdClose1.TabIndex = 23;
			this.cmdClose1.Text = "&Thoát(Esc)";
			this.toolTip1.SetToolTip(this.cmdClose1, "Nhấn vào đây để hủy bỏ việc hủy thanh toán và quay lại màn hình chính");
			this.pnlInfor.Controls.Add(this.label1);
			this.pnlInfor.Controls.Add(this.dtmNgayInPhoiBHYT);
			this.pnlInfor.Controls.Add(this.label38);
			this.pnlInfor.Controls.Add(this.txtDachietkhau);
			this.pnlInfor.Controls.Add(this.pnlActions);
			this.pnlInfor.Controls.Add(this.label9);
			this.pnlInfor.Controls.Add(this.txtTongtienDCT);
			this.pnlInfor.Controls.Add(this.txtsotiendathu);
			this.pnlInfor.Controls.Add(this.lblNgaythanhtoan);
			this.pnlInfor.Controls.Add(this.txtBNPhaiTra);
			this.pnlInfor.Controls.Add(this.label37);
			this.pnlInfor.Controls.Add(this.label14);
			this.pnlInfor.Controls.Add(this.label15);
			this.pnlInfor.Controls.Add(this.txtBNCT);
			this.pnlInfor.Controls.Add(this.txtBHCT);
			this.pnlInfor.Controls.Add(this.txtPtramBHChiTra);
			this.pnlInfor.Controls.Add(this.label13);
			this.pnlInfor.Controls.Add(this.txtPhuThu);
			this.pnlInfor.Controls.Add(this.dtPaymentDate);
			this.pnlInfor.Controls.Add(this.label10);
			this.pnlInfor.Controls.Add(this.lblTongtien);
			this.pnlInfor.Controls.Add(this.label11);
			this.pnlInfor.Controls.Add(this.txtTongChiPhi);
			this.pnlInfor.Controls.Add(this.txtTuTuc);
			this.pnlInfor.Dock = global::System.Windows.Forms.DockStyle.Bottom;
			this.pnlInfor.Location = new global::System.Drawing.Point(0, 473);
			this.pnlInfor.Name = "pnlInfor";
			this.pnlInfor.Size = new global::System.Drawing.Size(1008, 209);
			this.pnlInfor.TabIndex = 8;
			this.label1.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Bold, global::System.Drawing.GraphicsUnit.Point, 0);
			this.label1.ForeColor = global::System.Drawing.Color.Navy;
			this.label1.Location = new global::System.Drawing.Point(403, 124);
			this.label1.Name = "label1";
			this.label1.Size = new global::System.Drawing.Size(143, 24);
			this.label1.TabIndex = 379;
			this.label1.Text = "Ngày in phôi BHYT";
			this.label1.TextAlign = global::System.Drawing.ContentAlignment.MiddleRight;
			this.dtmNgayInPhoiBHYT.CustomFormat = "dd/MM/yyyy HH:mm:ss";
			this.dtmNgayInPhoiBHYT.DateFormat = global::Janus.Windows.CalendarCombo.DateFormat.Custom;
			this.dtmNgayInPhoiBHYT.DropDownCalendar.FirstMonth = new global::System.DateTime(2014, 4, 1, 0, 0, 0, 0);
			this.dtmNgayInPhoiBHYT.DropDownCalendar.Name = "";
			this.dtmNgayInPhoiBHYT.Enabled = false;
			this.dtmNgayInPhoiBHYT.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.dtmNgayInPhoiBHYT.Location = new global::System.Drawing.Point(572, 125);
			this.dtmNgayInPhoiBHYT.Name = "dtmNgayInPhoiBHYT";
			this.dtmNgayInPhoiBHYT.ShowUpDown = true;
			this.dtmNgayInPhoiBHYT.Size = new global::System.Drawing.Size(200, 21);
			this.dtmNgayInPhoiBHYT.TabIndex = 380;
			this.dtmNgayInPhoiBHYT.Value = new global::System.DateTime(2013, 6, 19, 0, 0, 0, 0);
			this.label38.Font = new global::System.Drawing.Font("Arial", 14.25f, global::System.Drawing.FontStyle.Bold);
			this.label38.ForeColor = global::System.Drawing.Color.FromArgb(0, 0, 64);
			this.label38.Location = new global::System.Drawing.Point(418, 73);
			this.label38.Name = "label38";
			this.label38.Size = new global::System.Drawing.Size(143, 24);
			this.label38.TabIndex = 378;
			this.label38.Text = "Đã chiết khấu:";
			this.label38.TextAlign = global::System.Drawing.ContentAlignment.MiddleRight;
			this.pnlActions.Controls.Add(this.pnlHuyThanhtoan);
			this.pnlActions.Controls.Add(this.pnlInhoadon);
			this.pnlActions.Dock = global::System.Windows.Forms.DockStyle.Bottom;
			this.pnlActions.Location = new global::System.Drawing.Point(0, 174);
			this.pnlActions.Name = "pnlActions";
			this.pnlActions.Size = new global::System.Drawing.Size(1008, 35);
			this.pnlActions.TabIndex = 0;
			this.pnlHuyThanhtoan.Controls.Add(this.cmdPrint);
			this.pnlHuyThanhtoan.Controls.Add(this.chkNoview);
			this.pnlHuyThanhtoan.Controls.Add(this.cmdExit);
			this.pnlHuyThanhtoan.Dock = global::System.Windows.Forms.DockStyle.Fill;
			this.pnlHuyThanhtoan.Location = new global::System.Drawing.Point(0, 0);
			this.pnlHuyThanhtoan.Name = "pnlHuyThanhtoan";
			this.pnlHuyThanhtoan.Size = new global::System.Drawing.Size(1008, 35);
			this.pnlHuyThanhtoan.TabIndex = 1;
			this.pnlInhoadon.Controls.Add(this.flowLayoutPanel1);
			this.pnlInhoadon.Controls.Add(this.txtSoTienCanNop);
			this.pnlInhoadon.Dock = global::System.Windows.Forms.DockStyle.Fill;
			this.pnlInhoadon.Location = new global::System.Drawing.Point(0, 0);
			this.pnlInhoadon.Name = "pnlInhoadon";
			this.pnlInhoadon.Size = new global::System.Drawing.Size(1008, 35);
			this.pnlInhoadon.TabIndex = 2;
			this.flowLayoutPanel1.Controls.Add(this.cmdClose1);
			this.flowLayoutPanel1.Controls.Add(this.cmdInhoadon);
			this.flowLayoutPanel1.Controls.Add(this.cmdInBienlai);
			this.flowLayoutPanel1.Controls.Add(this.cmdInBienlaiTonghop);
			this.flowLayoutPanel1.Controls.Add(this.cmdInphieuDCT);
			this.flowLayoutPanel1.Controls.Add(this.cmdInphoiBHYT);
			this.flowLayoutPanel1.Dock = global::System.Windows.Forms.DockStyle.Right;
			this.flowLayoutPanel1.FlowDirection = global::System.Windows.Forms.FlowDirection.RightToLeft;
			this.flowLayoutPanel1.Location = new global::System.Drawing.Point(272, 0);
			this.flowLayoutPanel1.Name = "flowLayoutPanel1";
			this.flowLayoutPanel1.Size = new global::System.Drawing.Size(736, 35);
			this.flowLayoutPanel1.TabIndex = 23;
			this.txtSoTienCanNop.BackColor = global::System.Drawing.Color.White;
			this.txtSoTienCanNop.Font = new global::System.Drawing.Font("Arial", 14.25f, global::System.Drawing.FontStyle.Bold, global::System.Drawing.GraphicsUnit.Point, 0);
			this.txtSoTienCanNop.ForeColor = global::System.Drawing.Color.Red;
			this.txtSoTienCanNop.Location = new global::System.Drawing.Point(0, 0);
			this.txtSoTienCanNop.Name = "txtSoTienCanNop";
			this.txtSoTienCanNop.ReadOnly = true;
			this.txtSoTienCanNop.Size = new global::System.Drawing.Size(167, 29);
			this.txtSoTienCanNop.TabIndex = 381;
			this.txtSoTienCanNop.Tag = "NO";
			this.txtSoTienCanNop.TextAlignment = global::Janus.Windows.GridEX.TextAlignment.Far;
			this.txtSoTienCanNop.Visible = false;
			this.txtSoTienCanNop.VisualStyle = global::Janus.Windows.GridEX.VisualStyle.Office2003;
			this.label9.Font = new global::System.Drawing.Font("Arial", 14.25f, global::System.Drawing.FontStyle.Bold);
			this.label9.ForeColor = global::System.Drawing.Color.FromArgb(0, 0, 64);
			this.label9.Location = new global::System.Drawing.Point(418, 42);
			this.label9.Name = "label9";
			this.label9.Size = new global::System.Drawing.Size(143, 24);
			this.label9.TabIndex = 371;
			this.label9.Text = "Đã thu:";
			this.label9.TextAlign = global::System.Drawing.ContentAlignment.MiddleRight;
			this.txtTongtienDCT.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Bold, global::System.Drawing.GraphicsUnit.Point, 0);
			this.txtTongtienDCT.Location = new global::System.Drawing.Point(157, 53);
			this.txtTongtienDCT.Name = "txtTongtienDCT";
			this.txtTongtienDCT.Size = new global::System.Drawing.Size(215, 21);
			this.txtTongtienDCT.TabIndex = 373;
			this.txtTongtienDCT.TextAlignment = global::Janus.Windows.GridEX.TextAlignment.Far;
			this.txtsotiendathu.BackColor = global::System.Drawing.Color.White;
			this.txtsotiendathu.ButtonFont = new global::System.Drawing.Font("Arial", 14.25f, global::System.Drawing.FontStyle.Bold);
			this.txtsotiendathu.Font = new global::System.Drawing.Font("Arial", 14.25f, global::System.Drawing.FontStyle.Bold);
			this.txtsotiendathu.ForeColor = global::System.Drawing.Color.FromArgb(0, 0, 64);
			this.txtsotiendathu.Location = new global::System.Drawing.Point(572, 37);
			this.txtsotiendathu.Name = "txtsotiendathu";
			this.txtsotiendathu.ReadOnly = true;
			this.txtsotiendathu.Size = new global::System.Drawing.Size(200, 29);
			this.txtsotiendathu.TabIndex = 370;
			this.txtsotiendathu.Tag = "NO";
			this.txtsotiendathu.TextAlignment = global::Janus.Windows.GridEX.TextAlignment.Far;
			this.txtsotiendathu.VisualStyle = global::Janus.Windows.GridEX.VisualStyle.Office2003;
			this.lblNgaythanhtoan.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Bold, global::System.Drawing.GraphicsUnit.Point, 0);
			this.lblNgaythanhtoan.ForeColor = global::System.Drawing.Color.Navy;
			this.lblNgaythanhtoan.Location = new global::System.Drawing.Point(3, 5);
			this.lblNgaythanhtoan.Name = "lblNgaythanhtoan";
			this.lblNgaythanhtoan.Size = new global::System.Drawing.Size(143, 24);
			this.lblNgaythanhtoan.TabIndex = 27;
			this.lblNgaythanhtoan.Text = "Ngày thanh toán:";
			this.lblNgaythanhtoan.TextAlign = global::System.Drawing.ContentAlignment.MiddleRight;
			this.txtBNPhaiTra.BackColor = global::System.Drawing.Color.White;
			this.txtBNPhaiTra.ButtonFont = new global::System.Drawing.Font("Arial", 14.25f, global::System.Drawing.FontStyle.Bold);
			this.txtBNPhaiTra.Font = new global::System.Drawing.Font("Arial", 14.25f, global::System.Drawing.FontStyle.Bold);
			this.txtBNPhaiTra.Location = new global::System.Drawing.Point(572, 5);
			this.txtBNPhaiTra.Name = "txtBNPhaiTra";
			this.txtBNPhaiTra.Size = new global::System.Drawing.Size(200, 29);
			this.txtBNPhaiTra.TabIndex = 347;
			this.txtBNPhaiTra.TextAlignment = global::Janus.Windows.GridEX.TextAlignment.Far;
			this.txtBNPhaiTra.VisualStyle = global::Janus.Windows.GridEX.VisualStyle.Office2003;
			this.label37.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Bold, global::System.Drawing.GraphicsUnit.Point, 0);
			this.label37.Location = new global::System.Drawing.Point(3, 50);
			this.label37.Name = "label37";
			this.label37.Size = new global::System.Drawing.Size(143, 24);
			this.label37.TabIndex = 372;
			this.label37.Text = "Tổng tiền Đồng chi trả";
			this.label37.TextAlign = global::System.Drawing.ContentAlignment.MiddleRight;
			this.label14.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Bold);
			this.label14.Location = new global::System.Drawing.Point(418, 5);
			this.label14.Name = "label14";
			this.label14.Size = new global::System.Drawing.Size(143, 31);
			this.label14.TabIndex = 346;
			this.label14.Text = "Tổng bệnh nhân trả (1+2+3):";
			this.label14.TextAlign = global::System.Drawing.ContentAlignment.TopCenter;
			this.label15.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.label15.Location = new global::System.Drawing.Point(3, 75);
			this.label15.Name = "label15";
			this.label15.Size = new global::System.Drawing.Size(143, 24);
			this.label15.TabIndex = 348;
			this.label15.Text = "BHYT chi trả :";
			this.label15.TextAlign = global::System.Drawing.ContentAlignment.MiddleRight;
			this.txtBNCT.BackColor = global::System.Drawing.Color.FromArgb(192, 255, 192);
			this.txtBNCT.ButtonFont = new global::System.Drawing.Font("Arial", 9.75f, global::System.Drawing.FontStyle.Bold, global::System.Drawing.GraphicsUnit.Point, 0);
			this.txtBNCT.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.txtBNCT.Location = new global::System.Drawing.Point(157, 101);
			this.txtBNCT.Name = "txtBNCT";
			this.txtBNCT.Size = new global::System.Drawing.Size(215, 21);
			this.txtBNCT.TabIndex = 345;
			this.txtBNCT.TextAlignment = global::Janus.Windows.GridEX.TextAlignment.Far;
			this.txtBHCT.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.txtBHCT.Location = new global::System.Drawing.Point(214, 77);
			this.txtBHCT.Name = "txtBHCT";
			this.txtBHCT.Size = new global::System.Drawing.Size(158, 21);
			this.txtBHCT.TabIndex = 349;
			this.txtBHCT.TextAlignment = global::Janus.Windows.GridEX.TextAlignment.Far;
			this.txtPtramBHChiTra.BackColor = global::System.Drawing.Color.White;
			this.txtPtramBHChiTra.BorderStyle = global::Janus.Windows.GridEX.BorderStyle.Flat;
			this.txtPtramBHChiTra.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Bold, global::System.Drawing.GraphicsUnit.Point, 0);
			this.txtPtramBHChiTra.Location = new global::System.Drawing.Point(157, 77);
			this.txtPtramBHChiTra.Name = "txtPtramBHChiTra";
			this.txtPtramBHChiTra.ReadOnly = true;
			this.txtPtramBHChiTra.Size = new global::System.Drawing.Size(55, 21);
			this.txtPtramBHChiTra.TabIndex = 368;
			this.txtPtramBHChiTra.Text = "80%";
			this.txtPtramBHChiTra.TextAlignment = global::Janus.Windows.GridEX.TextAlignment.Center;
			this.label13.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.label13.Location = new global::System.Drawing.Point(3, 100);
			this.label13.Name = "label13";
			this.label13.Size = new global::System.Drawing.Size(143, 24);
			this.label13.TabIndex = 344;
			this.label13.Text = "Bệnh nhân chi trả (1):";
			this.label13.TextAlign = global::System.Drawing.ContentAlignment.MiddleRight;
			this.txtPhuThu.BackColor = global::System.Drawing.Color.FromArgb(192, 255, 192);
			this.txtPhuThu.ButtonFont = new global::System.Drawing.Font("Arial", 9.75f, global::System.Drawing.FontStyle.Bold, global::System.Drawing.GraphicsUnit.Point, 0);
			this.txtPhuThu.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.txtPhuThu.Location = new global::System.Drawing.Point(157, 124);
			this.txtPhuThu.Name = "txtPhuThu";
			this.txtPhuThu.Size = new global::System.Drawing.Size(215, 21);
			this.txtPhuThu.TabIndex = 341;
			this.txtPhuThu.TextAlignment = global::Janus.Windows.GridEX.TextAlignment.Far;
			this.dtPaymentDate.CustomFormat = "dd/MM/yyyy HH:mm:ss";
			this.dtPaymentDate.DateFormat = global::Janus.Windows.CalendarCombo.DateFormat.Custom;
			this.dtPaymentDate.DropDownCalendar.FirstMonth = new global::System.DateTime(2014, 4, 1, 0, 0, 0, 0);
			this.dtPaymentDate.DropDownCalendar.Name = "";
			this.dtPaymentDate.Enabled = false;
			this.dtPaymentDate.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.dtPaymentDate.Location = new global::System.Drawing.Point(157, 6);
			this.dtPaymentDate.Name = "dtPaymentDate";
			this.dtPaymentDate.ShowUpDown = true;
			this.dtPaymentDate.Size = new global::System.Drawing.Size(215, 21);
			this.dtPaymentDate.TabIndex = 363;
			this.dtPaymentDate.Value = new global::System.DateTime(2013, 6, 19, 0, 0, 0, 0);
			this.label10.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.label10.Location = new global::System.Drawing.Point(3, 122);
			this.label10.Name = "label10";
			this.label10.Size = new global::System.Drawing.Size(143, 24);
			this.label10.TabIndex = 340;
			this.label10.Text = "Phụ thu (2):";
			this.label10.TextAlign = global::System.Drawing.ContentAlignment.MiddleRight;
			this.lblTongtien.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Bold, global::System.Drawing.GraphicsUnit.Point, 0);
			this.lblTongtien.Location = new global::System.Drawing.Point(3, 27);
			this.lblTongtien.Name = "lblTongtien";
			this.lblTongtien.Size = new global::System.Drawing.Size(143, 24);
			this.lblTongtien.TabIndex = 0;
			this.lblTongtien.Text = "Tổng tiền ";
			this.lblTongtien.TextAlign = global::System.Drawing.ContentAlignment.MiddleRight;
			this.label11.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.label11.Location = new global::System.Drawing.Point(3, 144);
			this.label11.Name = "label11";
			this.label11.Size = new global::System.Drawing.Size(143, 24);
			this.label11.TabIndex = 342;
			this.label11.Text = "Tự túc (3):";
			this.label11.TextAlign = global::System.Drawing.ContentAlignment.MiddleRight;
			this.txtTongChiPhi.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Bold, global::System.Drawing.GraphicsUnit.Point, 0);
			this.txtTongChiPhi.Location = new global::System.Drawing.Point(157, 30);
			this.txtTongChiPhi.Name = "txtTongChiPhi";
			this.txtTongChiPhi.Size = new global::System.Drawing.Size(215, 21);
			this.txtTongChiPhi.TabIndex = 337;
			this.txtTongChiPhi.TextAlignment = global::Janus.Windows.GridEX.TextAlignment.Far;
			this.txtTuTuc.BackColor = global::System.Drawing.Color.FromArgb(192, 255, 192);
			this.txtTuTuc.ButtonFont = new global::System.Drawing.Font("Arial", 9.75f, global::System.Drawing.FontStyle.Bold, global::System.Drawing.GraphicsUnit.Point, 0);
			this.txtTuTuc.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.txtTuTuc.Location = new global::System.Drawing.Point(157, 147);
			this.txtTuTuc.Name = "txtTuTuc";
			this.txtTuTuc.Size = new global::System.Drawing.Size(215, 21);
			this.txtTuTuc.TabIndex = 343;
			this.txtTuTuc.TextAlignment = global::Janus.Windows.GridEX.TextAlignment.Far;
			this.uiGroupBox2.Controls.Add(this.grdPaymentDetail);
			this.uiGroupBox2.Dock = global::System.Windows.Forms.DockStyle.Fill;
			this.uiGroupBox2.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.uiGroupBox2.Location = new global::System.Drawing.Point(0, 0);
			this.uiGroupBox2.Name = "uiGroupBox2";
			this.uiGroupBox2.Size = new global::System.Drawing.Size(1008, 473);
			this.uiGroupBox2.TabIndex = 9;
			this.uiGroupBox2.Text = "Chi tiết các dịch vụ đã thanh toán cho lần thanh toán đang chọn";
			this.uiGroupBox2.VisualStyle = global::Janus.Windows.UI.Dock.PanelVisualStyle.Office2003;
			this.grdPaymentDetail.AlternatingRowFormatStyle.BackColor = global::System.Drawing.Color.FromArgb(224, 224, 224);
			this.grdPaymentDetail.BuiltInTextsData = "<LocalizableData ID=\"LocalizableStrings\" Collection=\"true\"><RecordNavigator>Số bản ghi:|/</RecordNavigator></LocalizableData>";
			gridEXLayout.LayoutString = componentResourceManager.GetString("grdPaymentDetail_DesignTimeLayout.LayoutString");
			this.grdPaymentDetail.DesignTimeLayout = gridEXLayout;
			this.grdPaymentDetail.Dock = global::System.Windows.Forms.DockStyle.Fill;
			this.grdPaymentDetail.FilterMode = global::Janus.Windows.GridEX.FilterMode.Automatic;
			this.grdPaymentDetail.FilterRowFormatStyle.BackColor = global::System.Drawing.Color.FromArgb(192, 255, 192);
			this.grdPaymentDetail.FilterRowUpdateMode = global::Janus.Windows.GridEX.FilterRowUpdateMode.WhenValueChanges;
			this.grdPaymentDetail.Font = new global::System.Drawing.Font("Arial", 9f);
			this.grdPaymentDetail.FrozenColumns = 10;
			this.grdPaymentDetail.GroupByBoxVisible = false;
			this.grdPaymentDetail.GroupRowFormatStyle.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Bold);
			this.grdPaymentDetail.GroupRowFormatStyle.ForeColor = global::System.Drawing.Color.FromArgb(0, 0, 64);
			this.grdPaymentDetail.GroupTotalRowFormatStyle.BackColor = global::System.Drawing.Color.FromArgb(255, 255, 192);
			this.grdPaymentDetail.GroupTotals = global::Janus.Windows.GridEX.GroupTotals.Always;
			this.grdPaymentDetail.HideSelection = global::Janus.Windows.GridEX.HideSelection.Highlight;
			this.grdPaymentDetail.Location = new global::System.Drawing.Point(3, 17);
			this.grdPaymentDetail.Name = "grdPaymentDetail";
			this.grdPaymentDetail.RecordNavigator = true;
			this.grdPaymentDetail.RowHeaders = global::Janus.Windows.GridEX.InheritableBoolean.True;
			this.grdPaymentDetail.SelectedFormatStyle.BackColor = global::System.Drawing.Color.SteelBlue;
			this.grdPaymentDetail.Size = new global::System.Drawing.Size(1002, 453);
			this.grdPaymentDetail.TabIndex = 116;
			this.grdPaymentDetail.TableHeaders = global::Janus.Windows.GridEX.InheritableBoolean.Default;
			this.grdPaymentDetail.TotalRow = global::Janus.Windows.GridEX.InheritableBoolean.True;
			this.grdPaymentDetail.TotalRowFormatStyle.BackColor = global::System.Drawing.Color.FromArgb(192, 255, 192);
			this.grdPaymentDetail.TotalRowFormatStyle.FontBold = global::Janus.Windows.GridEX.TriState.True;
			this.grdPaymentDetail.TotalRowPosition = global::Janus.Windows.GridEX.TotalRowPosition.BottomFixed;
			this.grdPaymentDetail.VisualStyle = global::Janus.Windows.GridEX.VisualStyle.VS2005;
			base.AutoScaleDimensions = new global::System.Drawing.SizeF(6f, 13f);
			base.AutoScaleMode = global::System.Windows.Forms.AutoScaleMode.Font;
			base.ClientSize = new global::System.Drawing.Size(1008, 682);
			base.Controls.Add(this.uiGroupBox2);
			base.Controls.Add(this.pnlInfor);
			base.KeyPreview = true;
			base.MaximizeBox = false;
			base.MinimizeBox = false;
			base.Name = "frm_HuyThanhtoan";
			base.ShowIcon = false;
			base.StartPosition = global::System.Windows.Forms.FormStartPosition.CenterScreen;
			this.Text = "Hủy thông tin thanh toán";
			base.Load += new global::System.EventHandler(this.frm_HuyThanhtoan_Load);
			this.pnlInfor.ResumeLayout(false);
			this.pnlInfor.PerformLayout();
			this.pnlActions.ResumeLayout(false);
			this.pnlHuyThanhtoan.ResumeLayout(false);
			this.pnlInhoadon.ResumeLayout(false);
			this.pnlInhoadon.PerformLayout();
			this.flowLayoutPanel1.ResumeLayout(false);
			((global::System.ComponentModel.ISupportInitialize)this.uiGroupBox2).EndInit();
			this.uiGroupBox2.ResumeLayout(false);
			((global::System.ComponentModel.ISupportInitialize)this.grdPaymentDetail).EndInit();
			base.ResumeLayout(false);
		}

		// Token: 0x04003325 RID: 13093
		private global::System.ComponentModel.IContainer components = null;

		// Token: 0x04003326 RID: 13094
		private global::Janus.Windows.EditControls.UIButton cmdPrint;

		// Token: 0x04003327 RID: 13095
		private global::Janus.Windows.EditControls.UIButton cmdExit;

		// Token: 0x04003328 RID: 13096
		private global::System.Windows.Forms.CheckBox chkNoview;

		// Token: 0x04003329 RID: 13097
		private global::System.Windows.Forms.ToolTip toolTip1;

		// Token: 0x0400332A RID: 13098
		private global::System.Windows.Forms.Panel pnlInfor;

		// Token: 0x0400332B RID: 13099
		private global::System.Windows.Forms.Panel pnlActions;

		// Token: 0x0400332C RID: 13100
		private global::System.Windows.Forms.Panel pnlInhoadon;

		// Token: 0x0400332D RID: 13101
		private global::System.Windows.Forms.Panel pnlHuyThanhtoan;

		// Token: 0x0400332E RID: 13102
		private global::Janus.Windows.EditControls.UIGroupBox uiGroupBox2;

		// Token: 0x0400332F RID: 13103
		private global::System.Windows.Forms.FlowLayoutPanel flowLayoutPanel1;

		// Token: 0x04003330 RID: 13104
		private global::Janus.Windows.EditControls.UIButton cmdInhoadon;

		// Token: 0x04003331 RID: 13105
		private global::Janus.Windows.EditControls.UIButton cmdInBienlai;

		// Token: 0x04003332 RID: 13106
		private global::Janus.Windows.EditControls.UIButton cmdInBienlaiTonghop;

		// Token: 0x04003333 RID: 13107
		private global::Janus.Windows.EditControls.UIButton cmdInphieuDCT;

		// Token: 0x04003334 RID: 13108
		private global::Janus.Windows.EditControls.UIButton cmdInphoiBHYT;

		// Token: 0x04003335 RID: 13109
		private global::System.Windows.Forms.Label label38;

		// Token: 0x04003336 RID: 13110
		private global::Janus.Windows.GridEX.EditControls.EditBox txtDachietkhau;

		// Token: 0x04003337 RID: 13111
		private global::System.Windows.Forms.Label label9;

		// Token: 0x04003338 RID: 13112
		private global::Janus.Windows.GridEX.EditControls.EditBox txtTongtienDCT;

		// Token: 0x04003339 RID: 13113
		private global::Janus.Windows.GridEX.EditControls.EditBox txtsotiendathu;

		// Token: 0x0400333A RID: 13114
		private global::System.Windows.Forms.Label lblNgaythanhtoan;

		// Token: 0x0400333B RID: 13115
		private global::Janus.Windows.GridEX.EditControls.EditBox txtBNPhaiTra;

		// Token: 0x0400333C RID: 13116
		private global::System.Windows.Forms.Label label37;

		// Token: 0x0400333D RID: 13117
		private global::System.Windows.Forms.Label label14;

		// Token: 0x0400333E RID: 13118
		private global::System.Windows.Forms.Label label15;

		// Token: 0x0400333F RID: 13119
		private global::Janus.Windows.GridEX.EditControls.EditBox txtBNCT;

		// Token: 0x04003340 RID: 13120
		private global::Janus.Windows.GridEX.EditControls.EditBox txtBHCT;

		// Token: 0x04003341 RID: 13121
		private global::Janus.Windows.GridEX.EditControls.EditBox txtPtramBHChiTra;

		// Token: 0x04003342 RID: 13122
		private global::System.Windows.Forms.Label label13;

		// Token: 0x04003343 RID: 13123
		private global::Janus.Windows.GridEX.EditControls.EditBox txtPhuThu;

		// Token: 0x04003344 RID: 13124
		private global::Janus.Windows.CalendarCombo.CalendarCombo dtPaymentDate;

		// Token: 0x04003345 RID: 13125
		private global::System.Windows.Forms.Label label10;

		// Token: 0x04003346 RID: 13126
		private global::System.Windows.Forms.Label lblTongtien;

		// Token: 0x04003347 RID: 13127
		private global::System.Windows.Forms.Label label11;

		// Token: 0x04003348 RID: 13128
		private global::Janus.Windows.GridEX.EditControls.EditBox txtTongChiPhi;

		// Token: 0x04003349 RID: 13129
		private global::Janus.Windows.GridEX.EditControls.EditBox txtTuTuc;

		// Token: 0x0400334A RID: 13130
		private global::System.Windows.Forms.Label label1;

		// Token: 0x0400334B RID: 13131
		private global::Janus.Windows.CalendarCombo.CalendarCombo dtmNgayInPhoiBHYT;

		// Token: 0x0400334C RID: 13132
		private global::Janus.Windows.EditControls.UIButton cmdClose1;

		// Token: 0x0400334D RID: 13133
		public global::Janus.Windows.GridEX.EditControls.EditBox txtSoTienCanNop;

		// Token: 0x0400334E RID: 13134
		private global::Janus.Windows.GridEX.GridEX grdPaymentDetail;
	}
}
