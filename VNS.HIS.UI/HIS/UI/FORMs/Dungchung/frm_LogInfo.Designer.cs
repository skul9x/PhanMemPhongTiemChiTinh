namespace VNS.HIS.UI.Forms.Dungchung
{
	// Token: 0x02000081 RID: 129
	public partial class frm_LogInfo : global::System.Windows.Forms.Form
	{
		// Token: 0x060008EF RID: 2287 RVA: 0x00124F40 File Offset: 0x00123140
		protected override void Dispose(bool disposing)
		{
			if (disposing && this.components != null)
			{
				this.components.Dispose();
			}
			base.Dispose(disposing);
		}

		// Token: 0x060008F0 RID: 2288 RVA: 0x00124F78 File Offset: 0x00123178
		private void InitializeComponent()
		{
			global::System.ComponentModel.ComponentResourceManager componentResourceManager = new global::System.ComponentModel.ComponentResourceManager(typeof(global::VNS.HIS.UI.Forms.Dungchung.frm_LogInfo));
			global::Janus.Windows.EditControls.UIComboBoxItem uicomboBoxItem = new global::Janus.Windows.EditControls.UIComboBoxItem();
			global::Janus.Windows.EditControls.UIComboBoxItem uicomboBoxItem2 = new global::Janus.Windows.EditControls.UIComboBoxItem();
			global::Janus.Windows.EditControls.UIComboBoxItem uicomboBoxItem3 = new global::Janus.Windows.EditControls.UIComboBoxItem();
			global::Janus.Windows.EditControls.UIComboBoxItem uicomboBoxItem4 = new global::Janus.Windows.EditControls.UIComboBoxItem();
			global::Janus.Windows.GridEX.GridEXLayout gridEXLayout = new global::Janus.Windows.GridEX.GridEXLayout();
			this.statusStrip1 = new global::System.Windows.Forms.StatusStrip();
			this.panel1 = new global::System.Windows.Forms.Panel();
			this.splitContainer1 = new global::System.Windows.Forms.SplitContainer();
			this.splitContainer2 = new global::System.Windows.Forms.SplitContainer();
			this.uiGroupBox1 = new global::Janus.Windows.EditControls.UIGroupBox();
			this.txtNhanvien = new global::VNS.HIS.UCs.AutoCompleteTextbox();
			this.label4 = new global::System.Windows.Forms.Label();
			this.label3 = new global::System.Windows.Forms.Label();
			this.cboLogAction = new global::Janus.Windows.EditControls.UIComboBox();
			this.label2 = new global::System.Windows.Forms.Label();
			this.label1 = new global::System.Windows.Forms.Label();
			this.dtpToDate = new global::System.Windows.Forms.DateTimePicker();
			this.dtpFromDate = new global::System.Windows.Forms.DateTimePicker();
			this.uiGroupBox3 = new global::Janus.Windows.EditControls.UIGroupBox();
			this.cmdExit = new global::Janus.Windows.EditControls.UIButton();
			this.cmdViewLog = new global::Janus.Windows.EditControls.UIButton();
			this.cmdSearchLog = new global::Janus.Windows.EditControls.UIButton();
			this.uiGroupBox2 = new global::Janus.Windows.EditControls.UIGroupBox();
			this.grdLogInfomation = new global::Janus.Windows.GridEX.GridEX();
			this.panel1.SuspendLayout();
			((global::System.ComponentModel.ISupportInitialize)this.splitContainer1).BeginInit();
			this.splitContainer1.Panel1.SuspendLayout();
			this.splitContainer1.Panel2.SuspendLayout();
			this.splitContainer1.SuspendLayout();
			((global::System.ComponentModel.ISupportInitialize)this.splitContainer2).BeginInit();
			this.splitContainer2.Panel1.SuspendLayout();
			this.splitContainer2.Panel2.SuspendLayout();
			this.splitContainer2.SuspendLayout();
			((global::System.ComponentModel.ISupportInitialize)this.uiGroupBox1).BeginInit();
			this.uiGroupBox1.SuspendLayout();
			((global::System.ComponentModel.ISupportInitialize)this.uiGroupBox3).BeginInit();
			this.uiGroupBox3.SuspendLayout();
			((global::System.ComponentModel.ISupportInitialize)this.uiGroupBox2).BeginInit();
			this.uiGroupBox2.SuspendLayout();
			((global::System.ComponentModel.ISupportInitialize)this.grdLogInfomation).BeginInit();
			base.SuspendLayout();
			this.statusStrip1.Location = new global::System.Drawing.Point(0, 502);
			this.statusStrip1.Name = "statusStrip1";
			this.statusStrip1.Size = new global::System.Drawing.Size(1003, 22);
			this.statusStrip1.TabIndex = 0;
			this.statusStrip1.Text = "statusStrip1";
			this.panel1.Controls.Add(this.splitContainer1);
			this.panel1.Dock = global::System.Windows.Forms.DockStyle.Fill;
			this.panel1.Location = new global::System.Drawing.Point(0, 0);
			this.panel1.Name = "panel1";
			this.panel1.Size = new global::System.Drawing.Size(1003, 502);
			this.panel1.TabIndex = 1;
			this.splitContainer1.Dock = global::System.Windows.Forms.DockStyle.Fill;
			this.splitContainer1.FixedPanel = global::System.Windows.Forms.FixedPanel.Panel1;
			this.splitContainer1.IsSplitterFixed = true;
			this.splitContainer1.Location = new global::System.Drawing.Point(0, 0);
			this.splitContainer1.Name = "splitContainer1";
			this.splitContainer1.Panel1.Controls.Add(this.splitContainer2);
			this.splitContainer1.Panel2.Controls.Add(this.uiGroupBox2);
			this.splitContainer1.Size = new global::System.Drawing.Size(1003, 502);
			this.splitContainer1.SplitterDistance = 265;
			this.splitContainer1.TabIndex = 0;
			this.splitContainer2.Dock = global::System.Windows.Forms.DockStyle.Fill;
			this.splitContainer2.Location = new global::System.Drawing.Point(0, 0);
			this.splitContainer2.Name = "splitContainer2";
			this.splitContainer2.Orientation = global::System.Windows.Forms.Orientation.Horizontal;
			this.splitContainer2.Panel1.Controls.Add(this.uiGroupBox1);
			this.splitContainer2.Panel2.Controls.Add(this.uiGroupBox3);
			this.splitContainer2.Size = new global::System.Drawing.Size(265, 502);
			this.splitContainer2.SplitterDistance = 153;
			this.splitContainer2.TabIndex = 0;
			this.uiGroupBox1.Controls.Add(this.txtNhanvien);
			this.uiGroupBox1.Controls.Add(this.label4);
			this.uiGroupBox1.Controls.Add(this.label3);
			this.uiGroupBox1.Controls.Add(this.cboLogAction);
			this.uiGroupBox1.Controls.Add(this.label2);
			this.uiGroupBox1.Controls.Add(this.label1);
			this.uiGroupBox1.Controls.Add(this.dtpToDate);
			this.uiGroupBox1.Controls.Add(this.dtpFromDate);
			this.uiGroupBox1.Dock = global::System.Windows.Forms.DockStyle.Fill;
			this.uiGroupBox1.Location = new global::System.Drawing.Point(0, 0);
			this.uiGroupBox1.Name = "uiGroupBox1";
			this.uiGroupBox1.Size = new global::System.Drawing.Size(265, 153);
			this.uiGroupBox1.TabIndex = 1;
			this.uiGroupBox1.Text = "Search Information";
			this.txtNhanvien._backcolor = global::System.Drawing.SystemColors.Control;
			this.txtNhanvien._Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.txtNhanvien._TextAlign = global::System.Windows.Forms.HorizontalAlignment.Left;
			this.txtNhanvien.AutoCompleteList = (global::System.Collections.Generic.List<string>)componentResourceManager.GetObject("txtNhanvien.AutoCompleteList");
			this.txtNhanvien.CaseSensitive = false;
			this.txtNhanvien.CompareNoID = true;
			this.txtNhanvien.DefaultCode = "-1";
			this.txtNhanvien.DefaultID = "-1";
			this.txtNhanvien.Drug_ID = null;
			this.txtNhanvien.ExtraWidth = 0;
			this.txtNhanvien.FillValueAfterSelect = false;
			this.txtNhanvien.Location = new global::System.Drawing.Point(88, 112);
			this.txtNhanvien.MaxHeight = -1;
			this.txtNhanvien.MinTypedCharacters = 2;
			this.txtNhanvien.MyCode = "-1";
			this.txtNhanvien.MyID = "-1";
			this.txtNhanvien.MyText = "";
			this.txtNhanvien.Name = "txtNhanvien";
			this.txtNhanvien.RaiseEvent = false;
			this.txtNhanvien.RaiseEventEnter = false;
			this.txtNhanvien.RaiseEventEnterWhenEmpty = false;
			this.txtNhanvien.SelectedIndex = -1;
			this.txtNhanvien.Size = new global::System.Drawing.Size(171, 21);
			this.txtNhanvien.splitChar = '@';
			this.txtNhanvien.splitCharIDAndCode = '#';
			this.txtNhanvien.TabIndex = 10;
			this.txtNhanvien.TakeCode = false;
			this.txtNhanvien.txtMyCode = null;
			this.txtNhanvien.txtMyCode_Edit = null;
			this.txtNhanvien.txtMyID = null;
			this.txtNhanvien.txtMyID_Edit = null;
			this.txtNhanvien.txtMyName = null;
			this.txtNhanvien.txtMyName_Edit = null;
			this.txtNhanvien.txtNext = null;
			this.label4.AutoSize = true;
			this.label4.Location = new global::System.Drawing.Point(12, 115);
			this.label4.Name = "label4";
			this.label4.Size = new global::System.Drawing.Size(65, 15);
			this.label4.TabIndex = 9;
			this.label4.Text = "- Log User";
			this.label3.AutoSize = true;
			this.label3.Location = new global::System.Drawing.Point(12, 87);
			this.label3.Name = "label3";
			this.label3.Size = new global::System.Drawing.Size(70, 15);
			this.label3.TabIndex = 7;
			this.label3.Text = "- Log Action";
			this.cboLogAction.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			uicomboBoxItem.FormatStyle.Alpha = 0;
			uicomboBoxItem.IsSeparator = false;
			uicomboBoxItem.Text = "Tất cả";
			uicomboBoxItem.Value = -1;
			uicomboBoxItem2.FormatStyle.Alpha = 0;
			uicomboBoxItem2.IsSeparator = false;
			uicomboBoxItem2.Text = "Thêm mới (Create)";
			uicomboBoxItem2.Value = 0;
			uicomboBoxItem3.FormatStyle.Alpha = 0;
			uicomboBoxItem3.IsSeparator = false;
			uicomboBoxItem3.Text = "Sửa (Update)";
			uicomboBoxItem3.Value = 1;
			uicomboBoxItem4.FormatStyle.Alpha = 0;
			uicomboBoxItem4.IsSeparator = false;
			uicomboBoxItem4.Text = "Hủy và Xóa ";
			uicomboBoxItem4.Value = 2;
			this.cboLogAction.Items.AddRange(new global::Janus.Windows.EditControls.UIComboBoxItem[]
			{
				uicomboBoxItem,
				uicomboBoxItem2,
				uicomboBoxItem3,
				uicomboBoxItem4
			});
			this.cboLogAction.Location = new global::System.Drawing.Point(88, 84);
			this.cboLogAction.Name = "cboLogAction";
			this.cboLogAction.Size = new global::System.Drawing.Size(171, 21);
			this.cboLogAction.TabIndex = 6;
			this.cboLogAction.Text = "Chọn Action";
			this.label2.AutoSize = true;
			this.label2.Location = new global::System.Drawing.Point(12, 59);
			this.label2.Name = "label2";
			this.label2.Size = new global::System.Drawing.Size(56, 15);
			this.label2.TabIndex = 5;
			this.label2.Text = "- To Date";
			this.label1.AutoSize = true;
			this.label1.Location = new global::System.Drawing.Point(12, 32);
			this.label1.Name = "label1";
			this.label1.Size = new global::System.Drawing.Size(72, 15);
			this.label1.TabIndex = 4;
			this.label1.Text = "- From Date";
			this.dtpToDate.CustomFormat = "dd/MM/yyyy";
			this.dtpToDate.Font = new global::System.Drawing.Font("Arial", 10f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.dtpToDate.Format = global::System.Windows.Forms.DateTimePickerFormat.Custom;
			this.dtpToDate.Location = new global::System.Drawing.Point(88, 55);
			this.dtpToDate.Name = "dtpToDate";
			this.dtpToDate.Size = new global::System.Drawing.Size(171, 23);
			this.dtpToDate.TabIndex = 3;
			this.dtpFromDate.CustomFormat = "dd/MM/yyyy";
			this.dtpFromDate.Font = new global::System.Drawing.Font("Arial", 10f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.dtpFromDate.Format = global::System.Windows.Forms.DateTimePickerFormat.Custom;
			this.dtpFromDate.Location = new global::System.Drawing.Point(88, 28);
			this.dtpFromDate.Name = "dtpFromDate";
			this.dtpFromDate.Size = new global::System.Drawing.Size(171, 23);
			this.dtpFromDate.TabIndex = 2;
			this.uiGroupBox3.Controls.Add(this.cmdExit);
			this.uiGroupBox3.Controls.Add(this.cmdViewLog);
			this.uiGroupBox3.Controls.Add(this.cmdSearchLog);
			this.uiGroupBox3.Dock = global::System.Windows.Forms.DockStyle.Fill;
			this.uiGroupBox3.Location = new global::System.Drawing.Point(0, 0);
			this.uiGroupBox3.Name = "uiGroupBox3";
			this.uiGroupBox3.Size = new global::System.Drawing.Size(265, 345);
			this.uiGroupBox3.TabIndex = 0;
			this.uiGroupBox3.Text = "Menu";
			this.cmdExit.Image = (global::System.Drawing.Image)componentResourceManager.GetObject("cmdExit.Image");
			this.cmdExit.ImageSize = new global::System.Drawing.Size(24, 24);
			this.cmdExit.Location = new global::System.Drawing.Point(46, 124);
			this.cmdExit.Name = "cmdExit";
			this.cmdExit.Size = new global::System.Drawing.Size(159, 33);
			this.cmdExit.TabIndex = 2;
			this.cmdExit.Text = "Exit (Esc)";
			this.cmdExit.Click += new global::System.EventHandler(this.cmdExit_Click);
			this.cmdViewLog.Image = (global::System.Drawing.Image)componentResourceManager.GetObject("cmdViewLog.Image");
			this.cmdViewLog.ImageSize = new global::System.Drawing.Size(24, 24);
			this.cmdViewLog.Location = new global::System.Drawing.Point(46, 85);
			this.cmdViewLog.Name = "cmdViewLog";
			this.cmdViewLog.Size = new global::System.Drawing.Size(159, 33);
			this.cmdViewLog.TabIndex = 1;
			this.cmdViewLog.Text = "View Log (F4)";
			this.cmdViewLog.Click += new global::System.EventHandler(this.cmdViewLog_Click);
			this.cmdSearchLog.Image = (global::System.Drawing.Image)componentResourceManager.GetObject("cmdSearchLog.Image");
			this.cmdSearchLog.ImageSize = new global::System.Drawing.Size(24, 24);
			this.cmdSearchLog.Location = new global::System.Drawing.Point(46, 46);
			this.cmdSearchLog.Name = "cmdSearchLog";
			this.cmdSearchLog.Size = new global::System.Drawing.Size(159, 33);
			this.cmdSearchLog.TabIndex = 0;
			this.cmdSearchLog.Text = "Search Log (F3)";
			this.cmdSearchLog.Click += new global::System.EventHandler(this.cmdSearchLog_Click);
			this.uiGroupBox2.Controls.Add(this.grdLogInfomation);
			this.uiGroupBox2.Dock = global::System.Windows.Forms.DockStyle.Fill;
			this.uiGroupBox2.Location = new global::System.Drawing.Point(0, 0);
			this.uiGroupBox2.Name = "uiGroupBox2";
			this.uiGroupBox2.Size = new global::System.Drawing.Size(734, 502);
			this.uiGroupBox2.TabIndex = 1;
			this.uiGroupBox2.Text = "Log Infomation";
			this.grdLogInfomation.AllowEdit = global::Janus.Windows.GridEX.InheritableBoolean.False;
			this.grdLogInfomation.DefaultFilterRowComparison = global::Janus.Windows.GridEX.FilterConditionOperator.Contains;
			gridEXLayout.LayoutString = componentResourceManager.GetString("grdLogInfomation_DesignTimeLayout.LayoutString");
			this.grdLogInfomation.DesignTimeLayout = gridEXLayout;
			this.grdLogInfomation.Dock = global::System.Windows.Forms.DockStyle.Fill;
			this.grdLogInfomation.FilterMode = global::Janus.Windows.GridEX.FilterMode.Automatic;
			this.grdLogInfomation.FilterRowButtonStyle = global::Janus.Windows.GridEX.FilterRowButtonStyle.ConditionOperatorDropDown;
			this.grdLogInfomation.FilterRowFormatStyle.BackColor = global::System.Drawing.Color.FromArgb(255, 255, 192);
			this.grdLogInfomation.FilterRowFormatStyle.ForeColor = global::System.Drawing.Color.Black;
			this.grdLogInfomation.FilterRowUpdateMode = global::Janus.Windows.GridEX.FilterRowUpdateMode.WhenValueChanges;
			this.grdLogInfomation.GroupByBoxVisible = false;
			this.grdLogInfomation.Location = new global::System.Drawing.Point(3, 17);
			this.grdLogInfomation.Name = "grdLogInfomation";
			this.grdLogInfomation.RecordNavigator = true;
			this.grdLogInfomation.RowHeaderContent = global::Janus.Windows.GridEX.RowHeaderContent.RowIndex;
			this.grdLogInfomation.RowHeaders = global::Janus.Windows.GridEX.InheritableBoolean.True;
			this.grdLogInfomation.Size = new global::System.Drawing.Size(728, 482);
			this.grdLogInfomation.TabIndex = 0;
			base.AutoScaleDimensions = new global::System.Drawing.SizeF(7f, 15f);
			base.AutoScaleMode = global::System.Windows.Forms.AutoScaleMode.Font;
			base.ClientSize = new global::System.Drawing.Size(1003, 524);
			base.Controls.Add(this.panel1);
			base.Controls.Add(this.statusStrip1);
			this.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			base.Icon = (global::System.Drawing.Icon)componentResourceManager.GetObject("$this.Icon");
			base.Name = "frm_LogInfo";
			this.Text = "Log Infomation";
			base.Load += new global::System.EventHandler(this.frm_LogInfo_Load);
			base.KeyDown += new global::System.Windows.Forms.KeyEventHandler(this.frm_LogInfo_KeyDown);
			this.panel1.ResumeLayout(false);
			this.splitContainer1.Panel1.ResumeLayout(false);
			this.splitContainer1.Panel2.ResumeLayout(false);
			((global::System.ComponentModel.ISupportInitialize)this.splitContainer1).EndInit();
			this.splitContainer1.ResumeLayout(false);
			this.splitContainer2.Panel1.ResumeLayout(false);
			this.splitContainer2.Panel2.ResumeLayout(false);
			((global::System.ComponentModel.ISupportInitialize)this.splitContainer2).EndInit();
			this.splitContainer2.ResumeLayout(false);
			((global::System.ComponentModel.ISupportInitialize)this.uiGroupBox1).EndInit();
			this.uiGroupBox1.ResumeLayout(false);
			this.uiGroupBox1.PerformLayout();
			((global::System.ComponentModel.ISupportInitialize)this.uiGroupBox3).EndInit();
			this.uiGroupBox3.ResumeLayout(false);
			((global::System.ComponentModel.ISupportInitialize)this.uiGroupBox2).EndInit();
			this.uiGroupBox2.ResumeLayout(false);
			((global::System.ComponentModel.ISupportInitialize)this.grdLogInfomation).EndInit();
			base.ResumeLayout(false);
			base.PerformLayout();
		}

		// Token: 0x0400107D RID: 4221
		private global::System.ComponentModel.IContainer components = null;

		// Token: 0x0400107E RID: 4222
		private global::System.Windows.Forms.StatusStrip statusStrip1;

		// Token: 0x0400107F RID: 4223
		private global::System.Windows.Forms.Panel panel1;

		// Token: 0x04001080 RID: 4224
		private global::System.Windows.Forms.SplitContainer splitContainer1;

		// Token: 0x04001081 RID: 4225
		private global::Janus.Windows.EditControls.UIGroupBox uiGroupBox2;

		// Token: 0x04001082 RID: 4226
		private global::Janus.Windows.GridEX.GridEX grdLogInfomation;

		// Token: 0x04001083 RID: 4227
		private global::System.Windows.Forms.SplitContainer splitContainer2;

		// Token: 0x04001084 RID: 4228
		private global::Janus.Windows.EditControls.UIGroupBox uiGroupBox1;

		// Token: 0x04001085 RID: 4229
		private global::System.Windows.Forms.Label label4;

		// Token: 0x04001086 RID: 4230
		private global::System.Windows.Forms.Label label3;

		// Token: 0x04001087 RID: 4231
		private global::Janus.Windows.EditControls.UIComboBox cboLogAction;

		// Token: 0x04001088 RID: 4232
		private global::System.Windows.Forms.Label label2;

		// Token: 0x04001089 RID: 4233
		private global::System.Windows.Forms.Label label1;

		// Token: 0x0400108A RID: 4234
		private global::System.Windows.Forms.DateTimePicker dtpToDate;

		// Token: 0x0400108B RID: 4235
		private global::System.Windows.Forms.DateTimePicker dtpFromDate;

		// Token: 0x0400108C RID: 4236
		private global::Janus.Windows.EditControls.UIGroupBox uiGroupBox3;

		// Token: 0x0400108D RID: 4237
		private global::Janus.Windows.EditControls.UIButton cmdExit;

		// Token: 0x0400108E RID: 4238
		private global::Janus.Windows.EditControls.UIButton cmdViewLog;

		// Token: 0x0400108F RID: 4239
		private global::Janus.Windows.EditControls.UIButton cmdSearchLog;

		// Token: 0x04001090 RID: 4240
		private global::VNS.HIS.UCs.AutoCompleteTextbox txtNhanvien;
	}
}
