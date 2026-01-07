namespace VietBaIT.HISLink.SystemManagement
{
	// Token: 0x0200002C RID: 44
	[global::Microsoft.VisualBasic.CompilerServices.DesignerGenerated]
	public partial class InsertGroup : global::System.Windows.Forms.Form
	{
		// Token: 0x060009A2 RID: 2466 RVA: 0x000758E8 File Offset: 0x00073CE8
		[global::System.Diagnostics.DebuggerNonUserCode]
		protected override void Dispose(bool disposing)
		{
			bool flag = disposing && this.components != null;
			if (flag)
			{
				this.components.Dispose();
			}
			base.Dispose(disposing);
		}

		// Token: 0x060009A3 RID: 2467 RVA: 0x00075920 File Offset: 0x00073D20
		[global::System.Diagnostics.DebuggerStepThrough]
		private void InitializeComponent()
		{
			global::System.ComponentModel.ComponentResourceManager resources = new global::System.ComponentModel.ComponentResourceManager(typeof(global::VietBaIT.HISLink.SystemManagement.InsertGroup));
			this.Label1 = new global::System.Windows.Forms.Label();
			this.txtGroupName = new global::System.Windows.Forms.TextBox();
			this.lstMemberList = new global::System.Windows.Forms.ListBox();
			this.cmdAddMember = new global::System.Windows.Forms.Button();
			this.Label2 = new global::System.Windows.Forms.Label();
			this.txtDesc = new global::System.Windows.Forms.TextBox();
			this.Label3 = new global::System.Windows.Forms.Label();
			this.cmdRemoveMember = new global::System.Windows.Forms.Button();
			this.cmdCreate = new global::System.Windows.Forms.Button();
			this.GroupBox1 = new global::System.Windows.Forms.GroupBox();
			this.chkFullAuthority = new global::System.Windows.Forms.CheckBox();
			this.GroupBox4 = new global::System.Windows.Forms.GroupBox();
			this.PictureBox1 = new global::System.Windows.Forms.PictureBox();
			this.Label4 = new global::System.Windows.Forms.Label();
			this.cmdClose = new global::System.Windows.Forms.Button();
			((global::System.ComponentModel.ISupportInitialize)this.PictureBox1).BeginInit();
			this.SuspendLayout();
			this.Label1.AutoSize = true;
			this.Label1.Font = new global::System.Drawing.Font("Arial", 8.25f, global::System.Drawing.FontStyle.Bold, global::System.Drawing.GraphicsUnit.Point, 0);
			global::System.Windows.Forms.Control label = this.Label1;
			global::System.Drawing.Point location = new global::System.Drawing.Point(11, 62);
			label.Location = location;
			this.Label1.Name = "Label1";
			global::System.Windows.Forms.Control label2 = this.Label1;
			global::System.Drawing.Size size = new global::System.Drawing.Size(75, 14);
			label2.Size = size;
			this.Label1.TabIndex = 0;
			this.Label1.Text = "Group Name";
			this.txtGroupName.Anchor = (global::System.Windows.Forms.AnchorStyles.Top | global::System.Windows.Forms.AnchorStyles.Left | global::System.Windows.Forms.AnchorStyles.Right);
			global::System.Windows.Forms.Control txtGroupName = this.txtGroupName;
			location = new global::System.Drawing.Point(84, 59);
			txtGroupName.Location = location;
			this.txtGroupName.Name = "txtGroupName";
			global::System.Windows.Forms.Control txtGroupName2 = this.txtGroupName;
			size = new global::System.Drawing.Size(278, 20);
			txtGroupName2.Size = size;
			this.txtGroupName.TabIndex = 1;
			this.lstMemberList.Anchor = (global::System.Windows.Forms.AnchorStyles.Top | global::System.Windows.Forms.AnchorStyles.Bottom | global::System.Windows.Forms.AnchorStyles.Left | global::System.Windows.Forms.AnchorStyles.Right);
			this.lstMemberList.FormattingEnabled = true;
			global::System.Windows.Forms.Control lstMemberList = this.lstMemberList;
			location = new global::System.Drawing.Point(84, 105);
			lstMemberList.Location = location;
			this.lstMemberList.Name = "lstMemberList";
			this.lstMemberList.SelectionMode = global::System.Windows.Forms.SelectionMode.MultiExtended;
			global::System.Windows.Forms.Control lstMemberList2 = this.lstMemberList;
			size = new global::System.Drawing.Size(377, 173);
			lstMemberList2.Size = size;
			this.lstMemberList.Sorted = true;
			this.lstMemberList.TabIndex = 2;
			this.cmdAddMember.Anchor = (global::System.Windows.Forms.AnchorStyles.Bottom | global::System.Windows.Forms.AnchorStyles.Left);
			this.cmdAddMember.Image = (global::System.Drawing.Image)resources.GetObject("cmdAddMember.Image");
			this.cmdAddMember.ImageAlign = global::System.Drawing.ContentAlignment.MiddleLeft;
			global::System.Windows.Forms.Control cmdAddMember = this.cmdAddMember;
			location = new global::System.Drawing.Point(83, 284);
			cmdAddMember.Location = location;
			this.cmdAddMember.Name = "cmdAddMember";
			global::System.Windows.Forms.Control cmdAddMember2 = this.cmdAddMember;
			size = new global::System.Drawing.Size(80, 27);
			cmdAddMember2.Size = size;
			this.cmdAddMember.TabIndex = 5;
			this.cmdAddMember.Text = "Add";
			this.cmdAddMember.UseVisualStyleBackColor = true;
			this.Label2.AutoSize = true;
			this.Label2.Font = new global::System.Drawing.Font("Arial", 8.25f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			global::System.Windows.Forms.Control label3 = this.Label2;
			location = new global::System.Drawing.Point(11, 84);
			label3.Location = location;
			this.Label2.Name = "Label2";
			global::System.Windows.Forms.Control label4 = this.Label2;
			size = new global::System.Drawing.Size(32, 14);
			label4.Size = size;
			this.Label2.TabIndex = 4;
			this.Label2.Text = "Desc";
			this.txtDesc.Anchor = (global::System.Windows.Forms.AnchorStyles.Top | global::System.Windows.Forms.AnchorStyles.Left | global::System.Windows.Forms.AnchorStyles.Right);
			global::System.Windows.Forms.Control txtDesc = this.txtDesc;
			location = new global::System.Drawing.Point(84, 81);
			txtDesc.Location = location;
			this.txtDesc.Name = "txtDesc";
			global::System.Windows.Forms.Control txtDesc2 = this.txtDesc;
			size = new global::System.Drawing.Size(278, 20);
			txtDesc2.Size = size;
			this.txtDesc.TabIndex = 3;
			this.Label3.AutoSize = true;
			this.Label3.Font = new global::System.Drawing.Font("Arial", 8.25f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			global::System.Windows.Forms.Control label5 = this.Label3;
			location = new global::System.Drawing.Point(11, 106);
			label5.Location = location;
			this.Label3.Name = "Label3";
			global::System.Windows.Forms.Control label6 = this.Label3;
			size = new global::System.Drawing.Size(51, 14);
			label6.Size = size;
			this.Label3.TabIndex = 6;
			this.Label3.Text = "Members";
			this.cmdRemoveMember.Anchor = (global::System.Windows.Forms.AnchorStyles.Bottom | global::System.Windows.Forms.AnchorStyles.Left);
			this.cmdRemoveMember.Image = (global::System.Drawing.Image)resources.GetObject("cmdRemoveMember.Image");
			this.cmdRemoveMember.ImageAlign = global::System.Drawing.ContentAlignment.MiddleLeft;
			global::System.Windows.Forms.Control cmdRemoveMember = this.cmdRemoveMember;
			location = new global::System.Drawing.Point(169, 284);
			cmdRemoveMember.Location = location;
			this.cmdRemoveMember.Name = "cmdRemoveMember";
			global::System.Windows.Forms.Control cmdRemoveMember2 = this.cmdRemoveMember;
			size = new global::System.Drawing.Size(80, 27);
			cmdRemoveMember2.Size = size;
			this.cmdRemoveMember.TabIndex = 7;
			this.cmdRemoveMember.Text = "Remove";
			this.cmdRemoveMember.UseVisualStyleBackColor = true;
			this.cmdCreate.Anchor = (global::System.Windows.Forms.AnchorStyles.Bottom | global::System.Windows.Forms.AnchorStyles.Right);
			this.cmdCreate.Image = (global::System.Drawing.Image)resources.GetObject("cmdCreate.Image");
			this.cmdCreate.ImageAlign = global::System.Drawing.ContentAlignment.MiddleLeft;
			global::System.Windows.Forms.Control cmdCreate = this.cmdCreate;
			location = new global::System.Drawing.Point(288, 341);
			cmdCreate.Location = location;
			this.cmdCreate.Name = "cmdCreate";
			global::System.Windows.Forms.Control cmdCreate2 = this.cmdCreate;
			size = new global::System.Drawing.Size(82, 27);
			cmdCreate2.Size = size;
			this.cmdCreate.TabIndex = 4;
			this.cmdCreate.Text = "Create";
			this.cmdCreate.UseVisualStyleBackColor = true;
			this.GroupBox1.Anchor = (global::System.Windows.Forms.AnchorStyles.Bottom | global::System.Windows.Forms.AnchorStyles.Left | global::System.Windows.Forms.AnchorStyles.Right);
			global::System.Windows.Forms.Control groupBox = this.GroupBox1;
			location = new global::System.Drawing.Point(4, 322);
			groupBox.Location = location;
			this.GroupBox1.Name = "GroupBox1";
			global::System.Windows.Forms.Control groupBox2 = this.GroupBox1;
			size = new global::System.Drawing.Size(462, 2);
			groupBox2.Size = size;
			this.GroupBox1.TabIndex = 10;
			this.GroupBox1.TabStop = false;
			this.chkFullAuthority.Anchor = (global::System.Windows.Forms.AnchorStyles.Top | global::System.Windows.Forms.AnchorStyles.Right);
			this.chkFullAuthority.AutoSize = true;
			this.chkFullAuthority.Font = new global::System.Drawing.Font("Arial", 8.25f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			global::System.Windows.Forms.Control chkFullAuthority = this.chkFullAuthority;
			location = new global::System.Drawing.Point(366, 61);
			chkFullAuthority.Location = location;
			this.chkFullAuthority.Name = "chkFullAuthority";
			global::System.Windows.Forms.Control chkFullAuthority2 = this.chkFullAuthority;
			size = new global::System.Drawing.Size(95, 18);
			chkFullAuthority2.Size = size;
			this.chkFullAuthority.TabIndex = 2;
			this.chkFullAuthority.Text = "Full Authority?";
			this.chkFullAuthority.UseVisualStyleBackColor = true;
			this.GroupBox4.Anchor = (global::System.Windows.Forms.AnchorStyles.Top | global::System.Windows.Forms.AnchorStyles.Left | global::System.Windows.Forms.AnchorStyles.Right);
			global::System.Windows.Forms.Control groupBox3 = this.GroupBox4;
			location = new global::System.Drawing.Point(5, 54);
			groupBox3.Location = location;
			this.GroupBox4.Name = "GroupBox4";
			global::System.Windows.Forms.Control groupBox4 = this.GroupBox4;
			size = new global::System.Drawing.Size(462, 2);
			groupBox4.Size = size;
			this.GroupBox4.TabIndex = 12;
			this.GroupBox4.TabStop = false;
			this.PictureBox1.BackColor = global::System.Drawing.SystemColors.Control;
			this.PictureBox1.Image = (global::System.Drawing.Image)resources.GetObject("PictureBox1.Image");
			global::System.Windows.Forms.Control pictureBox = this.PictureBox1;
			location = new global::System.Drawing.Point(6, 1);
			pictureBox.Location = location;
			this.PictureBox1.Name = "PictureBox1";
			global::System.Windows.Forms.Control pictureBox2 = this.PictureBox1;
			size = new global::System.Drawing.Size(57, 50);
			pictureBox2.Size = size;
			this.PictureBox1.TabIndex = 13;
			this.PictureBox1.TabStop = false;
			this.Label4.BackColor = global::System.Drawing.SystemColors.Control;
			this.Label4.Font = new global::System.Drawing.Font("Arial", 8.25f, global::System.Drawing.FontStyle.Bold, global::System.Drawing.GraphicsUnit.Point, 0);
			this.Label4.ForeColor = global::System.Drawing.Color.Black;
			global::System.Windows.Forms.Control label7 = this.Label4;
			location = new global::System.Drawing.Point(67, 13);
			label7.Location = location;
			this.Label4.Name = "Label4";
			global::System.Windows.Forms.Control label8 = this.Label4;
			size = new global::System.Drawing.Size(128, 23);
			label8.Size = size;
			this.Label4.TabIndex = 14;
			this.Label4.Text = "NHÓM NGƯỜI DÙNG";
			this.Label4.TextAlign = global::System.Drawing.ContentAlignment.MiddleLeft;
			this.cmdClose.Anchor = (global::System.Windows.Forms.AnchorStyles.Bottom | global::System.Windows.Forms.AnchorStyles.Right);
			this.cmdClose.Image = (global::System.Drawing.Image)resources.GetObject("cmdClose.Image");
			this.cmdClose.ImageAlign = global::System.Drawing.ContentAlignment.MiddleLeft;
			global::System.Windows.Forms.Control cmdClose = this.cmdClose;
			location = new global::System.Drawing.Point(378, 341);
			cmdClose.Location = location;
			this.cmdClose.Name = "cmdClose";
			global::System.Windows.Forms.Control cmdClose2 = this.cmdClose;
			size = new global::System.Drawing.Size(82, 27);
			cmdClose2.Size = size;
			this.cmdClose.TabIndex = 9;
			this.cmdClose.Text = "Cancel";
			this.cmdClose.UseVisualStyleBackColor = true;
			global::System.Drawing.SizeF autoScaleDimensions = new global::System.Drawing.SizeF(6f, 13f);
			this.AutoScaleDimensions = autoScaleDimensions;
			this.AutoScaleMode = global::System.Windows.Forms.AutoScaleMode.Font;
			size = new global::System.Drawing.Size(473, 383);
			this.ClientSize = size;
			this.Controls.Add(this.Label4);
			this.Controls.Add(this.PictureBox1);
			this.Controls.Add(this.GroupBox4);
			this.Controls.Add(this.chkFullAuthority);
			this.Controls.Add(this.GroupBox1);
			this.Controls.Add(this.cmdClose);
			this.Controls.Add(this.cmdCreate);
			this.Controls.Add(this.cmdRemoveMember);
			this.Controls.Add(this.Label3);
			this.Controls.Add(this.txtDesc);
			this.Controls.Add(this.Label2);
			this.Controls.Add(this.cmdAddMember);
			this.Controls.Add(this.lstMemberList);
			this.Controls.Add(this.txtGroupName);
			this.Controls.Add(this.Label1);
			this.FormBorderStyle = global::System.Windows.Forms.FormBorderStyle.FixedSingle;
			this.KeyPreview = true;
			this.MaximizeBox = false;
			this.MinimizeBox = false;
			this.Name = "InsertGroup";
			this.ShowIcon = false;
			this.StartPosition = global::System.Windows.Forms.FormStartPosition.CenterScreen;
			this.Text = "New Group";
			((global::System.ComponentModel.ISupportInitialize)this.PictureBox1).EndInit();
			this.ResumeLayout(false);
			this.PerformLayout();
		}

		// Token: 0x04000436 RID: 1078
		private global::System.ComponentModel.IContainer components;
	}
}
