namespace VNS.HIS.UI.DANHMUC
{
	// Token: 0x02000109 RID: 265
	public partial class frm_themmoi_diachinh : global::System.Windows.Forms.Form
	{
		// Token: 0x06001BDE RID: 7134 RVA: 0x0036CA24 File Offset: 0x0036AC24
		protected override void Dispose(bool disposing)
		{
			if (disposing && this.components != null)
			{
				this.components.Dispose();
			}
			base.Dispose(disposing);
		}

		// Token: 0x06001BDF RID: 7135 RVA: 0x0036CA5C File Offset: 0x0036AC5C
		private void InitializeComponent()
		{
			this.components = new global::System.ComponentModel.Container();
			global::System.ComponentModel.ComponentResourceManager componentResourceManager = new global::System.ComponentModel.ComponentResourceManager(typeof(global::VNS.HIS.UI.DANHMUC.frm_themmoi_diachinh));
			this.grpControl = new global::Janus.Windows.EditControls.UIGroupBox();
			this.label5 = new global::System.Windows.Forms.Label();
			this.cboSurveyType = new global::System.Windows.Forms.ComboBox();
			this.cmdClear = new global::System.Windows.Forms.LinkLabel();
			this.label3 = new global::System.Windows.Forms.Label();
			this.txtIntOrder = new global::System.Windows.Forms.NumericUpDown();
			this.label4 = new global::System.Windows.Forms.Label();
			this.txtsDesc = new global::Janus.Windows.GridEX.EditControls.EditBox();
			this.cboDiachinhcaptren = new global::System.Windows.Forms.ComboBox();
			this.label2 = new global::System.Windows.Forms.Label();
			this.txtSurveyName = new global::Janus.Windows.GridEX.EditControls.EditBox();
			this.label1 = new global::System.Windows.Forms.Label();
			this.txtSurveyCode = new global::Janus.Windows.GridEX.EditControls.EditBox();
			this.cmdSave = new global::Janus.Windows.EditControls.UIButton();
			this.cmdExit = new global::Janus.Windows.EditControls.UIButton();
			this.errorProvider1 = new global::System.Windows.Forms.ErrorProvider(this.components);
			this.errorProvider2 = new global::System.Windows.Forms.ErrorProvider(this.components);
			this.errorProvider3 = new global::System.Windows.Forms.ErrorProvider(this.components);
			this.lblCaptren = new global::System.Windows.Forms.Label();
			((global::System.ComponentModel.ISupportInitialize)this.grpControl).BeginInit();
			this.grpControl.SuspendLayout();
			((global::System.ComponentModel.ISupportInitialize)this.txtIntOrder).BeginInit();
			((global::System.ComponentModel.ISupportInitialize)this.errorProvider1).BeginInit();
			((global::System.ComponentModel.ISupportInitialize)this.errorProvider2).BeginInit();
			((global::System.ComponentModel.ISupportInitialize)this.errorProvider3).BeginInit();
			base.SuspendLayout();
			this.grpControl.Controls.Add(this.lblCaptren);
			this.grpControl.Controls.Add(this.label5);
			this.grpControl.Controls.Add(this.cboSurveyType);
			this.grpControl.Controls.Add(this.cmdClear);
			this.grpControl.Controls.Add(this.label3);
			this.grpControl.Controls.Add(this.txtIntOrder);
			this.grpControl.Controls.Add(this.label4);
			this.grpControl.Controls.Add(this.txtsDesc);
			this.grpControl.Controls.Add(this.cboDiachinhcaptren);
			this.grpControl.Controls.Add(this.label2);
			this.grpControl.Controls.Add(this.txtSurveyName);
			this.grpControl.Controls.Add(this.label1);
			this.grpControl.Controls.Add(this.txtSurveyCode);
			this.grpControl.Dock = global::System.Windows.Forms.DockStyle.Top;
			this.grpControl.Font = new global::System.Drawing.Font("Microsoft Sans Serif", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.grpControl.Image = (global::System.Drawing.Image)componentResourceManager.GetObject("grpControl.Image");
			this.grpControl.Location = new global::System.Drawing.Point(0, 0);
			this.grpControl.Name = "grpControl";
			this.grpControl.Size = new global::System.Drawing.Size(496, 264);
			this.grpControl.TabIndex = 1;
			this.grpControl.Text = "&Thông tin bệnh";
			this.label5.Anchor = (global::System.Windows.Forms.AnchorStyles.Top | global::System.Windows.Forms.AnchorStyles.Left | global::System.Windows.Forms.AnchorStyles.Right);
			this.label5.AutoSize = true;
			this.label5.Location = new global::System.Drawing.Point(12, 79);
			this.label5.Name = "label5";
			this.label5.Size = new global::System.Drawing.Size(84, 15);
			this.label5.TabIndex = 27;
			this.label5.Text = "Loại địa chính";
			this.cboSurveyType.DropDownStyle = global::System.Windows.Forms.ComboBoxStyle.DropDownList;
			this.cboSurveyType.FormattingEnabled = true;
			this.cboSurveyType.Items.AddRange(new object[]
			{
				"Tỉnh,Thành phố",
				"Quận huyện",
				"Xã phường"
			});
			this.cboSurveyType.Location = new global::System.Drawing.Point(138, 72);
			this.cboSurveyType.Name = "cboSurveyType";
			this.cboSurveyType.Size = new global::System.Drawing.Size(335, 23);
			this.cboSurveyType.TabIndex = 26;
			this.cmdClear.AutoSize = true;
			this.cmdClear.Location = new global::System.Drawing.Point(388, 241);
			this.cmdClear.Name = "cmdClear";
			this.cmdClear.Size = new global::System.Drawing.Size(85, 15);
			this.cmdClear.TabIndex = 24;
			this.cmdClear.TabStop = true;
			this.cmdClear.Text = "&Thêm mới(F5)";
			this.cmdClear.LinkClicked += new global::System.Windows.Forms.LinkLabelLinkClickedEventHandler(this.cmdClear_LinkClicked);
			this.label3.AutoSize = true;
			this.label3.Location = new global::System.Drawing.Point(12, 135);
			this.label3.Name = "label3";
			this.label3.Size = new global::System.Drawing.Size(41, 15);
			this.label3.TabIndex = 23;
			this.label3.Text = "&Thứ tự";
			this.txtIntOrder.Location = new global::System.Drawing.Point(138, 134);
			this.txtIntOrder.Name = "txtIntOrder";
			this.txtIntOrder.Size = new global::System.Drawing.Size(106, 21);
			this.txtIntOrder.TabIndex = 3;
			this.label4.AutoSize = true;
			this.label4.Location = new global::System.Drawing.Point(12, 177);
			this.label4.Name = "label4";
			this.label4.Size = new global::System.Drawing.Size(38, 15);
			this.label4.TabIndex = 17;
			this.label4.Text = "&Mô tả";
			this.txtsDesc.Anchor = (global::System.Windows.Forms.AnchorStyles.Top | global::System.Windows.Forms.AnchorStyles.Left | global::System.Windows.Forms.AnchorStyles.Right);
			this.txtsDesc.Location = new global::System.Drawing.Point(138, 168);
			this.txtsDesc.Multiline = true;
			this.txtsDesc.Name = "txtsDesc";
			this.txtsDesc.ScrollBars = global::System.Windows.Forms.ScrollBars.Both;
			this.txtsDesc.Size = new global::System.Drawing.Size(335, 48);
			this.txtsDesc.TabIndex = 4;
			this.cboDiachinhcaptren.DropDownStyle = global::System.Windows.Forms.ComboBoxStyle.DropDownList;
			this.cboDiachinhcaptren.Enabled = false;
			this.cboDiachinhcaptren.FormattingEnabled = true;
			this.cboDiachinhcaptren.Location = new global::System.Drawing.Point(138, 100);
			this.cboDiachinhcaptren.Name = "cboDiachinhcaptren";
			this.cboDiachinhcaptren.Size = new global::System.Drawing.Size(335, 23);
			this.cboDiachinhcaptren.TabIndex = 2;
			this.label2.Anchor = (global::System.Windows.Forms.AnchorStyles.Top | global::System.Windows.Forms.AnchorStyles.Left | global::System.Windows.Forms.AnchorStyles.Right);
			this.label2.AutoSize = true;
			this.label2.Location = new global::System.Drawing.Point(12, 53);
			this.label2.Name = "label2";
			this.label2.Size = new global::System.Drawing.Size(81, 15);
			this.label2.TabIndex = 13;
			this.label2.Text = "&Tên địa chính";
			this.txtSurveyName.Anchor = (global::System.Windows.Forms.AnchorStyles.Top | global::System.Windows.Forms.AnchorStyles.Left | global::System.Windows.Forms.AnchorStyles.Right);
			this.txtSurveyName.BackColor = global::System.Drawing.Color.FromArgb(255, 192, 192);
			this.txtSurveyName.Location = new global::System.Drawing.Point(138, 49);
			this.txtSurveyName.Name = "txtSurveyName";
			this.txtSurveyName.Size = new global::System.Drawing.Size(335, 21);
			this.txtSurveyName.TabIndex = 1;
			this.label1.AutoSize = true;
			this.label1.Location = new global::System.Drawing.Point(12, 26);
			this.label1.Name = "label1";
			this.label1.Size = new global::System.Drawing.Size(78, 15);
			this.label1.TabIndex = 11;
			this.label1.Text = "&Mã địa chính";
			this.txtSurveyCode.Anchor = (global::System.Windows.Forms.AnchorStyles.Top | global::System.Windows.Forms.AnchorStyles.Left | global::System.Windows.Forms.AnchorStyles.Right);
			this.txtSurveyCode.BackColor = global::System.Drawing.Color.FromArgb(255, 192, 192);
			this.txtSurveyCode.CharacterCasing = global::System.Windows.Forms.CharacterCasing.Upper;
			this.txtSurveyCode.Location = new global::System.Drawing.Point(138, 23);
			this.txtSurveyCode.MaxLength = 5;
			this.txtSurveyCode.Name = "txtSurveyCode";
			this.txtSurveyCode.Size = new global::System.Drawing.Size(147, 21);
			this.txtSurveyCode.TabIndex = 0;
			this.cmdSave.Font = new global::System.Drawing.Font("Microsoft Sans Serif", 10f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.cmdSave.Image = (global::System.Drawing.Image)componentResourceManager.GetObject("cmdSave.Image");
			this.cmdSave.Location = new global::System.Drawing.Point(110, 281);
			this.cmdSave.Name = "cmdSave";
			this.cmdSave.Size = new global::System.Drawing.Size(137, 32);
			this.cmdSave.TabIndex = 0;
			this.cmdSave.Text = "&Lưu thông tin ";
			this.cmdSave.ToolTipText = "Lưu lại thông tin ";
			this.cmdSave.Click += new global::System.EventHandler(this.cmdSave_Click);
			this.cmdExit.Font = new global::System.Drawing.Font("Microsoft Sans Serif", 10f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.cmdExit.Image = (global::System.Drawing.Image)componentResourceManager.GetObject("cmdExit.Image");
			this.cmdExit.Location = new global::System.Drawing.Point(253, 281);
			this.cmdExit.Name = "cmdExit";
			this.cmdExit.Size = new global::System.Drawing.Size(108, 32);
			this.cmdExit.TabIndex = 1;
			this.cmdExit.Text = "&Thoát(Esc)";
			this.cmdExit.ToolTipText = "Thoát Form hiện tại";
			this.cmdExit.Click += new global::System.EventHandler(this.cmdExit_Click);
			this.errorProvider1.ContainerControl = this;
			this.errorProvider2.ContainerControl = this;
			this.errorProvider3.ContainerControl = this;
			this.lblCaptren.Anchor = (global::System.Windows.Forms.AnchorStyles.Top | global::System.Windows.Forms.AnchorStyles.Left | global::System.Windows.Forms.AnchorStyles.Right);
			this.lblCaptren.AutoSize = true;
			this.lblCaptren.Location = new global::System.Drawing.Point(12, 103);
			this.lblCaptren.Name = "lblCaptren";
			this.lblCaptren.Size = new global::System.Drawing.Size(53, 15);
			this.lblCaptren.TabIndex = 28;
			this.lblCaptren.Text = "Cấp trên";
			base.AutoScaleDimensions = new global::System.Drawing.SizeF(6f, 13f);
			base.AutoScaleMode = global::System.Windows.Forms.AutoScaleMode.Font;
			base.ClientSize = new global::System.Drawing.Size(496, 325);
			base.Controls.Add(this.cmdSave);
			base.Controls.Add(this.cmdExit);
			base.Controls.Add(this.grpControl);
			base.FormBorderStyle = global::System.Windows.Forms.FormBorderStyle.Fixed3D;
			base.KeyPreview = true;
			base.MaximizeBox = false;
			base.MinimizeBox = false;
			base.Name = "frm_themmoi_diachinh";
			base.StartPosition = global::System.Windows.Forms.FormStartPosition.CenterScreen;
			this.Text = "Thông tin địa chính";
			base.Load += new global::System.EventHandler(this.frm_themmoi_diachinh_Load);
			base.KeyDown += new global::System.Windows.Forms.KeyEventHandler(this.frm_themmoi_diachinh_KeyDown);
			((global::System.ComponentModel.ISupportInitialize)this.grpControl).EndInit();
			this.grpControl.ResumeLayout(false);
			this.grpControl.PerformLayout();
			((global::System.ComponentModel.ISupportInitialize)this.txtIntOrder).EndInit();
			((global::System.ComponentModel.ISupportInitialize)this.errorProvider1).EndInit();
			((global::System.ComponentModel.ISupportInitialize)this.errorProvider2).EndInit();
			((global::System.ComponentModel.ISupportInitialize)this.errorProvider3).EndInit();
			base.ResumeLayout(false);
		}

		// Token: 0x04002D96 RID: 11670
		private global::System.ComponentModel.IContainer components = null;

		// Token: 0x04002D97 RID: 11671
		private global::Janus.Windows.EditControls.UIGroupBox grpControl;

		// Token: 0x04002D98 RID: 11672
		private global::System.Windows.Forms.Label label4;

		// Token: 0x04002D99 RID: 11673
		private global::Janus.Windows.GridEX.EditControls.EditBox txtsDesc;

		// Token: 0x04002D9A RID: 11674
		private global::System.Windows.Forms.ComboBox cboDiachinhcaptren;

		// Token: 0x04002D9B RID: 11675
		private global::System.Windows.Forms.Label label2;

		// Token: 0x04002D9C RID: 11676
		private global::Janus.Windows.GridEX.EditControls.EditBox txtSurveyName;

		// Token: 0x04002D9D RID: 11677
		private global::System.Windows.Forms.Label label1;

		// Token: 0x04002D9E RID: 11678
		private global::Janus.Windows.EditControls.UIButton cmdSave;

		// Token: 0x04002D9F RID: 11679
		private global::Janus.Windows.EditControls.UIButton cmdExit;

		// Token: 0x04002DA0 RID: 11680
		private global::System.Windows.Forms.Label label3;

		// Token: 0x04002DA1 RID: 11681
		private global::System.Windows.Forms.NumericUpDown txtIntOrder;

		// Token: 0x04002DA2 RID: 11682
		private global::System.Windows.Forms.ErrorProvider errorProvider1;

		// Token: 0x04002DA3 RID: 11683
		private global::System.Windows.Forms.ErrorProvider errorProvider2;

		// Token: 0x04002DA4 RID: 11684
		private global::System.Windows.Forms.ErrorProvider errorProvider3;

		// Token: 0x04002DA5 RID: 11685
		internal global::Janus.Windows.GridEX.EditControls.EditBox txtSurveyCode;

		// Token: 0x04002DA6 RID: 11686
		private global::System.Windows.Forms.LinkLabel cmdClear;

		// Token: 0x04002DA7 RID: 11687
		private global::System.Windows.Forms.Label label5;

		// Token: 0x04002DA8 RID: 11688
		private global::System.Windows.Forms.ComboBox cboSurveyType;

		// Token: 0x04002DA9 RID: 11689
		private global::System.Windows.Forms.Label lblCaptren;
	}
}
