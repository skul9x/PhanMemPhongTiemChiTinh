namespace VNS.HIS.UI.THANHTOAN
{
	// Token: 0x02000120 RID: 288
	public partial class frm_Tralaitien : global::System.Windows.Forms.Form
	{
		// Token: 0x06001E59 RID: 7769 RVA: 0x003B6764 File Offset: 0x003B4964
		protected override void Dispose(bool disposing)
		{
			if (disposing && this.components != null)
			{
				this.components.Dispose();
			}
			base.Dispose(disposing);
		}

		// Token: 0x06001E5A RID: 7770 RVA: 0x003B679C File Offset: 0x003B499C
		private void InitializeComponent()
		{
			this.components = new global::System.ComponentModel.Container();
			global::System.ComponentModel.ComponentResourceManager componentResourceManager = new global::System.ComponentModel.ComponentResourceManager(typeof(global::VNS.HIS.UI.THANHTOAN.frm_Tralaitien));
			global::Janus.Windows.GridEX.GridEXLayout gridEXLayout = new global::Janus.Windows.GridEX.GridEXLayout();
			this.cmdPrint = new global::Janus.Windows.EditControls.UIButton();
			this.cmdExit = new global::Janus.Windows.EditControls.UIButton();
			this.chkNoview = new global::System.Windows.Forms.CheckBox();
			this.toolTip1 = new global::System.Windows.Forms.ToolTip(this.components);
			this.cmdInhoadon = new global::Janus.Windows.EditControls.UIButton();
			this.cmdInBienlai = new global::Janus.Windows.EditControls.UIButton();
			this.cmdClose1 = new global::Janus.Windows.EditControls.UIButton();
			this.pnlInfor = new global::System.Windows.Forms.Panel();
			this.label13 = new global::System.Windows.Forms.Label();
			this.label10 = new global::System.Windows.Forms.Label();
			this.txtMathanhtoan = new global::Janus.Windows.GridEX.EditControls.EditBox();
			this.label4 = new global::System.Windows.Forms.Label();
			this.txtDichvutralai = new global::Janus.Windows.GridEX.EditControls.EditBox();
			this.label9 = new global::System.Windows.Forms.Label();
			this.txtNguoinop = new global::Janus.Windows.GridEX.EditControls.EditBox();
			this.label8 = new global::System.Windows.Forms.Label();
			this.txtCo = new global::Janus.Windows.GridEX.EditControls.EditBox();
			this.label7 = new global::System.Windows.Forms.Label();
			this.txtNo = new global::Janus.Windows.GridEX.EditControls.EditBox();
			this.label6 = new global::System.Windows.Forms.Label();
			this.txtSoCTgoc = new global::Janus.Windows.GridEX.EditControls.EditBox();
			this.label5 = new global::System.Windows.Forms.Label();
			this.txtSotien = new global::Janus.Windows.GridEX.EditControls.EditBox();
			this.dtpngaythanhtoan = new global::Janus.Windows.CalendarCombo.CalendarCombo();
			this.label2 = new global::System.Windows.Forms.Label();
			this.label1 = new global::System.Windows.Forms.Label();
			this.txtIDthanhtoan = new global::Janus.Windows.GridEX.EditControls.EditBox();
			this.label3 = new global::System.Windows.Forms.Label();
			this.txtMaphieu = new global::Janus.Windows.GridEX.EditControls.EditBox();
			this.pnlActions = new global::System.Windows.Forms.Panel();
			this.pnlInhoadon = new global::System.Windows.Forms.Panel();
			this.flowLayoutPanel1 = new global::System.Windows.Forms.FlowLayoutPanel();
			this.pnlHuyThanhtoan = new global::System.Windows.Forms.Panel();
			this.uiGroupBox2 = new global::Janus.Windows.EditControls.UIGroupBox();
			this.grdPaymentDetail = new global::Janus.Windows.GridEX.GridEX();
			this.label11 = new global::System.Windows.Forms.Label();
			this.txtIDPhieuthu = new global::Janus.Windows.GridEX.EditControls.EditBox();
			this.txtLydohuy = new global::VNS.HIS.UCs.AutoCompleteTextbox_Danhmucchung();
			this.pnlInfor.SuspendLayout();
			this.pnlActions.SuspendLayout();
			this.pnlInhoadon.SuspendLayout();
			this.flowLayoutPanel1.SuspendLayout();
			this.pnlHuyThanhtoan.SuspendLayout();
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
			this.cmdPrint.Text = "Hủy phiếu chi";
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
			this.cmdExit.Text = "Thoát(Esc)";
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
			this.cmdInhoadon.Location = new global::System.Drawing.Point(546, 6);
			this.cmdInhoadon.Name = "cmdInhoadon";
			this.cmdInhoadon.Office2007ColorScheme = global::Janus.Windows.UI.Office2007ColorScheme.Custom;
			this.cmdInhoadon.Office2007CustomColor = global::System.Drawing.Color.WhiteSmoke;
			this.cmdInhoadon.Size = new global::System.Drawing.Size(107, 27);
			this.cmdInhoadon.TabIndex = 5;
			this.cmdInhoadon.Text = "In phiếu chi";
			this.toolTip1.SetToolTip(this.cmdInhoadon, "Nhấn vào đây để in phiếu chi");
			this.cmdInBienlai.Anchor = (global::System.Windows.Forms.AnchorStyles.Bottom | global::System.Windows.Forms.AnchorStyles.Right);
			this.cmdInBienlai.ButtonStyle = global::Janus.Windows.EditControls.ButtonStyle.Button;
			this.cmdInBienlai.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.cmdInBienlai.Image = (global::System.Drawing.Image)componentResourceManager.GetObject("cmdInBienlai.Image");
			this.cmdInBienlai.ImageSize = new global::System.Drawing.Size(20, 20);
			this.cmdInBienlai.Location = new global::System.Drawing.Point(433, 6);
			this.cmdInBienlai.Name = "cmdInBienlai";
			this.cmdInBienlai.Office2007ColorScheme = global::Janus.Windows.UI.Office2007ColorScheme.Custom;
			this.cmdInBienlai.Office2007CustomColor = global::System.Drawing.Color.WhiteSmoke;
			this.cmdInBienlai.Size = new global::System.Drawing.Size(107, 27);
			this.cmdInBienlai.TabIndex = 6;
			this.cmdInBienlai.Text = "In biên lai";
			this.toolTip1.SetToolTip(this.cmdInBienlai, "Nhấn vào đây để in biên lai của lần thanh toán đang chọn");
			this.cmdClose1.Anchor = (global::System.Windows.Forms.AnchorStyles.Bottom | global::System.Windows.Forms.AnchorStyles.Left);
			this.cmdClose1.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.cmdClose1.Image = (global::System.Drawing.Image)componentResourceManager.GetObject("cmdClose1.Image");
			this.cmdClose1.ImageSize = new global::System.Drawing.Size(20, 20);
			this.cmdClose1.Location = new global::System.Drawing.Point(659, 3);
			this.cmdClose1.Name = "cmdClose1";
			this.cmdClose1.Size = new global::System.Drawing.Size(106, 30);
			this.cmdClose1.TabIndex = 7;
			this.cmdClose1.Text = "&Thoát(Esc)";
			this.toolTip1.SetToolTip(this.cmdClose1, "Nhấn vào đây để hủy bỏ việc hủy thanh toán và quay lại màn hình chính");
			this.pnlInfor.Controls.Add(this.txtLydohuy);
			this.pnlInfor.Controls.Add(this.label11);
			this.pnlInfor.Controls.Add(this.txtIDPhieuthu);
			this.pnlInfor.Controls.Add(this.label13);
			this.pnlInfor.Controls.Add(this.label10);
			this.pnlInfor.Controls.Add(this.txtMathanhtoan);
			this.pnlInfor.Controls.Add(this.label4);
			this.pnlInfor.Controls.Add(this.txtDichvutralai);
			this.pnlInfor.Controls.Add(this.label9);
			this.pnlInfor.Controls.Add(this.txtNguoinop);
			this.pnlInfor.Controls.Add(this.label8);
			this.pnlInfor.Controls.Add(this.txtCo);
			this.pnlInfor.Controls.Add(this.label7);
			this.pnlInfor.Controls.Add(this.txtNo);
			this.pnlInfor.Controls.Add(this.label6);
			this.pnlInfor.Controls.Add(this.txtSoCTgoc);
			this.pnlInfor.Controls.Add(this.label5);
			this.pnlInfor.Controls.Add(this.txtSotien);
			this.pnlInfor.Controls.Add(this.dtpngaythanhtoan);
			this.pnlInfor.Controls.Add(this.label2);
			this.pnlInfor.Controls.Add(this.label1);
			this.pnlInfor.Controls.Add(this.txtIDthanhtoan);
			this.pnlInfor.Controls.Add(this.label3);
			this.pnlInfor.Controls.Add(this.txtMaphieu);
			this.pnlInfor.Controls.Add(this.pnlActions);
			this.pnlInfor.Dock = global::System.Windows.Forms.DockStyle.Bottom;
			this.pnlInfor.Location = new global::System.Drawing.Point(0, 486);
			this.pnlInfor.Name = "pnlInfor";
			this.pnlInfor.Size = new global::System.Drawing.Size(1008, 244);
			this.pnlInfor.TabIndex = 8;
			this.label13.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.label13.ForeColor = global::System.Drawing.Color.Black;
			this.label13.Location = new global::System.Drawing.Point(19, 173);
			this.label13.Name = "label13";
			this.label13.Size = new global::System.Drawing.Size(114, 20);
			this.label13.TabIndex = 528;
			this.label13.Text = "Lý do trả tiền";
			this.label13.TextAlign = global::System.Drawing.ContentAlignment.MiddleRight;
			this.label10.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.label10.ForeColor = global::System.Drawing.Color.Black;
			this.label10.Location = new global::System.Drawing.Point(19, 87);
			this.label10.Name = "label10";
			this.label10.Size = new global::System.Drawing.Size(114, 20);
			this.label10.TabIndex = 526;
			this.label10.Text = "Mã thanh toán";
			this.label10.TextAlign = global::System.Drawing.ContentAlignment.MiddleRight;
			this.txtMathanhtoan.Enabled = false;
			this.txtMathanhtoan.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.txtMathanhtoan.Location = new global::System.Drawing.Point(139, 87);
			this.txtMathanhtoan.Name = "txtMathanhtoan";
			this.txtMathanhtoan.ReadOnly = true;
			this.txtMathanhtoan.Size = new global::System.Drawing.Size(216, 21);
			this.txtMathanhtoan.TabIndex = 525;
			this.txtMathanhtoan.TabStop = false;
			this.label4.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.label4.ForeColor = global::System.Drawing.Color.Black;
			this.label4.Location = new global::System.Drawing.Point(19, 141);
			this.label4.Name = "label4";
			this.label4.Size = new global::System.Drawing.Size(114, 20);
			this.label4.TabIndex = 524;
			this.label4.Text = "Dịch vụ trả lại";
			this.label4.TextAlign = global::System.Drawing.ContentAlignment.MiddleRight;
			this.txtDichvutralai.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.txtDichvutralai.Location = new global::System.Drawing.Point(139, 142);
			this.txtDichvutralai.MaxLength = 255;
			this.txtDichvutralai.Name = "txtDichvutralai";
			this.txtDichvutralai.ReadOnly = true;
			this.txtDichvutralai.Size = new global::System.Drawing.Size(641, 21);
			this.txtDichvutralai.TabIndex = 509;
			this.txtDichvutralai.TabStop = false;
			this.label9.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.label9.ForeColor = global::System.Drawing.Color.Black;
			this.label9.Location = new global::System.Drawing.Point(19, 114);
			this.label9.Name = "label9";
			this.label9.Size = new global::System.Drawing.Size(114, 20);
			this.label9.TabIndex = 523;
			this.label9.Text = "Người nộp";
			this.label9.TextAlign = global::System.Drawing.ContentAlignment.MiddleRight;
			this.txtNguoinop.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.txtNguoinop.Location = new global::System.Drawing.Point(139, 114);
			this.txtNguoinop.Name = "txtNguoinop";
			this.txtNguoinop.ReadOnly = true;
			this.txtNguoinop.Size = new global::System.Drawing.Size(216, 21);
			this.txtNguoinop.TabIndex = 508;
			this.txtNguoinop.TabStop = false;
			this.label8.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.label8.ForeColor = global::System.Drawing.Color.Black;
			this.label8.Location = new global::System.Drawing.Point(379, 91);
			this.label8.Name = "label8";
			this.label8.Size = new global::System.Drawing.Size(94, 18);
			this.label8.TabIndex = 522;
			this.label8.Text = "Tài khoản có";
			this.label8.TextAlign = global::System.Drawing.ContentAlignment.MiddleRight;
			this.txtCo.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.txtCo.Location = new global::System.Drawing.Point(479, 89);
			this.txtCo.Name = "txtCo";
			this.txtCo.Size = new global::System.Drawing.Size(301, 21);
			this.txtCo.TabIndex = 2;
			this.label7.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.label7.ForeColor = global::System.Drawing.Color.Black;
			this.label7.Location = new global::System.Drawing.Point(379, 64);
			this.label7.Name = "label7";
			this.label7.Size = new global::System.Drawing.Size(94, 18);
			this.label7.TabIndex = 521;
			this.label7.Text = "Tài khoản nợ";
			this.label7.TextAlign = global::System.Drawing.ContentAlignment.MiddleRight;
			this.txtNo.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.txtNo.Location = new global::System.Drawing.Point(479, 62);
			this.txtNo.Name = "txtNo";
			this.txtNo.Size = new global::System.Drawing.Size(301, 21);
			this.txtNo.TabIndex = 1;
			this.label6.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.label6.ForeColor = global::System.Drawing.Color.Black;
			this.label6.Location = new global::System.Drawing.Point(379, 37);
			this.label6.Name = "label6";
			this.label6.Size = new global::System.Drawing.Size(94, 18);
			this.label6.TabIndex = 520;
			this.label6.Text = "Số lượng CT gốc";
			this.label6.TextAlign = global::System.Drawing.ContentAlignment.MiddleRight;
			this.txtSoCTgoc.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.txtSoCTgoc.Location = new global::System.Drawing.Point(479, 35);
			this.txtSoCTgoc.Name = "txtSoCTgoc";
			this.txtSoCTgoc.Size = new global::System.Drawing.Size(301, 21);
			this.txtSoCTgoc.TabIndex = 0;
			this.label5.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.label5.ForeColor = global::System.Drawing.Color.Black;
			this.label5.Location = new global::System.Drawing.Point(574, 13);
			this.label5.Name = "label5";
			this.label5.Size = new global::System.Drawing.Size(54, 17);
			this.label5.TabIndex = 519;
			this.label5.Text = "Số tiền";
			this.txtSotien.Enabled = false;
			this.txtSotien.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.txtSotien.Location = new global::System.Drawing.Point(634, 8);
			this.txtSotien.Name = "txtSotien";
			this.txtSotien.ReadOnly = true;
			this.txtSotien.Size = new global::System.Drawing.Size(146, 21);
			this.txtSotien.TabIndex = 510;
			this.txtSotien.TabStop = false;
			this.txtSotien.TextAlignment = global::Janus.Windows.GridEX.TextAlignment.Far;
			this.dtpngaythanhtoan.CustomFormat = "dd/MM/yyyy";
			this.dtpngaythanhtoan.DateFormat = global::Janus.Windows.CalendarCombo.DateFormat.Custom;
			this.dtpngaythanhtoan.DropDownCalendar.Name = "";
			this.dtpngaythanhtoan.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.dtpngaythanhtoan.Location = new global::System.Drawing.Point(139, 6);
			this.dtpngaythanhtoan.Name = "dtpngaythanhtoan";
			this.dtpngaythanhtoan.ReadOnly = true;
			this.dtpngaythanhtoan.ShowUpDown = true;
			this.dtpngaythanhtoan.Size = new global::System.Drawing.Size(216, 21);
			this.dtpngaythanhtoan.TabIndex = 518;
			this.dtpngaythanhtoan.TabStop = false;
			this.label2.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.label2.ForeColor = global::System.Drawing.Color.Black;
			this.label2.Location = new global::System.Drawing.Point(19, 6);
			this.label2.Name = "label2";
			this.label2.Size = new global::System.Drawing.Size(114, 20);
			this.label2.TabIndex = 517;
			this.label2.Text = "Ngày thực hiện";
			this.label2.TextAlign = global::System.Drawing.ContentAlignment.MiddleRight;
			this.label1.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.label1.ForeColor = global::System.Drawing.Color.Black;
			this.label1.Location = new global::System.Drawing.Point(19, 60);
			this.label1.Name = "label1";
			this.label1.Size = new global::System.Drawing.Size(114, 20);
			this.label1.TabIndex = 516;
			this.label1.Text = "ID thanh toán";
			this.label1.TextAlign = global::System.Drawing.ContentAlignment.MiddleRight;
			this.txtIDthanhtoan.Enabled = false;
			this.txtIDthanhtoan.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.txtIDthanhtoan.Location = new global::System.Drawing.Point(139, 60);
			this.txtIDthanhtoan.Name = "txtIDthanhtoan";
			this.txtIDthanhtoan.ReadOnly = true;
			this.txtIDthanhtoan.Size = new global::System.Drawing.Size(216, 21);
			this.txtIDthanhtoan.TabIndex = 515;
			this.txtIDthanhtoan.TabStop = false;
			this.label3.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.label3.ForeColor = global::System.Drawing.Color.Black;
			this.label3.Location = new global::System.Drawing.Point(19, 33);
			this.label3.Name = "label3";
			this.label3.Size = new global::System.Drawing.Size(114, 20);
			this.label3.TabIndex = 514;
			this.label3.Text = "Mã phiếu chi";
			this.label3.TextAlign = global::System.Drawing.ContentAlignment.MiddleRight;
			this.txtMaphieu.Enabled = false;
			this.txtMaphieu.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.txtMaphieu.Location = new global::System.Drawing.Point(139, 33);
			this.txtMaphieu.Name = "txtMaphieu";
			this.txtMaphieu.ReadOnly = true;
			this.txtMaphieu.Size = new global::System.Drawing.Size(216, 21);
			this.txtMaphieu.TabIndex = 507;
			this.txtMaphieu.TabStop = false;
			this.pnlActions.Controls.Add(this.pnlInhoadon);
			this.pnlActions.Controls.Add(this.pnlHuyThanhtoan);
			this.pnlActions.Dock = global::System.Windows.Forms.DockStyle.Bottom;
			this.pnlActions.Location = new global::System.Drawing.Point(0, 209);
			this.pnlActions.Name = "pnlActions";
			this.pnlActions.Size = new global::System.Drawing.Size(1008, 35);
			this.pnlActions.TabIndex = 0;
			this.pnlInhoadon.Controls.Add(this.flowLayoutPanel1);
			this.pnlInhoadon.Dock = global::System.Windows.Forms.DockStyle.Fill;
			this.pnlInhoadon.Location = new global::System.Drawing.Point(0, 0);
			this.pnlInhoadon.Name = "pnlInhoadon";
			this.pnlInhoadon.Size = new global::System.Drawing.Size(1008, 35);
			this.pnlInhoadon.TabIndex = 2;
			this.flowLayoutPanel1.Controls.Add(this.cmdClose1);
			this.flowLayoutPanel1.Controls.Add(this.cmdInhoadon);
			this.flowLayoutPanel1.Controls.Add(this.cmdInBienlai);
			this.flowLayoutPanel1.Dock = global::System.Windows.Forms.DockStyle.Right;
			this.flowLayoutPanel1.FlowDirection = global::System.Windows.Forms.FlowDirection.RightToLeft;
			this.flowLayoutPanel1.Location = new global::System.Drawing.Point(240, 0);
			this.flowLayoutPanel1.Name = "flowLayoutPanel1";
			this.flowLayoutPanel1.Size = new global::System.Drawing.Size(768, 35);
			this.flowLayoutPanel1.TabIndex = 23;
			this.pnlHuyThanhtoan.Controls.Add(this.cmdPrint);
			this.pnlHuyThanhtoan.Controls.Add(this.chkNoview);
			this.pnlHuyThanhtoan.Controls.Add(this.cmdExit);
			this.pnlHuyThanhtoan.Dock = global::System.Windows.Forms.DockStyle.Fill;
			this.pnlHuyThanhtoan.Location = new global::System.Drawing.Point(0, 0);
			this.pnlHuyThanhtoan.Name = "pnlHuyThanhtoan";
			this.pnlHuyThanhtoan.Size = new global::System.Drawing.Size(1008, 35);
			this.pnlHuyThanhtoan.TabIndex = 1;
			this.uiGroupBox2.Controls.Add(this.grdPaymentDetail);
			this.uiGroupBox2.Dock = global::System.Windows.Forms.DockStyle.Fill;
			this.uiGroupBox2.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.uiGroupBox2.Location = new global::System.Drawing.Point(0, 0);
			this.uiGroupBox2.Name = "uiGroupBox2";
			this.uiGroupBox2.Size = new global::System.Drawing.Size(1008, 486);
			this.uiGroupBox2.TabIndex = 9;
			this.uiGroupBox2.Text = "Chi tiết các dịch vụ đã trả lại tiền cho bệnh nhân";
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
			this.grdPaymentDetail.Size = new global::System.Drawing.Size(1002, 466);
			this.grdPaymentDetail.TabIndex = 116;
			this.grdPaymentDetail.TableHeaders = global::Janus.Windows.GridEX.InheritableBoolean.Default;
			this.grdPaymentDetail.TotalRow = global::Janus.Windows.GridEX.InheritableBoolean.True;
			this.grdPaymentDetail.TotalRowFormatStyle.BackColor = global::System.Drawing.Color.FromArgb(192, 255, 192);
			this.grdPaymentDetail.TotalRowFormatStyle.FontBold = global::Janus.Windows.GridEX.TriState.True;
			this.grdPaymentDetail.TotalRowPosition = global::Janus.Windows.GridEX.TotalRowPosition.BottomFixed;
			this.grdPaymentDetail.VisualStyle = global::Janus.Windows.GridEX.VisualStyle.VS2005;
			this.label11.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.label11.ForeColor = global::System.Drawing.Color.Black;
			this.label11.Location = new global::System.Drawing.Point(379, 11);
			this.label11.Name = "label11";
			this.label11.Size = new global::System.Drawing.Size(94, 18);
			this.label11.TabIndex = 530;
			this.label11.Text = "ID:";
			this.label11.TextAlign = global::System.Drawing.ContentAlignment.MiddleRight;
			this.txtIDPhieuthu.Enabled = false;
			this.txtIDPhieuthu.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.txtIDPhieuthu.Location = new global::System.Drawing.Point(479, 9);
			this.txtIDPhieuthu.Name = "txtIDPhieuthu";
			this.txtIDPhieuthu.ReadOnly = true;
			this.txtIDPhieuthu.Size = new global::System.Drawing.Size(89, 21);
			this.txtIDPhieuthu.TabIndex = 529;
			this.txtIDPhieuthu.TabStop = false;
			this.txtLydohuy._backcolor = global::System.Drawing.Color.FromArgb(192, 255, 255);
			this.txtLydohuy._Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Bold, global::System.Drawing.GraphicsUnit.Point, 0);
			this.txtLydohuy.AutoCompleteList = null;
			this.txtLydohuy.BorderStyle = global::System.Windows.Forms.BorderStyle.FixedSingle;
			this.txtLydohuy.CaseSensitive = false;
			this.txtLydohuy.CompareNoID = true;
			this.txtLydohuy.DefaultCode = "-1";
			this.txtLydohuy.DefaultID = "-1";
			this.txtLydohuy.Drug_ID = null;
			this.txtLydohuy.ExtraWidth = 0;
			this.txtLydohuy.FillValueAfterSelect = false;
			this.txtLydohuy.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.txtLydohuy.LOAI_DANHMUC = "LYDOTRATIEN";
			this.txtLydohuy.Location = new global::System.Drawing.Point(139, 171);
			this.txtLydohuy.MaxHeight = -1;
			this.txtLydohuy.MinTypedCharacters = 2;
			this.txtLydohuy.MyCode = "-1";
			this.txtLydohuy.MyID = "-1";
			this.txtLydohuy.Name = "txtLydohuy";
			this.txtLydohuy.RaiseEvent = false;
			this.txtLydohuy.RaiseEventEnter = false;
			this.txtLydohuy.RaiseEventEnterWhenEmpty = false;
			this.txtLydohuy.SelectedIndex = -1;
			this.txtLydohuy.Size = new global::System.Drawing.Size(641, 21);
			this.txtLydohuy.splitChar = '@';
			this.txtLydohuy.splitCharIDAndCode = '#';
			this.txtLydohuy.TabIndex = 4;
			this.txtLydohuy.TakeCode = false;
			this.txtLydohuy.txtMyCode = null;
			this.txtLydohuy.txtMyCode_Edit = null;
			this.txtLydohuy.txtMyID = null;
			this.txtLydohuy.txtMyID_Edit = null;
			this.txtLydohuy.txtMyName = null;
			this.txtLydohuy.txtMyName_Edit = null;
			this.txtLydohuy.txtNext = null;
			base.AutoScaleDimensions = new global::System.Drawing.SizeF(6f, 13f);
			base.AutoScaleMode = global::System.Windows.Forms.AutoScaleMode.Font;
			base.ClientSize = new global::System.Drawing.Size(1008, 730);
			base.Controls.Add(this.uiGroupBox2);
			base.Controls.Add(this.pnlInfor);
			base.KeyPreview = true;
			base.MaximizeBox = false;
			base.MinimizeBox = false;
			base.Name = "frm_Tralaitien";
			base.ShowIcon = false;
			base.StartPosition = global::System.Windows.Forms.FormStartPosition.CenterScreen;
			this.Text = "Hủy phiếu trả lại tiền (phiếu chi)";
			base.Load += new global::System.EventHandler(this.frm_Tralaitien_Load);
			this.pnlInfor.ResumeLayout(false);
			this.pnlInfor.PerformLayout();
			this.pnlActions.ResumeLayout(false);
			this.pnlInhoadon.ResumeLayout(false);
			this.flowLayoutPanel1.ResumeLayout(false);
			this.pnlHuyThanhtoan.ResumeLayout(false);
			((global::System.ComponentModel.ISupportInitialize)this.uiGroupBox2).EndInit();
			this.uiGroupBox2.ResumeLayout(false);
			((global::System.ComponentModel.ISupportInitialize)this.grdPaymentDetail).EndInit();
			base.ResumeLayout(false);
		}

		// Token: 0x04003162 RID: 12642
		private global::System.ComponentModel.IContainer components = null;

		// Token: 0x04003163 RID: 12643
		private global::Janus.Windows.EditControls.UIButton cmdPrint;

		// Token: 0x04003164 RID: 12644
		private global::Janus.Windows.EditControls.UIButton cmdExit;

		// Token: 0x04003165 RID: 12645
		private global::System.Windows.Forms.CheckBox chkNoview;

		// Token: 0x04003166 RID: 12646
		private global::System.Windows.Forms.ToolTip toolTip1;

		// Token: 0x04003167 RID: 12647
		private global::System.Windows.Forms.Panel pnlInfor;

		// Token: 0x04003168 RID: 12648
		private global::System.Windows.Forms.Panel pnlActions;

		// Token: 0x04003169 RID: 12649
		private global::System.Windows.Forms.Panel pnlInhoadon;

		// Token: 0x0400316A RID: 12650
		private global::System.Windows.Forms.Panel pnlHuyThanhtoan;

		// Token: 0x0400316B RID: 12651
		private global::Janus.Windows.EditControls.UIGroupBox uiGroupBox2;

		// Token: 0x0400316C RID: 12652
		private global::System.Windows.Forms.FlowLayoutPanel flowLayoutPanel1;

		// Token: 0x0400316D RID: 12653
		private global::Janus.Windows.EditControls.UIButton cmdInhoadon;

		// Token: 0x0400316E RID: 12654
		private global::Janus.Windows.EditControls.UIButton cmdInBienlai;

		// Token: 0x0400316F RID: 12655
		private global::Janus.Windows.EditControls.UIButton cmdClose1;

		// Token: 0x04003170 RID: 12656
		private global::Janus.Windows.GridEX.GridEX grdPaymentDetail;

		// Token: 0x04003171 RID: 12657
		private global::System.Windows.Forms.Label label13;

		// Token: 0x04003172 RID: 12658
		private global::System.Windows.Forms.Label label10;

		// Token: 0x04003173 RID: 12659
		internal global::Janus.Windows.GridEX.EditControls.EditBox txtMathanhtoan;

		// Token: 0x04003174 RID: 12660
		private global::System.Windows.Forms.Label label4;

		// Token: 0x04003175 RID: 12661
		private global::Janus.Windows.GridEX.EditControls.EditBox txtDichvutralai;

		// Token: 0x04003176 RID: 12662
		private global::System.Windows.Forms.Label label9;

		// Token: 0x04003177 RID: 12663
		private global::Janus.Windows.GridEX.EditControls.EditBox txtNguoinop;

		// Token: 0x04003178 RID: 12664
		private global::System.Windows.Forms.Label label8;

		// Token: 0x04003179 RID: 12665
		private global::Janus.Windows.GridEX.EditControls.EditBox txtCo;

		// Token: 0x0400317A RID: 12666
		private global::System.Windows.Forms.Label label7;

		// Token: 0x0400317B RID: 12667
		private global::Janus.Windows.GridEX.EditControls.EditBox txtNo;

		// Token: 0x0400317C RID: 12668
		private global::System.Windows.Forms.Label label6;

		// Token: 0x0400317D RID: 12669
		private global::Janus.Windows.GridEX.EditControls.EditBox txtSoCTgoc;

		// Token: 0x0400317E RID: 12670
		private global::System.Windows.Forms.Label label5;

		// Token: 0x0400317F RID: 12671
		internal global::Janus.Windows.GridEX.EditControls.EditBox txtSotien;

		// Token: 0x04003180 RID: 12672
		private global::Janus.Windows.CalendarCombo.CalendarCombo dtpngaythanhtoan;

		// Token: 0x04003181 RID: 12673
		private global::System.Windows.Forms.Label label2;

		// Token: 0x04003182 RID: 12674
		private global::System.Windows.Forms.Label label1;

		// Token: 0x04003183 RID: 12675
		internal global::Janus.Windows.GridEX.EditControls.EditBox txtIDthanhtoan;

		// Token: 0x04003184 RID: 12676
		private global::System.Windows.Forms.Label label3;

		// Token: 0x04003185 RID: 12677
		private global::Janus.Windows.GridEX.EditControls.EditBox txtMaphieu;

		// Token: 0x04003186 RID: 12678
		private global::System.Windows.Forms.Label label11;

		// Token: 0x04003187 RID: 12679
		internal global::Janus.Windows.GridEX.EditControls.EditBox txtIDPhieuthu;

		// Token: 0x04003188 RID: 12680
		private global::VNS.HIS.UCs.AutoCompleteTextbox_Danhmucchung txtLydohuy;
	}
}
