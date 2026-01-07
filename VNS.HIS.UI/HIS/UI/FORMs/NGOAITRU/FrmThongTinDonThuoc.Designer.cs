namespace VNS.HIS.UI.Forms.NGOAITRU
{
	// Token: 0x020000C2 RID: 194
	public partial class FrmThongTinDonThuoc : global::System.Windows.Forms.Form
	{
		// Token: 0x06001036 RID: 4150 RVA: 0x001F4AB0 File Offset: 0x001F2CB0
		protected override void Dispose(bool disposing)
		{
			if (disposing && this.components != null)
			{
				this.components.Dispose();
			}
			base.Dispose(disposing);
		}

		// Token: 0x06001037 RID: 4151 RVA: 0x001F4AE8 File Offset: 0x001F2CE8
		private void InitializeComponent()
		{
			this.components = new global::System.ComponentModel.Container();
			global::Janus.Windows.UI.StatusBar.UIStatusBarPanel uistatusBarPanel = new global::Janus.Windows.UI.StatusBar.UIStatusBarPanel();
			global::Janus.Windows.UI.StatusBar.UIStatusBarPanel uistatusBarPanel2 = new global::Janus.Windows.UI.StatusBar.UIStatusBarPanel();
			global::System.ComponentModel.ComponentResourceManager componentResourceManager = new global::System.ComponentModel.ComponentResourceManager(typeof(global::VNS.HIS.UI.Forms.NGOAITRU.FrmThongTinDonThuoc));
			global::Janus.Windows.GridEX.GridEXLayout gridEXLayout = new global::Janus.Windows.GridEX.GridEXLayout();
			this.uiStatusBar1 = new global::Janus.Windows.UI.StatusBar.UIStatusBar();
			this.splitContainer1 = new global::System.Windows.Forms.SplitContainer();
			this.uiGroupBox1 = new global::Janus.Windows.EditControls.UIGroupBox();
			this.chkTutuc = new global::Janus.Windows.EditControls.UICheckBox();
			this.txtMaBenhChinh = new global::Janus.Windows.GridEX.EditControls.EditBox();
			this.txtChanDoan = new global::Janus.Windows.GridEX.EditControls.EditBox();
			this.txtPres_ID = new global::Janus.Windows.GridEX.EditControls.EditBox();
			this.txtPatientCode = new global::Janus.Windows.GridEX.EditControls.EditBox();
			this.txtPatientID = new global::Janus.Windows.GridEX.EditControls.EditBox();
			this.txtYearBirth = new global::Janus.Windows.GridEX.EditControls.EditBox();
			this.txtSex = new global::Janus.Windows.GridEX.EditControls.EditBox();
			this.txtPatientName = new global::Janus.Windows.GridEX.EditControls.EditBox();
			this.cmdSavePres = new global::Janus.Windows.EditControls.UIButton();
			this.cmdExit = new global::Janus.Windows.EditControls.UIButton();
			this.label1 = new global::System.Windows.Forms.Label();
			this.label4 = new global::System.Windows.Forms.Label();
			this.txtTenBenhChinh = new global::Janus.Windows.GridEX.EditControls.EditBox();
			this.txtchandoan_new = new global::VNS.HIS.UCs.AutoCompleteTextbox_Danhmucchung();
			this.uiGroupBox2 = new global::Janus.Windows.EditControls.UIGroupBox();
			this.grdPresDetail = new global::Janus.Windows.GridEX.GridEX();
			((global::System.ComponentModel.ISupportInitialize)this.splitContainer1).BeginInit();
			this.splitContainer1.Panel1.SuspendLayout();
			this.splitContainer1.Panel2.SuspendLayout();
			this.splitContainer1.SuspendLayout();
			((global::System.ComponentModel.ISupportInitialize)this.uiGroupBox1).BeginInit();
			this.uiGroupBox1.SuspendLayout();
			((global::System.ComponentModel.ISupportInitialize)this.uiGroupBox2).BeginInit();
			this.uiGroupBox2.SuspendLayout();
			((global::System.ComponentModel.ISupportInitialize)this.grdPresDetail).BeginInit();
			base.SuspendLayout();
			this.uiStatusBar1.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.uiStatusBar1.Location = new global::System.Drawing.Point(0, 357);
			this.uiStatusBar1.Name = "uiStatusBar1";
			uistatusBarPanel.AutoSize = global::System.Windows.Forms.StatusBarPanelAutoSize.Contents;
			uistatusBarPanel.BorderColor = global::System.Drawing.Color.Empty;
			uistatusBarPanel.Key = "";
			uistatusBarPanel.ProgressBarValue = 0;
			uistatusBarPanel.Text = "Ctrl+S: Lưu lại";
			uistatusBarPanel.Width = 93;
			uistatusBarPanel2.AutoSize = global::System.Windows.Forms.StatusBarPanelAutoSize.Contents;
			uistatusBarPanel2.BorderColor = global::System.Drawing.Color.Empty;
			uistatusBarPanel2.Key = "";
			uistatusBarPanel2.ProgressBarValue = 0;
			uistatusBarPanel2.Text = "Esc: Thoát";
			uistatusBarPanel2.Width = 73;
			this.uiStatusBar1.Panels.AddRange(new global::Janus.Windows.UI.StatusBar.UIStatusBarPanel[]
			{
				uistatusBarPanel,
				uistatusBarPanel2
			});
			this.uiStatusBar1.Size = new global::System.Drawing.Size(697, 23);
			this.uiStatusBar1.TabIndex = 1;
			this.uiStatusBar1.TabStop = false;
			this.uiStatusBar1.VisualStyle = global::Janus.Windows.UI.VisualStyle.Office2007;
			this.splitContainer1.Dock = global::System.Windows.Forms.DockStyle.Fill;
			this.splitContainer1.Location = new global::System.Drawing.Point(0, 0);
			this.splitContainer1.Name = "splitContainer1";
			this.splitContainer1.Orientation = global::System.Windows.Forms.Orientation.Horizontal;
			this.splitContainer1.Panel1.Controls.Add(this.uiGroupBox1);
			this.splitContainer1.Panel2.Controls.Add(this.uiGroupBox2);
			this.splitContainer1.Size = new global::System.Drawing.Size(697, 357);
			this.splitContainer1.SplitterDistance = 77;
			this.splitContainer1.TabIndex = 2;
			this.uiGroupBox1.Controls.Add(this.chkTutuc);
			this.uiGroupBox1.Controls.Add(this.txtMaBenhChinh);
			this.uiGroupBox1.Controls.Add(this.txtChanDoan);
			this.uiGroupBox1.Controls.Add(this.txtPres_ID);
			this.uiGroupBox1.Controls.Add(this.txtPatientCode);
			this.uiGroupBox1.Controls.Add(this.txtPatientID);
			this.uiGroupBox1.Controls.Add(this.txtYearBirth);
			this.uiGroupBox1.Controls.Add(this.txtSex);
			this.uiGroupBox1.Controls.Add(this.txtPatientName);
			this.uiGroupBox1.Controls.Add(this.cmdSavePres);
			this.uiGroupBox1.Controls.Add(this.cmdExit);
			this.uiGroupBox1.Controls.Add(this.label1);
			this.uiGroupBox1.Controls.Add(this.label4);
			this.uiGroupBox1.Controls.Add(this.txtTenBenhChinh);
			this.uiGroupBox1.Controls.Add(this.txtchandoan_new);
			this.uiGroupBox1.Dock = global::System.Windows.Forms.DockStyle.Fill;
			this.uiGroupBox1.Location = new global::System.Drawing.Point(0, 0);
			this.uiGroupBox1.Name = "uiGroupBox1";
			this.uiGroupBox1.Size = new global::System.Drawing.Size(697, 77);
			this.uiGroupBox1.TabIndex = 0;
			this.uiGroupBox1.Text = "Thông tin đơn thuốc";
			this.uiGroupBox1.VisualStyle = global::Janus.Windows.UI.Dock.PanelVisualStyle.Office2003;
			this.chkTutuc.Font = new global::System.Drawing.Font("Arial", 9.75f, global::System.Drawing.FontStyle.Bold, global::System.Drawing.GraphicsUnit.Point, 0);
			this.chkTutuc.ForeColor = global::System.Drawing.Color.Navy;
			this.chkTutuc.Location = new global::System.Drawing.Point(357, 21);
			this.chkTutuc.Name = "chkTutuc";
			this.chkTutuc.Size = new global::System.Drawing.Size(105, 23);
			this.chkTutuc.TabIndex = 598;
			this.chkTutuc.Text = "Thuốc tự túc";
			this.chkTutuc.VisualStyle = global::Janus.Windows.UI.VisualStyle.VS2005;
			this.chkTutuc.CheckedChanged += new global::System.EventHandler(this.chkTutuc_CheckedChanged);
			this.txtMaBenhChinh.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.txtMaBenhChinh.Location = new global::System.Drawing.Point(357, 49);
			this.txtMaBenhChinh.Name = "txtMaBenhChinh";
			this.txtMaBenhChinh.ReadOnly = true;
			this.txtMaBenhChinh.Size = new global::System.Drawing.Size(36, 21);
			this.txtMaBenhChinh.TabIndex = 587;
			this.txtMaBenhChinh.TabStop = false;
			this.txtMaBenhChinh.TextAlignment = global::Janus.Windows.GridEX.TextAlignment.Center;
			this.txtMaBenhChinh.VisualStyle = global::Janus.Windows.GridEX.VisualStyle.Office2003;
			this.txtChanDoan.BackColor = global::System.Drawing.Color.White;
			this.txtChanDoan.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.txtChanDoan.ForeColor = global::System.Drawing.Color.Black;
			this.txtChanDoan.Location = new global::System.Drawing.Point(77, 49);
			this.txtChanDoan.Name = "txtChanDoan";
			this.txtChanDoan.Size = new global::System.Drawing.Size(277, 21);
			this.txtChanDoan.TabIndex = 585;
			this.txtChanDoan.VisualStyle = global::Janus.Windows.GridEX.VisualStyle.Office2003;
			this.txtPres_ID.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.txtPres_ID.Location = new global::System.Drawing.Point(383, 21);
			this.txtPres_ID.Name = "txtPres_ID";
			this.txtPres_ID.ReadOnly = true;
			this.txtPres_ID.Size = new global::System.Drawing.Size(10, 21);
			this.txtPres_ID.TabIndex = 584;
			this.txtPres_ID.Visible = false;
			this.txtPres_ID.VisualStyle = global::Janus.Windows.GridEX.VisualStyle.Office2003;
			this.txtPatientCode.BackColor = global::System.Drawing.Color.Honeydew;
			this.txtPatientCode.Font = new global::System.Drawing.Font("Arial", 10f, global::System.Drawing.FontStyle.Bold, global::System.Drawing.GraphicsUnit.Point, 0);
			this.txtPatientCode.Location = new global::System.Drawing.Point(383, 20);
			this.txtPatientCode.Name = "txtPatientCode";
			this.txtPatientCode.ReadOnly = true;
			this.txtPatientCode.Size = new global::System.Drawing.Size(10, 23);
			this.txtPatientCode.TabIndex = 583;
			this.txtPatientCode.TabStop = false;
			this.txtPatientCode.TextAlignment = global::Janus.Windows.GridEX.TextAlignment.Center;
			this.txtPatientCode.Visible = false;
			this.txtPatientCode.VisualStyle = global::Janus.Windows.GridEX.VisualStyle.Office2003;
			this.txtPatientID.BackColor = global::System.Drawing.Color.Honeydew;
			this.txtPatientID.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Bold, global::System.Drawing.GraphicsUnit.Point, 0);
			this.txtPatientID.Location = new global::System.Drawing.Point(360, 21);
			this.txtPatientID.Name = "txtPatientID";
			this.txtPatientID.ReadOnly = true;
			this.txtPatientID.Size = new global::System.Drawing.Size(10, 21);
			this.txtPatientID.TabIndex = 582;
			this.txtPatientID.TabStop = false;
			this.txtPatientID.TextAlignment = global::Janus.Windows.GridEX.TextAlignment.Center;
			this.txtPatientID.Visible = false;
			this.txtPatientID.VisualStyle = global::Janus.Windows.GridEX.VisualStyle.Office2003;
			this.txtYearBirth.ButtonFont = new global::System.Drawing.Font("Arial", 10f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.txtYearBirth.Font = new global::System.Drawing.Font("Arial", 10f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.txtYearBirth.Location = new global::System.Drawing.Point(303, 20);
			this.txtYearBirth.Name = "txtYearBirth";
			this.txtYearBirth.ReadOnly = true;
			this.txtYearBirth.Size = new global::System.Drawing.Size(51, 23);
			this.txtYearBirth.TabIndex = 572;
			this.txtYearBirth.TabStop = false;
			this.txtYearBirth.Text = "1990";
			this.txtYearBirth.TextAlignment = global::Janus.Windows.GridEX.TextAlignment.Center;
			this.txtYearBirth.VisualStyle = global::Janus.Windows.GridEX.VisualStyle.Office2003;
			this.txtSex.ButtonFont = new global::System.Drawing.Font("Arial", 10f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.txtSex.Font = new global::System.Drawing.Font("Arial", 10f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.txtSex.Location = new global::System.Drawing.Point(264, 20);
			this.txtSex.Name = "txtSex";
			this.txtSex.ReadOnly = true;
			this.txtSex.Size = new global::System.Drawing.Size(39, 23);
			this.txtSex.TabIndex = 571;
			this.txtSex.TabStop = false;
			this.txtSex.Text = "Nam";
			this.txtSex.TextAlignment = global::Janus.Windows.GridEX.TextAlignment.Center;
			this.txtSex.VisualStyle = global::Janus.Windows.GridEX.VisualStyle.Office2003;
			this.txtPatientName.Font = new global::System.Drawing.Font("Arial", 10f, global::System.Drawing.FontStyle.Bold, global::System.Drawing.GraphicsUnit.Point, 0);
			this.txtPatientName.Location = new global::System.Drawing.Point(77, 20);
			this.txtPatientName.Name = "txtPatientName";
			this.txtPatientName.ReadOnly = true;
			this.txtPatientName.Size = new global::System.Drawing.Size(186, 23);
			this.txtPatientName.TabIndex = 569;
			this.txtPatientName.TabStop = false;
			this.txtPatientName.Text = "Nguyễn thị phương thanh";
			this.txtPatientName.TextAlignment = global::Janus.Windows.GridEX.TextAlignment.Center;
			this.txtPatientName.VisualStyle = global::Janus.Windows.GridEX.VisualStyle.Office2003;
			this.cmdSavePres.Anchor = (global::System.Windows.Forms.AnchorStyles.Bottom | global::System.Windows.Forms.AnchorStyles.Right);
			this.cmdSavePres.Image = (global::System.Drawing.Image)componentResourceManager.GetObject("cmdSavePres.Image");
			this.cmdSavePres.Location = new global::System.Drawing.Point(473, 30);
			this.cmdSavePres.Name = "cmdSavePres";
			this.cmdSavePres.Size = new global::System.Drawing.Size(104, 29);
			this.cmdSavePres.TabIndex = 9;
			this.cmdSavePres.Text = "Sao chép";
			this.cmdSavePres.VisualStyle = global::Janus.Windows.UI.VisualStyle.Office2003;
			this.cmdSavePres.Click += new global::System.EventHandler(this.cmdSavePres_Click);
			this.cmdExit.Anchor = (global::System.Windows.Forms.AnchorStyles.Bottom | global::System.Windows.Forms.AnchorStyles.Right);
			this.cmdExit.Image = (global::System.Drawing.Image)componentResourceManager.GetObject("cmdExit.Image");
			this.cmdExit.ImageSize = new global::System.Drawing.Size(24, 24);
			this.cmdExit.Location = new global::System.Drawing.Point(581, 30);
			this.cmdExit.Name = "cmdExit";
			this.cmdExit.Size = new global::System.Drawing.Size(104, 29);
			this.cmdExit.TabIndex = 10;
			this.cmdExit.Text = "Thoát";
			this.cmdExit.VisualStyle = global::Janus.Windows.UI.VisualStyle.Office2003;
			this.cmdExit.Click += new global::System.EventHandler(this.cmdExit_Click);
			this.label1.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.label1.Location = new global::System.Drawing.Point(7, 48);
			this.label1.Name = "label1";
			this.label1.Size = new global::System.Drawing.Size(72, 20);
			this.label1.TabIndex = 586;
			this.label1.Text = "Chẩn đoán:";
			this.label1.TextAlign = global::System.Drawing.ContentAlignment.MiddleRight;
			this.label4.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.label4.Location = new global::System.Drawing.Point(11, 21);
			this.label4.Name = "label4";
			this.label4.Size = new global::System.Drawing.Size(68, 20);
			this.label4.TabIndex = 581;
			this.label4.Text = "Họ và tên:";
			this.label4.TextAlign = global::System.Drawing.ContentAlignment.MiddleRight;
			this.txtTenBenhChinh.Font = new global::System.Drawing.Font("Arial", 9f);
			this.txtTenBenhChinh.Location = new global::System.Drawing.Point(357, 21);
			this.txtTenBenhChinh.Name = "txtTenBenhChinh";
			this.txtTenBenhChinh.Size = new global::System.Drawing.Size(10, 21);
			this.txtTenBenhChinh.TabIndex = 599;
			this.txtTenBenhChinh.TabStop = false;
			this.txtTenBenhChinh.Visible = false;
			this.txtTenBenhChinh.VisualStyle = global::Janus.Windows.GridEX.VisualStyle.Office2003;
			this.txtchandoan_new._backcolor = global::System.Drawing.Color.FromArgb(192, 255, 255);
			this.txtchandoan_new._Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Bold, global::System.Drawing.GraphicsUnit.Point, 0);
			this.txtchandoan_new._TextAlign = global::System.Windows.Forms.HorizontalAlignment.Left;
			this.txtchandoan_new.AddValues = true;
			this.txtchandoan_new.AutoCompleteList = (global::System.Collections.Generic.List<string>)componentResourceManager.GetObject("txtchandoan_new.AutoCompleteList");
			this.txtchandoan_new.BorderStyle = global::System.Windows.Forms.BorderStyle.FixedSingle;
			this.txtchandoan_new.CaseSensitive = false;
			this.txtchandoan_new.CompareNoID = true;
			this.txtchandoan_new.DefaultCode = "-1";
			this.txtchandoan_new.DefaultID = "-1";
			this.txtchandoan_new.Drug_ID = null;
			this.txtchandoan_new.ExtraWidth = 0;
			this.txtchandoan_new.FillValueAfterSelect = false;
			this.txtchandoan_new.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.txtchandoan_new.LOAI_DANHMUC = "CHANDOAN";
			this.txtchandoan_new.Location = new global::System.Drawing.Point(357, 22);
			this.txtchandoan_new.MaxHeight = -1;
			this.txtchandoan_new.MinTypedCharacters = 2;
			this.txtchandoan_new.MyCode = "-1";
			this.txtchandoan_new.MyID = "-1";
			this.txtchandoan_new.Name = "txtchandoan_new";
			this.txtchandoan_new.RaiseEvent = false;
			this.txtchandoan_new.RaiseEventEnter = false;
			this.txtchandoan_new.RaiseEventEnterWhenEmpty = false;
			this.txtchandoan_new.SelectedIndex = -1;
			this.txtchandoan_new.Size = new global::System.Drawing.Size(10, 21);
			this.txtchandoan_new.splitChar = '@';
			this.txtchandoan_new.splitCharIDAndCode = '#';
			this.txtchandoan_new.TabIndex = 600;
			this.txtchandoan_new.TakeCode = false;
			this.txtchandoan_new.txtMyCode = null;
			this.txtchandoan_new.txtMyCode_Edit = null;
			this.txtchandoan_new.txtMyID = null;
			this.txtchandoan_new.txtMyID_Edit = null;
			this.txtchandoan_new.txtMyName = null;
			this.txtchandoan_new.txtMyName_Edit = null;
			this.txtchandoan_new.txtNext = null;
			this.txtchandoan_new.Visible = false;
			this.uiGroupBox2.Controls.Add(this.grdPresDetail);
			this.uiGroupBox2.Dock = global::System.Windows.Forms.DockStyle.Fill;
			this.uiGroupBox2.Location = new global::System.Drawing.Point(0, 0);
			this.uiGroupBox2.Name = "uiGroupBox2";
			this.uiGroupBox2.Size = new global::System.Drawing.Size(697, 276);
			this.uiGroupBox2.TabIndex = 1;
			this.uiGroupBox2.Text = "Danh sách thuốc";
			this.uiGroupBox2.VisualStyle = global::Janus.Windows.UI.Dock.PanelVisualStyle.Office2003;
			gridEXLayout.LayoutString = componentResourceManager.GetString("grdPresDetail_DesignTimeLayout.LayoutString");
			this.grdPresDetail.DesignTimeLayout = gridEXLayout;
			this.grdPresDetail.Dock = global::System.Windows.Forms.DockStyle.Fill;
			this.grdPresDetail.Font = new global::System.Drawing.Font("Arial", 9f);
			this.grdPresDetail.GroupByBoxVisible = false;
			this.grdPresDetail.GroupRowFormatStyle.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Bold);
			this.grdPresDetail.GroupTotalRowFormatStyle.BackColor = global::System.Drawing.Color.White;
			this.grdPresDetail.HideSelection = global::Janus.Windows.GridEX.HideSelection.Highlight;
			this.grdPresDetail.Location = new global::System.Drawing.Point(3, 17);
			this.grdPresDetail.Name = "grdPresDetail";
			this.grdPresDetail.RowFormatStyle.Font = new global::System.Drawing.Font("Arial", 9f);
			this.grdPresDetail.RowHeaders = global::Janus.Windows.GridEX.InheritableBoolean.True;
			this.grdPresDetail.SelectedFormatStyle.BackColor = global::System.Drawing.Color.PaleTurquoise;
			this.grdPresDetail.Size = new global::System.Drawing.Size(691, 256);
			this.grdPresDetail.TabIndex = 551;
			this.grdPresDetail.TotalRow = global::Janus.Windows.GridEX.InheritableBoolean.True;
			this.grdPresDetail.TotalRowFormatStyle.BackColor = global::System.Drawing.Color.White;
			this.grdPresDetail.TotalRowFormatStyle.Font = new global::System.Drawing.Font("Microsoft Sans Serif", 9.75f, global::System.Drawing.FontStyle.Bold);
			this.grdPresDetail.TotalRowFormatStyle.FontBold = global::Janus.Windows.GridEX.TriState.True;
			this.grdPresDetail.TotalRowPosition = global::Janus.Windows.GridEX.TotalRowPosition.BottomFixed;
			this.grdPresDetail.UseGroupRowSelector = true;
			this.grdPresDetail.VisualStyle = global::Janus.Windows.GridEX.VisualStyle.Office2007;
			base.AutoScaleDimensions = new global::System.Drawing.SizeF(7f, 15f);
			base.AutoScaleMode = global::System.Windows.Forms.AutoScaleMode.Font;
			base.ClientSize = new global::System.Drawing.Size(697, 380);
			base.Controls.Add(this.splitContainer1);
			base.Controls.Add(this.uiStatusBar1);
			this.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			base.KeyPreview = true;
			base.MaximizeBox = false;
			base.MinimizeBox = false;
			base.Name = "FrmThongTinDonThuoc";
			base.ShowIcon = false;
			base.StartPosition = global::System.Windows.Forms.FormStartPosition.CenterParent;
			this.Text = "Thông tin đơn thuốc";
			base.Load += new global::System.EventHandler(this.FrmThongTinDonThuoc_Load);
			this.splitContainer1.Panel1.ResumeLayout(false);
			this.splitContainer1.Panel2.ResumeLayout(false);
			((global::System.ComponentModel.ISupportInitialize)this.splitContainer1).EndInit();
			this.splitContainer1.ResumeLayout(false);
			((global::System.ComponentModel.ISupportInitialize)this.uiGroupBox1).EndInit();
			this.uiGroupBox1.ResumeLayout(false);
			this.uiGroupBox1.PerformLayout();
			((global::System.ComponentModel.ISupportInitialize)this.uiGroupBox2).EndInit();
			this.uiGroupBox2.ResumeLayout(false);
			((global::System.ComponentModel.ISupportInitialize)this.grdPresDetail).EndInit();
			base.ResumeLayout(false);
		}

		// Token: 0x04001B66 RID: 7014
		private global::System.ComponentModel.IContainer components = null;

		// Token: 0x04001B67 RID: 7015
		private global::Janus.Windows.UI.StatusBar.UIStatusBar uiStatusBar1;

		// Token: 0x04001B68 RID: 7016
		private global::System.Windows.Forms.SplitContainer splitContainer1;

		// Token: 0x04001B69 RID: 7017
		private global::Janus.Windows.EditControls.UIGroupBox uiGroupBox1;

		// Token: 0x04001B6A RID: 7018
		private global::Janus.Windows.EditControls.UIGroupBox uiGroupBox2;

		// Token: 0x04001B6B RID: 7019
		internal global::Janus.Windows.EditControls.UIButton cmdSavePres;

		// Token: 0x04001B6C RID: 7020
		private global::Janus.Windows.EditControls.UIButton cmdExit;

		// Token: 0x04001B6D RID: 7021
		private global::Janus.Windows.GridEX.GridEX grdPresDetail;

		// Token: 0x04001B6E RID: 7022
		public global::Janus.Windows.GridEX.EditControls.EditBox txtPatientName;

		// Token: 0x04001B6F RID: 7023
		public global::Janus.Windows.GridEX.EditControls.EditBox txtYearBirth;

		// Token: 0x04001B70 RID: 7024
		public global::Janus.Windows.GridEX.EditControls.EditBox txtSex;

		// Token: 0x04001B71 RID: 7025
		internal global::System.Windows.Forms.Label label4;

		// Token: 0x04001B72 RID: 7026
		private global::Janus.Windows.GridEX.EditControls.EditBox txtChanDoan;

		// Token: 0x04001B73 RID: 7027
		internal global::System.Windows.Forms.Label label1;

		// Token: 0x04001B74 RID: 7028
		public global::Janus.Windows.GridEX.EditControls.EditBox txtPatientCode;

		// Token: 0x04001B75 RID: 7029
		public global::Janus.Windows.GridEX.EditControls.EditBox txtPatientID;

		// Token: 0x04001B76 RID: 7030
		public global::Janus.Windows.GridEX.EditControls.EditBox txtPres_ID;

		// Token: 0x04001B77 RID: 7031
		public global::Janus.Windows.GridEX.EditControls.EditBox txtMaBenhChinh;

		// Token: 0x04001B78 RID: 7032
		private global::Janus.Windows.EditControls.UICheckBox chkTutuc;

		// Token: 0x04001B79 RID: 7033
		public global::Janus.Windows.GridEX.EditControls.EditBox txtTenBenhChinh;

		// Token: 0x04001B7A RID: 7034
		public global::VNS.HIS.UCs.AutoCompleteTextbox_Danhmucchung txtchandoan_new;
	}
}
