namespace VNS.HIS.UI.NOITRU
{
	// Token: 0x020000D3 RID: 211
	public partial class frm_dmuc_giabuonggiuong : global::System.Windows.Forms.Form
	{
		// Token: 0x06001331 RID: 4913 RVA: 0x00261174 File Offset: 0x0025F374
		protected override void Dispose(bool disposing)
		{
			if (disposing && this.components != null)
			{
				this.components.Dispose();
			}
			base.Dispose(disposing);
		}

		// Token: 0x06001332 RID: 4914 RVA: 0x002611AC File Offset: 0x0025F3AC
		private void InitializeComponent()
		{
			this.components = new global::System.ComponentModel.Container();
			global::Janus.Windows.GridEX.GridEXLayout gridEXLayout = new global::Janus.Windows.GridEX.GridEXLayout();
			global::System.ComponentModel.ComponentResourceManager componentResourceManager = new global::System.ComponentModel.ComponentResourceManager(typeof(global::VNS.HIS.UI.NOITRU.frm_dmuc_giabuonggiuong));
			this.pnlTOP = new global::System.Windows.Forms.Panel();
			this.ribbonStatusBar1 = new global::Janus.Windows.Ribbon.RibbonStatusBar();
			this.labelCommand1 = new global::Janus.Windows.Ribbon.LabelCommand();
			this.labelCommand2 = new global::Janus.Windows.Ribbon.LabelCommand();
			this.labelCommand3 = new global::Janus.Windows.Ribbon.LabelCommand();
			this.labelCommand4 = new global::Janus.Windows.Ribbon.LabelCommand();
			this.labelCommand5 = new global::Janus.Windows.Ribbon.LabelCommand();
			this.labelCommand6 = new global::Janus.Windows.Ribbon.LabelCommand();
			this.pnlBottom = new global::System.Windows.Forms.Panel();
			this.cmdCancel = new global::Janus.Windows.EditControls.UIButton();
			this.cmdUpdate = new global::Janus.Windows.EditControls.UIButton();
			this.cmdNew = new global::Janus.Windows.EditControls.UIButton();
			this.cmdDelete = new global::Janus.Windows.EditControls.UIButton();
			this.cmdSave = new global::Janus.Windows.EditControls.UIButton();
			this.chkAutoNew = new global::Janus.Windows.EditControls.UICheckBox();
			this.pnlView = new global::System.Windows.Forms.Panel();
			this.uiTab1 = new global::Janus.Windows.UI.Tab.UITab();
			this.uiTabPage1 = new global::Janus.Windows.UI.Tab.UITabPage();
			this.txtGiakhac = new global::MaskedTextBox.MaskedTextBox();
			this.label15 = new global::System.Windows.Forms.Label();
			this.txtGiaBHYT = new global::MaskedTextBox.MaskedTextBox();
			this.label13 = new global::System.Windows.Forms.Label();
			this.txtGiaDV = new global::MaskedTextBox.MaskedTextBox();
			this.txtPTDT = new global::MaskedTextBox.MaskedTextBox();
			this.txtPTTT = new global::MaskedTextBox.MaskedTextBox();
			this.label6 = new global::System.Windows.Forms.Label();
			this.label8 = new global::System.Windows.Forms.Label();
			this.label14 = new global::System.Windows.Forms.Label();
			this.lblMsg = new global::System.Windows.Forms.Label();
			this.label4 = new global::System.Windows.Forms.Label();
			this.cbonhombaocao = new global::System.Windows.Forms.ComboBox();
			this.label5 = new global::System.Windows.Forms.Label();
			this.txtID = new global::Janus.Windows.GridEX.EditControls.EditBox();
			this.chkTrangthai = new global::Janus.Windows.EditControls.UICheckBox();
			this.label2 = new global::System.Windows.Forms.Label();
			this.txtSTT = new global::Janus.Windows.GridEX.EditControls.EditBox();
			this.txtTen = new global::Janus.Windows.GridEX.EditControls.EditBox();
			this.lblTen = new global::System.Windows.Forms.Label();
			this.label1 = new global::System.Windows.Forms.Label();
			this.txtMa = new global::Janus.Windows.GridEX.EditControls.EditBox();
			this.grdList = new global::Janus.Windows.GridEX.GridEX();
			this.contextMenuStrip1 = new global::System.Windows.Forms.ContextMenuStrip(this.components);
			this.mnuInsert = new global::System.Windows.Forms.ToolStripMenuItem();
			this.mnuUpdate = new global::System.Windows.Forms.ToolStripMenuItem();
			this.mnuDelete = new global::System.Windows.Forms.ToolStripMenuItem();
			this.toolStripMenuItem1 = new global::System.Windows.Forms.ToolStripSeparator();
			this.mnuPrint = new global::System.Windows.Forms.ToolStripMenuItem();
			this.mnuRefresh = new global::System.Windows.Forms.ToolStripMenuItem();
			this.chkChungGia = new global::Janus.Windows.EditControls.UICheckBox();
			this.pnlBottom.SuspendLayout();
			this.pnlView.SuspendLayout();
			((global::System.ComponentModel.ISupportInitialize)this.uiTab1).BeginInit();
			this.uiTab1.SuspendLayout();
			this.uiTabPage1.SuspendLayout();
			((global::System.ComponentModel.ISupportInitialize)this.grdList).BeginInit();
			this.contextMenuStrip1.SuspendLayout();
			base.SuspendLayout();
			this.pnlTOP.Dock = global::System.Windows.Forms.DockStyle.Top;
			this.pnlTOP.Location = new global::System.Drawing.Point(0, 0);
			this.pnlTOP.Name = "pnlTOP";
			this.pnlTOP.Size = new global::System.Drawing.Size(784, 0);
			this.pnlTOP.TabIndex = 0;
			this.ribbonStatusBar1.ImageSize = new global::System.Drawing.Size(16, 16);
			this.ribbonStatusBar1.LeftPanelCommands.AddRange(new global::Janus.Windows.Ribbon.CommandBase[]
			{
				this.labelCommand1,
				this.labelCommand2,
				this.labelCommand3,
				this.labelCommand4,
				this.labelCommand5,
				this.labelCommand6
			});
			this.ribbonStatusBar1.Location = new global::System.Drawing.Point(0, 539);
			this.ribbonStatusBar1.Name = "ribbonStatusBar1";
			this.ribbonStatusBar1.Office2007ColorScheme = global::Janus.Windows.Ribbon.Office2007ColorScheme.Custom;
			this.ribbonStatusBar1.Office2007CustomColor = global::System.Drawing.Color.FromArgb(64, 64, 64);
			this.ribbonStatusBar1.ShowToolTips = false;
			this.ribbonStatusBar1.Size = new global::System.Drawing.Size(784, 23);
			this.ribbonStatusBar1.SuperTipComponent.AutoPopDelay = 2000;
			this.ribbonStatusBar1.SuperTipComponent.ImageList = null;
			this.ribbonStatusBar1.TabIndex = 1;
			this.ribbonStatusBar1.Text = "ribbonStatusBar1";
			this.ribbonStatusBar1.UseCompatibleTextRendering = false;
			this.labelCommand1.Key = "labelCommand1";
			this.labelCommand1.Name = "labelCommand1";
			this.labelCommand1.Text = "Thêm mới(Ctrl+N)";
			this.labelCommand2.Key = "labelCommand2";
			this.labelCommand2.Name = "labelCommand2";
			this.labelCommand2.Text = "Cập nhật(Ctrl+E)";
			this.labelCommand3.Key = "labelCommand3";
			this.labelCommand3.Name = "labelCommand3";
			this.labelCommand3.Text = "Xóa(Ctrl+D)";
			this.labelCommand4.Key = "labelCommand4";
			this.labelCommand4.Name = "labelCommand4";
			this.labelCommand4.Text = "Ghi(Ctrl+S)";
			this.labelCommand5.Key = "labelCommand5";
			this.labelCommand5.Name = "labelCommand5";
			this.labelCommand5.Text = "In(Ctrl+P)";
			this.labelCommand6.Key = "labelCommand6";
			this.labelCommand6.Name = "labelCommand6";
			this.labelCommand6.Text = "Thoát(Esc)";
			this.pnlBottom.Controls.Add(this.cmdCancel);
			this.pnlBottom.Controls.Add(this.cmdUpdate);
			this.pnlBottom.Controls.Add(this.cmdNew);
			this.pnlBottom.Controls.Add(this.cmdDelete);
			this.pnlBottom.Controls.Add(this.cmdSave);
			this.pnlBottom.Controls.Add(this.chkAutoNew);
			this.pnlBottom.Dock = global::System.Windows.Forms.DockStyle.Bottom;
			this.pnlBottom.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.pnlBottom.Location = new global::System.Drawing.Point(0, 496);
			this.pnlBottom.Name = "pnlBottom";
			this.pnlBottom.Size = new global::System.Drawing.Size(784, 43);
			this.pnlBottom.TabIndex = 2;
			this.cmdCancel.Location = new global::System.Drawing.Point(677, 8);
			this.cmdCancel.Name = "cmdCancel";
			this.cmdCancel.Size = new global::System.Drawing.Size(89, 25);
			this.cmdCancel.TabIndex = 9;
			this.cmdCancel.Text = "Thoát";
			this.cmdUpdate.Location = new global::System.Drawing.Point(487, 8);
			this.cmdUpdate.Name = "cmdUpdate";
			this.cmdUpdate.Size = new global::System.Drawing.Size(89, 25);
			this.cmdUpdate.TabIndex = 1;
			this.cmdUpdate.Text = "Cập nhật";
			this.cmdNew.Location = new global::System.Drawing.Point(392, 8);
			this.cmdNew.Name = "cmdNew";
			this.cmdNew.Size = new global::System.Drawing.Size(89, 25);
			this.cmdNew.TabIndex = 0;
			this.cmdNew.Text = "Thêm mới";
			this.cmdDelete.Location = new global::System.Drawing.Point(582, 8);
			this.cmdDelete.Name = "cmdDelete";
			this.cmdDelete.Size = new global::System.Drawing.Size(89, 25);
			this.cmdDelete.TabIndex = 2;
			this.cmdDelete.Text = "Xóa";
			this.cmdSave.Location = new global::System.Drawing.Point(582, 8);
			this.cmdSave.Name = "cmdSave";
			this.cmdSave.Size = new global::System.Drawing.Size(89, 25);
			this.cmdSave.TabIndex = 8;
			this.cmdSave.Text = "Ghi";
			this.cmdSave.Visible = false;
			this.chkAutoNew.BackColor = global::System.Drawing.Color.Transparent;
			this.chkAutoNew.Location = new global::System.Drawing.Point(6, 12);
			this.chkAutoNew.Name = "chkAutoNew";
			this.chkAutoNew.Size = new global::System.Drawing.Size(186, 23);
			this.chkAutoNew.TabIndex = 12;
			this.chkAutoNew.TabStop = false;
			this.chkAutoNew.Text = "Cho phép thêm mới liên tục?";
			this.chkAutoNew.VisualStyle = global::Janus.Windows.UI.VisualStyle.VS2005;
			this.pnlView.Controls.Add(this.uiTab1);
			this.pnlView.Dock = global::System.Windows.Forms.DockStyle.Bottom;
			this.pnlView.Location = new global::System.Drawing.Point(0, 303);
			this.pnlView.Name = "pnlView";
			this.pnlView.Size = new global::System.Drawing.Size(784, 193);
			this.pnlView.TabIndex = 3;
			this.uiTab1.Dock = global::System.Windows.Forms.DockStyle.Fill;
			this.uiTab1.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.uiTab1.Location = new global::System.Drawing.Point(0, 0);
			this.uiTab1.Name = "uiTab1";
			this.uiTab1.Size = new global::System.Drawing.Size(784, 193);
			this.uiTab1.TabIndex = 0;
			this.uiTab1.TabPages.AddRange(new global::Janus.Windows.UI.Tab.UITabPage[]
			{
				this.uiTabPage1
			});
			this.uiTab1.VisualStyle = global::Janus.Windows.UI.Tab.TabVisualStyle.VS2005;
			this.uiTabPage1.Controls.Add(this.chkChungGia);
			this.uiTabPage1.Controls.Add(this.txtGiakhac);
			this.uiTabPage1.Controls.Add(this.label15);
			this.uiTabPage1.Controls.Add(this.txtGiaBHYT);
			this.uiTabPage1.Controls.Add(this.label13);
			this.uiTabPage1.Controls.Add(this.txtGiaDV);
			this.uiTabPage1.Controls.Add(this.txtPTDT);
			this.uiTabPage1.Controls.Add(this.txtPTTT);
			this.uiTabPage1.Controls.Add(this.label6);
			this.uiTabPage1.Controls.Add(this.label8);
			this.uiTabPage1.Controls.Add(this.label14);
			this.uiTabPage1.Controls.Add(this.lblMsg);
			this.uiTabPage1.Controls.Add(this.label4);
			this.uiTabPage1.Controls.Add(this.cbonhombaocao);
			this.uiTabPage1.Controls.Add(this.label5);
			this.uiTabPage1.Controls.Add(this.txtID);
			this.uiTabPage1.Controls.Add(this.chkTrangthai);
			this.uiTabPage1.Controls.Add(this.label2);
			this.uiTabPage1.Controls.Add(this.txtSTT);
			this.uiTabPage1.Controls.Add(this.txtTen);
			this.uiTabPage1.Controls.Add(this.lblTen);
			this.uiTabPage1.Controls.Add(this.label1);
			this.uiTabPage1.Controls.Add(this.txtMa);
			this.uiTabPage1.Location = new global::System.Drawing.Point(1, 23);
			this.uiTabPage1.Name = "uiTabPage1";
			this.uiTabPage1.Size = new global::System.Drawing.Size(782, 169);
			this.uiTabPage1.TabStop = true;
			this.uiTabPage1.Text = "Thông tin";
			this.txtGiakhac.BorderStyle = global::System.Windows.Forms.BorderStyle.FixedSingle;
			this.txtGiakhac.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.txtGiakhac.Location = new global::System.Drawing.Point(534, 66);
			this.txtGiakhac.Masked = global::MaskedTextBox.Mask.Decimal;
			this.txtGiakhac.Name = "txtGiakhac";
			this.txtGiakhac.Size = new global::System.Drawing.Size(89, 21);
			this.txtGiakhac.TabIndex = 5;
			this.txtGiakhac.TextAlign = global::System.Windows.Forms.HorizontalAlignment.Right;
			this.label15.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.label15.Location = new global::System.Drawing.Point(414, 68);
			this.label15.Name = "label15";
			this.label15.Size = new global::System.Drawing.Size(114, 15);
			this.label15.TabIndex = 1640;
			this.label15.Text = "Giá đối tượng khác";
			this.label15.TextAlign = global::System.Drawing.ContentAlignment.MiddleRight;
			this.txtGiaBHYT.BorderStyle = global::System.Windows.Forms.BorderStyle.FixedSingle;
			this.txtGiaBHYT.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.txtGiaBHYT.Location = new global::System.Drawing.Point(324, 66);
			this.txtGiaBHYT.Masked = global::MaskedTextBox.Mask.Decimal;
			this.txtGiaBHYT.Name = "txtGiaBHYT";
			this.txtGiaBHYT.Size = new global::System.Drawing.Size(89, 21);
			this.txtGiaBHYT.TabIndex = 4;
			this.txtGiaBHYT.TextAlign = global::System.Windows.Forms.HorizontalAlignment.Right;
			this.label13.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.label13.ForeColor = global::System.Drawing.Color.Red;
			this.label13.Location = new global::System.Drawing.Point(217, 68);
			this.label13.Name = "label13";
			this.label13.Size = new global::System.Drawing.Size(82, 15);
			this.label13.TabIndex = 1639;
			this.label13.Text = "Giá BHYT:";
			this.label13.TextAlign = global::System.Drawing.ContentAlignment.MiddleRight;
			this.txtGiaDV.BorderStyle = global::System.Windows.Forms.BorderStyle.FixedSingle;
			this.txtGiaDV.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.txtGiaDV.Location = new global::System.Drawing.Point(112, 66);
			this.txtGiaDV.Masked = global::MaskedTextBox.Mask.Decimal;
			this.txtGiaDV.Name = "txtGiaDV";
			this.txtGiaDV.Size = new global::System.Drawing.Size(98, 21);
			this.txtGiaDV.TabIndex = 3;
			this.txtGiaDV.TextAlign = global::System.Windows.Forms.HorizontalAlignment.Right;
			this.txtPTDT.BorderStyle = global::System.Windows.Forms.BorderStyle.FixedSingle;
			this.txtPTDT.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.txtPTDT.Location = new global::System.Drawing.Point(112, 93);
			this.txtPTDT.Masked = global::MaskedTextBox.Mask.Decimal;
			this.txtPTDT.Name = "txtPTDT";
			this.txtPTDT.Size = new global::System.Drawing.Size(99, 21);
			this.txtPTDT.TabIndex = 6;
			this.txtPTDT.TextAlign = global::System.Windows.Forms.HorizontalAlignment.Right;
			this.txtPTTT.BorderStyle = global::System.Windows.Forms.BorderStyle.FixedSingle;
			this.txtPTTT.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.txtPTTT.Location = new global::System.Drawing.Point(324, 93);
			this.txtPTTT.Masked = global::MaskedTextBox.Mask.Decimal;
			this.txtPTTT.Name = "txtPTTT";
			this.txtPTTT.Size = new global::System.Drawing.Size(89, 21);
			this.txtPTTT.TabIndex = 7;
			this.txtPTTT.TextAlign = global::System.Windows.Forms.HorizontalAlignment.Right;
			this.label6.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.label6.Location = new global::System.Drawing.Point(231, 96);
			this.label6.Name = "label6";
			this.label6.Size = new global::System.Drawing.Size(77, 15);
			this.label6.TabIndex = 1638;
			this.label6.Text = "Phụ thu TT:";
			this.label6.TextAlign = global::System.Drawing.ContentAlignment.MiddleRight;
			this.label8.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.label8.Location = new global::System.Drawing.Point(12, 96);
			this.label8.Name = "label8";
			this.label8.Size = new global::System.Drawing.Size(94, 15);
			this.label8.TabIndex = 1637;
			this.label8.Text = "Phụ thu ĐT";
			this.label8.TextAlign = global::System.Drawing.ContentAlignment.MiddleRight;
			this.label14.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.label14.ForeColor = global::System.Drawing.Color.Red;
			this.label14.Location = new global::System.Drawing.Point(12, 68);
			this.label14.Name = "label14";
			this.label14.Size = new global::System.Drawing.Size(94, 15);
			this.label14.TabIndex = 1636;
			this.label14.Text = "Giá Dịch vụ";
			this.label14.TextAlign = global::System.Drawing.ContentAlignment.MiddleRight;
			this.lblMsg.BackColor = global::System.Drawing.Color.Transparent;
			this.lblMsg.Location = new global::System.Drawing.Point(400, 135);
			this.lblMsg.Name = "lblMsg";
			this.lblMsg.Size = new global::System.Drawing.Size(380, 23);
			this.lblMsg.TabIndex = 9;
			this.lblMsg.TextAlign = global::System.Drawing.ContentAlignment.MiddleRight;
			this.label4.BackColor = global::System.Drawing.Color.Transparent;
			this.label4.Font = new global::System.Drawing.Font("Arial", 9.75f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.label4.Location = new global::System.Drawing.Point(419, 96);
			this.label4.Name = "label4";
			this.label4.Size = new global::System.Drawing.Size(109, 23);
			this.label4.TabIndex = 100;
			this.label4.Text = "Nhóm báo cáo";
			this.label4.TextAlign = global::System.Drawing.ContentAlignment.MiddleRight;
			this.cbonhombaocao.DropDownStyle = global::System.Windows.Forms.ComboBoxStyle.DropDownList;
			this.cbonhombaocao.Font = new global::System.Drawing.Font("Arial", 9.75f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.cbonhombaocao.FormattingEnabled = true;
			this.cbonhombaocao.Location = new global::System.Drawing.Point(534, 93);
			this.cbonhombaocao.Name = "cbonhombaocao";
			this.cbonhombaocao.Size = new global::System.Drawing.Size(231, 24);
			this.cbonhombaocao.TabIndex = 8;
			this.label5.BackColor = global::System.Drawing.Color.Transparent;
			this.label5.ForeColor = global::System.Drawing.Color.FromArgb(192, 0, 0);
			this.label5.Location = new global::System.Drawing.Point(1, 12);
			this.label5.Name = "label5";
			this.label5.Size = new global::System.Drawing.Size(109, 23);
			this.label5.TabIndex = 14;
			this.label5.Text = "ID";
			this.label5.TextAlign = global::System.Drawing.ContentAlignment.MiddleRight;
			this.txtID.Location = new global::System.Drawing.Point(112, 14);
			this.txtID.MaxLength = 20;
			this.txtID.Name = "txtID";
			this.txtID.Size = new global::System.Drawing.Size(98, 21);
			this.txtID.TabIndex = 0;
			this.chkTrangthai.BackColor = global::System.Drawing.Color.Transparent;
			this.chkTrangthai.Location = new global::System.Drawing.Point(112, 120);
			this.chkTrangthai.Name = "chkTrangthai";
			this.chkTrangthai.Size = new global::System.Drawing.Size(126, 23);
			this.chkTrangthai.TabIndex = 9;
			this.chkTrangthai.TabStop = false;
			this.chkTrangthai.Text = "Đang sử dụng?";
			this.chkTrangthai.VisualStyle = global::Janus.Windows.UI.VisualStyle.VS2005;
			this.label2.BackColor = global::System.Drawing.Color.Transparent;
			this.label2.ForeColor = global::System.Drawing.Color.FromArgb(192, 0, 0);
			this.label2.Location = new global::System.Drawing.Point(419, 12);
			this.label2.Name = "label2";
			this.label2.Size = new global::System.Drawing.Size(109, 23);
			this.label2.TabIndex = 5;
			this.label2.Text = "STT hiển thị:";
			this.label2.TextAlign = global::System.Drawing.ContentAlignment.MiddleRight;
			this.txtSTT.Location = new global::System.Drawing.Point(534, 14);
			this.txtSTT.MaxLength = 10;
			this.txtSTT.Name = "txtSTT";
			this.txtSTT.Size = new global::System.Drawing.Size(89, 21);
			this.txtSTT.TabIndex = 1;
			this.txtSTT.TabStop = false;
			this.txtTen.Location = new global::System.Drawing.Point(112, 39);
			this.txtTen.MaxLength = 255;
			this.txtTen.Name = "txtTen";
			this.txtTen.Size = new global::System.Drawing.Size(511, 21);
			this.txtTen.TabIndex = 2;
			this.lblTen.BackColor = global::System.Drawing.Color.Transparent;
			this.lblTen.ForeColor = global::System.Drawing.Color.FromArgb(192, 0, 0);
			this.lblTen.Location = new global::System.Drawing.Point(1, 39);
			this.lblTen.Name = "lblTen";
			this.lblTen.Size = new global::System.Drawing.Size(109, 16);
			this.lblTen.TabIndex = 2;
			this.lblTen.Text = "Tên giá:";
			this.lblTen.TextAlign = global::System.Drawing.ContentAlignment.MiddleRight;
			this.label1.BackColor = global::System.Drawing.Color.Transparent;
			this.label1.ForeColor = global::System.Drawing.Color.FromArgb(192, 0, 0);
			this.label1.Location = new global::System.Drawing.Point(255, 12);
			this.label1.Name = "label1";
			this.label1.Size = new global::System.Drawing.Size(54, 23);
			this.label1.TabIndex = 1;
			this.label1.Text = "Mã giá:";
			this.label1.TextAlign = global::System.Drawing.ContentAlignment.MiddleRight;
			this.txtMa.Location = new global::System.Drawing.Point(324, 14);
			this.txtMa.MaxLength = 20;
			this.txtMa.Name = "txtMa";
			this.txtMa.Size = new global::System.Drawing.Size(89, 21);
			this.txtMa.TabIndex = 0;
			this.grdList.AutomaticSort = false;
			this.grdList.ContextMenuStrip = this.contextMenuStrip1;
			gridEXLayout.LayoutString = componentResourceManager.GetString("grdList_DesignTimeLayout.LayoutString");
			this.grdList.DesignTimeLayout = gridEXLayout;
			this.grdList.Dock = global::System.Windows.Forms.DockStyle.Fill;
			this.grdList.DynamicFiltering = true;
			this.grdList.EnterKeyBehavior = global::Janus.Windows.GridEX.EnterKeyBehavior.None;
			this.grdList.FilterMode = global::Janus.Windows.GridEX.FilterMode.Automatic;
			this.grdList.FilterRowButtonStyle = global::Janus.Windows.GridEX.FilterRowButtonStyle.None;
			this.grdList.FilterRowUpdateMode = global::Janus.Windows.GridEX.FilterRowUpdateMode.WhenValueChanges;
			this.grdList.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.grdList.FrozenColumns = 2;
			this.grdList.GroupByBoxVisible = false;
			this.grdList.HideSelection = global::Janus.Windows.GridEX.HideSelection.Highlight;
			this.grdList.IncrementalSearchMode = global::Janus.Windows.GridEX.IncrementalSearchMode.FirstCharacter;
			this.grdList.Location = new global::System.Drawing.Point(0, 0);
			this.grdList.Name = "grdList";
			this.grdList.RecordNavigator = true;
			this.grdList.RowHeaders = global::Janus.Windows.GridEX.InheritableBoolean.True;
			this.grdList.SelectedFormatStyle.BackColor = global::System.Drawing.Color.SteelBlue;
			this.grdList.Size = new global::System.Drawing.Size(784, 303);
			this.grdList.TabIndex = 5;
			this.grdList.TabStop = false;
			this.grdList.VisualStyle = global::Janus.Windows.GridEX.VisualStyle.VS2005;
			this.contextMenuStrip1.Items.AddRange(new global::System.Windows.Forms.ToolStripItem[]
			{
				this.mnuInsert,
				this.mnuUpdate,
				this.mnuDelete,
				this.toolStripMenuItem1,
				this.mnuPrint,
				this.mnuRefresh
			});
			this.contextMenuStrip1.Name = "contextMenuStrip1";
			this.contextMenuStrip1.Size = new global::System.Drawing.Size(142, 120);
			this.mnuInsert.Name = "mnuInsert";
			this.mnuInsert.Size = new global::System.Drawing.Size(141, 22);
			this.mnuInsert.Text = "Thêm mới";
			this.mnuUpdate.Name = "mnuUpdate";
			this.mnuUpdate.Size = new global::System.Drawing.Size(141, 22);
			this.mnuUpdate.Text = "Cập nhật";
			this.mnuDelete.Name = "mnuDelete";
			this.mnuDelete.Size = new global::System.Drawing.Size(141, 22);
			this.mnuDelete.Text = "Xóa";
			this.toolStripMenuItem1.Name = "toolStripMenuItem1";
			this.toolStripMenuItem1.Size = new global::System.Drawing.Size(138, 6);
			this.mnuPrint.Name = "mnuPrint";
			this.mnuPrint.Size = new global::System.Drawing.Size(141, 22);
			this.mnuPrint.Text = "In danh sách";
			this.mnuRefresh.Name = "mnuRefresh";
			this.mnuRefresh.Size = new global::System.Drawing.Size(141, 22);
			this.mnuRefresh.Text = "Refresh (F5)";
			this.chkChungGia.Checked = true;
			this.chkChungGia.CheckState = global::System.Windows.Forms.CheckState.Checked;
			this.chkChungGia.Location = new global::System.Drawing.Point(324, 120);
			this.chkChungGia.Name = "chkChungGia";
			this.chkChungGia.Size = new global::System.Drawing.Size(142, 23);
			this.chkChungGia.TabIndex = 1641;
			this.chkChungGia.TabStop = false;
			this.chkChungGia.Text = "Áp dụng chung giá?";
			base.AutoScaleDimensions = new global::System.Drawing.SizeF(6f, 13f);
			base.AutoScaleMode = global::System.Windows.Forms.AutoScaleMode.Font;
			base.ClientSize = new global::System.Drawing.Size(784, 562);
			base.Controls.Add(this.grdList);
			base.Controls.Add(this.pnlView);
			base.Controls.Add(this.pnlBottom);
			base.Controls.Add(this.ribbonStatusBar1);
			base.Controls.Add(this.pnlTOP);
			base.KeyPreview = true;
			base.MaximizeBox = false;
			base.Name = "frm_dmuc_giabuonggiuong";
			base.ShowIcon = false;
			base.StartPosition = global::System.Windows.Forms.FormStartPosition.CenterScreen;
			this.Text = "Quản lý giá buồng giường nội trú";
			this.pnlBottom.ResumeLayout(false);
			this.pnlView.ResumeLayout(false);
			((global::System.ComponentModel.ISupportInitialize)this.uiTab1).EndInit();
			this.uiTab1.ResumeLayout(false);
			this.uiTabPage1.ResumeLayout(false);
			this.uiTabPage1.PerformLayout();
			((global::System.ComponentModel.ISupportInitialize)this.grdList).EndInit();
			this.contextMenuStrip1.ResumeLayout(false);
			base.ResumeLayout(false);
		}

		// Token: 0x0400209C RID: 8348
		private global::System.ComponentModel.IContainer components = null;

		// Token: 0x0400209D RID: 8349
		private global::System.Windows.Forms.Panel pnlTOP;

		// Token: 0x0400209E RID: 8350
		private global::Janus.Windows.Ribbon.RibbonStatusBar ribbonStatusBar1;

		// Token: 0x0400209F RID: 8351
		private global::System.Windows.Forms.Panel pnlBottom;

		// Token: 0x040020A0 RID: 8352
		private global::System.Windows.Forms.Panel pnlView;

		// Token: 0x040020A1 RID: 8353
		public global::Janus.Windows.GridEX.GridEX grdList;

		// Token: 0x040020A2 RID: 8354
		private global::Janus.Windows.EditControls.UIButton cmdSave;

		// Token: 0x040020A3 RID: 8355
		private global::Janus.Windows.EditControls.UIButton cmdCancel;

		// Token: 0x040020A4 RID: 8356
		private global::Janus.Windows.EditControls.UIButton cmdDelete;

		// Token: 0x040020A5 RID: 8357
		private global::Janus.Windows.EditControls.UIButton cmdUpdate;

		// Token: 0x040020A6 RID: 8358
		private global::Janus.Windows.EditControls.UIButton cmdNew;

		// Token: 0x040020A7 RID: 8359
		private global::Janus.Windows.UI.Tab.UITab uiTab1;

		// Token: 0x040020A8 RID: 8360
		private global::Janus.Windows.UI.Tab.UITabPage uiTabPage1;

		// Token: 0x040020A9 RID: 8361
		private global::Janus.Windows.Ribbon.LabelCommand labelCommand1;

		// Token: 0x040020AA RID: 8362
		private global::Janus.Windows.Ribbon.LabelCommand labelCommand2;

		// Token: 0x040020AB RID: 8363
		private global::Janus.Windows.GridEX.EditControls.EditBox txtTen;

		// Token: 0x040020AC RID: 8364
		private global::System.Windows.Forms.Label lblTen;

		// Token: 0x040020AD RID: 8365
		private global::System.Windows.Forms.Label label1;

		// Token: 0x040020AE RID: 8366
		private global::Janus.Windows.GridEX.EditControls.EditBox txtMa;

		// Token: 0x040020AF RID: 8367
		private global::Janus.Windows.Ribbon.LabelCommand labelCommand3;

		// Token: 0x040020B0 RID: 8368
		private global::Janus.Windows.Ribbon.LabelCommand labelCommand4;

		// Token: 0x040020B1 RID: 8369
		private global::Janus.Windows.Ribbon.LabelCommand labelCommand5;

		// Token: 0x040020B2 RID: 8370
		private global::Janus.Windows.Ribbon.LabelCommand labelCommand6;

		// Token: 0x040020B3 RID: 8371
		private global::Janus.Windows.EditControls.UICheckBox chkTrangthai;

		// Token: 0x040020B4 RID: 8372
		private global::System.Windows.Forms.Label label2;

		// Token: 0x040020B5 RID: 8373
		private global::Janus.Windows.GridEX.EditControls.EditBox txtSTT;

		// Token: 0x040020B6 RID: 8374
		private global::System.Windows.Forms.Label lblMsg;

		// Token: 0x040020B7 RID: 8375
		private global::Janus.Windows.EditControls.UICheckBox chkAutoNew;

		// Token: 0x040020B8 RID: 8376
		private global::System.Windows.Forms.ContextMenuStrip contextMenuStrip1;

		// Token: 0x040020B9 RID: 8377
		private global::System.Windows.Forms.ToolStripMenuItem mnuInsert;

		// Token: 0x040020BA RID: 8378
		private global::System.Windows.Forms.ToolStripMenuItem mnuUpdate;

		// Token: 0x040020BB RID: 8379
		private global::System.Windows.Forms.ToolStripMenuItem mnuDelete;

		// Token: 0x040020BC RID: 8380
		private global::System.Windows.Forms.ToolStripSeparator toolStripMenuItem1;

		// Token: 0x040020BD RID: 8381
		private global::System.Windows.Forms.ToolStripMenuItem mnuPrint;

		// Token: 0x040020BE RID: 8382
		private global::System.Windows.Forms.ToolStripMenuItem mnuRefresh;

		// Token: 0x040020BF RID: 8383
		private global::System.Windows.Forms.Label label5;

		// Token: 0x040020C0 RID: 8384
		private global::Janus.Windows.GridEX.EditControls.EditBox txtID;

		// Token: 0x040020C1 RID: 8385
		private global::System.Windows.Forms.Label label4;

		// Token: 0x040020C2 RID: 8386
		private global::System.Windows.Forms.ComboBox cbonhombaocao;

		// Token: 0x040020C3 RID: 8387
		private global::MaskedTextBox.MaskedTextBox txtGiakhac;

		// Token: 0x040020C4 RID: 8388
		internal global::System.Windows.Forms.Label label15;

		// Token: 0x040020C5 RID: 8389
		private global::MaskedTextBox.MaskedTextBox txtGiaBHYT;

		// Token: 0x040020C6 RID: 8390
		internal global::System.Windows.Forms.Label label13;

		// Token: 0x040020C7 RID: 8391
		private global::MaskedTextBox.MaskedTextBox txtGiaDV;

		// Token: 0x040020C8 RID: 8392
		private global::MaskedTextBox.MaskedTextBox txtPTDT;

		// Token: 0x040020C9 RID: 8393
		private global::MaskedTextBox.MaskedTextBox txtPTTT;

		// Token: 0x040020CA RID: 8394
		internal global::System.Windows.Forms.Label label6;

		// Token: 0x040020CB RID: 8395
		internal global::System.Windows.Forms.Label label8;

		// Token: 0x040020CC RID: 8396
		internal global::System.Windows.Forms.Label label14;

		// Token: 0x040020CD RID: 8397
		private global::Janus.Windows.EditControls.UICheckBox chkChungGia;
	}
}
