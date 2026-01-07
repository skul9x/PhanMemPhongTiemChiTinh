namespace VNS.HIS.UI.Forms.NGOAITRU
{
	// Token: 0x02000125 RID: 293
	public partial class frm_ChietkhauTrenHoadon : global::System.Windows.Forms.Form
	{
		// Token: 0x06001F44 RID: 8004 RVA: 0x003D25B0 File Offset: 0x003D07B0
		protected override void Dispose(bool disposing)
		{
			if (disposing && this.components != null)
			{
				this.components.Dispose();
			}
			base.Dispose(disposing);
		}

		// Token: 0x06001F45 RID: 8005 RVA: 0x003D25E8 File Offset: 0x003D07E8
		private void InitializeComponent()
		{
			this.components = new global::System.ComponentModel.Container();
			global::System.ComponentModel.ComponentResourceManager componentResourceManager = new global::System.ComponentModel.ComponentResourceManager(typeof(global::VNS.HIS.UI.Forms.NGOAITRU.frm_ChietkhauTrenHoadon));
			this.panel1 = new global::System.Windows.Forms.Panel();
			this.label2 = new global::System.Windows.Forms.Label();
			this.label1 = new global::System.Windows.Forms.Label();
			this.panel2 = new global::System.Windows.Forms.Panel();
			this.cmdSave = new global::Janus.Windows.EditControls.UIButton();
			this.cmdClose = new global::Janus.Windows.EditControls.UIButton();
			this.vbLine1 = new global::VNS.UCs.VBLine();
			this.diachi = new global::System.Windows.Forms.Label();
			this.toolTip1 = new global::System.Windows.Forms.ToolTip(this.components);
			this.chkBoChitiet = new global::System.Windows.Forms.CheckBox();
			this.errorProvider1 = new global::System.Windows.Forms.ErrorProvider(this.components);
			this.label3 = new global::System.Windows.Forms.Label();
			this.label4 = new global::System.Windows.Forms.Label();
			this.label5 = new global::System.Windows.Forms.Label();
			this.txtCKChitiet = new global::Janus.Windows.GridEX.EditControls.EditBox();
			this.txtTongtienchietkhau = new global::Janus.Windows.GridEX.EditControls.EditBox();
			this.txtLydochietkhau = new global::VNS.HIS.UCs.AutoCompleteTextbox_Danhmucchung();
			this.lblMsg = new global::System.Windows.Forms.Label();
			this.label6 = new global::System.Windows.Forms.Label();
			this.label7 = new global::System.Windows.Forms.Label();
			this.txtTongtienBN = new global::Janus.Windows.GridEX.EditControls.EditBox();
			this.label8 = new global::System.Windows.Forms.Label();
			this.txtTiensauCK = new global::Janus.Windows.GridEX.EditControls.EditBox();
			this.label9 = new global::System.Windows.Forms.Label();
			this.txtPtramCK = new global::System.Windows.Forms.NumericUpDown();
			this.txtTienChietkhau = new global::System.Windows.Forms.NumericUpDown();
			this.txtTongtienCuoicung = new global::Janus.Windows.GridEX.EditControls.EditBox();
			this.label10 = new global::System.Windows.Forms.Label();
			this.panel1.SuspendLayout();
			((global::System.ComponentModel.ISupportInitialize)this.errorProvider1).BeginInit();
			((global::System.ComponentModel.ISupportInitialize)this.txtPtramCK).BeginInit();
			((global::System.ComponentModel.ISupportInitialize)this.txtTienChietkhau).BeginInit();
			base.SuspendLayout();
			this.panel1.Controls.Add(this.label2);
			this.panel1.Controls.Add(this.label1);
			this.panel1.Controls.Add(this.panel2);
			this.panel1.Dock = global::System.Windows.Forms.DockStyle.Top;
			this.panel1.Location = new global::System.Drawing.Point(0, 0);
			this.panel1.Name = "panel1";
			this.panel1.Size = new global::System.Drawing.Size(631, 63);
			this.panel1.TabIndex = 2;
			this.label2.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.label2.Location = new global::System.Drawing.Point(108, 33);
			this.label2.Name = "label2";
			this.label2.Size = new global::System.Drawing.Size(447, 21);
			this.label2.TabIndex = 542;
			this.label2.Text = "Nhập tiền(hoặc % chiết khấu) và lý do chiết khấu trước khi nhấn nút Chấp nhận";
			this.label2.TextAlign = global::System.Drawing.ContentAlignment.MiddleLeft;
			this.label1.Font = new global::System.Drawing.Font("Arial", 9.75f, global::System.Drawing.FontStyle.Bold, global::System.Drawing.GraphicsUnit.Point, 0);
			this.label1.Location = new global::System.Drawing.Point(77, 9);
			this.label1.Name = "label1";
			this.label1.Size = new global::System.Drawing.Size(464, 21);
			this.label1.TabIndex = 541;
			this.label1.Text = "Chiết khấu tiền trên toàn hóa đơn";
			this.label1.TextAlign = global::System.Drawing.ContentAlignment.MiddleLeft;
			this.panel2.BackgroundImage = (global::System.Drawing.Image)componentResourceManager.GetObject("panel2.BackgroundImage");
			this.panel2.BackgroundImageLayout = global::System.Windows.Forms.ImageLayout.Center;
			this.panel2.Dock = global::System.Windows.Forms.DockStyle.Left;
			this.panel2.Location = new global::System.Drawing.Point(0, 0);
			this.panel2.Name = "panel2";
			this.panel2.Size = new global::System.Drawing.Size(71, 63);
			this.panel2.TabIndex = 0;
			this.cmdSave.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.cmdSave.Image = (global::System.Drawing.Image)componentResourceManager.GetObject("cmdSave.Image");
			this.cmdSave.ImageSize = new global::System.Drawing.Size(20, 20);
			this.cmdSave.Location = new global::System.Drawing.Point(188, 374);
			this.cmdSave.Name = "cmdSave";
			this.cmdSave.Size = new global::System.Drawing.Size(114, 35);
			this.cmdSave.TabIndex = 6;
			this.cmdSave.Text = "Chấp nhận";
			this.cmdSave.ToolTipText = "Phím tắt Ctrl+S";
			this.cmdClose.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.cmdClose.Image = (global::System.Drawing.Image)componentResourceManager.GetObject("cmdClose.Image");
			this.cmdClose.ImageSize = new global::System.Drawing.Size(20, 20);
			this.cmdClose.Location = new global::System.Drawing.Point(319, 374);
			this.cmdClose.Name = "cmdClose";
			this.cmdClose.Size = new global::System.Drawing.Size(114, 35);
			this.cmdClose.TabIndex = 7;
			this.cmdClose.Text = "Hủy bỏ";
			this.cmdClose.ToolTipText = "Nhấn vào đây để thoát khỏi chức năng";
			this.vbLine1._FontColor = global::System.Drawing.Color.FromArgb(64, 64, 64);
			this.vbLine1.BackColor = global::System.Drawing.Color.Transparent;
			this.vbLine1.Font = new global::System.Drawing.Font("Microsoft Sans Serif", 9.75f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.vbLine1.FontText = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.vbLine1.ForeColor = global::System.Drawing.Color.FromArgb(64, 64, 64);
			this.vbLine1.Location = new global::System.Drawing.Point(0, 350);
			this.vbLine1.Margin = new global::System.Windows.Forms.Padding(4);
			this.vbLine1.Name = "vbLine1";
			this.vbLine1.Size = new global::System.Drawing.Size(618, 22);
			this.vbLine1.TabIndex = 9;
			this.vbLine1.TabStop = false;
			this.vbLine1.YourText = "Hành động";
			this.diachi.BackColor = global::System.Drawing.Color.Transparent;
			this.diachi.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.diachi.Location = new global::System.Drawing.Point(0, 107);
			this.diachi.Name = "diachi";
			this.diachi.Size = new global::System.Drawing.Size(192, 21);
			this.diachi.TabIndex = 537;
			this.diachi.Text = "Tổng tiền chiết khấu chi tiết (1):";
			this.diachi.TextAlign = global::System.Drawing.ContentAlignment.MiddleRight;
			this.toolTip1.IsBalloon = true;
			this.toolTip1.ToolTipTitle = "Trợ giúp";
			this.chkBoChitiet.AutoSize = true;
			this.chkBoChitiet.Font = new global::System.Drawing.Font("Arial", 11.25f, global::System.Drawing.FontStyle.Bold);
			this.chkBoChitiet.Location = new global::System.Drawing.Point(506, 109);
			this.chkBoChitiet.Name = "chkBoChitiet";
			this.chkBoChitiet.Size = new global::System.Drawing.Size(108, 22);
			this.chkBoChitiet.TabIndex = 0;
			this.chkBoChitiet.TabStop = false;
			this.chkBoChitiet.Text = "Bỏ chi tiết?";
			this.toolTip1.SetToolTip(this.chkBoChitiet, "Click vào đây để không chiết khấu theo chi tiết nữa. Sau khi bạn nhấn đồng ý, toàn bộ chiết khấu chi tiết sẽ được hệ thống bỏ đi");
			this.chkBoChitiet.UseVisualStyleBackColor = true;
			this.errorProvider1.ContainerControl = this;
			this.label3.BackColor = global::System.Drawing.Color.Transparent;
			this.label3.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.label3.ForeColor = global::System.Drawing.Color.Red;
			this.label3.Location = new global::System.Drawing.Point(0, 168);
			this.label3.Name = "label3";
			this.label3.Size = new global::System.Drawing.Size(192, 21);
			this.label3.TabIndex = 538;
			this.label3.Text = "% chiết khấu:";
			this.label3.TextAlign = global::System.Drawing.ContentAlignment.MiddleRight;
			this.label4.BackColor = global::System.Drawing.Color.Transparent;
			this.label4.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Bold, global::System.Drawing.GraphicsUnit.Point, 0);
			this.label4.ForeColor = global::System.Drawing.Color.Navy;
			this.label4.Location = new global::System.Drawing.Point(0, 225);
			this.label4.Name = "label4";
			this.label4.Size = new global::System.Drawing.Size(192, 21);
			this.label4.TabIndex = 539;
			this.label4.Text = "Tổng tiền chiết khấu (3=1+2):";
			this.label4.TextAlign = global::System.Drawing.ContentAlignment.MiddleRight;
			this.label5.BackColor = global::System.Drawing.Color.Transparent;
			this.label5.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.label5.ForeColor = global::System.Drawing.Color.Red;
			this.label5.Location = new global::System.Drawing.Point(0, 290);
			this.label5.Name = "label5";
			this.label5.Size = new global::System.Drawing.Size(192, 21);
			this.label5.TabIndex = 540;
			this.label5.Text = "Lý do chiết khấu:";
			this.label5.TextAlign = global::System.Drawing.ContentAlignment.MiddleRight;
			this.txtCKChitiet.Anchor = (global::System.Windows.Forms.AnchorStyles.Top | global::System.Windows.Forms.AnchorStyles.Left | global::System.Windows.Forms.AnchorStyles.Right);
			this.txtCKChitiet.BackColor = global::System.Drawing.Color.White;
			this.txtCKChitiet.Enabled = false;
			this.txtCKChitiet.Font = new global::System.Drawing.Font("Arial", 11.25f, global::System.Drawing.FontStyle.Bold, global::System.Drawing.GraphicsUnit.Point, 0);
			this.txtCKChitiet.ForeColor = global::System.Drawing.Color.Red;
			this.txtCKChitiet.Location = new global::System.Drawing.Point(198, 104);
			this.txtCKChitiet.Name = "txtCKChitiet";
			this.txtCKChitiet.ReadOnly = true;
			this.txtCKChitiet.Size = new global::System.Drawing.Size(302, 25);
			this.txtCKChitiet.TabIndex = 1;
			this.txtCKChitiet.TabStop = false;
			this.txtCKChitiet.Tag = "NO";
			this.txtCKChitiet.TextAlignment = global::Janus.Windows.GridEX.TextAlignment.Far;
			this.txtCKChitiet.VisualStyle = global::Janus.Windows.GridEX.VisualStyle.Office2003;
			this.txtTongtienchietkhau.Anchor = (global::System.Windows.Forms.AnchorStyles.Top | global::System.Windows.Forms.AnchorStyles.Left | global::System.Windows.Forms.AnchorStyles.Right);
			this.txtTongtienchietkhau.BackColor = global::System.Drawing.Color.White;
			this.txtTongtienchietkhau.Enabled = false;
			this.txtTongtienchietkhau.Font = new global::System.Drawing.Font("Arial", 11.25f, global::System.Drawing.FontStyle.Bold, global::System.Drawing.GraphicsUnit.Point, 0);
			this.txtTongtienchietkhau.ForeColor = global::System.Drawing.Color.Red;
			this.txtTongtienchietkhau.Location = new global::System.Drawing.Point(198, 224);
			this.txtTongtienchietkhau.Name = "txtTongtienchietkhau";
			this.txtTongtienchietkhau.ReadOnly = true;
			this.txtTongtienchietkhau.Size = new global::System.Drawing.Size(302, 25);
			this.txtTongtienchietkhau.TabIndex = 2;
			this.txtTongtienchietkhau.TabStop = false;
			this.txtTongtienchietkhau.Tag = "NO";
			this.txtTongtienchietkhau.TextAlignment = global::Janus.Windows.GridEX.TextAlignment.Far;
			this.txtTongtienchietkhau.VisualStyle = global::Janus.Windows.GridEX.VisualStyle.Office2003;
			this.txtLydochietkhau._backcolor = global::System.Drawing.Color.FromArgb(192, 255, 255);
			this.txtLydochietkhau._Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Bold, global::System.Drawing.GraphicsUnit.Point, 0);
			this.txtLydochietkhau.AutoCompleteList = (global::System.Collections.Generic.List<string>)componentResourceManager.GetObject("txtLydochietkhau.AutoCompleteList");
			this.txtLydochietkhau.BorderStyle = global::System.Windows.Forms.BorderStyle.FixedSingle;
			this.txtLydochietkhau.CaseSensitive = false;
			this.txtLydochietkhau.CompareNoID = true;
			this.txtLydochietkhau.DefaultCode = "-1";
			this.txtLydochietkhau.DefaultID = "-1";
			this.txtLydochietkhau.Drug_ID = null;
			this.txtLydochietkhau.ExtraWidth = 0;
			this.txtLydochietkhau.FillValueAfterSelect = false;
			this.txtLydochietkhau.Font = new global::System.Drawing.Font("Arial", 11.25f);
			this.txtLydochietkhau.LOAI_DANHMUC = "LYDOCHIETKHAU";
			this.txtLydochietkhau.Location = new global::System.Drawing.Point(198, 286);
			this.txtLydochietkhau.MaxHeight = -1;
			this.txtLydochietkhau.MinTypedCharacters = 2;
			this.txtLydochietkhau.MyCode = "-1";
			this.txtLydochietkhau.MyID = "-1";
			this.txtLydochietkhau.Name = "txtLydochietkhau";
			this.txtLydochietkhau.RaiseEvent = false;
			this.txtLydochietkhau.RaiseEventEnter = false;
			this.txtLydochietkhau.RaiseEventEnterWhenEmpty = false;
			this.txtLydochietkhau.SelectedIndex = -1;
			this.txtLydochietkhau.Size = new global::System.Drawing.Size(302, 25);
			this.txtLydochietkhau.splitChar = '@';
			this.txtLydochietkhau.splitCharIDAndCode = '#';
			this.txtLydochietkhau.TabIndex = 4;
			this.txtLydochietkhau.TakeCode = false;
			this.txtLydochietkhau.txtMyCode = null;
			this.txtLydochietkhau.txtMyCode_Edit = null;
			this.txtLydochietkhau.txtMyID = null;
			this.txtLydochietkhau.txtMyID_Edit = null;
			this.txtLydochietkhau.txtMyName = null;
			this.txtLydochietkhau.txtMyName_Edit = null;
			this.txtLydochietkhau.txtNext = null;
			this.lblMsg.BackColor = global::System.Drawing.Color.Transparent;
			this.lblMsg.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.lblMsg.Location = new global::System.Drawing.Point(19, 319);
			this.lblMsg.Name = "lblMsg";
			this.lblMsg.Size = new global::System.Drawing.Size(600, 27);
			this.lblMsg.TabIndex = 545;
			this.lblMsg.TextAlign = global::System.Drawing.ContentAlignment.MiddleRight;
			this.label6.BackColor = global::System.Drawing.Color.Transparent;
			this.label6.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.label6.ForeColor = global::System.Drawing.Color.Red;
			this.label6.Location = new global::System.Drawing.Point(0, 197);
			this.label6.Name = "label6";
			this.label6.Size = new global::System.Drawing.Size(192, 21);
			this.label6.TabIndex = 547;
			this.label6.Text = "Tổng tiền chiết khấu hóa đơn(2):";
			this.label6.TextAlign = global::System.Drawing.ContentAlignment.MiddleRight;
			this.label7.BackColor = global::System.Drawing.Color.Transparent;
			this.label7.Font = new global::System.Drawing.Font("Arial", 11.25f, global::System.Drawing.FontStyle.Bold);
			this.label7.Location = new global::System.Drawing.Point(320, 165);
			this.label7.Name = "label7";
			this.label7.Size = new global::System.Drawing.Size(28, 21);
			this.label7.TabIndex = 549;
			this.label7.Text = "%";
			this.label7.TextAlign = global::System.Drawing.ContentAlignment.MiddleCenter;
			this.txtTongtienBN.Anchor = (global::System.Windows.Forms.AnchorStyles.Top | global::System.Windows.Forms.AnchorStyles.Left | global::System.Windows.Forms.AnchorStyles.Right);
			this.txtTongtienBN.BackColor = global::System.Drawing.Color.White;
			this.txtTongtienBN.Enabled = false;
			this.txtTongtienBN.Font = new global::System.Drawing.Font("Arial", 11.25f, global::System.Drawing.FontStyle.Bold, global::System.Drawing.GraphicsUnit.Point, 0);
			this.txtTongtienBN.ForeColor = global::System.Drawing.Color.Red;
			this.txtTongtienBN.Location = new global::System.Drawing.Point(198, 73);
			this.txtTongtienBN.Name = "txtTongtienBN";
			this.txtTongtienBN.ReadOnly = true;
			this.txtTongtienBN.Size = new global::System.Drawing.Size(302, 25);
			this.txtTongtienBN.TabIndex = 0;
			this.txtTongtienBN.TabStop = false;
			this.txtTongtienBN.Tag = "NO";
			this.txtTongtienBN.TextAlignment = global::Janus.Windows.GridEX.TextAlignment.Far;
			this.txtTongtienBN.VisualStyle = global::Janus.Windows.GridEX.VisualStyle.Office2003;
			this.label8.BackColor = global::System.Drawing.Color.Transparent;
			this.label8.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.label8.Location = new global::System.Drawing.Point(0, 76);
			this.label8.Name = "label8";
			this.label8.Size = new global::System.Drawing.Size(192, 21);
			this.label8.TabIndex = 550;
			this.label8.Text = "Tổng tiền bệnh nhân:";
			this.label8.TextAlign = global::System.Drawing.ContentAlignment.MiddleRight;
			this.txtTiensauCK.Anchor = (global::System.Windows.Forms.AnchorStyles.Top | global::System.Windows.Forms.AnchorStyles.Left | global::System.Windows.Forms.AnchorStyles.Right);
			this.txtTiensauCK.BackColor = global::System.Drawing.Color.White;
			this.txtTiensauCK.Enabled = false;
			this.txtTiensauCK.Font = new global::System.Drawing.Font("Arial", 11.25f, global::System.Drawing.FontStyle.Bold, global::System.Drawing.GraphicsUnit.Point, 0);
			this.txtTiensauCK.ForeColor = global::System.Drawing.Color.Red;
			this.txtTiensauCK.Location = new global::System.Drawing.Point(198, 133);
			this.txtTiensauCK.Name = "txtTiensauCK";
			this.txtTiensauCK.ReadOnly = true;
			this.txtTiensauCK.Size = new global::System.Drawing.Size(302, 25);
			this.txtTiensauCK.TabIndex = 2;
			this.txtTiensauCK.TabStop = false;
			this.txtTiensauCK.Tag = "NO";
			this.txtTiensauCK.TextAlignment = global::Janus.Windows.GridEX.TextAlignment.Far;
			this.txtTiensauCK.VisualStyle = global::Janus.Windows.GridEX.VisualStyle.Office2003;
			this.label9.BackColor = global::System.Drawing.Color.Transparent;
			this.label9.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.label9.Location = new global::System.Drawing.Point(0, 136);
			this.label9.Name = "label9";
			this.label9.Size = new global::System.Drawing.Size(192, 21);
			this.label9.TabIndex = 553;
			this.label9.Text = "Tổng tiền sau chiết khấu chi tiết:";
			this.label9.TextAlign = global::System.Drawing.ContentAlignment.MiddleRight;
			this.txtPtramCK.Font = new global::System.Drawing.Font("Arial", 11.25f, global::System.Drawing.FontStyle.Bold);
			this.txtPtramCK.Location = new global::System.Drawing.Point(198, 163);
			this.txtPtramCK.Name = "txtPtramCK";
			this.txtPtramCK.Size = new global::System.Drawing.Size(120, 25);
			this.txtPtramCK.TabIndex = 0;
			this.txtTienChietkhau.Font = new global::System.Drawing.Font("Arial", 11.25f, global::System.Drawing.FontStyle.Bold);
			this.txtTienChietkhau.Location = new global::System.Drawing.Point(198, 194);
			global::System.Windows.Forms.NumericUpDown numericUpDown = this.txtTienChietkhau;
			int[] array = new int[4];
			array[0] = 1215752192;
			array[1] = 23;
			numericUpDown.Maximum = new decimal(array);
			this.txtTienChietkhau.Name = "txtTienChietkhau";
			this.txtTienChietkhau.Size = new global::System.Drawing.Size(120, 25);
			this.txtTienChietkhau.TabIndex = 1;
			this.txtTienChietkhau.ThousandsSeparator = true;
			this.txtTongtienCuoicung.Anchor = (global::System.Windows.Forms.AnchorStyles.Top | global::System.Windows.Forms.AnchorStyles.Left | global::System.Windows.Forms.AnchorStyles.Right);
			this.txtTongtienCuoicung.BackColor = global::System.Drawing.Color.White;
			this.txtTongtienCuoicung.Enabled = false;
			this.txtTongtienCuoicung.Font = new global::System.Drawing.Font("Arial", 11.25f, global::System.Drawing.FontStyle.Bold, global::System.Drawing.GraphicsUnit.Point, 0);
			this.txtTongtienCuoicung.ForeColor = global::System.Drawing.Color.Red;
			this.txtTongtienCuoicung.Location = new global::System.Drawing.Point(198, 255);
			this.txtTongtienCuoicung.Name = "txtTongtienCuoicung";
			this.txtTongtienCuoicung.ReadOnly = true;
			this.txtTongtienCuoicung.Size = new global::System.Drawing.Size(302, 25);
			this.txtTongtienCuoicung.TabIndex = 3;
			this.txtTongtienCuoicung.TabStop = false;
			this.txtTongtienCuoicung.Tag = "NO";
			this.txtTongtienCuoicung.TextAlignment = global::Janus.Windows.GridEX.TextAlignment.Far;
			this.txtTongtienCuoicung.VisualStyle = global::Janus.Windows.GridEX.VisualStyle.Office2003;
			this.label10.BackColor = global::System.Drawing.Color.Transparent;
			this.label10.Font = new global::System.Drawing.Font("Arial", 9.75f, global::System.Drawing.FontStyle.Bold, global::System.Drawing.GraphicsUnit.Point, 0);
			this.label10.ForeColor = global::System.Drawing.Color.Navy;
			this.label10.Location = new global::System.Drawing.Point(0, 258);
			this.label10.Name = "label10";
			this.label10.Size = new global::System.Drawing.Size(192, 21);
			this.label10.TabIndex = 558;
			this.label10.Text = "Bệnh nhân phải trả:";
			this.label10.TextAlign = global::System.Drawing.ContentAlignment.MiddleRight;
			base.AutoScaleMode = global::System.Windows.Forms.AutoScaleMode.Inherit;
			base.ClientSize = new global::System.Drawing.Size(631, 420);
			base.Controls.Add(this.txtTongtienCuoicung);
			base.Controls.Add(this.label10);
			base.Controls.Add(this.txtTienChietkhau);
			base.Controls.Add(this.txtPtramCK);
			base.Controls.Add(this.txtTiensauCK);
			base.Controls.Add(this.label9);
			base.Controls.Add(this.chkBoChitiet);
			base.Controls.Add(this.txtTongtienBN);
			base.Controls.Add(this.label8);
			base.Controls.Add(this.label7);
			base.Controls.Add(this.label6);
			base.Controls.Add(this.lblMsg);
			base.Controls.Add(this.txtLydochietkhau);
			base.Controls.Add(this.txtTongtienchietkhau);
			base.Controls.Add(this.txtCKChitiet);
			base.Controls.Add(this.label5);
			base.Controls.Add(this.label4);
			base.Controls.Add(this.label3);
			base.Controls.Add(this.cmdClose);
			base.Controls.Add(this.cmdSave);
			base.Controls.Add(this.panel1);
			base.Controls.Add(this.vbLine1);
			base.Controls.Add(this.diachi);
			base.KeyPreview = true;
			base.Name = "frm_ChietkhauTrenHoadon";
			base.ShowIcon = false;
			base.StartPosition = global::System.Windows.Forms.FormStartPosition.CenterScreen;
			this.Text = "Chiết khấu hóa đơn thanh toán";
			this.panel1.ResumeLayout(false);
			((global::System.ComponentModel.ISupportInitialize)this.errorProvider1).EndInit();
			((global::System.ComponentModel.ISupportInitialize)this.txtPtramCK).EndInit();
			((global::System.ComponentModel.ISupportInitialize)this.txtTienChietkhau).EndInit();
			base.ResumeLayout(false);
			base.PerformLayout();
		}

		// Token: 0x040032D0 RID: 13008
		private global::System.ComponentModel.IContainer components = null;

		// Token: 0x040032D1 RID: 13009
		private global::System.Windows.Forms.Panel panel1;

		// Token: 0x040032D2 RID: 13010
		private global::System.Windows.Forms.Panel panel2;

		// Token: 0x040032D3 RID: 13011
		private global::Janus.Windows.EditControls.UIButton cmdSave;

		// Token: 0x040032D4 RID: 13012
		private global::Janus.Windows.EditControls.UIButton cmdClose;

		// Token: 0x040032D5 RID: 13013
		private global::VNS.UCs.VBLine vbLine1;

		// Token: 0x040032D6 RID: 13014
		private global::System.Windows.Forms.Label label2;

		// Token: 0x040032D7 RID: 13015
		private global::System.Windows.Forms.Label label1;

		// Token: 0x040032D8 RID: 13016
		private global::System.Windows.Forms.Label diachi;

		// Token: 0x040032D9 RID: 13017
		private global::System.Windows.Forms.ToolTip toolTip1;

		// Token: 0x040032DA RID: 13018
		private global::System.Windows.Forms.ErrorProvider errorProvider1;

		// Token: 0x040032DB RID: 13019
		private global::System.Windows.Forms.Label label5;

		// Token: 0x040032DC RID: 13020
		private global::System.Windows.Forms.Label label4;

		// Token: 0x040032DD RID: 13021
		private global::System.Windows.Forms.Label label3;

		// Token: 0x040032DE RID: 13022
		private global::Janus.Windows.GridEX.EditControls.EditBox txtTongtienchietkhau;

		// Token: 0x040032DF RID: 13023
		private global::Janus.Windows.GridEX.EditControls.EditBox txtCKChitiet;

		// Token: 0x040032E0 RID: 13024
		private global::VNS.HIS.UCs.AutoCompleteTextbox_Danhmucchung txtLydochietkhau;

		// Token: 0x040032E1 RID: 13025
		private global::System.Windows.Forms.Label label7;

		// Token: 0x040032E2 RID: 13026
		private global::System.Windows.Forms.Label label6;

		// Token: 0x040032E3 RID: 13027
		private global::System.Windows.Forms.Label lblMsg;

		// Token: 0x040032E4 RID: 13028
		private global::Janus.Windows.GridEX.EditControls.EditBox txtTongtienBN;

		// Token: 0x040032E5 RID: 13029
		private global::System.Windows.Forms.Label label8;

		// Token: 0x040032E6 RID: 13030
		private global::System.Windows.Forms.CheckBox chkBoChitiet;

		// Token: 0x040032E7 RID: 13031
		private global::Janus.Windows.GridEX.EditControls.EditBox txtTiensauCK;

		// Token: 0x040032E8 RID: 13032
		private global::System.Windows.Forms.Label label9;

		// Token: 0x040032E9 RID: 13033
		private global::System.Windows.Forms.NumericUpDown txtTienChietkhau;

		// Token: 0x040032EA RID: 13034
		private global::System.Windows.Forms.NumericUpDown txtPtramCK;

		// Token: 0x040032EB RID: 13035
		private global::Janus.Windows.GridEX.EditControls.EditBox txtTongtienCuoicung;

		// Token: 0x040032EC RID: 13036
		private global::System.Windows.Forms.Label label10;
	}
}
