namespace VNS.HIS.UI.NOITRU
{
	// Token: 0x020000DC RID: 220
	public partial class frm_InPhieudieutri : global::System.Windows.Forms.Form
	{
		// Token: 0x0600147E RID: 5246 RVA: 0x0028E9DC File Offset: 0x0028CBDC
		protected override void Dispose(bool disposing)
		{
			if (disposing && this.components != null)
			{
				this.components.Dispose();
			}
			base.Dispose(disposing);
		}

		// Token: 0x0600147F RID: 5247 RVA: 0x0028EA14 File Offset: 0x0028CC14
		private void InitializeComponent()
		{
			global::System.ComponentModel.ComponentResourceManager componentResourceManager = new global::System.ComponentModel.ComponentResourceManager(typeof(global::VNS.HIS.UI.NOITRU.frm_InPhieudieutri));
			global::Janus.Windows.GridEX.GridEXLayout gridEXLayout = new global::Janus.Windows.GridEX.GridEXLayout();
			this.cmdExit = new global::Janus.Windows.EditControls.UIButton();
			this.cmdInDieuTri = new global::Janus.Windows.EditControls.UIButton();
			this.uiGroupBox3 = new global::Janus.Windows.EditControls.UIGroupBox();
			this.dtNgayInPhieu = new global::Janus.Windows.CalendarCombo.CalendarCombo();
			this.label3 = new global::System.Windows.Forms.Label();
			this.chkHienthiCaDaIn = new global::Janus.Windows.EditControls.UICheckBox();
			this.chkInYLenhThuocCLS = new global::Janus.Windows.EditControls.UICheckBox();
			this.panel1 = new global::System.Windows.Forms.Panel();
			this.uiGroupBox1 = new global::Janus.Windows.EditControls.UIGroupBox();
			this.grdList = new global::Janus.Windows.GridEX.GridEX();
			this.cboKhoanoitru = new global::System.Windows.Forms.ComboBox();
			this.label22 = new global::System.Windows.Forms.Label();
			((global::System.ComponentModel.ISupportInitialize)this.uiGroupBox3).BeginInit();
			this.uiGroupBox3.SuspendLayout();
			this.panel1.SuspendLayout();
			((global::System.ComponentModel.ISupportInitialize)this.uiGroupBox1).BeginInit();
			this.uiGroupBox1.SuspendLayout();
			((global::System.ComponentModel.ISupportInitialize)this.grdList).BeginInit();
			base.SuspendLayout();
			this.cmdExit.Font = new global::System.Drawing.Font("Microsoft Sans Serif", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.cmdExit.Image = (global::System.Drawing.Image)componentResourceManager.GetObject("cmdExit.Image");
			this.cmdExit.ImageSize = new global::System.Drawing.Size(20, 20);
			this.cmdExit.Location = new global::System.Drawing.Point(677, 21);
			this.cmdExit.Name = "cmdExit";
			this.cmdExit.Size = new global::System.Drawing.Size(120, 28);
			this.cmdExit.TabIndex = 1;
			this.cmdExit.Text = "Thoát(Esc)";
			this.cmdExit.Click += new global::System.EventHandler(this.cmdExit_Click);
			this.cmdInDieuTri.Font = new global::System.Drawing.Font("Microsoft Sans Serif", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.cmdInDieuTri.Image = (global::System.Drawing.Image)componentResourceManager.GetObject("cmdInDieuTri.Image");
			this.cmdInDieuTri.Location = new global::System.Drawing.Point(548, 21);
			this.cmdInDieuTri.Name = "cmdInDieuTri";
			this.cmdInDieuTri.Size = new global::System.Drawing.Size(123, 28);
			this.cmdInDieuTri.TabIndex = 2;
			this.cmdInDieuTri.Text = "In phiếu điều trị";
			this.cmdInDieuTri.Click += new global::System.EventHandler(this.cmdInDieuTri_Click);
			this.uiGroupBox3.Controls.Add(this.cmdInDieuTri);
			this.uiGroupBox3.Controls.Add(this.cmdExit);
			this.uiGroupBox3.Controls.Add(this.dtNgayInPhieu);
			this.uiGroupBox3.Controls.Add(this.label3);
			this.uiGroupBox3.Dock = global::System.Windows.Forms.DockStyle.Bottom;
			this.uiGroupBox3.Font = new global::System.Drawing.Font("Microsoft Sans Serif", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.uiGroupBox3.Location = new global::System.Drawing.Point(0, 508);
			this.uiGroupBox3.Name = "uiGroupBox3";
			this.uiGroupBox3.Size = new global::System.Drawing.Size(801, 54);
			this.uiGroupBox3.TabIndex = 4;
			this.uiGroupBox3.Text = "Tùy chọn in phiếu điều trị";
			this.dtNgayInPhieu.CustomFormat = "dd/MM/yyyy";
			this.dtNgayInPhieu.DateFormat = global::Janus.Windows.CalendarCombo.DateFormat.Custom;
			this.dtNgayInPhieu.DropDownCalendar.Name = "";
			this.dtNgayInPhieu.Location = new global::System.Drawing.Point(95, 21);
			this.dtNgayInPhieu.Name = "dtNgayInPhieu";
			this.dtNgayInPhieu.ShowUpDown = true;
			this.dtNgayInPhieu.Size = new global::System.Drawing.Size(140, 21);
			this.dtNgayInPhieu.TabIndex = 119;
			this.label3.AutoSize = true;
			this.label3.Location = new global::System.Drawing.Point(7, 23);
			this.label3.Name = "label3";
			this.label3.Size = new global::System.Drawing.Size(82, 15);
			this.label3.TabIndex = 118;
			this.label3.Text = "Ngày in phiếu";
			this.chkHienthiCaDaIn.Location = new global::System.Drawing.Point(388, 7);
			this.chkHienthiCaDaIn.Name = "chkHienthiCaDaIn";
			this.chkHienthiCaDaIn.Size = new global::System.Drawing.Size(178, 23);
			this.chkHienthiCaDaIn.TabIndex = 1;
			this.chkHienthiCaDaIn.Text = "Hiển thị cả những ngày  đã in ?";
			this.chkHienthiCaDaIn.CheckedChanged += new global::System.EventHandler(this.chkHienthiCaDaIn_CheckedChanged);
			this.chkInYLenhThuocCLS.Checked = true;
			this.chkInYLenhThuocCLS.CheckState = global::System.Windows.Forms.CheckState.Checked;
			this.chkInYLenhThuocCLS.ForeColor = global::System.Drawing.Color.Navy;
			this.chkInYLenhThuocCLS.Location = new global::System.Drawing.Point(599, 7);
			this.chkInYLenhThuocCLS.Name = "chkInYLenhThuocCLS";
			this.chkInYLenhThuocCLS.Size = new global::System.Drawing.Size(198, 23);
			this.chkInYLenhThuocCLS.TabIndex = 0;
			this.chkInYLenhThuocCLS.Text = "In cả y lệnh Thuốc, CLS, VTTH";
			this.panel1.Controls.Add(this.cboKhoanoitru);
			this.panel1.Controls.Add(this.label22);
			this.panel1.Controls.Add(this.chkHienthiCaDaIn);
			this.panel1.Controls.Add(this.chkInYLenhThuocCLS);
			this.panel1.Dock = global::System.Windows.Forms.DockStyle.Top;
			this.panel1.Location = new global::System.Drawing.Point(0, 0);
			this.panel1.Name = "panel1";
			this.panel1.Size = new global::System.Drawing.Size(801, 39);
			this.panel1.TabIndex = 6;
			this.uiGroupBox1.Controls.Add(this.grdList);
			this.uiGroupBox1.Dock = global::System.Windows.Forms.DockStyle.Fill;
			this.uiGroupBox1.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.uiGroupBox1.FrameStyle = global::Janus.Windows.EditControls.FrameStyle.Top;
			this.uiGroupBox1.Location = new global::System.Drawing.Point(0, 39);
			this.uiGroupBox1.Name = "uiGroupBox1";
			this.uiGroupBox1.Size = new global::System.Drawing.Size(801, 469);
			this.uiGroupBox1.TabIndex = 7;
			this.uiGroupBox1.Text = "Chọn những phiếu điều trị cần in ";
			this.grdList.AllowEdit = global::Janus.Windows.GridEX.InheritableBoolean.False;
			this.grdList.AutomaticSort = false;
			this.grdList.BackColor = global::System.Drawing.Color.Silver;
			this.grdList.BuiltInTextsData = "<LocalizableData ID=\"LocalizableStrings\" Collection=\"true\"><FilterRowInfoText>Lọc thông tin bệnh nhân đưa vào phòng khám</FilterRowInfoText></LocalizableData>";
			gridEXLayout.LayoutString = componentResourceManager.GetString("grdList_DesignTimeLayout.LayoutString");
			this.grdList.DesignTimeLayout = gridEXLayout;
			this.grdList.Dock = global::System.Windows.Forms.DockStyle.Fill;
			this.grdList.DynamicFiltering = true;
			this.grdList.EnterKeyBehavior = global::Janus.Windows.GridEX.EnterKeyBehavior.None;
			this.grdList.FilterMode = global::Janus.Windows.GridEX.FilterMode.Automatic;
			this.grdList.FilterRowButtonStyle = global::Janus.Windows.GridEX.FilterRowButtonStyle.ConditionOperatorDropDown;
			this.grdList.FilterRowFormatStyle.BackColor = global::System.Drawing.Color.FromArgb(192, 255, 192);
			this.grdList.FilterRowUpdateMode = global::Janus.Windows.GridEX.FilterRowUpdateMode.WhenValueChanges;
			this.grdList.FocusCellFormatStyle.Font = new global::System.Drawing.Font("Microsoft Sans Serif", 8.25f, global::System.Drawing.FontStyle.Bold);
			this.grdList.FocusCellFormatStyle.FontBold = global::Janus.Windows.GridEX.TriState.True;
			this.grdList.Font = new global::System.Drawing.Font("Arial", 8.5f);
			this.grdList.FrozenColumns = -1;
			this.grdList.GroupByBoxVisible = false;
			this.grdList.LinkFormatStyle.Font = new global::System.Drawing.Font("Microsoft Sans Serif", 9.75f);
			this.grdList.Location = new global::System.Drawing.Point(0, 17);
			this.grdList.Name = "grdList";
			this.grdList.RecordNavigator = true;
			this.grdList.SelectedFormatStyle.Alpha = 2;
			this.grdList.SelectedFormatStyle.BackColor = global::System.Drawing.Color.SteelBlue;
			this.grdList.SelectedFormatStyle.Font = new global::System.Drawing.Font("Arial", 9.75f, global::System.Drawing.FontStyle.Bold);
			this.grdList.SelectedFormatStyle.FontBold = global::Janus.Windows.GridEX.TriState.True;
			this.grdList.SelectedFormatStyle.ForeColor = global::System.Drawing.Color.White;
			this.grdList.SelectedInactiveFormatStyle.ForeColor = global::System.Drawing.Color.Black;
			this.grdList.Size = new global::System.Drawing.Size(801, 449);
			this.grdList.TabIndex = 10;
			this.grdList.TabStop = false;
			this.grdList.VisualStyle = global::Janus.Windows.GridEX.VisualStyle.VS2005;
			this.cboKhoanoitru.Anchor = (global::System.Windows.Forms.AnchorStyles.Top | global::System.Windows.Forms.AnchorStyles.Left | global::System.Windows.Forms.AnchorStyles.Right);
			this.cboKhoanoitru.DropDownStyle = global::System.Windows.Forms.ComboBoxStyle.DropDownList;
			this.cboKhoanoitru.FormattingEnabled = true;
			this.cboKhoanoitru.Location = new global::System.Drawing.Point(95, 9);
			this.cboKhoanoitru.Name = "cboKhoanoitru";
			this.cboKhoanoitru.Size = new global::System.Drawing.Size(287, 21);
			this.cboKhoanoitru.TabIndex = 79;
			this.label22.Font = new global::System.Drawing.Font("Arial", 9f);
			this.label22.Location = new global::System.Drawing.Point(3, 9);
			this.label22.Name = "label22";
			this.label22.Size = new global::System.Drawing.Size(86, 23);
			this.label22.TabIndex = 80;
			this.label22.Text = "Khoa nội trú";
			this.label22.TextAlign = global::System.Drawing.ContentAlignment.MiddleRight;
			base.AutoScaleDimensions = new global::System.Drawing.SizeF(6f, 13f);
			base.AutoScaleMode = global::System.Windows.Forms.AutoScaleMode.Font;
			base.ClientSize = new global::System.Drawing.Size(801, 562);
			base.Controls.Add(this.uiGroupBox1);
			base.Controls.Add(this.panel1);
			base.Controls.Add(this.uiGroupBox3);
			base.FormBorderStyle = global::System.Windows.Forms.FormBorderStyle.FixedSingle;
			base.KeyPreview = true;
			base.MaximizeBox = false;
			base.MinimizeBox = false;
			base.Name = "frm_InPhieudieutri";
			base.ShowIcon = false;
			base.ShowInTaskbar = false;
			base.StartPosition = global::System.Windows.Forms.FormStartPosition.CenterScreen;
			this.Text = "In phiếu điều trị";
			base.Load += new global::System.EventHandler(this.frm_InPhieudieutri_Load);
			base.KeyDown += new global::System.Windows.Forms.KeyEventHandler(this.frm_InPhieudieutri_KeyDown);
			((global::System.ComponentModel.ISupportInitialize)this.uiGroupBox3).EndInit();
			this.uiGroupBox3.ResumeLayout(false);
			this.uiGroupBox3.PerformLayout();
			this.panel1.ResumeLayout(false);
			((global::System.ComponentModel.ISupportInitialize)this.uiGroupBox1).EndInit();
			this.uiGroupBox1.ResumeLayout(false);
			((global::System.ComponentModel.ISupportInitialize)this.grdList).EndInit();
			base.ResumeLayout(false);
		}

		// Token: 0x0400230E RID: 8974
		private global::System.ComponentModel.IContainer components = null;

		// Token: 0x0400230F RID: 8975
		private global::Janus.Windows.EditControls.UIButton cmdExit;

		// Token: 0x04002310 RID: 8976
		private global::Janus.Windows.EditControls.UIButton cmdInDieuTri;

		// Token: 0x04002311 RID: 8977
		private global::Janus.Windows.EditControls.UIGroupBox uiGroupBox3;

		// Token: 0x04002312 RID: 8978
		private global::Janus.Windows.EditControls.UICheckBox chkHienthiCaDaIn;

		// Token: 0x04002313 RID: 8979
		private global::Janus.Windows.EditControls.UICheckBox chkInYLenhThuocCLS;

		// Token: 0x04002314 RID: 8980
		private global::Janus.Windows.CalendarCombo.CalendarCombo dtNgayInPhieu;

		// Token: 0x04002315 RID: 8981
		private global::System.Windows.Forms.Label label3;

		// Token: 0x04002316 RID: 8982
		private global::System.Windows.Forms.Panel panel1;

		// Token: 0x04002317 RID: 8983
		private global::Janus.Windows.EditControls.UIGroupBox uiGroupBox1;

		// Token: 0x04002318 RID: 8984
		private global::Janus.Windows.GridEX.GridEX grdList;

		// Token: 0x04002319 RID: 8985
		private global::System.Windows.Forms.ComboBox cboKhoanoitru;

		// Token: 0x0400231A RID: 8986
		private global::System.Windows.Forms.Label label22;
	}
}
