namespace VNS.HIS.UI.Forms.NGOAITRU
{
	// Token: 0x020000EF RID: 239
	public partial class frm_ChuyenPhongkham : global::System.Windows.Forms.Form
	{
		// Token: 0x06001734 RID: 5940 RVA: 0x002D990C File Offset: 0x002D7B0C
		protected override void Dispose(bool disposing)
		{
			if (disposing && this.components != null)
			{
				this.components.Dispose();
			}
			base.Dispose(disposing);
		}

		// Token: 0x06001735 RID: 5941 RVA: 0x002D9944 File Offset: 0x002D7B44
		private void InitializeComponent()
		{
			this.components = new global::System.ComponentModel.Container();
			global::System.ComponentModel.ComponentResourceManager componentResourceManager = new global::System.ComponentModel.ComponentResourceManager(typeof(global::VNS.HIS.UI.Forms.NGOAITRU.frm_ChuyenPhongkham));
			global::Janus.Windows.GridEX.GridEXLayout gridEXLayout = new global::Janus.Windows.GridEX.GridEXLayout();
			this.cboChonphongkham = new global::Janus.Windows.EditControls.UIButton();
			this.cboChonkieukham = new global::Janus.Windows.EditControls.UIButton();
			this.label21 = new global::System.Windows.Forms.Label();
			this.label27 = new global::System.Windows.Forms.Label();
			this.txtKieuKham = new global::VNS.HIS.UCs.AutoCompleteTextbox();
			this.txtPhongkham = new global::VNS.HIS.UCs.AutoCompleteTextbox();
			this.cmdChuyen = new global::Janus.Windows.EditControls.UIButton();
			this.vbLine8 = new global::VNS.UCs.VBLine();
			this.panel1 = new global::System.Windows.Forms.Panel();
			this.label2 = new global::System.Windows.Forms.Label();
			this.label1 = new global::System.Windows.Forms.Label();
			this.panel2 = new global::System.Windows.Forms.Panel();
			this.vbLine1 = new global::VNS.UCs.VBLine();
			this.cmdClose = new global::Janus.Windows.EditControls.UIButton();
			this.lblMsg = new global::System.Windows.Forms.Label();
			this.label3 = new global::System.Windows.Forms.Label();
			this.txtPhonghientai = new global::System.Windows.Forms.TextBox();
			this.label4 = new global::System.Windows.Forms.Label();
			this.txtLydo = new global::VNS.HIS.UCs.AutoCompleteTextbox_Danhmucchung();
			this.raddoikham = new global::System.Windows.Forms.RadioButton();
			this.radkhambenhpham = new global::System.Windows.Forms.RadioButton();
			this.cmdInPhieukhamchuyenkhoa = new global::Janus.Windows.EditControls.UIButton();
			this.radChuyenkham = new global::System.Windows.Forms.RadioButton();
			this.cboKieuKham = new global::Janus.Windows.GridEX.EditControls.MultiColumnCombo();
			this.txtIDPkham = new global::Janus.Windows.GridEX.EditControls.EditBox();
			this.txtLoaikham = new global::VNS.HIS.UCs.AutoCompleteTextbox_Danhmucchung();
			this.label19 = new global::System.Windows.Forms.Label();
			this.panel1.SuspendLayout();
			((global::System.ComponentModel.ISupportInitialize)this.cboKieuKham).BeginInit();
			base.SuspendLayout();
			this.cboChonphongkham.Font = new global::System.Drawing.Font("Arial", 9f);
			this.cboChonphongkham.Image = (global::System.Drawing.Image)componentResourceManager.GetObject("cboChonphongkham.Image");
			this.cboChonphongkham.Location = new global::System.Drawing.Point(510, 209);
			this.cboChonphongkham.Name = "cboChonphongkham";
			this.cboChonphongkham.Size = new global::System.Drawing.Size(29, 21);
			this.cboChonphongkham.TabIndex = 552;
			this.cboChonphongkham.TabStop = false;
			this.cboChonphongkham.Visible = false;
			this.cboChonphongkham.VisualStyle = global::Janus.Windows.UI.VisualStyle.Office2007;
			this.cboChonkieukham.Font = new global::System.Drawing.Font("Arial", 9f);
			this.cboChonkieukham.Image = (global::System.Drawing.Image)componentResourceManager.GetObject("cboChonkieukham.Image");
			this.cboChonkieukham.Location = new global::System.Drawing.Point(510, 162);
			this.cboChonkieukham.Name = "cboChonkieukham";
			this.cboChonkieukham.Size = new global::System.Drawing.Size(29, 21);
			this.cboChonkieukham.TabIndex = 551;
			this.cboChonkieukham.TabStop = false;
			this.cboChonkieukham.Visible = false;
			this.cboChonkieukham.VisualStyle = global::Janus.Windows.UI.VisualStyle.Office2007;
			this.label21.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.label21.ForeColor = global::System.Drawing.Color.Red;
			this.label21.Location = new global::System.Drawing.Point(9, 209);
			this.label21.Name = "label21";
			this.label21.Size = new global::System.Drawing.Size(101, 21);
			this.label21.TabIndex = 550;
			this.label21.Text = "Đổi (chuyển) tới:";
			this.label21.TextAlign = global::System.Drawing.ContentAlignment.MiddleRight;
			this.label27.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.label27.ForeColor = global::System.Drawing.Color.Navy;
			this.label27.Location = new global::System.Drawing.Point(19, 162);
			this.label27.Name = "label27";
			this.label27.Size = new global::System.Drawing.Size(91, 21);
			this.label27.TabIndex = 549;
			this.label27.Text = "Dịch vụ khám:";
			this.label27.TextAlign = global::System.Drawing.ContentAlignment.MiddleRight;
			this.txtKieuKham._backcolor = global::System.Drawing.Color.FromArgb(192, 255, 255);
			this.txtKieuKham._Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.txtKieuKham._TextAlign = global::System.Windows.Forms.HorizontalAlignment.Left;
			this.txtKieuKham.AutoCompleteList = (global::System.Collections.Generic.List<string>)componentResourceManager.GetObject("txtKieuKham.AutoCompleteList");
			this.txtKieuKham.BorderStyle = global::System.Windows.Forms.BorderStyle.FixedSingle;
			this.txtKieuKham.CaseSensitive = false;
			this.txtKieuKham.CompareNoID = true;
			this.txtKieuKham.DefaultCode = "-1";
			this.txtKieuKham.DefaultID = "-1";
			this.txtKieuKham.Drug_ID = null;
			this.txtKieuKham.ExtraWidth = 0;
			this.txtKieuKham.FillValueAfterSelect = false;
			this.txtKieuKham.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.txtKieuKham.Location = new global::System.Drawing.Point(115, 162);
			this.txtKieuKham.MaxHeight = 289;
			this.txtKieuKham.MaxLength = 100;
			this.txtKieuKham.MinTypedCharacters = 2;
			this.txtKieuKham.MyCode = "-1";
			this.txtKieuKham.MyID = "-1";
			this.txtKieuKham.MyText = "";
			this.txtKieuKham.Name = "txtKieuKham";
			this.txtKieuKham.RaiseEvent = true;
			this.txtKieuKham.RaiseEventEnter = false;
			this.txtKieuKham.RaiseEventEnterWhenEmpty = true;
			this.txtKieuKham.SelectedIndex = -1;
			this.txtKieuKham.Size = new global::System.Drawing.Size(389, 21);
			this.txtKieuKham.splitChar = '@';
			this.txtKieuKham.splitCharIDAndCode = '#';
			this.txtKieuKham.TabIndex = 0;
			this.txtKieuKham.TabStop = false;
			this.txtKieuKham.TakeCode = false;
			this.txtKieuKham.txtMyCode = null;
			this.txtKieuKham.txtMyCode_Edit = null;
			this.txtKieuKham.txtMyID = null;
			this.txtKieuKham.txtMyID_Edit = null;
			this.txtKieuKham.txtMyName = null;
			this.txtKieuKham.txtMyName_Edit = null;
			this.txtKieuKham.txtNext = null;
			this.txtPhongkham._backcolor = global::System.Drawing.Color.FromArgb(192, 255, 255);
			this.txtPhongkham._Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.txtPhongkham._TextAlign = global::System.Windows.Forms.HorizontalAlignment.Left;
			this.txtPhongkham.AutoCompleteList = (global::System.Collections.Generic.List<string>)componentResourceManager.GetObject("txtPhongkham.AutoCompleteList");
			this.txtPhongkham.BorderStyle = global::System.Windows.Forms.BorderStyle.FixedSingle;
			this.txtPhongkham.CaseSensitive = false;
			this.txtPhongkham.CompareNoID = true;
			this.txtPhongkham.DefaultCode = "-1";
			this.txtPhongkham.DefaultID = "-1";
			this.txtPhongkham.Drug_ID = null;
			this.txtPhongkham.ExtraWidth = 0;
			this.txtPhongkham.FillValueAfterSelect = false;
			this.txtPhongkham.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.txtPhongkham.Location = new global::System.Drawing.Point(505, 186);
			this.txtPhongkham.MaxHeight = 289;
			this.txtPhongkham.MaxLength = 100;
			this.txtPhongkham.MinTypedCharacters = 2;
			this.txtPhongkham.MyCode = "-1";
			this.txtPhongkham.MyID = "-1";
			this.txtPhongkham.MyText = "";
			this.txtPhongkham.Name = "txtPhongkham";
			this.txtPhongkham.RaiseEvent = true;
			this.txtPhongkham.RaiseEventEnter = false;
			this.txtPhongkham.RaiseEventEnterWhenEmpty = true;
			this.txtPhongkham.SelectedIndex = -1;
			this.txtPhongkham.Size = new global::System.Drawing.Size(61, 21);
			this.txtPhongkham.splitChar = '@';
			this.txtPhongkham.splitCharIDAndCode = '#';
			this.txtPhongkham.TabIndex = 1;
			this.txtPhongkham.TakeCode = false;
			this.txtPhongkham.txtMyCode = null;
			this.txtPhongkham.txtMyCode_Edit = null;
			this.txtPhongkham.txtMyID = null;
			this.txtPhongkham.txtMyID_Edit = null;
			this.txtPhongkham.txtMyName = null;
			this.txtPhongkham.txtMyName_Edit = null;
			this.txtPhongkham.txtNext = null;
			this.txtPhongkham.Visible = false;
			this.txtPhongkham.Leave += new global::System.EventHandler(this.txtPhongkham_Leave);
			this.cmdChuyen.Font = new global::System.Drawing.Font("Microsoft Sans Serif", 9f, global::System.Drawing.FontStyle.Bold, global::System.Drawing.GraphicsUnit.Point, 0);
			this.cmdChuyen.Image = (global::System.Drawing.Image)componentResourceManager.GetObject("cmdChuyen.Image");
			this.cmdChuyen.ImageSize = new global::System.Drawing.Size(24, 24);
			this.cmdChuyen.Location = new global::System.Drawing.Point(240, 347);
			this.cmdChuyen.Name = "cmdChuyen";
			this.cmdChuyen.Size = new global::System.Drawing.Size(136, 35);
			this.cmdChuyen.TabIndex = 2;
			this.cmdChuyen.Text = "Chuyển (Ctrl+S)";
			this.cmdChuyen.VisualStyle = global::Janus.Windows.UI.VisualStyle.Office2003;
			this.cmdChuyen.Click += new global::System.EventHandler(this.cmdChuyen_Click);
			this.vbLine8._FontColor = global::System.Drawing.Color.FromArgb(64, 64, 64);
			this.vbLine8.Anchor = (global::System.Windows.Forms.AnchorStyles.Top | global::System.Windows.Forms.AnchorStyles.Left | global::System.Windows.Forms.AnchorStyles.Right);
			this.vbLine8.BackColor = global::System.Drawing.Color.Transparent;
			this.vbLine8.Font = new global::System.Drawing.Font("Microsoft Sans Serif", 9.75f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.vbLine8.FontText = new global::System.Drawing.Font("Arial", 9.75f, global::System.Drawing.FontStyle.Bold, global::System.Drawing.GraphicsUnit.Point, 0);
			this.vbLine8.ForeColor = global::System.Drawing.Color.FromArgb(64, 64, 64);
			this.vbLine8.Location = new global::System.Drawing.Point(0, 98);
			this.vbLine8.Margin = new global::System.Windows.Forms.Padding(4);
			this.vbLine8.Name = "vbLine8";
			this.vbLine8.Size = new global::System.Drawing.Size(571, 22);
			this.vbLine8.TabIndex = 545;
			this.vbLine8.TabStop = false;
			this.vbLine8.YourText = "Chọn phòng khám cần chuyển";
			this.panel1.BorderStyle = global::System.Windows.Forms.BorderStyle.FixedSingle;
			this.panel1.Controls.Add(this.label2);
			this.panel1.Controls.Add(this.label1);
			this.panel1.Controls.Add(this.panel2);
			this.panel1.Dock = global::System.Windows.Forms.DockStyle.Top;
			this.panel1.Location = new global::System.Drawing.Point(0, 0);
			this.panel1.Name = "panel1";
			this.panel1.Size = new global::System.Drawing.Size(584, 91);
			this.panel1.TabIndex = 0;
			this.label2.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.label2.Location = new global::System.Drawing.Point(91, 28);
			this.label2.Name = "label2";
			this.label2.Size = new global::System.Drawing.Size(432, 51);
			this.label2.TabIndex = 542;
			this.label2.Text = "Chỉ được chọn các phòng khám hoặc kiểu khám có giá tương đương....Nếu muốn chuyển dịch vụ khám khác, cần hướng dẫn bệnh nhân quay lại quầy tiếp đón để thực hiện.";
			this.label2.TextAlign = global::System.Drawing.ContentAlignment.MiddleLeft;
			this.label1.Font = new global::System.Drawing.Font("Arial", 9.75f, global::System.Drawing.FontStyle.Bold, global::System.Drawing.GraphicsUnit.Point, 0);
			this.label1.Location = new global::System.Drawing.Point(91, 7);
			this.label1.Name = "label1";
			this.label1.Size = new global::System.Drawing.Size(464, 21);
			this.label1.TabIndex = 541;
			this.label1.Text = "Đổi phòng khám";
			this.label1.TextAlign = global::System.Drawing.ContentAlignment.MiddleLeft;
			this.panel2.BackColor = global::System.Drawing.SystemColors.Control;
			this.panel2.BackgroundImage = (global::System.Drawing.Image)componentResourceManager.GetObject("panel2.BackgroundImage");
			this.panel2.BackgroundImageLayout = global::System.Windows.Forms.ImageLayout.Stretch;
			this.panel2.Location = new global::System.Drawing.Point(0, 0);
			this.panel2.Name = "panel2";
			this.panel2.Size = new global::System.Drawing.Size(59, 56);
			this.panel2.TabIndex = 0;
			this.vbLine1._FontColor = global::System.Drawing.Color.FromArgb(64, 64, 64);
			this.vbLine1.Anchor = (global::System.Windows.Forms.AnchorStyles.Top | global::System.Windows.Forms.AnchorStyles.Left | global::System.Windows.Forms.AnchorStyles.Right);
			this.vbLine1.BackColor = global::System.Drawing.Color.Transparent;
			this.vbLine1.Font = new global::System.Drawing.Font("Microsoft Sans Serif", 9.75f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.vbLine1.FontText = new global::System.Drawing.Font("Arial", 9.75f, global::System.Drawing.FontStyle.Bold, global::System.Drawing.GraphicsUnit.Point, 0);
			this.vbLine1.ForeColor = global::System.Drawing.Color.FromArgb(64, 64, 64);
			this.vbLine1.Location = new global::System.Drawing.Point(0, 318);
			this.vbLine1.Margin = new global::System.Windows.Forms.Padding(4);
			this.vbLine1.Name = "vbLine1";
			this.vbLine1.Size = new global::System.Drawing.Size(571, 22);
			this.vbLine1.TabIndex = 554;
			this.vbLine1.TabStop = false;
			this.vbLine1.YourText = "Chọn hành động";
			this.cmdClose.Font = new global::System.Drawing.Font("Microsoft Sans Serif", 9f, global::System.Drawing.FontStyle.Bold, global::System.Drawing.GraphicsUnit.Point, 0);
			this.cmdClose.Image = (global::System.Drawing.Image)componentResourceManager.GetObject("cmdClose.Image");
			this.cmdClose.ImageSize = new global::System.Drawing.Size(24, 24);
			this.cmdClose.Location = new global::System.Drawing.Point(382, 347);
			this.cmdClose.Name = "cmdClose";
			this.cmdClose.Size = new global::System.Drawing.Size(136, 35);
			this.cmdClose.TabIndex = 3;
			this.cmdClose.Text = "Thoát (Esc)";
			this.cmdClose.VisualStyle = global::Janus.Windows.UI.VisualStyle.Office2003;
			this.lblMsg.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.lblMsg.Location = new global::System.Drawing.Point(115, 303);
			this.lblMsg.Name = "lblMsg";
			this.lblMsg.Size = new global::System.Drawing.Size(441, 26);
			this.lblMsg.TabIndex = 555;
			this.lblMsg.TextAlign = global::System.Drawing.ContentAlignment.MiddleLeft;
			this.label3.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.label3.ForeColor = global::System.Drawing.Color.Red;
			this.label3.Location = new global::System.Drawing.Point(9, 235);
			this.label3.Name = "label3";
			this.label3.Size = new global::System.Drawing.Size(101, 21);
			this.label3.TabIndex = 557;
			this.label3.Text = "Lý do chuyển:";
			this.label3.TextAlign = global::System.Drawing.ContentAlignment.MiddleRight;
			this.txtPhonghientai.BorderStyle = global::System.Windows.Forms.BorderStyle.FixedSingle;
			this.txtPhonghientai.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Bold, global::System.Drawing.GraphicsUnit.Point, 0);
			this.txtPhonghientai.Location = new global::System.Drawing.Point(115, 186);
			this.txtPhonghientai.MaxLength = 255;
			this.txtPhonghientai.Name = "txtPhonghientai";
			this.txtPhonghientai.ReadOnly = true;
			this.txtPhonghientai.Size = new global::System.Drawing.Size(389, 21);
			this.txtPhonghientai.TabIndex = 558;
			this.label4.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.label4.ForeColor = global::System.Drawing.Color.Navy;
			this.label4.Location = new global::System.Drawing.Point(11, 187);
			this.label4.Name = "label4";
			this.label4.Size = new global::System.Drawing.Size(99, 21);
			this.label4.TabIndex = 559;
			this.label4.Text = "Phòng hiện tại:";
			this.label4.TextAlign = global::System.Drawing.ContentAlignment.MiddleRight;
			this.txtLydo._backcolor = global::System.Drawing.Color.WhiteSmoke;
			this.txtLydo._Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Bold, global::System.Drawing.GraphicsUnit.Point, 0);
			this.txtLydo._TextAlign = global::System.Windows.Forms.HorizontalAlignment.Left;
			this.txtLydo.AddValues = true;
			this.txtLydo.AutoCompleteList = (global::System.Collections.Generic.List<string>)componentResourceManager.GetObject("txtLydo.AutoCompleteList");
			this.txtLydo.BorderStyle = global::System.Windows.Forms.BorderStyle.FixedSingle;
			this.txtLydo.CaseSensitive = false;
			this.txtLydo.CompareNoID = true;
			this.txtLydo.DefaultCode = "-1";
			this.txtLydo.DefaultID = "-1";
			this.txtLydo.Drug_ID = null;
			this.txtLydo.ExtraWidth = 0;
			this.txtLydo.FillValueAfterSelect = false;
			this.txtLydo.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.txtLydo.LOAI_DANHMUC = "LYDOCHUYENPHONGKHAM";
			this.txtLydo.Location = new global::System.Drawing.Point(115, 235);
			this.txtLydo.MaxHeight = 150;
			this.txtLydo.MinTypedCharacters = 2;
			this.txtLydo.MyCode = "-1";
			this.txtLydo.MyID = "-1";
			this.txtLydo.Name = "txtLydo";
			this.txtLydo.RaiseEvent = false;
			this.txtLydo.RaiseEventEnter = false;
			this.txtLydo.RaiseEventEnterWhenEmpty = false;
			this.txtLydo.SelectedIndex = -1;
			this.txtLydo.Size = new global::System.Drawing.Size(389, 21);
			this.txtLydo.splitChar = '@';
			this.txtLydo.splitCharIDAndCode = '#';
			this.txtLydo.TabIndex = 2;
			this.txtLydo.TakeCode = false;
			this.txtLydo.txtMyCode = null;
			this.txtLydo.txtMyCode_Edit = null;
			this.txtLydo.txtMyID = null;
			this.txtLydo.txtMyID_Edit = null;
			this.txtLydo.txtMyName = null;
			this.txtLydo.txtMyName_Edit = null;
			this.txtLydo.txtNext = null;
			this.raddoikham.AutoSize = true;
			this.raddoikham.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.raddoikham.Location = new global::System.Drawing.Point(74, 272);
			this.raddoikham.Name = "raddoikham";
			this.raddoikham.Size = new global::System.Drawing.Size(116, 19);
			this.raddoikham.TabIndex = 560;
			this.raddoikham.Text = "Đổi phòng khám";
			this.raddoikham.UseVisualStyleBackColor = true;
			this.raddoikham.CheckedChanged += new global::System.EventHandler(this.raddoikham_CheckedChanged);
			this.radkhambenhpham.AutoSize = true;
			this.radkhambenhpham.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.radkhambenhpham.Location = new global::System.Drawing.Point(382, 272);
			this.radkhambenhpham.Name = "radkhambenhpham";
			this.radkhambenhpham.Size = new global::System.Drawing.Size(196, 19);
			this.radkhambenhpham.TabIndex = 561;
			this.radkhambenhpham.Text = "Chuyển xét nghiệm bệnh phẩm";
			this.radkhambenhpham.UseVisualStyleBackColor = true;
			this.cmdInPhieukhamchuyenkhoa.Font = new global::System.Drawing.Font("Microsoft Sans Serif", 9f, global::System.Drawing.FontStyle.Bold, global::System.Drawing.GraphicsUnit.Point, 0);
			this.cmdInPhieukhamchuyenkhoa.Image = (global::System.Drawing.Image)componentResourceManager.GetObject("cmdInPhieukhamchuyenkhoa.Image");
			this.cmdInPhieukhamchuyenkhoa.ImageSize = new global::System.Drawing.Size(24, 24);
			this.cmdInPhieukhamchuyenkhoa.Location = new global::System.Drawing.Point(98, 347);
			this.cmdInPhieukhamchuyenkhoa.Name = "cmdInPhieukhamchuyenkhoa";
			this.cmdInPhieukhamchuyenkhoa.Size = new global::System.Drawing.Size(136, 35);
			this.cmdInPhieukhamchuyenkhoa.TabIndex = 562;
			this.cmdInPhieukhamchuyenkhoa.Text = "In phiếu chuyên khoa (F4)";
			this.cmdInPhieukhamchuyenkhoa.VisualStyle = global::Janus.Windows.UI.VisualStyle.Office2003;
			this.cmdInPhieukhamchuyenkhoa.Click += new global::System.EventHandler(this.cmdInPhieukhamchuyenkhoa_Click);
			this.radChuyenkham.AutoSize = true;
			this.radChuyenkham.Checked = true;
			this.radChuyenkham.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.radChuyenkham.Location = new global::System.Drawing.Point(203, 272);
			this.radChuyenkham.Name = "radChuyenkham";
			this.radChuyenkham.Size = new global::System.Drawing.Size(173, 19);
			this.radChuyenkham.TabIndex = 563;
			this.radChuyenkham.TabStop = true;
			this.radChuyenkham.Text = "Chuyển khám chuyên khoa";
			this.radChuyenkham.UseVisualStyleBackColor = true;
			this.radChuyenkham.CheckedChanged += new global::System.EventHandler(this.radChuyenkham_CheckedChanged);
			this.cboKieuKham.AllowDrop = true;
			gridEXLayout.LayoutString = componentResourceManager.GetString("cboKieuKham_DesignTimeLayout.LayoutString");
			this.cboKieuKham.DesignTimeLayout = gridEXLayout;
			this.cboKieuKham.DisplayMember = "_name";
			this.cboKieuKham.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.cboKieuKham.HoverMode = global::Janus.Windows.GridEX.HoverMode.Highlight;
			this.cboKieuKham.Location = new global::System.Drawing.Point(115, 211);
			this.cboKieuKham.Name = "cboKieuKham";
			this.cboKieuKham.SelectedIndex = -1;
			this.cboKieuKham.SelectedItem = null;
			this.cboKieuKham.Size = new global::System.Drawing.Size(389, 21);
			this.cboKieuKham.TabIndex = 564;
			this.cboKieuKham.Text = "---Chọn dịch vụ khám---";
			this.cboKieuKham.ValueMember = "ID";
			this.cboKieuKham.VisualStyle = global::Janus.Windows.GridEX.VisualStyle.Office2003;
			this.cboKieuKham.ValueChanged += new global::System.EventHandler(this.cboKieuKham_ValueChanged);
			this.txtIDPkham.Location = new global::System.Drawing.Point(542, 303);
			this.txtIDPkham.Name = "txtIDPkham";
			this.txtIDPkham.Size = new global::System.Drawing.Size(29, 20);
			this.txtIDPkham.TabIndex = 565;
			this.txtIDPkham.Visible = false;
			this.txtLoaikham._backcolor = global::System.Drawing.Color.WhiteSmoke;
			this.txtLoaikham._Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Bold, global::System.Drawing.GraphicsUnit.Point, 0);
			this.txtLoaikham._TextAlign = global::System.Windows.Forms.HorizontalAlignment.Center;
			this.txtLoaikham.AddValues = true;
			this.txtLoaikham.AutoCompleteList = (global::System.Collections.Generic.List<string>)componentResourceManager.GetObject("txtLoaikham.AutoCompleteList");
			this.txtLoaikham.BackColor = global::System.Drawing.Color.White;
			this.txtLoaikham.BorderStyle = global::System.Windows.Forms.BorderStyle.FixedSingle;
			this.txtLoaikham.CaseSensitive = false;
			this.txtLoaikham.CompareNoID = true;
			this.txtLoaikham.DefaultCode = "-1";
			this.txtLoaikham.DefaultID = "-1";
			this.txtLoaikham.Drug_ID = null;
			this.txtLoaikham.ExtraWidth = 0;
			this.txtLoaikham.FillValueAfterSelect = false;
			this.txtLoaikham.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.txtLoaikham.LOAI_DANHMUC = "KIEUKHAM";
			this.txtLoaikham.Location = new global::System.Drawing.Point(115, 135);
			this.txtLoaikham.MaxHeight = 100;
			this.txtLoaikham.MinTypedCharacters = 2;
			this.txtLoaikham.MyCode = "-1";
			this.txtLoaikham.MyID = "-1";
			this.txtLoaikham.Name = "txtLoaikham";
			this.txtLoaikham.RaiseEvent = true;
			this.txtLoaikham.RaiseEventEnter = true;
			this.txtLoaikham.RaiseEventEnterWhenEmpty = false;
			this.txtLoaikham.SelectedIndex = -1;
			this.txtLoaikham.Size = new global::System.Drawing.Size(389, 21);
			this.txtLoaikham.splitChar = '@';
			this.txtLoaikham.splitCharIDAndCode = '#';
			this.txtLoaikham.TabIndex = 601;
			this.txtLoaikham.TabStop = false;
			this.txtLoaikham.TakeCode = false;
			this.txtLoaikham.TextAlign = global::System.Windows.Forms.HorizontalAlignment.Center;
			this.txtLoaikham.txtMyCode = null;
			this.txtLoaikham.txtMyCode_Edit = null;
			this.txtLoaikham.txtMyID = null;
			this.txtLoaikham.txtMyID_Edit = null;
			this.txtLoaikham.txtMyName = null;
			this.txtLoaikham.txtMyName_Edit = null;
			this.txtLoaikham.txtNext = null;
			this.txtLoaikham._OnEnterMe += new global::VNS.HIS.UCs.AutoCompleteTextbox_Danhmucchung.OnEnterMe(this.txtLoaikham__OnEnterMe);
			this.label19.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.label19.ForeColor = global::System.Drawing.SystemColors.WindowText;
			this.label19.Location = new global::System.Drawing.Point(48, 135);
			this.label19.Name = "label19";
			this.label19.Size = new global::System.Drawing.Size(62, 21);
			this.label19.TabIndex = 602;
			this.label19.Text = "Loại BN:";
			this.label19.TextAlign = global::System.Drawing.ContentAlignment.MiddleRight;
			base.AutoScaleDimensions = new global::System.Drawing.SizeF(6f, 13f);
			base.AutoScaleMode = global::System.Windows.Forms.AutoScaleMode.Font;
			base.ClientSize = new global::System.Drawing.Size(584, 404);
			base.Controls.Add(this.label19);
			base.Controls.Add(this.txtLoaikham);
			base.Controls.Add(this.txtIDPkham);
			base.Controls.Add(this.cboKieuKham);
			base.Controls.Add(this.radChuyenkham);
			base.Controls.Add(this.cmdInPhieukhamchuyenkhoa);
			base.Controls.Add(this.radkhambenhpham);
			base.Controls.Add(this.raddoikham);
			base.Controls.Add(this.txtLydo);
			base.Controls.Add(this.label4);
			base.Controls.Add(this.txtPhonghientai);
			base.Controls.Add(this.label3);
			base.Controls.Add(this.lblMsg);
			base.Controls.Add(this.cmdClose);
			base.Controls.Add(this.vbLine1);
			base.Controls.Add(this.panel1);
			base.Controls.Add(this.cboChonphongkham);
			base.Controls.Add(this.cboChonkieukham);
			base.Controls.Add(this.label21);
			base.Controls.Add(this.label27);
			base.Controls.Add(this.txtKieuKham);
			base.Controls.Add(this.txtPhongkham);
			base.Controls.Add(this.cmdChuyen);
			base.Controls.Add(this.vbLine8);
			base.FormBorderStyle = global::System.Windows.Forms.FormBorderStyle.FixedSingle;
			base.KeyPreview = true;
			base.Name = "frm_ChuyenPhongkham";
			base.ShowIcon = false;
			base.StartPosition = global::System.Windows.Forms.FormStartPosition.CenterScreen;
			this.Text = "Chuyển phòng khám";
			this.panel1.ResumeLayout(false);
			((global::System.ComponentModel.ISupportInitialize)this.cboKieuKham).EndInit();
			base.ResumeLayout(false);
			base.PerformLayout();
		}

		// Token: 0x040026F7 RID: 9975
		private global::System.ComponentModel.IContainer components = null;

		// Token: 0x040026F8 RID: 9976
		private global::Janus.Windows.EditControls.UIButton cboChonphongkham;

		// Token: 0x040026F9 RID: 9977
		private global::Janus.Windows.EditControls.UIButton cboChonkieukham;

		// Token: 0x040026FA RID: 9978
		private global::System.Windows.Forms.Label label21;

		// Token: 0x040026FB RID: 9979
		private global::System.Windows.Forms.Label label27;

		// Token: 0x040026FC RID: 9980
		private global::Janus.Windows.EditControls.UIButton cmdChuyen;

		// Token: 0x040026FD RID: 9981
		private global::VNS.UCs.VBLine vbLine8;

		// Token: 0x040026FE RID: 9982
		private global::System.Windows.Forms.Panel panel1;

		// Token: 0x040026FF RID: 9983
		private global::System.Windows.Forms.Label label2;

		// Token: 0x04002700 RID: 9984
		private global::System.Windows.Forms.Label label1;

		// Token: 0x04002701 RID: 9985
		private global::System.Windows.Forms.Panel panel2;

		// Token: 0x04002702 RID: 9986
		private global::VNS.UCs.VBLine vbLine1;

		// Token: 0x04002703 RID: 9987
		private global::Janus.Windows.EditControls.UIButton cmdClose;

		// Token: 0x04002704 RID: 9988
		private global::System.Windows.Forms.Label lblMsg;

		// Token: 0x04002705 RID: 9989
		private global::System.Windows.Forms.Label label3;

		// Token: 0x04002706 RID: 9990
		public global::VNS.HIS.UCs.AutoCompleteTextbox txtKieuKham;

		// Token: 0x04002707 RID: 9991
		public global::VNS.HIS.UCs.AutoCompleteTextbox txtPhongkham;

		// Token: 0x04002708 RID: 9992
		public global::System.Windows.Forms.TextBox txtPhonghientai;

		// Token: 0x04002709 RID: 9993
		private global::System.Windows.Forms.Label label4;

		// Token: 0x0400270A RID: 9994
		private global::VNS.HIS.UCs.AutoCompleteTextbox_Danhmucchung txtLydo;

		// Token: 0x0400270B RID: 9995
		private global::System.Windows.Forms.RadioButton raddoikham;

		// Token: 0x0400270C RID: 9996
		private global::System.Windows.Forms.RadioButton radkhambenhpham;

		// Token: 0x0400270D RID: 9997
		private global::Janus.Windows.EditControls.UIButton cmdInPhieukhamchuyenkhoa;

		// Token: 0x0400270E RID: 9998
		private global::System.Windows.Forms.RadioButton radChuyenkham;

		// Token: 0x0400270F RID: 9999
		private global::Janus.Windows.GridEX.EditControls.EditBox txtIDPkham;

		// Token: 0x04002710 RID: 10000
		public global::Janus.Windows.GridEX.EditControls.MultiColumnCombo cboKieuKham;

		// Token: 0x04002711 RID: 10001
		private global::VNS.HIS.UCs.AutoCompleteTextbox_Danhmucchung txtLoaikham;

		// Token: 0x04002712 RID: 10002
		private global::System.Windows.Forms.Label label19;
	}
}
