namespace VNS.HIS.UI.NGOAITRU
{
	// Token: 0x0200006E RID: 110
	public partial class frm_themmoi_donthuocmau : global::System.Windows.Forms.Form
	{
		// Token: 0x060007A7 RID: 1959 RVA: 0x0010459C File Offset: 0x0010279C
		protected override void Dispose(bool disposing)
		{
			if (disposing && this.components != null)
			{
				this.components.Dispose();
			}
			base.Dispose(disposing);
		}

		// Token: 0x060007A8 RID: 1960 RVA: 0x001045D4 File Offset: 0x001027D4
		private void InitializeComponent()
		{
			this.components = new global::System.ComponentModel.Container();
			global::Janus.Windows.UI.StatusBar.UIStatusBarPanel uistatusBarPanel = new global::Janus.Windows.UI.StatusBar.UIStatusBarPanel();
			global::Janus.Windows.UI.StatusBar.UIStatusBarPanel uistatusBarPanel2 = new global::Janus.Windows.UI.StatusBar.UIStatusBarPanel();
			global::Janus.Windows.UI.StatusBar.UIStatusBarPanel uistatusBarPanel3 = new global::Janus.Windows.UI.StatusBar.UIStatusBarPanel();
			global::Janus.Windows.UI.StatusBar.UIStatusBarPanel uistatusBarPanel4 = new global::Janus.Windows.UI.StatusBar.UIStatusBarPanel();
			global::Janus.Windows.UI.StatusBar.UIStatusBarPanel uistatusBarPanel5 = new global::Janus.Windows.UI.StatusBar.UIStatusBarPanel();
			global::Janus.Windows.UI.StatusBar.UIStatusBarPanel uistatusBarPanel6 = new global::Janus.Windows.UI.StatusBar.UIStatusBarPanel();
			global::System.ComponentModel.ComponentResourceManager componentResourceManager = new global::System.ComponentModel.ComponentResourceManager(typeof(global::VNS.HIS.UI.NGOAITRU.frm_themmoi_donthuocmau));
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
			this.txtidloaithuoc = new global::Janus.Windows.GridEX.EditControls.EditBox();
			this.txtDonViTinh = new global::Janus.Windows.GridEX.EditControls.EditBox();
			this.txtDrug_ID = new global::Janus.Windows.GridEX.EditControls.EditBox();
			this.cmdAddDetail = new global::Janus.Windows.EditControls.UIButton();
			this.label14 = new global::System.Windows.Forms.Label();
			this.txtChiDanDungThuoc = new global::Janus.Windows.GridEX.EditControls.EditBox();
			this.label11 = new global::System.Windows.Forms.Label();
			this.label10 = new global::System.Windows.Forms.Label();
			this.label9 = new global::System.Windows.Forms.Label();
			this.label7 = new global::System.Windows.Forms.Label();
			this.txtSoluong = new global::MaskedTextBox.MaskedTextBox();
			this.txtCachDung = new global::VNS.HIS.UCs.AutoCompleteTextbox_Danhmucchung();
			this.txtsolandung = new global::Janus.Windows.GridEX.EditControls.EditBox();
			this.txtsoluongdung = new global::Janus.Windows.GridEX.EditControls.EditBox();
			this.label4 = new global::System.Windows.Forms.Label();
			this.txtDrugName = new global::VNS.HIS.UCs.AutoCompleteTextbox_Thuoc();
			this.cmdCauHinh = new global::Janus.Windows.EditControls.UIButton();
			this.cboDichVu = new global::System.Windows.Forms.ComboBox();
			this.chkChiDinhNhanh = new global::Janus.Windows.EditControls.UICheckBox();
			this.label8 = new global::System.Windows.Forms.Label();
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
			this.uiStatusBar1.VisualStyle = global::Janus.Windows.UI.VisualStyle.Office2007;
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
			this.cmdInPhieuCLS.Visible = false;
			this.cmdInPhieuCLS.VisualStyle = global::Janus.Windows.UI.VisualStyle.Office2007;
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
			this.cmdDelete.VisualStyle = global::Janus.Windows.UI.VisualStyle.Office2007;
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
			this.cmdSave.VisualStyle = global::Janus.Windows.UI.VisualStyle.Office2007;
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
			this.cmdExit.VisualStyle = global::Janus.Windows.UI.VisualStyle.Office2007;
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
			this.grbInfor.VisualStyle = global::Janus.Windows.UI.Dock.PanelVisualStyle.Office2007;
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
			this.txtLoainhom.AddValues = true;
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
			this.txtLoainhom.LOAI_DANHMUC = "LOAIDONTHUOCMAU";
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
			this.txtLoainhom.TabStop = false;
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
			this.txtMotathem.TabStop = false;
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
			this.txtTennhom.TabStop = false;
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
			this.txtManhom.TabStop = false;
			this.txtManhom.VisualStyle = global::Janus.Windows.GridEX.VisualStyle.Office2007;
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
			this.txtId.VisualStyle = global::Janus.Windows.GridEX.VisualStyle.Office2007;
			this.pnlQuickSearch.Controls.Add(this.txtidloaithuoc);
			this.pnlQuickSearch.Controls.Add(this.txtDonViTinh);
			this.pnlQuickSearch.Controls.Add(this.txtDrug_ID);
			this.pnlQuickSearch.Controls.Add(this.cmdAddDetail);
			this.pnlQuickSearch.Controls.Add(this.label14);
			this.pnlQuickSearch.Controls.Add(this.txtChiDanDungThuoc);
			this.pnlQuickSearch.Controls.Add(this.label11);
			this.pnlQuickSearch.Controls.Add(this.label10);
			this.pnlQuickSearch.Controls.Add(this.label9);
			this.pnlQuickSearch.Controls.Add(this.label7);
			this.pnlQuickSearch.Controls.Add(this.txtSoluong);
			this.pnlQuickSearch.Controls.Add(this.txtCachDung);
			this.pnlQuickSearch.Controls.Add(this.txtsolandung);
			this.pnlQuickSearch.Controls.Add(this.txtsoluongdung);
			this.pnlQuickSearch.Controls.Add(this.label4);
			this.pnlQuickSearch.Controls.Add(this.txtDrugName);
			this.pnlQuickSearch.Controls.Add(this.cmdCauHinh);
			this.pnlQuickSearch.Controls.Add(this.cboDichVu);
			this.pnlQuickSearch.Controls.Add(this.chkChiDinhNhanh);
			this.pnlQuickSearch.Controls.Add(this.label8);
			this.pnlQuickSearch.Dock = global::System.Windows.Forms.DockStyle.Top;
			this.pnlQuickSearch.FrameStyle = global::Janus.Windows.EditControls.FrameStyle.Top;
			this.pnlQuickSearch.Location = new global::System.Drawing.Point(0, 76);
			this.pnlQuickSearch.Name = "pnlQuickSearch";
			this.pnlQuickSearch.Size = new global::System.Drawing.Size(1014, 99);
			this.pnlQuickSearch.TabIndex = 1;
			this.pnlQuickSearch.Text = "Lọc chỉ định CLS";
			this.pnlQuickSearch.VisualStyle = global::Janus.Windows.UI.Dock.PanelVisualStyle.Office2007;
			this.txtidloaithuoc.BackColor = global::System.Drawing.SystemColors.Control;
			this.txtidloaithuoc.Enabled = false;
			this.txtidloaithuoc.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.txtidloaithuoc.Location = new global::System.Drawing.Point(828, 49);
			this.txtidloaithuoc.Name = "txtidloaithuoc";
			this.txtidloaithuoc.Size = new global::System.Drawing.Size(107, 21);
			this.txtidloaithuoc.TabIndex = 601;
			this.txtidloaithuoc.TabStop = false;
			this.txtidloaithuoc.Visible = false;
			this.txtDonViTinh.BorderStyle = global::Janus.Windows.GridEX.BorderStyle.Flat;
			this.txtDonViTinh.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.txtDonViTinh.Location = new global::System.Drawing.Point(596, 19);
			this.txtDonViTinh.Name = "txtDonViTinh";
			this.txtDonViTinh.Size = new global::System.Drawing.Size(74, 21);
			this.txtDonViTinh.TabIndex = 600;
			this.txtDonViTinh.TabStop = false;
			this.txtDonViTinh.VisualStyle = global::Janus.Windows.GridEX.VisualStyle.Office2007;
			this.txtDrug_ID.BackColor = global::System.Drawing.SystemColors.Control;
			this.txtDrug_ID.Enabled = false;
			this.txtDrug_ID.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.txtDrug_ID.Location = new global::System.Drawing.Point(857, 18);
			this.txtDrug_ID.Name = "txtDrug_ID";
			this.txtDrug_ID.Size = new global::System.Drawing.Size(107, 21);
			this.txtDrug_ID.TabIndex = 599;
			this.txtDrug_ID.TabStop = false;
			this.txtDrug_ID.Visible = false;
			this.txtDrug_ID.TextChanged += new global::System.EventHandler(this.txtDrug_ID_TextChanged);
			this.cmdAddDetail.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.cmdAddDetail.Image = (global::System.Drawing.Image)componentResourceManager.GetObject("cmdAddDetail.Image");
			this.cmdAddDetail.ImageSize = new global::System.Drawing.Size(20, 20);
			this.cmdAddDetail.Location = new global::System.Drawing.Point(702, 15);
			this.cmdAddDetail.Name = "cmdAddDetail";
			this.cmdAddDetail.Size = new global::System.Drawing.Size(102, 28);
			this.cmdAddDetail.TabIndex = 5;
			this.cmdAddDetail.Text = "Chấp nhận";
			this.cmdAddDetail.VisualStyle = global::Janus.Windows.UI.VisualStyle.Office2007;
			this.cmdAddDetail.Click += new global::System.EventHandler(this.cmdAddDetail_Click);
			this.label14.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.label14.Location = new global::System.Drawing.Point(-1, 75);
			this.label14.Name = "label14";
			this.label14.Size = new global::System.Drawing.Size(95, 17);
			this.label14.TabIndex = 597;
			this.label14.Text = "Chỉ dẫn:";
			this.label14.TextAlign = global::System.Drawing.ContentAlignment.MiddleRight;
			this.txtChiDanDungThuoc.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.txtChiDanDungThuoc.Location = new global::System.Drawing.Point(99, 74);
			this.txtChiDanDungThuoc.Multiline = true;
			this.txtChiDanDungThuoc.Name = "txtChiDanDungThuoc";
			this.txtChiDanDungThuoc.Size = new global::System.Drawing.Size(705, 19);
			this.txtChiDanDungThuoc.TabIndex = 596;
			this.txtChiDanDungThuoc.TabStop = false;
			this.txtChiDanDungThuoc.TextAlignment = global::Janus.Windows.GridEX.TextAlignment.Near;
			this.txtChiDanDungThuoc.VisualStyle = global::Janus.Windows.GridEX.VisualStyle.Office2003;
			this.txtChiDanDungThuoc.TextChanged += new global::System.EventHandler(this.txtChiDanDungThuoc_TextChanged);
			this.label11.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.label11.Location = new global::System.Drawing.Point(-1, 50);
			this.label11.Name = "label11";
			this.label11.Size = new global::System.Drawing.Size(95, 17);
			this.label11.TabIndex = 579;
			this.label11.Text = "Số lượng dùng:";
			this.label11.TextAlign = global::System.Drawing.ContentAlignment.MiddleRight;
			this.label10.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.label10.Location = new global::System.Drawing.Point(227, 49);
			this.label10.Name = "label10";
			this.label10.Size = new global::System.Drawing.Size(95, 17);
			this.label10.TabIndex = 578;
			this.label10.Text = "Số lần dùng:";
			this.label10.TextAlign = global::System.Drawing.ContentAlignment.MiddleRight;
			this.label9.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.label9.Location = new global::System.Drawing.Point(404, 48);
			this.label9.Name = "label9";
			this.label9.Size = new global::System.Drawing.Size(95, 17);
			this.label9.TabIndex = 577;
			this.label9.Text = "Cách dùng:";
			this.label9.TextAlign = global::System.Drawing.ContentAlignment.MiddleRight;
			this.label7.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.label7.Location = new global::System.Drawing.Point(404, 21);
			this.label7.Name = "label7";
			this.label7.Size = new global::System.Drawing.Size(95, 17);
			this.label7.TabIndex = 576;
			this.label7.Text = "Số lượng:";
			this.label7.TextAlign = global::System.Drawing.ContentAlignment.MiddleRight;
			this.txtSoluong.BorderStyle = global::System.Windows.Forms.BorderStyle.FixedSingle;
			this.txtSoluong.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.txtSoluong.Location = new global::System.Drawing.Point(505, 19);
			this.txtSoluong.Masked = global::MaskedTextBox.Mask.None;
			this.txtSoluong.Name = "txtSoluong";
			this.txtSoluong.Size = new global::System.Drawing.Size(87, 21);
			this.txtSoluong.TabIndex = 1;
			this.txtSoluong.TextAlign = global::System.Windows.Forms.HorizontalAlignment.Center;
			this.txtCachDung._backcolor = global::System.Drawing.Color.FromArgb(192, 255, 192);
			this.txtCachDung._Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Bold, global::System.Drawing.GraphicsUnit.Point, 0);
			this.txtCachDung._TextAlign = global::System.Windows.Forms.HorizontalAlignment.Left;
			this.txtCachDung.AddValues = true;
			this.txtCachDung.AutoCompleteList = (global::System.Collections.Generic.List<string>)componentResourceManager.GetObject("txtCachDung.AutoCompleteList");
			this.txtCachDung.BorderStyle = global::System.Windows.Forms.BorderStyle.FixedSingle;
			this.txtCachDung.CaseSensitive = false;
			this.txtCachDung.CompareNoID = true;
			this.txtCachDung.DefaultCode = "-1";
			this.txtCachDung.DefaultID = "-1";
			this.txtCachDung.Drug_ID = null;
			this.txtCachDung.ExtraWidth = 0;
			this.txtCachDung.FillValueAfterSelect = false;
			this.txtCachDung.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.txtCachDung.LOAI_DANHMUC = "CDDT";
			this.txtCachDung.Location = new global::System.Drawing.Point(505, 47);
			this.txtCachDung.MaxHeight = 150;
			this.txtCachDung.MinTypedCharacters = 2;
			this.txtCachDung.MyCode = "-1";
			this.txtCachDung.MyID = "-1";
			this.txtCachDung.Name = "txtCachDung";
			this.txtCachDung.RaiseEvent = false;
			this.txtCachDung.RaiseEventEnter = false;
			this.txtCachDung.RaiseEventEnterWhenEmpty = false;
			this.txtCachDung.SelectedIndex = -1;
			this.txtCachDung.Size = new global::System.Drawing.Size(299, 21);
			this.txtCachDung.splitChar = '@';
			this.txtCachDung.splitCharIDAndCode = '#';
			this.txtCachDung.TabIndex = 4;
			this.txtCachDung.TakeCode = false;
			this.txtCachDung.txtMyCode = null;
			this.txtCachDung.txtMyCode_Edit = null;
			this.txtCachDung.txtMyID = null;
			this.txtCachDung.txtMyID_Edit = null;
			this.txtCachDung.txtMyName = null;
			this.txtCachDung.txtMyName_Edit = null;
			this.txtCachDung.txtNext = null;
			this.txtCachDung.TextChanged += new global::System.EventHandler(this.txtCachDung_TextChanged);
			this.txtsolandung.BorderStyle = global::Janus.Windows.GridEX.BorderStyle.Flat;
			this.txtsolandung.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.txtsolandung.Location = new global::System.Drawing.Point(99, 47);
			this.txtsolandung.Name = "txtsolandung";
			this.txtsolandung.Size = new global::System.Drawing.Size(74, 21);
			this.txtsolandung.TabIndex = 2;
			this.txtsolandung.VisualStyle = global::Janus.Windows.GridEX.VisualStyle.Office2007;
			this.txtsolandung.TextChanged += new global::System.EventHandler(this.txtsolandung_TextChanged);
			this.txtsoluongdung.BorderStyle = global::Janus.Windows.GridEX.BorderStyle.Flat;
			this.txtsoluongdung.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.txtsoluongdung.Location = new global::System.Drawing.Point(324, 47);
			this.txtsoluongdung.Name = "txtsoluongdung";
			this.txtsoluongdung.Size = new global::System.Drawing.Size(74, 21);
			this.txtsoluongdung.TabIndex = 3;
			this.txtsoluongdung.VisualStyle = global::Janus.Windows.GridEX.VisualStyle.Office2007;
			this.txtsoluongdung.TextChanged += new global::System.EventHandler(this.txtsoluongdung_TextChanged);
			this.label4.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.label4.ForeColor = global::System.Drawing.Color.Red;
			this.label4.Location = new global::System.Drawing.Point(11, 20);
			this.label4.Name = "label4";
			this.label4.Size = new global::System.Drawing.Size(82, 17);
			this.label4.TabIndex = 524;
			this.label4.Text = "Tên thuốc:";
			this.label4.TextAlign = global::System.Drawing.ContentAlignment.MiddleRight;
			this.txtDrugName._backcolor = global::System.Drawing.Color.Honeydew;
			this.txtDrugName._Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Bold, global::System.Drawing.GraphicsUnit.Point, 0);
			this.txtDrugName.AllowedSelectPrice = false;
			this.txtDrugName.AutoCompleteList = (global::System.Collections.Generic.List<string>)componentResourceManager.GetObject("txtDrugName.AutoCompleteList");
			this.txtDrugName.BackColor = global::System.Drawing.Color.Honeydew;
			this.txtDrugName.BorderStyle = global::System.Windows.Forms.BorderStyle.FixedSingle;
			this.txtDrugName.CaseSensitive = false;
			this.txtDrugName.CompareNoID = true;
			this.txtDrugName.DefaultCode = "-1";
			this.txtDrugName.DefaultID = "-1";
			this.txtDrugName.Drug_ID = null;
			this.txtDrugName.ExtraWidth = 300;
			this.txtDrugName.ExtraWidth_Pre = 0;
			this.txtDrugName.FillValueAfterSelect = true;
			this.txtDrugName.Font = new global::System.Drawing.Font("Arial", 11f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.txtDrugName.GridView = false;
			this.txtDrugName.Location = new global::System.Drawing.Point(99, 17);
			this.txtDrugName.MaxHeight = -1;
			this.txtDrugName.MinTypedCharacters = 2;
			this.txtDrugName.MyCode = "-1";
			this.txtDrugName.MyID = "-1";
			this.txtDrugName.MyText = "";
			this.txtDrugName.Name = "txtDrugName";
			this.txtDrugName.RaiseEvent = false;
			this.txtDrugName.RaiseEventEnter = true;
			this.txtDrugName.RaiseEventEnterWhenEmpty = false;
			this.txtDrugName.SelectedIndex = -1;
			this.txtDrugName.Size = new global::System.Drawing.Size(299, 24);
			this.txtDrugName.splitChar = '@';
			this.txtDrugName.splitCharIDAndCode = '#';
			this.txtDrugName.TabIndex = 0;
			this.txtDrugName.TakeCode = false;
			this.txtDrugName.txtMyCode = null;
			this.txtDrugName.txtMyCode_Edit = null;
			this.txtDrugName.txtMyID = null;
			this.txtDrugName.txtMyID_Edit = null;
			this.txtDrugName.txtMyName = null;
			this.txtDrugName.txtMyName_Edit = null;
			this.txtDrugName.txtNext = null;
			this.cmdCauHinh.Anchor = (global::System.Windows.Forms.AnchorStyles.Top | global::System.Windows.Forms.AnchorStyles.Right);
			this.cmdCauHinh.Image = (global::System.Drawing.Image)componentResourceManager.GetObject("cmdCauHinh.Image");
			this.cmdCauHinh.Location = new global::System.Drawing.Point(941, 49);
			this.cmdCauHinh.Name = "cmdCauHinh";
			this.cmdCauHinh.Size = new global::System.Drawing.Size(51, 27);
			this.cmdCauHinh.TabIndex = 510;
			this.cmdCauHinh.TabStop = false;
			this.cmdCauHinh.VisualStyle = global::Janus.Windows.UI.VisualStyle.Office2007;
			this.cboDichVu.FormattingEnabled = true;
			this.cboDichVu.Location = new global::System.Drawing.Point(970, 15);
			this.cboDichVu.Name = "cboDichVu";
			this.cboDichVu.Size = new global::System.Drawing.Size(10, 23);
			this.cboDichVu.TabIndex = 5;
			this.cboDichVu.Visible = false;
			this.chkChiDinhNhanh.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.chkChiDinhNhanh.Location = new global::System.Drawing.Point(982, 20);
			this.chkChiDinhNhanh.Name = "chkChiDinhNhanh";
			this.chkChiDinhNhanh.Size = new global::System.Drawing.Size(10, 27);
			this.chkChiDinhNhanh.TabIndex = 7;
			this.chkChiDinhNhanh.TabStop = false;
			this.chkChiDinhNhanh.Text = "Thêm ngay dịch vụ sau khi chọn?";
			this.chkChiDinhNhanh.Visible = false;
			this.label8.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.label8.Location = new global::System.Drawing.Point(979, 29);
			this.label8.Name = "label8";
			this.label8.Size = new global::System.Drawing.Size(10, 17);
			this.label8.TabIndex = 507;
			this.label8.Text = "Loại dịch vụ:";
			this.label8.TextAlign = global::System.Drawing.ContentAlignment.MiddleRight;
			this.label8.Visible = false;
			this.uiGroupBox3.Controls.Add(this.grdAssignDetail);
			this.uiGroupBox3.Dock = global::System.Windows.Forms.DockStyle.Right;
			this.uiGroupBox3.Location = new global::System.Drawing.Point(0, 175);
			this.uiGroupBox3.Name = "uiGroupBox3";
			this.uiGroupBox3.Size = new global::System.Drawing.Size(1014, 479);
			this.uiGroupBox3.TabIndex = 2;
			this.uiGroupBox3.Text = "Chi tiết chỉ định Cận lâm sàng trong nhóm";
			this.uiGroupBox3.VisualStyle = global::Janus.Windows.UI.Dock.PanelVisualStyle.Office2007;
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
			this.grdAssignDetail.Size = new global::System.Drawing.Size(1008, 459);
			this.grdAssignDetail.TabIndex = 9;
			this.grdAssignDetail.TabStop = false;
			this.grdAssignDetail.TotalRowFormatStyle.BackColor = global::System.Drawing.Color.Silver;
			this.grdAssignDetail.TotalRowFormatStyle.FontBold = global::Janus.Windows.GridEX.TriState.True;
			this.grdAssignDetail.TotalRowPosition = global::Janus.Windows.GridEX.TotalRowPosition.BottomFixed;
			this.grdAssignDetail.VisualStyle = global::Janus.Windows.GridEX.VisualStyle.Office2007;
			this.pnlLeft.Controls.Add(this.grdServiceDetail);
			this.pnlLeft.Dock = global::System.Windows.Forms.DockStyle.Fill;
			this.pnlLeft.Location = new global::System.Drawing.Point(0, 175);
			this.pnlLeft.Name = "pnlLeft";
			this.pnlLeft.Size = new global::System.Drawing.Size(0, 479);
			this.pnlLeft.TabIndex = 3;
			this.pnlLeft.Text = "Danh sách dịch vụ CLS có trong hệ thống";
			this.pnlLeft.Visible = false;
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
			this.grdServiceDetail.Size = new global::System.Drawing.Size(0, 459);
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
			base.Name = "frm_themmoi_donthuocmau";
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

		// Token: 0x04000E3A RID: 3642
		private global::System.ComponentModel.IContainer components = null;

		// Token: 0x04000E3B RID: 3643
		private global::Janus.Windows.UI.StatusBar.UIStatusBar uiStatusBar1;

		// Token: 0x04000E3C RID: 3644
		private global::Janus.Windows.EditControls.UIGroupBox uiGroupBox1;

		// Token: 0x04000E3D RID: 3645
		private global::Janus.Windows.EditControls.UIButton cmdSave;

		// Token: 0x04000E3E RID: 3646
		private global::Janus.Windows.EditControls.UIButton cmdExit;

		// Token: 0x04000E3F RID: 3647
		private global::Janus.Windows.EditControls.UIButton cmdDelete;

		// Token: 0x04000E40 RID: 3648
		private global::Janus.Windows.Common.JanusSuperTip janusSuperTip1;

		// Token: 0x04000E41 RID: 3649
		private global::System.Windows.Forms.ErrorProvider errorProvider1;

		// Token: 0x04000E42 RID: 3650
		private global::System.Windows.Forms.ContextMenuStrip contextMenuStrip1;

		// Token: 0x04000E43 RID: 3651
		private global::System.Windows.Forms.ToolStripMenuItem mnuDelete;

		// Token: 0x04000E44 RID: 3652
		private global::Janus.Windows.EditControls.UIButton cmdInPhieuCLS;

		// Token: 0x04000E45 RID: 3653
		private global::System.Windows.Forms.ToolTip toolTip1;

		// Token: 0x04000E46 RID: 3654
		private global::Janus.Windows.EditControls.UIGroupBox pnlLeft;

		// Token: 0x04000E47 RID: 3655
		private global::Janus.Windows.GridEX.GridEX grdServiceDetail;

		// Token: 0x04000E48 RID: 3656
		private global::Janus.Windows.EditControls.UIGroupBox uiGroupBox3;

		// Token: 0x04000E49 RID: 3657
		private global::Janus.Windows.GridEX.GridEX grdAssignDetail;

		// Token: 0x04000E4A RID: 3658
		private global::Janus.Windows.EditControls.UIGroupBox pnlQuickSearch;

		// Token: 0x04000E4B RID: 3659
		private global::System.Windows.Forms.ComboBox cboDichVu;

		// Token: 0x04000E4C RID: 3660
		private global::Janus.Windows.EditControls.UICheckBox chkChiDinhNhanh;

		// Token: 0x04000E4D RID: 3661
		private global::System.Windows.Forms.Label label8;

		// Token: 0x04000E4E RID: 3662
		private global::Janus.Windows.EditControls.UIGroupBox grbInfor;

		// Token: 0x04000E4F RID: 3663
		private global::System.Windows.Forms.Label label1;

		// Token: 0x04000E50 RID: 3664
		private global::VNS.HIS.UCs.AutoCompleteTextbox_Danhmucchung txtLoainhom;

		// Token: 0x04000E51 RID: 3665
		private global::Janus.Windows.GridEX.EditControls.EditBox txtMotathem;

		// Token: 0x04000E52 RID: 3666
		private global::System.Windows.Forms.Label label6;

		// Token: 0x04000E53 RID: 3667
		private global::Janus.Windows.GridEX.EditControls.EditBox txtTennhom;

		// Token: 0x04000E54 RID: 3668
		internal global::System.Windows.Forms.Label label5;

		// Token: 0x04000E55 RID: 3669
		private global::System.Windows.Forms.Label lblMessage;

		// Token: 0x04000E56 RID: 3670
		internal global::Janus.Windows.EditControls.UIRadioButton rad_TuTuc;

		// Token: 0x04000E57 RID: 3671
		private global::System.Windows.Forms.Button cmdNhom_CLS;

		// Token: 0x04000E58 RID: 3672
		private global::System.Windows.Forms.Label label13;

		// Token: 0x04000E59 RID: 3673
		private global::Janus.Windows.EditControls.UIRadioButton radTheoDoiTuong;

		// Token: 0x04000E5A RID: 3674
		private global::System.Windows.Forms.Label label12;

		// Token: 0x04000E5B RID: 3675
		private global::Janus.Windows.EditControls.UIRadioButton radTrongGoi;

		// Token: 0x04000E5C RID: 3676
		private global::System.Windows.Forms.Label label3;

		// Token: 0x04000E5D RID: 3677
		private global::Janus.Windows.GridEX.EditControls.EditBox txtManhom;

		// Token: 0x04000E5E RID: 3678
		private global::System.Windows.Forms.Label label2;

		// Token: 0x04000E5F RID: 3679
		public global::Janus.Windows.GridEX.EditControls.EditBox txtId;

		// Token: 0x04000E60 RID: 3680
		private global::Janus.Windows.EditControls.UIButton cmdCauHinh;

		// Token: 0x04000E61 RID: 3681
		private global::System.Windows.Forms.Label label4;

		// Token: 0x04000E62 RID: 3682
		private global::VNS.HIS.UCs.AutoCompleteTextbox_Thuoc txtDrugName;

		// Token: 0x04000E63 RID: 3683
		private global::Janus.Windows.GridEX.EditControls.EditBox txtsolandung;

		// Token: 0x04000E64 RID: 3684
		private global::Janus.Windows.GridEX.EditControls.EditBox txtsoluongdung;

		// Token: 0x04000E65 RID: 3685
		private global::VNS.HIS.UCs.AutoCompleteTextbox_Danhmucchung txtCachDung;

		// Token: 0x04000E66 RID: 3686
		private global::System.Windows.Forms.Label label10;

		// Token: 0x04000E67 RID: 3687
		private global::System.Windows.Forms.Label label9;

		// Token: 0x04000E68 RID: 3688
		private global::System.Windows.Forms.Label label7;

		// Token: 0x04000E69 RID: 3689
		private global::MaskedTextBox.MaskedTextBox txtSoluong;

		// Token: 0x04000E6A RID: 3690
		private global::System.Windows.Forms.Label label11;

		// Token: 0x04000E6B RID: 3691
		private global::Janus.Windows.GridEX.EditControls.EditBox txtChiDanDungThuoc;

		// Token: 0x04000E6C RID: 3692
		private global::System.Windows.Forms.Label label14;

		// Token: 0x04000E6D RID: 3693
		private global::Janus.Windows.EditControls.UIButton cmdAddDetail;

		// Token: 0x04000E6E RID: 3694
		private global::Janus.Windows.GridEX.EditControls.EditBox txtDrug_ID;

		// Token: 0x04000E6F RID: 3695
		private global::Janus.Windows.GridEX.EditControls.EditBox txtDonViTinh;

		// Token: 0x04000E70 RID: 3696
		private global::Janus.Windows.GridEX.EditControls.EditBox txtidloaithuoc;
	}
}
