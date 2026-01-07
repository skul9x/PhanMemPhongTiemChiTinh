namespace xvhrk
{
	// Token: 0x0200001A RID: 26
	[global::Microsoft.VisualBasic.CompilerServices.DesignerGenerated]
	public partial class VBRegister : global::System.Windows.Forms.Form
	{
		// Token: 0x06000160 RID: 352 RVA: 0x0001D688 File Offset: 0x0001BA88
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

		// Token: 0x06000161 RID: 353 RVA: 0x0001D6C0 File Offset: 0x0001BAC0
		[global::System.Diagnostics.DebuggerStepThrough]
		private void InitializeComponent()
		{
			this.components = new global::System.ComponentModel.Container();
			global::System.ComponentModel.ComponentResourceManager componentResourceManager = new global::System.ComponentModel.ComponentResourceManager(typeof(global::xvhrk.VBRegister));
			this.txtKey = new global::System.Windows.Forms.TextBox();
			this.Label1 = new global::System.Windows.Forms.Label();
			this.cmdRegister = new global::System.Windows.Forms.Button();
			this.cmdClose = new global::System.Windows.Forms.Button();
			this.lnkGenKey = new global::System.Windows.Forms.LinkLabel();
			this.ToolTip1 = new global::System.Windows.Forms.ToolTip(this.components);
			this.txtExpValue = new global::System.Windows.Forms.TextBox();
			this.Label2 = new global::System.Windows.Forms.Label();
			this.cmdBrowseLicfile = new global::System.Windows.Forms.Button();
			this.cmdNext = new global::System.Windows.Forms.Button();
			this.lblRegSuccess = new global::System.Windows.Forms.Label();
			this.pnlReg = new global::System.Windows.Forms.Panel();
			this.Panel1 = new global::System.Windows.Forms.Panel();
			this.txtexpd = new global::System.Windows.Forms.TextBox();
			this.cmdClose2 = new global::System.Windows.Forms.Button();
			this.pnlReg.SuspendLayout();
			this.Panel1.SuspendLayout();
			this.SuspendLayout();
			this.txtKey.BackColor = global::System.Drawing.Color.WhiteSmoke;
			this.txtKey.BorderStyle = global::System.Windows.Forms.BorderStyle.FixedSingle;
			global::System.Windows.Forms.Control txtKey = this.txtKey;
			global::System.Drawing.Point location = new global::System.Drawing.Point(99, 16);
			txtKey.Location = location;
			this.txtKey.MaxLength = 5000;
			this.txtKey.Name = "txtKey";
			this.txtKey.ReadOnly = true;
			global::System.Windows.Forms.Control txtKey2 = this.txtKey;
			global::System.Drawing.Size size = new global::System.Drawing.Size(467, 20);
			txtKey2.Size = size;
			this.txtKey.TabIndex = 0;
			this.txtKey.TextAlign = global::System.Windows.Forms.HorizontalAlignment.Center;
			this.Label1.AutoSize = true;
			this.Label1.Font = new global::System.Drawing.Font("Arial", 8.25f, global::System.Drawing.FontStyle.Bold, global::System.Drawing.GraphicsUnit.Point, 0);
			global::System.Windows.Forms.Control label = this.Label1;
			location = new global::System.Drawing.Point(6, 19);
			label.Location = location;
			this.Label1.Name = "Label1";
			global::System.Windows.Forms.Control label2 = this.Label1;
			size = new global::System.Drawing.Size(55, 14);
			label2.Size = size;
			this.Label1.TabIndex = 195;
			this.Label1.Text = "your key";
			this.cmdRegister.Font = new global::System.Drawing.Font("Arial", 8.25f, global::System.Drawing.FontStyle.Bold, global::System.Drawing.GraphicsUnit.Point, 0);
			global::System.Windows.Forms.Control cmdRegister = this.cmdRegister;
			location = new global::System.Drawing.Point(445, 83);
			cmdRegister.Location = location;
			this.cmdRegister.Name = "cmdRegister";
			global::System.Windows.Forms.Control cmdRegister2 = this.cmdRegister;
			size = new global::System.Drawing.Size(90, 30);
			cmdRegister2.Size = size;
			this.cmdRegister.TabIndex = 1;
			this.cmdRegister.Text = "Reg";
			this.cmdRegister.UseVisualStyleBackColor = true;
			this.cmdClose.Font = new global::System.Drawing.Font("Arial", 8.25f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			global::System.Windows.Forms.Control cmdClose = this.cmdClose;
			location = new global::System.Drawing.Point(549, 83);
			cmdClose.Location = location;
			this.cmdClose.Name = "cmdClose";
			global::System.Windows.Forms.Control cmdClose2 = this.cmdClose;
			size = new global::System.Drawing.Size(90, 30);
			cmdClose2.Size = size;
			this.cmdClose.TabIndex = 3;
			this.cmdClose.Text = "Exit";
			this.cmdClose.UseVisualStyleBackColor = true;
			this.lnkGenKey.AutoSize = true;
			this.lnkGenKey.Font = new global::System.Drawing.Font("Microsoft Sans Serif", 9.75f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			global::System.Windows.Forms.Control lnkGenKey = this.lnkGenKey;
			location = new global::System.Drawing.Point(96, 39);
			lnkGenKey.Location = location;
			this.lnkGenKey.Name = "lnkGenKey";
			global::System.Windows.Forms.Control lnkGenKey2 = this.lnkGenKey;
			size = new global::System.Drawing.Size(33, 16);
			lnkGenKey2.Size = size;
			this.lnkGenKey.TabIndex = 196;
			this.lnkGenKey.TabStop = true;
			this.lnkGenKey.Text = "Infor";
			this.ToolTip1.SetToolTip(this.lnkGenKey, "Nhấn vào đây để copy Giá trị sinh khóa gửi tới nhà cung cấp...");
			this.ToolTip1.IsBalloon = true;
			this.ToolTip1.ToolTipTitle = "Trợ giúp:";
			this.txtExpValue.BackColor = global::System.Drawing.Color.WhiteSmoke;
			this.txtExpValue.BorderStyle = global::System.Windows.Forms.BorderStyle.FixedSingle;
			global::System.Windows.Forms.Control txtExpValue = this.txtExpValue;
			location = new global::System.Drawing.Point(437, 16);
			txtExpValue.Location = location;
			this.txtExpValue.MaxLength = 5000;
			this.txtExpValue.Name = "txtExpValue";
			this.txtExpValue.ReadOnly = true;
			global::System.Windows.Forms.Control txtExpValue2 = this.txtExpValue;
			size = new global::System.Drawing.Size(129, 20);
			txtExpValue2.Size = size;
			this.txtExpValue.TabIndex = 197;
			this.txtExpValue.TextAlign = global::System.Windows.Forms.HorizontalAlignment.Center;
			this.txtExpValue.Visible = false;
			this.Label2.AutoSize = true;
			this.Label2.Font = new global::System.Drawing.Font("Arial", 8.25f, global::System.Drawing.FontStyle.Bold, global::System.Drawing.GraphicsUnit.Point, 0);
			global::System.Windows.Forms.Control label3 = this.Label2;
			location = new global::System.Drawing.Point(91, 85);
			label3.Location = location;
			this.Label2.Name = "Label2";
			global::System.Windows.Forms.Control label4 = this.Label2;
			size = new global::System.Drawing.Size(34, 14);
			label4.Size = size;
			this.Label2.TabIndex = 198;
			this.Label2.Text = "expd";
			this.Label2.Visible = false;
			this.cmdBrowseLicfile.Font = new global::System.Drawing.Font("Arial", 8.25f, global::System.Drawing.FontStyle.Bold, global::System.Drawing.GraphicsUnit.Point, 0);
			global::System.Windows.Forms.Control cmdBrowseLicfile = this.cmdBrowseLicfile;
			location = new global::System.Drawing.Point(579, 14);
			cmdBrowseLicfile.Location = location;
			this.cmdBrowseLicfile.Name = "cmdBrowseLicfile";
			global::System.Windows.Forms.Control cmdBrowseLicfile2 = this.cmdBrowseLicfile;
			size = new global::System.Drawing.Size(31, 24);
			cmdBrowseLicfile2.Size = size;
			this.cmdBrowseLicfile.TabIndex = 199;
			this.cmdBrowseLicfile.Text = "...";
			this.cmdBrowseLicfile.UseVisualStyleBackColor = true;
			this.cmdNext.Font = new global::System.Drawing.Font("Arial", 8.25f, global::System.Drawing.FontStyle.Bold, global::System.Drawing.GraphicsUnit.Point, 0);
			global::System.Windows.Forms.Control cmdNext = this.cmdNext;
			location = new global::System.Drawing.Point(549, 83);
			cmdNext.Location = location;
			this.cmdNext.Name = "cmdNext";
			global::System.Windows.Forms.Control cmdNext2 = this.cmdNext;
			size = new global::System.Drawing.Size(90, 30);
			cmdNext2.Size = size;
			this.cmdNext.TabIndex = 202;
			this.cmdNext.Text = "Continue>>";
			this.cmdNext.UseVisualStyleBackColor = true;
			this.cmdNext.Visible = false;
			this.lblRegSuccess.Font = new global::System.Drawing.Font("Arial", 9.75f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.lblRegSuccess.ForeColor = global::System.Drawing.Color.Navy;
			global::System.Windows.Forms.Control lblRegSuccess = this.lblRegSuccess;
			location = new global::System.Drawing.Point(115, 5);
			lblRegSuccess.Location = location;
			this.lblRegSuccess.Name = "lblRegSuccess";
			global::System.Windows.Forms.Control lblRegSuccess2 = this.lblRegSuccess;
			size = new global::System.Drawing.Size(479, 61);
			lblRegSuccess2.Size = size;
			this.lblRegSuccess.TabIndex = 203;
			this.lblRegSuccess.Text = "You can input value directly or select the file that 's provided by the software provider";
			this.lblRegSuccess.Visible = false;
			this.pnlReg.Controls.Add(this.txtKey);
			this.pnlReg.Controls.Add(this.Label1);
			this.pnlReg.Controls.Add(this.lnkGenKey);
			this.pnlReg.Controls.Add(this.cmdBrowseLicfile);
			this.pnlReg.Controls.Add(this.txtExpValue);
			global::System.Windows.Forms.Control pnlReg = this.pnlReg;
			location = new global::System.Drawing.Point(17, 3);
			pnlReg.Location = location;
			this.pnlReg.Name = "pnlReg";
			global::System.Windows.Forms.Control pnlReg2 = this.pnlReg;
			size = new global::System.Drawing.Size(617, 63);
			pnlReg2.Size = size;
			this.pnlReg.TabIndex = 204;
			this.Panel1.BackColor = global::System.Drawing.SystemColors.Control;
			this.Panel1.Controls.Add(this.txtexpd);
			this.Panel1.Controls.Add(this.pnlReg);
			this.Panel1.Controls.Add(this.cmdClose2);
			this.Panel1.Controls.Add(this.Label2);
			this.Panel1.Controls.Add(this.cmdRegister);
			this.Panel1.Controls.Add(this.cmdClose);
			this.Panel1.Controls.Add(this.lblRegSuccess);
			this.Panel1.Controls.Add(this.cmdNext);
			global::System.Windows.Forms.Control panel = this.Panel1;
			location = new global::System.Drawing.Point(-5, 2);
			panel.Location = location;
			this.Panel1.Name = "Panel1";
			global::System.Windows.Forms.Control panel2 = this.Panel1;
			size = new global::System.Drawing.Size(680, 122);
			panel2.Size = size;
			this.Panel1.TabIndex = 205;
			this.txtexpd.BackColor = global::System.Drawing.Color.WhiteSmoke;
			this.txtexpd.BorderStyle = global::System.Windows.Forms.BorderStyle.FixedSingle;
			global::System.Windows.Forms.Control txtexpd = this.txtexpd;
			location = new global::System.Drawing.Point(131, 83);
			txtexpd.Location = location;
			this.txtexpd.MaxLength = 5000;
			this.txtexpd.Name = "txtexpd";
			this.txtexpd.ReadOnly = true;
			global::System.Windows.Forms.Control txtexpd2 = this.txtexpd;
			size = new global::System.Drawing.Size(297, 20);
			txtexpd2.Size = size;
			this.txtexpd.TabIndex = 206;
			this.txtexpd.TextAlign = global::System.Windows.Forms.HorizontalAlignment.Center;
			this.txtexpd.Visible = false;
			this.cmdClose2.Font = new global::System.Drawing.Font("Arial", 8.25f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.cmdClose2.Image = (global::System.Drawing.Image)componentResourceManager.GetObject("cmdClose2.Image");
			global::System.Windows.Forms.Control cmdClose3 = this.cmdClose2;
			location = new global::System.Drawing.Point(640, 0);
			cmdClose3.Location = location;
			this.cmdClose2.Name = "cmdClose2";
			global::System.Windows.Forms.Control cmdClose4 = this.cmdClose2;
			size = new global::System.Drawing.Size(36, 42);
			cmdClose4.Size = size;
			this.cmdClose2.TabIndex = 205;
			this.cmdClose2.UseVisualStyleBackColor = true;
			this.AcceptButton = this.cmdRegister;
			global::System.Drawing.SizeF autoScaleDimensions = new global::System.Drawing.SizeF(6f, 13f);
			this.AutoScaleDimensions = autoScaleDimensions;
			this.AutoScaleMode = global::System.Windows.Forms.AutoScaleMode.Font;
			this.BackColor = global::System.Drawing.SystemColors.ActiveCaption;
			size = new global::System.Drawing.Size(677, 125);
			this.ClientSize = size;
			this.Controls.Add(this.Panel1);
			this.FormBorderStyle = global::System.Windows.Forms.FormBorderStyle.None;
			this.KeyPreview = true;
			this.MaximizeBox = false;
			this.MinimizeBox = false;
			this.Name = "VBRegister";
			this.ShowIcon = false;
			this.SizeGripStyle = global::System.Windows.Forms.SizeGripStyle.Hide;
			this.StartPosition = global::System.Windows.Forms.FormStartPosition.CenterScreen;
			this.Text = "Software License Register";
			this.pnlReg.ResumeLayout(false);
			this.pnlReg.PerformLayout();
			this.Panel1.ResumeLayout(false);
			this.Panel1.PerformLayout();
			this.ResumeLayout(false);
		}

		// Token: 0x040000A6 RID: 166
		private global::System.ComponentModel.IContainer components;
	}
}
