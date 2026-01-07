namespace VNS.HIS.UI.DANHMUC
{
	// Token: 0x0200007C RID: 124
	public partial class frm_themmoi_baocao : global::System.Windows.Forms.Form
	{
		// Token: 0x0600085B RID: 2139 RVA: 0x00119C98 File Offset: 0x00117E98
		protected override void Dispose(bool disposing)
		{
			if (disposing && this.components != null)
			{
				this.components.Dispose();
			}
			base.Dispose(disposing);
		}

		// Token: 0x0600085C RID: 2140 RVA: 0x00119CD0 File Offset: 0x00117ED0
		private void InitializeComponent()
		{
			global::System.ComponentModel.ComponentResourceManager componentResourceManager = new global::System.ComponentModel.ComponentResourceManager(typeof(global::VNS.HIS.UI.DANHMUC.frm_themmoi_baocao));
			this.cmdExit = new global::Janus.Windows.EditControls.UIButton();
			this.cmdSave = new global::Janus.Windows.EditControls.UIButton();
			this.grpControl = new global::Janus.Windows.EditControls.UIGroupBox();
			this.chkThemlientuc = new global::System.Windows.Forms.CheckBox();
			this.cboNhom = new global::System.Windows.Forms.ComboBox();
			this.label6 = new global::System.Windows.Forms.Label();
			this.txtTieude = new global::Janus.Windows.GridEX.EditControls.EditBox();
			this.label5 = new global::System.Windows.Forms.Label();
			this.label4 = new global::System.Windows.Forms.Label();
			this.txtMoTa = new global::Janus.Windows.GridEX.EditControls.EditBox();
			this.label3 = new global::System.Windows.Forms.Label();
			this.txtTenFileRieng = new global::Janus.Windows.GridEX.EditControls.EditBox();
			this.label2 = new global::System.Windows.Forms.Label();
			this.txtTenFileMacDinh = new global::Janus.Windows.GridEX.EditControls.EditBox();
			this.label1 = new global::System.Windows.Forms.Label();
			this.txtMa = new global::Janus.Windows.GridEX.EditControls.EditBox();
			((global::System.ComponentModel.ISupportInitialize)this.grpControl).BeginInit();
			this.grpControl.SuspendLayout();
			base.SuspendLayout();
			this.cmdExit.Anchor = (global::System.Windows.Forms.AnchorStyles.Bottom | global::System.Windows.Forms.AnchorStyles.Right);
			this.cmdExit.DialogResult = global::System.Windows.Forms.DialogResult.Cancel;
			this.cmdExit.Font = new global::System.Drawing.Font("Microsoft Sans Serif", 10f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.cmdExit.Image = (global::System.Drawing.Image)componentResourceManager.GetObject("cmdExit.Image");
			this.cmdExit.ImageSize = new global::System.Drawing.Size(20, 20);
			this.cmdExit.Location = new global::System.Drawing.Point(335, 271);
			this.cmdExit.Name = "cmdExit";
			this.cmdExit.Size = new global::System.Drawing.Size(106, 32);
			this.cmdExit.TabIndex = 7;
			this.cmdExit.Text = "Thoát(Esc)";
			this.cmdExit.Click += new global::System.EventHandler(this.cmdExit_Click);
			this.cmdSave.Anchor = (global::System.Windows.Forms.AnchorStyles.Bottom | global::System.Windows.Forms.AnchorStyles.Right);
			this.cmdSave.Font = new global::System.Drawing.Font("Microsoft Sans Serif", 10f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.cmdSave.Image = (global::System.Drawing.Image)componentResourceManager.GetObject("cmdSave.Image");
			this.cmdSave.ImageSize = new global::System.Drawing.Size(20, 20);
			this.cmdSave.Location = new global::System.Drawing.Point(223, 271);
			this.cmdSave.Name = "cmdSave";
			this.cmdSave.Size = new global::System.Drawing.Size(106, 32);
			this.cmdSave.TabIndex = 6;
			this.cmdSave.Text = "Ghi";
			this.cmdSave.Click += new global::System.EventHandler(this.cmdSave_Click);
			this.grpControl.Controls.Add(this.chkThemlientuc);
			this.grpControl.Controls.Add(this.cboNhom);
			this.grpControl.Controls.Add(this.label6);
			this.grpControl.Controls.Add(this.txtTieude);
			this.grpControl.Controls.Add(this.label5);
			this.grpControl.Controls.Add(this.label4);
			this.grpControl.Controls.Add(this.txtMoTa);
			this.grpControl.Controls.Add(this.label3);
			this.grpControl.Controls.Add(this.txtTenFileRieng);
			this.grpControl.Controls.Add(this.label2);
			this.grpControl.Controls.Add(this.txtTenFileMacDinh);
			this.grpControl.Controls.Add(this.label1);
			this.grpControl.Controls.Add(this.txtMa);
			this.grpControl.Dock = global::System.Windows.Forms.DockStyle.Top;
			this.grpControl.Font = new global::System.Drawing.Font("Microsoft Sans Serif", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.grpControl.Location = new global::System.Drawing.Point(0, 0);
			this.grpControl.Name = "grpControl";
			this.grpControl.Size = new global::System.Drawing.Size(511, 265);
			this.grpControl.TabIndex = 0;
			this.chkThemlientuc.AutoSize = true;
			this.chkThemlientuc.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.chkThemlientuc.Location = new global::System.Drawing.Point(121, 240);
			this.chkThemlientuc.Name = "chkThemlientuc";
			this.chkThemlientuc.Size = new global::System.Drawing.Size(132, 19);
			this.chkThemlientuc.TabIndex = 12;
			this.chkThemlientuc.Text = "Thêm mới liên tục?";
			this.chkThemlientuc.UseVisualStyleBackColor = true;
			this.cboNhom.FormattingEnabled = true;
			this.cboNhom.Location = new global::System.Drawing.Point(121, 90);
			this.cboNhom.Name = "cboNhom";
			this.cboNhom.Size = new global::System.Drawing.Size(364, 23);
			this.cboNhom.TabIndex = 2;
			this.label6.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.label6.Location = new global::System.Drawing.Point(8, 63);
			this.label6.Name = "label6";
			this.label6.Size = new global::System.Drawing.Size(107, 20);
			this.label6.TabIndex = 11;
			this.label6.Text = "Tiêu đề:";
			this.label6.TextAlign = global::System.Drawing.ContentAlignment.MiddleRight;
			this.txtTieude.Location = new global::System.Drawing.Point(121, 63);
			this.txtTieude.MaxLength = 255;
			this.txtTieude.Name = "txtTieude";
			this.txtTieude.Size = new global::System.Drawing.Size(364, 21);
			this.txtTieude.TabIndex = 1;
			this.label5.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.label5.Location = new global::System.Drawing.Point(8, 90);
			this.label5.Name = "label5";
			this.label5.Size = new global::System.Drawing.Size(107, 20);
			this.label5.TabIndex = 9;
			this.label5.Text = "Mã nhóm :";
			this.label5.TextAlign = global::System.Drawing.ContentAlignment.MiddleRight;
			this.label4.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.label4.Location = new global::System.Drawing.Point(8, 171);
			this.label4.Name = "label4";
			this.label4.Size = new global::System.Drawing.Size(107, 20);
			this.label4.TabIndex = 7;
			this.label4.Text = "Mô tả thêm:";
			this.label4.TextAlign = global::System.Drawing.ContentAlignment.MiddleRight;
			this.txtMoTa.Location = new global::System.Drawing.Point(121, 171);
			this.txtMoTa.MaxLength = 255;
			this.txtMoTa.Multiline = true;
			this.txtMoTa.Name = "txtMoTa";
			this.txtMoTa.Size = new global::System.Drawing.Size(364, 55);
			this.txtMoTa.TabIndex = 5;
			this.label3.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.label3.Location = new global::System.Drawing.Point(8, 144);
			this.label3.Name = "label3";
			this.label3.Size = new global::System.Drawing.Size(107, 20);
			this.label3.TabIndex = 5;
			this.label3.Text = "Tên file riêng";
			this.label3.TextAlign = global::System.Drawing.ContentAlignment.MiddleRight;
			this.txtTenFileRieng.Location = new global::System.Drawing.Point(121, 144);
			this.txtTenFileRieng.MaxLength = 100;
			this.txtTenFileRieng.Name = "txtTenFileRieng";
			this.txtTenFileRieng.Size = new global::System.Drawing.Size(364, 21);
			this.txtTenFileRieng.TabIndex = 4;
			this.label2.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.label2.Location = new global::System.Drawing.Point(8, 117);
			this.label2.Name = "label2";
			this.label2.Size = new global::System.Drawing.Size(107, 20);
			this.label2.TabIndex = 3;
			this.label2.Text = "Tên file mặc định :";
			this.label2.TextAlign = global::System.Drawing.ContentAlignment.MiddleRight;
			this.txtTenFileMacDinh.Location = new global::System.Drawing.Point(121, 117);
			this.txtTenFileMacDinh.MaxLength = 100;
			this.txtTenFileMacDinh.Name = "txtTenFileMacDinh";
			this.txtTenFileMacDinh.Size = new global::System.Drawing.Size(364, 21);
			this.txtTenFileMacDinh.TabIndex = 3;
			this.label1.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.label1.Location = new global::System.Drawing.Point(8, 35);
			this.label1.Name = "label1";
			this.label1.Size = new global::System.Drawing.Size(107, 20);
			this.label1.TabIndex = 1;
			this.label1.Text = "Mã báo cáo :";
			this.label1.TextAlign = global::System.Drawing.ContentAlignment.MiddleRight;
			this.txtMa.Location = new global::System.Drawing.Point(121, 35);
			this.txtMa.MaxLength = 100;
			this.txtMa.Name = "txtMa";
			this.txtMa.Size = new global::System.Drawing.Size(187, 21);
			this.txtMa.TabIndex = 0;
			base.AutoScaleDimensions = new global::System.Drawing.SizeF(6f, 13f);
			base.AutoScaleMode = global::System.Windows.Forms.AutoScaleMode.Font;
			base.CancelButton = this.cmdExit;
			base.ClientSize = new global::System.Drawing.Size(511, 315);
			base.Controls.Add(this.cmdExit);
			base.Controls.Add(this.cmdSave);
			base.Controls.Add(this.grpControl);
			base.FormBorderStyle = global::System.Windows.Forms.FormBorderStyle.FixedSingle;
			base.KeyPreview = true;
			base.MaximizeBox = false;
			base.MinimizeBox = false;
			base.Name = "frm_themmoi_baocao";
			base.ShowIcon = false;
			base.StartPosition = global::System.Windows.Forms.FormStartPosition.CenterScreen;
			this.Text = "Thông tin báo cáo";
			base.Load += new global::System.EventHandler(this.frm_themmoi_baocao_Load);
			base.KeyDown += new global::System.Windows.Forms.KeyEventHandler(this.frm_themmoi_baocao_KeyDown);
			((global::System.ComponentModel.ISupportInitialize)this.grpControl).EndInit();
			this.grpControl.ResumeLayout(false);
			this.grpControl.PerformLayout();
			base.ResumeLayout(false);
		}

		// Token: 0x04000FB2 RID: 4018
		private global::System.ComponentModel.IContainer components = null;

		// Token: 0x04000FB3 RID: 4019
		private global::Janus.Windows.EditControls.UIButton cmdExit;

		// Token: 0x04000FB4 RID: 4020
		private global::Janus.Windows.EditControls.UIButton cmdSave;

		// Token: 0x04000FB5 RID: 4021
		private global::Janus.Windows.EditControls.UIGroupBox grpControl;

		// Token: 0x04000FB6 RID: 4022
		private global::System.Windows.Forms.Label label2;

		// Token: 0x04000FB7 RID: 4023
		private global::Janus.Windows.GridEX.EditControls.EditBox txtTenFileMacDinh;

		// Token: 0x04000FB8 RID: 4024
		private global::System.Windows.Forms.Label label1;

		// Token: 0x04000FB9 RID: 4025
		internal global::Janus.Windows.GridEX.EditControls.EditBox txtMa;

		// Token: 0x04000FBA RID: 4026
		private global::System.Windows.Forms.Label label5;

		// Token: 0x04000FBB RID: 4027
		private global::System.Windows.Forms.Label label4;

		// Token: 0x04000FBC RID: 4028
		private global::Janus.Windows.GridEX.EditControls.EditBox txtMoTa;

		// Token: 0x04000FBD RID: 4029
		private global::System.Windows.Forms.Label label3;

		// Token: 0x04000FBE RID: 4030
		private global::Janus.Windows.GridEX.EditControls.EditBox txtTenFileRieng;

		// Token: 0x04000FBF RID: 4031
		private global::System.Windows.Forms.ComboBox cboNhom;

		// Token: 0x04000FC0 RID: 4032
		private global::System.Windows.Forms.Label label6;

		// Token: 0x04000FC1 RID: 4033
		internal global::Janus.Windows.GridEX.EditControls.EditBox txtTieude;

		// Token: 0x04000FC2 RID: 4034
		private global::System.Windows.Forms.CheckBox chkThemlientuc;
	}
}
