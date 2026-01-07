namespace VNS.HIS.UI.NOITRU
{
	// Token: 0x020000EA RID: 234
	public partial class frm_TimKiem_BN : global::System.Windows.Forms.Form
	{
		// Token: 0x06001699 RID: 5785 RVA: 0x002C9448 File Offset: 0x002C7648
		protected override void Dispose(bool disposing)
		{
			if (disposing && this.components != null)
			{
				this.components.Dispose();
			}
			base.Dispose(disposing);
		}

		// Token: 0x0600169A RID: 5786 RVA: 0x002C9480 File Offset: 0x002C7680
		private void InitializeComponent()
		{
			global::Janus.Windows.GridEX.GridEXLayout gridEXLayout = new global::Janus.Windows.GridEX.GridEXLayout();
			global::System.ComponentModel.ComponentResourceManager componentResourceManager = new global::System.ComponentModel.ComponentResourceManager(typeof(global::VNS.HIS.UI.NOITRU.frm_TimKiem_BN));
			this.panel1 = new global::System.Windows.Forms.Panel();
			this.label8 = new global::System.Windows.Forms.Label();
			this.label7 = new global::System.Windows.Forms.Label();
			this.txtPatientName = new global::System.Windows.Forms.TextBox();
			this.label6 = new global::System.Windows.Forms.Label();
			this.txtPatientCode = new global::System.Windows.Forms.TextBox();
			this.cmdTimKiem = new global::Janus.Windows.EditControls.UIButton();
			this.dtDenNgay = new global::Janus.Windows.CalendarCombo.CalendarCombo();
			this.chkByDate = new global::Janus.Windows.EditControls.UICheckBox();
			this.dtTuNgay = new global::Janus.Windows.CalendarCombo.CalendarCombo();
			this.grdList = new global::Janus.Windows.GridEX.GridEX();
			this.txtKhoanoitru = new global::VNS.HIS.UCs.AutoCompleteTextbox();
			this.panel1.SuspendLayout();
			((global::System.ComponentModel.ISupportInitialize)this.grdList).BeginInit();
			base.SuspendLayout();
			this.panel1.Controls.Add(this.txtKhoanoitru);
			this.panel1.Controls.Add(this.label8);
			this.panel1.Controls.Add(this.label7);
			this.panel1.Controls.Add(this.txtPatientName);
			this.panel1.Controls.Add(this.label6);
			this.panel1.Controls.Add(this.txtPatientCode);
			this.panel1.Controls.Add(this.cmdTimKiem);
			this.panel1.Controls.Add(this.dtDenNgay);
			this.panel1.Controls.Add(this.chkByDate);
			this.panel1.Controls.Add(this.dtTuNgay);
			this.panel1.Dock = global::System.Windows.Forms.DockStyle.Top;
			this.panel1.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.panel1.Location = new global::System.Drawing.Point(0, 0);
			this.panel1.Name = "panel1";
			this.panel1.Size = new global::System.Drawing.Size(1008, 73);
			this.panel1.TabIndex = 0;
			this.label8.AutoSize = true;
			this.label8.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.label8.Location = new global::System.Drawing.Point(514, 43);
			this.label8.Name = "label8";
			this.label8.Size = new global::System.Drawing.Size(73, 15);
			this.label8.TabIndex = 22;
			this.label8.Text = "Khoa nội trú";
			this.label7.AutoSize = true;
			this.label7.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.label7.Location = new global::System.Drawing.Point(226, 44);
			this.label7.Name = "label7";
			this.label7.Size = new global::System.Drawing.Size(48, 15);
			this.label7.TabIndex = 20;
			this.label7.Text = "Tên BN";
			this.txtPatientName.BorderStyle = global::System.Windows.Forms.BorderStyle.FixedSingle;
			this.txtPatientName.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.txtPatientName.Location = new global::System.Drawing.Point(280, 41);
			this.txtPatientName.Name = "txtPatientName";
			this.txtPatientName.Size = new global::System.Drawing.Size(228, 21);
			this.txtPatientName.TabIndex = 19;
			this.label6.AutoSize = true;
			this.label6.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.label6.Location = new global::System.Drawing.Point(7, 44);
			this.label6.Name = "label6";
			this.label6.Size = new global::System.Drawing.Size(77, 15);
			this.label6.TabIndex = 18;
			this.label6.Text = "Mã lần khám";
			this.txtPatientCode.BorderStyle = global::System.Windows.Forms.BorderStyle.FixedSingle;
			this.txtPatientCode.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.txtPatientCode.Location = new global::System.Drawing.Point(100, 41);
			this.txtPatientCode.Name = "txtPatientCode";
			this.txtPatientCode.Size = new global::System.Drawing.Size(118, 21);
			this.txtPatientCode.TabIndex = 17;
			this.cmdTimKiem.Anchor = (global::System.Windows.Forms.AnchorStyles.Top | global::System.Windows.Forms.AnchorStyles.Right);
			this.cmdTimKiem.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.cmdTimKiem.Location = new global::System.Drawing.Point(879, 14);
			this.cmdTimKiem.Name = "cmdTimKiem";
			this.cmdTimKiem.Size = new global::System.Drawing.Size(126, 47);
			this.cmdTimKiem.TabIndex = 8;
			this.cmdTimKiem.Text = "Tìm kiếm";
			this.cmdTimKiem.Click += new global::System.EventHandler(this.cmdTimKiem_Click);
			this.dtDenNgay.CustomFormat = "dd/MM/yyyy";
			this.dtDenNgay.DateFormat = global::Janus.Windows.CalendarCombo.DateFormat.Custom;
			this.dtDenNgay.DropDownCalendar.Name = "";
			this.dtDenNgay.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.dtDenNgay.Location = new global::System.Drawing.Point(308, 15);
			this.dtDenNgay.Name = "dtDenNgay";
			this.dtDenNgay.ShowUpDown = true;
			this.dtDenNgay.Size = new global::System.Drawing.Size(200, 21);
			this.dtDenNgay.TabIndex = 7;
			this.dtDenNgay.Value = new global::System.DateTime(2014, 9, 16, 0, 0, 0, 0);
			this.chkByDate.Checked = true;
			this.chkByDate.CheckState = global::System.Windows.Forms.CheckState.Checked;
			this.chkByDate.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.chkByDate.Location = new global::System.Drawing.Point(12, 14);
			this.chkByDate.Name = "chkByDate";
			this.chkByDate.Size = new global::System.Drawing.Size(84, 23);
			this.chkByDate.TabIndex = 6;
			this.chkByDate.Text = "Từ ngày";
			this.chkByDate.CheckedChanged += new global::System.EventHandler(this.chkByDate_CheckedChanged);
			this.dtTuNgay.CustomFormat = "dd/MM/yyyy";
			this.dtTuNgay.DateFormat = global::Janus.Windows.CalendarCombo.DateFormat.Custom;
			this.dtTuNgay.DropDownCalendar.Name = "";
			this.dtTuNgay.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.dtTuNgay.Location = new global::System.Drawing.Point(102, 15);
			this.dtTuNgay.Name = "dtTuNgay";
			this.dtTuNgay.ShowUpDown = true;
			this.dtTuNgay.Size = new global::System.Drawing.Size(200, 21);
			this.dtTuNgay.TabIndex = 5;
			this.dtTuNgay.Value = new global::System.DateTime(2014, 9, 16, 0, 0, 0, 0);
			this.grdList.AllowEdit = global::Janus.Windows.GridEX.InheritableBoolean.False;
			this.grdList.BackColor = global::System.Drawing.Color.Silver;
			this.grdList.BuiltInTextsData = "<LocalizableData ID=\"LocalizableStrings\" Collection=\"true\"><FilterRowInfoText>Lọc thông tin bệnh nhân</FilterRowInfoText></LocalizableData>";
			gridEXLayout.LayoutString = componentResourceManager.GetString("grdList_DesignTimeLayout.LayoutString");
			this.grdList.DesignTimeLayout = gridEXLayout;
			this.grdList.Dock = global::System.Windows.Forms.DockStyle.Fill;
			this.grdList.EnterKeyBehavior = global::Janus.Windows.GridEX.EnterKeyBehavior.None;
			this.grdList.FilterMode = global::Janus.Windows.GridEX.FilterMode.Automatic;
			this.grdList.FilterRowFormatStyle.BackColor = global::System.Drawing.Color.FromArgb(192, 255, 192);
			this.grdList.FilterRowUpdateMode = global::Janus.Windows.GridEX.FilterRowUpdateMode.WhenValueChanges;
			this.grdList.FocusCellDisplayMode = global::Janus.Windows.GridEX.FocusCellDisplayMode.UseSelectedFormatStyle;
			this.grdList.FocusCellFormatStyle.BackColor = global::System.Drawing.Color.FromArgb(0, 192, 192);
			this.grdList.FocusCellFormatStyle.Font = new global::System.Drawing.Font("Microsoft Sans Serif", 9.75f, global::System.Drawing.FontStyle.Bold);
			this.grdList.FocusCellFormatStyle.FontBold = global::Janus.Windows.GridEX.TriState.True;
			this.grdList.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.grdList.GroupByBoxVisible = false;
			this.grdList.HideSelection = global::Janus.Windows.GridEX.HideSelection.Highlight;
			this.grdList.Location = new global::System.Drawing.Point(0, 73);
			this.grdList.Name = "grdList";
			this.grdList.RecordNavigator = true;
			this.grdList.RowHeaders = global::Janus.Windows.GridEX.InheritableBoolean.True;
			this.grdList.Size = new global::System.Drawing.Size(1008, 657);
			this.grdList.TabIndex = 8;
			this.grdList.TotalRow = global::Janus.Windows.GridEX.InheritableBoolean.True;
			this.grdList.TotalRowPosition = global::Janus.Windows.GridEX.TotalRowPosition.BottomFixed;
			this.grdList.VisualStyle = global::Janus.Windows.GridEX.VisualStyle.VS2005;
			this.txtKhoanoitru._backcolor = global::System.Drawing.Color.WhiteSmoke;
			this.txtKhoanoitru._Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.txtKhoanoitru._TextAlign = global::System.Windows.Forms.HorizontalAlignment.Left;
			this.txtKhoanoitru.AutoCompleteList = (global::System.Collections.Generic.List<string>)componentResourceManager.GetObject("txtKhoanoitru.AutoCompleteList");
			this.txtKhoanoitru.BorderStyle = global::System.Windows.Forms.BorderStyle.FixedSingle;
			this.txtKhoanoitru.CaseSensitive = false;
			this.txtKhoanoitru.CompareNoID = true;
			this.txtKhoanoitru.DefaultCode = "-1";
			this.txtKhoanoitru.DefaultID = "-1";
			this.txtKhoanoitru.Drug_ID = null;
			this.txtKhoanoitru.ExtraWidth = 0;
			this.txtKhoanoitru.FillValueAfterSelect = false;
			this.txtKhoanoitru.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.txtKhoanoitru.Location = new global::System.Drawing.Point(593, 40);
			this.txtKhoanoitru.MaxHeight = 289;
			this.txtKhoanoitru.MinTypedCharacters = 2;
			this.txtKhoanoitru.MyCode = "-1";
			this.txtKhoanoitru.MyID = "-1";
			this.txtKhoanoitru.Name = "txtKhoanoitru";
			this.txtKhoanoitru.RaiseEvent = true;
			this.txtKhoanoitru.RaiseEventEnter = true;
			this.txtKhoanoitru.RaiseEventEnterWhenEmpty = true;
			this.txtKhoanoitru.SelectedIndex = -1;
			this.txtKhoanoitru.Size = new global::System.Drawing.Size(280, 21);
			this.txtKhoanoitru.splitChar = '@';
			this.txtKhoanoitru.splitCharIDAndCode = '#';
			this.txtKhoanoitru.TabIndex = 23;
			this.txtKhoanoitru.TakeCode = false;
			this.txtKhoanoitru.txtMyCode = null;
			this.txtKhoanoitru.txtMyCode_Edit = null;
			this.txtKhoanoitru.txtMyID = null;
			this.txtKhoanoitru.txtMyID_Edit = null;
			this.txtKhoanoitru.txtMyName = null;
			this.txtKhoanoitru.txtMyName_Edit = null;
			this.txtKhoanoitru.txtNext = null;
			base.AutoScaleMode = global::System.Windows.Forms.AutoScaleMode.None;
			base.ClientSize = new global::System.Drawing.Size(1008, 730);
			base.Controls.Add(this.grdList);
			base.Controls.Add(this.panel1);
			base.KeyPreview = true;
			base.MaximizeBox = false;
			base.MinimizeBox = false;
			base.Name = "frm_TimKiem_BN";
			base.ShowIcon = false;
			base.StartPosition = global::System.Windows.Forms.FormStartPosition.CenterScreen;
			this.Text = "Tìm kiếm bệnh nhân nội trú";
			base.FormClosing += new global::System.Windows.Forms.FormClosingEventHandler(this.frm_TimKiem_BN_FormClosing);
			base.Load += new global::System.EventHandler(this.frm_TimKiem_BN_Load);
			this.panel1.ResumeLayout(false);
			this.panel1.PerformLayout();
			((global::System.ComponentModel.ISupportInitialize)this.grdList).EndInit();
			base.ResumeLayout(false);
		}

		// Token: 0x04002625 RID: 9765
		private global::System.ComponentModel.IContainer components = null;

		// Token: 0x04002626 RID: 9766
		private global::System.Windows.Forms.Panel panel1;

		// Token: 0x04002627 RID: 9767
		private global::Janus.Windows.EditControls.UIButton cmdTimKiem;

		// Token: 0x04002628 RID: 9768
		private global::Janus.Windows.CalendarCombo.CalendarCombo dtDenNgay;

		// Token: 0x04002629 RID: 9769
		private global::Janus.Windows.CalendarCombo.CalendarCombo dtTuNgay;

		// Token: 0x0400262A RID: 9770
		private global::System.Windows.Forms.Label label7;

		// Token: 0x0400262B RID: 9771
		private global::System.Windows.Forms.Label label6;

		// Token: 0x0400262C RID: 9772
		private global::System.Windows.Forms.Label label8;

		// Token: 0x0400262D RID: 9773
		private global::Janus.Windows.GridEX.GridEX grdList;

		// Token: 0x0400262E RID: 9774
		public global::VNS.HIS.UCs.AutoCompleteTextbox txtKhoanoitru;

		// Token: 0x0400262F RID: 9775
		public global::Janus.Windows.EditControls.UICheckBox chkByDate;

		// Token: 0x04002630 RID: 9776
		public global::System.Windows.Forms.TextBox txtPatientName;

		// Token: 0x04002631 RID: 9777
		public global::System.Windows.Forms.TextBox txtPatientCode;
	}
}
