namespace VNS.HIS.UI.DANHMUC
{
	// Token: 0x02000111 RID: 273
	public partial class frm_themmoi_benh : global::System.Windows.Forms.Form
	{
		// Token: 0x06001C83 RID: 7299 RVA: 0x0037D0EC File Offset: 0x0037B2EC
		protected override void Dispose(bool disposing)
		{
			if (disposing && this.components != null)
			{
				this.components.Dispose();
			}
			base.Dispose(disposing);
		}

		// Token: 0x06001C84 RID: 7300 RVA: 0x0037D124 File Offset: 0x0037B324
		private void InitializeComponent()
		{
			this.components = new global::System.ComponentModel.Container();
			global::System.ComponentModel.ComponentResourceManager componentResourceManager = new global::System.ComponentModel.ComponentResourceManager(typeof(global::VNS.HIS.UI.DANHMUC.frm_themmoi_benh));
			this.uiGroupBox1 = new global::Janus.Windows.EditControls.UIGroupBox();
			this.txtDiease_ID = new global::Janus.Windows.GridEX.EditControls.EditBox();
			this.label4 = new global::System.Windows.Forms.Label();
			this.txtsDesc = new global::Janus.Windows.GridEX.EditControls.EditBox();
			this.label3 = new global::System.Windows.Forms.Label();
			this.cboDieaseType = new global::System.Windows.Forms.ComboBox();
			this.label2 = new global::System.Windows.Forms.Label();
			this.txtDieaseName = new global::Janus.Windows.GridEX.EditControls.EditBox();
			this.label1 = new global::System.Windows.Forms.Label();
			this.txtDieaseCode = new global::Janus.Windows.GridEX.EditControls.EditBox();
			this.cmdExit = new global::Janus.Windows.EditControls.UIButton();
			this.cmdSave = new global::Janus.Windows.EditControls.UIButton();
			this.errorProvider1 = new global::System.Windows.Forms.ErrorProvider(this.components);
			this.errorProvider2 = new global::System.Windows.Forms.ErrorProvider(this.components);
			this.errorProvider3 = new global::System.Windows.Forms.ErrorProvider(this.components);
			((global::System.ComponentModel.ISupportInitialize)this.uiGroupBox1).BeginInit();
			this.uiGroupBox1.SuspendLayout();
			((global::System.ComponentModel.ISupportInitialize)this.errorProvider1).BeginInit();
			((global::System.ComponentModel.ISupportInitialize)this.errorProvider2).BeginInit();
			((global::System.ComponentModel.ISupportInitialize)this.errorProvider3).BeginInit();
			base.SuspendLayout();
			this.uiGroupBox1.Controls.Add(this.txtDiease_ID);
			this.uiGroupBox1.Controls.Add(this.label4);
			this.uiGroupBox1.Controls.Add(this.txtsDesc);
			this.uiGroupBox1.Controls.Add(this.label3);
			this.uiGroupBox1.Controls.Add(this.cboDieaseType);
			this.uiGroupBox1.Controls.Add(this.label2);
			this.uiGroupBox1.Controls.Add(this.txtDieaseName);
			this.uiGroupBox1.Controls.Add(this.label1);
			this.uiGroupBox1.Controls.Add(this.txtDieaseCode);
			this.uiGroupBox1.Dock = global::System.Windows.Forms.DockStyle.Top;
			this.uiGroupBox1.Font = new global::System.Drawing.Font("Microsoft Sans Serif", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.uiGroupBox1.Image = (global::System.Drawing.Image)componentResourceManager.GetObject("uiGroupBox1.Image");
			this.uiGroupBox1.Location = new global::System.Drawing.Point(0, 0);
			this.uiGroupBox1.Name = "uiGroupBox1";
			this.uiGroupBox1.Size = new global::System.Drawing.Size(458, 190);
			this.uiGroupBox1.TabIndex = 0;
			this.uiGroupBox1.Text = "&Thông tin bệnh";
			this.txtDiease_ID.Anchor = (global::System.Windows.Forms.AnchorStyles.Top | global::System.Windows.Forms.AnchorStyles.Left | global::System.Windows.Forms.AnchorStyles.Right);
			this.txtDiease_ID.Location = new global::System.Drawing.Point(89, 30);
			this.txtDiease_ID.Name = "txtDiease_ID";
			this.txtDiease_ID.Size = new global::System.Drawing.Size(65, 21);
			this.txtDiease_ID.TabIndex = 0;
			this.txtDiease_ID.TabStop = false;
			this.txtDiease_ID.Visible = false;
			this.txtDiease_ID.TextChanged += new global::System.EventHandler(this.txtDiease_ID_TextChanged);
			this.label4.AutoSize = true;
			this.label4.Location = new global::System.Drawing.Point(14, 125);
			this.label4.Name = "label4";
			this.label4.Size = new global::System.Drawing.Size(38, 15);
			this.label4.TabIndex = 17;
			this.label4.Text = "&Mô tả";
			this.txtsDesc.Anchor = (global::System.Windows.Forms.AnchorStyles.Left | global::System.Windows.Forms.AnchorStyles.Right);
			this.txtsDesc.Location = new global::System.Drawing.Point(90, 115);
			this.txtsDesc.Multiline = true;
			this.txtsDesc.Name = "txtsDesc";
			this.txtsDesc.ScrollBars = global::System.Windows.Forms.ScrollBars.Both;
			this.txtsDesc.Size = new global::System.Drawing.Size(335, 48);
			this.txtsDesc.TabIndex = 3;
			this.label3.Anchor = (global::System.Windows.Forms.AnchorStyles.Top | global::System.Windows.Forms.AnchorStyles.Left | global::System.Windows.Forms.AnchorStyles.Right);
			this.label3.AutoSize = true;
			this.label3.Location = new global::System.Drawing.Point(14, 85);
			this.label3.Name = "label3";
			this.label3.Size = new global::System.Drawing.Size(63, 15);
			this.label3.TabIndex = 15;
			this.label3.Text = "&Kiểu bệnh";
			this.cboDieaseType.Anchor = (global::System.Windows.Forms.AnchorStyles.Left | global::System.Windows.Forms.AnchorStyles.Right);
			this.cboDieaseType.DropDownStyle = global::System.Windows.Forms.ComboBoxStyle.DropDownList;
			this.cboDieaseType.FormattingEnabled = true;
			this.cboDieaseType.Location = new global::System.Drawing.Point(90, 85);
			this.cboDieaseType.Name = "cboDieaseType";
			this.cboDieaseType.Size = new global::System.Drawing.Size(335, 23);
			this.cboDieaseType.TabIndex = 2;
			this.cboDieaseType.SelectedIndexChanged += new global::System.EventHandler(this.cboDieaseType_SelectedIndexChanged);
			this.label2.Anchor = (global::System.Windows.Forms.AnchorStyles.Top | global::System.Windows.Forms.AnchorStyles.Left | global::System.Windows.Forms.AnchorStyles.Right);
			this.label2.AutoSize = true;
			this.label2.Location = new global::System.Drawing.Point(14, 61);
			this.label2.Name = "label2";
			this.label2.Size = new global::System.Drawing.Size(59, 15);
			this.label2.TabIndex = 13;
			this.label2.Text = "&Tên bệnh";
			this.txtDieaseName.Anchor = (global::System.Windows.Forms.AnchorStyles.Left | global::System.Windows.Forms.AnchorStyles.Right);
			this.txtDieaseName.BackColor = global::System.Drawing.Color.White;
			this.txtDieaseName.Location = new global::System.Drawing.Point(90, 56);
			this.txtDieaseName.Name = "txtDieaseName";
			this.txtDieaseName.Size = new global::System.Drawing.Size(335, 21);
			this.txtDieaseName.TabIndex = 1;
			this.txtDieaseName.VisualStyle = global::Janus.Windows.GridEX.VisualStyle.Office2003;
			this.txtDieaseName.TextChanged += new global::System.EventHandler(this.txtDieaseName_TextChanged);
			this.label1.AutoSize = true;
			this.label1.Location = new global::System.Drawing.Point(14, 34);
			this.label1.Name = "label1";
			this.label1.Size = new global::System.Drawing.Size(56, 15);
			this.label1.TabIndex = 11;
			this.label1.Text = "&Mã bệnh";
			this.txtDieaseCode.Anchor = (global::System.Windows.Forms.AnchorStyles.Left | global::System.Windows.Forms.AnchorStyles.Right);
			this.txtDieaseCode.CharacterCasing = global::System.Windows.Forms.CharacterCasing.Upper;
			this.txtDieaseCode.Location = new global::System.Drawing.Point(90, 30);
			this.txtDieaseCode.MaxLength = 10;
			this.txtDieaseCode.Name = "txtDieaseCode";
			this.txtDieaseCode.Size = new global::System.Drawing.Size(335, 21);
			this.txtDieaseCode.TabIndex = 0;
			this.txtDieaseCode.VisualStyle = global::Janus.Windows.GridEX.VisualStyle.Office2003;
			this.txtDieaseCode.TextChanged += new global::System.EventHandler(this.txtDieaseCode_TextChanged);
			this.cmdExit.Anchor = global::System.Windows.Forms.AnchorStyles.Bottom;
			this.cmdExit.Font = new global::System.Drawing.Font("Microsoft Sans Serif", 10f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.cmdExit.Image = (global::System.Drawing.Image)componentResourceManager.GetObject("cmdExit.Image");
			this.cmdExit.Location = new global::System.Drawing.Point(260, 198);
			this.cmdExit.Name = "cmdExit";
			this.cmdExit.Size = new global::System.Drawing.Size(108, 32);
			this.cmdExit.TabIndex = 2;
			this.cmdExit.Text = "&Thoát(Esc)";
			this.cmdExit.ToolTipText = "Thoát Form hiện tại";
			this.cmdExit.Click += new global::System.EventHandler(this.cmdExit_Click);
			this.cmdSave.Anchor = global::System.Windows.Forms.AnchorStyles.Bottom;
			this.cmdSave.Font = new global::System.Drawing.Font("Microsoft Sans Serif", 10f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.cmdSave.Image = (global::System.Drawing.Image)componentResourceManager.GetObject("cmdSave.Image");
			this.cmdSave.ImageSize = new global::System.Drawing.Size(24, 24);
			this.cmdSave.Location = new global::System.Drawing.Point(101, 198);
			this.cmdSave.Name = "cmdSave";
			this.cmdSave.Size = new global::System.Drawing.Size(136, 32);
			this.cmdSave.TabIndex = 1;
			this.cmdSave.Text = "&Lưu lại (Ctrl+S)";
			this.cmdSave.ToolTipText = "Lưu lại thông tin ";
			this.cmdSave.Click += new global::System.EventHandler(this.cmdSave_Click);
			this.errorProvider1.ContainerControl = this;
			this.errorProvider2.ContainerControl = this;
			this.errorProvider3.ContainerControl = this;
			base.AutoScaleDimensions = new global::System.Drawing.SizeF(6f, 13f);
			base.AutoScaleMode = global::System.Windows.Forms.AutoScaleMode.Font;
			base.ClientSize = new global::System.Drawing.Size(458, 242);
			base.Controls.Add(this.cmdSave);
			base.Controls.Add(this.cmdExit);
			base.Controls.Add(this.uiGroupBox1);
			base.FormBorderStyle = global::System.Windows.Forms.FormBorderStyle.Fixed3D;
			base.KeyPreview = true;
			base.MaximizeBox = false;
			base.MinimizeBox = false;
			base.Name = "frm_themmoi_benh";
			base.StartPosition = global::System.Windows.Forms.FormStartPosition.CenterScreen;
			this.Text = "Thông tin bệnh";
			base.Load += new global::System.EventHandler(this.frm_themmoi_benh_Load);
			base.KeyDown += new global::System.Windows.Forms.KeyEventHandler(this.frm_themmoi_benh_KeyDown);
			((global::System.ComponentModel.ISupportInitialize)this.uiGroupBox1).EndInit();
			this.uiGroupBox1.ResumeLayout(false);
			this.uiGroupBox1.PerformLayout();
			((global::System.ComponentModel.ISupportInitialize)this.errorProvider1).EndInit();
			((global::System.ComponentModel.ISupportInitialize)this.errorProvider2).EndInit();
			((global::System.ComponentModel.ISupportInitialize)this.errorProvider3).EndInit();
			base.ResumeLayout(false);
		}

		// Token: 0x04002E9A RID: 11930
		private global::System.ComponentModel.IContainer components = null;

		// Token: 0x04002E9B RID: 11931
		private global::Janus.Windows.EditControls.UIGroupBox uiGroupBox1;

		// Token: 0x04002E9C RID: 11932
		private global::Janus.Windows.EditControls.UIButton cmdExit;

		// Token: 0x04002E9D RID: 11933
		private global::Janus.Windows.EditControls.UIButton cmdSave;

		// Token: 0x04002E9E RID: 11934
		private global::System.Windows.Forms.Label label3;

		// Token: 0x04002E9F RID: 11935
		private global::System.Windows.Forms.ComboBox cboDieaseType;

		// Token: 0x04002EA0 RID: 11936
		private global::System.Windows.Forms.Label label2;

		// Token: 0x04002EA1 RID: 11937
		private global::Janus.Windows.GridEX.EditControls.EditBox txtDieaseName;

		// Token: 0x04002EA2 RID: 11938
		private global::System.Windows.Forms.Label label1;

		// Token: 0x04002EA3 RID: 11939
		private global::Janus.Windows.GridEX.EditControls.EditBox txtDieaseCode;

		// Token: 0x04002EA4 RID: 11940
		private global::System.Windows.Forms.Label label4;

		// Token: 0x04002EA5 RID: 11941
		private global::Janus.Windows.GridEX.EditControls.EditBox txtsDesc;

		// Token: 0x04002EA6 RID: 11942
		private global::System.Windows.Forms.ErrorProvider errorProvider1;

		// Token: 0x04002EA7 RID: 11943
		private global::System.Windows.Forms.ErrorProvider errorProvider2;

		// Token: 0x04002EA8 RID: 11944
		private global::System.Windows.Forms.ErrorProvider errorProvider3;

		// Token: 0x04002EA9 RID: 11945
		internal global::Janus.Windows.GridEX.EditControls.EditBox txtDiease_ID;
	}
}
