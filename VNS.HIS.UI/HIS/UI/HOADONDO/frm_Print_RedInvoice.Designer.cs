namespace VNS.HIS.UI.HOADONDO
{
	// Token: 0x020000BE RID: 190
	public partial class frm_Print_RedInvoice : global::System.Windows.Forms.Form
	{
		// Token: 0x06000FCC RID: 4044 RVA: 0x001EBF04 File Offset: 0x001EA104
		protected override void Dispose(bool disposing)
		{
			if (disposing && this.components != null)
			{
				this.components.Dispose();
			}
			base.Dispose(disposing);
		}

		// Token: 0x06000FCD RID: 4045 RVA: 0x001EBF3C File Offset: 0x001EA13C
		private void InitializeComponent()
		{
			this.components = new global::System.ComponentModel.Container();
			global::System.ComponentModel.ComponentResourceManager componentResourceManager = new global::System.ComponentModel.ComponentResourceManager(typeof(global::VNS.HIS.UI.HOADONDO.frm_Print_RedInvoice));
			global::Janus.Windows.GridEX.GridEXLayout gridEXLayout = new global::Janus.Windows.GridEX.GridEXLayout();
			global::Janus.Windows.GridEX.GridEXLayout gridEXLayout2 = new global::Janus.Windows.GridEX.GridEXLayout();
			this.cmdThoat = new global::System.Windows.Forms.Button();
			this.cmdPrint = new global::System.Windows.Forms.Button();
			this.errorProvider1 = new global::System.Windows.Forms.ErrorProvider(this.components);
			this.errorProvider2 = new global::System.Windows.Forms.ErrorProvider(this.components);
			this.errorProvider3 = new global::System.Windows.Forms.ErrorProvider(this.components);
			this.uiGroupBox1 = new global::Janus.Windows.EditControls.UIGroupBox();
			this.grdList = new global::Janus.Windows.GridEX.GridEX();
			this.grdHoaDonCapPhat = new global::Janus.Windows.GridEX.GridEX();
			this.label1 = new global::System.Windows.Forms.Label();
			this.txtMauHD = new global::Janus.Windows.GridEX.EditControls.EditBox();
			this.txtKiHieu = new global::Janus.Windows.GridEX.EditControls.EditBox();
			this.label2 = new global::System.Windows.Forms.Label();
			this.txtSerie = new global::Janus.Windows.GridEX.EditControls.EditBox();
			this.label3 = new global::System.Windows.Forms.Label();
			this.lblStaff_Name = new global::System.Windows.Forms.Label();
			this.label4 = new global::System.Windows.Forms.Label();
			this.label5 = new global::System.Windows.Forms.Label();
			this.cboLy_Do = new global::Janus.Windows.EditControls.UIComboBox();
			this.label6 = new global::System.Windows.Forms.Label();
			this.cboPrinter = new global::Janus.Windows.EditControls.UIComboBox();
			this.label7 = new global::System.Windows.Forms.Label();
			this.txtMaQuyen = new global::Janus.Windows.GridEX.EditControls.EditBox();
			((global::System.ComponentModel.ISupportInitialize)this.errorProvider1).BeginInit();
			((global::System.ComponentModel.ISupportInitialize)this.errorProvider2).BeginInit();
			((global::System.ComponentModel.ISupportInitialize)this.errorProvider3).BeginInit();
			((global::System.ComponentModel.ISupportInitialize)this.uiGroupBox1).BeginInit();
			this.uiGroupBox1.SuspendLayout();
			((global::System.ComponentModel.ISupportInitialize)this.grdList).BeginInit();
			((global::System.ComponentModel.ISupportInitialize)this.grdHoaDonCapPhat).BeginInit();
			base.SuspendLayout();
			this.cmdThoat.Anchor = global::System.Windows.Forms.AnchorStyles.Bottom;
			this.cmdThoat.Font = new global::System.Drawing.Font("Microsoft Sans Serif", 9f, global::System.Drawing.FontStyle.Bold, global::System.Drawing.GraphicsUnit.Point, 0);
			this.cmdThoat.Image = (global::System.Drawing.Image)componentResourceManager.GetObject("cmdThoat.Image");
			this.cmdThoat.ImageAlign = global::System.Drawing.ContentAlignment.MiddleLeft;
			this.cmdThoat.Location = new global::System.Drawing.Point(409, 316);
			this.cmdThoat.Name = "cmdThoat";
			this.cmdThoat.Size = new global::System.Drawing.Size(116, 31);
			this.cmdThoat.TabIndex = 2;
			this.cmdThoat.Text = "&Thoát(Esc)";
			this.cmdThoat.UseVisualStyleBackColor = true;
			this.cmdThoat.Click += new global::System.EventHandler(this.cmdThoat_Click);
			this.cmdPrint.Anchor = global::System.Windows.Forms.AnchorStyles.Bottom;
			this.cmdPrint.Font = new global::System.Drawing.Font("Microsoft Sans Serif", 9f, global::System.Drawing.FontStyle.Bold, global::System.Drawing.GraphicsUnit.Point, 0);
			this.cmdPrint.Image = (global::System.Drawing.Image)componentResourceManager.GetObject("cmdPrint.Image");
			this.cmdPrint.ImageAlign = global::System.Drawing.ContentAlignment.MiddleLeft;
			this.cmdPrint.Location = new global::System.Drawing.Point(262, 316);
			this.cmdPrint.Name = "cmdPrint";
			this.cmdPrint.Size = new global::System.Drawing.Size(141, 31);
			this.cmdPrint.TabIndex = 1;
			this.cmdPrint.Text = "&In hóa đơn (F4)";
			this.cmdPrint.TextAlign = global::System.Drawing.ContentAlignment.MiddleRight;
			this.cmdPrint.UseVisualStyleBackColor = true;
			this.cmdPrint.Click += new global::System.EventHandler(this.cmdPrint_Click);
			this.errorProvider1.ContainerControl = this;
			this.errorProvider2.ContainerControl = this;
			this.errorProvider3.ContainerControl = this;
			this.uiGroupBox1.Controls.Add(this.grdList);
			this.uiGroupBox1.Controls.Add(this.grdHoaDonCapPhat);
			this.uiGroupBox1.Dock = global::System.Windows.Forms.DockStyle.Top;
			this.uiGroupBox1.Image = (global::System.Drawing.Image)componentResourceManager.GetObject("uiGroupBox1.Image");
			this.uiGroupBox1.Location = new global::System.Drawing.Point(0, 0);
			this.uiGroupBox1.Name = "uiGroupBox1";
			this.uiGroupBox1.Size = new global::System.Drawing.Size(796, 245);
			this.uiGroupBox1.TabIndex = 0;
			this.uiGroupBox1.Text = "&Thông tin hóa đơn";
			this.grdList.AllowEdit = global::Janus.Windows.GridEX.InheritableBoolean.False;
			this.grdList.AlternatingColors = true;
			this.grdList.BuiltInTextsData = "<LocalizableData ID=\"LocalizableStrings\" Collection=\"true\"><FilterRowInfoText>Lọc thông tin</FilterRowInfoText></LocalizableData>";
			this.grdList.CardColumnHeaderFormatStyle.FontBold = global::Janus.Windows.GridEX.TriState.True;
			this.grdList.CardSpacing = 0;
			this.grdList.CardViewGridlines = global::Janus.Windows.GridEX.CardViewGridlines.Both;
			this.grdList.CardWidth = 568;
			this.grdList.CenterSingleCard = false;
			gridEXLayout.LayoutString = componentResourceManager.GetString("grdList_DesignTimeLayout.LayoutString");
			this.grdList.DesignTimeLayout = gridEXLayout;
			this.grdList.Dock = global::System.Windows.Forms.DockStyle.Fill;
			this.grdList.DynamicFiltering = true;
			this.grdList.FilterRowButtonStyle = global::Janus.Windows.GridEX.FilterRowButtonStyle.ConditionOperatorDropDown;
			this.grdList.FilterRowFormatStyle.BackColor = global::System.Drawing.Color.FromArgb(255, 255, 192);
			this.grdList.FilterRowUpdateMode = global::Janus.Windows.GridEX.FilterRowUpdateMode.WhenValueChanges;
			this.grdList.Font = new global::System.Drawing.Font("Microsoft Sans Serif", 8f);
			this.grdList.GroupByBoxVisible = false;
			this.grdList.HideSelection = global::Janus.Windows.GridEX.HideSelection.Highlight;
			this.grdList.Location = new global::System.Drawing.Point(221, 18);
			this.grdList.Name = "grdList";
			this.grdList.RowHeaders = global::Janus.Windows.GridEX.InheritableBoolean.True;
			this.grdList.Size = new global::System.Drawing.Size(572, 224);
			this.grdList.TabIndex = 33;
			this.grdList.View = global::Janus.Windows.GridEX.View.SingleCard;
			this.grdHoaDonCapPhat.AllowEdit = global::Janus.Windows.GridEX.InheritableBoolean.False;
			gridEXLayout2.LayoutString = componentResourceManager.GetString("grdHoaDonCapPhat_DesignTimeLayout.LayoutString");
			this.grdHoaDonCapPhat.DesignTimeLayout = gridEXLayout2;
			this.grdHoaDonCapPhat.Dock = global::System.Windows.Forms.DockStyle.Left;
			this.grdHoaDonCapPhat.Font = new global::System.Drawing.Font("Microsoft Sans Serif", 8.25f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.grdHoaDonCapPhat.GroupByBoxVisible = false;
			this.grdHoaDonCapPhat.HideSelection = global::Janus.Windows.GridEX.HideSelection.Highlight;
			this.grdHoaDonCapPhat.Location = new global::System.Drawing.Point(3, 18);
			this.grdHoaDonCapPhat.Name = "grdHoaDonCapPhat";
			this.grdHoaDonCapPhat.RowHeaders = global::Janus.Windows.GridEX.InheritableBoolean.True;
			this.grdHoaDonCapPhat.Size = new global::System.Drawing.Size(218, 224);
			this.grdHoaDonCapPhat.TabIndex = 32;
			this.grdHoaDonCapPhat.SelectionChanged += new global::System.EventHandler(this.grdHoaDonCapPhat_SelectionChanged);
			this.label1.AutoSize = true;
			this.label1.Font = new global::System.Drawing.Font("Microsoft Sans Serif", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.label1.Location = new global::System.Drawing.Point(9, 257);
			this.label1.Name = "label1";
			this.label1.Size = new global::System.Drawing.Size(80, 15);
			this.label1.TabIndex = 3;
			this.label1.Text = "Mẫu hóa đơn";
			this.txtMauHD.Enabled = false;
			this.txtMauHD.Location = new global::System.Drawing.Point(91, 254);
			this.txtMauHD.Name = "txtMauHD";
			this.txtMauHD.Size = new global::System.Drawing.Size(100, 20);
			this.txtMauHD.TabIndex = 4;
			this.txtKiHieu.Enabled = false;
			this.txtKiHieu.Location = new global::System.Drawing.Point(249, 254);
			this.txtKiHieu.Name = "txtKiHieu";
			this.txtKiHieu.Size = new global::System.Drawing.Size(100, 20);
			this.txtKiHieu.TabIndex = 6;
			this.label2.AutoSize = true;
			this.label2.Font = new global::System.Drawing.Font("Microsoft Sans Serif", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.label2.Location = new global::System.Drawing.Point(201, 257);
			this.label2.Name = "label2";
			this.label2.Size = new global::System.Drawing.Size(47, 15);
			this.label2.TabIndex = 5;
			this.label2.Text = "Ký hiệu";
			this.txtSerie.BackColor = global::System.Drawing.Color.FromArgb(255, 192, 192);
			this.txtSerie.Font = new global::System.Drawing.Font("Microsoft Sans Serif", 9f, global::System.Drawing.FontStyle.Bold, global::System.Drawing.GraphicsUnit.Point, 0);
			this.txtSerie.Location = new global::System.Drawing.Point(91, 284);
			this.txtSerie.Name = "txtSerie";
			this.txtSerie.Size = new global::System.Drawing.Size(100, 21);
			this.txtSerie.TabIndex = 8;
			this.txtSerie.KeyDown += new global::System.Windows.Forms.KeyEventHandler(this.txtSerie_KeyDown);
			this.txtSerie.KeyPress += new global::System.Windows.Forms.KeyPressEventHandler(this.txtSerie_KeyPress);
			this.txtSerie.Leave += new global::System.EventHandler(this.txtSerie_Leave);
			this.label3.AutoSize = true;
			this.label3.Font = new global::System.Drawing.Font("Microsoft Sans Serif", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.label3.Location = new global::System.Drawing.Point(12, 287);
			this.label3.Name = "label3";
			this.label3.Size = new global::System.Drawing.Size(36, 15);
			this.label3.TabIndex = 7;
			this.label3.Text = "Serie";
			this.lblStaff_Name.Anchor = (global::System.Windows.Forms.AnchorStyles.Top | global::System.Windows.Forms.AnchorStyles.Right);
			this.lblStaff_Name.AutoSize = true;
			this.lblStaff_Name.Font = new global::System.Drawing.Font("Microsoft Sans Serif", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.lblStaff_Name.Location = new global::System.Drawing.Point(587, 257);
			this.lblStaff_Name.Name = "lblStaff_Name";
			this.lblStaff_Name.Size = new global::System.Drawing.Size(53, 15);
			this.lblStaff_Name.TabIndex = 9;
			this.lblStaff_Name.Text = "Người in";
			this.label4.Anchor = (global::System.Windows.Forms.AnchorStyles.Top | global::System.Windows.Forms.AnchorStyles.Right);
			this.label4.AutoSize = true;
			this.label4.Font = new global::System.Drawing.Font("Microsoft Sans Serif", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.label4.Location = new global::System.Drawing.Point(528, 257);
			this.label4.Name = "label4";
			this.label4.Size = new global::System.Drawing.Size(53, 15);
			this.label4.TabIndex = 10;
			this.label4.Text = "Người in";
			this.label5.AutoSize = true;
			this.label5.Font = new global::System.Drawing.Font("Microsoft Sans Serif", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.label5.Location = new global::System.Drawing.Point(201, 287);
			this.label5.Name = "label5";
			this.label5.Size = new global::System.Drawing.Size(36, 15);
			this.label5.TabIndex = 11;
			this.label5.Text = "Lý do";
			this.cboLy_Do.ComboStyle = global::Janus.Windows.EditControls.ComboStyle.DropDownList;
			this.cboLy_Do.Location = new global::System.Drawing.Point(249, 284);
			this.cboLy_Do.Name = "cboLy_Do";
			this.cboLy_Do.Size = new global::System.Drawing.Size(273, 20);
			this.cboLy_Do.TabIndex = 12;
			this.cboLy_Do.SelectedIndexChanged += new global::System.EventHandler(this.cboLy_Do_SelectedIndexChanged);
			this.label6.AutoSize = true;
			this.label6.Font = new global::System.Drawing.Font("Microsoft Sans Serif", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.label6.Location = new global::System.Drawing.Point(528, 286);
			this.label6.Name = "label6";
			this.label6.Size = new global::System.Drawing.Size(43, 15);
			this.label6.TabIndex = 13;
			this.label6.Text = "Máy in";
			this.cboPrinter.ComboStyle = global::Janus.Windows.EditControls.ComboStyle.DropDownList;
			this.cboPrinter.Location = new global::System.Drawing.Point(579, 284);
			this.cboPrinter.Name = "cboPrinter";
			this.cboPrinter.Size = new global::System.Drawing.Size(217, 20);
			this.cboPrinter.TabIndex = 14;
			this.label7.AutoSize = true;
			this.label7.Font = new global::System.Drawing.Font("Microsoft Sans Serif", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.label7.Location = new global::System.Drawing.Point(355, 257);
			this.label7.Name = "label7";
			this.label7.Size = new global::System.Drawing.Size(61, 15);
			this.label7.TabIndex = 15;
			this.label7.Text = "Mã quyển";
			this.txtMaQuyen.Enabled = false;
			this.txtMaQuyen.Location = new global::System.Drawing.Point(422, 254);
			this.txtMaQuyen.Name = "txtMaQuyen";
			this.txtMaQuyen.Size = new global::System.Drawing.Size(100, 20);
			this.txtMaQuyen.TabIndex = 16;
			base.AutoScaleDimensions = new global::System.Drawing.SizeF(6f, 13f);
			base.AutoScaleMode = global::System.Windows.Forms.AutoScaleMode.Font;
			base.ClientSize = new global::System.Drawing.Size(796, 352);
			base.Controls.Add(this.txtMaQuyen);
			base.Controls.Add(this.label7);
			base.Controls.Add(this.cboPrinter);
			base.Controls.Add(this.label6);
			base.Controls.Add(this.cboLy_Do);
			base.Controls.Add(this.label5);
			base.Controls.Add(this.label4);
			base.Controls.Add(this.lblStaff_Name);
			base.Controls.Add(this.txtSerie);
			base.Controls.Add(this.label3);
			base.Controls.Add(this.txtKiHieu);
			base.Controls.Add(this.label2);
			base.Controls.Add(this.txtMauHD);
			base.Controls.Add(this.label1);
			base.Controls.Add(this.uiGroupBox1);
			base.Controls.Add(this.cmdThoat);
			base.Controls.Add(this.cmdPrint);
			base.FormBorderStyle = global::System.Windows.Forms.FormBorderStyle.Fixed3D;
			base.KeyPreview = true;
			base.MaximizeBox = false;
			base.MinimizeBox = false;
			base.Name = "frm_Print_RedInvoice";
			base.StartPosition = global::System.Windows.Forms.FormStartPosition.CenterScreen;
			this.Text = "IN HÓA ĐƠN ĐỎ";
			base.Load += new global::System.EventHandler(this.frm_Print_RedInvoice_Load);
			base.KeyDown += new global::System.Windows.Forms.KeyEventHandler(this.frm_Print_RedInvoice_KeyDown);
			((global::System.ComponentModel.ISupportInitialize)this.errorProvider1).EndInit();
			((global::System.ComponentModel.ISupportInitialize)this.errorProvider2).EndInit();
			((global::System.ComponentModel.ISupportInitialize)this.errorProvider3).EndInit();
			((global::System.ComponentModel.ISupportInitialize)this.uiGroupBox1).EndInit();
			this.uiGroupBox1.ResumeLayout(false);
			((global::System.ComponentModel.ISupportInitialize)this.grdList).EndInit();
			((global::System.ComponentModel.ISupportInitialize)this.grdHoaDonCapPhat).EndInit();
			base.ResumeLayout(false);
			base.PerformLayout();
		}

		// Token: 0x04001AC0 RID: 6848
		private global::System.ComponentModel.IContainer components = null;

		// Token: 0x04001AC1 RID: 6849
		private global::System.Windows.Forms.Button cmdThoat;

		// Token: 0x04001AC2 RID: 6850
		private global::System.Windows.Forms.Button cmdPrint;

		// Token: 0x04001AC3 RID: 6851
		private global::System.Windows.Forms.ErrorProvider errorProvider1;

		// Token: 0x04001AC4 RID: 6852
		private global::System.Windows.Forms.ErrorProvider errorProvider2;

		// Token: 0x04001AC5 RID: 6853
		private global::System.Windows.Forms.ErrorProvider errorProvider3;

		// Token: 0x04001AC6 RID: 6854
		private global::Janus.Windows.EditControls.UIGroupBox uiGroupBox1;

		// Token: 0x04001AC7 RID: 6855
		private global::System.Windows.Forms.Label label1;

		// Token: 0x04001AC8 RID: 6856
		private global::System.Windows.Forms.Label lblStaff_Name;

		// Token: 0x04001AC9 RID: 6857
		private global::Janus.Windows.GridEX.EditControls.EditBox txtSerie;

		// Token: 0x04001ACA RID: 6858
		private global::System.Windows.Forms.Label label3;

		// Token: 0x04001ACB RID: 6859
		private global::Janus.Windows.GridEX.EditControls.EditBox txtKiHieu;

		// Token: 0x04001ACC RID: 6860
		private global::System.Windows.Forms.Label label2;

		// Token: 0x04001ACD RID: 6861
		private global::Janus.Windows.GridEX.EditControls.EditBox txtMauHD;

		// Token: 0x04001ACE RID: 6862
		private global::System.Windows.Forms.Label label4;

		// Token: 0x04001ACF RID: 6863
		private global::Janus.Windows.EditControls.UIComboBox cboLy_Do;

		// Token: 0x04001AD0 RID: 6864
		private global::System.Windows.Forms.Label label5;

		// Token: 0x04001AD1 RID: 6865
		private global::Janus.Windows.EditControls.UIComboBox cboPrinter;

		// Token: 0x04001AD2 RID: 6866
		private global::System.Windows.Forms.Label label6;

		// Token: 0x04001AD3 RID: 6867
		private global::Janus.Windows.GridEX.GridEX grdList;

		// Token: 0x04001AD4 RID: 6868
		private global::Janus.Windows.GridEX.GridEX grdHoaDonCapPhat;

		// Token: 0x04001AD5 RID: 6869
		private global::System.Windows.Forms.Label label7;

		// Token: 0x04001AD6 RID: 6870
		private global::Janus.Windows.GridEX.EditControls.EditBox txtMaQuyen;
	}
}
