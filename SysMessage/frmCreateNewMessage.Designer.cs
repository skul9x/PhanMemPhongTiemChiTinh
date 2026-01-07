namespace VietBa.HISLink.CommonLibrary
{
	// Token: 0x02000002 RID: 2
	public partial class frmCreateNewMessage : global::System.Windows.Forms.Form
	{
		// Token: 0x06000001 RID: 1 RVA: 0x00002050 File Offset: 0x00000250
		protected override void Dispose(bool disposing)
		{
			if (disposing && this.components != null)
			{
				this.components.Dispose();
			}
			base.Dispose(disposing);
		}

		// Token: 0x06000002 RID: 2 RVA: 0x00002088 File Offset: 0x00000288
		private void InitializeComponent()
		{
			this.components = new global::System.ComponentModel.Container();
			global::System.ComponentModel.ComponentResourceManager componentResourceManager = new global::System.ComponentModel.ComponentResourceManager(typeof(global::VietBa.HISLink.CommonLibrary.frmCreateNewMessage));
			this.TabControl1 = new global::System.Windows.Forms.TabControl();
			this.TabPage1 = new global::System.Windows.Forms.TabPage();
			this.GroupBox2 = new global::System.Windows.Forms.GroupBox();
			this.cboActType = new global::System.Windows.Forms.ComboBox();
			this.label9 = new global::System.Windows.Forms.Label();
			this.txtDesc = new global::System.Windows.Forms.TextBox();
			this.Label8 = new global::System.Windows.Forms.Label();
			this.cboSubsystem = new global::System.Windows.Forms.ComboBox();
			this.Label7 = new global::System.Windows.Forms.Label();
			this.cboMsgType = new global::System.Windows.Forms.ComboBox();
			this.Label6 = new global::System.Windows.Forms.Label();
			this.txtEnTitle = new global::System.Windows.Forms.TextBox();
			this.Label5 = new global::System.Windows.Forms.Label();
			this.txtVnTitle = new global::System.Windows.Forms.TextBox();
			this.Label4 = new global::System.Windows.Forms.Label();
			this.txtEnContent = new global::System.Windows.Forms.TextBox();
			this.Label3 = new global::System.Windows.Forms.Label();
			this.txtVnContent = new global::System.Windows.Forms.TextBox();
			this.Label1 = new global::System.Windows.Forms.Label();
			this.txtCode = new global::System.Windows.Forms.TextBox();
			this.Label2 = new global::System.Windows.Forms.Label();
			this.errorProvider1 = new global::System.Windows.Forms.ErrorProvider(this.components);
			this.cmdClose = new global::System.Windows.Forms.Button();
			this.cmdSave = new global::System.Windows.Forms.Button();
			this.TabControl1.SuspendLayout();
			this.TabPage1.SuspendLayout();
			this.GroupBox2.SuspendLayout();
			((global::System.ComponentModel.ISupportInitialize)this.errorProvider1).BeginInit();
			base.SuspendLayout();
			this.TabControl1.Anchor = (global::System.Windows.Forms.AnchorStyles.Top | global::System.Windows.Forms.AnchorStyles.Bottom | global::System.Windows.Forms.AnchorStyles.Left | global::System.Windows.Forms.AnchorStyles.Right);
			this.TabControl1.Controls.Add(this.TabPage1);
			this.TabControl1.Location = new global::System.Drawing.Point(4, 6);
			this.TabControl1.Name = "TabControl1";
			this.TabControl1.SelectedIndex = 0;
			this.TabControl1.Size = new global::System.Drawing.Size(568, 364);
			this.TabControl1.TabIndex = 0;
			this.TabControl1.TabStop = false;
			this.TabPage1.Controls.Add(this.GroupBox2);
			this.TabPage1.Location = new global::System.Drawing.Point(4, 22);
			this.TabPage1.Name = "TabPage1";
			this.TabPage1.Padding = new global::System.Windows.Forms.Padding(3);
			this.TabPage1.Size = new global::System.Drawing.Size(560, 338);
			this.TabPage1.TabIndex = 0;
			this.TabPage1.Text = "Message Information";
			this.TabPage1.UseVisualStyleBackColor = true;
			this.GroupBox2.Anchor = (global::System.Windows.Forms.AnchorStyles.Top | global::System.Windows.Forms.AnchorStyles.Left | global::System.Windows.Forms.AnchorStyles.Right);
			this.GroupBox2.Controls.Add(this.cboActType);
			this.GroupBox2.Controls.Add(this.label9);
			this.GroupBox2.Controls.Add(this.txtDesc);
			this.GroupBox2.Controls.Add(this.Label8);
			this.GroupBox2.Controls.Add(this.cboSubsystem);
			this.GroupBox2.Controls.Add(this.Label7);
			this.GroupBox2.Controls.Add(this.cboMsgType);
			this.GroupBox2.Controls.Add(this.Label6);
			this.GroupBox2.Controls.Add(this.txtEnTitle);
			this.GroupBox2.Controls.Add(this.Label5);
			this.GroupBox2.Controls.Add(this.txtVnTitle);
			this.GroupBox2.Controls.Add(this.Label4);
			this.GroupBox2.Controls.Add(this.txtEnContent);
			this.GroupBox2.Controls.Add(this.Label3);
			this.GroupBox2.Controls.Add(this.txtVnContent);
			this.GroupBox2.Controls.Add(this.Label1);
			this.GroupBox2.Controls.Add(this.txtCode);
			this.GroupBox2.Controls.Add(this.Label2);
			this.GroupBox2.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.GroupBox2.Location = new global::System.Drawing.Point(7, 18);
			this.GroupBox2.Name = "GroupBox2";
			this.GroupBox2.Size = new global::System.Drawing.Size(547, 314);
			this.GroupBox2.TabIndex = 0;
			this.GroupBox2.TabStop = false;
			this.GroupBox2.Text = "Message Information";
			this.cboActType.DropDownStyle = global::System.Windows.Forms.ComboBoxStyle.DropDownList;
			this.cboActType.FormattingEnabled = true;
			this.cboActType.Items.AddRange(new object[]
			{
				"Thêm mới-INSERT",
				"Cập nhật-UPDATE",
				"Xóa-DELETE",
				"Lấy dữ liệu-SELECT"
			});
			this.cboActType.Location = new global::System.Drawing.Point(107, 182);
			this.cboActType.Name = "cboActType";
			this.cboActType.Size = new global::System.Drawing.Size(233, 23);
			this.cboActType.TabIndex = 6;
			this.label9.AutoSize = true;
			this.label9.Location = new global::System.Drawing.Point(12, 185);
			this.label9.Name = "label9";
			this.label9.Size = new global::System.Drawing.Size(72, 15);
			this.label9.TabIndex = 19;
			this.label9.Text = "Action.Type:";
			this.txtDesc.Location = new global::System.Drawing.Point(107, 240);
			this.txtDesc.MaxLength = 100;
			this.txtDesc.Multiline = true;
			this.txtDesc.Name = "txtDesc";
			this.txtDesc.ScrollBars = global::System.Windows.Forms.ScrollBars.Vertical;
			this.txtDesc.Size = new global::System.Drawing.Size(413, 46);
			this.txtDesc.TabIndex = 8;
			this.Label8.AutoSize = true;
			this.Label8.Location = new global::System.Drawing.Point(12, 243);
			this.Label8.Name = "Label8";
			this.Label8.Size = new global::System.Drawing.Size(39, 15);
			this.Label8.TabIndex = 17;
			this.Label8.Text = "Desc:";
			this.cboSubsystem.DropDownStyle = global::System.Windows.Forms.ComboBoxStyle.DropDownList;
			this.cboSubsystem.FormattingEnabled = true;
			this.cboSubsystem.Location = new global::System.Drawing.Point(107, 211);
			this.cboSubsystem.Name = "cboSubsystem";
			this.cboSubsystem.Size = new global::System.Drawing.Size(233, 23);
			this.cboSubsystem.TabIndex = 7;
			this.Label7.AutoSize = true;
			this.Label7.Location = new global::System.Drawing.Point(12, 214);
			this.Label7.Name = "Label7";
			this.Label7.Size = new global::System.Drawing.Size(72, 15);
			this.Label7.TabIndex = 15;
			this.Label7.Text = "Subsystem:";
			this.cboMsgType.DropDownStyle = global::System.Windows.Forms.ComboBoxStyle.DropDownList;
			this.cboMsgType.FormattingEnabled = true;
			this.cboMsgType.Items.AddRange(new object[]
			{
				"Thông báo-Information",
				"Cảnh báo-Warning",
				"Câu hỏi-YesNo",
				"Câu hỏi-OKCancel",
				"Lỗi-Error"
			});
			this.cboMsgType.Location = new global::System.Drawing.Point(107, 153);
			this.cboMsgType.Name = "cboMsgType";
			this.cboMsgType.Size = new global::System.Drawing.Size(233, 23);
			this.cboMsgType.TabIndex = 5;
			this.Label6.AutoSize = true;
			this.Label6.Location = new global::System.Drawing.Point(12, 156);
			this.Label6.Name = "Label6";
			this.Label6.Size = new global::System.Drawing.Size(62, 15);
			this.Label6.TabIndex = 13;
			this.Label6.Text = "Msg.Type:";
			this.txtEnTitle.Location = new global::System.Drawing.Point(107, 126);
			this.txtEnTitle.MaxLength = 100;
			this.txtEnTitle.Name = "txtEnTitle";
			this.txtEnTitle.Size = new global::System.Drawing.Size(413, 21);
			this.txtEnTitle.TabIndex = 4;
			this.Label5.AutoSize = true;
			this.Label5.Location = new global::System.Drawing.Point(12, 129);
			this.Label5.Name = "Label5";
			this.Label5.Size = new global::System.Drawing.Size(74, 15);
			this.Label5.TabIndex = 11;
			this.Label5.Text = "Msg.EnTitle:";
			this.txtVnTitle.Location = new global::System.Drawing.Point(107, 100);
			this.txtVnTitle.MaxLength = 100;
			this.txtVnTitle.Name = "txtVnTitle";
			this.txtVnTitle.Size = new global::System.Drawing.Size(413, 21);
			this.txtVnTitle.TabIndex = 3;
			this.Label4.AutoSize = true;
			this.Label4.Location = new global::System.Drawing.Point(11, 103);
			this.Label4.Name = "Label4";
			this.Label4.Size = new global::System.Drawing.Size(73, 15);
			this.Label4.TabIndex = 9;
			this.Label4.Text = "Msg.VnTitle:";
			this.txtEnContent.Location = new global::System.Drawing.Point(107, 73);
			this.txtEnContent.MaxLength = 100;
			this.txtEnContent.Name = "txtEnContent";
			this.txtEnContent.Size = new global::System.Drawing.Size(413, 21);
			this.txtEnContent.TabIndex = 2;
			this.Label3.AutoSize = true;
			this.Label3.Location = new global::System.Drawing.Point(11, 76);
			this.Label3.Name = "Label3";
			this.Label3.Size = new global::System.Drawing.Size(94, 15);
			this.Label3.TabIndex = 7;
			this.Label3.Text = "Msg.EnContent:";
			this.txtVnContent.Location = new global::System.Drawing.Point(107, 46);
			this.txtVnContent.MaxLength = 100;
			this.txtVnContent.Name = "txtVnContent";
			this.txtVnContent.Size = new global::System.Drawing.Size(413, 21);
			this.txtVnContent.TabIndex = 1;
			this.Label1.AutoSize = true;
			this.Label1.Location = new global::System.Drawing.Point(11, 49);
			this.Label1.Name = "Label1";
			this.Label1.Size = new global::System.Drawing.Size(93, 15);
			this.Label1.TabIndex = 5;
			this.Label1.Text = "Msg.VnContent:";
			this.txtCode.Location = new global::System.Drawing.Point(107, 19);
			this.txtCode.MaxLength = 100;
			this.txtCode.Name = "txtCode";
			this.txtCode.Size = new global::System.Drawing.Size(233, 21);
			this.txtCode.TabIndex = 0;
			this.Label2.AutoSize = true;
			this.Label2.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Bold, global::System.Drawing.GraphicsUnit.Point, 0);
			this.Label2.Location = new global::System.Drawing.Point(11, 22);
			this.Label2.Name = "Label2";
			this.Label2.Size = new global::System.Drawing.Size(66, 15);
			this.Label2.TabIndex = 3;
			this.Label2.Text = "Msg.Code:";
			this.errorProvider1.ContainerControl = this;
			this.cmdClose.Anchor = (global::System.Windows.Forms.AnchorStyles.Bottom | global::System.Windows.Forms.AnchorStyles.Right);
			this.cmdClose.Image = (global::System.Drawing.Image)componentResourceManager.GetObject("cmdClose.Image");
			this.cmdClose.ImageAlign = global::System.Drawing.ContentAlignment.MiddleLeft;
			this.cmdClose.Location = new global::System.Drawing.Point(479, 376);
			this.cmdClose.Name = "cmdClose";
			this.cmdClose.Size = new global::System.Drawing.Size(82, 26);
			this.cmdClose.TabIndex = 12;
			this.cmdClose.Text = "Thoát";
			this.cmdClose.UseVisualStyleBackColor = true;
			this.cmdSave.Anchor = (global::System.Windows.Forms.AnchorStyles.Bottom | global::System.Windows.Forms.AnchorStyles.Right);
			this.cmdSave.Image = (global::System.Drawing.Image)componentResourceManager.GetObject("cmdSave.Image");
			this.cmdSave.ImageAlign = global::System.Drawing.ContentAlignment.MiddleLeft;
			this.cmdSave.Location = new global::System.Drawing.Point(391, 376);
			this.cmdSave.Name = "cmdSave";
			this.cmdSave.Size = new global::System.Drawing.Size(82, 26);
			this.cmdSave.TabIndex = 11;
			this.cmdSave.Text = "Ghi";
			this.cmdSave.UseVisualStyleBackColor = true;
			base.AutoScaleDimensions = new global::System.Drawing.SizeF(6f, 13f);
			base.AutoScaleMode = global::System.Windows.Forms.AutoScaleMode.Font;
			base.ClientSize = new global::System.Drawing.Size(576, 417);
			base.Controls.Add(this.cmdClose);
			base.Controls.Add(this.cmdSave);
			base.Controls.Add(this.TabControl1);
			base.FormBorderStyle = global::System.Windows.Forms.FormBorderStyle.FixedSingle;
			base.MaximizeBox = false;
			base.MinimizeBox = false;
			base.Name = "frmCreateNewMessage";
			base.ShowIcon = false;
			base.ShowInTaskbar = false;
			base.StartPosition = global::System.Windows.Forms.FormStartPosition.CenterScreen;
			this.Text = "Create New Message";
			this.TabControl1.ResumeLayout(false);
			this.TabPage1.ResumeLayout(false);
			this.GroupBox2.ResumeLayout(false);
			this.GroupBox2.PerformLayout();
			((global::System.ComponentModel.ISupportInitialize)this.errorProvider1).EndInit();
			base.ResumeLayout(false);
		}

		// Token: 0x04000001 RID: 1
		private global::System.ComponentModel.IContainer components = null;

		// Token: 0x04000002 RID: 2
		internal global::System.Windows.Forms.TabControl TabControl1;

		// Token: 0x04000003 RID: 3
		internal global::System.Windows.Forms.TabPage TabPage1;

		// Token: 0x04000004 RID: 4
		internal global::System.Windows.Forms.GroupBox GroupBox2;

		// Token: 0x04000005 RID: 5
		internal global::System.Windows.Forms.TextBox txtDesc;

		// Token: 0x04000006 RID: 6
		internal global::System.Windows.Forms.Label Label8;

		// Token: 0x04000007 RID: 7
		internal global::System.Windows.Forms.ComboBox cboSubsystem;

		// Token: 0x04000008 RID: 8
		internal global::System.Windows.Forms.Label Label7;

		// Token: 0x04000009 RID: 9
		internal global::System.Windows.Forms.ComboBox cboMsgType;

		// Token: 0x0400000A RID: 10
		internal global::System.Windows.Forms.Label Label6;

		// Token: 0x0400000B RID: 11
		internal global::System.Windows.Forms.TextBox txtEnTitle;

		// Token: 0x0400000C RID: 12
		internal global::System.Windows.Forms.Label Label5;

		// Token: 0x0400000D RID: 13
		internal global::System.Windows.Forms.TextBox txtVnTitle;

		// Token: 0x0400000E RID: 14
		internal global::System.Windows.Forms.Label Label4;

		// Token: 0x0400000F RID: 15
		internal global::System.Windows.Forms.TextBox txtEnContent;

		// Token: 0x04000010 RID: 16
		internal global::System.Windows.Forms.Label Label3;

		// Token: 0x04000011 RID: 17
		internal global::System.Windows.Forms.TextBox txtVnContent;

		// Token: 0x04000012 RID: 18
		internal global::System.Windows.Forms.Label Label1;

		// Token: 0x04000013 RID: 19
		internal global::System.Windows.Forms.TextBox txtCode;

		// Token: 0x04000014 RID: 20
		internal global::System.Windows.Forms.Label Label2;

		// Token: 0x04000015 RID: 21
		internal global::System.Windows.Forms.ComboBox cboActType;

		// Token: 0x04000016 RID: 22
		internal global::System.Windows.Forms.Label label9;

		// Token: 0x04000017 RID: 23
		private global::System.Windows.Forms.ErrorProvider errorProvider1;

		// Token: 0x04000018 RID: 24
		internal global::System.Windows.Forms.Button cmdClose;

		// Token: 0x04000019 RID: 25
		internal global::System.Windows.Forms.Button cmdSave;
	}
}
