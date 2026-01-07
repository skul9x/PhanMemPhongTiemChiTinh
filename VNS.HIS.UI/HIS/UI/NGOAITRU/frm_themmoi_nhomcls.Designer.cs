namespace VNS.HIS.UI.NGOAITRU
{
	// Token: 0x020000BF RID: 191
	public partial class frm_themmoi_nhomcls : global::System.Windows.Forms.Form
	{
		// Token: 0x0600100E RID: 4110 RVA: 0x001EFB64 File Offset: 0x001EDD64
		protected override void Dispose(bool disposing)
		{
			if (disposing && this.components != null)
			{
				this.components.Dispose();
			}
			base.Dispose(disposing);
		}

		// Token: 0x0600100F RID: 4111 RVA: 0x001EFB9C File Offset: 0x001EDD9C
		private void InitializeComponent()
		{
			this.components = new global::System.ComponentModel.Container();
			global::Janus.Windows.UI.StatusBar.UIStatusBarPanel uistatusBarPanel = new global::Janus.Windows.UI.StatusBar.UIStatusBarPanel();
			global::Janus.Windows.UI.StatusBar.UIStatusBarPanel uistatusBarPanel2 = new global::Janus.Windows.UI.StatusBar.UIStatusBarPanel();
			global::Janus.Windows.UI.StatusBar.UIStatusBarPanel uistatusBarPanel3 = new global::Janus.Windows.UI.StatusBar.UIStatusBarPanel();
			global::Janus.Windows.UI.StatusBar.UIStatusBarPanel uistatusBarPanel4 = new global::Janus.Windows.UI.StatusBar.UIStatusBarPanel();
			global::Janus.Windows.UI.StatusBar.UIStatusBarPanel uistatusBarPanel5 = new global::Janus.Windows.UI.StatusBar.UIStatusBarPanel();
			global::Janus.Windows.UI.StatusBar.UIStatusBarPanel uistatusBarPanel6 = new global::Janus.Windows.UI.StatusBar.UIStatusBarPanel();
			global::System.ComponentModel.ComponentResourceManager componentResourceManager = new global::System.ComponentModel.ComponentResourceManager(typeof(global::VNS.HIS.UI.NGOAITRU.frm_themmoi_nhomcls));
			global::Janus.Windows.GridEX.GridEXLayout gridEXLayout = new global::Janus.Windows.GridEX.GridEXLayout();
			global::Janus.Windows.GridEX.GridEXLayout gridEXLayout2 = new global::Janus.Windows.GridEX.GridEXLayout();
			this.uiStatusBar1 = new global::Janus.Windows.UI.StatusBar.UIStatusBar();
			this.contextMenuStrip1 = new global::System.Windows.Forms.ContextMenuStrip(this.components);
			this.mnuDelete = new global::System.Windows.Forms.ToolStripMenuItem();
			this.uiGroupBox1 = new global::Janus.Windows.EditControls.UIGroupBox();
			this.cmdInPhieuCLS = new global::Janus.Windows.EditControls.UIButton();
			this.cmdDelete = new global::Janus.Windows.EditControls.UIButton();
			this.cmdSave = new global::Janus.Windows.EditControls.UIButton();
			this.cmdExit = new global::Janus.Windows.EditControls.UIButton();
			this.janusSuperTip1 = new global::Janus.Windows.Common.JanusSuperTip(this.components);
			this.errorProvider1 = new global::System.Windows.Forms.ErrorProvider(this.components);
			this.toolTip1 = new global::System.Windows.Forms.ToolTip(this.components);
			this.grbInfor = new global::Janus.Windows.EditControls.UIGroupBox();
			this.label1 = new global::System.Windows.Forms.Label();
			this.txtLoainhom = new global::VNS.HIS.UCs.AutoCompleteTextbox_Danhmucchung();
			this.txtMotathem = new global::Janus.Windows.GridEX.EditControls.EditBox();
			this.label6 = new global::System.Windows.Forms.Label();
			this.txtTennhom = new global::Janus.Windows.GridEX.EditControls.EditBox();
			this.label5 = new global::System.Windows.Forms.Label();
			this.lblMessage = new global::System.Windows.Forms.Label();
			this.rad_TuTuc = new global::Janus.Windows.EditControls.UIRadioButton();
			this.cmdNhom_CLS = new global::System.Windows.Forms.Button();
			this.label13 = new global::System.Windows.Forms.Label();
			this.radTheoDoiTuong = new global::Janus.Windows.EditControls.UIRadioButton();
			this.label12 = new global::System.Windows.Forms.Label();
			this.radTrongGoi = new global::Janus.Windows.EditControls.UIRadioButton();
			this.label3 = new global::System.Windows.Forms.Label();
			this.txtManhom = new global::Janus.Windows.GridEX.EditControls.EditBox();
			this.label2 = new global::System.Windows.Forms.Label();
			this.txtId = new global::Janus.Windows.GridEX.EditControls.EditBox();
			this.pnlQuickSearch = new global::Janus.Windows.EditControls.UIGroupBox();
			this.cmdCauHinh = new global::Janus.Windows.EditControls.UIButton();
			this.cboDichVu = new global::System.Windows.Forms.ComboBox();
			this.label4 = new global::System.Windows.Forms.Label();
			this.chkChiDinhNhanh = new global::Janus.Windows.EditControls.UICheckBox();
			this.label8 = new global::System.Windows.Forms.Label();
			this.txtFilterName = new global::Janus.Windows.GridEX.EditControls.EditBox();
			this.uiGroupBox3 = new global::Janus.Windows.EditControls.UIGroupBox();
			this.grdAssignDetail = new global::Janus.Windows.GridEX.GridEX();
			this.pnlLeft = new global::Janus.Windows.EditControls.UIGroupBox();
			this.grdServiceDetail = new global::Janus.Windows.GridEX.GridEX();
			this.contextMenuStrip1.SuspendLayout();
			((global::System.ComponentModel.ISupportInitialize)this.uiGroupBox1).BeginInit();
			this.uiGroupBox1.SuspendLayout();
			((global::System.ComponentModel.ISupportInitialize)this.errorProvider1).BeginInit();
			((global::System.ComponentModel.ISupportInitialize)this.grbInfor).BeginInit();
			this.grbInfor.SuspendLayout();
			((global::System.ComponentModel.ISupportInitialize)this.pnlQuickSearch).BeginInit();
			this.pnlQuickSearch.SuspendLayout();
			((global::System.ComponentModel.ISupportInitialize)this.uiGroupBox3).BeginInit();
			this.uiGroupBox3.SuspendLayout();
			((global::System.ComponentModel.ISupportInitialize)this.grdAssignDetail).BeginInit();
			((global::System.ComponentModel.ISupportInitialize)this.pnlLeft).BeginInit();
			this.pnlLeft.SuspendLayout();
			((global::System.ComponentModel.ISupportInitialize)this.grdServiceDetail).BeginInit();
			base.SuspendLayout();
			this.uiStatusBar1.Font = new global::System.Drawing.Font("Arial", 9f);
			this.uiStatusBar1.Location = new global::System.Drawing.Point(0, 709);
			this.uiStatusBar1.Name = "uiStatusBar1";
			uistatusBarPanel.AutoSize = global::System.Windows.Forms.StatusBarPanelAutoSize.Contents;
			uistatusBarPanel.BorderColor = global::System.Drawing.Color.Empty;
			uistatusBarPanel.Key = "";
			uistatusBarPanel.ProgressBarValue = 0;
			uistatusBarPanel.Text = "Ctrl+S: Ghi";
			uistatusBarPanel.Width = 74;
			uistatusBarPanel2.AutoSize = global::System.Windows.Forms.StatusBarPanelAutoSize.Contents;
			uistatusBarPanel2.BorderColor = global::System.Drawing.Color.Empty;
			uistatusBarPanel2.Key = "";
			uistatusBarPanel2.ProgressBarValue = 0;
			uistatusBarPanel2.Text = "Ctrl+D: Xóa";
			uistatusBarPanel2.Width = 77;
			uistatusBarPanel3.AutoSize = global::System.Windows.Forms.StatusBarPanelAutoSize.Contents;
			uistatusBarPanel3.BorderColor = global::System.Drawing.Color.Empty;
			uistatusBarPanel3.Key = "";
			uistatusBarPanel3.ProgressBarValue = 0;
			uistatusBarPanel3.Text = "F4: in phiếu";
			uistatusBarPanel3.Width = 79;
			uistatusBarPanel4.AutoSize = global::System.Windows.Forms.StatusBarPanelAutoSize.Contents;
			uistatusBarPanel4.BorderColor = global::System.Drawing.Color.Empty;
			uistatusBarPanel4.Key = "";
			uistatusBarPanel4.ProgressBarValue = 0;
			uistatusBarPanel4.Text = "F2: Lọc nhanh";
			uistatusBarPanel4.Width = 93;
			uistatusBarPanel5.AutoSize = global::System.Windows.Forms.StatusBarPanelAutoSize.Contents;
			uistatusBarPanel5.BorderColor = global::System.Drawing.Color.Empty;
			uistatusBarPanel5.Key = "";
			uistatusBarPanel5.ProgressBarValue = 0;
			uistatusBarPanel5.Text = "Esc:Thoát ";
			uistatusBarPanel5.Width = 73;
			uistatusBarPanel6.AutoSize = global::System.Windows.Forms.StatusBarPanelAutoSize.Contents;
			uistatusBarPanel6.BorderColor = global::System.Drawing.Color.Empty;
			uistatusBarPanel6.FormatStyle.FontBold = global::Janus.Windows.UI.TriState.True;
			uistatusBarPanel6.Key = "lblStatus";
			uistatusBarPanel6.ProgressBarValue = 0;
			uistatusBarPanel6.Text = "Msg";
			uistatusBarPanel6.Width = 39;
			this.uiStatusBar1.Panels.AddRange(new global::Janus.Windows.UI.StatusBar.UIStatusBarPanel[]
			{
				uistatusBarPanel,
				uistatusBarPanel2,
				uistatusBarPanel3,
				uistatusBarPanel4,
				uistatusBarPanel5,
				uistatusBarPanel6
			});
			this.uiStatusBar1.Size = new global::System.Drawing.Size(1014, 27);
			this.uiStatusBar1.TabIndex = 6;
			this.uiStatusBar1.TabStop = false;
			this.uiStatusBar1.VisualStyle = global::Janus.Windows.UI.VisualStyle.OfficeXP;
			this.contextMenuStrip1.Items.AddRange(new global::System.Windows.Forms.ToolStripItem[]
			{
				this.mnuDelete
			});
			this.contextMenuStrip1.Name = "contextMenuStrip1";
			this.contextMenuStrip1.Size = new global::System.Drawing.Size(224, 26);
			this.mnuDelete.Name = "mnuDelete";
			this.mnuDelete.Size = new global::System.Drawing.Size(223, 22);
			this.mnuDelete.Text = "Xóa chỉ định CLS đang chọn";
			this.uiGroupBox1.Controls.Add(this.cmdInPhieuCLS);
			this.uiGroupBox1.Controls.Add(this.cmdDelete);
			this.uiGroupBox1.Controls.Add(this.cmdSave);
			this.uiGroupBox1.Controls.Add(this.cmdExit);
			this.uiGroupBox1.Dock = global::System.Windows.Forms.DockStyle.Bottom;
			this.uiGroupBox1.Font = new global::System.Drawing.Font("Microsoft Sans Serif", 8.25f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.uiGroupBox1.ForeColor = global::System.Drawing.Color.Black;
			this.uiGroupBox1.FrameStyle = global::Janus.Windows.EditControls.FrameStyle.Top;
			this.uiGroupBox1.Location = new global::System.Drawing.Point(0, 654);
			this.uiGroupBox1.Name = "uiGroupBox1";
			this.uiGroupBox1.Size = new global::System.Drawing.Size(1014, 55);
			this.uiGroupBox1.TabIndex = 4;
			this.cmdInPhieuCLS.Anchor = (global::System.Windows.Forms.AnchorStyles.Bottom | global::System.Windows.Forms.AnchorStyles.Right);
			this.cmdInPhieuCLS.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.cmdInPhieuCLS.Image = (global::System.Drawing.Image)componentResourceManager.GetObject("cmdInPhieuCLS.Image");
			this.cmdInPhieuCLS.ImageSize = new global::System.Drawing.Size(20, 20);
			this.cmdInPhieuCLS.Location = new global::System.Drawing.Point(596, 16);
			this.cmdInPhieuCLS.Name = "cmdInPhieuCLS";
			this.cmdInPhieuCLS.Size = new global::System.Drawing.Size(100, 30);
			this.cmdInPhieuCLS.TabIndex = 12;
			this.cmdInPhieuCLS.Text = "In (F4)";
			this.cmdInPhieuCLS.ToolTipText = "Lưu lại thông tin trên lưới thông tin dịch vụ";
			this.cmdDelete.Anchor = (global::System.Windows.Forms.AnchorStyles.Bottom | global::System.Windows.Forms.AnchorStyles.Right);
			this.cmdDelete.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.cmdDelete.Image = (global::System.Drawing.Image)componentResourceManager.GetObject("cmdDelete.Image");
			this.cmdDelete.ImageSize = new global::System.Drawing.Size(20, 20);
			this.cmdDelete.Location = new global::System.Drawing.Point(702, 16);
			this.cmdDelete.Name = "cmdDelete";
			this.cmdDelete.Size = new global::System.Drawing.Size(100, 30);
			this.cmdDelete.TabIndex = 11;
			this.cmdDelete.Text = "Xóa";
			this.cmdDelete.ToolTipText = "Xóa chi tiết dịch vụ cận lâm sàng đang được đánh dấu chọn";
			this.cmdSave.Anchor = (global::System.Windows.Forms.AnchorStyles.Bottom | global::System.Windows.Forms.AnchorStyles.Right);
			this.cmdSave.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.cmdSave.Image = (global::System.Drawing.Image)componentResourceManager.GetObject("cmdSave.Image");
			this.cmdSave.ImageSize = new global::System.Drawing.Size(20, 20);
			this.cmdSave.Location = new global::System.Drawing.Point(805, 16);
			this.cmdSave.Name = "cmdSave";
			this.cmdSave.Size = new global::System.Drawing.Size(100, 30);
			this.cmdSave.TabIndex = 10;
			this.cmdSave.Text = "Ghi(Ctrl+S)";
			this.cmdSave.ToolTipText = "Lưu lại thông tin trên lưới thông tin dịch vụ";
			this.cmdExit.Anchor = (global::System.Windows.Forms.AnchorStyles.Bottom | global::System.Windows.Forms.AnchorStyles.Right);
			this.cmdExit.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.cmdExit.Image = (global::System.Drawing.Image)componentResourceManager.GetObject("cmdExit.Image");
			this.cmdExit.ImageSize = new global::System.Drawing.Size(24, 24);
			this.cmdExit.Location = new global::System.Drawing.Point(911, 16);
			this.cmdExit.Name = "cmdExit";
			this.cmdExit.Size = new global::System.Drawing.Size(100, 30);
			this.cmdExit.TabIndex = 13;
			this.cmdExit.Text = "Thoát(Esc)";
			this.cmdExit.ToolTipText = "Thoát Form hiện tại";
			this.janusSuperTip1.AutoPopDelay = 2000;
			this.janusSuperTip1.ImageList = null;
			this.errorProvider1.BlinkStyle = global::System.Windows.Forms.ErrorBlinkStyle.AlwaysBlink;
			this.errorProvider1.ContainerControl = this;
			this.toolTip1.IsBalloon = true;
			this.toolTip1.ToolTipTitle = "Trợ giúp";
			this.grbInfor.BackColor = global::System.Drawing.SystemColors.Control;
			this.grbInfor.Controls.Add(this.label1);
			this.grbInfor.Controls.Add(this.txtLoainhom);
			this.grbInfor.Controls.Add(this.txtMotathem);
			this.grbInfor.Controls.Add(this.label6);
			this.grbInfor.Controls.Add(this.txtTennhom);
			this.grbInfor.Controls.Add(this.label5);
			this.grbInfor.Controls.Add(this.lblMessage);
			this.grbInfor.Controls.Add(this.rad_TuTuc);
			this.grbInfor.Controls.Add(this.cmdNhom_CLS);
			this.grbInfor.Controls.Add(this.label13);
			this.grbInfor.Controls.Add(this.radTheoDoiTuong);
			this.grbInfor.Controls.Add(this.label12);
			this.grbInfor.Controls.Add(this.radTrongGoi);
			this.grbInfor.Controls.Add(this.label3);
			this.grbInfor.Controls.Add(this.txtManhom);
			this.grbInfor.Controls.Add(this.label2);
			this.grbInfor.Controls.Add(this.txtId);
			this.grbInfor.Dock = global::System.Windows.Forms.DockStyle.Top;
			this.grbInfor.FrameStyle = global::Janus.Windows.EditControls.FrameStyle.Top;
			this.grbInfor.Location = new global::System.Drawing.Point(0, 0);
			this.grbInfor.Name = "grbInfor";
			this.grbInfor.Size = new global::System.Drawing.Size(1014, 76);
			this.grbInfor.TabIndex = 0;
			this.grbInfor.Text = "Thông tin nhóm chỉ định CLS";
			this.label1.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.label1.ForeColor = global::System.Drawing.Color.Red;
			this.label1.Location = new global::System.Drawing.Point(11, 53);
			this.label1.Name = "label1";
			this.label1.Size = new global::System.Drawing.Size(82, 17);
			this.label1.TabIndex = 513;
			this.label1.Text = "Loại nhóm";
			this.label1.TextAlign = global::System.Drawing.ContentAlignment.MiddleRight;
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
			this.txtLoainhom.Location = new global::System.Drawing.Point(99, 51);
			this.txtLoainhom.MaxHeight = 150;
			this.txtLoainhom.MinTypedCharacters = 2;
			this.txtLoainhom.MyCode = "-1";
			this.txtLoainhom.MyID = "-1";
			this.txtLoainhom.Name = "txtLoainhom";
			this.txtLoainhom.RaiseEvent = false;
			this.txtLoainhom.RaiseEventEnter = false;
			this.txtLoainhom.RaiseEventEnterWhenEmpty = false;
			this.txtLoainhom.SelectedIndex = -1;
			this.txtLoainhom.Size = new global::System.Drawing.Size(299, 21);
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
			this.txtMotathem.Anchor = (global::System.Windows.Forms.AnchorStyles.Top | global::System.Windows.Forms.AnchorStyles.Left | global::System.Windows.Forms.AnchorStyles.Right);
			this.txtMotathem.BorderStyle = global::Janus.Windows.GridEX.BorderStyle.Flat;
			this.txtMotathem.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.txtMotathem.Location = new global::System.Drawing.Point(505, 49);
			this.txtMotathem.Name = "txtMotathem";
			this.txtMotathem.Size = new global::System.Drawing.Size(487, 21);
			this.txtMotathem.TabIndex = 4;
			this.label6.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.label6.Location = new global::System.Drawing.Point(404, 53);
			this.label6.Name = "label6";
			this.label6.Size = new global::System.Drawing.Size(95, 17);
			this.label6.TabIndex = 511;
			this.label6.Text = "Mô tả thêm:";
			this.label6.TextAlign = global::System.Drawing.ContentAlignment.MiddleRight;
			this.txtTennhom.Anchor = (global::System.Windows.Forms.AnchorStyles.Top | global::System.Windows.Forms.AnchorStyles.Left | global::System.Windows.Forms.AnchorStyles.Right);
			this.txtTennhom.BorderStyle = global::Janus.Windows.GridEX.BorderStyle.Flat;
			this.txtTennhom.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.txtTennhom.Location = new global::System.Drawing.Point(505, 22);
			this.txtTennhom.Name = "txtTennhom";
			this.txtTennhom.Size = new global::System.Drawing.Size(487, 21);
			this.txtTennhom.TabIndex = 2;
			this.label5.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.label5.ForeColor = global::System.Drawing.Color.Red;
			this.label5.Location = new global::System.Drawing.Point(404, 24);
			this.label5.Name = "label5";
			this.label5.Size = new global::System.Drawing.Size(95, 21);
			this.label5.TabIndex = 509;
			this.label5.Text = "Tên nhóm";
			this.label5.TextAlign = global::System.Drawing.ContentAlignment.MiddleRight;
			this.lblMessage.AutoSize = true;
			this.lblMessage.Location = new global::System.Drawing.Point(847, 110);
			this.lblMessage.Name = "lblMessage";
			this.lblMessage.Size = new global::System.Drawing.Size(41, 15);
			this.lblMessage.TabIndex = 507;
			this.lblMessage.Text = "label5";
			this.lblMessage.Visible = false;
			this.rad_TuTuc.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.rad_TuTuc.Location = new global::System.Drawing.Point(870, 78);
			this.rad_TuTuc.Name = "rad_TuTuc";
			this.rad_TuTuc.Size = new global::System.Drawing.Size(20, 27);
			this.rad_TuTuc.TabIndex = 14;
			this.rad_TuTuc.Text = "&Tự túc";
			this.rad_TuTuc.Visible = false;
			this.cmdNhom_CLS.BackColor = global::System.Drawing.Color.FromArgb(0, 192, 192);
			this.cmdNhom_CLS.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.cmdNhom_CLS.Image = (global::System.Drawing.Image)componentResourceManager.GetObject("cmdNhom_CLS.Image");
			this.cmdNhom_CLS.ImageAlign = global::System.Drawing.ContentAlignment.MiddleLeft;
			this.cmdNhom_CLS.Location = new global::System.Drawing.Point(951, 78);
			this.cmdNhom_CLS.Name = "cmdNhom_CLS";
			this.cmdNhom_CLS.Size = new global::System.Drawing.Size(39, 33);
			this.cmdNhom_CLS.TabIndex = 14;
			this.cmdNhom_CLS.Text = "&Nhóm CLS";
			this.cmdNhom_CLS.UseVisualStyleBackColor = false;
			this.cmdNhom_CLS.Visible = false;
			this.label13.Location = new global::System.Drawing.Point(1007, 62);
			this.label13.Name = "label13";
			this.label13.Size = new global::System.Drawing.Size(12, 17);
			this.label13.TabIndex = 504;
			this.label13.Text = "&Đã thực hiện";
			this.label13.Visible = false;
			this.radTheoDoiTuong.Checked = true;
			this.radTheoDoiTuong.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.radTheoDoiTuong.Location = new global::System.Drawing.Point(837, 80);
			this.radTheoDoiTuong.Name = "radTheoDoiTuong";
			this.radTheoDoiTuong.Size = new global::System.Drawing.Size(26, 27);
			this.radTheoDoiTuong.TabIndex = 13;
			this.radTheoDoiTuong.TabStop = true;
			this.radTheoDoiTuong.Text = "&Theo đối tượng";
			this.radTheoDoiTuong.Visible = false;
			this.label12.Location = new global::System.Drawing.Point(913, 62);
			this.label12.Name = "label12";
			this.label12.Size = new global::System.Drawing.Size(12, 17);
			this.label12.TabIndex = 502;
			this.label12.Text = "&Tự túc";
			this.label12.Visible = false;
			this.radTrongGoi.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.radTrongGoi.Location = new global::System.Drawing.Point(903, 78);
			this.radTrongGoi.Name = "radTrongGoi";
			this.radTrongGoi.Size = new global::System.Drawing.Size(12, 27);
			this.radTrongGoi.TabIndex = 12;
			this.radTrongGoi.Text = "&Trong gói";
			this.radTrongGoi.Visible = false;
			this.label3.AutoSize = true;
			this.label3.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.label3.ForeColor = global::System.Drawing.Color.Red;
			this.label3.Location = new global::System.Drawing.Point(185, 28);
			this.label3.Name = "label3";
			this.label3.Size = new global::System.Drawing.Size(58, 15);
			this.label3.TabIndex = 3;
			this.label3.Text = "Mã nhóm";
			this.txtManhom.BorderStyle = global::Janus.Windows.GridEX.BorderStyle.Flat;
			this.txtManhom.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.txtManhom.Location = new global::System.Drawing.Point(248, 24);
			this.txtManhom.Name = "txtManhom";
			this.txtManhom.Size = new global::System.Drawing.Size(150, 21);
			this.txtManhom.TabIndex = 1;
			this.label2.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.label2.ForeColor = global::System.Drawing.Color.Red;
			this.label2.Location = new global::System.Drawing.Point(11, 25);
			this.label2.Name = "label2";
			this.label2.Size = new global::System.Drawing.Size(82, 17);
			this.label2.TabIndex = 1;
			this.label2.Text = "ID nhóm";
			this.label2.TextAlign = global::System.Drawing.ContentAlignment.MiddleRight;
			this.txtId.BorderStyle = global::Janus.Windows.GridEX.BorderStyle.Flat;
			this.txtId.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.txtId.Location = new global::System.Drawing.Point(99, 24);
			this.txtId.Name = "txtId";
			this.txtId.ReadOnly = true;
			this.txtId.Size = new global::System.Drawing.Size(80, 21);
			this.txtId.TabIndex = 0;
			this.txtId.TabStop = false;
			this.pnlQuickSearch.Controls.Add(this.cmdCauHinh);
			this.pnlQuickSearch.Controls.Add(this.cboDichVu);
			this.pnlQuickSearch.Controls.Add(this.label4);
			this.pnlQuickSearch.Controls.Add(this.chkChiDinhNhanh);
			this.pnlQuickSearch.Controls.Add(this.label8);
			this.pnlQuickSearch.Controls.Add(this.txtFilterName);
			this.pnlQuickSearch.Dock = global::System.Windows.Forms.DockStyle.Top;
			this.pnlQuickSearch.FrameStyle = global::Janus.Windows.EditControls.FrameStyle.Top;
			this.pnlQuickSearch.Location = new global::System.Drawing.Point(0, 76);
			this.pnlQuickSearch.Name = "pnlQuickSearch";
			this.pnlQuickSearch.Size = new global::System.Drawing.Size(1014, 87);
			this.pnlQuickSearch.TabIndex = 1;
			this.pnlQuickSearch.Text = "Lọc chỉ định CLS";
			this.cmdCauHinh.Anchor = (global::System.Windows.Forms.AnchorStyles.Top | global::System.Windows.Forms.AnchorStyles.Right);
			this.cmdCauHinh.Image = (global::System.Drawing.Image)componentResourceManager.GetObject("cmdCauHinh.Image");
			this.cmdCauHinh.Location = new global::System.Drawing.Point(941, 49);
			this.cmdCauHinh.Name = "cmdCauHinh";
			this.cmdCauHinh.Size = new global::System.Drawing.Size(51, 27);
			this.cmdCauHinh.TabIndex = 510;
			this.cboDichVu.FormattingEnabled = true;
			this.cboDichVu.Location = new global::System.Drawing.Point(99, 23);
			this.cboDichVu.Name = "cboDichVu";
			this.cboDichVu.Size = new global::System.Drawing.Size(396, 23);
			this.cboDichVu.TabIndex = 5;
			this.label4.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.label4.Location = new global::System.Drawing.Point(9, 59);
			this.label4.Name = "label4";
			this.label4.Size = new global::System.Drawing.Size(84, 17);
			this.label4.TabIndex = 509;
			this.label4.Text = "Gõ nhanh:";
			this.label4.TextAlign = global::System.Drawing.ContentAlignment.MiddleRight;
			this.chkChiDinhNhanh.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.chkChiDinhNhanh.Location = new global::System.Drawing.Point(501, 52);
			this.chkChiDinhNhanh.Name = "chkChiDinhNhanh";
			this.chkChiDinhNhanh.Size = new global::System.Drawing.Size(240, 27);
			this.chkChiDinhNhanh.TabIndex = 7;
			this.chkChiDinhNhanh.TabStop = false;
			this.chkChiDinhNhanh.Text = "Thêm ngay dịch vụ sau khi chọn?";
			this.label8.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.label8.Location = new global::System.Drawing.Point(9, 25);
			this.label8.Name = "label8";
			this.label8.Size = new global::System.Drawing.Size(84, 17);
			this.label8.TabIndex = 507;
			this.label8.Text = "Loại dịch vụ:";
			this.label8.TextAlign = global::System.Drawing.ContentAlignment.MiddleRight;
			this.txtFilterName.BackColor = global::System.Drawing.Color.White;
			this.txtFilterName.BorderStyle = global::Janus.Windows.GridEX.BorderStyle.Flat;
			this.txtFilterName.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Bold, global::System.Drawing.GraphicsUnit.Point, 0);
			this.txtFilterName.Location = new global::System.Drawing.Point(99, 55);
			this.txtFilterName.Name = "txtFilterName";
			this.txtFilterName.Size = new global::System.Drawing.Size(396, 21);
			this.txtFilterName.TabIndex = 6;
			this.uiGroupBox3.Controls.Add(this.grdAssignDetail);
			this.uiGroupBox3.Dock = global::System.Windows.Forms.DockStyle.Right;
			this.uiGroupBox3.Location = new global::System.Drawing.Point(542, 163);
			this.uiGroupBox3.Name = "uiGroupBox3";
			this.uiGroupBox3.Size = new global::System.Drawing.Size(472, 491);
			this.uiGroupBox3.TabIndex = 2;
			this.uiGroupBox3.Text = "Chi tiết chỉ định Cận lâm sàng trong nhóm";
			this.grdAssignDetail.BackColor = global::System.Drawing.Color.Silver;
			this.grdAssignDetail.BuiltInTextsData = "<LocalizableData ID=\"LocalizableStrings\" Collection=\"true\"><RecordNavigator>Tổng:|Của</RecordNavigator></LocalizableData>";
			this.grdAssignDetail.ContextMenuStrip = this.contextMenuStrip1;
			gridEXLayout.LayoutString = componentResourceManager.GetString("grdAssignDetail_DesignTimeLayout.LayoutString");
			this.grdAssignDetail.DesignTimeLayout = gridEXLayout;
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
			this.grdAssignDetail.Size = new global::System.Drawing.Size(466, 471);
			this.grdAssignDetail.TabIndex = 9;
			this.grdAssignDetail.TotalRowFormatStyle.BackColor = global::System.Drawing.Color.Silver;
			this.grdAssignDetail.TotalRowFormatStyle.FontBold = global::Janus.Windows.GridEX.TriState.True;
			this.grdAssignDetail.TotalRowPosition = global::Janus.Windows.GridEX.TotalRowPosition.BottomFixed;
			this.grdAssignDetail.VisualStyle = global::Janus.Windows.GridEX.VisualStyle.VS2005;
			this.pnlLeft.Controls.Add(this.grdServiceDetail);
			this.pnlLeft.Dock = global::System.Windows.Forms.DockStyle.Fill;
			this.pnlLeft.Location = new global::System.Drawing.Point(0, 163);
			this.pnlLeft.Name = "pnlLeft";
			this.pnlLeft.Size = new global::System.Drawing.Size(542, 491);
			this.pnlLeft.TabIndex = 3;
			this.pnlLeft.Text = "Danh sách dịch vụ CLS có trong hệ thống";
			this.grdServiceDetail.BackColor = global::System.Drawing.Color.Silver;
			this.grdServiceDetail.DefaultFilterRowComparison = global::Janus.Windows.GridEX.FilterConditionOperator.Contains;
			gridEXLayout2.LayoutString = componentResourceManager.GetString("grdServiceDetail_DesignTimeLayout.LayoutString");
			this.grdServiceDetail.DesignTimeLayout = gridEXLayout2;
			this.grdServiceDetail.Dock = global::System.Windows.Forms.DockStyle.Fill;
			this.grdServiceDetail.DynamicFiltering = true;
			this.grdServiceDetail.FilterRowUpdateMode = global::Janus.Windows.GridEX.FilterRowUpdateMode.WhenValueChanges;
			this.grdServiceDetail.FocusCellFormatStyle.BackColor = global::System.Drawing.Color.LightCyan;
			this.grdServiceDetail.FocusCellFormatStyle.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Bold);
			this.grdServiceDetail.FocusCellFormatStyle.FontBold = global::Janus.Windows.GridEX.TriState.True;
			this.grdServiceDetail.Font = new global::System.Drawing.Font("Arial", 9f);
			this.grdServiceDetail.GroupByBoxVisible = false;
			this.grdServiceDetail.GroupRowFormatStyle.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Bold);
			this.grdServiceDetail.GroupRowFormatStyle.FontBold = global::Janus.Windows.GridEX.TriState.True;
			this.grdServiceDetail.GroupRowFormatStyle.ForeColor = global::System.Drawing.Color.Black;
			this.grdServiceDetail.HideSelection = global::Janus.Windows.GridEX.HideSelection.Highlight;
			this.grdServiceDetail.Location = new global::System.Drawing.Point(3, 17);
			this.grdServiceDetail.Name = "grdServiceDetail";
			this.grdServiceDetail.RecordNavigator = true;
			this.grdServiceDetail.RowHeaders = global::Janus.Windows.GridEX.InheritableBoolean.True;
			this.grdServiceDetail.SelectedFormatStyle.BackColor = global::System.Drawing.Color.SteelBlue;
			this.grdServiceDetail.Size = new global::System.Drawing.Size(536, 471);
			this.grdServiceDetail.TabIndex = 8;
			this.grdServiceDetail.TableSpacing = 0;
			this.grdServiceDetail.TotalRowPosition = global::Janus.Windows.GridEX.TotalRowPosition.BottomFixed;
			this.grdServiceDetail.UseGroupRowSelector = true;
			this.grdServiceDetail.VisualStyle = global::Janus.Windows.GridEX.VisualStyle.VS2005;
			base.AutoScaleMode = global::System.Windows.Forms.AutoScaleMode.None;
			base.ClientSize = new global::System.Drawing.Size(1014, 736);
			base.Controls.Add(this.pnlLeft);
			base.Controls.Add(this.uiGroupBox3);
			base.Controls.Add(this.pnlQuickSearch);
			base.Controls.Add(this.grbInfor);
			base.Controls.Add(this.uiGroupBox1);
			base.Controls.Add(this.uiStatusBar1);
			this.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			base.FormBorderStyle = global::System.Windows.Forms.FormBorderStyle.FixedSingle;
			base.KeyPreview = true;
			base.Name = "frm_themmoi_nhomcls";
			base.ShowIcon = false;
			base.StartPosition = global::System.Windows.Forms.FormStartPosition.CenterScreen;
			this.Text = "Thêm mới/Cập nhật nhóm cận lâm sàng";
			this.contextMenuStrip1.ResumeLayout(false);
			((global::System.ComponentModel.ISupportInitialize)this.uiGroupBox1).EndInit();
			this.uiGroupBox1.ResumeLayout(false);
			((global::System.ComponentModel.ISupportInitialize)this.errorProvider1).EndInit();
			((global::System.ComponentModel.ISupportInitialize)this.grbInfor).EndInit();
			this.grbInfor.ResumeLayout(false);
			this.grbInfor.PerformLayout();
			((global::System.ComponentModel.ISupportInitialize)this.pnlQuickSearch).EndInit();
			this.pnlQuickSearch.ResumeLayout(false);
			this.pnlQuickSearch.PerformLayout();
			((global::System.ComponentModel.ISupportInitialize)this.uiGroupBox3).EndInit();
			this.uiGroupBox3.ResumeLayout(false);
			((global::System.ComponentModel.ISupportInitialize)this.grdAssignDetail).EndInit();
			((global::System.ComponentModel.ISupportInitialize)this.pnlLeft).EndInit();
			this.pnlLeft.ResumeLayout(false);
			((global::System.ComponentModel.ISupportInitialize)this.grdServiceDetail).EndInit();
			base.ResumeLayout(false);
		}

		// Token: 0x04001AF4 RID: 6900
		private global::System.ComponentModel.IContainer components = null;

		// Token: 0x04001AF5 RID: 6901
		private global::Janus.Windows.UI.StatusBar.UIStatusBar uiStatusBar1;

		// Token: 0x04001AF6 RID: 6902
		private global::Janus.Windows.EditControls.UIGroupBox uiGroupBox1;

		// Token: 0x04001AF7 RID: 6903
		private global::Janus.Windows.EditControls.UIButton cmdSave;

		// Token: 0x04001AF8 RID: 6904
		private global::Janus.Windows.EditControls.UIButton cmdExit;

		// Token: 0x04001AF9 RID: 6905
		private global::Janus.Windows.EditControls.UIButton cmdDelete;

		// Token: 0x04001AFA RID: 6906
		private global::Janus.Windows.Common.JanusSuperTip janusSuperTip1;

		// Token: 0x04001AFB RID: 6907
		private global::System.Windows.Forms.ErrorProvider errorProvider1;

		// Token: 0x04001AFC RID: 6908
		private global::System.Windows.Forms.ContextMenuStrip contextMenuStrip1;

		// Token: 0x04001AFD RID: 6909
		private global::System.Windows.Forms.ToolStripMenuItem mnuDelete;

		// Token: 0x04001AFE RID: 6910
		private global::Janus.Windows.EditControls.UIButton cmdInPhieuCLS;

		// Token: 0x04001AFF RID: 6911
		private global::System.Windows.Forms.ToolTip toolTip1;

		// Token: 0x04001B00 RID: 6912
		private global::Janus.Windows.EditControls.UIGroupBox pnlLeft;

		// Token: 0x04001B01 RID: 6913
		private global::Janus.Windows.GridEX.GridEX grdServiceDetail;

		// Token: 0x04001B02 RID: 6914
		private global::Janus.Windows.EditControls.UIGroupBox uiGroupBox3;

		// Token: 0x04001B03 RID: 6915
		private global::Janus.Windows.GridEX.GridEX grdAssignDetail;

		// Token: 0x04001B04 RID: 6916
		private global::Janus.Windows.EditControls.UIGroupBox pnlQuickSearch;

		// Token: 0x04001B05 RID: 6917
		private global::System.Windows.Forms.ComboBox cboDichVu;

		// Token: 0x04001B06 RID: 6918
		private global::System.Windows.Forms.Label label4;

		// Token: 0x04001B07 RID: 6919
		private global::Janus.Windows.EditControls.UICheckBox chkChiDinhNhanh;

		// Token: 0x04001B08 RID: 6920
		private global::System.Windows.Forms.Label label8;

		// Token: 0x04001B09 RID: 6921
		private global::Janus.Windows.GridEX.EditControls.EditBox txtFilterName;

		// Token: 0x04001B0A RID: 6922
		private global::Janus.Windows.EditControls.UIGroupBox grbInfor;

		// Token: 0x04001B0B RID: 6923
		private global::System.Windows.Forms.Label label1;

		// Token: 0x04001B0C RID: 6924
		private global::VNS.HIS.UCs.AutoCompleteTextbox_Danhmucchung txtLoainhom;

		// Token: 0x04001B0D RID: 6925
		private global::Janus.Windows.GridEX.EditControls.EditBox txtMotathem;

		// Token: 0x04001B0E RID: 6926
		private global::System.Windows.Forms.Label label6;

		// Token: 0x04001B0F RID: 6927
		private global::Janus.Windows.GridEX.EditControls.EditBox txtTennhom;

		// Token: 0x04001B10 RID: 6928
		internal global::System.Windows.Forms.Label label5;

		// Token: 0x04001B11 RID: 6929
		private global::System.Windows.Forms.Label lblMessage;

		// Token: 0x04001B12 RID: 6930
		internal global::Janus.Windows.EditControls.UIRadioButton rad_TuTuc;

		// Token: 0x04001B13 RID: 6931
		private global::System.Windows.Forms.Button cmdNhom_CLS;

		// Token: 0x04001B14 RID: 6932
		private global::System.Windows.Forms.Label label13;

		// Token: 0x04001B15 RID: 6933
		private global::Janus.Windows.EditControls.UIRadioButton radTheoDoiTuong;

		// Token: 0x04001B16 RID: 6934
		private global::System.Windows.Forms.Label label12;

		// Token: 0x04001B17 RID: 6935
		private global::Janus.Windows.EditControls.UIRadioButton radTrongGoi;

		// Token: 0x04001B18 RID: 6936
		private global::System.Windows.Forms.Label label3;

		// Token: 0x04001B19 RID: 6937
		private global::Janus.Windows.GridEX.EditControls.EditBox txtManhom;

		// Token: 0x04001B1A RID: 6938
		private global::System.Windows.Forms.Label label2;

		// Token: 0x04001B1B RID: 6939
		public global::Janus.Windows.GridEX.EditControls.EditBox txtId;

		// Token: 0x04001B1C RID: 6940
		private global::Janus.Windows.EditControls.UIButton cmdCauHinh;
	}
}
