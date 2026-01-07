namespace VNS.HIS.UI.NOITRU
{
	// Token: 0x020000E0 RID: 224
	public partial class frm_Add_PhongNoiTru : global::System.Windows.Forms.Form
	{
		// Token: 0x060014D9 RID: 5337 RVA: 0x0029592C File Offset: 0x00293B2C
		protected override void Dispose(bool disposing)
		{
			if (disposing && this.components != null)
			{
				this.components.Dispose();
			}
			base.Dispose(disposing);
		}

		// Token: 0x060014DA RID: 5338 RVA: 0x00295964 File Offset: 0x00293B64
		private void InitializeComponent()
		{
			this.components = new global::System.ComponentModel.Container();
			global::System.ComponentModel.ComponentResourceManager componentResourceManager = new global::System.ComponentModel.ComponentResourceManager(typeof(global::VNS.HIS.UI.NOITRU.frm_Add_PhongNoiTru));
			this.grpControl = new global::Janus.Windows.EditControls.UIGroupBox();
			this.chkthemmoilientuc = new global::Janus.Windows.EditControls.UICheckBox();
			this.chkAutoupdate = new global::Janus.Windows.EditControls.UICheckBox();
			this.lblSample = new global::System.Windows.Forms.Label();
			this.lblSuffix = new global::System.Windows.Forms.Label();
			this.label7 = new global::System.Windows.Forms.Label();
			this.txtCode2 = new global::MaskedTextBox.MaskedTextBox();
			this.txtCodefrom = new global::MaskedTextBox.MaskedTextBox();
			this.chkcodefrom = new global::System.Windows.Forms.CheckBox();
			this.lblMessage = new global::System.Windows.Forms.Label();
			this.label6 = new global::System.Windows.Forms.Label();
			this.cboKhoaNoiTru = new global::Janus.Windows.EditControls.UIComboBox();
			this.label5 = new global::System.Windows.Forms.Label();
			this.txtID = new global::Janus.Windows.GridEX.EditControls.EditBox();
			this.chkTrangThai = new global::Janus.Windows.EditControls.UICheckBox();
			this.label4 = new global::System.Windows.Forms.Label();
			this.txt_Mo_Ta = new global::Janus.Windows.GridEX.EditControls.EditBox();
			this.label3 = new global::System.Windows.Forms.Label();
			this.txt_STT_HTHI = new global::Janus.Windows.GridEX.EditControls.IntegerUpDown();
			this.label2 = new global::System.Windows.Forms.Label();
			this.txtTEN = new global::Janus.Windows.GridEX.EditControls.EditBox();
			this.lblmatiento = new global::System.Windows.Forms.Label();
			this.cmdExit = new global::Janus.Windows.EditControls.UIButton();
			this.cmdSave = new global::Janus.Windows.EditControls.UIButton();
			this.toolTip1 = new global::System.Windows.Forms.ToolTip(this.components);
			this.label1 = new global::System.Windows.Forms.Label();
			this.txtMa = new global::Janus.Windows.GridEX.EditControls.EditBox();
			this.txtMaBHYT = new global::Janus.Windows.GridEX.EditControls.EditBox();
			((global::System.ComponentModel.ISupportInitialize)this.grpControl).BeginInit();
			this.grpControl.SuspendLayout();
			base.SuspendLayout();
			this.grpControl.Controls.Add(this.txtMaBHYT);
			this.grpControl.Controls.Add(this.label1);
			this.grpControl.Controls.Add(this.chkthemmoilientuc);
			this.grpControl.Controls.Add(this.chkAutoupdate);
			this.grpControl.Controls.Add(this.lblSample);
			this.grpControl.Controls.Add(this.lblSuffix);
			this.grpControl.Controls.Add(this.label7);
			this.grpControl.Controls.Add(this.txtCode2);
			this.grpControl.Controls.Add(this.txtCodefrom);
			this.grpControl.Controls.Add(this.chkcodefrom);
			this.grpControl.Controls.Add(this.lblMessage);
			this.grpControl.Controls.Add(this.label6);
			this.grpControl.Controls.Add(this.cboKhoaNoiTru);
			this.grpControl.Controls.Add(this.label5);
			this.grpControl.Controls.Add(this.txtID);
			this.grpControl.Controls.Add(this.chkTrangThai);
			this.grpControl.Controls.Add(this.label4);
			this.grpControl.Controls.Add(this.txt_Mo_Ta);
			this.grpControl.Controls.Add(this.label3);
			this.grpControl.Controls.Add(this.txt_STT_HTHI);
			this.grpControl.Controls.Add(this.label2);
			this.grpControl.Controls.Add(this.txtTEN);
			this.grpControl.Controls.Add(this.lblmatiento);
			this.grpControl.Controls.Add(this.txtMa);
			this.grpControl.Dock = global::System.Windows.Forms.DockStyle.Top;
			this.grpControl.Font = new global::System.Drawing.Font("Microsoft Sans Serif", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.grpControl.Location = new global::System.Drawing.Point(0, 0);
			this.grpControl.Name = "grpControl";
			this.grpControl.Size = new global::System.Drawing.Size(580, 315);
			this.grpControl.TabIndex = 0;
			this.grpControl.Text = "Thông tin buồng nội trú";
			this.chkthemmoilientuc.Checked = true;
			this.chkthemmoilientuc.CheckState = global::System.Windows.Forms.CheckState.Checked;
			this.chkthemmoilientuc.Location = new global::System.Drawing.Point(106, 250);
			this.chkthemmoilientuc.Name = "chkthemmoilientuc";
			this.chkthemmoilientuc.Size = new global::System.Drawing.Size(206, 23);
			this.chkthemmoilientuc.TabIndex = 10;
			this.chkthemmoilientuc.TabStop = false;
			this.chkthemmoilientuc.Text = "Thêm mới liên tục?";
			this.chkAutoupdate.Checked = true;
			this.chkAutoupdate.CheckState = global::System.Windows.Forms.CheckState.Checked;
			this.chkAutoupdate.Location = new global::System.Drawing.Point(315, 222);
			this.chkAutoupdate.Name = "chkAutoupdate";
			this.chkAutoupdate.Size = new global::System.Drawing.Size(190, 23);
			this.chkAutoupdate.TabIndex = 9;
			this.chkAutoupdate.TabStop = false;
			this.chkAutoupdate.Text = "Cập nhật nếu trùng mã buồng?";
			this.toolTip1.SetToolTip(this.chkAutoupdate, "Check vào đây nếu muốn khi tạo buồng theo lô gặp buồng nào trùng mã sẽ tự động Update các thông tin còn lại. Bỏ check nếu muốn khi trùng mã không làm gì cà");
			this.lblSample.AutoSize = true;
			this.lblSample.Location = new global::System.Drawing.Point(247, 31);
			this.lblSample.Name = "lblSample";
			this.lblSample.Size = new global::System.Drawing.Size(97, 15);
			this.lblSample.TabIndex = 26;
			this.lblSample.Text = "(hậu tố theo mã)";
			this.lblSuffix.AutoSize = true;
			this.lblSuffix.Location = new global::System.Drawing.Point(505, 116);
			this.lblSuffix.Name = "lblSuffix";
			this.lblSuffix.Size = new global::System.Drawing.Size(46, 15);
			this.lblSuffix.TabIndex = 25;
			this.lblSuffix.Text = "(+  mã)";
			this.label7.Location = new global::System.Drawing.Point(247, 86);
			this.label7.Name = "label7";
			this.label7.Size = new global::System.Drawing.Size(65, 18);
			this.label7.TabIndex = 24;
			this.label7.Text = "đến mã";
			this.label7.TextAlign = global::System.Drawing.ContentAlignment.MiddleRight;
			this.txtCode2.BorderStyle = global::System.Windows.Forms.BorderStyle.FixedSingle;
			this.txtCode2.Enabled = false;
			this.txtCode2.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.txtCode2.Location = new global::System.Drawing.Point(318, 86);
			this.txtCode2.Masked = global::MaskedTextBox.Mask.Digit;
			this.txtCode2.Name = "txtCode2";
			this.txtCode2.Size = new global::System.Drawing.Size(187, 21);
			this.txtCode2.TabIndex = 3;
			this.txtCode2.TextAlign = global::System.Windows.Forms.HorizontalAlignment.Center;
			this.txtCodefrom.BorderStyle = global::System.Windows.Forms.BorderStyle.FixedSingle;
			this.txtCodefrom.Enabled = false;
			this.txtCodefrom.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.txtCodefrom.Location = new global::System.Drawing.Point(106, 86);
			this.txtCodefrom.Masked = global::MaskedTextBox.Mask.Digit;
			this.txtCodefrom.Name = "txtCodefrom";
			this.txtCodefrom.Size = new global::System.Drawing.Size(135, 21);
			this.txtCodefrom.TabIndex = 2;
			this.txtCodefrom.TextAlign = global::System.Windows.Forms.HorizontalAlignment.Center;
			this.chkcodefrom.AutoSize = true;
			this.chkcodefrom.Location = new global::System.Drawing.Point(43, 87);
			this.chkcodefrom.Name = "chkcodefrom";
			this.chkcodefrom.Size = new global::System.Drawing.Size(57, 19);
			this.chkcodefrom.TabIndex = 1;
			this.chkcodefrom.TabStop = false;
			this.chkcodefrom.Text = "Mã từ";
			this.chkcodefrom.UseVisualStyleBackColor = true;
			this.chkcodefrom.CheckedChanged += new global::System.EventHandler(this.chkcodefrom_CheckedChanged);
			this.lblMessage.BackColor = global::System.Drawing.SystemColors.Control;
			this.lblMessage.Font = new global::System.Drawing.Font("Microsoft Sans Serif", 10f, global::System.Drawing.FontStyle.Bold | global::System.Drawing.FontStyle.Italic, global::System.Drawing.GraphicsUnit.Point, 0);
			this.lblMessage.ForeColor = global::System.Drawing.Color.Red;
			this.lblMessage.Location = new global::System.Drawing.Point(-3, 276);
			this.lblMessage.Name = "lblMessage";
			this.lblMessage.Size = new global::System.Drawing.Size(571, 23);
			this.lblMessage.TabIndex = 20;
			this.lblMessage.Text = "lblMessage";
			this.lblMessage.TextAlign = global::System.Drawing.ContentAlignment.TopCenter;
			this.lblMessage.Visible = false;
			this.label6.Location = new global::System.Drawing.Point(6, 144);
			this.label6.Name = "label6";
			this.label6.Size = new global::System.Drawing.Size(94, 18);
			this.label6.TabIndex = 11;
			this.label6.Text = "Khoa nội trú";
			this.label6.TextAlign = global::System.Drawing.ContentAlignment.MiddleRight;
			this.cboKhoaNoiTru.Location = new global::System.Drawing.Point(106, 140);
			this.cboKhoaNoiTru.Name = "cboKhoaNoiTru";
			this.cboKhoaNoiTru.Size = new global::System.Drawing.Size(399, 21);
			this.cboKhoaNoiTru.TabIndex = 5;
			this.cboKhoaNoiTru.Text = "Khoa nội trú";
			this.cboKhoaNoiTru.SelectedIndexChanged += new global::System.EventHandler(this.cboKhoaNoiTru_SelectedIndexChanged);
			this.label5.Location = new global::System.Drawing.Point(6, 31);
			this.label5.Name = "label5";
			this.label5.Size = new global::System.Drawing.Size(94, 18);
			this.label5.TabIndex = 9;
			this.label5.Text = "ID";
			this.label5.TextAlign = global::System.Drawing.ContentAlignment.MiddleRight;
			this.txtID.Enabled = false;
			this.txtID.Location = new global::System.Drawing.Point(106, 28);
			this.txtID.Name = "txtID";
			this.txtID.ReadOnly = true;
			this.txtID.Size = new global::System.Drawing.Size(135, 21);
			this.txtID.TabIndex = 8;
			this.txtID.Text = "Tự sinh";
			this.txtID.TextAlignment = global::Janus.Windows.GridEX.TextAlignment.Center;
			this.chkTrangThai.Checked = true;
			this.chkTrangThai.CheckState = global::System.Windows.Forms.CheckState.Checked;
			this.chkTrangThai.Location = new global::System.Drawing.Point(106, 222);
			this.chkTrangThai.Name = "chkTrangThai";
			this.chkTrangThai.Size = new global::System.Drawing.Size(203, 23);
			this.chkTrangThai.TabIndex = 8;
			this.chkTrangThai.TabStop = false;
			this.chkTrangThai.Text = "Hiệu lực?";
			this.label4.Location = new global::System.Drawing.Point(6, 198);
			this.label4.Name = "label4";
			this.label4.Size = new global::System.Drawing.Size(94, 18);
			this.label4.TabIndex = 7;
			this.label4.Text = "Mô tả thêm";
			this.label4.TextAlign = global::System.Drawing.ContentAlignment.MiddleRight;
			this.txt_Mo_Ta.Location = new global::System.Drawing.Point(106, 195);
			this.txt_Mo_Ta.Name = "txt_Mo_Ta";
			this.txt_Mo_Ta.Size = new global::System.Drawing.Size(399, 21);
			this.txt_Mo_Ta.TabIndex = 7;
			this.label3.Location = new global::System.Drawing.Point(8, 167);
			this.label3.Name = "label3";
			this.label3.Size = new global::System.Drawing.Size(94, 18);
			this.label3.TabIndex = 5;
			this.label3.Text = "STT hiển thị";
			this.label3.TextAlign = global::System.Drawing.ContentAlignment.MiddleRight;
			this.txt_STT_HTHI.Location = new global::System.Drawing.Point(106, 167);
			this.txt_STT_HTHI.Name = "txt_STT_HTHI";
			this.txt_STT_HTHI.Size = new global::System.Drawing.Size(135, 21);
			this.txt_STT_HTHI.TabIndex = 6;
			this.label2.Location = new global::System.Drawing.Point(6, 116);
			this.label2.Name = "label2";
			this.label2.Size = new global::System.Drawing.Size(94, 18);
			this.label2.TabIndex = 3;
			this.label2.Text = "Tên buồng";
			this.label2.TextAlign = global::System.Drawing.ContentAlignment.MiddleRight;
			this.txtTEN.Location = new global::System.Drawing.Point(106, 113);
			this.txtTEN.Name = "txtTEN";
			this.txtTEN.Size = new global::System.Drawing.Size(399, 21);
			this.txtTEN.TabIndex = 4;
			this.txtTEN.TextChanged += new global::System.EventHandler(this.txtTEN_TextChanged);
			this.lblmatiento.Location = new global::System.Drawing.Point(6, 58);
			this.lblmatiento.Name = "lblmatiento";
			this.lblmatiento.Size = new global::System.Drawing.Size(94, 18);
			this.lblmatiento.TabIndex = 1;
			this.lblmatiento.Text = "Mã ";
			this.lblmatiento.TextAlign = global::System.Drawing.ContentAlignment.MiddleRight;
			this.cmdExit.Font = new global::System.Drawing.Font("Microsoft Sans Serif", 10f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.cmdExit.Image = (global::System.Drawing.Image)componentResourceManager.GetObject("cmdExit.Image");
			this.cmdExit.ImageSize = new global::System.Drawing.Size(24, 24);
			this.cmdExit.Location = new global::System.Drawing.Point(285, 321);
			this.cmdExit.Name = "cmdExit";
			this.cmdExit.Size = new global::System.Drawing.Size(106, 32);
			this.cmdExit.TabIndex = 16;
			this.cmdExit.Text = "Thoát(Esc)";
			this.cmdSave.Font = new global::System.Drawing.Font("Microsoft Sans Serif", 10f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.cmdSave.Image = (global::System.Drawing.Image)componentResourceManager.GetObject("cmdSave.Image");
			this.cmdSave.ImageSize = new global::System.Drawing.Size(24, 24);
			this.cmdSave.Location = new global::System.Drawing.Point(166, 321);
			this.cmdSave.Name = "cmdSave";
			this.cmdSave.Size = new global::System.Drawing.Size(106, 32);
			this.cmdSave.TabIndex = 15;
			this.cmdSave.Text = "Ghi(Ctrl+S)";
			this.toolTip1.IsBalloon = true;
			this.toolTip1.ToolTipTitle = "Trợ giúp";
			this.label1.Location = new global::System.Drawing.Point(247, 58);
			this.label1.Name = "label1";
			this.label1.Size = new global::System.Drawing.Size(65, 18);
			this.label1.TabIndex = 27;
			this.label1.Text = "Mã BHYT";
			this.label1.TextAlign = global::System.Drawing.ContentAlignment.MiddleRight;
			this.txtMa.BorderStyle = global::Janus.Windows.GridEX.BorderStyle.RaisedLight3D;
			this.txtMa.CharacterCasing = global::System.Windows.Forms.CharacterCasing.Upper;
			this.txtMa.Location = new global::System.Drawing.Point(106, 57);
			this.txtMa.Name = "txtMa";
			this.txtMa.Size = new global::System.Drawing.Size(135, 21);
			this.txtMa.TabIndex = 0;
			this.txtMa.TextChanged += new global::System.EventHandler(this.txtMa_TextChanged);
			this.txtMaBHYT.BorderStyle = global::Janus.Windows.GridEX.BorderStyle.RaisedLight3D;
			this.txtMaBHYT.CharacterCasing = global::System.Windows.Forms.CharacterCasing.Upper;
			this.txtMaBHYT.Location = new global::System.Drawing.Point(318, 57);
			this.txtMaBHYT.Name = "txtMaBHYT";
			this.txtMaBHYT.Size = new global::System.Drawing.Size(187, 21);
			this.txtMaBHYT.TabIndex = 28;
			base.AutoScaleMode = global::System.Windows.Forms.AutoScaleMode.None;
			base.ClientSize = new global::System.Drawing.Size(580, 358);
			base.Controls.Add(this.grpControl);
			base.Controls.Add(this.cmdExit);
			base.Controls.Add(this.cmdSave);
			base.FormBorderStyle = global::System.Windows.Forms.FormBorderStyle.FixedSingle;
			base.KeyPreview = true;
			base.MaximizeBox = false;
			base.MinimizeBox = false;
			base.Name = "frm_Add_PhongNoiTru";
			base.ShowIcon = false;
			base.ShowInTaskbar = false;
			base.StartPosition = global::System.Windows.Forms.FormStartPosition.CenterScreen;
			this.Text = "Thông tin phòng nội trú";
			base.Load += new global::System.EventHandler(this.frm_Add_DCHUNG_Load);
			((global::System.ComponentModel.ISupportInitialize)this.grpControl).EndInit();
			this.grpControl.ResumeLayout(false);
			this.grpControl.PerformLayout();
			base.ResumeLayout(false);
		}

		// Token: 0x04002375 RID: 9077
		private global::System.ComponentModel.IContainer components = null;

		// Token: 0x04002376 RID: 9078
		private global::Janus.Windows.EditControls.UIButton cmdExit;

		// Token: 0x04002377 RID: 9079
		private global::Janus.Windows.EditControls.UIButton cmdSave;

		// Token: 0x04002378 RID: 9080
		private global::Janus.Windows.EditControls.UIGroupBox grpControl;

		// Token: 0x04002379 RID: 9081
		private global::System.Windows.Forms.Label label4;

		// Token: 0x0400237A RID: 9082
		private global::Janus.Windows.GridEX.EditControls.EditBox txt_Mo_Ta;

		// Token: 0x0400237B RID: 9083
		private global::System.Windows.Forms.Label label3;

		// Token: 0x0400237C RID: 9084
		private global::Janus.Windows.GridEX.EditControls.IntegerUpDown txt_STT_HTHI;

		// Token: 0x0400237D RID: 9085
		private global::System.Windows.Forms.Label label2;

		// Token: 0x0400237E RID: 9086
		private global::Janus.Windows.GridEX.EditControls.EditBox txtTEN;

		// Token: 0x0400237F RID: 9087
		private global::System.Windows.Forms.Label lblmatiento;

		// Token: 0x04002380 RID: 9088
		private global::Janus.Windows.EditControls.UICheckBox chkTrangThai;

		// Token: 0x04002381 RID: 9089
		private global::System.Windows.Forms.Label label5;

		// Token: 0x04002382 RID: 9090
		internal global::Janus.Windows.GridEX.EditControls.EditBox txtID;

		// Token: 0x04002383 RID: 9091
		private global::System.Windows.Forms.Label label6;

		// Token: 0x04002384 RID: 9092
		private global::Janus.Windows.EditControls.UIComboBox cboKhoaNoiTru;

		// Token: 0x04002385 RID: 9093
		private global::System.Windows.Forms.Label lblMessage;

		// Token: 0x04002386 RID: 9094
		private global::System.Windows.Forms.CheckBox chkcodefrom;

		// Token: 0x04002387 RID: 9095
		private global::System.Windows.Forms.Label lblSuffix;

		// Token: 0x04002388 RID: 9096
		private global::System.Windows.Forms.Label label7;

		// Token: 0x04002389 RID: 9097
		private global::MaskedTextBox.MaskedTextBox txtCode2;

		// Token: 0x0400238A RID: 9098
		private global::MaskedTextBox.MaskedTextBox txtCodefrom;

		// Token: 0x0400238B RID: 9099
		private global::System.Windows.Forms.Label lblSample;

		// Token: 0x0400238C RID: 9100
		private global::Janus.Windows.EditControls.UICheckBox chkAutoupdate;

		// Token: 0x0400238D RID: 9101
		private global::System.Windows.Forms.ToolTip toolTip1;

		// Token: 0x0400238E RID: 9102
		private global::Janus.Windows.EditControls.UICheckBox chkthemmoilientuc;

		// Token: 0x0400238F RID: 9103
		internal global::Janus.Windows.GridEX.EditControls.EditBox txtMaBHYT;

		// Token: 0x04002390 RID: 9104
		private global::System.Windows.Forms.Label label1;

		// Token: 0x04002391 RID: 9105
		internal global::Janus.Windows.GridEX.EditControls.EditBox txtMa;
	}
}
