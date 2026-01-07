namespace VNS.HIS.UI.Forms.NGOAITRU
{
	// Token: 0x020000C9 RID: 201
	public partial class frm_KCB_Lapphieuhen_Tiemchung : global::System.Windows.Forms.Form
	{
		// Token: 0x060011C0 RID: 4544 RVA: 0x00228D08 File Offset: 0x00226F08
		protected override void Dispose(bool disposing)
		{
			if (disposing && this.components != null)
			{
				this.components.Dispose();
			}
			base.Dispose(disposing);
		}

		// Token: 0x060011C1 RID: 4545 RVA: 0x00228D40 File Offset: 0x00226F40
		private void InitializeComponent()
		{
			this.components = new global::System.ComponentModel.Container();
			global::Janus.Windows.GridEX.GridEXLayout gridEXLayout = new global::Janus.Windows.GridEX.GridEXLayout();
			global::System.ComponentModel.ComponentResourceManager componentResourceManager = new global::System.ComponentModel.ComponentResourceManager(typeof(global::VNS.HIS.UI.Forms.NGOAITRU.frm_KCB_Lapphieuhen_Tiemchung));
			this.grdList = new global::Janus.Windows.GridEX.GridEX();
			this.ctxDel = new global::System.Windows.Forms.ContextMenuStrip(this.components);
			this.mnuDelete = new global::System.Windows.Forms.ToolStripMenuItem();
			this.panel1 = new global::System.Windows.Forms.Panel();
			this.txtMaluotkham = new global::Janus.Windows.GridEX.EditControls.EditBox();
			this.label18 = new global::System.Windows.Forms.Label();
			this.lblMsg = new global::System.Windows.Forms.Label();
			this.cmdSettings = new global::Janus.Windows.EditControls.UIButton();
			this.chkMuihen = new global::Janus.Windows.EditControls.UICheckBox();
			this.label12 = new global::System.Windows.Forms.Label();
			this.cmdPrint = new global::Janus.Windows.EditControls.UIButton();
			this.cmdSave = new global::Janus.Windows.EditControls.UIButton();
			this.cmdExit = new global::Janus.Windows.EditControls.UIButton();
			this.lblNgaytiem5 = new global::System.Windows.Forms.Label();
			this.dtpNgaytiem5 = new global::System.Windows.Forms.DateTimePicker();
			this.lblNguoitiem5 = new global::System.Windows.Forms.Label();
			this.dtpNgayhen5 = new global::System.Windows.Forms.DateTimePicker();
			this.chkMuithu5 = new global::Janus.Windows.EditControls.UICheckBox();
			this.cmdChuatiem5 = new global::Janus.Windows.EditControls.UIButton();
			this.cmdDatiem5 = new global::Janus.Windows.EditControls.UIButton();
			this.lblNgaytiem4 = new global::System.Windows.Forms.Label();
			this.dtpNgaytiem4 = new global::System.Windows.Forms.DateTimePicker();
			this.lblNguoitiem4 = new global::System.Windows.Forms.Label();
			this.dtpNgayhen4 = new global::System.Windows.Forms.DateTimePicker();
			this.chkMuithu4 = new global::Janus.Windows.EditControls.UICheckBox();
			this.cmdChuatiem4 = new global::Janus.Windows.EditControls.UIButton();
			this.cmdDatiem4 = new global::Janus.Windows.EditControls.UIButton();
			this.lblNgaytiem3 = new global::System.Windows.Forms.Label();
			this.dtpNgaytiem3 = new global::System.Windows.Forms.DateTimePicker();
			this.lblNguoitiem3 = new global::System.Windows.Forms.Label();
			this.dtpNgayhen3 = new global::System.Windows.Forms.DateTimePicker();
			this.chkMuithu3 = new global::Janus.Windows.EditControls.UICheckBox();
			this.cmdChuatiem3 = new global::Janus.Windows.EditControls.UIButton();
			this.cmdDatiem3 = new global::Janus.Windows.EditControls.UIButton();
			this.lblNgaytiem2 = new global::System.Windows.Forms.Label();
			this.dtpNgaytiem2 = new global::System.Windows.Forms.DateTimePicker();
			this.lblNguoitiem2 = new global::System.Windows.Forms.Label();
			this.dtpNgayhen2 = new global::System.Windows.Forms.DateTimePicker();
			this.chkMuithu2 = new global::Janus.Windows.EditControls.UICheckBox();
			this.cmdChuatiem2 = new global::Janus.Windows.EditControls.UIButton();
			this.cmdDatiem2 = new global::Janus.Windows.EditControls.UIButton();
			this.lblNgaytiem1 = new global::System.Windows.Forms.Label();
			this.dtpNgaytiem1 = new global::System.Windows.Forms.DateTimePicker();
			this.lblNguoitiem1 = new global::System.Windows.Forms.Label();
			this.cmdAccept = new global::Janus.Windows.EditControls.UIButton();
			this.dtpNgayhen1 = new global::System.Windows.Forms.DateTimePicker();
			this.label9 = new global::System.Windows.Forms.Label();
			this.chkMuithu1 = new global::Janus.Windows.EditControls.UICheckBox();
			this.cmdChuatiem1 = new global::Janus.Windows.EditControls.UIButton();
			this.cmdDatiem1 = new global::Janus.Windows.EditControls.UIButton();
			this.txtSongay = new global::MaskedTextBox.MaskedTextBox();
			this.vbLine1 = new global::VNS.UCs.VBLine();
			this.vbLine2 = new global::VNS.UCs.VBLine();
			this.txtNguoitiem5 = new global::VNS.HIS.UCs.AutoCompleteTextbox();
			this.txtNguoitiem4 = new global::VNS.HIS.UCs.AutoCompleteTextbox();
			this.txtNguoitiem3 = new global::VNS.HIS.UCs.AutoCompleteTextbox();
			this.txtNguoitiem2 = new global::VNS.HIS.UCs.AutoCompleteTextbox();
			this.txtNguoitiem1 = new global::VNS.HIS.UCs.AutoCompleteTextbox();
			this.txtDichvuTiemchung = new global::VNS.HIS.UCs.AutoCompleteTextbox_Danhmucchung();
			this.txttest = new global::VNS.HIS.UCs.AutoCompleteTextbox_Danhmucchung();
			((global::System.ComponentModel.ISupportInitialize)this.grdList).BeginInit();
			this.ctxDel.SuspendLayout();
			this.panel1.SuspendLayout();
			base.SuspendLayout();
			this.grdList.ContextMenuStrip = this.ctxDel;
			gridEXLayout.LayoutString = componentResourceManager.GetString("grdList_DesignTimeLayout.LayoutString");
			this.grdList.DesignTimeLayout = gridEXLayout;
			this.grdList.Dock = global::System.Windows.Forms.DockStyle.Left;
			this.grdList.EnterKeyBehavior = global::Janus.Windows.GridEX.EnterKeyBehavior.None;
			this.grdList.Font = new global::System.Drawing.Font("Arial", 9f);
			this.grdList.GroupByBoxVisible = false;
			this.grdList.GroupRowFormatStyle.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Bold);
			this.grdList.GroupTotalRowFormatStyle.BackColor = global::System.Drawing.Color.White;
			this.grdList.HideSelection = global::Janus.Windows.GridEX.HideSelection.Highlight;
			this.grdList.Location = new global::System.Drawing.Point(0, 0);
			this.grdList.Name = "grdList";
			this.grdList.RowFormatStyle.Font = new global::System.Drawing.Font("Arial", 9f);
			this.grdList.RowHeaders = global::Janus.Windows.GridEX.InheritableBoolean.True;
			this.grdList.SelectedFormatStyle.BackColor = global::System.Drawing.Color.SteelBlue;
			this.grdList.Size = new global::System.Drawing.Size(364, 562);
			this.grdList.TabIndex = 549;
			this.grdList.TotalRowFormatStyle.BackColor = global::System.Drawing.Color.White;
			this.grdList.TotalRowFormatStyle.Font = new global::System.Drawing.Font("Microsoft Sans Serif", 9.75f, global::System.Drawing.FontStyle.Bold);
			this.grdList.TotalRowFormatStyle.FontBold = global::Janus.Windows.GridEX.TriState.True;
			this.grdList.TotalRowPosition = global::Janus.Windows.GridEX.TotalRowPosition.BottomFixed;
			this.grdList.UseGroupRowSelector = true;
			this.grdList.VisualStyle = global::Janus.Windows.GridEX.VisualStyle.VS2005;
			this.grdList.FormattingRow += new global::Janus.Windows.GridEX.RowLoadEventHandler(this.grdList_FormattingRow);
			this.ctxDel.Items.AddRange(new global::System.Windows.Forms.ToolStripItem[]
			{
				this.mnuDelete
			});
			this.ctxDel.Name = "ctxDel";
			this.ctxDel.Size = new global::System.Drawing.Size(95, 26);
			this.mnuDelete.Name = "mnuDelete";
			this.mnuDelete.Size = new global::System.Drawing.Size(94, 22);
			this.mnuDelete.Text = "Xóa";
			this.panel1.Controls.Add(this.txttest);
			this.panel1.Controls.Add(this.txtMaluotkham);
			this.panel1.Controls.Add(this.label18);
			this.panel1.Controls.Add(this.lblMsg);
			this.panel1.Controls.Add(this.cmdSettings);
			this.panel1.Controls.Add(this.chkMuihen);
			this.panel1.Controls.Add(this.label12);
			this.panel1.Controls.Add(this.txtSongay);
			this.panel1.Controls.Add(this.vbLine1);
			this.panel1.Controls.Add(this.vbLine2);
			this.panel1.Controls.Add(this.cmdPrint);
			this.panel1.Controls.Add(this.cmdSave);
			this.panel1.Controls.Add(this.cmdExit);
			this.panel1.Controls.Add(this.lblNgaytiem5);
			this.panel1.Controls.Add(this.dtpNgaytiem5);
			this.panel1.Controls.Add(this.txtNguoitiem5);
			this.panel1.Controls.Add(this.lblNguoitiem5);
			this.panel1.Controls.Add(this.dtpNgayhen5);
			this.panel1.Controls.Add(this.chkMuithu5);
			this.panel1.Controls.Add(this.cmdChuatiem5);
			this.panel1.Controls.Add(this.cmdDatiem5);
			this.panel1.Controls.Add(this.lblNgaytiem4);
			this.panel1.Controls.Add(this.dtpNgaytiem4);
			this.panel1.Controls.Add(this.txtNguoitiem4);
			this.panel1.Controls.Add(this.lblNguoitiem4);
			this.panel1.Controls.Add(this.dtpNgayhen4);
			this.panel1.Controls.Add(this.chkMuithu4);
			this.panel1.Controls.Add(this.cmdChuatiem4);
			this.panel1.Controls.Add(this.cmdDatiem4);
			this.panel1.Controls.Add(this.lblNgaytiem3);
			this.panel1.Controls.Add(this.dtpNgaytiem3);
			this.panel1.Controls.Add(this.txtNguoitiem3);
			this.panel1.Controls.Add(this.lblNguoitiem3);
			this.panel1.Controls.Add(this.dtpNgayhen3);
			this.panel1.Controls.Add(this.chkMuithu3);
			this.panel1.Controls.Add(this.cmdChuatiem3);
			this.panel1.Controls.Add(this.cmdDatiem3);
			this.panel1.Controls.Add(this.lblNgaytiem2);
			this.panel1.Controls.Add(this.dtpNgaytiem2);
			this.panel1.Controls.Add(this.txtNguoitiem2);
			this.panel1.Controls.Add(this.lblNguoitiem2);
			this.panel1.Controls.Add(this.dtpNgayhen2);
			this.panel1.Controls.Add(this.chkMuithu2);
			this.panel1.Controls.Add(this.cmdChuatiem2);
			this.panel1.Controls.Add(this.cmdDatiem2);
			this.panel1.Controls.Add(this.lblNgaytiem1);
			this.panel1.Controls.Add(this.dtpNgaytiem1);
			this.panel1.Controls.Add(this.txtNguoitiem1);
			this.panel1.Controls.Add(this.lblNguoitiem1);
			this.panel1.Controls.Add(this.cmdAccept);
			this.panel1.Controls.Add(this.dtpNgayhen1);
			this.panel1.Controls.Add(this.txtDichvuTiemchung);
			this.panel1.Controls.Add(this.label9);
			this.panel1.Controls.Add(this.chkMuithu1);
			this.panel1.Controls.Add(this.cmdChuatiem1);
			this.panel1.Controls.Add(this.cmdDatiem1);
			this.panel1.Dock = global::System.Windows.Forms.DockStyle.Fill;
			this.panel1.Location = new global::System.Drawing.Point(364, 0);
			this.panel1.Name = "panel1";
			this.panel1.Size = new global::System.Drawing.Size(520, 562);
			this.panel1.TabIndex = 550;
			this.txtMaluotkham.BackColor = global::System.Drawing.Color.White;
			this.txtMaluotkham.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Bold, global::System.Drawing.GraphicsUnit.Point, 0);
			this.txtMaluotkham.Location = new global::System.Drawing.Point(150, 23);
			this.txtMaluotkham.MaxLength = 8;
			this.txtMaluotkham.Name = "txtMaluotkham";
			this.txtMaluotkham.Size = new global::System.Drawing.Size(163, 21);
			this.txtMaluotkham.TabIndex = 0;
			this.txtMaluotkham.TextAlignment = global::Janus.Windows.GridEX.TextAlignment.Center;
			this.txtMaluotkham.VisualStyle = global::Janus.Windows.GridEX.VisualStyle.Office2007;
			this.label18.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Bold, global::System.Drawing.GraphicsUnit.Point, 0);
			this.label18.Location = new global::System.Drawing.Point(62, 22);
			this.label18.Name = "label18";
			this.label18.Size = new global::System.Drawing.Size(86, 21);
			this.label18.TabIndex = 647;
			this.label18.Text = "&Mã lần khám:";
			this.label18.TextAlign = global::System.Drawing.ContentAlignment.MiddleRight;
			this.lblMsg.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.lblMsg.ForeColor = global::System.Drawing.Color.Black;
			this.lblMsg.Location = new global::System.Drawing.Point(153, 478);
			this.lblMsg.Name = "lblMsg";
			this.lblMsg.Size = new global::System.Drawing.Size(341, 23);
			this.lblMsg.TabIndex = 646;
			this.lblMsg.TextAlign = global::System.Drawing.ContentAlignment.MiddleRight;
			this.cmdSettings.Anchor = (global::System.Windows.Forms.AnchorStyles.Bottom | global::System.Windows.Forms.AnchorStyles.Right);
			this.cmdSettings.Font = new global::System.Drawing.Font("Arial", 9f);
			this.cmdSettings.Image = (global::System.Drawing.Image)componentResourceManager.GetObject("cmdSettings.Image");
			this.cmdSettings.ImageSize = new global::System.Drawing.Size(20, 20);
			this.cmdSettings.Location = new global::System.Drawing.Point(9, 519);
			this.cmdSettings.Name = "cmdSettings";
			this.cmdSettings.Size = new global::System.Drawing.Size(78, 31);
			this.cmdSettings.TabIndex = 645;
			this.cmdSettings.TabStop = false;
			this.cmdSettings.Visible = false;
			this.chkMuihen.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.chkMuihen.ForeColor = global::System.Drawing.Color.Navy;
			this.chkMuihen.Location = new global::System.Drawing.Point(11, 74);
			this.chkMuihen.Name = "chkMuihen";
			this.chkMuihen.Size = new global::System.Drawing.Size(137, 24);
			this.chkMuihen.TabIndex = 2;
			this.chkMuihen.Text = "Mỗi mũi hẹn cách :";
			this.label12.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.label12.ForeColor = global::System.Drawing.Color.Black;
			this.label12.Location = new global::System.Drawing.Point(321, 77);
			this.label12.Name = "label12";
			this.label12.Size = new global::System.Drawing.Size(57, 23);
			this.label12.TabIndex = 643;
			this.label12.Text = "(ngày)";
			this.label12.TextAlign = global::System.Drawing.ContentAlignment.MiddleLeft;
			this.cmdPrint.Anchor = (global::System.Windows.Forms.AnchorStyles.Bottom | global::System.Windows.Forms.AnchorStyles.Right);
			this.cmdPrint.Image = (global::System.Drawing.Image)componentResourceManager.GetObject("cmdPrint.Image");
			this.cmdPrint.Location = new global::System.Drawing.Point(167, 521);
			this.cmdPrint.Name = "cmdPrint";
			this.cmdPrint.Size = new global::System.Drawing.Size(104, 29);
			this.cmdPrint.TabIndex = 34;
			this.cmdPrint.Text = "In(Ctrl+P)";
			this.cmdPrint.ToolTipText = "In thông tin đơn thuốc";
			this.cmdPrint.Visible = false;
			this.cmdSave.Anchor = (global::System.Windows.Forms.AnchorStyles.Bottom | global::System.Windows.Forms.AnchorStyles.Right);
			this.cmdSave.Image = (global::System.Drawing.Image)componentResourceManager.GetObject("cmdSave.Image");
			this.cmdSave.Location = new global::System.Drawing.Point(277, 521);
			this.cmdSave.Name = "cmdSave";
			this.cmdSave.Size = new global::System.Drawing.Size(104, 29);
			this.cmdSave.TabIndex = 33;
			this.cmdSave.Text = "Ghi(Ctrl+S)";
			this.cmdExit.Anchor = (global::System.Windows.Forms.AnchorStyles.Bottom | global::System.Windows.Forms.AnchorStyles.Right);
			this.cmdExit.Image = (global::System.Drawing.Image)componentResourceManager.GetObject("cmdExit.Image");
			this.cmdExit.ImageSize = new global::System.Drawing.Size(24, 24);
			this.cmdExit.Location = new global::System.Drawing.Point(385, 521);
			this.cmdExit.Name = "cmdExit";
			this.cmdExit.Size = new global::System.Drawing.Size(104, 29);
			this.cmdExit.TabIndex = 35;
			this.cmdExit.Text = "Thoát(Esc)";
			this.lblNgaytiem5.Font = new global::System.Drawing.Font("Arial", 9f);
			this.lblNgaytiem5.Location = new global::System.Drawing.Point(321, 453);
			this.lblNgaytiem5.Name = "lblNgaytiem5";
			this.lblNgaytiem5.Size = new global::System.Drawing.Size(68, 23);
			this.lblNgaytiem5.TabIndex = 635;
			this.lblNgaytiem5.Text = "Ngày tiêm";
			this.lblNgaytiem5.TextAlign = global::System.Drawing.ContentAlignment.MiddleRight;
			this.dtpNgaytiem5.CustomFormat = "dd/MM/yyyy";
			this.dtpNgaytiem5.Enabled = false;
			this.dtpNgaytiem5.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.dtpNgaytiem5.Format = global::System.Windows.Forms.DateTimePickerFormat.Custom;
			this.dtpNgaytiem5.Location = new global::System.Drawing.Point(395, 454);
			this.dtpNgaytiem5.Name = "dtpNgaytiem5";
			this.dtpNgaytiem5.ShowUpDown = true;
			this.dtpNgaytiem5.Size = new global::System.Drawing.Size(99, 21);
			this.dtpNgaytiem5.TabIndex = 32;
			this.lblNguoitiem5.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.lblNguoitiem5.ForeColor = global::System.Drawing.Color.Black;
			this.lblNguoitiem5.Location = new global::System.Drawing.Point(69, 451);
			this.lblNguoitiem5.Name = "lblNguoitiem5";
			this.lblNguoitiem5.Size = new global::System.Drawing.Size(81, 23);
			this.lblNguoitiem5.TabIndex = 633;
			this.lblNguoitiem5.Text = "Người tiêm:";
			this.lblNguoitiem5.TextAlign = global::System.Drawing.ContentAlignment.MiddleRight;
			this.dtpNgayhen5.CustomFormat = "dd/MM/yyyy HH:mm";
			this.dtpNgayhen5.Enabled = false;
			this.dtpNgayhen5.Font = new global::System.Drawing.Font("Arial", 10.25f);
			this.dtpNgayhen5.Format = global::System.Windows.Forms.DateTimePickerFormat.Custom;
			this.dtpNgayhen5.Location = new global::System.Drawing.Point(153, 423);
			this.dtpNgayhen5.Name = "dtpNgayhen5";
			this.dtpNgayhen5.ShowUpDown = true;
			this.dtpNgayhen5.Size = new global::System.Drawing.Size(162, 23);
			this.dtpNgayhen5.TabIndex = 28;
			this.dtpNgayhen5.Value = new global::System.DateTime(2019, 3, 30, 21, 48, 10, 0);
			this.chkMuithu5.Enabled = false;
			this.chkMuithu5.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.chkMuithu5.ForeColor = global::System.Drawing.Color.Navy;
			this.chkMuithu5.Location = new global::System.Drawing.Point(13, 423);
			this.chkMuithu5.Name = "chkMuithu5";
			this.chkMuithu5.Size = new global::System.Drawing.Size(134, 23);
			this.chkMuithu5.TabIndex = 27;
			this.chkMuithu5.Tag = "5";
			this.chkMuithu5.Text = "Ngày hẹn mũi thứ &5:";
			this.cmdChuatiem5.Anchor = (global::System.Windows.Forms.AnchorStyles.Top | global::System.Windows.Forms.AnchorStyles.Right);
			this.cmdChuatiem5.Enabled = false;
			this.cmdChuatiem5.Font = new global::System.Drawing.Font("Microsoft Sans Serif", 9f, global::System.Drawing.FontStyle.Bold, global::System.Drawing.GraphicsUnit.Point, 0);
			this.cmdChuatiem5.ImageSize = new global::System.Drawing.Size(30, 30);
			this.cmdChuatiem5.Location = new global::System.Drawing.Point(413, 421);
			this.cmdChuatiem5.Name = "cmdChuatiem5";
			this.cmdChuatiem5.Size = new global::System.Drawing.Size(81, 25);
			this.cmdChuatiem5.TabIndex = 30;
			this.cmdChuatiem5.TabStop = false;
			this.cmdChuatiem5.Text = "Chưa tiêm";
			this.cmdDatiem5.Anchor = (global::System.Windows.Forms.AnchorStyles.Top | global::System.Windows.Forms.AnchorStyles.Right);
			this.cmdDatiem5.Enabled = false;
			this.cmdDatiem5.Font = new global::System.Drawing.Font("Microsoft Sans Serif", 9f, global::System.Drawing.FontStyle.Bold, global::System.Drawing.GraphicsUnit.Point, 0);
			this.cmdDatiem5.ImageSize = new global::System.Drawing.Size(30, 30);
			this.cmdDatiem5.Location = new global::System.Drawing.Point(324, 421);
			this.cmdDatiem5.Name = "cmdDatiem5";
			this.cmdDatiem5.Size = new global::System.Drawing.Size(81, 25);
			this.cmdDatiem5.TabIndex = 29;
			this.cmdDatiem5.TabStop = false;
			this.cmdDatiem5.Text = "Đã tiêm";
			this.lblNgaytiem4.Font = new global::System.Drawing.Font("Arial", 9f);
			this.lblNgaytiem4.Location = new global::System.Drawing.Point(319, 386);
			this.lblNgaytiem4.Name = "lblNgaytiem4";
			this.lblNgaytiem4.Size = new global::System.Drawing.Size(68, 23);
			this.lblNgaytiem4.TabIndex = 627;
			this.lblNgaytiem4.Text = "Ngày tiêm";
			this.lblNgaytiem4.TextAlign = global::System.Drawing.ContentAlignment.MiddleRight;
			this.dtpNgaytiem4.CustomFormat = "dd/MM/yyyy";
			this.dtpNgaytiem4.Enabled = false;
			this.dtpNgaytiem4.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.dtpNgaytiem4.Format = global::System.Windows.Forms.DateTimePickerFormat.Custom;
			this.dtpNgaytiem4.Location = new global::System.Drawing.Point(395, 387);
			this.dtpNgaytiem4.Name = "dtpNgaytiem4";
			this.dtpNgaytiem4.ShowUpDown = true;
			this.dtpNgaytiem4.Size = new global::System.Drawing.Size(99, 21);
			this.dtpNgaytiem4.TabIndex = 26;
			this.lblNguoitiem4.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.lblNguoitiem4.ForeColor = global::System.Drawing.Color.Black;
			this.lblNguoitiem4.Location = new global::System.Drawing.Point(67, 384);
			this.lblNguoitiem4.Name = "lblNguoitiem4";
			this.lblNguoitiem4.Size = new global::System.Drawing.Size(81, 23);
			this.lblNguoitiem4.TabIndex = 625;
			this.lblNguoitiem4.Text = "Người tiêm:";
			this.lblNguoitiem4.TextAlign = global::System.Drawing.ContentAlignment.MiddleRight;
			this.dtpNgayhen4.CustomFormat = "dd/MM/yyyy HH:mm";
			this.dtpNgayhen4.Enabled = false;
			this.dtpNgayhen4.Font = new global::System.Drawing.Font("Arial", 10.25f);
			this.dtpNgayhen4.Format = global::System.Windows.Forms.DateTimePickerFormat.Custom;
			this.dtpNgayhen4.Location = new global::System.Drawing.Point(151, 356);
			this.dtpNgayhen4.Name = "dtpNgayhen4";
			this.dtpNgayhen4.ShowUpDown = true;
			this.dtpNgayhen4.Size = new global::System.Drawing.Size(162, 23);
			this.dtpNgayhen4.TabIndex = 22;
			this.dtpNgayhen4.Value = new global::System.DateTime(2019, 3, 30, 21, 48, 5, 0);
			this.chkMuithu4.Enabled = false;
			this.chkMuithu4.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.chkMuithu4.ForeColor = global::System.Drawing.Color.Navy;
			this.chkMuithu4.Location = new global::System.Drawing.Point(13, 356);
			this.chkMuithu4.Name = "chkMuithu4";
			this.chkMuithu4.Size = new global::System.Drawing.Size(134, 23);
			this.chkMuithu4.TabIndex = 21;
			this.chkMuithu4.Tag = "4";
			this.chkMuithu4.Text = "Ngày hẹn mũi thứ &4:";
			this.cmdChuatiem4.Anchor = (global::System.Windows.Forms.AnchorStyles.Top | global::System.Windows.Forms.AnchorStyles.Right);
			this.cmdChuatiem4.Enabled = false;
			this.cmdChuatiem4.Font = new global::System.Drawing.Font("Microsoft Sans Serif", 9f, global::System.Drawing.FontStyle.Bold, global::System.Drawing.GraphicsUnit.Point, 0);
			this.cmdChuatiem4.ImageSize = new global::System.Drawing.Size(30, 30);
			this.cmdChuatiem4.Location = new global::System.Drawing.Point(413, 354);
			this.cmdChuatiem4.Name = "cmdChuatiem4";
			this.cmdChuatiem4.Size = new global::System.Drawing.Size(81, 25);
			this.cmdChuatiem4.TabIndex = 24;
			this.cmdChuatiem4.TabStop = false;
			this.cmdChuatiem4.Text = "Chưa tiêm";
			this.cmdDatiem4.Anchor = (global::System.Windows.Forms.AnchorStyles.Top | global::System.Windows.Forms.AnchorStyles.Right);
			this.cmdDatiem4.Enabled = false;
			this.cmdDatiem4.Font = new global::System.Drawing.Font("Microsoft Sans Serif", 9f, global::System.Drawing.FontStyle.Bold, global::System.Drawing.GraphicsUnit.Point, 0);
			this.cmdDatiem4.ImageSize = new global::System.Drawing.Size(30, 30);
			this.cmdDatiem4.Location = new global::System.Drawing.Point(322, 354);
			this.cmdDatiem4.Name = "cmdDatiem4";
			this.cmdDatiem4.Size = new global::System.Drawing.Size(81, 25);
			this.cmdDatiem4.TabIndex = 23;
			this.cmdDatiem4.TabStop = false;
			this.cmdDatiem4.Text = "Đã tiêm";
			this.lblNgaytiem3.Font = new global::System.Drawing.Font("Arial", 9f);
			this.lblNgaytiem3.Location = new global::System.Drawing.Point(321, 322);
			this.lblNgaytiem3.Name = "lblNgaytiem3";
			this.lblNgaytiem3.Size = new global::System.Drawing.Size(68, 23);
			this.lblNgaytiem3.TabIndex = 619;
			this.lblNgaytiem3.Text = "Ngày tiêm";
			this.lblNgaytiem3.TextAlign = global::System.Drawing.ContentAlignment.MiddleRight;
			this.dtpNgaytiem3.CustomFormat = "dd/MM/yyyy";
			this.dtpNgaytiem3.Enabled = false;
			this.dtpNgaytiem3.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.dtpNgaytiem3.Format = global::System.Windows.Forms.DateTimePickerFormat.Custom;
			this.dtpNgaytiem3.Location = new global::System.Drawing.Point(395, 323);
			this.dtpNgaytiem3.Name = "dtpNgaytiem3";
			this.dtpNgaytiem3.ShowUpDown = true;
			this.dtpNgaytiem3.Size = new global::System.Drawing.Size(99, 21);
			this.dtpNgaytiem3.TabIndex = 20;
			this.lblNguoitiem3.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.lblNguoitiem3.ForeColor = global::System.Drawing.Color.Black;
			this.lblNguoitiem3.Location = new global::System.Drawing.Point(69, 320);
			this.lblNguoitiem3.Name = "lblNguoitiem3";
			this.lblNguoitiem3.Size = new global::System.Drawing.Size(81, 23);
			this.lblNguoitiem3.TabIndex = 617;
			this.lblNguoitiem3.Text = "Người tiêm:";
			this.lblNguoitiem3.TextAlign = global::System.Drawing.ContentAlignment.MiddleRight;
			this.dtpNgayhen3.CustomFormat = "dd/MM/yyyy HH:mm";
			this.dtpNgayhen3.Enabled = false;
			this.dtpNgayhen3.Font = new global::System.Drawing.Font("Arial", 10.25f);
			this.dtpNgayhen3.Format = global::System.Windows.Forms.DateTimePickerFormat.Custom;
			this.dtpNgayhen3.Location = new global::System.Drawing.Point(153, 292);
			this.dtpNgayhen3.Name = "dtpNgayhen3";
			this.dtpNgayhen3.ShowUpDown = true;
			this.dtpNgayhen3.Size = new global::System.Drawing.Size(162, 23);
			this.dtpNgayhen3.TabIndex = 16;
			this.chkMuithu3.Enabled = false;
			this.chkMuithu3.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.chkMuithu3.ForeColor = global::System.Drawing.Color.Navy;
			this.chkMuithu3.Location = new global::System.Drawing.Point(13, 292);
			this.chkMuithu3.Name = "chkMuithu3";
			this.chkMuithu3.Size = new global::System.Drawing.Size(134, 23);
			this.chkMuithu3.TabIndex = 15;
			this.chkMuithu3.Tag = "3";
			this.chkMuithu3.Text = "Ngày hẹn mũi thứ &3:";
			this.cmdChuatiem3.Anchor = (global::System.Windows.Forms.AnchorStyles.Top | global::System.Windows.Forms.AnchorStyles.Right);
			this.cmdChuatiem3.Enabled = false;
			this.cmdChuatiem3.Font = new global::System.Drawing.Font("Microsoft Sans Serif", 9f, global::System.Drawing.FontStyle.Bold, global::System.Drawing.GraphicsUnit.Point, 0);
			this.cmdChuatiem3.ImageSize = new global::System.Drawing.Size(30, 30);
			this.cmdChuatiem3.Location = new global::System.Drawing.Point(413, 290);
			this.cmdChuatiem3.Name = "cmdChuatiem3";
			this.cmdChuatiem3.Size = new global::System.Drawing.Size(81, 25);
			this.cmdChuatiem3.TabIndex = 18;
			this.cmdChuatiem3.TabStop = false;
			this.cmdChuatiem3.Text = "Chưa tiêm";
			this.cmdDatiem3.Anchor = (global::System.Windows.Forms.AnchorStyles.Top | global::System.Windows.Forms.AnchorStyles.Right);
			this.cmdDatiem3.Enabled = false;
			this.cmdDatiem3.Font = new global::System.Drawing.Font("Microsoft Sans Serif", 9f, global::System.Drawing.FontStyle.Bold, global::System.Drawing.GraphicsUnit.Point, 0);
			this.cmdDatiem3.ImageSize = new global::System.Drawing.Size(30, 30);
			this.cmdDatiem3.Location = new global::System.Drawing.Point(324, 290);
			this.cmdDatiem3.Name = "cmdDatiem3";
			this.cmdDatiem3.Size = new global::System.Drawing.Size(81, 25);
			this.cmdDatiem3.TabIndex = 17;
			this.cmdDatiem3.TabStop = false;
			this.cmdDatiem3.Text = "Đã tiêm";
			this.lblNgaytiem2.Font = new global::System.Drawing.Font("Arial", 9f);
			this.lblNgaytiem2.Location = new global::System.Drawing.Point(321, 258);
			this.lblNgaytiem2.Name = "lblNgaytiem2";
			this.lblNgaytiem2.Size = new global::System.Drawing.Size(68, 23);
			this.lblNgaytiem2.TabIndex = 611;
			this.lblNgaytiem2.Text = "Ngày tiêm";
			this.lblNgaytiem2.TextAlign = global::System.Drawing.ContentAlignment.MiddleRight;
			this.dtpNgaytiem2.CustomFormat = "dd/MM/yyyy";
			this.dtpNgaytiem2.Enabled = false;
			this.dtpNgaytiem2.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.dtpNgaytiem2.Format = global::System.Windows.Forms.DateTimePickerFormat.Custom;
			this.dtpNgaytiem2.Location = new global::System.Drawing.Point(395, 259);
			this.dtpNgaytiem2.Name = "dtpNgaytiem2";
			this.dtpNgaytiem2.ShowUpDown = true;
			this.dtpNgaytiem2.Size = new global::System.Drawing.Size(99, 21);
			this.dtpNgaytiem2.TabIndex = 14;
			this.lblNguoitiem2.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.lblNguoitiem2.ForeColor = global::System.Drawing.Color.Black;
			this.lblNguoitiem2.Location = new global::System.Drawing.Point(69, 256);
			this.lblNguoitiem2.Name = "lblNguoitiem2";
			this.lblNguoitiem2.Size = new global::System.Drawing.Size(81, 23);
			this.lblNguoitiem2.TabIndex = 609;
			this.lblNguoitiem2.Text = "Người tiêm:";
			this.lblNguoitiem2.TextAlign = global::System.Drawing.ContentAlignment.MiddleRight;
			this.dtpNgayhen2.CustomFormat = "dd/MM/yyyy HH:mm";
			this.dtpNgayhen2.Enabled = false;
			this.dtpNgayhen2.Font = new global::System.Drawing.Font("Arial", 10.25f);
			this.dtpNgayhen2.Format = global::System.Windows.Forms.DateTimePickerFormat.Custom;
			this.dtpNgayhen2.Location = new global::System.Drawing.Point(153, 228);
			this.dtpNgayhen2.Name = "dtpNgayhen2";
			this.dtpNgayhen2.ShowUpDown = true;
			this.dtpNgayhen2.Size = new global::System.Drawing.Size(162, 23);
			this.dtpNgayhen2.TabIndex = 10;
			this.chkMuithu2.Enabled = false;
			this.chkMuithu2.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.chkMuithu2.ForeColor = global::System.Drawing.Color.Navy;
			this.chkMuithu2.Location = new global::System.Drawing.Point(13, 228);
			this.chkMuithu2.Name = "chkMuithu2";
			this.chkMuithu2.Size = new global::System.Drawing.Size(134, 23);
			this.chkMuithu2.TabIndex = 9;
			this.chkMuithu2.Tag = "2";
			this.chkMuithu2.Text = "Ngày hẹn mũi thứ &2:";
			this.cmdChuatiem2.Anchor = (global::System.Windows.Forms.AnchorStyles.Top | global::System.Windows.Forms.AnchorStyles.Right);
			this.cmdChuatiem2.Enabled = false;
			this.cmdChuatiem2.Font = new global::System.Drawing.Font("Microsoft Sans Serif", 9f, global::System.Drawing.FontStyle.Bold, global::System.Drawing.GraphicsUnit.Point, 0);
			this.cmdChuatiem2.ImageSize = new global::System.Drawing.Size(30, 30);
			this.cmdChuatiem2.Location = new global::System.Drawing.Point(413, 226);
			this.cmdChuatiem2.Name = "cmdChuatiem2";
			this.cmdChuatiem2.Size = new global::System.Drawing.Size(81, 25);
			this.cmdChuatiem2.TabIndex = 12;
			this.cmdChuatiem2.TabStop = false;
			this.cmdChuatiem2.Text = "Chưa tiêm";
			this.cmdDatiem2.Anchor = (global::System.Windows.Forms.AnchorStyles.Top | global::System.Windows.Forms.AnchorStyles.Right);
			this.cmdDatiem2.Enabled = false;
			this.cmdDatiem2.Font = new global::System.Drawing.Font("Microsoft Sans Serif", 9f, global::System.Drawing.FontStyle.Bold, global::System.Drawing.GraphicsUnit.Point, 0);
			this.cmdDatiem2.ImageSize = new global::System.Drawing.Size(30, 30);
			this.cmdDatiem2.Location = new global::System.Drawing.Point(324, 226);
			this.cmdDatiem2.Name = "cmdDatiem2";
			this.cmdDatiem2.Size = new global::System.Drawing.Size(81, 25);
			this.cmdDatiem2.TabIndex = 11;
			this.cmdDatiem2.TabStop = false;
			this.cmdDatiem2.Text = "Đã tiêm";
			this.lblNgaytiem1.Font = new global::System.Drawing.Font("Arial", 9f);
			this.lblNgaytiem1.Location = new global::System.Drawing.Point(321, 196);
			this.lblNgaytiem1.Name = "lblNgaytiem1";
			this.lblNgaytiem1.Size = new global::System.Drawing.Size(68, 23);
			this.lblNgaytiem1.TabIndex = 603;
			this.lblNgaytiem1.Text = "Ngày tiêm";
			this.lblNgaytiem1.TextAlign = global::System.Drawing.ContentAlignment.MiddleRight;
			this.dtpNgaytiem1.CustomFormat = "dd/MM/yyyy";
			this.dtpNgaytiem1.Enabled = false;
			this.dtpNgaytiem1.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.dtpNgaytiem1.Format = global::System.Windows.Forms.DateTimePickerFormat.Custom;
			this.dtpNgaytiem1.Location = new global::System.Drawing.Point(395, 197);
			this.dtpNgaytiem1.Name = "dtpNgaytiem1";
			this.dtpNgaytiem1.ShowUpDown = true;
			this.dtpNgaytiem1.Size = new global::System.Drawing.Size(99, 21);
			this.dtpNgaytiem1.TabIndex = 8;
			this.lblNguoitiem1.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.lblNguoitiem1.ForeColor = global::System.Drawing.Color.Black;
			this.lblNguoitiem1.Location = new global::System.Drawing.Point(69, 194);
			this.lblNguoitiem1.Name = "lblNguoitiem1";
			this.lblNguoitiem1.Size = new global::System.Drawing.Size(81, 23);
			this.lblNguoitiem1.TabIndex = 601;
			this.lblNguoitiem1.Text = "Người tiêm:";
			this.lblNguoitiem1.TextAlign = global::System.Drawing.ContentAlignment.MiddleRight;
			this.cmdAccept.Anchor = (global::System.Windows.Forms.AnchorStyles.Top | global::System.Windows.Forms.AnchorStyles.Right);
			this.cmdAccept.Font = new global::System.Drawing.Font("Microsoft Sans Serif", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.cmdAccept.ImageSize = new global::System.Drawing.Size(30, 30);
			this.cmdAccept.Location = new global::System.Drawing.Point(507, 50);
			this.cmdAccept.Name = "cmdAccept";
			this.cmdAccept.Size = new global::System.Drawing.Size(10, 25);
			this.cmdAccept.TabIndex = 1;
			this.cmdAccept.Text = "Chấp nhận";
			this.cmdAccept.Visible = false;
			this.dtpNgayhen1.CalendarFont = new global::System.Drawing.Font("Arial", 12f);
			this.dtpNgayhen1.CustomFormat = "dd/MM/yyyy HH:mm";
			this.dtpNgayhen1.Enabled = false;
			this.dtpNgayhen1.Font = new global::System.Drawing.Font("Arial", 10.25f);
			this.dtpNgayhen1.Format = global::System.Windows.Forms.DateTimePickerFormat.Custom;
			this.dtpNgayhen1.Location = new global::System.Drawing.Point(153, 168);
			this.dtpNgayhen1.Name = "dtpNgayhen1";
			this.dtpNgayhen1.ShowUpDown = true;
			this.dtpNgayhen1.Size = new global::System.Drawing.Size(162, 23);
			this.dtpNgayhen1.TabIndex = 4;
			this.label9.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.label9.ForeColor = global::System.Drawing.Color.Red;
			this.label9.Location = new global::System.Drawing.Point(1, 48);
			this.label9.Name = "label9";
			this.label9.Size = new global::System.Drawing.Size(147, 23);
			this.label9.TabIndex = 596;
			this.label9.Text = "Chọn dịch vụ tiêm chủng:";
			this.label9.TextAlign = global::System.Drawing.ContentAlignment.MiddleRight;
			this.chkMuithu1.Enabled = false;
			this.chkMuithu1.Font = new global::System.Drawing.Font("Arial", 9f);
			this.chkMuithu1.ForeColor = global::System.Drawing.Color.Navy;
			this.chkMuithu1.Location = new global::System.Drawing.Point(13, 169);
			this.chkMuithu1.Name = "chkMuithu1";
			this.chkMuithu1.Size = new global::System.Drawing.Size(134, 24);
			this.chkMuithu1.TabIndex = 3;
			this.chkMuithu1.Tag = "1";
			this.chkMuithu1.Text = "Ngày hẹn mũi thứ &1:";
			this.cmdChuatiem1.Anchor = (global::System.Windows.Forms.AnchorStyles.Top | global::System.Windows.Forms.AnchorStyles.Right);
			this.cmdChuatiem1.Enabled = false;
			this.cmdChuatiem1.Font = new global::System.Drawing.Font("Microsoft Sans Serif", 9f, global::System.Drawing.FontStyle.Bold, global::System.Drawing.GraphicsUnit.Point, 0);
			this.cmdChuatiem1.ImageSize = new global::System.Drawing.Size(30, 30);
			this.cmdChuatiem1.Location = new global::System.Drawing.Point(413, 166);
			this.cmdChuatiem1.Name = "cmdChuatiem1";
			this.cmdChuatiem1.Size = new global::System.Drawing.Size(81, 25);
			this.cmdChuatiem1.TabIndex = 6;
			this.cmdChuatiem1.TabStop = false;
			this.cmdChuatiem1.Text = "Chưa tiêm";
			this.cmdDatiem1.Anchor = (global::System.Windows.Forms.AnchorStyles.Top | global::System.Windows.Forms.AnchorStyles.Right);
			this.cmdDatiem1.Enabled = false;
			this.cmdDatiem1.Font = new global::System.Drawing.Font("Microsoft Sans Serif", 9f, global::System.Drawing.FontStyle.Bold, global::System.Drawing.GraphicsUnit.Point, 0);
			this.cmdDatiem1.ImageSize = new global::System.Drawing.Size(30, 30);
			this.cmdDatiem1.Location = new global::System.Drawing.Point(324, 166);
			this.cmdDatiem1.Name = "cmdDatiem1";
			this.cmdDatiem1.Size = new global::System.Drawing.Size(81, 25);
			this.cmdDatiem1.TabIndex = 5;
			this.cmdDatiem1.TabStop = false;
			this.cmdDatiem1.Text = "Đã tiêm";
			this.txtSongay.BorderStyle = global::System.Windows.Forms.BorderStyle.FixedSingle;
			this.txtSongay.Enabled = false;
			this.txtSongay.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.txtSongay.Location = new global::System.Drawing.Point(151, 77);
			this.txtSongay.Masked = global::MaskedTextBox.Mask.Digit;
			this.txtSongay.Name = "txtSongay";
			this.txtSongay.Size = new global::System.Drawing.Size(162, 21);
			this.txtSongay.TabIndex = 3;
			this.txtSongay.TabStop = false;
			this.txtSongay.Text = "1";
			this.txtSongay.TextAlign = global::System.Windows.Forms.HorizontalAlignment.Center;
			this.txtSongay.TextChanged += new global::System.EventHandler(this.txtSongay_TextChanged);
			this.vbLine1._FontColor = global::System.Drawing.Color.Navy;
			this.vbLine1.Anchor = (global::System.Windows.Forms.AnchorStyles.Top | global::System.Windows.Forms.AnchorStyles.Left | global::System.Windows.Forms.AnchorStyles.Right);
			this.vbLine1.BackColor = global::System.Drawing.Color.Transparent;
			this.vbLine1.Font = new global::System.Drawing.Font("Microsoft Sans Serif", 9.75f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.vbLine1.FontText = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Bold, global::System.Drawing.GraphicsUnit.Point, 0);
			this.vbLine1.ForeColor = global::System.Drawing.Color.FromArgb(64, 64, 64);
			this.vbLine1.Location = new global::System.Drawing.Point(9, 138);
			this.vbLine1.Margin = new global::System.Windows.Forms.Padding(4);
			this.vbLine1.Name = "vbLine1";
			this.vbLine1.Size = new global::System.Drawing.Size(508, 20);
			this.vbLine1.TabIndex = 640;
			this.vbLine1.TabStop = false;
			this.vbLine1.YourText = "Chọn mũi tiêm";
			this.vbLine2._FontColor = global::System.Drawing.Color.Navy;
			this.vbLine2.Anchor = (global::System.Windows.Forms.AnchorStyles.Top | global::System.Windows.Forms.AnchorStyles.Left | global::System.Windows.Forms.AnchorStyles.Right);
			this.vbLine2.BackColor = global::System.Drawing.Color.Transparent;
			this.vbLine2.Font = new global::System.Drawing.Font("Microsoft Sans Serif", 9.75f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.vbLine2.FontText = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Bold, global::System.Drawing.GraphicsUnit.Point, 0);
			this.vbLine2.ForeColor = global::System.Drawing.Color.FromArgb(64, 64, 64);
			this.vbLine2.Location = new global::System.Drawing.Point(6, 494);
			this.vbLine2.Margin = new global::System.Windows.Forms.Padding(4);
			this.vbLine2.Name = "vbLine2";
			this.vbLine2.Size = new global::System.Drawing.Size(530, 20);
			this.vbLine2.TabIndex = 639;
			this.vbLine2.TabStop = false;
			this.vbLine2.YourText = "Chọn hành động";
			this.txtNguoitiem5._backcolor = global::System.Drawing.Color.WhiteSmoke;
			this.txtNguoitiem5._Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.txtNguoitiem5._TextAlign = global::System.Windows.Forms.HorizontalAlignment.Left;
			this.txtNguoitiem5.Anchor = (global::System.Windows.Forms.AnchorStyles.Top | global::System.Windows.Forms.AnchorStyles.Left | global::System.Windows.Forms.AnchorStyles.Right);
			this.txtNguoitiem5.AutoCompleteList = (global::System.Collections.Generic.List<string>)componentResourceManager.GetObject("txtNguoitiem5.AutoCompleteList");
			this.txtNguoitiem5.BorderStyle = global::System.Windows.Forms.BorderStyle.FixedSingle;
			this.txtNguoitiem5.CaseSensitive = false;
			this.txtNguoitiem5.CompareNoID = true;
			this.txtNguoitiem5.DefaultCode = "-1";
			this.txtNguoitiem5.DefaultID = "-1";
			this.txtNguoitiem5.Drug_ID = null;
			this.txtNguoitiem5.Enabled = false;
			this.txtNguoitiem5.ExtraWidth = 0;
			this.txtNguoitiem5.FillValueAfterSelect = false;
			this.txtNguoitiem5.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.txtNguoitiem5.Location = new global::System.Drawing.Point(153, 453);
			this.txtNguoitiem5.MaxHeight = 289;
			this.txtNguoitiem5.MinTypedCharacters = 2;
			this.txtNguoitiem5.MyCode = "-1";
			this.txtNguoitiem5.MyID = "-1";
			this.txtNguoitiem5.MyText = "";
			this.txtNguoitiem5.Name = "txtNguoitiem5";
			this.txtNguoitiem5.RaiseEvent = true;
			this.txtNguoitiem5.RaiseEventEnter = true;
			this.txtNguoitiem5.RaiseEventEnterWhenEmpty = true;
			this.txtNguoitiem5.SelectedIndex = -1;
			this.txtNguoitiem5.Size = new global::System.Drawing.Size(162, 21);
			this.txtNguoitiem5.splitChar = '@';
			this.txtNguoitiem5.splitCharIDAndCode = '#';
			this.txtNguoitiem5.TabIndex = 31;
			this.txtNguoitiem5.TakeCode = false;
			this.txtNguoitiem5.txtMyCode = null;
			this.txtNguoitiem5.txtMyCode_Edit = null;
			this.txtNguoitiem5.txtMyID = null;
			this.txtNguoitiem5.txtMyID_Edit = null;
			this.txtNguoitiem5.txtMyName = null;
			this.txtNguoitiem5.txtMyName_Edit = null;
			this.txtNguoitiem5.txtNext = null;
			this.txtNguoitiem4._backcolor = global::System.Drawing.Color.WhiteSmoke;
			this.txtNguoitiem4._Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.txtNguoitiem4._TextAlign = global::System.Windows.Forms.HorizontalAlignment.Left;
			this.txtNguoitiem4.Anchor = (global::System.Windows.Forms.AnchorStyles.Top | global::System.Windows.Forms.AnchorStyles.Left | global::System.Windows.Forms.AnchorStyles.Right);
			this.txtNguoitiem4.AutoCompleteList = (global::System.Collections.Generic.List<string>)componentResourceManager.GetObject("txtNguoitiem4.AutoCompleteList");
			this.txtNguoitiem4.BorderStyle = global::System.Windows.Forms.BorderStyle.FixedSingle;
			this.txtNguoitiem4.CaseSensitive = false;
			this.txtNguoitiem4.CompareNoID = true;
			this.txtNguoitiem4.DefaultCode = "-1";
			this.txtNguoitiem4.DefaultID = "-1";
			this.txtNguoitiem4.Drug_ID = null;
			this.txtNguoitiem4.Enabled = false;
			this.txtNguoitiem4.ExtraWidth = 0;
			this.txtNguoitiem4.FillValueAfterSelect = false;
			this.txtNguoitiem4.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.txtNguoitiem4.Location = new global::System.Drawing.Point(151, 386);
			this.txtNguoitiem4.MaxHeight = 289;
			this.txtNguoitiem4.MinTypedCharacters = 2;
			this.txtNguoitiem4.MyCode = "-1";
			this.txtNguoitiem4.MyID = "-1";
			this.txtNguoitiem4.MyText = "";
			this.txtNguoitiem4.Name = "txtNguoitiem4";
			this.txtNguoitiem4.RaiseEvent = true;
			this.txtNguoitiem4.RaiseEventEnter = true;
			this.txtNguoitiem4.RaiseEventEnterWhenEmpty = true;
			this.txtNguoitiem4.SelectedIndex = -1;
			this.txtNguoitiem4.Size = new global::System.Drawing.Size(162, 21);
			this.txtNguoitiem4.splitChar = '@';
			this.txtNguoitiem4.splitCharIDAndCode = '#';
			this.txtNguoitiem4.TabIndex = 25;
			this.txtNguoitiem4.TakeCode = false;
			this.txtNguoitiem4.txtMyCode = null;
			this.txtNguoitiem4.txtMyCode_Edit = null;
			this.txtNguoitiem4.txtMyID = null;
			this.txtNguoitiem4.txtMyID_Edit = null;
			this.txtNguoitiem4.txtMyName = null;
			this.txtNguoitiem4.txtMyName_Edit = null;
			this.txtNguoitiem4.txtNext = null;
			this.txtNguoitiem3._backcolor = global::System.Drawing.Color.WhiteSmoke;
			this.txtNguoitiem3._Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.txtNguoitiem3._TextAlign = global::System.Windows.Forms.HorizontalAlignment.Left;
			this.txtNguoitiem3.Anchor = (global::System.Windows.Forms.AnchorStyles.Top | global::System.Windows.Forms.AnchorStyles.Left | global::System.Windows.Forms.AnchorStyles.Right);
			this.txtNguoitiem3.AutoCompleteList = (global::System.Collections.Generic.List<string>)componentResourceManager.GetObject("txtNguoitiem3.AutoCompleteList");
			this.txtNguoitiem3.BorderStyle = global::System.Windows.Forms.BorderStyle.FixedSingle;
			this.txtNguoitiem3.CaseSensitive = false;
			this.txtNguoitiem3.CompareNoID = true;
			this.txtNguoitiem3.DefaultCode = "-1";
			this.txtNguoitiem3.DefaultID = "-1";
			this.txtNguoitiem3.Drug_ID = null;
			this.txtNguoitiem3.Enabled = false;
			this.txtNguoitiem3.ExtraWidth = 0;
			this.txtNguoitiem3.FillValueAfterSelect = false;
			this.txtNguoitiem3.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.txtNguoitiem3.Location = new global::System.Drawing.Point(153, 322);
			this.txtNguoitiem3.MaxHeight = 289;
			this.txtNguoitiem3.MinTypedCharacters = 2;
			this.txtNguoitiem3.MyCode = "-1";
			this.txtNguoitiem3.MyID = "-1";
			this.txtNguoitiem3.MyText = "";
			this.txtNguoitiem3.Name = "txtNguoitiem3";
			this.txtNguoitiem3.RaiseEvent = true;
			this.txtNguoitiem3.RaiseEventEnter = true;
			this.txtNguoitiem3.RaiseEventEnterWhenEmpty = true;
			this.txtNguoitiem3.SelectedIndex = -1;
			this.txtNguoitiem3.Size = new global::System.Drawing.Size(162, 21);
			this.txtNguoitiem3.splitChar = '@';
			this.txtNguoitiem3.splitCharIDAndCode = '#';
			this.txtNguoitiem3.TabIndex = 19;
			this.txtNguoitiem3.TakeCode = false;
			this.txtNguoitiem3.txtMyCode = null;
			this.txtNguoitiem3.txtMyCode_Edit = null;
			this.txtNguoitiem3.txtMyID = null;
			this.txtNguoitiem3.txtMyID_Edit = null;
			this.txtNguoitiem3.txtMyName = null;
			this.txtNguoitiem3.txtMyName_Edit = null;
			this.txtNguoitiem3.txtNext = null;
			this.txtNguoitiem2._backcolor = global::System.Drawing.Color.WhiteSmoke;
			this.txtNguoitiem2._Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.txtNguoitiem2._TextAlign = global::System.Windows.Forms.HorizontalAlignment.Left;
			this.txtNguoitiem2.Anchor = (global::System.Windows.Forms.AnchorStyles.Top | global::System.Windows.Forms.AnchorStyles.Left | global::System.Windows.Forms.AnchorStyles.Right);
			this.txtNguoitiem2.AutoCompleteList = (global::System.Collections.Generic.List<string>)componentResourceManager.GetObject("txtNguoitiem2.AutoCompleteList");
			this.txtNguoitiem2.BorderStyle = global::System.Windows.Forms.BorderStyle.FixedSingle;
			this.txtNguoitiem2.CaseSensitive = false;
			this.txtNguoitiem2.CompareNoID = true;
			this.txtNguoitiem2.DefaultCode = "-1";
			this.txtNguoitiem2.DefaultID = "-1";
			this.txtNguoitiem2.Drug_ID = null;
			this.txtNguoitiem2.Enabled = false;
			this.txtNguoitiem2.ExtraWidth = 0;
			this.txtNguoitiem2.FillValueAfterSelect = false;
			this.txtNguoitiem2.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.txtNguoitiem2.Location = new global::System.Drawing.Point(153, 258);
			this.txtNguoitiem2.MaxHeight = 289;
			this.txtNguoitiem2.MinTypedCharacters = 2;
			this.txtNguoitiem2.MyCode = "-1";
			this.txtNguoitiem2.MyID = "-1";
			this.txtNguoitiem2.MyText = "";
			this.txtNguoitiem2.Name = "txtNguoitiem2";
			this.txtNguoitiem2.RaiseEvent = true;
			this.txtNguoitiem2.RaiseEventEnter = true;
			this.txtNguoitiem2.RaiseEventEnterWhenEmpty = true;
			this.txtNguoitiem2.SelectedIndex = -1;
			this.txtNguoitiem2.Size = new global::System.Drawing.Size(162, 21);
			this.txtNguoitiem2.splitChar = '@';
			this.txtNguoitiem2.splitCharIDAndCode = '#';
			this.txtNguoitiem2.TabIndex = 13;
			this.txtNguoitiem2.TakeCode = false;
			this.txtNguoitiem2.txtMyCode = null;
			this.txtNguoitiem2.txtMyCode_Edit = null;
			this.txtNguoitiem2.txtMyID = null;
			this.txtNguoitiem2.txtMyID_Edit = null;
			this.txtNguoitiem2.txtMyName = null;
			this.txtNguoitiem2.txtMyName_Edit = null;
			this.txtNguoitiem2.txtNext = null;
			this.txtNguoitiem1._backcolor = global::System.Drawing.Color.WhiteSmoke;
			this.txtNguoitiem1._Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.txtNguoitiem1._TextAlign = global::System.Windows.Forms.HorizontalAlignment.Left;
			this.txtNguoitiem1.Anchor = (global::System.Windows.Forms.AnchorStyles.Top | global::System.Windows.Forms.AnchorStyles.Left | global::System.Windows.Forms.AnchorStyles.Right);
			this.txtNguoitiem1.AutoCompleteList = (global::System.Collections.Generic.List<string>)componentResourceManager.GetObject("txtNguoitiem1.AutoCompleteList");
			this.txtNguoitiem1.BorderStyle = global::System.Windows.Forms.BorderStyle.FixedSingle;
			this.txtNguoitiem1.CaseSensitive = false;
			this.txtNguoitiem1.CompareNoID = true;
			this.txtNguoitiem1.DefaultCode = "-1";
			this.txtNguoitiem1.DefaultID = "-1";
			this.txtNguoitiem1.Drug_ID = null;
			this.txtNguoitiem1.Enabled = false;
			this.txtNguoitiem1.ExtraWidth = 0;
			this.txtNguoitiem1.FillValueAfterSelect = false;
			this.txtNguoitiem1.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.txtNguoitiem1.Location = new global::System.Drawing.Point(153, 196);
			this.txtNguoitiem1.MaxHeight = 289;
			this.txtNguoitiem1.MinTypedCharacters = 2;
			this.txtNguoitiem1.MyCode = "-1";
			this.txtNguoitiem1.MyID = "-1";
			this.txtNguoitiem1.MyText = "";
			this.txtNguoitiem1.Name = "txtNguoitiem1";
			this.txtNguoitiem1.RaiseEvent = true;
			this.txtNguoitiem1.RaiseEventEnter = true;
			this.txtNguoitiem1.RaiseEventEnterWhenEmpty = true;
			this.txtNguoitiem1.SelectedIndex = -1;
			this.txtNguoitiem1.Size = new global::System.Drawing.Size(162, 21);
			this.txtNguoitiem1.splitChar = '@';
			this.txtNguoitiem1.splitCharIDAndCode = '#';
			this.txtNguoitiem1.TabIndex = 7;
			this.txtNguoitiem1.TakeCode = false;
			this.txtNguoitiem1.txtMyCode = null;
			this.txtNguoitiem1.txtMyCode_Edit = null;
			this.txtNguoitiem1.txtMyID = null;
			this.txtNguoitiem1.txtMyID_Edit = null;
			this.txtNguoitiem1.txtMyName = null;
			this.txtNguoitiem1.txtMyName_Edit = null;
			this.txtNguoitiem1.txtNext = null;
			this.txtDichvuTiemchung._backcolor = global::System.Drawing.SystemColors.Control;
			this.txtDichvuTiemchung._Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Bold, global::System.Drawing.GraphicsUnit.Point, 0);
			this.txtDichvuTiemchung._TextAlign = global::System.Windows.Forms.HorizontalAlignment.Left;
			this.txtDichvuTiemchung.AddValues = true;
			this.txtDichvuTiemchung.AutoCompleteList = (global::System.Collections.Generic.List<string>)componentResourceManager.GetObject("txtDichvuTiemchung.AutoCompleteList");
			this.txtDichvuTiemchung.BorderStyle = global::System.Windows.Forms.BorderStyle.FixedSingle;
			this.txtDichvuTiemchung.CaseSensitive = false;
			this.txtDichvuTiemchung.CompareNoID = true;
			this.txtDichvuTiemchung.DefaultCode = "-1";
			this.txtDichvuTiemchung.DefaultID = "-1";
			this.txtDichvuTiemchung.Drug_ID = null;
			this.txtDichvuTiemchung.ExtraWidth = 0;
			this.txtDichvuTiemchung.FillValueAfterSelect = false;
			this.txtDichvuTiemchung.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.txtDichvuTiemchung.LOAI_DANHMUC = "DICHVUTIEMCHUNG";
			this.txtDichvuTiemchung.Location = new global::System.Drawing.Point(151, 50);
			this.txtDichvuTiemchung.MaxHeight = -1;
			this.txtDichvuTiemchung.MinTypedCharacters = 2;
			this.txtDichvuTiemchung.MyCode = "-1";
			this.txtDichvuTiemchung.MyID = "-1";
			this.txtDichvuTiemchung.Name = "txtDichvuTiemchung";
			this.txtDichvuTiemchung.RaiseEvent = true;
			this.txtDichvuTiemchung.RaiseEventEnter = true;
			this.txtDichvuTiemchung.RaiseEventEnterWhenEmpty = true;
			this.txtDichvuTiemchung.SelectedIndex = -1;
			this.txtDichvuTiemchung.Size = new global::System.Drawing.Size(343, 21);
			this.txtDichvuTiemchung.splitChar = '@';
			this.txtDichvuTiemchung.splitCharIDAndCode = '#';
			this.txtDichvuTiemchung.TabIndex = 0;
			this.txtDichvuTiemchung.TakeCode = false;
			this.txtDichvuTiemchung.txtMyCode = null;
			this.txtDichvuTiemchung.txtMyCode_Edit = null;
			this.txtDichvuTiemchung.txtMyID = null;
			this.txtDichvuTiemchung.txtMyID_Edit = null;
			this.txtDichvuTiemchung.txtMyName = null;
			this.txtDichvuTiemchung.txtMyName_Edit = null;
			this.txtDichvuTiemchung.txtNext = null;
			this.txttest._backcolor = global::System.Drawing.SystemColors.Control;
			this.txttest._Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Bold, global::System.Drawing.GraphicsUnit.Point, 0);
			this.txttest._TextAlign = global::System.Windows.Forms.HorizontalAlignment.Left;
			this.txttest.AddValues = true;
			this.txttest.AutoCompleteList = (global::System.Collections.Generic.List<string>)componentResourceManager.GetObject("txttest.AutoCompleteList");
			this.txttest.BorderStyle = global::System.Windows.Forms.BorderStyle.FixedSingle;
			this.txttest.CaseSensitive = false;
			this.txttest.CompareNoID = true;
			this.txttest.DefaultCode = "-1";
			this.txttest.DefaultID = "-1";
			this.txttest.Drug_ID = null;
			this.txttest.ExtraWidth = 0;
			this.txttest.FillValueAfterSelect = false;
			this.txttest.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.txttest.LOAI_DANHMUC = "abcd";
			this.txttest.Location = new global::System.Drawing.Point(150, 104);
			this.txttest.MaxHeight = -1;
			this.txttest.MinTypedCharacters = 2;
			this.txttest.MyCode = "-1";
			this.txttest.MyID = "-1";
			this.txttest.Name = "txttest";
			this.txttest.RaiseEvent = true;
			this.txttest.RaiseEventEnter = true;
			this.txttest.RaiseEventEnterWhenEmpty = true;
			this.txttest.SelectedIndex = -1;
			this.txttest.Size = new global::System.Drawing.Size(343, 21);
			this.txttest.splitChar = '@';
			this.txttest.splitCharIDAndCode = '#';
			this.txttest.TabIndex = 648;
			this.txttest.TakeCode = false;
			this.txttest.txtMyCode = null;
			this.txttest.txtMyCode_Edit = null;
			this.txttest.txtMyID = null;
			this.txttest.txtMyID_Edit = null;
			this.txttest.txtMyName = null;
			this.txttest.txtMyName_Edit = null;
			this.txttest.txtNext = null;
			base.AutoScaleDimensions = new global::System.Drawing.SizeF(6f, 13f);
			base.AutoScaleMode = global::System.Windows.Forms.AutoScaleMode.Font;
			base.ClientSize = new global::System.Drawing.Size(884, 562);
			base.Controls.Add(this.panel1);
			base.Controls.Add(this.grdList);
			base.KeyPreview = true;
			base.MaximizeBox = false;
			base.MinimizeBox = false;
			base.Name = "frm_KCB_Lapphieuhen_Tiemchung";
			base.ShowIcon = false;
			base.StartPosition = global::System.Windows.Forms.FormStartPosition.CenterScreen;
			this.Text = "Lập phiếu hẹn tiêm chủng";
			((global::System.ComponentModel.ISupportInitialize)this.grdList).EndInit();
			this.ctxDel.ResumeLayout(false);
			this.panel1.ResumeLayout(false);
			this.panel1.PerformLayout();
			base.ResumeLayout(false);
		}

		// Token: 0x04001D8E RID: 7566
		private global::System.ComponentModel.IContainer components = null;

		// Token: 0x04001D8F RID: 7567
		private global::Janus.Windows.GridEX.GridEX grdList;

		// Token: 0x04001D90 RID: 7568
		private global::System.Windows.Forms.Panel panel1;

		// Token: 0x04001D91 RID: 7569
		private global::System.Windows.Forms.DateTimePicker dtpNgayhen1;

		// Token: 0x04001D92 RID: 7570
		private global::VNS.HIS.UCs.AutoCompleteTextbox_Danhmucchung txtDichvuTiemchung;

		// Token: 0x04001D93 RID: 7571
		internal global::System.Windows.Forms.Label label9;

		// Token: 0x04001D94 RID: 7572
		private global::Janus.Windows.EditControls.UICheckBox chkMuithu1;

		// Token: 0x04001D95 RID: 7573
		private global::Janus.Windows.EditControls.UIButton cmdChuatiem1;

		// Token: 0x04001D96 RID: 7574
		private global::Janus.Windows.EditControls.UIButton cmdDatiem1;

		// Token: 0x04001D97 RID: 7575
		private global::Janus.Windows.EditControls.UIButton cmdAccept;

		// Token: 0x04001D98 RID: 7576
		private global::System.Windows.Forms.Label lblNgaytiem5;

		// Token: 0x04001D99 RID: 7577
		private global::System.Windows.Forms.DateTimePicker dtpNgaytiem5;

		// Token: 0x04001D9A RID: 7578
		private global::VNS.HIS.UCs.AutoCompleteTextbox txtNguoitiem5;

		// Token: 0x04001D9B RID: 7579
		internal global::System.Windows.Forms.Label lblNguoitiem5;

		// Token: 0x04001D9C RID: 7580
		private global::System.Windows.Forms.DateTimePicker dtpNgayhen5;

		// Token: 0x04001D9D RID: 7581
		private global::Janus.Windows.EditControls.UICheckBox chkMuithu5;

		// Token: 0x04001D9E RID: 7582
		private global::Janus.Windows.EditControls.UIButton cmdChuatiem5;

		// Token: 0x04001D9F RID: 7583
		private global::Janus.Windows.EditControls.UIButton cmdDatiem5;

		// Token: 0x04001DA0 RID: 7584
		private global::System.Windows.Forms.Label lblNgaytiem4;

		// Token: 0x04001DA1 RID: 7585
		private global::System.Windows.Forms.DateTimePicker dtpNgaytiem4;

		// Token: 0x04001DA2 RID: 7586
		private global::VNS.HIS.UCs.AutoCompleteTextbox txtNguoitiem4;

		// Token: 0x04001DA3 RID: 7587
		internal global::System.Windows.Forms.Label lblNguoitiem4;

		// Token: 0x04001DA4 RID: 7588
		private global::System.Windows.Forms.DateTimePicker dtpNgayhen4;

		// Token: 0x04001DA5 RID: 7589
		private global::Janus.Windows.EditControls.UICheckBox chkMuithu4;

		// Token: 0x04001DA6 RID: 7590
		private global::Janus.Windows.EditControls.UIButton cmdChuatiem4;

		// Token: 0x04001DA7 RID: 7591
		private global::Janus.Windows.EditControls.UIButton cmdDatiem4;

		// Token: 0x04001DA8 RID: 7592
		private global::System.Windows.Forms.Label lblNgaytiem3;

		// Token: 0x04001DA9 RID: 7593
		private global::System.Windows.Forms.DateTimePicker dtpNgaytiem3;

		// Token: 0x04001DAA RID: 7594
		private global::VNS.HIS.UCs.AutoCompleteTextbox txtNguoitiem3;

		// Token: 0x04001DAB RID: 7595
		internal global::System.Windows.Forms.Label lblNguoitiem3;

		// Token: 0x04001DAC RID: 7596
		private global::System.Windows.Forms.DateTimePicker dtpNgayhen3;

		// Token: 0x04001DAD RID: 7597
		private global::Janus.Windows.EditControls.UICheckBox chkMuithu3;

		// Token: 0x04001DAE RID: 7598
		private global::Janus.Windows.EditControls.UIButton cmdChuatiem3;

		// Token: 0x04001DAF RID: 7599
		private global::Janus.Windows.EditControls.UIButton cmdDatiem3;

		// Token: 0x04001DB0 RID: 7600
		private global::System.Windows.Forms.Label lblNgaytiem2;

		// Token: 0x04001DB1 RID: 7601
		private global::System.Windows.Forms.DateTimePicker dtpNgaytiem2;

		// Token: 0x04001DB2 RID: 7602
		private global::VNS.HIS.UCs.AutoCompleteTextbox txtNguoitiem2;

		// Token: 0x04001DB3 RID: 7603
		internal global::System.Windows.Forms.Label lblNguoitiem2;

		// Token: 0x04001DB4 RID: 7604
		private global::System.Windows.Forms.DateTimePicker dtpNgayhen2;

		// Token: 0x04001DB5 RID: 7605
		private global::Janus.Windows.EditControls.UICheckBox chkMuithu2;

		// Token: 0x04001DB6 RID: 7606
		private global::Janus.Windows.EditControls.UIButton cmdChuatiem2;

		// Token: 0x04001DB7 RID: 7607
		private global::Janus.Windows.EditControls.UIButton cmdDatiem2;

		// Token: 0x04001DB8 RID: 7608
		private global::System.Windows.Forms.Label lblNgaytiem1;

		// Token: 0x04001DB9 RID: 7609
		private global::System.Windows.Forms.DateTimePicker dtpNgaytiem1;

		// Token: 0x04001DBA RID: 7610
		private global::VNS.HIS.UCs.AutoCompleteTextbox txtNguoitiem1;

		// Token: 0x04001DBB RID: 7611
		internal global::System.Windows.Forms.Label lblNguoitiem1;

		// Token: 0x04001DBC RID: 7612
		internal global::Janus.Windows.EditControls.UIButton cmdPrint;

		// Token: 0x04001DBD RID: 7613
		internal global::Janus.Windows.EditControls.UIButton cmdSave;

		// Token: 0x04001DBE RID: 7614
		private global::Janus.Windows.EditControls.UIButton cmdExit;

		// Token: 0x04001DBF RID: 7615
		private global::VNS.UCs.VBLine vbLine1;

		// Token: 0x04001DC0 RID: 7616
		private global::VNS.UCs.VBLine vbLine2;

		// Token: 0x04001DC1 RID: 7617
		private global::Janus.Windows.EditControls.UICheckBox chkMuihen;

		// Token: 0x04001DC2 RID: 7618
		internal global::System.Windows.Forms.Label label12;

		// Token: 0x04001DC3 RID: 7619
		private global::MaskedTextBox.MaskedTextBox txtSongay;

		// Token: 0x04001DC4 RID: 7620
		private global::Janus.Windows.EditControls.UIButton cmdSettings;

		// Token: 0x04001DC5 RID: 7621
		private global::System.Windows.Forms.ContextMenuStrip ctxDel;

		// Token: 0x04001DC6 RID: 7622
		private global::System.Windows.Forms.ToolStripMenuItem mnuDelete;

		// Token: 0x04001DC7 RID: 7623
		internal global::System.Windows.Forms.Label lblMsg;

		// Token: 0x04001DC8 RID: 7624
		private global::Janus.Windows.GridEX.EditControls.EditBox txtMaluotkham;

		// Token: 0x04001DC9 RID: 7625
		private global::System.Windows.Forms.Label label18;

		// Token: 0x04001DCA RID: 7626
		private global::VNS.HIS.UCs.AutoCompleteTextbox_Danhmucchung txttest;
	}
}
