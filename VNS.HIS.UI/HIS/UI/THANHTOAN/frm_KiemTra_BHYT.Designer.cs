namespace VNS.HIS.UI.THANHTOAN
{
	// Token: 0x02000129 RID: 297
	public partial class frm_KiemTra_BHYT : global::System.Windows.Forms.Form
	{
		// Token: 0x06001F87 RID: 8071 RVA: 0x003DA1AC File Offset: 0x003D83AC
		protected override void Dispose(bool disposing)
		{
			if (disposing && this.components != null)
			{
				this.components.Dispose();
			}
			base.Dispose(disposing);
		}

		// Token: 0x06001F88 RID: 8072 RVA: 0x003DA1E4 File Offset: 0x003D83E4
		private void InitializeComponent()
		{
			global::Janus.Windows.GridEX.GridEXLayout gridEXLayout = new global::Janus.Windows.GridEX.GridEXLayout();
			global::System.ComponentModel.ComponentResourceManager componentResourceManager = new global::System.ComponentModel.ComponentResourceManager(typeof(global::VNS.HIS.UI.THANHTOAN.frm_KiemTra_BHYT));
			this.uiGroupBox2 = new global::Janus.Windows.EditControls.UIGroupBox();
			this.grdPaymentDetail = new global::Janus.Windows.GridEX.GridEX();
			this.grpTongTien = new global::Janus.Windows.EditControls.UIGroupBox();
			this.label22 = new global::System.Windows.Forms.Label();
			this.lblMoneyLetter = new global::System.Windows.Forms.Label();
			this.label21 = new global::System.Windows.Forms.Label();
			this.txtTienBNPhaiTra = new global::Janus.Windows.GridEX.EditControls.EditBox();
			this.label20 = new global::System.Windows.Forms.Label();
			this.label19 = new global::System.Windows.Forms.Label();
			this.txtTienPhuThu = new global::Janus.Windows.GridEX.EditControls.EditBox();
			this.label18 = new global::System.Windows.Forms.Label();
			this.txtTienBNCT = new global::Janus.Windows.GridEX.EditControls.EditBox();
			this.label17 = new global::System.Windows.Forms.Label();
			this.txtTienBHCT = new global::Janus.Windows.GridEX.EditControls.EditBox();
			this.label16 = new global::System.Windows.Forms.Label();
			this.txtSoTienGoc = new global::Janus.Windows.GridEX.EditControls.EditBox();
			this.cmdInPhieu_DongChiTra = new global::Janus.Windows.EditControls.UIButton();
			this.cmdPrintAll = new global::Janus.Windows.EditControls.UIButton();
			this.cmdExit = new global::Janus.Windows.EditControls.UIButton();
			this.label11 = new global::System.Windows.Forms.Label();
			this.txtTieuDe = new global::Janus.Windows.GridEX.EditControls.EditBox();
			this.dtNgayIn = new global::Janus.Windows.CalendarCombo.CalendarCombo();
			this.label15 = new global::System.Windows.Forms.Label();
			((global::System.ComponentModel.ISupportInitialize)this.uiGroupBox2).BeginInit();
			this.uiGroupBox2.SuspendLayout();
			((global::System.ComponentModel.ISupportInitialize)this.grdPaymentDetail).BeginInit();
			((global::System.ComponentModel.ISupportInitialize)this.grpTongTien).BeginInit();
			this.grpTongTien.SuspendLayout();
			base.SuspendLayout();
			this.uiGroupBox2.Controls.Add(this.grdPaymentDetail);
			this.uiGroupBox2.Dock = global::System.Windows.Forms.DockStyle.Top;
			this.uiGroupBox2.Font = new global::System.Drawing.Font("Microsoft Sans Serif", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.uiGroupBox2.Image = (global::System.Drawing.Image)componentResourceManager.GetObject("uiGroupBox2.Image");
			this.uiGroupBox2.Location = new global::System.Drawing.Point(0, 0);
			this.uiGroupBox2.Name = "uiGroupBox2";
			this.uiGroupBox2.Size = new global::System.Drawing.Size(997, 521);
			this.uiGroupBox2.TabIndex = 3;
			this.uiGroupBox2.Text = "&Thông tin thanh toán";
			this.uiGroupBox2.VisualStyle = global::Janus.Windows.UI.Dock.PanelVisualStyle.Office2003;
			this.grdPaymentDetail.AlternatingColors = true;
			this.grdPaymentDetail.BackColor = global::System.Drawing.Color.Silver;
			gridEXLayout.LayoutString = componentResourceManager.GetString("grdPaymentDetail_DesignTimeLayout.LayoutString");
			this.grdPaymentDetail.DesignTimeLayout = gridEXLayout;
			this.grdPaymentDetail.Dock = global::System.Windows.Forms.DockStyle.Fill;
			this.grdPaymentDetail.Font = new global::System.Drawing.Font("Microsoft Sans Serif", 8f);
			this.grdPaymentDetail.GroupByBoxFormatStyle.TextAlignment = global::Janus.Windows.GridEX.TextAlignment.Far;
			this.grdPaymentDetail.GroupByBoxVisible = false;
			this.grdPaymentDetail.GroupRowFormatStyle.FontBold = global::Janus.Windows.GridEX.TriState.True;
			this.grdPaymentDetail.GroupRowFormatStyle.ForeColor = global::System.Drawing.Color.Navy;
			this.grdPaymentDetail.GroupTotalRowFormatStyle.BackColor = global::System.Drawing.Color.FromArgb(255, 255, 192);
			this.grdPaymentDetail.GroupTotalRowFormatStyle.TextAlignment = global::Janus.Windows.GridEX.TextAlignment.Far;
			this.grdPaymentDetail.GroupTotals = global::Janus.Windows.GridEX.GroupTotals.Always;
			this.grdPaymentDetail.HideSelection = global::Janus.Windows.GridEX.HideSelection.Highlight;
			this.grdPaymentDetail.Location = new global::System.Drawing.Point(3, 18);
			this.grdPaymentDetail.Name = "grdPaymentDetail";
			this.grdPaymentDetail.Size = new global::System.Drawing.Size(991, 500);
			this.grdPaymentDetail.TabIndex = 486;
			this.grdPaymentDetail.TabStop = false;
			this.grdPaymentDetail.TotalRow = global::Janus.Windows.GridEX.InheritableBoolean.True;
			this.grdPaymentDetail.TotalRowFormatStyle.BackColor = global::System.Drawing.Color.FromArgb(255, 192, 192);
			this.grdPaymentDetail.TotalRowFormatStyle.FontBold = global::Janus.Windows.GridEX.TriState.True;
			this.grdPaymentDetail.TotalRowFormatStyle.TextAlignment = global::Janus.Windows.GridEX.TextAlignment.Far;
			this.grdPaymentDetail.TotalRowPosition = global::Janus.Windows.GridEX.TotalRowPosition.BottomFixed;
			this.grpTongTien.BackColor = global::System.Drawing.SystemColors.Control;
			this.grpTongTien.Controls.Add(this.label11);
			this.grpTongTien.Controls.Add(this.txtTieuDe);
			this.grpTongTien.Controls.Add(this.label22);
			this.grpTongTien.Controls.Add(this.lblMoneyLetter);
			this.grpTongTien.Controls.Add(this.label21);
			this.grpTongTien.Controls.Add(this.txtTienBNPhaiTra);
			this.grpTongTien.Controls.Add(this.label20);
			this.grpTongTien.Controls.Add(this.label19);
			this.grpTongTien.Controls.Add(this.txtTienPhuThu);
			this.grpTongTien.Controls.Add(this.label18);
			this.grpTongTien.Controls.Add(this.txtTienBNCT);
			this.grpTongTien.Controls.Add(this.label17);
			this.grpTongTien.Controls.Add(this.txtTienBHCT);
			this.grpTongTien.Controls.Add(this.label16);
			this.grpTongTien.Controls.Add(this.txtSoTienGoc);
			this.grpTongTien.Dock = global::System.Windows.Forms.DockStyle.Top;
			this.grpTongTien.Font = new global::System.Drawing.Font("Microsoft Sans Serif", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.grpTongTien.Location = new global::System.Drawing.Point(0, 521);
			this.grpTongTien.Name = "grpTongTien";
			this.grpTongTien.Size = new global::System.Drawing.Size(997, 111);
			this.grpTongTien.TabIndex = 70;
			this.grpTongTien.Text = "&Thông tin đồng chi trả BHYT (Đơn vị tính : vnđ)";
			this.label22.AutoSize = true;
			this.label22.Font = new global::System.Drawing.Font("Microsoft Sans Serif", 16f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.label22.ForeColor = global::System.Drawing.Color.Navy;
			this.label22.Location = new global::System.Drawing.Point(908, 41);
			this.label22.Name = "label22";
			this.label22.Size = new global::System.Drawing.Size(61, 26);
			this.label22.TabIndex = 520;
			this.label22.Text = "(vnđ)";
			this.lblMoneyLetter.AutoSize = true;
			this.lblMoneyLetter.Font = new global::System.Drawing.Font("Microsoft Sans Serif", 10f, global::System.Drawing.FontStyle.Bold | global::System.Drawing.FontStyle.Italic, global::System.Drawing.GraphicsUnit.Point, 0);
			this.lblMoneyLetter.ForeColor = global::System.Drawing.Color.Navy;
			this.lblMoneyLetter.Location = new global::System.Drawing.Point(160, 89);
			this.lblMoneyLetter.Name = "lblMoneyLetter";
			this.lblMoneyLetter.Size = new global::System.Drawing.Size(81, 17);
			this.lblMoneyLetter.TabIndex = 519;
			this.lblMoneyLetter.Text = "&Bằng chữ ";
			this.label21.AutoSize = true;
			this.label21.Font = new global::System.Drawing.Font("Microsoft Sans Serif", 10f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.label21.ForeColor = global::System.Drawing.Color.Navy;
			this.label21.Location = new global::System.Drawing.Point(14, 86);
			this.label21.Name = "label21";
			this.label21.Size = new global::System.Drawing.Size(76, 17);
			this.label21.TabIndex = 518;
			this.label21.Text = "&Bằng chữ :";
			this.txtTienBNPhaiTra.BackColor = global::System.Drawing.Color.FromArgb(0, 192, 192);
			this.txtTienBNPhaiTra.Font = new global::System.Drawing.Font("Microsoft Sans Serif", 22f, global::System.Drawing.FontStyle.Bold, global::System.Drawing.GraphicsUnit.Point, 0);
			this.txtTienBNPhaiTra.Location = new global::System.Drawing.Point(709, 36);
			this.txtTienBNPhaiTra.Name = "txtTienBNPhaiTra";
			this.txtTienBNPhaiTra.Size = new global::System.Drawing.Size(193, 41);
			this.txtTienBNPhaiTra.TabIndex = 517;
			this.label20.AutoSize = true;
			this.label20.Font = new global::System.Drawing.Font("Microsoft Sans Serif", 10f, global::System.Drawing.FontStyle.Bold, global::System.Drawing.GraphicsUnit.Point, 0);
			this.label20.ForeColor = global::System.Drawing.Color.Navy;
			this.label20.Location = new global::System.Drawing.Point(543, 48);
			this.label20.Name = "label20";
			this.label20.Size = new global::System.Drawing.Size(162, 17);
			this.label20.TabIndex = 516;
			this.label20.Text = "(1)+(2)=(BN phải trả)";
			this.label19.AutoSize = true;
			this.label19.Font = new global::System.Drawing.Font("Microsoft Sans Serif", 10f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.label19.ForeColor = global::System.Drawing.Color.Navy;
			this.label19.Location = new global::System.Drawing.Point(303, 63);
			this.label19.Name = "label19";
			this.label19.Size = new global::System.Drawing.Size(101, 17);
			this.label19.TabIndex = 515;
			this.label19.Text = "&Chênh lệch (2)";
			this.txtTienPhuThu.Font = new global::System.Drawing.Font("Microsoft Sans Serif", 10f, global::System.Drawing.FontStyle.Bold, global::System.Drawing.GraphicsUnit.Point, 0);
			this.txtTienPhuThu.Location = new global::System.Drawing.Point(406, 63);
			this.txtTienPhuThu.Name = "txtTienPhuThu";
			this.txtTienPhuThu.Size = new global::System.Drawing.Size(125, 23);
			this.txtTienPhuThu.TabIndex = 514;
			this.label18.AutoSize = true;
			this.label18.Font = new global::System.Drawing.Font("Microsoft Sans Serif", 10f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.label18.ForeColor = global::System.Drawing.Color.Navy;
			this.label18.Location = new global::System.Drawing.Point(14, 60);
			this.label18.Name = "label18";
			this.label18.Size = new global::System.Drawing.Size(146, 17);
			this.label18.TabIndex = 513;
			this.label18.Text = "&BNCT đồng chi trả (1)";
			this.txtTienBNCT.Font = new global::System.Drawing.Font("Microsoft Sans Serif", 10f, global::System.Drawing.FontStyle.Bold, global::System.Drawing.GraphicsUnit.Point, 0);
			this.txtTienBNCT.Location = new global::System.Drawing.Point(163, 58);
			this.txtTienBNCT.Name = "txtTienBNCT";
			this.txtTienBNCT.Size = new global::System.Drawing.Size(134, 23);
			this.txtTienBNCT.TabIndex = 512;
			this.label17.AutoSize = true;
			this.label17.Font = new global::System.Drawing.Font("Microsoft Sans Serif", 10f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.label17.ForeColor = global::System.Drawing.Color.Navy;
			this.label17.Location = new global::System.Drawing.Point(303, 30);
			this.label17.Name = "label17";
			this.label17.Size = new global::System.Drawing.Size(93, 17);
			this.label17.TabIndex = 511;
			this.label17.Text = "&Số tiền BHCT";
			this.txtTienBHCT.Font = new global::System.Drawing.Font("Microsoft Sans Serif", 10f, global::System.Drawing.FontStyle.Bold, global::System.Drawing.GraphicsUnit.Point, 0);
			this.txtTienBHCT.Location = new global::System.Drawing.Point(406, 27);
			this.txtTienBHCT.Name = "txtTienBHCT";
			this.txtTienBHCT.Size = new global::System.Drawing.Size(125, 23);
			this.txtTienBHCT.TabIndex = 510;
			this.label16.AutoSize = true;
			this.label16.Font = new global::System.Drawing.Font("Microsoft Sans Serif", 10f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.label16.ForeColor = global::System.Drawing.Color.Navy;
			this.label16.Location = new global::System.Drawing.Point(14, 24);
			this.label16.Name = "label16";
			this.label16.Size = new global::System.Drawing.Size(79, 17);
			this.label16.TabIndex = 509;
			this.label16.Text = "&Số tiền gốc";
			this.txtSoTienGoc.Font = new global::System.Drawing.Font("Microsoft Sans Serif", 10f, global::System.Drawing.FontStyle.Bold, global::System.Drawing.GraphicsUnit.Point, 0);
			this.txtSoTienGoc.Location = new global::System.Drawing.Point(163, 24);
			this.txtSoTienGoc.Name = "txtSoTienGoc";
			this.txtSoTienGoc.Size = new global::System.Drawing.Size(134, 23);
			this.txtSoTienGoc.TabIndex = 508;
			this.cmdInPhieu_DongChiTra.Font = new global::System.Drawing.Font("Microsoft Sans Serif", 9f, global::System.Drawing.FontStyle.Bold, global::System.Drawing.GraphicsUnit.Point, 0);
			this.cmdInPhieu_DongChiTra.Image = (global::System.Drawing.Image)componentResourceManager.GetObject("cmdInPhieu_DongChiTra.Image");
			this.cmdInPhieu_DongChiTra.ImageSize = new global::System.Drawing.Size(24, 24);
			this.cmdInPhieu_DongChiTra.Location = new global::System.Drawing.Point(409, 636);
			this.cmdInPhieu_DongChiTra.Name = "cmdInPhieu_DongChiTra";
			this.cmdInPhieu_DongChiTra.Size = new global::System.Drawing.Size(144, 35);
			this.cmdInPhieu_DongChiTra.TabIndex = 73;
			this.cmdInPhieu_DongChiTra.Text = "&In thu đồng chi trả (F4)";
			this.cmdInPhieu_DongChiTra.ToolTipText = "In phiếu thông tin của phần phiếu của phần thanh toán";
			this.cmdInPhieu_DongChiTra.Click += new global::System.EventHandler(this.cmdInPhieu_DongChiTra_Click);
			this.cmdPrintAll.Font = new global::System.Drawing.Font("Microsoft Sans Serif", 9f, global::System.Drawing.FontStyle.Bold, global::System.Drawing.GraphicsUnit.Point, 0);
			this.cmdPrintAll.Image = (global::System.Drawing.Image)componentResourceManager.GetObject("cmdPrintAll.Image");
			this.cmdPrintAll.ImageSize = new global::System.Drawing.Size(24, 24);
			this.cmdPrintAll.Location = new global::System.Drawing.Point(238, 636);
			this.cmdPrintAll.Name = "cmdPrintAll";
			this.cmdPrintAll.Size = new global::System.Drawing.Size(151, 35);
			this.cmdPrintAll.TabIndex = 72;
			this.cmdPrintAll.Text = "&In phôi BHYT (F5)";
			this.cmdPrintAll.ToolTipText = "In phiếu tổng hợp cho bệnh nhân";
			this.cmdPrintAll.Click += new global::System.EventHandler(this.cmdPrintAll_Click);
			this.cmdExit.DialogResult = global::System.Windows.Forms.DialogResult.Cancel;
			this.cmdExit.Font = new global::System.Drawing.Font("Microsoft Sans Serif", 9f, global::System.Drawing.FontStyle.Bold, global::System.Drawing.GraphicsUnit.Point, 0);
			this.cmdExit.Image = (global::System.Drawing.Image)componentResourceManager.GetObject("cmdExit.Image");
			this.cmdExit.ImageSize = new global::System.Drawing.Size(24, 24);
			this.cmdExit.Location = new global::System.Drawing.Point(570, 635);
			this.cmdExit.Name = "cmdExit";
			this.cmdExit.Size = new global::System.Drawing.Size(121, 36);
			this.cmdExit.TabIndex = 71;
			this.cmdExit.Text = "&Thoát(Esc)";
			this.cmdExit.Click += new global::System.EventHandler(this.cmdExit_Click);
			this.label11.AutoSize = true;
			this.label11.ForeColor = global::System.Drawing.Color.Navy;
			this.label11.Location = new global::System.Drawing.Point(554, 88);
			this.label11.Name = "label11";
			this.label11.Size = new global::System.Drawing.Size(48, 15);
			this.label11.TabIndex = 524;
			this.label11.Text = "&Tiêu đề";
			this.txtTieuDe.BackColor = global::System.Drawing.Color.FromArgb(0, 192, 192);
			this.txtTieuDe.CharacterCasing = global::System.Windows.Forms.CharacterCasing.Upper;
			this.txtTieuDe.Font = new global::System.Drawing.Font("Microsoft Sans Serif", 8f, global::System.Drawing.FontStyle.Bold, global::System.Drawing.GraphicsUnit.Point, 0);
			this.txtTieuDe.Location = new global::System.Drawing.Point(608, 86);
			this.txtTieuDe.Name = "txtTieuDe";
			this.txtTieuDe.Size = new global::System.Drawing.Size(387, 20);
			this.txtTieuDe.TabIndex = 523;
			this.txtTieuDe.Text = "BẢNG KÊ CHI PHÍ KHÁM, CHỮA BỆNH NGOẠI TRÚ";
			this.txtTieuDe.TextAlignment = global::Janus.Windows.GridEX.TextAlignment.Center;
			this.dtNgayIn.CustomFormat = "dd/MM/yyyy";
			this.dtNgayIn.DateFormat = global::Janus.Windows.CalendarCombo.DateFormat.Custom;
			this.dtNgayIn.DropDownCalendar.Name = "";
			this.dtNgayIn.Location = new global::System.Drawing.Point(89, 647);
			this.dtNgayIn.Name = "dtNgayIn";
			this.dtNgayIn.ShowUpDown = true;
			this.dtNgayIn.Size = new global::System.Drawing.Size(121, 20);
			this.dtNgayIn.TabIndex = 522;
			this.dtNgayIn.TabStop = false;
			this.label15.AutoSize = true;
			this.label15.ForeColor = global::System.Drawing.Color.Navy;
			this.label15.Location = new global::System.Drawing.Point(10, 650);
			this.label15.Name = "label15";
			this.label15.Size = new global::System.Drawing.Size(72, 13);
			this.label15.TabIndex = 521;
			this.label15.Text = "&Ngày in phiếu";
			base.AutoScaleDimensions = new global::System.Drawing.SizeF(6f, 13f);
			base.AutoScaleMode = global::System.Windows.Forms.AutoScaleMode.Font;
			this.BackColor = global::System.Drawing.Color.Silver;
			base.ClientSize = new global::System.Drawing.Size(997, 673);
			base.Controls.Add(this.cmdInPhieu_DongChiTra);
			base.Controls.Add(this.cmdPrintAll);
			base.Controls.Add(this.dtNgayIn);
			base.Controls.Add(this.label15);
			base.Controls.Add(this.cmdExit);
			base.Controls.Add(this.grpTongTien);
			base.Controls.Add(this.uiGroupBox2);
			base.FormBorderStyle = global::System.Windows.Forms.FormBorderStyle.Fixed3D;
			base.KeyPreview = true;
			base.MaximizeBox = false;
			base.MinimizeBox = false;
			base.Name = "frm_KiemTra_BHYT";
			base.StartPosition = global::System.Windows.Forms.FormStartPosition.CenterScreen;
			this.Text = "Kiểm tra thông tin của bảo hiểm";
			base.Load += new global::System.EventHandler(this.frm_KiemTra_BHYT_Load);
			((global::System.ComponentModel.ISupportInitialize)this.uiGroupBox2).EndInit();
			this.uiGroupBox2.ResumeLayout(false);
			((global::System.ComponentModel.ISupportInitialize)this.grdPaymentDetail).EndInit();
			((global::System.ComponentModel.ISupportInitialize)this.grpTongTien).EndInit();
			this.grpTongTien.ResumeLayout(false);
			this.grpTongTien.PerformLayout();
			base.ResumeLayout(false);
			base.PerformLayout();
		}

		// Token: 0x04003353 RID: 13139
		private global::System.ComponentModel.IContainer components = null;

		// Token: 0x04003354 RID: 13140
		private global::Janus.Windows.EditControls.UIGroupBox uiGroupBox2;

		// Token: 0x04003355 RID: 13141
		public global::Janus.Windows.GridEX.GridEX grdPaymentDetail;

		// Token: 0x04003356 RID: 13142
		private global::Janus.Windows.EditControls.UIGroupBox grpTongTien;

		// Token: 0x04003357 RID: 13143
		private global::System.Windows.Forms.Label label22;

		// Token: 0x04003358 RID: 13144
		private global::System.Windows.Forms.Label lblMoneyLetter;

		// Token: 0x04003359 RID: 13145
		private global::System.Windows.Forms.Label label21;

		// Token: 0x0400335A RID: 13146
		private global::Janus.Windows.GridEX.EditControls.EditBox txtTienBNPhaiTra;

		// Token: 0x0400335B RID: 13147
		private global::System.Windows.Forms.Label label20;

		// Token: 0x0400335C RID: 13148
		private global::System.Windows.Forms.Label label19;

		// Token: 0x0400335D RID: 13149
		private global::Janus.Windows.GridEX.EditControls.EditBox txtTienPhuThu;

		// Token: 0x0400335E RID: 13150
		private global::System.Windows.Forms.Label label18;

		// Token: 0x0400335F RID: 13151
		private global::Janus.Windows.GridEX.EditControls.EditBox txtTienBNCT;

		// Token: 0x04003360 RID: 13152
		private global::System.Windows.Forms.Label label17;

		// Token: 0x04003361 RID: 13153
		private global::Janus.Windows.GridEX.EditControls.EditBox txtTienBHCT;

		// Token: 0x04003362 RID: 13154
		private global::System.Windows.Forms.Label label16;

		// Token: 0x04003363 RID: 13155
		private global::Janus.Windows.GridEX.EditControls.EditBox txtSoTienGoc;

		// Token: 0x04003364 RID: 13156
		private global::Janus.Windows.EditControls.UIButton cmdInPhieu_DongChiTra;

		// Token: 0x04003365 RID: 13157
		internal global::Janus.Windows.EditControls.UIButton cmdPrintAll;

		// Token: 0x04003366 RID: 13158
		private global::Janus.Windows.EditControls.UIButton cmdExit;

		// Token: 0x04003367 RID: 13159
		private global::System.Windows.Forms.Label label11;

		// Token: 0x04003368 RID: 13160
		private global::Janus.Windows.GridEX.EditControls.EditBox txtTieuDe;

		// Token: 0x04003369 RID: 13161
		private global::Janus.Windows.CalendarCombo.CalendarCombo dtNgayIn;

		// Token: 0x0400336A RID: 13162
		private global::System.Windows.Forms.Label label15;
	}
}
