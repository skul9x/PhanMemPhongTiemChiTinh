namespace VNS.HIS.UI.THANHTOAN
{
	// Token: 0x0200011F RID: 287
	public partial class frm_PhanbotientheoPTTT : global::System.Windows.Forms.Form
	{
		// Token: 0x06001E44 RID: 7748 RVA: 0x003B4CD0 File Offset: 0x003B2ED0
		protected override void Dispose(bool disposing)
		{
			if (disposing && this.components != null)
			{
				this.components.Dispose();
			}
			base.Dispose(disposing);
		}

		// Token: 0x06001E45 RID: 7749 RVA: 0x003B4D08 File Offset: 0x003B2F08
		private void InitializeComponent()
		{
			this.components = new global::System.ComponentModel.Container();
			global::System.ComponentModel.ComponentResourceManager componentResourceManager = new global::System.ComponentModel.ComponentResourceManager(typeof(global::VNS.HIS.UI.THANHTOAN.frm_PhanbotientheoPTTT));
			global::Janus.Windows.GridEX.GridEXLayout gridEXLayout = new global::Janus.Windows.GridEX.GridEXLayout();
			this.cmdAccept = new global::Janus.Windows.EditControls.UIButton();
			this.cmdExit = new global::Janus.Windows.EditControls.UIButton();
			this.toolTip1 = new global::System.Windows.Forms.ToolTip(this.components);
			this.txtPttt = new global::VNS.HIS.UCs.AutoCompleteTextbox_Danhmucchung();
			this.pnlInfor = new global::System.Windows.Forms.Panel();
			this.txtTongtien = new global::MaskedTextBox.MaskedTextBox();
			this.pnlActions = new global::System.Windows.Forms.Panel();
			this.pnlHuyThanhtoan = new global::System.Windows.Forms.Panel();
			this.label9 = new global::System.Windows.Forms.Label();
			this.lblNgaythanhtoan = new global::System.Windows.Forms.Label();
			this.dtPaymentDate = new global::Janus.Windows.CalendarCombo.CalendarCombo();
			this.uiGroupBox2 = new global::Janus.Windows.EditControls.UIGroupBox();
			this.label2 = new global::System.Windows.Forms.Label();
			this.label1 = new global::System.Windows.Forms.Label();
			this.txtSotien = new global::MaskedTextBox.MaskedTextBox();
			this.grdList = new global::Janus.Windows.GridEX.GridEX();
			this.errorProvider1 = new global::System.Windows.Forms.ErrorProvider(this.components);
			this.pnlInfor.SuspendLayout();
			this.pnlActions.SuspendLayout();
			this.pnlHuyThanhtoan.SuspendLayout();
			((global::System.ComponentModel.ISupportInitialize)this.uiGroupBox2).BeginInit();
			this.uiGroupBox2.SuspendLayout();
			((global::System.ComponentModel.ISupportInitialize)this.grdList).BeginInit();
			((global::System.ComponentModel.ISupportInitialize)this.errorProvider1).BeginInit();
			base.SuspendLayout();
			this.cmdAccept.Anchor = (global::System.Windows.Forms.AnchorStyles.Bottom | global::System.Windows.Forms.AnchorStyles.Left);
			this.cmdAccept.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Bold, global::System.Drawing.GraphicsUnit.Point, 0);
			this.cmdAccept.Image = (global::System.Drawing.Image)componentResourceManager.GetObject("cmdAccept.Image");
			this.cmdAccept.ImageSize = new global::System.Drawing.Size(20, 20);
			this.cmdAccept.Location = new global::System.Drawing.Point(267, 7);
			this.cmdAccept.Name = "cmdAccept";
			this.cmdAccept.Size = new global::System.Drawing.Size(140, 44);
			this.cmdAccept.TabIndex = 4;
			this.cmdAccept.Text = "Chấp nhận(Ctrl+S)";
			this.toolTip1.SetToolTip(this.cmdAccept, "Nhấn vào đây để bắt đầu hủy thanh toán cho các mục được chọn trên lưới");
			this.cmdExit.Anchor = (global::System.Windows.Forms.AnchorStyles.Bottom | global::System.Windows.Forms.AnchorStyles.Left);
			this.cmdExit.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.cmdExit.Image = (global::System.Drawing.Image)componentResourceManager.GetObject("cmdExit.Image");
			this.cmdExit.ImageSize = new global::System.Drawing.Size(20, 20);
			this.cmdExit.Location = new global::System.Drawing.Point(421, 7);
			this.cmdExit.Name = "cmdExit";
			this.cmdExit.Size = new global::System.Drawing.Size(140, 44);
			this.cmdExit.TabIndex = 5;
			this.cmdExit.Text = "Thoát(Esc)";
			this.toolTip1.SetToolTip(this.cmdExit, "Nhấn vào đây để hủy bỏ việc phân bổ tiền theo phương thức thanh toán và quay lại màn hình chính");
			this.toolTip1.IsBalloon = true;
			this.toolTip1.ToolTipTitle = "Trợ giúp nhanh:";
			this.txtPttt._backcolor = global::System.Drawing.Color.WhiteSmoke;
			this.txtPttt._Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Bold, global::System.Drawing.GraphicsUnit.Point, 0);
			this.txtPttt.AutoCompleteList = (global::System.Collections.Generic.List<string>)componentResourceManager.GetObject("txtPttt.AutoCompleteList");
			this.txtPttt.BorderStyle = global::System.Windows.Forms.BorderStyle.FixedSingle;
			this.txtPttt.CaseSensitive = false;
			this.txtPttt.CompareNoID = true;
			this.txtPttt.DefaultCode = "-1";
			this.txtPttt.DefaultID = "-1";
			this.txtPttt.Drug_ID = null;
			this.txtPttt.ExtraWidth = 0;
			this.txtPttt.FillValueAfterSelect = false;
			this.txtPttt.Font = new global::System.Drawing.Font("Arial", 12f, global::System.Drawing.FontStyle.Bold);
			this.txtPttt.LOAI_DANHMUC = "PHUONGTHUCTHANHTOAN";
			this.txtPttt.Location = new global::System.Drawing.Point(229, 29);
			this.txtPttt.MaxHeight = -1;
			this.txtPttt.MinTypedCharacters = 2;
			this.txtPttt.MyCode = "-1";
			this.txtPttt.MyID = "-1";
			this.txtPttt.Name = "txtPttt";
			this.txtPttt.RaiseEvent = false;
			this.txtPttt.RaiseEventEnter = false;
			this.txtPttt.RaiseEventEnterWhenEmpty = false;
			this.txtPttt.SelectedIndex = -1;
			this.txtPttt.Size = new global::System.Drawing.Size(276, 26);
			this.txtPttt.splitChar = '@';
			this.txtPttt.splitCharIDAndCode = '#';
			this.txtPttt.TabIndex = 0;
			this.txtPttt.TakeCode = false;
			this.toolTip1.SetToolTip(this.txtPttt, "Nhấn vào đây để xem và bổ sung thêm danh mục dân tộc");
			this.txtPttt.txtMyCode = null;
			this.txtPttt.txtMyCode_Edit = null;
			this.txtPttt.txtMyID = null;
			this.txtPttt.txtMyID_Edit = null;
			this.txtPttt.txtMyName = null;
			this.txtPttt.txtMyName_Edit = null;
			this.txtPttt.txtNext = null;
			this.pnlInfor.Controls.Add(this.txtTongtien);
			this.pnlInfor.Controls.Add(this.pnlActions);
			this.pnlInfor.Controls.Add(this.label9);
			this.pnlInfor.Controls.Add(this.lblNgaythanhtoan);
			this.pnlInfor.Controls.Add(this.dtPaymentDate);
			this.pnlInfor.Dock = global::System.Windows.Forms.DockStyle.Bottom;
			this.pnlInfor.Location = new global::System.Drawing.Point(0, 469);
			this.pnlInfor.Name = "pnlInfor";
			this.pnlInfor.Size = new global::System.Drawing.Size(784, 93);
			this.pnlInfor.TabIndex = 8;
			this.txtTongtien.BackColor = global::System.Drawing.Color.White;
			this.txtTongtien.BorderStyle = global::System.Windows.Forms.BorderStyle.FixedSingle;
			this.txtTongtien.Font = new global::System.Drawing.Font("Arial", 9.75f, global::System.Drawing.FontStyle.Bold, global::System.Drawing.GraphicsUnit.Point, 0);
			this.txtTongtien.Location = new global::System.Drawing.Point(533, 7);
			this.txtTongtien.Masked = global::MaskedTextBox.Mask.Decimal;
			this.txtTongtien.Name = "txtTongtien";
			this.txtTongtien.ReadOnly = true;
			this.txtTongtien.Size = new global::System.Drawing.Size(220, 22);
			this.txtTongtien.TabIndex = 3;
			this.txtTongtien.TabStop = false;
			this.txtTongtien.TextAlign = global::System.Windows.Forms.HorizontalAlignment.Right;
			this.pnlActions.Controls.Add(this.pnlHuyThanhtoan);
			this.pnlActions.Dock = global::System.Windows.Forms.DockStyle.Bottom;
			this.pnlActions.Location = new global::System.Drawing.Point(0, 35);
			this.pnlActions.Name = "pnlActions";
			this.pnlActions.Size = new global::System.Drawing.Size(784, 58);
			this.pnlActions.TabIndex = 0;
			this.pnlHuyThanhtoan.Controls.Add(this.cmdAccept);
			this.pnlHuyThanhtoan.Controls.Add(this.cmdExit);
			this.pnlHuyThanhtoan.Dock = global::System.Windows.Forms.DockStyle.Fill;
			this.pnlHuyThanhtoan.Location = new global::System.Drawing.Point(0, 0);
			this.pnlHuyThanhtoan.Name = "pnlHuyThanhtoan";
			this.pnlHuyThanhtoan.Size = new global::System.Drawing.Size(784, 58);
			this.pnlHuyThanhtoan.TabIndex = 1;
			this.label9.Font = new global::System.Drawing.Font("Arial", 10f, global::System.Drawing.FontStyle.Bold);
			this.label9.ForeColor = global::System.Drawing.Color.FromArgb(0, 0, 64);
			this.label9.Location = new global::System.Drawing.Point(384, 7);
			this.label9.Name = "label9";
			this.label9.Size = new global::System.Drawing.Size(143, 24);
			this.label9.TabIndex = 371;
			this.label9.Text = "Tổng tiền";
			this.label9.TextAlign = global::System.Drawing.ContentAlignment.MiddleRight;
			this.lblNgaythanhtoan.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Bold, global::System.Drawing.GraphicsUnit.Point, 0);
			this.lblNgaythanhtoan.ForeColor = global::System.Drawing.Color.Navy;
			this.lblNgaythanhtoan.Location = new global::System.Drawing.Point(3, 7);
			this.lblNgaythanhtoan.Name = "lblNgaythanhtoan";
			this.lblNgaythanhtoan.Size = new global::System.Drawing.Size(143, 24);
			this.lblNgaythanhtoan.TabIndex = 27;
			this.lblNgaythanhtoan.Text = "Ngày thanh toán:";
			this.lblNgaythanhtoan.TextAlign = global::System.Drawing.ContentAlignment.MiddleRight;
			this.dtPaymentDate.CustomFormat = "dd/MM/yyyy HH:mm:ss";
			this.dtPaymentDate.DateFormat = global::Janus.Windows.CalendarCombo.DateFormat.Custom;
			this.dtPaymentDate.DropDownCalendar.FirstMonth = new global::System.DateTime(2014, 4, 1, 0, 0, 0, 0);
			this.dtPaymentDate.DropDownCalendar.Name = "";
			this.dtPaymentDate.Enabled = false;
			this.dtPaymentDate.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.dtPaymentDate.Location = new global::System.Drawing.Point(157, 8);
			this.dtPaymentDate.Name = "dtPaymentDate";
			this.dtPaymentDate.ShowUpDown = true;
			this.dtPaymentDate.Size = new global::System.Drawing.Size(215, 21);
			this.dtPaymentDate.TabIndex = 2;
			this.dtPaymentDate.TabStop = false;
			this.dtPaymentDate.Value = new global::System.DateTime(2013, 6, 19, 0, 0, 0, 0);
			this.uiGroupBox2.Controls.Add(this.label2);
			this.uiGroupBox2.Controls.Add(this.label1);
			this.uiGroupBox2.Controls.Add(this.txtSotien);
			this.uiGroupBox2.Controls.Add(this.txtPttt);
			this.uiGroupBox2.Controls.Add(this.grdList);
			this.uiGroupBox2.Dock = global::System.Windows.Forms.DockStyle.Fill;
			this.uiGroupBox2.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Bold, global::System.Drawing.GraphicsUnit.Point, 0);
			this.uiGroupBox2.Location = new global::System.Drawing.Point(0, 0);
			this.uiGroupBox2.Name = "uiGroupBox2";
			this.uiGroupBox2.Size = new global::System.Drawing.Size(784, 469);
			this.uiGroupBox2.TabIndex = 9;
			this.uiGroupBox2.Text = "Chi tiết phân bổ tiền theo hình thức thanh toán";
			this.uiGroupBox2.VisualStyle = global::Janus.Windows.UI.Dock.PanelVisualStyle.Office2003;
			this.label2.Font = new global::System.Drawing.Font("Arial", 12f, global::System.Drawing.FontStyle.Bold);
			this.label2.ForeColor = global::System.Drawing.Color.Navy;
			this.label2.Location = new global::System.Drawing.Point(511, 30);
			this.label2.Name = "label2";
			this.label2.Size = new global::System.Drawing.Size(86, 24);
			this.label2.TabIndex = 384;
			this.label2.Text = "Số tiền:";
			this.label2.TextAlign = global::System.Drawing.ContentAlignment.MiddleRight;
			this.label1.Font = new global::System.Drawing.Font("Arial", 12f, global::System.Drawing.FontStyle.Bold);
			this.label1.ForeColor = global::System.Drawing.Color.Navy;
			this.label1.Location = new global::System.Drawing.Point(6, 28);
			this.label1.Name = "label1";
			this.label1.Size = new global::System.Drawing.Size(217, 24);
			this.label1.TabIndex = 383;
			this.label1.Text = "Phương thức thanh toán:";
			this.label1.TextAlign = global::System.Drawing.ContentAlignment.MiddleRight;
			this.txtSotien.BackColor = global::System.Drawing.Color.White;
			this.txtSotien.BorderStyle = global::System.Windows.Forms.BorderStyle.FixedSingle;
			this.txtSotien.Font = new global::System.Drawing.Font("Arial", 12f, global::System.Drawing.FontStyle.Bold);
			this.txtSotien.Location = new global::System.Drawing.Point(603, 28);
			this.txtSotien.Masked = global::MaskedTextBox.Mask.Decimal;
			this.txtSotien.Name = "txtSotien";
			this.txtSotien.Size = new global::System.Drawing.Size(169, 26);
			this.txtSotien.TabIndex = 1;
			this.txtSotien.TextAlign = global::System.Windows.Forms.HorizontalAlignment.Right;
			this.grdList.AlternatingRowFormatStyle.BackColor = global::System.Drawing.Color.FromArgb(224, 224, 224);
			this.grdList.BuiltInTextsData = "<LocalizableData ID=\"LocalizableStrings\" Collection=\"true\"><RecordNavigator>Số bản ghi:|/</RecordNavigator></LocalizableData>";
			this.grdList.CellSelectionMode = global::Janus.Windows.GridEX.CellSelectionMode.SingleCell;
			gridEXLayout.LayoutString = componentResourceManager.GetString("grdList_DesignTimeLayout.LayoutString");
			this.grdList.DesignTimeLayout = gridEXLayout;
			this.grdList.Dock = global::System.Windows.Forms.DockStyle.Bottom;
			this.grdList.FilterRowFormatStyle.BackColor = global::System.Drawing.Color.FromArgb(192, 255, 192);
			this.grdList.FilterRowUpdateMode = global::Janus.Windows.GridEX.FilterRowUpdateMode.WhenValueChanges;
			this.grdList.Font = new global::System.Drawing.Font("Arial", 14.25f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.grdList.FrozenColumns = 10;
			this.grdList.GroupByBoxVisible = false;
			this.grdList.GroupRowFormatStyle.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Bold);
			this.grdList.GroupRowFormatStyle.ForeColor = global::System.Drawing.Color.FromArgb(0, 0, 64);
			this.grdList.GroupTotalRowFormatStyle.BackColor = global::System.Drawing.Color.FromArgb(255, 255, 192);
			this.grdList.GroupTotals = global::Janus.Windows.GridEX.GroupTotals.Always;
			this.grdList.HideSelection = global::Janus.Windows.GridEX.HideSelection.Highlight;
			this.grdList.Location = new global::System.Drawing.Point(3, 68);
			this.grdList.Name = "grdList";
			this.grdList.RecordNavigator = true;
			this.grdList.RowHeaders = global::Janus.Windows.GridEX.InheritableBoolean.True;
			this.grdList.SelectedFormatStyle.BackColor = global::System.Drawing.Color.SteelBlue;
			this.grdList.Size = new global::System.Drawing.Size(778, 398);
			this.grdList.TabIndex = 116;
			this.grdList.TableHeaders = global::Janus.Windows.GridEX.InheritableBoolean.Default;
			this.grdList.TotalRow = global::Janus.Windows.GridEX.InheritableBoolean.True;
			this.grdList.TotalRowFormatStyle.BackColor = global::System.Drawing.Color.FromArgb(192, 255, 192);
			this.grdList.TotalRowFormatStyle.FontBold = global::Janus.Windows.GridEX.TriState.True;
			this.grdList.TotalRowPosition = global::Janus.Windows.GridEX.TotalRowPosition.BottomFixed;
			this.grdList.VisualStyle = global::Janus.Windows.GridEX.VisualStyle.VS2005;
			this.errorProvider1.ContainerControl = this;
			base.AutoScaleDimensions = new global::System.Drawing.SizeF(6f, 13f);
			base.AutoScaleMode = global::System.Windows.Forms.AutoScaleMode.Font;
			base.ClientSize = new global::System.Drawing.Size(784, 562);
			base.Controls.Add(this.uiGroupBox2);
			base.Controls.Add(this.pnlInfor);
			base.KeyPreview = true;
			base.MaximizeBox = false;
			base.MinimizeBox = false;
			base.Name = "frm_PhanbotientheoPTTT";
			base.ShowIcon = false;
			base.StartPosition = global::System.Windows.Forms.FormStartPosition.CenterScreen;
			this.Text = "Phân bổ tiền theo hình thức thanh toán";
			this.pnlInfor.ResumeLayout(false);
			this.pnlInfor.PerformLayout();
			this.pnlActions.ResumeLayout(false);
			this.pnlHuyThanhtoan.ResumeLayout(false);
			((global::System.ComponentModel.ISupportInitialize)this.uiGroupBox2).EndInit();
			this.uiGroupBox2.ResumeLayout(false);
			this.uiGroupBox2.PerformLayout();
			((global::System.ComponentModel.ISupportInitialize)this.grdList).EndInit();
			((global::System.ComponentModel.ISupportInitialize)this.errorProvider1).EndInit();
			base.ResumeLayout(false);
		}

		// Token: 0x04003143 RID: 12611
		private global::System.ComponentModel.IContainer components = null;

		// Token: 0x04003144 RID: 12612
		private global::Janus.Windows.EditControls.UIButton cmdAccept;

		// Token: 0x04003145 RID: 12613
		private global::Janus.Windows.EditControls.UIButton cmdExit;

		// Token: 0x04003146 RID: 12614
		private global::System.Windows.Forms.ToolTip toolTip1;

		// Token: 0x04003147 RID: 12615
		private global::System.Windows.Forms.Panel pnlInfor;

		// Token: 0x04003148 RID: 12616
		private global::System.Windows.Forms.Panel pnlActions;

		// Token: 0x04003149 RID: 12617
		private global::System.Windows.Forms.Panel pnlHuyThanhtoan;

		// Token: 0x0400314A RID: 12618
		private global::Janus.Windows.EditControls.UIGroupBox uiGroupBox2;

		// Token: 0x0400314B RID: 12619
		private global::System.Windows.Forms.Label label9;

		// Token: 0x0400314C RID: 12620
		private global::System.Windows.Forms.Label lblNgaythanhtoan;

		// Token: 0x0400314D RID: 12621
		private global::Janus.Windows.CalendarCombo.CalendarCombo dtPaymentDate;

		// Token: 0x0400314E RID: 12622
		private global::Janus.Windows.GridEX.GridEX grdList;

		// Token: 0x0400314F RID: 12623
		private global::System.Windows.Forms.ErrorProvider errorProvider1;

		// Token: 0x04003150 RID: 12624
		private global::MaskedTextBox.MaskedTextBox txtTongtien;

		// Token: 0x04003151 RID: 12625
		private global::System.Windows.Forms.Label label2;

		// Token: 0x04003152 RID: 12626
		private global::System.Windows.Forms.Label label1;

		// Token: 0x04003153 RID: 12627
		private global::MaskedTextBox.MaskedTextBox txtSotien;

		// Token: 0x04003154 RID: 12628
		private global::VNS.HIS.UCs.AutoCompleteTextbox_Danhmucchung txtPttt;
	}
}
