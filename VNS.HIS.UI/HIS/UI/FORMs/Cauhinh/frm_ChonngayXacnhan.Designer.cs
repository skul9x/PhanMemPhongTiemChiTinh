namespace VNS.HIS.UI.Forms.Cauhinh
{
	// Token: 0x02000096 RID: 150
	public partial class frm_ChonngayXacnhan : global::System.Windows.Forms.Form
	{
		// Token: 0x06000B30 RID: 2864 RVA: 0x0016A2C8 File Offset: 0x001684C8
		protected override void Dispose(bool disposing)
		{
			if (disposing && this.components != null)
			{
				this.components.Dispose();
			}
			base.Dispose(disposing);
		}

		// Token: 0x06000B31 RID: 2865 RVA: 0x0016A300 File Offset: 0x00168500
		private void InitializeComponent()
		{
			this.components = new global::System.ComponentModel.Container();
			global::System.ComponentModel.ComponentResourceManager componentResourceManager = new global::System.ComponentModel.ComponentResourceManager(typeof(global::VNS.HIS.UI.Forms.Cauhinh.frm_ChonngayXacnhan));
			this.cmdAccept = new global::Janus.Windows.EditControls.UIButton();
			this.cmdExit = new global::Janus.Windows.EditControls.UIButton();
			this.panel1 = new global::System.Windows.Forms.Panel();
			this.uiGroupBox1 = new global::Janus.Windows.EditControls.UIGroupBox();
			this.lblMsg = new global::System.Windows.Forms.Label();
			this.txtNhanvien = new global::VNS.HIS.UCs.AutoCompleteTextbox();
			this.lblNhanvien = new global::System.Windows.Forms.Label();
			this.label1 = new global::System.Windows.Forms.Label();
			this.dtCreateDate = new global::Janus.Windows.CalendarCombo.CalendarCombo();
			this.radEditDate = new global::Janus.Windows.EditControls.UIRadioButton();
			this.radRegisterDate = new global::Janus.Windows.EditControls.UIRadioButton();
			this.radCurrentDate = new global::Janus.Windows.EditControls.UIRadioButton();
			this.pnlheader = new global::System.Windows.Forms.Panel();
			this.label2 = new global::System.Windows.Forms.Label();
			this.panel2 = new global::System.Windows.Forms.Panel();
			this.toolTip1 = new global::System.Windows.Forms.ToolTip(this.components);
			this.panel1.SuspendLayout();
			((global::System.ComponentModel.ISupportInitialize)this.uiGroupBox1).BeginInit();
			this.uiGroupBox1.SuspendLayout();
			this.pnlheader.SuspendLayout();
			base.SuspendLayout();
			this.cmdAccept.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.cmdAccept.ImageSize = new global::System.Drawing.Size(24, 24);
			this.cmdAccept.Location = new global::System.Drawing.Point(149, 217);
			this.cmdAccept.Name = "cmdAccept";
			this.cmdAccept.Size = new global::System.Drawing.Size(99, 33);
			this.cmdAccept.TabIndex = 5;
			this.cmdAccept.Text = "Chấp nhận";
			this.toolTip1.SetToolTip(this.cmdAccept, "Có thể nhấn tổ hợp phím Ctrl+A hoặc Ctrl+S để chấp nhận ngày thanh toán đang chọn");
			this.cmdAccept.Click += new global::System.EventHandler(this.cmdAccept_Click);
			this.cmdExit.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.cmdExit.ImageSize = new global::System.Drawing.Size(24, 24);
			this.cmdExit.Location = new global::System.Drawing.Point(263, 217);
			this.cmdExit.Name = "cmdExit";
			this.cmdExit.Size = new global::System.Drawing.Size(100, 33);
			this.cmdExit.TabIndex = 6;
			this.cmdExit.Text = "Thoát(Esc)";
			this.toolTip1.SetToolTip(this.cmdExit, "Nhấn phím Escape để thoát");
			this.cmdExit.Click += new global::System.EventHandler(this.cmdExit_Click);
			this.panel1.Controls.Add(this.uiGroupBox1);
			this.panel1.Controls.Add(this.cmdAccept);
			this.panel1.Controls.Add(this.cmdExit);
			this.panel1.Controls.Add(this.pnlheader);
			this.panel1.Dock = global::System.Windows.Forms.DockStyle.Fill;
			this.panel1.Location = new global::System.Drawing.Point(0, 0);
			this.panel1.Name = "panel1";
			this.panel1.Size = new global::System.Drawing.Size(500, 262);
			this.panel1.TabIndex = 3;
			this.uiGroupBox1.Controls.Add(this.lblMsg);
			this.uiGroupBox1.Controls.Add(this.txtNhanvien);
			this.uiGroupBox1.Controls.Add(this.lblNhanvien);
			this.uiGroupBox1.Controls.Add(this.label1);
			this.uiGroupBox1.Controls.Add(this.dtCreateDate);
			this.uiGroupBox1.Controls.Add(this.radEditDate);
			this.uiGroupBox1.Controls.Add(this.radRegisterDate);
			this.uiGroupBox1.Controls.Add(this.radCurrentDate);
			this.uiGroupBox1.Dock = global::System.Windows.Forms.DockStyle.Top;
			this.uiGroupBox1.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.uiGroupBox1.Location = new global::System.Drawing.Point(0, 55);
			this.uiGroupBox1.Name = "uiGroupBox1";
			this.uiGroupBox1.Size = new global::System.Drawing.Size(500, 156);
			this.uiGroupBox1.TabIndex = 1;
			this.lblMsg.Dock = global::System.Windows.Forms.DockStyle.Bottom;
			this.lblMsg.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.lblMsg.Location = new global::System.Drawing.Point(3, 129);
			this.lblMsg.Name = "lblMsg";
			this.lblMsg.Size = new global::System.Drawing.Size(494, 24);
			this.lblMsg.TabIndex = 6;
			this.lblMsg.TextAlign = global::System.Drawing.ContentAlignment.MiddleLeft;
			this.txtNhanvien._backcolor = global::System.Drawing.Color.WhiteSmoke;
			this.txtNhanvien._Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.txtNhanvien._TextAlign = global::System.Windows.Forms.HorizontalAlignment.Left;
			this.txtNhanvien.Anchor = (global::System.Windows.Forms.AnchorStyles.Top | global::System.Windows.Forms.AnchorStyles.Left | global::System.Windows.Forms.AnchorStyles.Right);
			this.txtNhanvien.AutoCompleteList = (global::System.Collections.Generic.List<string>)componentResourceManager.GetObject("txtNhanvien.AutoCompleteList");
			this.txtNhanvien.BorderStyle = global::System.Windows.Forms.BorderStyle.FixedSingle;
			this.txtNhanvien.CaseSensitive = false;
			this.txtNhanvien.CompareNoID = true;
			this.txtNhanvien.DefaultCode = "-1";
			this.txtNhanvien.DefaultID = "-1";
			this.txtNhanvien.Drug_ID = null;
			this.txtNhanvien.ExtraWidth = 0;
			this.txtNhanvien.FillValueAfterSelect = false;
			this.txtNhanvien.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.txtNhanvien.Location = new global::System.Drawing.Point(123, 89);
			this.txtNhanvien.MaxHeight = 289;
			this.txtNhanvien.MinTypedCharacters = 2;
			this.txtNhanvien.MyCode = "-1";
			this.txtNhanvien.MyID = "-1";
			this.txtNhanvien.MyText = "";
			this.txtNhanvien.Name = "txtNhanvien";
			this.txtNhanvien.RaiseEvent = true;
			this.txtNhanvien.RaiseEventEnter = true;
			this.txtNhanvien.RaiseEventEnterWhenEmpty = true;
			this.txtNhanvien.SelectedIndex = -1;
			this.txtNhanvien.Size = new global::System.Drawing.Size(293, 21);
			this.txtNhanvien.splitChar = '@';
			this.txtNhanvien.splitCharIDAndCode = '#';
			this.txtNhanvien.TabIndex = 4;
			this.txtNhanvien.TakeCode = false;
			this.txtNhanvien.txtMyCode = null;
			this.txtNhanvien.txtMyCode_Edit = null;
			this.txtNhanvien.txtMyID = null;
			this.txtNhanvien.txtMyID_Edit = null;
			this.txtNhanvien.txtMyName = null;
			this.txtNhanvien.txtMyName_Edit = null;
			this.txtNhanvien.txtNext = null;
			this.txtNhanvien.Visible = false;
			this.lblNhanvien.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Bold, global::System.Drawing.GraphicsUnit.Point, 0);
			this.lblNhanvien.Location = new global::System.Drawing.Point(3, 92);
			this.lblNhanvien.Name = "lblNhanvien";
			this.lblNhanvien.Size = new global::System.Drawing.Size(114, 15);
			this.lblNhanvien.TabIndex = 5;
			this.lblNhanvien.Text = "Người trả:";
			this.lblNhanvien.TextAlign = global::System.Drawing.ContentAlignment.MiddleRight;
			this.lblNhanvien.Visible = false;
			this.label1.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Bold, global::System.Drawing.GraphicsUnit.Point, 0);
			this.label1.Location = new global::System.Drawing.Point(3, 65);
			this.label1.Name = "label1";
			this.label1.Size = new global::System.Drawing.Size(114, 15);
			this.label1.TabIndex = 4;
			this.label1.Text = "Ngày xác nhận:";
			this.label1.TextAlign = global::System.Drawing.ContentAlignment.MiddleRight;
			this.dtCreateDate.CustomFormat = "dd/MM/yyyy HH:mm:ss";
			this.dtCreateDate.DateFormat = global::Janus.Windows.CalendarCombo.DateFormat.Custom;
			this.dtCreateDate.DropDownCalendar.Name = "";
			this.dtCreateDate.Enabled = false;
			this.dtCreateDate.Location = new global::System.Drawing.Point(123, 62);
			this.dtCreateDate.Name = "dtCreateDate";
			this.dtCreateDate.ShowUpDown = true;
			this.dtCreateDate.Size = new global::System.Drawing.Size(293, 21);
			this.dtCreateDate.TabIndex = 3;
			this.dtCreateDate.ValueChanged += new global::System.EventHandler(this.dtCreateDate_ValueChanged);
			this.radEditDate.Location = new global::System.Drawing.Point(369, 21);
			this.radEditDate.Name = "radEditDate";
			this.radEditDate.Size = new global::System.Drawing.Size(126, 23);
			this.radEditDate.TabIndex = 2;
			this.radEditDate.TabStop = true;
			this.radEditDate.Text = "Tùy chỉnh";
			this.radRegisterDate.Location = new global::System.Drawing.Point(233, 21);
			this.radRegisterDate.Name = "radRegisterDate";
			this.radRegisterDate.Size = new global::System.Drawing.Size(130, 23);
			this.radRegisterDate.TabIndex = 1;
			this.radRegisterDate.TabStop = true;
			this.radRegisterDate.Text = "Ngày hóa đơn";
			this.radCurrentDate.Checked = true;
			this.radCurrentDate.Location = new global::System.Drawing.Point(123, 21);
			this.radCurrentDate.Name = "radCurrentDate";
			this.radCurrentDate.Size = new global::System.Drawing.Size(104, 23);
			this.radCurrentDate.TabIndex = 0;
			this.radCurrentDate.TabStop = true;
			this.radCurrentDate.Text = "Ngày hiện tại";
			this.pnlheader.Controls.Add(this.label2);
			this.pnlheader.Controls.Add(this.panel2);
			this.pnlheader.Dock = global::System.Windows.Forms.DockStyle.Top;
			this.pnlheader.Location = new global::System.Drawing.Point(0, 0);
			this.pnlheader.Name = "pnlheader";
			this.pnlheader.Size = new global::System.Drawing.Size(500, 55);
			this.pnlheader.TabIndex = 0;
			this.label2.Dock = global::System.Windows.Forms.DockStyle.Fill;
			this.label2.Font = new global::System.Drawing.Font("Arial", 9.75f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.label2.ForeColor = global::System.Drawing.Color.FromArgb(64, 64, 64);
			this.label2.Location = new global::System.Drawing.Point(73, 0);
			this.label2.Name = "label2";
			this.label2.Size = new global::System.Drawing.Size(427, 55);
			this.label2.TabIndex = 5;
			this.label2.Text = "Ngày xác nhận là ngày biến động thực tế trong kho. Mời bạn chọn ngày xác nhận xuất-nhập thuốc trong kho";
			this.label2.TextAlign = global::System.Drawing.ContentAlignment.MiddleLeft;
			this.panel2.BackgroundImage = (global::System.Drawing.Image)componentResourceManager.GetObject("panel2.BackgroundImage");
			this.panel2.BackgroundImageLayout = global::System.Windows.Forms.ImageLayout.Zoom;
			this.panel2.Dock = global::System.Windows.Forms.DockStyle.Left;
			this.panel2.Location = new global::System.Drawing.Point(0, 0);
			this.panel2.Name = "panel2";
			this.panel2.Size = new global::System.Drawing.Size(73, 55);
			this.panel2.TabIndex = 1;
			this.toolTip1.IsBalloon = true;
			this.toolTip1.ToolTipTitle = "Trợ giúp nhanh:";
			base.AcceptButton = this.cmdAccept;
			base.AutoScaleDimensions = new global::System.Drawing.SizeF(6f, 13f);
			base.AutoScaleMode = global::System.Windows.Forms.AutoScaleMode.Font;
			base.ClientSize = new global::System.Drawing.Size(500, 262);
			base.Controls.Add(this.panel1);
			base.FormBorderStyle = global::System.Windows.Forms.FormBorderStyle.FixedSingle;
			base.KeyPreview = true;
			base.MaximizeBox = false;
			base.MinimizeBox = false;
			base.Name = "frm_ChonngayXacnhan";
			base.ShowIcon = false;
			base.StartPosition = global::System.Windows.Forms.FormStartPosition.CenterScreen;
			this.Text = "Chọn ngày xác nhận thuốc";
			base.Load += new global::System.EventHandler(this.frm_ChonngayXacnhan_Load);
			base.KeyDown += new global::System.Windows.Forms.KeyEventHandler(this.frm_ChonngayXacnhan_KeyDown);
			this.panel1.ResumeLayout(false);
			((global::System.ComponentModel.ISupportInitialize)this.uiGroupBox1).EndInit();
			this.uiGroupBox1.ResumeLayout(false);
			this.uiGroupBox1.PerformLayout();
			this.pnlheader.ResumeLayout(false);
			base.ResumeLayout(false);
		}

		// Token: 0x040013CC RID: 5068
		private global::System.ComponentModel.IContainer components = null;

		// Token: 0x040013CD RID: 5069
		private global::Janus.Windows.EditControls.UIButton cmdExit;

		// Token: 0x040013CE RID: 5070
		private global::Janus.Windows.EditControls.UIButton cmdAccept;

		// Token: 0x040013CF RID: 5071
		private global::System.Windows.Forms.Panel panel1;

		// Token: 0x040013D0 RID: 5072
		private global::Janus.Windows.EditControls.UIGroupBox uiGroupBox1;

		// Token: 0x040013D1 RID: 5073
		private global::System.Windows.Forms.Label label1;

		// Token: 0x040013D2 RID: 5074
		private global::Janus.Windows.CalendarCombo.CalendarCombo dtCreateDate;

		// Token: 0x040013D3 RID: 5075
		private global::Janus.Windows.EditControls.UIRadioButton radEditDate;

		// Token: 0x040013D4 RID: 5076
		private global::Janus.Windows.EditControls.UIRadioButton radRegisterDate;

		// Token: 0x040013D5 RID: 5077
		private global::Janus.Windows.EditControls.UIRadioButton radCurrentDate;

		// Token: 0x040013D6 RID: 5078
		private global::System.Windows.Forms.Panel pnlheader;

		// Token: 0x040013D7 RID: 5079
		private global::System.Windows.Forms.Label label2;

		// Token: 0x040013D8 RID: 5080
		private global::System.Windows.Forms.Panel panel2;

		// Token: 0x040013D9 RID: 5081
		private global::System.Windows.Forms.ToolTip toolTip1;

		// Token: 0x040013DA RID: 5082
		public global::System.Windows.Forms.Label lblNhanvien;

		// Token: 0x040013DB RID: 5083
		public global::System.Windows.Forms.Label lblMsg;

		// Token: 0x040013DC RID: 5084
		public global::VNS.HIS.UCs.AutoCompleteTextbox txtNhanvien;
	}
}
