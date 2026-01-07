namespace VNS.HIS.UI.THUOC
{
	// Token: 0x020000AE RID: 174
	public partial class FrmUpdateSoLuongTon : global::System.Windows.Forms.Form
	{
		// Token: 0x06000E4B RID: 3659 RVA: 0x001C1894 File Offset: 0x001BFA94
		protected override void Dispose(bool disposing)
		{
			if (disposing && this.components != null)
			{
				this.components.Dispose();
			}
			base.Dispose(disposing);
		}

		// Token: 0x06000E4C RID: 3660 RVA: 0x001C18CC File Offset: 0x001BFACC
		private void InitializeComponent()
		{
			this.components = new global::System.ComponentModel.Container();
			global::System.ComponentModel.ComponentResourceManager componentResourceManager = new global::System.ComponentModel.ComponentResourceManager(typeof(global::VNS.HIS.UI.THUOC.FrmUpdateSoLuongTon));
			global::Janus.Windows.GridEX.GridEXLayout gridEXLayout = new global::Janus.Windows.GridEX.GridEXLayout();
			global::Janus.Windows.GridEX.GridEXLayout gridEXLayout2 = new global::Janus.Windows.GridEX.GridEXLayout();
			global::Janus.Windows.GridEX.GridEXLayout gridEXLayout3 = new global::Janus.Windows.GridEX.GridEXLayout();
			this.cmdSave = new global::Janus.Windows.EditControls.UIButton();
			this.cmdExit = new global::Janus.Windows.EditControls.UIButton();
			this.uiGroupBox1 = new global::Janus.Windows.EditControls.UIGroupBox();
			this.txtkho = new global::VNS.HIS.UCs.AutoCompleteTextbox();
			this.cmdRefresh = new global::Janus.Windows.EditControls.UIButton();
			this.cmdCauHinh = new global::Janus.Windows.EditControls.UIButton();
			this.chkTamdung = new global::Janus.Windows.EditControls.UICheckBox();
			this.label1 = new global::System.Windows.Forms.Label();
			this.uiGroupBox2 = new global::Janus.Windows.EditControls.UIGroupBox();
			this.grdList = new global::Janus.Windows.GridEX.GridEX();
			this.grdKho = new global::Janus.Windows.GridEX.GridEX();
			this.pnlDieuchinh = new global::System.Windows.Forms.Panel();
			this.optUutien = new global::System.Windows.Forms.RadioButton();
			this.optExpireDate = new global::System.Windows.Forms.RadioButton();
			this.optLIFO = new global::System.Windows.Forms.RadioButton();
			this.optFIFO = new global::System.Windows.Forms.RadioButton();
			this.grdDieuchinh = new global::Janus.Windows.GridEX.GridEX();
			this.ctxUpdate = new global::System.Windows.Forms.ContextMenuStrip(this.components);
			this.cmdUpdateGiaNhap = new global::System.Windows.Forms.ToolStripMenuItem();
			this.cmdUpdateNgayHetHan = new global::System.Windows.Forms.ToolStripMenuItem();
			this.cmdupdatengaynhap = new global::System.Windows.Forms.ToolStripMenuItem();
			this.cmdUpdateGiaBan = new global::System.Windows.Forms.ToolStripMenuItem();
			this.cmdUpdateSolo = new global::System.Windows.Forms.ToolStripMenuItem();
			this.cmdUpdateIdThuocKho = new global::System.Windows.Forms.ToolStripMenuItem();
			this.pnlNav = new global::System.Windows.Forms.Panel();
			this.lnkNgayhethan = new global::System.Windows.Forms.LinkLabel();
			this.label2 = new global::System.Windows.Forms.Label();
			this.cmdDown = new global::Janus.Windows.EditControls.UIButton();
			this.cmdUp = new global::Janus.Windows.EditControls.UIButton();
			this.vbLine1 = new global::VNS.UCs.VBLine();
			this.timer1 = new global::System.Windows.Forms.Timer(this.components);
			this.toolTip1 = new global::System.Windows.Forms.ToolTip(this.components);
			this.chkAutoupdate = new global::Janus.Windows.EditControls.UICheckBox();
			this.cmdInTonKho = new global::Janus.Windows.EditControls.UIButton();
			this.dtNgayInPhieu = new global::Janus.Windows.CalendarCombo.CalendarCombo();
			this.label3 = new global::System.Windows.Forms.Label();
			((global::System.ComponentModel.ISupportInitialize)this.uiGroupBox1).BeginInit();
			this.uiGroupBox1.SuspendLayout();
			((global::System.ComponentModel.ISupportInitialize)this.uiGroupBox2).BeginInit();
			this.uiGroupBox2.SuspendLayout();
			((global::System.ComponentModel.ISupportInitialize)this.grdList).BeginInit();
			((global::System.ComponentModel.ISupportInitialize)this.grdKho).BeginInit();
			this.pnlDieuchinh.SuspendLayout();
			((global::System.ComponentModel.ISupportInitialize)this.grdDieuchinh).BeginInit();
			this.ctxUpdate.SuspendLayout();
			this.pnlNav.SuspendLayout();
			base.SuspendLayout();
			this.cmdSave.Anchor = (global::System.Windows.Forms.AnchorStyles.Bottom | global::System.Windows.Forms.AnchorStyles.Right);
			this.cmdSave.Font = new global::System.Drawing.Font("Microsoft Sans Serif", 10f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.cmdSave.Image = (global::System.Drawing.Image)componentResourceManager.GetObject("cmdSave.Image");
			this.cmdSave.ImageSize = new global::System.Drawing.Size(24, 24);
			this.cmdSave.Location = new global::System.Drawing.Point(363, 694);
			this.cmdSave.Name = "cmdSave";
			this.cmdSave.Size = new global::System.Drawing.Size(115, 31);
			this.cmdSave.TabIndex = 0;
			this.cmdSave.Text = "Cập nhật";
			this.cmdSave.VisualStyle = global::Janus.Windows.UI.VisualStyle.Office2003;
			this.cmdExit.Anchor = (global::System.Windows.Forms.AnchorStyles.Bottom | global::System.Windows.Forms.AnchorStyles.Right);
			this.cmdExit.Font = new global::System.Drawing.Font("Microsoft Sans Serif", 10f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.cmdExit.Image = (global::System.Drawing.Image)componentResourceManager.GetObject("cmdExit.Image");
			this.cmdExit.ImageSize = new global::System.Drawing.Size(24, 24);
			this.cmdExit.Location = new global::System.Drawing.Point(625, 693);
			this.cmdExit.Name = "cmdExit";
			this.cmdExit.Size = new global::System.Drawing.Size(115, 31);
			this.cmdExit.TabIndex = 1;
			this.cmdExit.Text = "Thoát Form";
			this.cmdExit.VisualStyle = global::Janus.Windows.UI.VisualStyle.Office2003;
			this.cmdExit.Click += new global::System.EventHandler(this.cmdExit_Click);
			this.uiGroupBox1.Controls.Add(this.txtkho);
			this.uiGroupBox1.Controls.Add(this.cmdRefresh);
			this.uiGroupBox1.Controls.Add(this.cmdCauHinh);
			this.uiGroupBox1.Controls.Add(this.chkTamdung);
			this.uiGroupBox1.Controls.Add(this.label1);
			this.uiGroupBox1.Dock = global::System.Windows.Forms.DockStyle.Top;
			this.uiGroupBox1.Font = new global::System.Drawing.Font("Arial", 9.75f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.uiGroupBox1.Location = new global::System.Drawing.Point(0, 0);
			this.uiGroupBox1.Name = "uiGroupBox1";
			this.uiGroupBox1.Size = new global::System.Drawing.Size(1008, 61);
			this.uiGroupBox1.TabIndex = 2;
			this.uiGroupBox1.VisualStyle = global::Janus.Windows.UI.Dock.PanelVisualStyle.Office2003;
			this.txtkho._backcolor = global::System.Drawing.SystemColors.Control;
			this.txtkho._Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.txtkho._TextAlign = global::System.Windows.Forms.HorizontalAlignment.Left;
			this.txtkho.Anchor = (global::System.Windows.Forms.AnchorStyles.Top | global::System.Windows.Forms.AnchorStyles.Left | global::System.Windows.Forms.AnchorStyles.Right);
			this.txtkho.AutoCompleteList = null;
			this.txtkho.BorderStyle = global::System.Windows.Forms.BorderStyle.FixedSingle;
			this.txtkho.CaseSensitive = false;
			this.txtkho.CompareNoID = true;
			this.txtkho.DefaultCode = "-1";
			this.txtkho.DefaultID = "-1";
			this.txtkho.Drug_ID = null;
			this.txtkho.ExtraWidth = 0;
			this.txtkho.FillValueAfterSelect = false;
			this.txtkho.Location = new global::System.Drawing.Point(172, 19);
			this.txtkho.MaxHeight = 289;
			this.txtkho.MinTypedCharacters = 2;
			this.txtkho.MyCode = "-1";
			this.txtkho.MyID = "-1";
			this.txtkho.MyText = "";
			this.txtkho.Name = "txtkho";
			this.txtkho.RaiseEvent = true;
			this.txtkho.RaiseEventEnter = true;
			this.txtkho.RaiseEventEnterWhenEmpty = true;
			this.txtkho.SelectedIndex = -1;
			this.txtkho.Size = new global::System.Drawing.Size(391, 22);
			this.txtkho.splitChar = '@';
			this.txtkho.splitCharIDAndCode = '#';
			this.txtkho.TabIndex = 464;
			this.txtkho.TakeCode = false;
			this.txtkho.txtMyCode = null;
			this.txtkho.txtMyCode_Edit = null;
			this.txtkho.txtMyID = null;
			this.txtkho.txtMyID_Edit = null;
			this.txtkho.txtMyName = null;
			this.txtkho.txtMyName_Edit = null;
			this.txtkho.txtNext = null;
			this.txtkho._OnSelectionChanged += new global::VNS.HIS.UCs.AutoCompleteTextbox.OnSelectionChanged(this.txtkho__OnSelectionChanged);
			this.cmdRefresh.Anchor = (global::System.Windows.Forms.AnchorStyles.Top | global::System.Windows.Forms.AnchorStyles.Right);
			this.cmdRefresh.Image = (global::System.Drawing.Image)componentResourceManager.GetObject("cmdRefresh.Image");
			this.cmdRefresh.ImageSize = new global::System.Drawing.Size(20, 20);
			this.cmdRefresh.Location = new global::System.Drawing.Point(569, 17);
			this.cmdRefresh.Name = "cmdRefresh";
			this.cmdRefresh.Size = new global::System.Drawing.Size(25, 25);
			this.cmdRefresh.TabIndex = 463;
			this.cmdRefresh.TabStop = false;
			this.toolTip1.SetToolTip(this.cmdRefresh, "Làm mới lại dữ liệu thuốc trong kho");
			this.cmdRefresh.VisualStyle = global::Janus.Windows.UI.VisualStyle.Office2003;
			this.cmdCauHinh.Anchor = (global::System.Windows.Forms.AnchorStyles.Top | global::System.Windows.Forms.AnchorStyles.Right);
			this.cmdCauHinh.Image = (global::System.Drawing.Image)componentResourceManager.GetObject("cmdCauHinh.Image");
			this.cmdCauHinh.ImageSize = new global::System.Drawing.Size(24, 24);
			this.cmdCauHinh.Location = new global::System.Drawing.Point(963, 12);
			this.cmdCauHinh.Name = "cmdCauHinh";
			this.cmdCauHinh.Size = new global::System.Drawing.Size(39, 33);
			this.cmdCauHinh.TabIndex = 462;
			this.cmdCauHinh.TabStop = false;
			this.cmdCauHinh.VisualStyle = global::Janus.Windows.UI.VisualStyle.Office2007;
			this.chkTamdung.Anchor = (global::System.Windows.Forms.AnchorStyles.Top | global::System.Windows.Forms.AnchorStyles.Right);
			this.chkTamdung.Checked = true;
			this.chkTamdung.CheckState = global::System.Windows.Forms.CheckState.Checked;
			this.chkTamdung.Font = new global::System.Drawing.Font("Arial", 9.75f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.chkTamdung.Location = new global::System.Drawing.Point(616, 18);
			this.chkTamdung.Name = "chkTamdung";
			this.chkTamdung.Size = new global::System.Drawing.Size(228, 23);
			this.chkTamdung.TabIndex = 5;
			this.chkTamdung.Text = "Tạm dừng lấy dữ liệu tự động?";
			this.chkTamdung.VisualStyle = global::Janus.Windows.UI.VisualStyle.VS2005;
			this.label1.AutoSize = true;
			this.label1.Location = new global::System.Drawing.Point(13, 22);
			this.label1.Name = "label1";
			this.label1.Size = new global::System.Drawing.Size(153, 16);
			this.label1.TabIndex = 1;
			this.label1.Text = "Chọn kho thuốc cần xem";
			this.uiGroupBox2.Anchor = (global::System.Windows.Forms.AnchorStyles.Top | global::System.Windows.Forms.AnchorStyles.Bottom | global::System.Windows.Forms.AnchorStyles.Left | global::System.Windows.Forms.AnchorStyles.Right);
			this.uiGroupBox2.Controls.Add(this.grdList);
			this.uiGroupBox2.Controls.Add(this.grdKho);
			this.uiGroupBox2.Controls.Add(this.pnlDieuchinh);
			this.uiGroupBox2.Font = new global::System.Drawing.Font("Microsoft Sans Serif", 10f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.uiGroupBox2.Location = new global::System.Drawing.Point(0, 61);
			this.uiGroupBox2.Name = "uiGroupBox2";
			this.uiGroupBox2.Size = new global::System.Drawing.Size(1008, 627);
			this.uiGroupBox2.TabIndex = 3;
			this.uiGroupBox2.Text = "&Thông tin số lượng tồn";
			this.uiGroupBox2.VisualStyle = global::Janus.Windows.UI.Dock.PanelVisualStyle.Office2003;
			this.grdList.ColumnAutoResize = true;
			gridEXLayout.LayoutString = componentResourceManager.GetString("grdList_DesignTimeLayout.LayoutString");
			this.grdList.DesignTimeLayout = gridEXLayout;
			this.grdList.Dock = global::System.Windows.Forms.DockStyle.Fill;
			this.grdList.FilterMode = global::Janus.Windows.GridEX.FilterMode.Automatic;
			this.grdList.FilterRowButtonStyle = global::Janus.Windows.GridEX.FilterRowButtonStyle.ConditionOperatorDropDown;
			this.grdList.FilterRowFormatStyle.BackColor = global::System.Drawing.Color.FromArgb(192, 255, 192);
			this.grdList.FilterRowUpdateMode = global::Janus.Windows.GridEX.FilterRowUpdateMode.WhenValueChanges;
			this.grdList.Font = new global::System.Drawing.Font("Arial", 9.75f);
			this.grdList.GroupByBoxVisible = false;
			this.grdList.HideSelection = global::Janus.Windows.GridEX.HideSelection.Highlight;
			this.grdList.Location = new global::System.Drawing.Point(3, 19);
			this.grdList.Name = "grdList";
			this.grdList.RecordNavigator = true;
			this.grdList.RowHeaders = global::Janus.Windows.GridEX.InheritableBoolean.True;
			this.grdList.Size = new global::System.Drawing.Size(613, 332);
			this.grdList.TabIndex = 4;
			this.grdList.TotalRow = global::Janus.Windows.GridEX.InheritableBoolean.True;
			this.grdList.TotalRowPosition = global::Janus.Windows.GridEX.TotalRowPosition.BottomFixed;
			this.grdList.VisualStyle = global::Janus.Windows.GridEX.VisualStyle.Office2003;
			this.grdList.DoubleClick += new global::System.EventHandler(this.grdList_DoubleClick);
			this.grdKho.ColumnAutoResize = true;
			gridEXLayout2.LayoutString = componentResourceManager.GetString("grdKho_DesignTimeLayout.LayoutString");
			this.grdKho.DesignTimeLayout = gridEXLayout2;
			this.grdKho.Dock = global::System.Windows.Forms.DockStyle.Right;
			this.grdKho.FilterMode = global::Janus.Windows.GridEX.FilterMode.Automatic;
			this.grdKho.FilterRowButtonStyle = global::Janus.Windows.GridEX.FilterRowButtonStyle.ConditionOperatorDropDown;
			this.grdKho.FilterRowFormatStyle.BackColor = global::System.Drawing.Color.FromArgb(192, 255, 192);
			this.grdKho.FilterRowUpdateMode = global::Janus.Windows.GridEX.FilterRowUpdateMode.WhenValueChanges;
			this.grdKho.Font = new global::System.Drawing.Font("Arial", 9.75f);
			this.grdKho.GroupByBoxVisible = false;
			this.grdKho.HideSelection = global::Janus.Windows.GridEX.HideSelection.Highlight;
			this.grdKho.Location = new global::System.Drawing.Point(616, 19);
			this.grdKho.Name = "grdKho";
			this.grdKho.RecordNavigator = true;
			this.grdKho.RowHeaders = global::Janus.Windows.GridEX.InheritableBoolean.True;
			this.grdKho.Size = new global::System.Drawing.Size(389, 332);
			this.grdKho.TabIndex = 3;
			this.toolTip1.SetToolTip(this.grdKho, "Chọn kho cho phép kê đơn");
			this.grdKho.TotalRow = global::Janus.Windows.GridEX.InheritableBoolean.True;
			this.grdKho.TotalRowPosition = global::Janus.Windows.GridEX.TotalRowPosition.BottomFixed;
			this.grdKho.VisualStyle = global::Janus.Windows.GridEX.VisualStyle.Office2003;
			this.pnlDieuchinh.Controls.Add(this.optUutien);
			this.pnlDieuchinh.Controls.Add(this.optExpireDate);
			this.pnlDieuchinh.Controls.Add(this.optLIFO);
			this.pnlDieuchinh.Controls.Add(this.optFIFO);
			this.pnlDieuchinh.Controls.Add(this.grdDieuchinh);
			this.pnlDieuchinh.Controls.Add(this.pnlNav);
			this.pnlDieuchinh.Controls.Add(this.vbLine1);
			this.pnlDieuchinh.Dock = global::System.Windows.Forms.DockStyle.Bottom;
			this.pnlDieuchinh.Location = new global::System.Drawing.Point(3, 351);
			this.pnlDieuchinh.Name = "pnlDieuchinh";
			this.pnlDieuchinh.Size = new global::System.Drawing.Size(1002, 273);
			this.pnlDieuchinh.TabIndex = 1;
			this.optUutien.AutoSize = true;
			this.optUutien.Checked = true;
			this.optUutien.Location = new global::System.Drawing.Point(647, 28);
			this.optUutien.Name = "optUutien";
			this.optUutien.Size = new global::System.Drawing.Size(172, 21);
			this.optUutien.TabIndex = 10;
			this.optUutien.TabStop = true;
			this.optUutien.Text = "Theo mức ưu tiên bán?";
			this.toolTip1.SetToolTip(this.optUutien, "Chọn mục này nếu muốn xuất thuốc theo thứ tự bán, sau đó đến ngày hết hạn gần nhất");
			this.optUutien.UseVisualStyleBackColor = true;
			this.optExpireDate.AutoSize = true;
			this.optExpireDate.Location = new global::System.Drawing.Point(382, 28);
			this.optExpireDate.Name = "optExpireDate";
			this.optExpireDate.Size = new global::System.Drawing.Size(245, 21);
			this.optExpireDate.TabIndex = 9;
			this.optExpireDate.TabStop = true;
			this.optExpireDate.Text = "Ngày hết hạn gần nhất xuất trước?";
			this.toolTip1.SetToolTip(this.optExpireDate, "Chọn mục này nếu muốn trừ các thuốc gần hết hạn trước, sau đó đến nhập trước xuất trước");
			this.optExpireDate.UseVisualStyleBackColor = true;
			this.optLIFO.AutoSize = true;
			this.optLIFO.Location = new global::System.Drawing.Point(197, 28);
			this.optLIFO.Name = "optLIFO";
			this.optLIFO.Size = new global::System.Drawing.Size(161, 21);
			this.optLIFO.TabIndex = 8;
			this.optLIFO.TabStop = true;
			this.optLIFO.Text = "Nhập trước xuất sau?";
			this.toolTip1.SetToolTip(this.optLIFO, "Chọn mục này nếu muốn xuất thuốc nhập sau xuất trước, kế đến là ngày hết hạn");
			this.optLIFO.UseVisualStyleBackColor = true;
			this.optFIFO.AutoSize = true;
			this.optFIFO.Location = new global::System.Drawing.Point(9, 28);
			this.optFIFO.Name = "optFIFO";
			this.optFIFO.Size = new global::System.Drawing.Size(170, 21);
			this.optFIFO.TabIndex = 7;
			this.optFIFO.TabStop = true;
			this.optFIFO.Text = "Nhập trước xuất trước?";
			this.toolTip1.SetToolTip(this.optFIFO, "Chọn mục này nếu muốn xuất các thuốc nhập trước, kế đến là ngày hết hạn");
			this.optFIFO.UseVisualStyleBackColor = true;
			this.grdDieuchinh.AllowColumnDrag = false;
			this.grdDieuchinh.AutomaticSort = false;
			this.grdDieuchinh.BuiltInTextsData = "<LocalizableData ID=\"LocalizableStrings\" Collection=\"true\"><FilterRowInfoText>Lọc thông tin cập nhập số lượng tồn</FilterRowInfoText></LocalizableData>";
			this.grdDieuchinh.ContextMenuStrip = this.ctxUpdate;
			gridEXLayout3.LayoutString = componentResourceManager.GetString("grdDieuchinh_DesignTimeLayout.LayoutString");
			this.grdDieuchinh.DesignTimeLayout = gridEXLayout3;
			this.grdDieuchinh.Dock = global::System.Windows.Forms.DockStyle.Fill;
			this.grdDieuchinh.FilterMode = global::Janus.Windows.GridEX.FilterMode.Automatic;
			this.grdDieuchinh.FilterRowButtonStyle = global::Janus.Windows.GridEX.FilterRowButtonStyle.ConditionOperatorDropDown;
			this.grdDieuchinh.FilterRowFormatStyle.BackColor = global::System.Drawing.Color.FromArgb(192, 255, 192);
			this.grdDieuchinh.FilterRowUpdateMode = global::Janus.Windows.GridEX.FilterRowUpdateMode.WhenValueChanges;
			this.grdDieuchinh.Font = new global::System.Drawing.Font("Arial", 9.75f);
			this.grdDieuchinh.GroupByBoxVisible = false;
			this.grdDieuchinh.HideSelection = global::Janus.Windows.GridEX.HideSelection.Highlight;
			this.grdDieuchinh.Location = new global::System.Drawing.Point(0, 64);
			this.grdDieuchinh.Name = "grdDieuchinh";
			this.grdDieuchinh.RecordNavigator = true;
			this.grdDieuchinh.RowHeaders = global::Janus.Windows.GridEX.InheritableBoolean.True;
			this.grdDieuchinh.Size = new global::System.Drawing.Size(841, 209);
			this.grdDieuchinh.TabIndex = 6;
			this.grdDieuchinh.TotalRow = global::Janus.Windows.GridEX.InheritableBoolean.True;
			this.grdDieuchinh.TotalRowPosition = global::Janus.Windows.GridEX.TotalRowPosition.BottomFixed;
			this.grdDieuchinh.VisualStyle = global::Janus.Windows.GridEX.VisualStyle.Office2003;
			this.grdDieuchinh.CurrentCellChanged += new global::System.EventHandler(this.grdDieuchinh_CurrentCellChanged);
			this.ctxUpdate.Items.AddRange(new global::System.Windows.Forms.ToolStripItem[]
			{
				this.cmdUpdateGiaNhap,
				this.cmdUpdateNgayHetHan,
				this.cmdupdatengaynhap,
				this.cmdUpdateGiaBan,
				this.cmdUpdateSolo,
				this.cmdUpdateIdThuocKho
			});
			this.ctxUpdate.Name = "ctxDelDrug";
			this.ctxUpdate.Size = new global::System.Drawing.Size(190, 136);
			this.cmdUpdateGiaNhap.Name = "cmdUpdateGiaNhap";
			this.cmdUpdateGiaNhap.Size = new global::System.Drawing.Size(189, 22);
			this.cmdUpdateGiaNhap.Text = "Sửa giá nhập";
			this.cmdUpdateGiaNhap.Visible = false;
			this.cmdUpdateNgayHetHan.Name = "cmdUpdateNgayHetHan";
			this.cmdUpdateNgayHetHan.Size = new global::System.Drawing.Size(189, 22);
			this.cmdUpdateNgayHetHan.Text = "Sửa ngày hết hạn";
			this.cmdUpdateNgayHetHan.Visible = false;
			this.cmdupdatengaynhap.Name = "cmdupdatengaynhap";
			this.cmdupdatengaynhap.Size = new global::System.Drawing.Size(189, 22);
			this.cmdupdatengaynhap.Text = "Sửa ngày nhập";
			this.cmdupdatengaynhap.Visible = false;
			this.cmdUpdateGiaBan.Name = "cmdUpdateGiaBan";
			this.cmdUpdateGiaBan.Size = new global::System.Drawing.Size(189, 22);
			this.cmdUpdateGiaBan.Text = "Sửa giá bán ";
			this.cmdUpdateGiaBan.Visible = false;
			this.cmdUpdateSolo.Name = "cmdUpdateSolo";
			this.cmdUpdateSolo.Size = new global::System.Drawing.Size(189, 22);
			this.cmdUpdateSolo.Text = "Sửa số lô";
			this.cmdUpdateSolo.Visible = false;
			this.cmdUpdateIdThuocKho.Name = "cmdUpdateIdThuocKho";
			this.cmdUpdateIdThuocKho.Size = new global::System.Drawing.Size(189, 22);
			this.cmdUpdateIdThuocKho.Text = "Sửa toàn bộ thông tin";
			this.cmdUpdateIdThuocKho.Click += new global::System.EventHandler(this.cmdUpdateIdThuocKho_Click);
			this.pnlNav.Controls.Add(this.lnkNgayhethan);
			this.pnlNav.Controls.Add(this.label2);
			this.pnlNav.Controls.Add(this.cmdDown);
			this.pnlNav.Controls.Add(this.cmdUp);
			this.pnlNav.Dock = global::System.Windows.Forms.DockStyle.Right;
			this.pnlNav.Location = new global::System.Drawing.Point(841, 64);
			this.pnlNav.Name = "pnlNav";
			this.pnlNav.Size = new global::System.Drawing.Size(161, 209);
			this.pnlNav.TabIndex = 5;
			this.lnkNgayhethan.Dock = global::System.Windows.Forms.DockStyle.Bottom;
			this.lnkNgayhethan.Font = new global::System.Drawing.Font("Arial", 9.75f, global::System.Drawing.FontStyle.Italic, global::System.Drawing.GraphicsUnit.Point, 0);
			this.lnkNgayhethan.Location = new global::System.Drawing.Point(0, 63);
			this.lnkNgayhethan.Name = "lnkNgayhethan";
			this.lnkNgayhethan.Size = new global::System.Drawing.Size(161, 55);
			this.lnkNgayhethan.TabIndex = 4;
			this.lnkNgayhethan.TabStop = true;
			this.lnkNgayhethan.Text = "Sắp xếp ưu tiên bán theo ngày hết hạn gần nhất?";
			this.label2.Dock = global::System.Windows.Forms.DockStyle.Bottom;
			this.label2.Font = new global::System.Drawing.Font("Arial", 9.75f, global::System.Drawing.FontStyle.Italic, global::System.Drawing.GraphicsUnit.Point, 0);
			this.label2.ForeColor = global::System.Drawing.Color.FromArgb(64, 64, 64);
			this.label2.Location = new global::System.Drawing.Point(0, 118);
			this.label2.Name = "label2";
			this.label2.Size = new global::System.Drawing.Size(161, 91);
			this.label2.TabIndex = 3;
			this.label2.Text = "Chú ý: Nếu 2 thuốc có cùng số thứ tự và ngày hết hạn khác nhau thì ưu tiên lấy ngày hết hạn gần nhất để bán trước";
			this.cmdDown.Anchor = (global::System.Windows.Forms.AnchorStyles.Top | global::System.Windows.Forms.AnchorStyles.Right);
			this.cmdDown.Image = (global::System.Drawing.Image)componentResourceManager.GetObject("cmdDown.Image");
			this.cmdDown.ImageSize = new global::System.Drawing.Size(32, 32);
			this.cmdDown.Location = new global::System.Drawing.Point(84, 3);
			this.cmdDown.Name = "cmdDown";
			this.cmdDown.Size = new global::System.Drawing.Size(74, 60);
			this.cmdDown.TabIndex = 2;
			this.cmdDown.VisualStyle = global::Janus.Windows.UI.VisualStyle.Office2007;
			this.cmdUp.Anchor = (global::System.Windows.Forms.AnchorStyles.Top | global::System.Windows.Forms.AnchorStyles.Right);
			this.cmdUp.Image = (global::System.Drawing.Image)componentResourceManager.GetObject("cmdUp.Image");
			this.cmdUp.ImageSize = new global::System.Drawing.Size(32, 32);
			this.cmdUp.Location = new global::System.Drawing.Point(6, 3);
			this.cmdUp.Name = "cmdUp";
			this.cmdUp.Size = new global::System.Drawing.Size(74, 60);
			this.cmdUp.TabIndex = 1;
			this.cmdUp.VisualStyle = global::Janus.Windows.UI.VisualStyle.Office2007;
			this.vbLine1._FontColor = global::System.Drawing.Color.Black;
			this.vbLine1.BackColor = global::System.Drawing.Color.Transparent;
			this.vbLine1.Dock = global::System.Windows.Forms.DockStyle.Top;
			this.vbLine1.Font = new global::System.Drawing.Font("Arial", 12f, global::System.Drawing.FontStyle.Bold, global::System.Drawing.GraphicsUnit.Point, 0);
			this.vbLine1.FontText = new global::System.Drawing.Font("Arial", 12f, global::System.Drawing.FontStyle.Bold);
			this.vbLine1.ForeColor = global::System.Drawing.Color.FromArgb(64, 64, 64);
			this.vbLine1.Location = new global::System.Drawing.Point(0, 0);
			this.vbLine1.Margin = new global::System.Windows.Forms.Padding(5);
			this.vbLine1.Name = "vbLine1";
			this.vbLine1.Size = new global::System.Drawing.Size(1002, 64);
			this.vbLine1.TabIndex = 4;
			this.vbLine1.YourText = "Điều chỉnh độ ưu tiên xuất thuốc trong kho";
			this.timer1.Interval = 1000;
			this.timer1.Tick += new global::System.EventHandler(this.timer1_Tick);
			this.toolTip1.IsBalloon = true;
			this.toolTip1.ToolTipTitle = "Trợ giúp";
			this.chkAutoupdate.Anchor = (global::System.Windows.Forms.AnchorStyles.Bottom | global::System.Windows.Forms.AnchorStyles.Left);
			this.chkAutoupdate.Checked = true;
			this.chkAutoupdate.CheckState = global::System.Windows.Forms.CheckState.Checked;
			this.chkAutoupdate.Font = new global::System.Drawing.Font("Arial", 9.75f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.chkAutoupdate.Location = new global::System.Drawing.Point(8, 695);
			this.chkAutoupdate.Name = "chkAutoupdate";
			this.chkAutoupdate.Size = new global::System.Drawing.Size(279, 23);
			this.chkAutoupdate.TabIndex = 6;
			this.chkAutoupdate.Text = "Tự động cập nhật không cần nhấn nút Lưu?";
			this.toolTip1.SetToolTip(this.chkAutoupdate, "Nếu chọn mục này thì dữ liệu sẽ được cập nhật ngay sau khi thay đổi giá trị thay vì phải nhấn nút Lưu thông tin");
			this.chkAutoupdate.VisualStyle = global::Janus.Windows.UI.VisualStyle.VS2005;
			this.cmdInTonKho.Anchor = (global::System.Windows.Forms.AnchorStyles.Bottom | global::System.Windows.Forms.AnchorStyles.Right);
			this.cmdInTonKho.Font = new global::System.Drawing.Font("Microsoft Sans Serif", 10f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.cmdInTonKho.Image = (global::System.Drawing.Image)componentResourceManager.GetObject("cmdInTonKho.Image");
			this.cmdInTonKho.ImageSize = new global::System.Drawing.Size(24, 24);
			this.cmdInTonKho.Location = new global::System.Drawing.Point(494, 694);
			this.cmdInTonKho.Name = "cmdInTonKho";
			this.cmdInTonKho.Size = new global::System.Drawing.Size(115, 31);
			this.cmdInTonKho.TabIndex = 7;
			this.cmdInTonKho.Text = "In tồn kho";
			this.cmdInTonKho.VisualStyle = global::Janus.Windows.UI.VisualStyle.Office2003;
			this.cmdInTonKho.Click += new global::System.EventHandler(this.cmdInTonKho_Click);
			this.dtNgayInPhieu.Anchor = (global::System.Windows.Forms.AnchorStyles.Bottom | global::System.Windows.Forms.AnchorStyles.Right);
			this.dtNgayInPhieu.CustomFormat = "dd/MM/yyyy";
			this.dtNgayInPhieu.DateFormat = global::Janus.Windows.CalendarCombo.DateFormat.Custom;
			this.dtNgayInPhieu.DropDownCalendar.Name = "";
			this.dtNgayInPhieu.DropDownCalendar.VisualStyle = global::Janus.Windows.CalendarCombo.VisualStyle.Office2003;
			this.dtNgayInPhieu.Font = new global::System.Drawing.Font("Arial", 9f);
			this.dtNgayInPhieu.Location = new global::System.Drawing.Point(893, 700);
			this.dtNgayInPhieu.Name = "dtNgayInPhieu";
			this.dtNgayInPhieu.ShowUpDown = true;
			this.dtNgayInPhieu.Size = new global::System.Drawing.Size(103, 21);
			this.dtNgayInPhieu.TabIndex = 123;
			this.dtNgayInPhieu.VisualStyle = global::Janus.Windows.CalendarCombo.VisualStyle.Office2003;
			this.label3.Anchor = (global::System.Windows.Forms.AnchorStyles.Bottom | global::System.Windows.Forms.AnchorStyles.Right);
			this.label3.AutoSize = true;
			this.label3.Font = new global::System.Drawing.Font("Arial", 9f);
			this.label3.Location = new global::System.Drawing.Point(839, 703);
			this.label3.Name = "label3";
			this.label3.Size = new global::System.Drawing.Size(51, 15);
			this.label3.TabIndex = 124;
			this.label3.Text = "Ngày in:";
			base.AutoScaleMode = global::System.Windows.Forms.AutoScaleMode.Inherit;
			base.ClientSize = new global::System.Drawing.Size(1008, 730);
			base.Controls.Add(this.dtNgayInPhieu);
			base.Controls.Add(this.label3);
			base.Controls.Add(this.cmdInTonKho);
			base.Controls.Add(this.chkAutoupdate);
			base.Controls.Add(this.uiGroupBox2);
			base.Controls.Add(this.uiGroupBox1);
			base.Controls.Add(this.cmdExit);
			base.Controls.Add(this.cmdSave);
			base.KeyPreview = true;
			base.Name = "FrmUpdateSoLuongTon";
			base.ShowIcon = false;
			base.StartPosition = global::System.Windows.Forms.FormStartPosition.CenterScreen;
			this.Text = "Xem và điều chỉnh ưu tiên bán thuốc trong kho";
			base.WindowState = global::System.Windows.Forms.FormWindowState.Maximized;
			base.Load += new global::System.EventHandler(this.frm_UpdateSoLuongTon_Load);
			base.KeyDown += new global::System.Windows.Forms.KeyEventHandler(this.frm_UpdateSoLuongTon_KeyDown);
			((global::System.ComponentModel.ISupportInitialize)this.uiGroupBox1).EndInit();
			this.uiGroupBox1.ResumeLayout(false);
			this.uiGroupBox1.PerformLayout();
			((global::System.ComponentModel.ISupportInitialize)this.uiGroupBox2).EndInit();
			this.uiGroupBox2.ResumeLayout(false);
			((global::System.ComponentModel.ISupportInitialize)this.grdList).EndInit();
			((global::System.ComponentModel.ISupportInitialize)this.grdKho).EndInit();
			this.pnlDieuchinh.ResumeLayout(false);
			this.pnlDieuchinh.PerformLayout();
			((global::System.ComponentModel.ISupportInitialize)this.grdDieuchinh).EndInit();
			this.ctxUpdate.ResumeLayout(false);
			this.pnlNav.ResumeLayout(false);
			base.ResumeLayout(false);
			base.PerformLayout();
		}

		// Token: 0x0400183D RID: 6205
		private global::System.ComponentModel.IContainer components = null;

		// Token: 0x0400183E RID: 6206
		private global::Janus.Windows.EditControls.UIButton cmdSave;

		// Token: 0x0400183F RID: 6207
		private global::Janus.Windows.EditControls.UIButton cmdExit;

		// Token: 0x04001840 RID: 6208
		private global::Janus.Windows.EditControls.UIGroupBox uiGroupBox1;

		// Token: 0x04001841 RID: 6209
		private global::Janus.Windows.EditControls.UIGroupBox uiGroupBox2;

		// Token: 0x04001842 RID: 6210
		private global::System.Windows.Forms.Label label1;

		// Token: 0x04001843 RID: 6211
		private global::System.Windows.Forms.Timer timer1;

		// Token: 0x04001844 RID: 6212
		private global::System.Windows.Forms.Panel pnlDieuchinh;

		// Token: 0x04001845 RID: 6213
		private global::Janus.Windows.EditControls.UICheckBox chkTamdung;

		// Token: 0x04001846 RID: 6214
		private global::Janus.Windows.GridEX.GridEX grdDieuchinh;

		// Token: 0x04001847 RID: 6215
		private global::System.Windows.Forms.Panel pnlNav;

		// Token: 0x04001848 RID: 6216
		private global::Janus.Windows.EditControls.UIButton cmdDown;

		// Token: 0x04001849 RID: 6217
		private global::Janus.Windows.EditControls.UIButton cmdUp;

		// Token: 0x0400184A RID: 6218
		private global::VNS.UCs.VBLine vbLine1;

		// Token: 0x0400184B RID: 6219
		private global::System.Windows.Forms.ToolTip toolTip1;

		// Token: 0x0400184C RID: 6220
		private global::System.Windows.Forms.Label label2;

		// Token: 0x0400184D RID: 6221
		private global::System.Windows.Forms.LinkLabel lnkNgayhethan;

		// Token: 0x0400184E RID: 6222
		private global::Janus.Windows.EditControls.UICheckBox chkAutoupdate;

		// Token: 0x0400184F RID: 6223
		private global::Janus.Windows.EditControls.UIButton cmdCauHinh;

		// Token: 0x04001850 RID: 6224
		private global::System.Windows.Forms.RadioButton optUutien;

		// Token: 0x04001851 RID: 6225
		private global::System.Windows.Forms.RadioButton optExpireDate;

		// Token: 0x04001852 RID: 6226
		private global::System.Windows.Forms.RadioButton optLIFO;

		// Token: 0x04001853 RID: 6227
		private global::System.Windows.Forms.RadioButton optFIFO;

		// Token: 0x04001854 RID: 6228
		private global::Janus.Windows.GridEX.GridEX grdList;

		// Token: 0x04001855 RID: 6229
		private global::Janus.Windows.GridEX.GridEX grdKho;

		// Token: 0x04001856 RID: 6230
		private global::Janus.Windows.EditControls.UIButton cmdRefresh;

		// Token: 0x04001857 RID: 6231
		private global::Janus.Windows.EditControls.UIButton cmdInTonKho;

		// Token: 0x04001858 RID: 6232
		private global::Janus.Windows.CalendarCombo.CalendarCombo dtNgayInPhieu;

		// Token: 0x04001859 RID: 6233
		private global::System.Windows.Forms.Label label3;

		// Token: 0x0400185A RID: 6234
		private global::System.Windows.Forms.ContextMenuStrip ctxUpdate;

		// Token: 0x0400185B RID: 6235
		private global::System.Windows.Forms.ToolStripMenuItem cmdUpdateGiaBan;

		// Token: 0x0400185C RID: 6236
		private global::System.Windows.Forms.ToolStripMenuItem cmdUpdateGiaNhap;

		// Token: 0x0400185D RID: 6237
		private global::System.Windows.Forms.ToolStripMenuItem cmdUpdateNgayHetHan;

		// Token: 0x0400185E RID: 6238
		private global::System.Windows.Forms.ToolStripMenuItem cmdupdatengaynhap;

		// Token: 0x0400185F RID: 6239
		private global::System.Windows.Forms.ToolStripMenuItem cmdUpdateSolo;

		// Token: 0x04001860 RID: 6240
		private global::System.Windows.Forms.ToolStripMenuItem cmdUpdateIdThuocKho;

		// Token: 0x04001861 RID: 6241
		private global::VNS.HIS.UCs.AutoCompleteTextbox txtkho;
	}
}
