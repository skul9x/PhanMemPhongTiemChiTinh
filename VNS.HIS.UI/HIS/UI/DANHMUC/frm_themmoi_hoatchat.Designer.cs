namespace VNS.HIS.UI.DANHMUC
{
	// Token: 0x0200006D RID: 109
	public partial class frm_themmoi_hoatchat : global::System.Windows.Forms.Form
	{
		// Token: 0x06000756 RID: 1878 RVA: 0x00100D50 File Offset: 0x000FEF50
		protected override void Dispose(bool disposing)
		{
			if (disposing && this.components != null)
			{
				this.components.Dispose();
			}
			base.Dispose(disposing);
		}

		// Token: 0x06000757 RID: 1879 RVA: 0x00100D88 File Offset: 0x000FEF88
		private void InitializeComponent()
		{
			this.components = new global::System.ComponentModel.Container();
			global::System.ComponentModel.ComponentResourceManager componentResourceManager = new global::System.ComponentModel.ComponentResourceManager(typeof(global::VNS.HIS.UI.DANHMUC.frm_themmoi_hoatchat));
			this.grpControl = new global::Janus.Windows.EditControls.UIGroupBox();
			this.label5 = new global::System.Windows.Forms.Label();
			this.cmdClear = new global::System.Windows.Forms.LinkLabel();
			this.label3 = new global::System.Windows.Forms.Label();
			this.txtIntOrder = new global::System.Windows.Forms.NumericUpDown();
			this.label4 = new global::System.Windows.Forms.Label();
			this.txtsDesc = new global::Janus.Windows.GridEX.EditControls.EditBox();
			this.label2 = new global::System.Windows.Forms.Label();
			this.txtSurveyName = new global::Janus.Windows.GridEX.EditControls.EditBox();
			this.label1 = new global::System.Windows.Forms.Label();
			this.txtSurveyCode = new global::Janus.Windows.GridEX.EditControls.EditBox();
			this.cmdSave = new global::Janus.Windows.EditControls.UIButton();
			this.cmdExit = new global::Janus.Windows.EditControls.UIButton();
			this.errorProvider1 = new global::System.Windows.Forms.ErrorProvider(this.components);
			this.errorProvider2 = new global::System.Windows.Forms.ErrorProvider(this.components);
			this.errorProvider3 = new global::System.Windows.Forms.ErrorProvider(this.components);
			this.txtsoluong = new global::System.Windows.Forms.NumericUpDown();
			this.chktrangthai = new global::Janus.Windows.EditControls.UICheckBox();
			this.txtidhoatchat = new global::Janus.Windows.GridEX.EditControls.EditBox();
			((global::System.ComponentModel.ISupportInitialize)this.grpControl).BeginInit();
			this.grpControl.SuspendLayout();
			((global::System.ComponentModel.ISupportInitialize)this.txtIntOrder).BeginInit();
			((global::System.ComponentModel.ISupportInitialize)this.errorProvider1).BeginInit();
			((global::System.ComponentModel.ISupportInitialize)this.errorProvider2).BeginInit();
			((global::System.ComponentModel.ISupportInitialize)this.errorProvider3).BeginInit();
			((global::System.ComponentModel.ISupportInitialize)this.txtsoluong).BeginInit();
			base.SuspendLayout();
			this.grpControl.Controls.Add(this.txtidhoatchat);
			this.grpControl.Controls.Add(this.chktrangthai);
			this.grpControl.Controls.Add(this.txtsoluong);
			this.grpControl.Controls.Add(this.label5);
			this.grpControl.Controls.Add(this.cmdClear);
			this.grpControl.Controls.Add(this.label3);
			this.grpControl.Controls.Add(this.txtIntOrder);
			this.grpControl.Controls.Add(this.label4);
			this.grpControl.Controls.Add(this.txtsDesc);
			this.grpControl.Controls.Add(this.label2);
			this.grpControl.Controls.Add(this.txtSurveyName);
			this.grpControl.Controls.Add(this.label1);
			this.grpControl.Controls.Add(this.txtSurveyCode);
			this.grpControl.Dock = global::System.Windows.Forms.DockStyle.Top;
			this.grpControl.Font = new global::System.Drawing.Font("Microsoft Sans Serif", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.grpControl.Image = (global::System.Drawing.Image)componentResourceManager.GetObject("grpControl.Image");
			this.grpControl.Location = new global::System.Drawing.Point(0, 0);
			this.grpControl.Name = "grpControl";
			this.grpControl.Size = new global::System.Drawing.Size(496, 199);
			this.grpControl.TabIndex = 1;
			this.grpControl.Text = "Thông tin hoạt chất";
			this.label5.Anchor = (global::System.Windows.Forms.AnchorStyles.Top | global::System.Windows.Forms.AnchorStyles.Left | global::System.Windows.Forms.AnchorStyles.Right);
			this.label5.AutoSize = true;
			this.label5.Location = new global::System.Drawing.Point(12, 79);
			this.label5.Name = "label5";
			this.label5.Size = new global::System.Drawing.Size(109, 15);
			this.label5.TabIndex = 27;
			this.label5.Text = "Số lượng hoạt chất";
			this.cmdClear.AutoSize = true;
			this.cmdClear.Location = new global::System.Drawing.Point(366, 107);
			this.cmdClear.Name = "cmdClear";
			this.cmdClear.Size = new global::System.Drawing.Size(85, 15);
			this.cmdClear.TabIndex = 24;
			this.cmdClear.TabStop = true;
			this.cmdClear.Text = "&Thêm mới(F5)";
			this.cmdClear.LinkClicked += new global::System.Windows.Forms.LinkLabelLinkClickedEventHandler(this.cmdClear_LinkClicked);
			this.label3.AutoSize = true;
			this.label3.Location = new global::System.Drawing.Point(12, 107);
			this.label3.Name = "label3";
			this.label3.Size = new global::System.Drawing.Size(41, 15);
			this.label3.TabIndex = 23;
			this.label3.Text = "&Thứ tự";
			this.txtIntOrder.Location = new global::System.Drawing.Point(138, 103);
			global::System.Windows.Forms.NumericUpDown numericUpDown = this.txtIntOrder;
			int[] array = new int[4];
			array[0] = 10000;
			numericUpDown.Maximum = new decimal(array);
			this.txtIntOrder.Name = "txtIntOrder";
			this.txtIntOrder.Size = new global::System.Drawing.Size(106, 21);
			this.txtIntOrder.TabIndex = 3;
			this.label4.AutoSize = true;
			this.label4.Location = new global::System.Drawing.Point(12, 139);
			this.label4.Name = "label4";
			this.label4.Size = new global::System.Drawing.Size(38, 15);
			this.label4.TabIndex = 17;
			this.label4.Text = "&Mô tả";
			this.txtsDesc.Anchor = (global::System.Windows.Forms.AnchorStyles.Top | global::System.Windows.Forms.AnchorStyles.Left | global::System.Windows.Forms.AnchorStyles.Right);
			this.txtsDesc.Location = new global::System.Drawing.Point(138, 130);
			this.txtsDesc.Multiline = true;
			this.txtsDesc.Name = "txtsDesc";
			this.txtsDesc.ScrollBars = global::System.Windows.Forms.ScrollBars.Both;
			this.txtsDesc.Size = new global::System.Drawing.Size(335, 48);
			this.txtsDesc.TabIndex = 4;
			this.label2.Anchor = (global::System.Windows.Forms.AnchorStyles.Top | global::System.Windows.Forms.AnchorStyles.Left | global::System.Windows.Forms.AnchorStyles.Right);
			this.label2.AutoSize = true;
			this.label2.Location = new global::System.Drawing.Point(12, 53);
			this.label2.Name = "label2";
			this.label2.Size = new global::System.Drawing.Size(81, 15);
			this.label2.TabIndex = 13;
			this.label2.Text = "Tên hoạt chất";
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
			this.label1.Text = "Mã hoạt chất";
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
			this.cmdSave.Location = new global::System.Drawing.Point(130, 218);
			this.cmdSave.Name = "cmdSave";
			this.cmdSave.Size = new global::System.Drawing.Size(137, 32);
			this.cmdSave.TabIndex = 0;
			this.cmdSave.Text = "&Lưu thông tin ";
			this.cmdSave.ToolTipText = "Lưu lại thông tin ";
			this.cmdSave.VisualStyle = global::Janus.Windows.UI.VisualStyle.VS2005;
			this.cmdSave.Click += new global::System.EventHandler(this.cmdSave_Click);
			this.cmdExit.Font = new global::System.Drawing.Font("Microsoft Sans Serif", 10f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.cmdExit.Image = (global::System.Drawing.Image)componentResourceManager.GetObject("cmdExit.Image");
			this.cmdExit.Location = new global::System.Drawing.Point(273, 218);
			this.cmdExit.Name = "cmdExit";
			this.cmdExit.Size = new global::System.Drawing.Size(108, 32);
			this.cmdExit.TabIndex = 1;
			this.cmdExit.Text = "&Thoát(Esc)";
			this.cmdExit.ToolTipText = "Thoát Form hiện tại";
			this.cmdExit.VisualStyle = global::Janus.Windows.UI.VisualStyle.VS2005;
			this.cmdExit.Click += new global::System.EventHandler(this.cmdExit_Click);
			this.errorProvider1.ContainerControl = this;
			this.errorProvider2.ContainerControl = this;
			this.errorProvider3.ContainerControl = this;
			this.txtsoluong.Location = new global::System.Drawing.Point(138, 76);
			global::System.Windows.Forms.NumericUpDown numericUpDown2 = this.txtsoluong;
			array = new int[4];
			array[0] = 10000;
			numericUpDown2.Maximum = new decimal(array);
			this.txtsoluong.Name = "txtsoluong";
			this.txtsoluong.Size = new global::System.Drawing.Size(106, 21);
			this.txtsoluong.TabIndex = 29;
			this.chktrangthai.Checked = true;
			this.chktrangthai.CheckState = global::System.Windows.Forms.CheckState.Checked;
			this.chktrangthai.Location = new global::System.Drawing.Point(369, 74);
			this.chktrangthai.Name = "chktrangthai";
			this.chktrangthai.Size = new global::System.Drawing.Size(104, 23);
			this.chktrangthai.TabIndex = 30;
			this.chktrangthai.Text = "Trạng thái";
			this.txtidhoatchat.Anchor = (global::System.Windows.Forms.AnchorStyles.Top | global::System.Windows.Forms.AnchorStyles.Left | global::System.Windows.Forms.AnchorStyles.Right);
			this.txtidhoatchat.BackColor = global::System.Drawing.Color.FromArgb(255, 192, 192);
			this.txtidhoatchat.CharacterCasing = global::System.Windows.Forms.CharacterCasing.Upper;
			this.txtidhoatchat.Location = new global::System.Drawing.Point(369, 23);
			this.txtidhoatchat.MaxLength = 5;
			this.txtidhoatchat.Name = "txtidhoatchat";
			this.txtidhoatchat.Size = new global::System.Drawing.Size(104, 21);
			this.txtidhoatchat.TabIndex = 31;
			this.txtidhoatchat.Visible = false;
			this.txtidhoatchat.VisualStyle = global::Janus.Windows.GridEX.VisualStyle.Office2003;
			base.AutoScaleDimensions = new global::System.Drawing.SizeF(6f, 13f);
			base.AutoScaleMode = global::System.Windows.Forms.AutoScaleMode.Font;
			base.ClientSize = new global::System.Drawing.Size(496, 262);
			base.Controls.Add(this.cmdSave);
			base.Controls.Add(this.cmdExit);
			base.Controls.Add(this.grpControl);
			base.FormBorderStyle = global::System.Windows.Forms.FormBorderStyle.Fixed3D;
			base.KeyPreview = true;
			base.MaximizeBox = false;
			base.MinimizeBox = false;
			base.Name = "frm_themmoi_hoatchat";
			base.StartPosition = global::System.Windows.Forms.FormStartPosition.CenterScreen;
			this.Text = "Thông tin hoạt chất";
			base.Load += new global::System.EventHandler(this.frm_themmoi_hoatchat_Load);
			base.KeyDown += new global::System.Windows.Forms.KeyEventHandler(this.frm_themmoi_hoatchat_KeyDown);
			((global::System.ComponentModel.ISupportInitialize)this.grpControl).EndInit();
			this.grpControl.ResumeLayout(false);
			this.grpControl.PerformLayout();
			((global::System.ComponentModel.ISupportInitialize)this.txtIntOrder).EndInit();
			((global::System.ComponentModel.ISupportInitialize)this.errorProvider1).EndInit();
			((global::System.ComponentModel.ISupportInitialize)this.errorProvider2).EndInit();
			((global::System.ComponentModel.ISupportInitialize)this.errorProvider3).EndInit();
			((global::System.ComponentModel.ISupportInitialize)this.txtsoluong).EndInit();
			base.ResumeLayout(false);
		}

		// Token: 0x04000E05 RID: 3589
		private global::System.ComponentModel.IContainer components = null;

		// Token: 0x04000E06 RID: 3590
		private global::Janus.Windows.EditControls.UIGroupBox grpControl;

		// Token: 0x04000E07 RID: 3591
		private global::System.Windows.Forms.Label label4;

		// Token: 0x04000E08 RID: 3592
		private global::Janus.Windows.GridEX.EditControls.EditBox txtsDesc;

		// Token: 0x04000E09 RID: 3593
		private global::System.Windows.Forms.Label label2;

		// Token: 0x04000E0A RID: 3594
		private global::Janus.Windows.GridEX.EditControls.EditBox txtSurveyName;

		// Token: 0x04000E0B RID: 3595
		private global::System.Windows.Forms.Label label1;

		// Token: 0x04000E0C RID: 3596
		private global::Janus.Windows.EditControls.UIButton cmdSave;

		// Token: 0x04000E0D RID: 3597
		private global::Janus.Windows.EditControls.UIButton cmdExit;

		// Token: 0x04000E0E RID: 3598
		private global::System.Windows.Forms.Label label3;

		// Token: 0x04000E0F RID: 3599
		private global::System.Windows.Forms.NumericUpDown txtIntOrder;

		// Token: 0x04000E10 RID: 3600
		private global::System.Windows.Forms.ErrorProvider errorProvider1;

		// Token: 0x04000E11 RID: 3601
		private global::System.Windows.Forms.ErrorProvider errorProvider2;

		// Token: 0x04000E12 RID: 3602
		private global::System.Windows.Forms.ErrorProvider errorProvider3;

		// Token: 0x04000E13 RID: 3603
		internal global::Janus.Windows.GridEX.EditControls.EditBox txtSurveyCode;

		// Token: 0x04000E14 RID: 3604
		private global::System.Windows.Forms.LinkLabel cmdClear;

		// Token: 0x04000E15 RID: 3605
		private global::System.Windows.Forms.Label label5;

		// Token: 0x04000E16 RID: 3606
		private global::Janus.Windows.EditControls.UICheckBox chktrangthai;

		// Token: 0x04000E17 RID: 3607
		private global::System.Windows.Forms.NumericUpDown txtsoluong;

		// Token: 0x04000E18 RID: 3608
		internal global::Janus.Windows.GridEX.EditControls.EditBox txtidhoatchat;
	}
}
