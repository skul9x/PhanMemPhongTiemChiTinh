namespace VNS.HIS.UI.DANHMUC
{
	// Token: 0x0200010F RID: 271
	public partial class frm_themmoi_noiKCBBD : global::System.Windows.Forms.Form
	{
		// Token: 0x06001C5D RID: 7261 RVA: 0x0037A020 File Offset: 0x00378220
		protected override void Dispose(bool disposing)
		{
			if (disposing && this.components != null)
			{
				this.components.Dispose();
			}
			base.Dispose(disposing);
		}

		// Token: 0x06001C5E RID: 7262 RVA: 0x0037A058 File Offset: 0x00378258
		private void InitializeComponent()
		{
			this.components = new global::System.ComponentModel.Container();
			global::System.ComponentModel.ComponentResourceManager componentResourceManager = new global::System.ComponentModel.ComponentResourceManager(typeof(global::VNS.HIS.UI.DANHMUC.frm_themmoi_noiKCBBD));
			this.grpControl = new global::Janus.Windows.EditControls.UIGroupBox();
			this.cmdClear = new global::System.Windows.Forms.LinkLabel();
			this.txtSurveyCode = new global::Janus.Windows.GridEX.EditControls.EditBox();
			this.label5 = new global::System.Windows.Forms.Label();
			this.txtIntOrder = new global::Janus.Windows.GridEX.EditControls.IntegerUpDown();
			this.label4 = new global::System.Windows.Forms.Label();
			this.txtsDesc = new global::Janus.Windows.GridEX.EditControls.EditBox();
			this.label3 = new global::System.Windows.Forms.Label();
			this.cboSurveys = new global::System.Windows.Forms.ComboBox();
			this.label2 = new global::System.Windows.Forms.Label();
			this.txtDieaseName = new global::Janus.Windows.GridEX.EditControls.EditBox();
			this.label1 = new global::System.Windows.Forms.Label();
			this.txtClinicCode = new global::Janus.Windows.GridEX.EditControls.EditBox();
			this.txtClinic_ID = new global::Janus.Windows.GridEX.EditControls.EditBox();
			this.cmdSave = new global::Janus.Windows.EditControls.UIButton();
			this.cmdExit = new global::Janus.Windows.EditControls.UIButton();
			this.errorProvider3 = new global::System.Windows.Forms.ErrorProvider(this.components);
			this.errorProvider2 = new global::System.Windows.Forms.ErrorProvider(this.components);
			this.errorProvider1 = new global::System.Windows.Forms.ErrorProvider(this.components);
			((global::System.ComponentModel.ISupportInitialize)this.grpControl).BeginInit();
			this.grpControl.SuspendLayout();
			((global::System.ComponentModel.ISupportInitialize)this.errorProvider3).BeginInit();
			((global::System.ComponentModel.ISupportInitialize)this.errorProvider2).BeginInit();
			((global::System.ComponentModel.ISupportInitialize)this.errorProvider1).BeginInit();
			base.SuspendLayout();
			this.grpControl.Controls.Add(this.txtSurveyCode);
			this.grpControl.Controls.Add(this.label5);
			this.grpControl.Controls.Add(this.txtIntOrder);
			this.grpControl.Controls.Add(this.label4);
			this.grpControl.Controls.Add(this.txtsDesc);
			this.grpControl.Controls.Add(this.label3);
			this.grpControl.Controls.Add(this.cboSurveys);
			this.grpControl.Controls.Add(this.label2);
			this.grpControl.Controls.Add(this.txtDieaseName);
			this.grpControl.Controls.Add(this.label1);
			this.grpControl.Controls.Add(this.txtClinicCode);
			this.grpControl.Controls.Add(this.txtClinic_ID);
			this.grpControl.Dock = global::System.Windows.Forms.DockStyle.Top;
			this.grpControl.Font = new global::System.Drawing.Font("Microsoft Sans Serif", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.grpControl.Image = (global::System.Drawing.Image)componentResourceManager.GetObject("grpControl.Image");
			this.grpControl.Location = new global::System.Drawing.Point(0, 0);
			this.grpControl.Name = "grpControl";
			this.grpControl.Size = new global::System.Drawing.Size(473, 204);
			this.grpControl.TabIndex = 0;
			this.grpControl.Text = "&Thông tin nơi khám chữa bệnh ban đầu";
			this.cmdClear.AutoSize = true;
			this.cmdClear.Location = new global::System.Drawing.Point(388, 249);
			this.cmdClear.Name = "cmdClear";
			this.cmdClear.Size = new global::System.Drawing.Size(71, 13);
			this.cmdClear.TabIndex = 23;
			this.cmdClear.TabStop = true;
			this.cmdClear.Text = "&Thêm mới(F5)";
			this.cmdClear.LinkClicked += new global::System.Windows.Forms.LinkLabelLinkClickedEventHandler(this.cmdClear_LinkClicked);
			this.txtSurveyCode.Anchor = (global::System.Windows.Forms.AnchorStyles.Top | global::System.Windows.Forms.AnchorStyles.Left | global::System.Windows.Forms.AnchorStyles.Right);
			this.txtSurveyCode.BackColor = global::System.Drawing.Color.White;
			this.txtSurveyCode.HoverMode = global::Janus.Windows.GridEX.HoverMode.Highlight;
			this.txtSurveyCode.Location = new global::System.Drawing.Point(109, 85);
			this.txtSurveyCode.Name = "txtSurveyCode";
			this.txtSurveyCode.Size = new global::System.Drawing.Size(73, 21);
			this.txtSurveyCode.TabIndex = 2;
			this.txtSurveyCode.VisualStyle = global::Janus.Windows.GridEX.VisualStyle.Office2003;
			this.txtSurveyCode.TextChanged += new global::System.EventHandler(this.txtSurveyCode_TextChanged);
			this.label5.Anchor = (global::System.Windows.Forms.AnchorStyles.Top | global::System.Windows.Forms.AnchorStyles.Left | global::System.Windows.Forms.AnchorStyles.Right);
			this.label5.AutoSize = true;
			this.label5.Location = new global::System.Drawing.Point(14, 115);
			this.label5.Name = "label5";
			this.label5.Size = new global::System.Drawing.Size(41, 15);
			this.label5.TabIndex = 22;
			this.label5.Text = "&Thứ tự";
			this.txtIntOrder.Location = new global::System.Drawing.Point(109, 115);
			this.txtIntOrder.Maximum = 100000;
			this.txtIntOrder.Name = "txtIntOrder";
			this.txtIntOrder.Size = new global::System.Drawing.Size(104, 21);
			this.txtIntOrder.TabIndex = 4;
			this.label4.AutoSize = true;
			this.label4.Location = new global::System.Drawing.Point(14, 154);
			this.label4.Name = "label4";
			this.label4.Size = new global::System.Drawing.Size(38, 15);
			this.label4.TabIndex = 17;
			this.label4.Text = "&Mô tả";
			this.txtsDesc.Anchor = (global::System.Windows.Forms.AnchorStyles.Top | global::System.Windows.Forms.AnchorStyles.Left | global::System.Windows.Forms.AnchorStyles.Right);
			this.txtsDesc.Location = new global::System.Drawing.Point(109, 144);
			this.txtsDesc.Multiline = true;
			this.txtsDesc.Name = "txtsDesc";
			this.txtsDesc.ScrollBars = global::System.Windows.Forms.ScrollBars.Both;
			this.txtsDesc.Size = new global::System.Drawing.Size(327, 48);
			this.txtsDesc.TabIndex = 5;
			this.label3.Anchor = (global::System.Windows.Forms.AnchorStyles.Top | global::System.Windows.Forms.AnchorStyles.Left | global::System.Windows.Forms.AnchorStyles.Right);
			this.label3.AutoSize = true;
			this.label3.Location = new global::System.Drawing.Point(14, 85);
			this.label3.Name = "label3";
			this.label3.Size = new global::System.Drawing.Size(66, 15);
			this.label3.TabIndex = 15;
			this.label3.Text = "&Thành phố";
			this.cboSurveys.DropDownStyle = global::System.Windows.Forms.ComboBoxStyle.DropDownList;
			this.cboSurveys.FormattingEnabled = true;
			this.cboSurveys.Location = new global::System.Drawing.Point(188, 85);
			this.cboSurveys.Name = "cboSurveys";
			this.cboSurveys.Size = new global::System.Drawing.Size(248, 23);
			this.cboSurveys.TabIndex = 3;
			this.cboSurveys.SelectedIndexChanged += new global::System.EventHandler(this.cboSurveys_SelectedIndexChanged);
			this.label2.Anchor = (global::System.Windows.Forms.AnchorStyles.Top | global::System.Windows.Forms.AnchorStyles.Left | global::System.Windows.Forms.AnchorStyles.Right);
			this.label2.AutoSize = true;
			this.label2.Location = new global::System.Drawing.Point(14, 61);
			this.label2.Name = "label2";
			this.label2.Size = new global::System.Drawing.Size(72, 15);
			this.label2.TabIndex = 13;
			this.label2.Text = "&Tên KCBBĐ";
			this.txtDieaseName.Anchor = (global::System.Windows.Forms.AnchorStyles.Top | global::System.Windows.Forms.AnchorStyles.Left | global::System.Windows.Forms.AnchorStyles.Right);
			this.txtDieaseName.BackColor = global::System.Drawing.Color.White;
			this.txtDieaseName.HoverMode = global::Janus.Windows.GridEX.HoverMode.Highlight;
			this.txtDieaseName.Location = new global::System.Drawing.Point(109, 56);
			this.txtDieaseName.Name = "txtDieaseName";
			this.txtDieaseName.Size = new global::System.Drawing.Size(327, 21);
			this.txtDieaseName.TabIndex = 1;
			this.txtDieaseName.VisualStyle = global::Janus.Windows.GridEX.VisualStyle.Office2003;
			this.txtDieaseName.TextChanged += new global::System.EventHandler(this.txtDieaseName_TextChanged);
			this.label1.AutoSize = true;
			this.label1.Location = new global::System.Drawing.Point(14, 34);
			this.label1.Name = "label1";
			this.label1.Size = new global::System.Drawing.Size(69, 15);
			this.label1.TabIndex = 11;
			this.label1.Text = "&Mã KCBBĐ";
			this.txtClinicCode.Anchor = (global::System.Windows.Forms.AnchorStyles.Top | global::System.Windows.Forms.AnchorStyles.Left | global::System.Windows.Forms.AnchorStyles.Right);
			this.txtClinicCode.BackColor = global::System.Drawing.Color.White;
			this.txtClinicCode.CharacterCasing = global::System.Windows.Forms.CharacterCasing.Upper;
			this.txtClinicCode.HoverMode = global::Janus.Windows.GridEX.HoverMode.Highlight;
			this.txtClinicCode.Location = new global::System.Drawing.Point(109, 30);
			this.txtClinicCode.MaxLength = 10;
			this.txtClinicCode.Name = "txtClinicCode";
			this.txtClinicCode.Size = new global::System.Drawing.Size(217, 21);
			this.txtClinicCode.TabIndex = 0;
			this.txtClinicCode.VisualStyle = global::Janus.Windows.GridEX.VisualStyle.Office2003;
			this.txtClinicCode.TextChanged += new global::System.EventHandler(this.txtDieaseCode_TextChanged);
			this.txtClinic_ID.Location = new global::System.Drawing.Point(109, 30);
			this.txtClinic_ID.Name = "txtClinic_ID";
			this.txtClinic_ID.Size = new global::System.Drawing.Size(29, 21);
			this.txtClinic_ID.TabIndex = 0;
			this.txtClinic_ID.TabStop = false;
			this.txtClinic_ID.Visible = false;
			this.txtClinic_ID.VisualStyle = global::Janus.Windows.GridEX.VisualStyle.Office2003;
			this.cmdSave.Font = new global::System.Drawing.Font("Microsoft Sans Serif", 10f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.cmdSave.Image = (global::System.Drawing.Image)componentResourceManager.GetObject("cmdSave.Image");
			this.cmdSave.Location = new global::System.Drawing.Point(107, 210);
			this.cmdSave.Name = "cmdSave";
			this.cmdSave.Size = new global::System.Drawing.Size(112, 32);
			this.cmdSave.TabIndex = 1;
			this.cmdSave.Text = "&Lưu thông tin ";
			this.cmdSave.ToolTipText = "Lưu lại thông tin ";
			this.cmdSave.Click += new global::System.EventHandler(this.cmdSave_Click);
			this.cmdExit.Font = new global::System.Drawing.Font("Microsoft Sans Serif", 10f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.cmdExit.Image = (global::System.Drawing.Image)componentResourceManager.GetObject("cmdExit.Image");
			this.cmdExit.Location = new global::System.Drawing.Point(235, 210);
			this.cmdExit.Name = "cmdExit";
			this.cmdExit.Size = new global::System.Drawing.Size(112, 32);
			this.cmdExit.TabIndex = 2;
			this.cmdExit.Text = "&Thoát(Esc)";
			this.cmdExit.ToolTipText = "Thoát Form hiện tại";
			this.cmdExit.Click += new global::System.EventHandler(this.cmdExit_Click);
			this.errorProvider3.ContainerControl = this;
			this.errorProvider2.ContainerControl = this;
			this.errorProvider1.ContainerControl = this;
			base.AutoScaleDimensions = new global::System.Drawing.SizeF(6f, 13f);
			base.AutoScaleMode = global::System.Windows.Forms.AutoScaleMode.Font;
			base.ClientSize = new global::System.Drawing.Size(473, 272);
			base.Controls.Add(this.cmdClear);
			base.Controls.Add(this.cmdSave);
			base.Controls.Add(this.cmdExit);
			base.Controls.Add(this.grpControl);
			base.FormBorderStyle = global::System.Windows.Forms.FormBorderStyle.Fixed3D;
			base.KeyPreview = true;
			base.MaximizeBox = false;
			base.MinimizeBox = false;
			base.Name = "frm_themmoi_noiKCBBD";
			base.ShowInTaskbar = false;
			base.StartPosition = global::System.Windows.Forms.FormStartPosition.CenterScreen;
			this.Text = "Thông tin nơi khám chữa bệnh ban đầu";
			base.Load += new global::System.EventHandler(this.frm_themmoi_noiKCBBD_Load);
			((global::System.ComponentModel.ISupportInitialize)this.grpControl).EndInit();
			this.grpControl.ResumeLayout(false);
			this.grpControl.PerformLayout();
			((global::System.ComponentModel.ISupportInitialize)this.errorProvider3).EndInit();
			((global::System.ComponentModel.ISupportInitialize)this.errorProvider2).EndInit();
			((global::System.ComponentModel.ISupportInitialize)this.errorProvider1).EndInit();
			base.ResumeLayout(false);
			base.PerformLayout();
		}

		// Token: 0x04002E68 RID: 11880
		private global::System.ComponentModel.IContainer components = null;

		// Token: 0x04002E69 RID: 11881
		internal global::Janus.Windows.GridEX.EditControls.EditBox txtClinic_ID;

		// Token: 0x04002E6A RID: 11882
		private global::System.Windows.Forms.Label label4;

		// Token: 0x04002E6B RID: 11883
		private global::Janus.Windows.GridEX.EditControls.EditBox txtsDesc;

		// Token: 0x04002E6C RID: 11884
		private global::System.Windows.Forms.Label label3;

		// Token: 0x04002E6D RID: 11885
		private global::System.Windows.Forms.ComboBox cboSurveys;

		// Token: 0x04002E6E RID: 11886
		private global::System.Windows.Forms.Label label2;

		// Token: 0x04002E6F RID: 11887
		private global::Janus.Windows.GridEX.EditControls.EditBox txtDieaseName;

		// Token: 0x04002E70 RID: 11888
		private global::System.Windows.Forms.Label label1;

		// Token: 0x04002E71 RID: 11889
		private global::Janus.Windows.GridEX.EditControls.EditBox txtClinicCode;

		// Token: 0x04002E72 RID: 11890
		private global::Janus.Windows.GridEX.EditControls.IntegerUpDown txtIntOrder;

		// Token: 0x04002E73 RID: 11891
		private global::Janus.Windows.EditControls.UIButton cmdSave;

		// Token: 0x04002E74 RID: 11892
		private global::Janus.Windows.EditControls.UIButton cmdExit;

		// Token: 0x04002E75 RID: 11893
		private global::System.Windows.Forms.Label label5;

		// Token: 0x04002E76 RID: 11894
		private global::System.Windows.Forms.ErrorProvider errorProvider3;

		// Token: 0x04002E77 RID: 11895
		private global::System.Windows.Forms.ErrorProvider errorProvider2;

		// Token: 0x04002E78 RID: 11896
		private global::System.Windows.Forms.ErrorProvider errorProvider1;

		// Token: 0x04002E79 RID: 11897
		private global::Janus.Windows.GridEX.EditControls.EditBox txtSurveyCode;

		// Token: 0x04002E7A RID: 11898
		private global::Janus.Windows.EditControls.UIGroupBox grpControl;

		// Token: 0x04002E7B RID: 11899
		private global::System.Windows.Forms.LinkLabel cmdClear;
	}
}
