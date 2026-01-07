namespace VNS.HIS.UI.DANHMUC
{
	// Token: 0x02000106 RID: 262
	public partial class frm_themmoi_doituongBHYT : global::System.Windows.Forms.Form
	{
		// Token: 0x06001B91 RID: 7057 RVA: 0x00364E78 File Offset: 0x00363078
		protected override void Dispose(bool disposing)
		{
			if (disposing && this.components != null)
			{
				this.components.Dispose();
			}
			base.Dispose(disposing);
		}

		// Token: 0x06001B92 RID: 7058 RVA: 0x00364EB0 File Offset: 0x003630B0
		private void InitializeComponent()
		{
			this.components = new global::System.ComponentModel.Container();
			global::Janus.Windows.GridEX.GridEXLayout gridEXLayout = new global::Janus.Windows.GridEX.GridEXLayout();
			global::System.ComponentModel.ComponentResourceManager componentResourceManager = new global::System.ComponentModel.ComponentResourceManager(typeof(global::VNS.HIS.UI.DANHMUC.frm_themmoi_doituongBHYT));
			this.uiGroupBox1 = new global::Janus.Windows.EditControls.UIGroupBox();
			this.chkMaQuyenLoi = new global::Janus.Windows.GridEX.GridEX();
			this.label1 = new global::System.Windows.Forms.Label();
			this.nmPercent = new global::Janus.Windows.GridEX.EditControls.IntegerUpDown();
			this.label9 = new global::System.Windows.Forms.Label();
			this.cboObjectTypeID = new global::System.Windows.Forms.ComboBox();
			this.label6 = new global::System.Windows.Forms.Label();
			this.cboInsuranceGroupID = new global::System.Windows.Forms.ComboBox();
			this.label5 = new global::System.Windows.Forms.Label();
			this.txtsDesc = new global::System.Windows.Forms.TextBox();
			this.txtintOrder = new global::System.Windows.Forms.NumericUpDown();
			this.lblStt = new global::System.Windows.Forms.Label();
			this.txtInsObjectName = new global::System.Windows.Forms.TextBox();
			this.lblCountryDescription = new global::System.Windows.Forms.Label();
			this.label2 = new global::System.Windows.Forms.Label();
			this.lblInsuranceObjects = new global::System.Windows.Forms.Label();
			this.txtInsObjectCode = new global::System.Windows.Forms.TextBox();
			this.txtInsObject_ID = new global::System.Windows.Forms.TextBox();
			this.cmdSave = new global::Janus.Windows.EditControls.UIButton();
			this.cmdExit = new global::Janus.Windows.EditControls.UIButton();
			this.errorProvider1 = new global::System.Windows.Forms.ErrorProvider(this.components);
			this.errorProvider2 = new global::System.Windows.Forms.ErrorProvider(this.components);
			this.errorProvider3 = new global::System.Windows.Forms.ErrorProvider(this.components);
			this.errorProvider4 = new global::System.Windows.Forms.ErrorProvider(this.components);
			this.chkTinhgiachung = new global::System.Windows.Forms.CheckBox();
			((global::System.ComponentModel.ISupportInitialize)this.uiGroupBox1).BeginInit();
			this.uiGroupBox1.SuspendLayout();
			((global::System.ComponentModel.ISupportInitialize)this.chkMaQuyenLoi).BeginInit();
			((global::System.ComponentModel.ISupportInitialize)this.txtintOrder).BeginInit();
			((global::System.ComponentModel.ISupportInitialize)this.errorProvider1).BeginInit();
			((global::System.ComponentModel.ISupportInitialize)this.errorProvider2).BeginInit();
			((global::System.ComponentModel.ISupportInitialize)this.errorProvider3).BeginInit();
			((global::System.ComponentModel.ISupportInitialize)this.errorProvider4).BeginInit();
			base.SuspendLayout();
			this.uiGroupBox1.Controls.Add(this.chkTinhgiachung);
			this.uiGroupBox1.Controls.Add(this.chkMaQuyenLoi);
			this.uiGroupBox1.Controls.Add(this.label1);
			this.uiGroupBox1.Controls.Add(this.nmPercent);
			this.uiGroupBox1.Controls.Add(this.label9);
			this.uiGroupBox1.Controls.Add(this.cboObjectTypeID);
			this.uiGroupBox1.Controls.Add(this.label6);
			this.uiGroupBox1.Controls.Add(this.cboInsuranceGroupID);
			this.uiGroupBox1.Controls.Add(this.label5);
			this.uiGroupBox1.Controls.Add(this.txtsDesc);
			this.uiGroupBox1.Controls.Add(this.txtintOrder);
			this.uiGroupBox1.Controls.Add(this.lblStt);
			this.uiGroupBox1.Controls.Add(this.txtInsObjectName);
			this.uiGroupBox1.Controls.Add(this.lblCountryDescription);
			this.uiGroupBox1.Controls.Add(this.label2);
			this.uiGroupBox1.Controls.Add(this.lblInsuranceObjects);
			this.uiGroupBox1.Controls.Add(this.txtInsObjectCode);
			this.uiGroupBox1.Controls.Add(this.txtInsObject_ID);
			this.uiGroupBox1.Dock = global::System.Windows.Forms.DockStyle.Top;
			this.uiGroupBox1.Font = new global::System.Drawing.Font("Microsoft Sans Serif", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.uiGroupBox1.Image = (global::System.Drawing.Image)componentResourceManager.GetObject("uiGroupBox1.Image");
			this.uiGroupBox1.Location = new global::System.Drawing.Point(0, 0);
			this.uiGroupBox1.Name = "uiGroupBox1";
			this.uiGroupBox1.Size = new global::System.Drawing.Size(522, 344);
			this.uiGroupBox1.TabIndex = 0;
			this.uiGroupBox1.Text = "&Thông tin đối tượng bảo hiểm";
			this.chkMaQuyenLoi.ColumnAutoResize = true;
			gridEXLayout.LayoutString = componentResourceManager.GetString("chkMaQuyenLoi_DesignTimeLayout.LayoutString");
			this.chkMaQuyenLoi.DesignTimeLayout = gridEXLayout;
			this.chkMaQuyenLoi.GroupByBoxVisible = false;
			this.chkMaQuyenLoi.Location = new global::System.Drawing.Point(114, 258);
			this.chkMaQuyenLoi.Name = "chkMaQuyenLoi";
			this.chkMaQuyenLoi.Size = new global::System.Drawing.Size(402, 80);
			this.chkMaQuyenLoi.TabIndex = 71;
			this.chkMaQuyenLoi.Visible = false;
			this.chkMaQuyenLoi.VisualStyle = global::Janus.Windows.GridEX.VisualStyle.VS2005;
			this.label1.AutoSize = true;
			this.label1.Font = new global::System.Drawing.Font("Microsoft Sans Serif", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.label1.Location = new global::System.Drawing.Point(256, 134);
			this.label1.Name = "label1";
			this.label1.Size = new global::System.Drawing.Size(116, 15);
			this.label1.TabIndex = 70;
			this.label1.Text = "(Chi trả từ 1->100%)";
			this.nmPercent.Font = new global::System.Drawing.Font("Microsoft Sans Serif", 9.75f, global::System.Drawing.FontStyle.Bold, global::System.Drawing.GraphicsUnit.Point, 163);
			this.nmPercent.Location = new global::System.Drawing.Point(115, 130);
			this.nmPercent.MaxLength = 3;
			this.nmPercent.Minimum = 1;
			this.nmPercent.Name = "nmPercent";
			this.nmPercent.Size = new global::System.Drawing.Size(135, 22);
			this.nmPercent.TabIndex = 4;
			this.nmPercent.TextAlignment = global::Janus.Windows.GridEX.TextAlignment.Far;
			this.nmPercent.Value = 1;
			this.label9.AutoSize = true;
			this.label9.Font = new global::System.Drawing.Font("Microsoft Sans Serif", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.label9.Location = new global::System.Drawing.Point(6, 134);
			this.label9.Name = "label9";
			this.label9.Size = new global::System.Drawing.Size(77, 15);
			this.label9.TabIndex = 68;
			this.label9.Text = "P.trăm BHYT";
			this.cboObjectTypeID.DropDownStyle = global::System.Windows.Forms.ComboBoxStyle.DropDownList;
			this.cboObjectTypeID.Font = new global::System.Drawing.Font("Microsoft Sans Serif", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.cboObjectTypeID.FormattingEnabled = true;
			this.cboObjectTypeID.Location = new global::System.Drawing.Point(114, 76);
			this.cboObjectTypeID.Name = "cboObjectTypeID";
			this.cboObjectTypeID.Size = new global::System.Drawing.Size(325, 23);
			this.cboObjectTypeID.TabIndex = 2;
			this.label6.AutoSize = true;
			this.label6.Font = new global::System.Drawing.Font("Microsoft Sans Serif", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.label6.Location = new global::System.Drawing.Point(7, 77);
			this.label6.Name = "label6";
			this.label6.Size = new global::System.Drawing.Size(63, 15);
			this.label6.TabIndex = 67;
			this.label6.Text = "Đối tượng:";
			this.cboInsuranceGroupID.DropDownStyle = global::System.Windows.Forms.ComboBoxStyle.DropDownList;
			this.cboInsuranceGroupID.Font = new global::System.Drawing.Font("Microsoft Sans Serif", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.cboInsuranceGroupID.FormattingEnabled = true;
			this.cboInsuranceGroupID.Location = new global::System.Drawing.Point(114, 101);
			this.cboInsuranceGroupID.Name = "cboInsuranceGroupID";
			this.cboInsuranceGroupID.Size = new global::System.Drawing.Size(325, 23);
			this.cboInsuranceGroupID.TabIndex = 3;
			this.label5.AutoSize = true;
			this.label5.Font = new global::System.Drawing.Font("Microsoft Sans Serif", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.label5.Location = new global::System.Drawing.Point(7, 102);
			this.label5.Name = "label5";
			this.label5.Size = new global::System.Drawing.Size(101, 15);
			this.label5.TabIndex = 66;
			this.label5.Text = "Nhóm loại BHYT:";
			this.txtsDesc.Font = new global::System.Drawing.Font("Microsoft Sans Serif", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.txtsDesc.Location = new global::System.Drawing.Point(113, 208);
			this.txtsDesc.Multiline = true;
			this.txtsDesc.Name = "txtsDesc";
			this.txtsDesc.Size = new global::System.Drawing.Size(325, 35);
			this.txtsDesc.TabIndex = 6;
			this.txtsDesc.WordWrap = false;
			this.txtintOrder.Font = new global::System.Drawing.Font("Microsoft Sans Serif", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.txtintOrder.Location = new global::System.Drawing.Point(114, 182);
			this.txtintOrder.Name = "txtintOrder";
			this.txtintOrder.RightToLeft = global::System.Windows.Forms.RightToLeft.Yes;
			this.txtintOrder.Size = new global::System.Drawing.Size(135, 21);
			this.txtintOrder.TabIndex = 5;
			this.txtintOrder.UpDownAlign = global::System.Windows.Forms.LeftRightAlignment.Left;
			this.lblStt.AutoSize = true;
			this.lblStt.Font = new global::System.Drawing.Font("Microsoft Sans Serif", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.lblStt.Location = new global::System.Drawing.Point(6, 184);
			this.lblStt.Name = "lblStt";
			this.lblStt.Size = new global::System.Drawing.Size(32, 15);
			this.lblStt.TabIndex = 59;
			this.lblStt.Text = "STT:";
			this.txtInsObjectName.Font = new global::System.Drawing.Font("Microsoft Sans Serif", 9f, global::System.Drawing.FontStyle.Bold, global::System.Drawing.GraphicsUnit.Point, 0);
			this.txtInsObjectName.Location = new global::System.Drawing.Point(114, 50);
			this.txtInsObjectName.Name = "txtInsObjectName";
			this.txtInsObjectName.Size = new global::System.Drawing.Size(325, 21);
			this.txtInsObjectName.TabIndex = 1;
			this.lblCountryDescription.AutoSize = true;
			this.lblCountryDescription.Font = new global::System.Drawing.Font("Microsoft Sans Serif", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.lblCountryDescription.Location = new global::System.Drawing.Point(6, 209);
			this.lblCountryDescription.Name = "lblCountryDescription";
			this.lblCountryDescription.Size = new global::System.Drawing.Size(52, 15);
			this.lblCountryDescription.TabIndex = 54;
			this.lblCountryDescription.Text = "Ghi chú:";
			this.label2.AutoSize = true;
			this.label2.Font = new global::System.Drawing.Font("Microsoft Sans Serif", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.label2.Location = new global::System.Drawing.Point(7, 51);
			this.label2.Name = "label2";
			this.label2.Size = new global::System.Drawing.Size(107, 15);
			this.label2.TabIndex = 56;
			this.label2.Text = "Tên loại ĐT BHYT:";
			this.lblInsuranceObjects.AutoSize = true;
			this.lblInsuranceObjects.Font = new global::System.Drawing.Font("Microsoft Sans Serif", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.lblInsuranceObjects.Location = new global::System.Drawing.Point(7, 27);
			this.lblInsuranceObjects.Name = "lblInsuranceObjects";
			this.lblInsuranceObjects.Size = new global::System.Drawing.Size(104, 15);
			this.lblInsuranceObjects.TabIndex = 57;
			this.lblInsuranceObjects.Text = "Mã loại ĐT BHYT:";
			this.txtInsObjectCode.BackColor = global::System.Drawing.Color.FromArgb(255, 192, 192);
			this.txtInsObjectCode.CharacterCasing = global::System.Windows.Forms.CharacterCasing.Upper;
			this.txtInsObjectCode.Font = new global::System.Drawing.Font("Microsoft Sans Serif", 9f, global::System.Drawing.FontStyle.Bold, global::System.Drawing.GraphicsUnit.Point, 0);
			this.txtInsObjectCode.Location = new global::System.Drawing.Point(114, 25);
			this.txtInsObjectCode.MaxLength = 2;
			this.txtInsObjectCode.Name = "txtInsObjectCode";
			this.txtInsObjectCode.Size = new global::System.Drawing.Size(177, 21);
			this.txtInsObjectCode.TabIndex = 0;
			this.txtInsObject_ID.Font = new global::System.Drawing.Font("Microsoft Sans Serif", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.txtInsObject_ID.Location = new global::System.Drawing.Point(115, 25);
			this.txtInsObject_ID.MaxLength = 2;
			this.txtInsObject_ID.Name = "txtInsObject_ID";
			this.txtInsObject_ID.Size = new global::System.Drawing.Size(51, 21);
			this.txtInsObject_ID.TabIndex = 0;
			this.txtInsObject_ID.Visible = false;
			this.cmdSave.Font = new global::System.Drawing.Font("Microsoft Sans Serif", 10f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.cmdSave.Image = (global::System.Drawing.Image)componentResourceManager.GetObject("cmdSave.Image");
			this.cmdSave.ImageSize = new global::System.Drawing.Size(20, 20);
			this.cmdSave.Location = new global::System.Drawing.Point(133, 356);
			this.cmdSave.Name = "cmdSave";
			this.cmdSave.Size = new global::System.Drawing.Size(137, 32);
			this.cmdSave.TabIndex = 1;
			this.cmdSave.Text = "&Lưu thông tin ";
			this.cmdSave.ToolTipText = "Lưu lại thông tin ";
			this.cmdSave.Click += new global::System.EventHandler(this.cmdSave_Click);
			this.cmdExit.Font = new global::System.Drawing.Font("Microsoft Sans Serif", 10f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.cmdExit.Image = (global::System.Drawing.Image)componentResourceManager.GetObject("cmdExit.Image");
			this.cmdExit.Location = new global::System.Drawing.Point(276, 356);
			this.cmdExit.Name = "cmdExit";
			this.cmdExit.Size = new global::System.Drawing.Size(108, 32);
			this.cmdExit.TabIndex = 2;
			this.cmdExit.Text = "&Thoát(Esc)";
			this.cmdExit.ToolTipText = "Thoát Form hiện tại";
			this.cmdExit.Click += new global::System.EventHandler(this.cmdExit_Click);
			this.errorProvider1.ContainerControl = this;
			this.errorProvider2.ContainerControl = this;
			this.errorProvider3.ContainerControl = this;
			this.errorProvider4.ContainerControl = this;
			this.chkTinhgiachung.AutoSize = true;
			this.chkTinhgiachung.Location = new global::System.Drawing.Point(115, 158);
			this.chkTinhgiachung.Name = "chkTinhgiachung";
			this.chkTinhgiachung.Size = new global::System.Drawing.Size(298, 19);
			this.chkTinhgiachung.TabIndex = 72;
			this.chkTinhgiachung.Text = "Lấy phần trăm BHYT trên cho tất cả các quyền lợi?";
			this.chkTinhgiachung.UseVisualStyleBackColor = true;
			base.AutoScaleDimensions = new global::System.Drawing.SizeF(6f, 13f);
			base.AutoScaleMode = global::System.Windows.Forms.AutoScaleMode.Font;
			base.ClientSize = new global::System.Drawing.Size(522, 394);
			base.Controls.Add(this.cmdSave);
			base.Controls.Add(this.cmdExit);
			base.Controls.Add(this.uiGroupBox1);
			base.FormBorderStyle = global::System.Windows.Forms.FormBorderStyle.FixedSingle;
			base.KeyPreview = true;
			base.MaximizeBox = false;
			base.MinimizeBox = false;
			base.Name = "frm_themmoi_doituongBHYT";
			base.ShowIcon = false;
			base.ShowInTaskbar = false;
			base.StartPosition = global::System.Windows.Forms.FormStartPosition.CenterScreen;
			this.Text = "Thông tin đối tượng tham gia bảo hiểm";
			base.Load += new global::System.EventHandler(this.frm_themmoi_doituongBHYT_Load);
			base.KeyDown += new global::System.Windows.Forms.KeyEventHandler(this.frm_themmoi_doituongBHYT_KeyDown);
			((global::System.ComponentModel.ISupportInitialize)this.uiGroupBox1).EndInit();
			this.uiGroupBox1.ResumeLayout(false);
			this.uiGroupBox1.PerformLayout();
			((global::System.ComponentModel.ISupportInitialize)this.chkMaQuyenLoi).EndInit();
			((global::System.ComponentModel.ISupportInitialize)this.txtintOrder).EndInit();
			((global::System.ComponentModel.ISupportInitialize)this.errorProvider1).EndInit();
			((global::System.ComponentModel.ISupportInitialize)this.errorProvider2).EndInit();
			((global::System.ComponentModel.ISupportInitialize)this.errorProvider3).EndInit();
			((global::System.ComponentModel.ISupportInitialize)this.errorProvider4).EndInit();
			base.ResumeLayout(false);
		}

		// Token: 0x04002D10 RID: 11536
		private global::System.ComponentModel.IContainer components = null;

		// Token: 0x04002D11 RID: 11537
		private global::Janus.Windows.EditControls.UIGroupBox uiGroupBox1;

		// Token: 0x04002D12 RID: 11538
		private global::System.Windows.Forms.Label label9;

		// Token: 0x04002D13 RID: 11539
		private global::System.Windows.Forms.ComboBox cboObjectTypeID;

		// Token: 0x04002D14 RID: 11540
		private global::System.Windows.Forms.Label label6;

		// Token: 0x04002D15 RID: 11541
		private global::System.Windows.Forms.ComboBox cboInsuranceGroupID;

		// Token: 0x04002D16 RID: 11542
		private global::System.Windows.Forms.Label label5;

		// Token: 0x04002D17 RID: 11543
		private global::System.Windows.Forms.TextBox txtsDesc;

		// Token: 0x04002D18 RID: 11544
		private global::System.Windows.Forms.NumericUpDown txtintOrder;

		// Token: 0x04002D19 RID: 11545
		private global::System.Windows.Forms.Label lblStt;

		// Token: 0x04002D1A RID: 11546
		private global::System.Windows.Forms.TextBox txtInsObjectName;

		// Token: 0x04002D1B RID: 11547
		private global::System.Windows.Forms.Label lblCountryDescription;

		// Token: 0x04002D1C RID: 11548
		private global::System.Windows.Forms.Label label2;

		// Token: 0x04002D1D RID: 11549
		private global::System.Windows.Forms.Label lblInsuranceObjects;

		// Token: 0x04002D1E RID: 11550
		private global::Janus.Windows.EditControls.UIButton cmdSave;

		// Token: 0x04002D1F RID: 11551
		private global::Janus.Windows.EditControls.UIButton cmdExit;

		// Token: 0x04002D20 RID: 11552
		private global::System.Windows.Forms.ErrorProvider errorProvider1;

		// Token: 0x04002D21 RID: 11553
		private global::System.Windows.Forms.ErrorProvider errorProvider2;

		// Token: 0x04002D22 RID: 11554
		private global::System.Windows.Forms.ErrorProvider errorProvider3;

		// Token: 0x04002D23 RID: 11555
		private global::System.Windows.Forms.ErrorProvider errorProvider4;

		// Token: 0x04002D24 RID: 11556
		internal global::System.Windows.Forms.TextBox txtInsObject_ID;

		// Token: 0x04002D25 RID: 11557
		private global::Janus.Windows.GridEX.EditControls.IntegerUpDown nmPercent;

		// Token: 0x04002D26 RID: 11558
		private global::System.Windows.Forms.Label label1;

		// Token: 0x04002D27 RID: 11559
		internal global::System.Windows.Forms.TextBox txtInsObjectCode;

		// Token: 0x04002D28 RID: 11560
		private global::Janus.Windows.GridEX.GridEX chkMaQuyenLoi;

		// Token: 0x04002D29 RID: 11561
		private global::System.Windows.Forms.CheckBox chkTinhgiachung;
	}
}
