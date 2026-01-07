namespace VNS.HIS.UI.NGOAITRU
{
	// Token: 0x020000C1 RID: 193
	public partial class frm_quanlynhomchidinh_cls : global::System.Windows.Forms.Form
	{
		// Token: 0x0600102C RID: 4140 RVA: 0x001F2AA8 File Offset: 0x001F0CA8
		protected override void Dispose(bool disposing)
		{
			if (disposing && this.components != null)
			{
				this.components.Dispose();
			}
			base.Dispose(disposing);
		}

		// Token: 0x0600102D RID: 4141 RVA: 0x001F2AE0 File Offset: 0x001F0CE0
		private void InitializeComponent()
		{
			this.components = new global::System.ComponentModel.Container();
			global::System.ComponentModel.ComponentResourceManager componentResourceManager = new global::System.ComponentModel.ComponentResourceManager(typeof(global::VNS.HIS.UI.NGOAITRU.frm_quanlynhomchidinh_cls));
			global::Janus.Windows.UI.StatusBar.UIStatusBarPanel uistatusBarPanel = new global::Janus.Windows.UI.StatusBar.UIStatusBarPanel();
			global::Janus.Windows.UI.StatusBar.UIStatusBarPanel uistatusBarPanel2 = new global::Janus.Windows.UI.StatusBar.UIStatusBarPanel();
			global::Janus.Windows.UI.StatusBar.UIStatusBarPanel uistatusBarPanel3 = new global::Janus.Windows.UI.StatusBar.UIStatusBarPanel();
			global::Janus.Windows.UI.StatusBar.UIStatusBarPanel uistatusBarPanel4 = new global::Janus.Windows.UI.StatusBar.UIStatusBarPanel();
			global::Janus.Windows.UI.StatusBar.UIStatusBarPanel uistatusBarPanel5 = new global::Janus.Windows.UI.StatusBar.UIStatusBarPanel();
			global::Janus.Windows.GridEX.GridEXLayout gridEXLayout = new global::Janus.Windows.GridEX.GridEXLayout();
			global::Janus.Windows.GridEX.GridEXLayout gridEXLayout2 = new global::Janus.Windows.GridEX.GridEXLayout();
			this.toolStrip1 = new global::System.Windows.Forms.ToolStrip();
			this.cmdThemnhom = new global::System.Windows.Forms.ToolStripButton();
			this.cmdSuaNhom = new global::System.Windows.Forms.ToolStripButton();
			this.cmdXoaNhom = new global::System.Windows.Forms.ToolStripButton();
			this.cmdExit = new global::System.Windows.Forms.ToolStripButton();
			this.uiGroupBox5 = new global::Janus.Windows.EditControls.UIGroupBox();
			this.label6 = new global::System.Windows.Forms.Label();
			this.label5 = new global::System.Windows.Forms.Label();
			this.txtTongChiPhi = new global::Janus.Windows.GridEX.EditControls.EditBox();
			this.uiStatusBar1 = new global::Janus.Windows.UI.StatusBar.UIStatusBar();
			this.uiGroupBox1 = new global::Janus.Windows.EditControls.UIGroupBox();
			this.txtLoainhom = new global::VNS.HIS.UCs.AutoCompleteTextbox_Danhmucchung();
			this.txtDmucDichvuCLS = new global::VNS.HIS.UCs.AutoCompleteTextbox();
			this.label7 = new global::System.Windows.Forms.Label();
			this.label1 = new global::System.Windows.Forms.Label();
			this.txtID = new global::Janus.Windows.GridEX.EditControls.MaskedEditBox();
			this.label4 = new global::System.Windows.Forms.Label();
			this.txtTennhom = new global::Janus.Windows.GridEX.EditControls.MaskedEditBox();
			this.label2 = new global::System.Windows.Forms.Label();
			this.txtManhom = new global::Janus.Windows.GridEX.EditControls.MaskedEditBox();
			this.label3 = new global::System.Windows.Forms.Label();
			this.cmdTimKiem = new global::Janus.Windows.EditControls.UIButton();
			this.errorProvider1 = new global::System.Windows.Forms.ErrorProvider(this.components);
			this.panel1 = new global::System.Windows.Forms.Panel();
			this.uiGroupBox2 = new global::Janus.Windows.EditControls.UIGroupBox();
			this.grdList = new global::Janus.Windows.GridEX.GridEX();
			this.uiGroupBox3 = new global::Janus.Windows.EditControls.UIGroupBox();
			this.grdAssignDetail = new global::Janus.Windows.GridEX.GridEX();
			this.contextMenuStrip2 = new global::System.Windows.Forms.ContextMenuStrip(this.components);
			this.mnuDelete = new global::System.Windows.Forms.ToolStripMenuItem();
			this.toolTip1 = new global::System.Windows.Forms.ToolTip(this.components);
			this.toolStrip1.SuspendLayout();
			((global::System.ComponentModel.ISupportInitialize)this.uiGroupBox5).BeginInit();
			this.uiGroupBox5.SuspendLayout();
			((global::System.ComponentModel.ISupportInitialize)this.uiGroupBox1).BeginInit();
			this.uiGroupBox1.SuspendLayout();
			((global::System.ComponentModel.ISupportInitialize)this.errorProvider1).BeginInit();
			this.panel1.SuspendLayout();
			((global::System.ComponentModel.ISupportInitialize)this.uiGroupBox2).BeginInit();
			this.uiGroupBox2.SuspendLayout();
			((global::System.ComponentModel.ISupportInitialize)this.grdList).BeginInit();
			((global::System.ComponentModel.ISupportInitialize)this.uiGroupBox3).BeginInit();
			this.uiGroupBox3.SuspendLayout();
			((global::System.ComponentModel.ISupportInitialize)this.grdAssignDetail).BeginInit();
			this.contextMenuStrip2.SuspendLayout();
			base.SuspendLayout();
			this.toolStrip1.BackColor = global::System.Drawing.SystemColors.Control;
			this.toolStrip1.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.toolStrip1.Items.AddRange(new global::System.Windows.Forms.ToolStripItem[]
			{
				this.cmdThemnhom,
				this.cmdSuaNhom,
				this.cmdXoaNhom,
				this.cmdExit
			});
			this.toolStrip1.LayoutStyle = global::System.Windows.Forms.ToolStripLayoutStyle.HorizontalStackWithOverflow;
			this.toolStrip1.Location = new global::System.Drawing.Point(0, 0);
			this.toolStrip1.Name = "toolStrip1";
			this.toolStrip1.Size = new global::System.Drawing.Size(1008, 31);
			this.toolStrip1.TabIndex = 7;
			this.toolStrip1.Text = "toolStrip1";
			this.cmdThemnhom.BackColor = global::System.Drawing.SystemColors.Control;
			this.cmdThemnhom.Font = new global::System.Drawing.Font("Arial", 9f);
			this.cmdThemnhom.Image = (global::System.Drawing.Image)componentResourceManager.GetObject("cmdThemnhom.Image");
			this.cmdThemnhom.ImageScaling = global::System.Windows.Forms.ToolStripItemImageScaling.None;
			this.cmdThemnhom.ImageTransparentColor = global::System.Drawing.Color.Magenta;
			this.cmdThemnhom.Name = "cmdThemnhom";
			this.cmdThemnhom.Size = new global::System.Drawing.Size(92, 28);
			this.cmdThemnhom.Text = "Thêm mới";
			this.cmdThemnhom.ToolTipText = "Nhấn vào đây để tiếp đón Bệnh nhân mới";
			this.cmdSuaNhom.Font = new global::System.Drawing.Font("Arial", 9f);
			this.cmdSuaNhom.Image = (global::System.Drawing.Image)componentResourceManager.GetObject("cmdSuaNhom.Image");
			this.cmdSuaNhom.ImageScaling = global::System.Windows.Forms.ToolStripItemImageScaling.None;
			this.cmdSuaNhom.ImageTransparentColor = global::System.Drawing.Color.Magenta;
			this.cmdSuaNhom.Name = "cmdSuaNhom";
			this.cmdSuaNhom.Size = new global::System.Drawing.Size(111, 28);
			this.cmdSuaNhom.Text = "Sửa thông tin ";
			this.cmdSuaNhom.ToolTipText = "Nhấn vào nút này để sửa thông tin Bệnh nhân đang chọn trên lưới";
			this.cmdXoaNhom.Font = new global::System.Drawing.Font("Arial", 9f);
			this.cmdXoaNhom.Image = (global::System.Drawing.Image)componentResourceManager.GetObject("cmdXoaNhom.Image");
			this.cmdXoaNhom.ImageScaling = global::System.Windows.Forms.ToolStripItemImageScaling.None;
			this.cmdXoaNhom.ImageTransparentColor = global::System.Drawing.Color.Magenta;
			this.cmdXoaNhom.Name = "cmdXoaNhom";
			this.cmdXoaNhom.Size = new global::System.Drawing.Size(91, 28);
			this.cmdXoaNhom.Text = "Xóa nhóm";
			this.cmdXoaNhom.ToolTipText = "Nhấn nút này để xóa lần khám của Bệnh nhân đang chọn trên lưới";
			this.cmdExit.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.cmdExit.Image = (global::System.Drawing.Image)componentResourceManager.GetObject("cmdExit.Image");
			this.cmdExit.ImageScaling = global::System.Windows.Forms.ToolStripItemImageScaling.None;
			this.cmdExit.ImageTransparentColor = global::System.Drawing.Color.Magenta;
			this.cmdExit.Name = "cmdExit";
			this.cmdExit.Size = new global::System.Drawing.Size(126, 28);
			this.cmdExit.Text = "Đóng chức năng";
			this.cmdExit.ToolTipText = "Nhấn nút này để thoát khỏi chức năng ";
			this.uiGroupBox5.Controls.Add(this.label6);
			this.uiGroupBox5.Controls.Add(this.label5);
			this.uiGroupBox5.Controls.Add(this.txtTongChiPhi);
			this.uiGroupBox5.Dock = global::System.Windows.Forms.DockStyle.Bottom;
			this.uiGroupBox5.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.uiGroupBox5.Location = new global::System.Drawing.Point(0, 587);
			this.uiGroupBox5.Name = "uiGroupBox5";
			this.uiGroupBox5.Size = new global::System.Drawing.Size(485, 0);
			this.uiGroupBox5.TabIndex = 3;
			this.uiGroupBox5.Text = "&Thông tin chi phí";
			this.label6.AutoSize = true;
			this.label6.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.label6.ForeColor = global::System.Drawing.Color.Black;
			this.label6.Location = new global::System.Drawing.Point(258, 40);
			this.label6.Name = "label6";
			this.label6.Size = new global::System.Drawing.Size(28, 15);
			this.label6.TabIndex = 242;
			this.label6.Text = "Vnđ";
			this.label5.AutoSize = true;
			this.label5.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Bold, global::System.Drawing.GraphicsUnit.Point, 0);
			this.label5.ForeColor = global::System.Drawing.Color.Black;
			this.label5.Location = new global::System.Drawing.Point(7, 40);
			this.label5.Name = "label5";
			this.label5.Size = new global::System.Drawing.Size(45, 15);
			this.label5.TabIndex = 241;
			this.label5.Text = "Chi phí";
			this.txtTongChiPhi.Font = new global::System.Drawing.Font("Microsoft Sans Serif", 10f, global::System.Drawing.FontStyle.Bold | global::System.Drawing.FontStyle.Italic, global::System.Drawing.GraphicsUnit.Point, 0);
			this.txtTongChiPhi.Location = new global::System.Drawing.Point(68, 37);
			this.txtTongChiPhi.Name = "txtTongChiPhi";
			this.txtTongChiPhi.ReadOnly = true;
			this.txtTongChiPhi.Size = new global::System.Drawing.Size(183, 23);
			this.txtTongChiPhi.TabIndex = 0;
			this.txtTongChiPhi.TextAlignment = global::Janus.Windows.GridEX.TextAlignment.Far;
			this.uiStatusBar1.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.uiStatusBar1.Location = new global::System.Drawing.Point(0, 503);
			this.uiStatusBar1.Name = "uiStatusBar1";
			uistatusBarPanel.AutoSize = global::System.Windows.Forms.StatusBarPanelAutoSize.Contents;
			uistatusBarPanel.BorderColor = global::System.Drawing.Color.Empty;
			uistatusBarPanel.Key = "";
			uistatusBarPanel.ProgressBarValue = 0;
			uistatusBarPanel.Text = "Ctrl+N: Thêm mới";
			uistatusBarPanel.Width = 113;
			uistatusBarPanel2.AutoSize = global::System.Windows.Forms.StatusBarPanelAutoSize.Contents;
			uistatusBarPanel2.BorderColor = global::System.Drawing.Color.Empty;
			uistatusBarPanel2.Key = "";
			uistatusBarPanel2.ProgressBarValue = 0;
			uistatusBarPanel2.Text = "Ctrl+U: Cập nhật";
			uistatusBarPanel2.Width = 106;
			uistatusBarPanel3.AutoSize = global::System.Windows.Forms.StatusBarPanelAutoSize.Contents;
			uistatusBarPanel3.BorderColor = global::System.Drawing.Color.Empty;
			uistatusBarPanel3.Key = "";
			uistatusBarPanel3.ProgressBarValue = 0;
			uistatusBarPanel3.Text = "Ctrl+D: Xóa";
			uistatusBarPanel3.Width = 77;
			uistatusBarPanel4.AutoSize = global::System.Windows.Forms.StatusBarPanelAutoSize.Contents;
			uistatusBarPanel4.BorderColor = global::System.Drawing.Color.Empty;
			uistatusBarPanel4.Key = "";
			uistatusBarPanel4.ProgressBarValue = 0;
			uistatusBarPanel4.Text = "Ctrl+K: Thêm khám";
			uistatusBarPanel4.Width = 121;
			uistatusBarPanel5.AutoSize = global::System.Windows.Forms.StatusBarPanelAutoSize.Contents;
			uistatusBarPanel5.BorderColor = global::System.Drawing.Color.Empty;
			uistatusBarPanel5.Key = "";
			uistatusBarPanel5.ProgressBarValue = 0;
			uistatusBarPanel5.Text = "Esc: Thoát Form";
			uistatusBarPanel5.Width = 105;
			this.uiStatusBar1.Panels.AddRange(new global::Janus.Windows.UI.StatusBar.UIStatusBarPanel[]
			{
				uistatusBarPanel,
				uistatusBarPanel2,
				uistatusBarPanel3,
				uistatusBarPanel4,
				uistatusBarPanel5
			});
			this.uiStatusBar1.Size = new global::System.Drawing.Size(1008, 27);
			this.uiStatusBar1.TabIndex = 8;
			this.uiStatusBar1.TabStop = false;
			this.uiStatusBar1.VisualStyle = global::Janus.Windows.UI.VisualStyle.OfficeXP;
			this.uiGroupBox1.Controls.Add(this.txtLoainhom);
			this.uiGroupBox1.Controls.Add(this.txtDmucDichvuCLS);
			this.uiGroupBox1.Controls.Add(this.label7);
			this.uiGroupBox1.Controls.Add(this.label1);
			this.uiGroupBox1.Controls.Add(this.txtID);
			this.uiGroupBox1.Controls.Add(this.label4);
			this.uiGroupBox1.Controls.Add(this.txtTennhom);
			this.uiGroupBox1.Controls.Add(this.label2);
			this.uiGroupBox1.Controls.Add(this.txtManhom);
			this.uiGroupBox1.Controls.Add(this.label3);
			this.uiGroupBox1.Controls.Add(this.cmdTimKiem);
			this.uiGroupBox1.Dock = global::System.Windows.Forms.DockStyle.Top;
			this.uiGroupBox1.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.uiGroupBox1.Location = new global::System.Drawing.Point(0, 31);
			this.uiGroupBox1.Name = "uiGroupBox1";
			this.uiGroupBox1.Size = new global::System.Drawing.Size(1008, 71);
			this.uiGroupBox1.TabIndex = 1;
			this.txtLoainhom._backcolor = global::System.Drawing.Color.WhiteSmoke;
			this.txtLoainhom._Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Bold, global::System.Drawing.GraphicsUnit.Point, 0);
			this.txtLoainhom._TextAlign = global::System.Windows.Forms.HorizontalAlignment.Left;
			this.txtLoainhom.AutoCompleteList = (global::System.Collections.Generic.List<string>)componentResourceManager.GetObject("txtLoainhom.AutoCompleteList");
			this.txtLoainhom.BorderStyle = global::System.Windows.Forms.BorderStyle.FixedSingle;
			this.txtLoainhom.CaseSensitive = false;
			this.txtLoainhom.CompareNoID = true;
			this.txtLoainhom.DefaultCode = "-1";
			this.txtLoainhom.DefaultID = "-1";
			this.txtLoainhom.Drug_ID = null;
			this.txtLoainhom.ExtraWidth = 0;
			this.txtLoainhom.FillValueAfterSelect = false;
			this.txtLoainhom.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.txtLoainhom.LOAI_DANHMUC = "LOAINHOMCHIDINHCLS";
			this.txtLoainhom.Location = new global::System.Drawing.Point(94, 42);
			this.txtLoainhom.MaxHeight = -1;
			this.txtLoainhom.MinTypedCharacters = 2;
			this.txtLoainhom.MyCode = "-1";
			this.txtLoainhom.MyID = "-1";
			this.txtLoainhom.Name = "txtLoainhom";
			this.txtLoainhom.RaiseEvent = false;
			this.txtLoainhom.RaiseEventEnter = false;
			this.txtLoainhom.RaiseEventEnterWhenEmpty = false;
			this.txtLoainhom.SelectedIndex = -1;
			this.txtLoainhom.Size = new global::System.Drawing.Size(313, 21);
			this.txtLoainhom.splitChar = '@';
			this.txtLoainhom.splitCharIDAndCode = '#';
			this.txtLoainhom.TabIndex = 3;
			this.txtLoainhom.TakeCode = false;
			this.txtLoainhom.txtMyCode = null;
			this.txtLoainhom.txtMyCode_Edit = null;
			this.txtLoainhom.txtMyID = null;
			this.txtLoainhom.txtMyID_Edit = null;
			this.txtLoainhom.txtMyName = null;
			this.txtLoainhom.txtMyName_Edit = null;
			this.txtLoainhom.txtNext = null;
			this.txtDmucDichvuCLS._backcolor = global::System.Drawing.Color.WhiteSmoke;
			this.txtDmucDichvuCLS._Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.txtDmucDichvuCLS._TextAlign = global::System.Windows.Forms.HorizontalAlignment.Left;
			this.txtDmucDichvuCLS.AutoCompleteList = (global::System.Collections.Generic.List<string>)componentResourceManager.GetObject("txtDmucDichvuCLS.AutoCompleteList");
			this.txtDmucDichvuCLS.BorderStyle = global::System.Windows.Forms.BorderStyle.FixedSingle;
			this.txtDmucDichvuCLS.CaseSensitive = false;
			this.txtDmucDichvuCLS.CompareNoID = true;
			this.txtDmucDichvuCLS.DefaultCode = "-1";
			this.txtDmucDichvuCLS.DefaultID = "-1";
			this.txtDmucDichvuCLS.Drug_ID = null;
			this.txtDmucDichvuCLS.ExtraWidth = 0;
			this.txtDmucDichvuCLS.FillValueAfterSelect = false;
			this.txtDmucDichvuCLS.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.txtDmucDichvuCLS.Location = new global::System.Drawing.Point(514, 43);
			this.txtDmucDichvuCLS.MaxHeight = 289;
			this.txtDmucDichvuCLS.MinTypedCharacters = 2;
			this.txtDmucDichvuCLS.MyCode = "-1";
			this.txtDmucDichvuCLS.MyID = "-1";
			this.txtDmucDichvuCLS.MyText = "";
			this.txtDmucDichvuCLS.Name = "txtDmucDichvuCLS";
			this.txtDmucDichvuCLS.RaiseEvent = true;
			this.txtDmucDichvuCLS.RaiseEventEnter = false;
			this.txtDmucDichvuCLS.RaiseEventEnterWhenEmpty = false;
			this.txtDmucDichvuCLS.SelectedIndex = -1;
			this.txtDmucDichvuCLS.Size = new global::System.Drawing.Size(311, 21);
			this.txtDmucDichvuCLS.splitChar = '@';
			this.txtDmucDichvuCLS.splitCharIDAndCode = '#';
			this.txtDmucDichvuCLS.TabIndex = 4;
			this.txtDmucDichvuCLS.TakeCode = true;
			this.txtDmucDichvuCLS.txtMyCode = null;
			this.txtDmucDichvuCLS.txtMyCode_Edit = null;
			this.txtDmucDichvuCLS.txtMyID = null;
			this.txtDmucDichvuCLS.txtMyID_Edit = null;
			this.txtDmucDichvuCLS.txtMyName = null;
			this.txtDmucDichvuCLS.txtMyName_Edit = null;
			this.txtDmucDichvuCLS.txtNext = null;
			this.label7.AutoSize = true;
			this.label7.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.label7.ForeColor = global::System.Drawing.Color.Black;
			this.label7.Location = new global::System.Drawing.Point(413, 47);
			this.label7.Name = "label7";
			this.label7.Size = new global::System.Drawing.Size(95, 15);
			this.label7.TabIndex = 521;
			this.label7.Text = "Có chứa dịch vụ";
			this.label1.AutoSize = true;
			this.label1.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.label1.ForeColor = global::System.Drawing.Color.Black;
			this.label1.Location = new global::System.Drawing.Point(26, 15);
			this.label1.Name = "label1";
			this.label1.Size = new global::System.Drawing.Size(52, 15);
			this.label1.TabIndex = 520;
			this.label1.Text = "Id nhóm";
			this.txtID.BackColor = global::System.Drawing.Color.White;
			this.txtID.Font = new global::System.Drawing.Font("Microsoft Sans Serif", 9f, global::System.Drawing.FontStyle.Bold, global::System.Drawing.GraphicsUnit.Point, 0);
			this.txtID.Location = new global::System.Drawing.Point(94, 11);
			this.txtID.Name = "txtID";
			this.txtID.Numeric = true;
			this.txtID.Size = new global::System.Drawing.Size(102, 21);
			this.txtID.TabIndex = 0;
			this.txtID.TextAlignment = global::Janus.Windows.GridEX.TextAlignment.Center;
			this.label4.AutoSize = true;
			this.label4.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.label4.ForeColor = global::System.Drawing.Color.Black;
			this.label4.Location = new global::System.Drawing.Point(411, 18);
			this.label4.Name = "label4";
			this.label4.Size = new global::System.Drawing.Size(63, 15);
			this.label4.TabIndex = 518;
			this.label4.Text = "Tên nhóm";
			this.txtTennhom.BackColor = global::System.Drawing.Color.White;
			this.txtTennhom.Font = new global::System.Drawing.Font("Microsoft Sans Serif", 9f, global::System.Drawing.FontStyle.Bold, global::System.Drawing.GraphicsUnit.Point, 0);
			this.txtTennhom.Location = new global::System.Drawing.Point(514, 14);
			this.txtTennhom.Name = "txtTennhom";
			this.txtTennhom.Size = new global::System.Drawing.Size(311, 21);
			this.txtTennhom.TabIndex = 2;
			this.txtTennhom.TextAlignment = global::Janus.Windows.GridEX.TextAlignment.Center;
			this.label2.AutoSize = true;
			this.label2.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.label2.ForeColor = global::System.Drawing.Color.Black;
			this.label2.Location = new global::System.Drawing.Point(237, 18);
			this.label2.Name = "label2";
			this.label2.Size = new global::System.Drawing.Size(58, 15);
			this.label2.TabIndex = 516;
			this.label2.Text = "Mã nhóm";
			this.txtManhom.BackColor = global::System.Drawing.Color.White;
			this.txtManhom.Font = new global::System.Drawing.Font("Microsoft Sans Serif", 9f, global::System.Drawing.FontStyle.Bold, global::System.Drawing.GraphicsUnit.Point, 0);
			this.txtManhom.Location = new global::System.Drawing.Point(305, 14);
			this.txtManhom.Name = "txtManhom";
			this.txtManhom.Numeric = true;
			this.txtManhom.Size = new global::System.Drawing.Size(102, 21);
			this.txtManhom.TabIndex = 1;
			this.txtManhom.TextAlignment = global::Janus.Windows.GridEX.TextAlignment.Center;
			this.label3.AutoSize = true;
			this.label3.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.label3.ForeColor = global::System.Drawing.Color.Black;
			this.label3.Location = new global::System.Drawing.Point(23, 45);
			this.label3.Name = "label3";
			this.label3.Size = new global::System.Drawing.Size(66, 15);
			this.label3.TabIndex = 511;
			this.label3.Text = "Loại nhóm";
			this.cmdTimKiem.Anchor = (global::System.Windows.Forms.AnchorStyles.Top | global::System.Windows.Forms.AnchorStyles.Right);
			this.cmdTimKiem.Font = new global::System.Drawing.Font("Microsoft Sans Serif", 11f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.cmdTimKiem.Image = (global::System.Drawing.Image)componentResourceManager.GetObject("cmdTimKiem.Image");
			this.cmdTimKiem.ImageSize = new global::System.Drawing.Size(32, 32);
			this.cmdTimKiem.Location = new global::System.Drawing.Point(834, 15);
			this.cmdTimKiem.Name = "cmdTimKiem";
			this.cmdTimKiem.Size = new global::System.Drawing.Size(162, 50);
			this.cmdTimKiem.TabIndex = 5;
			this.cmdTimKiem.Text = "Tìm kiếm (F3)";
			this.errorProvider1.ContainerControl = this;
			this.panel1.Controls.Add(this.uiGroupBox2);
			this.panel1.Controls.Add(this.uiGroupBox3);
			this.panel1.Dock = global::System.Windows.Forms.DockStyle.Fill;
			this.panel1.Location = new global::System.Drawing.Point(0, 102);
			this.panel1.Name = "panel1";
			this.panel1.Size = new global::System.Drawing.Size(1008, 401);
			this.panel1.TabIndex = 547;
			this.uiGroupBox2.Controls.Add(this.grdList);
			this.uiGroupBox2.Dock = global::System.Windows.Forms.DockStyle.Fill;
			this.uiGroupBox2.Font = new global::System.Drawing.Font("Microsoft Sans Serif", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.uiGroupBox2.Location = new global::System.Drawing.Point(0, 0);
			this.uiGroupBox2.Name = "uiGroupBox2";
			this.uiGroupBox2.Size = new global::System.Drawing.Size(611, 401);
			this.uiGroupBox2.TabIndex = 6;
			this.uiGroupBox2.Text = "Danh sách nhóm chỉ định cận lâm sàng";
			this.grdList.AllowEdit = global::Janus.Windows.GridEX.InheritableBoolean.False;
			this.grdList.BackColor = global::System.Drawing.Color.Silver;
			this.grdList.BuiltInTextsData = "<LocalizableData ID=\"LocalizableStrings\" Collection=\"true\"><FilterRowInfoText>Lọc thông tin bệnh nhân</FilterRowInfoText></LocalizableData>";
			gridEXLayout.LayoutString = componentResourceManager.GetString("grdList_DesignTimeLayout.LayoutString");
			this.grdList.DesignTimeLayout = gridEXLayout;
			this.grdList.Dock = global::System.Windows.Forms.DockStyle.Fill;
			this.grdList.DynamicFiltering = true;
			this.grdList.FilterMode = global::Janus.Windows.GridEX.FilterMode.Automatic;
			this.grdList.FocusCellDisplayMode = global::Janus.Windows.GridEX.FocusCellDisplayMode.UseSelectedFormatStyle;
			this.grdList.FocusCellFormatStyle.BackColor = global::System.Drawing.Color.FromArgb(0, 192, 192);
			this.grdList.FocusCellFormatStyle.Font = new global::System.Drawing.Font("Microsoft Sans Serif", 9.75f, global::System.Drawing.FontStyle.Bold);
			this.grdList.FocusCellFormatStyle.FontBold = global::Janus.Windows.GridEX.TriState.True;
			this.grdList.Font = new global::System.Drawing.Font("Arial", 9f);
			this.grdList.FrozenColumns = 3;
			this.grdList.GroupByBoxVisible = false;
			this.grdList.HideSelection = global::Janus.Windows.GridEX.HideSelection.Highlight;
			this.grdList.Location = new global::System.Drawing.Point(3, 17);
			this.grdList.Name = "grdList";
			this.grdList.RecordNavigator = true;
			this.grdList.RowHeaders = global::Janus.Windows.GridEX.InheritableBoolean.True;
			this.grdList.SelectedFormatStyle.BackColor = global::System.Drawing.Color.SteelBlue;
			this.grdList.Size = new global::System.Drawing.Size(605, 381);
			this.grdList.TabIndex = 6;
			this.grdList.TabStop = false;
			this.grdList.VisualStyle = global::Janus.Windows.GridEX.VisualStyle.VS2005;
			this.uiGroupBox3.Controls.Add(this.grdAssignDetail);
			this.uiGroupBox3.Dock = global::System.Windows.Forms.DockStyle.Right;
			this.uiGroupBox3.Location = new global::System.Drawing.Point(611, 0);
			this.uiGroupBox3.Name = "uiGroupBox3";
			this.uiGroupBox3.Size = new global::System.Drawing.Size(397, 401);
			this.uiGroupBox3.TabIndex = 5;
			this.uiGroupBox3.Text = "Chi tiết chỉ định Cận lâm sàng trong nhóm";
			this.grdAssignDetail.BackColor = global::System.Drawing.Color.Silver;
			this.grdAssignDetail.BuiltInTextsData = "<LocalizableData ID=\"LocalizableStrings\" Collection=\"true\"><RecordNavigator>Tổng:|Của</RecordNavigator></LocalizableData>";
			this.grdAssignDetail.ContextMenuStrip = this.contextMenuStrip2;
			gridEXLayout2.LayoutString = componentResourceManager.GetString("grdAssignDetail_DesignTimeLayout.LayoutString");
			this.grdAssignDetail.DesignTimeLayout = gridEXLayout2;
			this.grdAssignDetail.Dock = global::System.Windows.Forms.DockStyle.Fill;
			this.grdAssignDetail.Font = new global::System.Drawing.Font("Arial", 9f);
			this.grdAssignDetail.GroupByBoxVisible = false;
			this.grdAssignDetail.GroupRowFormatStyle.BackColor = global::System.Drawing.Color.White;
			this.grdAssignDetail.GroupRowFormatStyle.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Bold);
			this.grdAssignDetail.GroupRowFormatStyle.FontBold = global::Janus.Windows.GridEX.TriState.True;
			this.grdAssignDetail.GroupRowFormatStyle.ForeColor = global::System.Drawing.Color.Black;
			this.grdAssignDetail.HideSelection = global::Janus.Windows.GridEX.HideSelection.Highlight;
			this.grdAssignDetail.Location = new global::System.Drawing.Point(3, 17);
			this.grdAssignDetail.Name = "grdAssignDetail";
			this.grdAssignDetail.RecordNavigator = true;
			this.grdAssignDetail.RowHeaders = global::Janus.Windows.GridEX.InheritableBoolean.True;
			this.grdAssignDetail.SelectedFormatStyle.BackColor = global::System.Drawing.Color.SteelBlue;
			this.grdAssignDetail.Size = new global::System.Drawing.Size(391, 381);
			this.grdAssignDetail.TabIndex = 9;
			this.grdAssignDetail.TotalRowFormatStyle.BackColor = global::System.Drawing.Color.Silver;
			this.grdAssignDetail.TotalRowFormatStyle.FontBold = global::Janus.Windows.GridEX.TriState.True;
			this.grdAssignDetail.TotalRowPosition = global::Janus.Windows.GridEX.TotalRowPosition.BottomFixed;
			this.grdAssignDetail.VisualStyle = global::Janus.Windows.GridEX.VisualStyle.VS2005;
			this.contextMenuStrip2.Items.AddRange(new global::System.Windows.Forms.ToolStripItem[]
			{
				this.mnuDelete
			});
			this.contextMenuStrip2.Name = "contextMenuStrip1";
			this.contextMenuStrip2.Size = new global::System.Drawing.Size(224, 26);
			this.mnuDelete.Name = "mnuDelete";
			this.mnuDelete.Size = new global::System.Drawing.Size(223, 22);
			this.mnuDelete.Text = "Xóa chỉ định CLS đang chọn";
			this.toolTip1.IsBalloon = true;
			this.toolTip1.ToolTipTitle = "Trợ giúp nhanh:";
			base.AutoScaleMode = global::System.Windows.Forms.AutoScaleMode.None;
			base.ClientSize = new global::System.Drawing.Size(1008, 530);
			base.Controls.Add(this.panel1);
			base.Controls.Add(this.uiStatusBar1);
			base.Controls.Add(this.uiGroupBox1);
			base.Controls.Add(this.toolStrip1);
			this.Font = new global::System.Drawing.Font("Microsoft Sans Serif", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			base.FormBorderStyle = global::System.Windows.Forms.FormBorderStyle.FixedSingle;
			base.KeyPreview = true;
			base.MaximizeBox = false;
			base.MinimizeBox = false;
			base.Name = "frm_quanlynhomchidinh_cls";
			base.ShowIcon = false;
			base.StartPosition = global::System.Windows.Forms.FormStartPosition.CenterScreen;
			this.Text = "Quản lý nhóm chỉ định cận lâm sàng";
			base.WindowState = global::System.Windows.Forms.FormWindowState.Maximized;
			this.toolStrip1.ResumeLayout(false);
			this.toolStrip1.PerformLayout();
			((global::System.ComponentModel.ISupportInitialize)this.uiGroupBox5).EndInit();
			this.uiGroupBox5.ResumeLayout(false);
			this.uiGroupBox5.PerformLayout();
			((global::System.ComponentModel.ISupportInitialize)this.uiGroupBox1).EndInit();
			this.uiGroupBox1.ResumeLayout(false);
			this.uiGroupBox1.PerformLayout();
			((global::System.ComponentModel.ISupportInitialize)this.errorProvider1).EndInit();
			this.panel1.ResumeLayout(false);
			((global::System.ComponentModel.ISupportInitialize)this.uiGroupBox2).EndInit();
			this.uiGroupBox2.ResumeLayout(false);
			((global::System.ComponentModel.ISupportInitialize)this.grdList).EndInit();
			((global::System.ComponentModel.ISupportInitialize)this.uiGroupBox3).EndInit();
			this.uiGroupBox3.ResumeLayout(false);
			((global::System.ComponentModel.ISupportInitialize)this.grdAssignDetail).EndInit();
			this.contextMenuStrip2.ResumeLayout(false);
			base.ResumeLayout(false);
			base.PerformLayout();
		}

		// Token: 0x04001B2B RID: 6955
		private global::System.ComponentModel.IContainer components = null;

		// Token: 0x04001B2C RID: 6956
		private global::Janus.Windows.EditControls.UIGroupBox uiGroupBox1;

		// Token: 0x04001B2D RID: 6957
		private global::System.Windows.Forms.ToolStrip toolStrip1;

		// Token: 0x04001B2E RID: 6958
		private global::System.Windows.Forms.ToolStripButton cmdThemnhom;

		// Token: 0x04001B2F RID: 6959
		private global::System.Windows.Forms.ToolStripButton cmdSuaNhom;

		// Token: 0x04001B30 RID: 6960
		private global::System.Windows.Forms.ToolStripButton cmdXoaNhom;

		// Token: 0x04001B31 RID: 6961
		private global::System.Windows.Forms.ToolStripButton cmdExit;

		// Token: 0x04001B32 RID: 6962
		private global::Janus.Windows.EditControls.UIButton cmdTimKiem;

		// Token: 0x04001B33 RID: 6963
		internal global::System.Windows.Forms.Label label3;

		// Token: 0x04001B34 RID: 6964
		internal global::System.Windows.Forms.Label label4;

		// Token: 0x04001B35 RID: 6965
		private global::Janus.Windows.GridEX.EditControls.MaskedEditBox txtTennhom;

		// Token: 0x04001B36 RID: 6966
		internal global::System.Windows.Forms.Label label2;

		// Token: 0x04001B37 RID: 6967
		private global::Janus.Windows.GridEX.EditControls.MaskedEditBox txtManhom;

		// Token: 0x04001B38 RID: 6968
		private global::Janus.Windows.EditControls.UIGroupBox uiGroupBox5;

		// Token: 0x04001B39 RID: 6969
		private global::Janus.Windows.UI.StatusBar.UIStatusBar uiStatusBar1;

		// Token: 0x04001B3A RID: 6970
		private global::System.Windows.Forms.ErrorProvider errorProvider1;

		// Token: 0x04001B3B RID: 6971
		private global::System.Windows.Forms.Panel panel1;

		// Token: 0x04001B3C RID: 6972
		internal global::System.Windows.Forms.Label label6;

		// Token: 0x04001B3D RID: 6973
		internal global::System.Windows.Forms.Label label5;

		// Token: 0x04001B3E RID: 6974
		private global::Janus.Windows.GridEX.EditControls.EditBox txtTongChiPhi;

		// Token: 0x04001B3F RID: 6975
		private global::System.Windows.Forms.ToolTip toolTip1;

		// Token: 0x04001B40 RID: 6976
		internal global::System.Windows.Forms.Label label1;

		// Token: 0x04001B41 RID: 6977
		private global::Janus.Windows.GridEX.EditControls.MaskedEditBox txtID;

		// Token: 0x04001B42 RID: 6978
		internal global::System.Windows.Forms.Label label7;

		// Token: 0x04001B43 RID: 6979
		private global::VNS.HIS.UCs.AutoCompleteTextbox txtDmucDichvuCLS;

		// Token: 0x04001B44 RID: 6980
		private global::VNS.HIS.UCs.AutoCompleteTextbox_Danhmucchung txtLoainhom;

		// Token: 0x04001B45 RID: 6981
		private global::Janus.Windows.EditControls.UIGroupBox uiGroupBox2;

		// Token: 0x04001B46 RID: 6982
		private global::Janus.Windows.GridEX.GridEX grdList;

		// Token: 0x04001B47 RID: 6983
		private global::Janus.Windows.EditControls.UIGroupBox uiGroupBox3;

		// Token: 0x04001B48 RID: 6984
		private global::Janus.Windows.GridEX.GridEX grdAssignDetail;

		// Token: 0x04001B49 RID: 6985
		private global::System.Windows.Forms.ContextMenuStrip contextMenuStrip2;

		// Token: 0x04001B4A RID: 6986
		private global::System.Windows.Forms.ToolStripMenuItem mnuDelete;
	}
}
