namespace VNS.HIS.UI.THUOC
{
	// Token: 0x0200008E RID: 142
	public partial class frm_NhaplydoHuy : global::System.Windows.Forms.Form
	{
		// Token: 0x060009E5 RID: 2533 RVA: 0x0013F760 File Offset: 0x0013D960
		protected override void Dispose(bool disposing)
		{
			if (disposing && this.components != null)
			{
				this.components.Dispose();
			}
			base.Dispose(disposing);
		}

		// Token: 0x060009E6 RID: 2534 RVA: 0x0013F798 File Offset: 0x0013D998
		private void InitializeComponent()
		{
			this.components = new global::System.ComponentModel.Container();
			global::System.ComponentModel.ComponentResourceManager componentResourceManager = new global::System.ComponentModel.ComponentResourceManager(typeof(global::VNS.HIS.UI.THUOC.frm_NhaplydoHuy));
			this.panel1 = new global::System.Windows.Forms.Panel();
			this.lblTitle2 = new global::System.Windows.Forms.Label();
			this.lblTitle1 = new global::System.Windows.Forms.Label();
			this.panel2 = new global::System.Windows.Forms.Panel();
			this.cmdSave = new global::Janus.Windows.EditControls.UIButton();
			this.cmdClose = new global::Janus.Windows.EditControls.UIButton();
			this.vbLine1 = new global::VNS.UCs.VBLine();
			this.toolTip1 = new global::System.Windows.Forms.ToolTip(this.components);
			this.errorProvider1 = new global::System.Windows.Forms.ErrorProvider(this.components);
			this.lblName = new global::System.Windows.Forms.Label();
			this.txtDmucchung = new global::VNS.HIS.UCs.AutoCompleteTextbox_Danhmucchung();
			this.lblMsg = new global::System.Windows.Forms.Label();
			this.lblDate = new global::System.Windows.Forms.Label();
			this.dtNgaythuchien = new global::Janus.Windows.CalendarCombo.CalendarCombo();
			this.panel1.SuspendLayout();
			((global::System.ComponentModel.ISupportInitialize)this.errorProvider1).BeginInit();
			base.SuspendLayout();
			this.panel1.BorderStyle = global::System.Windows.Forms.BorderStyle.FixedSingle;
			this.panel1.Controls.Add(this.lblTitle2);
			this.panel1.Controls.Add(this.lblTitle1);
			this.panel1.Controls.Add(this.panel2);
			this.panel1.Dock = global::System.Windows.Forms.DockStyle.Top;
			this.panel1.Location = new global::System.Drawing.Point(0, 0);
			this.panel1.Name = "panel1";
			this.panel1.Size = new global::System.Drawing.Size(592, 63);
			this.panel1.TabIndex = 2;
			this.lblTitle2.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.lblTitle2.Location = new global::System.Drawing.Point(108, 33);
			this.lblTitle2.Name = "lblTitle2";
			this.lblTitle2.Size = new global::System.Drawing.Size(358, 21);
			this.lblTitle2.TabIndex = 542;
			this.lblTitle2.Text = "Nhập lý do hủy chốt thuốc trước khi thực hiện...";
			this.lblTitle2.TextAlign = global::System.Drawing.ContentAlignment.MiddleCenter;
			this.lblTitle1.Font = new global::System.Drawing.Font("Arial", 9.75f, global::System.Drawing.FontStyle.Bold, global::System.Drawing.GraphicsUnit.Point, 0);
			this.lblTitle1.Location = new global::System.Drawing.Point(108, 9);
			this.lblTitle1.Name = "lblTitle1";
			this.lblTitle1.Size = new global::System.Drawing.Size(358, 21);
			this.lblTitle1.TabIndex = 541;
			this.lblTitle1.Text = "Hủy chốt thuốc";
			this.lblTitle1.TextAlign = global::System.Drawing.ContentAlignment.MiddleCenter;
			this.panel2.BackgroundImage = (global::System.Drawing.Image)componentResourceManager.GetObject("panel2.BackgroundImage");
			this.panel2.BackgroundImageLayout = global::System.Windows.Forms.ImageLayout.Center;
			this.panel2.Dock = global::System.Windows.Forms.DockStyle.Left;
			this.panel2.Location = new global::System.Drawing.Point(0, 0);
			this.panel2.Name = "panel2";
			this.panel2.Size = new global::System.Drawing.Size(71, 61);
			this.panel2.TabIndex = 0;
			this.cmdSave.Anchor = (global::System.Windows.Forms.AnchorStyles.Bottom | global::System.Windows.Forms.AnchorStyles.Right);
			this.cmdSave.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.cmdSave.Image = (global::System.Drawing.Image)componentResourceManager.GetObject("cmdSave.Image");
			this.cmdSave.ImageSize = new global::System.Drawing.Size(20, 20);
			this.cmdSave.Location = new global::System.Drawing.Point(175, 220);
			this.cmdSave.Name = "cmdSave";
			this.cmdSave.Size = new global::System.Drawing.Size(114, 35);
			this.cmdSave.TabIndex = 6;
			this.cmdSave.Text = "Chấp nhận";
			this.cmdSave.ToolTipText = "Phím tắt Ctrl+S";
			this.cmdSave.VisualStyle = global::Janus.Windows.UI.VisualStyle.Office2007;
			this.cmdClose.Anchor = (global::System.Windows.Forms.AnchorStyles.Bottom | global::System.Windows.Forms.AnchorStyles.Right);
			this.cmdClose.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.cmdClose.Image = (global::System.Drawing.Image)componentResourceManager.GetObject("cmdClose.Image");
			this.cmdClose.ImageSize = new global::System.Drawing.Size(20, 20);
			this.cmdClose.Location = new global::System.Drawing.Point(306, 220);
			this.cmdClose.Name = "cmdClose";
			this.cmdClose.Size = new global::System.Drawing.Size(114, 35);
			this.cmdClose.TabIndex = 7;
			this.cmdClose.Text = "Hủy bỏ";
			this.cmdClose.ToolTipText = "Nhấn vào đây để thoát khỏi chức năng";
			this.cmdClose.VisualStyle = global::Janus.Windows.UI.VisualStyle.Office2007;
			this.vbLine1._FontColor = global::System.Drawing.Color.FromArgb(64, 64, 64);
			this.vbLine1.Anchor = (global::System.Windows.Forms.AnchorStyles.Bottom | global::System.Windows.Forms.AnchorStyles.Right);
			this.vbLine1.BackColor = global::System.Drawing.Color.Transparent;
			this.vbLine1.Font = new global::System.Drawing.Font("Microsoft Sans Serif", 9.75f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.vbLine1.FontText = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.vbLine1.ForeColor = global::System.Drawing.Color.FromArgb(64, 64, 64);
			this.vbLine1.Location = new global::System.Drawing.Point(2, 196);
			this.vbLine1.Margin = new global::System.Windows.Forms.Padding(4);
			this.vbLine1.Name = "vbLine1";
			this.vbLine1.Size = new global::System.Drawing.Size(583, 22);
			this.vbLine1.TabIndex = 9;
			this.vbLine1.TabStop = false;
			this.vbLine1.YourText = "Hành động";
			this.toolTip1.IsBalloon = true;
			this.toolTip1.ToolTipTitle = "Trợ giúp";
			this.errorProvider1.ContainerControl = this;
			this.lblName.BackColor = global::System.Drawing.Color.Transparent;
			this.lblName.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.lblName.ForeColor = global::System.Drawing.Color.Red;
			this.lblName.Location = new global::System.Drawing.Point(4, 118);
			this.lblName.Name = "lblName";
			this.lblName.Size = new global::System.Drawing.Size(122, 21);
			this.lblName.TabIndex = 540;
			this.lblName.Text = "Lý do hủy:";
			this.lblName.TextAlign = global::System.Drawing.ContentAlignment.MiddleRight;
			this.txtDmucchung._backcolor = global::System.Drawing.Color.FromArgb(192, 255, 255);
			this.txtDmucchung._Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Bold, global::System.Drawing.GraphicsUnit.Point, 0);
			this.txtDmucchung._TextAlign = global::System.Windows.Forms.HorizontalAlignment.Left;
			this.txtDmucchung.AutoCompleteList = null;
			this.txtDmucchung.BorderStyle = global::System.Windows.Forms.BorderStyle.FixedSingle;
			this.txtDmucchung.CaseSensitive = false;
			this.txtDmucchung.CompareNoID = true;
			this.txtDmucchung.DefaultCode = "-1";
			this.txtDmucchung.DefaultID = "-1";
			this.txtDmucchung.Drug_ID = null;
			this.txtDmucchung.ExtraWidth = 0;
			this.txtDmucchung.FillValueAfterSelect = false;
			this.txtDmucchung.Font = new global::System.Drawing.Font("Arial", 11.25f);
			this.txtDmucchung.LOAI_DANHMUC = "LYDOHUYCHOTTHUOC";
			this.txtDmucchung.Location = new global::System.Drawing.Point(132, 115);
			this.txtDmucchung.MaxHeight = -1;
			this.txtDmucchung.MinTypedCharacters = 2;
			this.txtDmucchung.MyCode = "-1";
			this.txtDmucchung.MyID = "-1";
			this.txtDmucchung.Name = "txtDmucchung";
			this.txtDmucchung.RaiseEvent = false;
			this.txtDmucchung.RaiseEventEnter = false;
			this.txtDmucchung.RaiseEventEnterWhenEmpty = false;
			this.txtDmucchung.SelectedIndex = -1;
			this.txtDmucchung.Size = new global::System.Drawing.Size(424, 25);
			this.txtDmucchung.splitChar = '@';
			this.txtDmucchung.splitCharIDAndCode = '#';
			this.txtDmucchung.TabIndex = 4;
			this.txtDmucchung.TakeCode = false;
			this.txtDmucchung.txtMyCode = null;
			this.txtDmucchung.txtMyCode_Edit = null;
			this.txtDmucchung.txtMyID = null;
			this.txtDmucchung.txtMyID_Edit = null;
			this.txtDmucchung.txtMyName = null;
			this.txtDmucchung.txtMyName_Edit = null;
			this.txtDmucchung.txtNext = null;
			this.lblMsg.Anchor = (global::System.Windows.Forms.AnchorStyles.Bottom | global::System.Windows.Forms.AnchorStyles.Right);
			this.lblMsg.BackColor = global::System.Drawing.Color.Transparent;
			this.lblMsg.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.lblMsg.Location = new global::System.Drawing.Point(-1, 165);
			this.lblMsg.Name = "lblMsg";
			this.lblMsg.Size = new global::System.Drawing.Size(580, 27);
			this.lblMsg.TabIndex = 545;
			this.lblMsg.TextAlign = global::System.Drawing.ContentAlignment.MiddleRight;
			this.lblDate.AutoSize = true;
			this.lblDate.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.lblDate.Location = new global::System.Drawing.Point(63, 92);
			this.lblDate.Name = "lblDate";
			this.lblDate.Size = new global::System.Drawing.Size(57, 15);
			this.lblDate.TabIndex = 547;
			this.lblDate.Text = "Ngày hủy";
			this.dtNgaythuchien.CustomFormat = "dd/MM/yyyy";
			this.dtNgaythuchien.DateFormat = global::Janus.Windows.CalendarCombo.DateFormat.Custom;
			this.dtNgaythuchien.DropDownCalendar.Name = "";
			this.dtNgaythuchien.DropDownCalendar.VisualStyle = global::Janus.Windows.CalendarCombo.VisualStyle.Office2003;
			this.dtNgaythuchien.Enabled = false;
			this.dtNgaythuchien.Font = new global::System.Drawing.Font("Arial", 11f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.dtNgaythuchien.Location = new global::System.Drawing.Point(132, 87);
			this.dtNgaythuchien.Name = "dtNgaythuchien";
			this.dtNgaythuchien.ShowUpDown = true;
			this.dtNgaythuchien.Size = new global::System.Drawing.Size(133, 24);
			this.dtNgaythuchien.TabIndex = 0;
			this.dtNgaythuchien.TabStop = false;
			this.dtNgaythuchien.VisualStyle = global::Janus.Windows.CalendarCombo.VisualStyle.Office2003;
			base.AutoScaleMode = global::System.Windows.Forms.AutoScaleMode.Inherit;
			base.ClientSize = new global::System.Drawing.Size(592, 266);
			base.Controls.Add(this.lblDate);
			base.Controls.Add(this.dtNgaythuchien);
			base.Controls.Add(this.lblMsg);
			base.Controls.Add(this.txtDmucchung);
			base.Controls.Add(this.lblName);
			base.Controls.Add(this.cmdClose);
			base.Controls.Add(this.cmdSave);
			base.Controls.Add(this.panel1);
			base.Controls.Add(this.vbLine1);
			base.FormBorderStyle = global::System.Windows.Forms.FormBorderStyle.FixedSingle;
			base.KeyPreview = true;
			base.MaximizeBox = false;
			base.MinimizeBox = false;
			base.Name = "frm_NhaplydoHuy";
			base.ShowIcon = false;
			base.StartPosition = global::System.Windows.Forms.FormStartPosition.CenterScreen;
			this.Text = "Hủy chốt thuốc";
			this.panel1.ResumeLayout(false);
			((global::System.ComponentModel.ISupportInitialize)this.errorProvider1).EndInit();
			base.ResumeLayout(false);
			base.PerformLayout();
		}

		// Token: 0x040011F7 RID: 4599
		private global::System.ComponentModel.IContainer components = null;

		// Token: 0x040011F8 RID: 4600
		private global::System.Windows.Forms.Panel panel1;

		// Token: 0x040011F9 RID: 4601
		private global::System.Windows.Forms.Panel panel2;

		// Token: 0x040011FA RID: 4602
		private global::Janus.Windows.EditControls.UIButton cmdSave;

		// Token: 0x040011FB RID: 4603
		private global::Janus.Windows.EditControls.UIButton cmdClose;

		// Token: 0x040011FC RID: 4604
		private global::VNS.UCs.VBLine vbLine1;

		// Token: 0x040011FD RID: 4605
		private global::System.Windows.Forms.Label lblTitle2;

		// Token: 0x040011FE RID: 4606
		private global::System.Windows.Forms.Label lblTitle1;

		// Token: 0x040011FF RID: 4607
		private global::System.Windows.Forms.ToolTip toolTip1;

		// Token: 0x04001200 RID: 4608
		private global::System.Windows.Forms.ErrorProvider errorProvider1;

		// Token: 0x04001201 RID: 4609
		private global::System.Windows.Forms.Label lblName;

		// Token: 0x04001202 RID: 4610
		private global::VNS.HIS.UCs.AutoCompleteTextbox_Danhmucchung txtDmucchung;

		// Token: 0x04001203 RID: 4611
		private global::System.Windows.Forms.Label lblMsg;

		// Token: 0x04001204 RID: 4612
		private global::System.Windows.Forms.Label lblDate;

		// Token: 0x04001205 RID: 4613
		private global::Janus.Windows.CalendarCombo.CalendarCombo dtNgaythuchien;
	}
}
