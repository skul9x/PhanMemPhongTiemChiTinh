using System;
using System.ComponentModel;
using System.Diagnostics;
using System.Drawing;
using System.Timers;
using System.Windows.Forms;

namespace Mabry.Core
{
	// Token: 0x02000002 RID: 2
	public partial class MabryReminderForm : Form
	{
		// Token: 0x06000001 RID: 1 RVA: 0x00002050 File Offset: 0x00001050
		public MabryReminderForm(bool AboutBoxFlag)
		{
			this.j = AboutBoxFlag;
			this.c();
			this.b();
		}

		// Token: 0x06000003 RID: 3 RVA: 0x000020C0 File Offset: 0x000010C0
		private void c()
		{
			this.AutoScaleBaseSize = new Size(5, 13);
			base.ClientSize = new Size(292, 292);
			base.ControlBox = false;
			base.MaximizeBox = false;
			base.MinimizeBox = false;
			base.Name = "MabryReminderForm";
			base.SizeGripStyle = SizeGripStyle.Hide;
			base.StartPosition = FormStartPosition.CenterScreen;
			base.TopMost = true;
		}

		// Token: 0x06000004 RID: 4 RVA: 0x00002128 File Offset: 0x00001128
		private void b()
		{
			base.Closing += this.MabryReminderForm_Cancel;
		}

		// Token: 0x06000005 RID: 5 RVA: 0x00002148 File Offset: 0x00001148
		protected void MabryReminderForm_Cancel(object sender, CancelEventArgs e)
		{
			if (!this.m.Enabled)
			{
				e.Cancel = true;
				return;
			}
			e.Cancel = false;
		}

		// Token: 0x06000006 RID: 6 RVA: 0x00002178 File Offset: 0x00001178
		private void a(object A_0, LinkLabelLinkClickedEventArgs A_1)
		{
			Process.Start(A_1.Link.LinkData.ToString());
		}

		// Token: 0x06000007 RID: 7 RVA: 0x0000219C File Offset: 0x0000119C
		private void b(object A_0, EventArgs A_1)
		{
			Process.Start("http://www.mabry.com/" + this.MabryProductFolder + "/_buyreg.htm");
		}

		// Token: 0x06000008 RID: 8 RVA: 0x000021C4 File Offset: 0x000011C4
		private void a(object A_0, EventArgs A_1)
		{
			if (!this.m.Enabled)
			{
				return;
			}
			base.Close();
		}

		// Token: 0x06000009 RID: 9 RVA: 0x000021EC File Offset: 0x000011EC
		public void FormatForm()
		{
			int year = DateTime.Now.Year;
			this.Text = "About " + this.MabryProductName;
			base.Size = new Size(420, base.Height);
			int num = 340;
			int num2 = 12;
			Label label = new Label();
			label.Location = new Point(56, num2);
			label.Size = new Size(340, 1000);
			label.Text = "Mabry " + this.MabryProductName;
			label.AutoSize = true;
			base.Controls.Add(label);
			num2 += 2 * label.PreferredHeight;
			if (label.PreferredWidth > num)
			{
				num = label.PreferredWidth;
			}
			label = new Label();
			label.Location = new Point(56, num2);
			label.Size = new Size(340, 1000);
			if (this.MabryCopyrightYear == 0 && year == 0)
			{
				label.Text = "Copyright " + DateTime.Now.Year.ToString() + " by Mabry Software, Inc.";
			}
			else
			{
				if (this.MabryCopyrightYear != 0)
				{
					if (year != this.MabryCopyrightYear)
					{
						label.Text = string.Concat(new string[]
						{
							"Copyright ",
							this.MabryCopyrightYear.ToString(),
							"-",
							year.ToString(),
							" by Mabry Software, Inc."
						});
						goto IL_654;
					}
				}
				label.Text = "Copyright " + year.ToString() + " by Mabry Software, Inc.";
			}
			IL_654:
			label.AutoSize = true;
			base.Controls.Add(label);
			num2 += 9 * label.PreferredHeight / 4;
			if (label.PreferredWidth > num)
			{
				num = label.PreferredWidth;
			}
			int preferredHeight = label.PreferredHeight;
			PictureBox pictureBox = new PictureBox();
			pictureBox.Location = new Point(56, num2);
			pictureBox.Size = new Size(340, 2);
			pictureBox.BackColor = Color.Black;
			base.Controls.Add(pictureBox);
			num2 += 2 + 5 * preferredHeight / 4;
			label = new Label();
			label.Location = new Point(56, num2);
			label.Size = new Size(340, 1000);
			label.Text = "This component is unregistered.  It is not crippled in any way.  This";
			label.AutoSize = true;
			base.Controls.Add(label);
			num2 += preferredHeight;
			if (label.PreferredWidth > num)
			{
				num = label.PreferredWidth;
			}
			label = new Label();
			label.Location = new Point(56, num2);
			label.Size = new Size(340, 1000);
			label.Text = "message does not appear after you register.";
			label.AutoSize = true;
			base.Controls.Add(label);
			num2 += 7 * preferredHeight / 4;
			if (label.PreferredWidth > num)
			{
				num = label.PreferredWidth;
			}
			label = new Label();
			label.Location = new Point(56, num2);
			label.Size = new Size(340, 1000);
			label.Text = "Complete pricing, shipping, and licensing information can be found";
			label.AutoSize = true;
			base.Controls.Add(label);
			num2 += preferredHeight;
			if (label.PreferredWidth > num)
			{
				num = label.PreferredWidth;
			}
			label = new Label();
			label.Location = new Point(56, num2);
			label.Size = new Size(340, 1000);
			label.Text = "in this component's help file.";
			label.AutoSize = true;
			base.Controls.Add(label);
			num2 += 7 * preferredHeight / 4;
			if (label.PreferredWidth > num)
			{
				num = label.PreferredWidth;
			}
			label = new Label();
			label.Location = new Point(56, num2);
			label.Size = new Size(340, 1000);
			label.Text = "For a complete list of our controls, packages, and other products,";
			label.AutoSize = true;
			base.Controls.Add(label);
			num2 += preferredHeight;
			if (label.PreferredWidth > num)
			{
				num = label.PreferredWidth;
			}
			label = new Label();
			label.Location = new Point(56, num2);
			label.Size = new Size(340, 1000);
			label.Text = "please see the Mabry Software info help file that is installed with";
			label.AutoSize = true;
			base.Controls.Add(label);
			num2 += preferredHeight;
			if (label.PreferredWidth > num)
			{
				num = label.PreferredWidth;
			}
			label = new Label();
			label.Location = new Point(56, num2);
			label.Size = new Size(340, 1000);
			label.Text = "this component.";
			label.AutoSize = true;
			base.Controls.Add(label);
			num2 += 7 * preferredHeight / 4;
			if (label.PreferredWidth > num)
			{
				num = label.PreferredWidth;
			}
			if (this.MabryProductSourceID.Length == 0)
			{
				label = new Label();
				label.Location = new Point(56, num2);
				label.Size = new Size(340, 1000);
				label.Text = "This component's part number is " + this.MabryProductID + ".  When ordering via";
				label.AutoSize = true;
				base.Controls.Add(label);
				num2 += preferredHeight;
				if (label.PreferredWidth > num)
				{
					num = label.PreferredWidth;
				}
			}
			else
			{
				label = new Label();
				label.Location = new Point(56, num2);
				label.Size = new Size(340, 1000);
				label.Text = "This component's part number is " + this.MabryProductID + ".  The part number for this";
				label.AutoSize = true;
				base.Controls.Add(label);
				num2 += preferredHeight;
				if (label.PreferredWidth > num)
				{
					num = label.PreferredWidth;
				}
				label = new Label();
				label.Location = new Point(56, num2);
				label.Size = new Size(340, 1000);
				label.Text = "component with its C# source code is " + this.MabryProductSourceID + ".  When ordering via";
				label.AutoSize = true;
				base.Controls.Add(label);
				num2 += preferredHeight;
				if (label.PreferredWidth > num)
				{
					num = label.PreferredWidth;
				}
			}
			label = new Label();
			label.Location = new Point(56, num2);
			label.Size = new Size(340, 1000);
			label.Text = "phone, fax, or e-mail, please specify the part number.";
			label.AutoSize = true;
			base.Controls.Add(label);
			num2 += 9 * preferredHeight / 4;
			if (label.PreferredWidth > num)
			{
				num = label.PreferredWidth;
			}
			pictureBox = new PictureBox();
			pictureBox.Location = new Point(56, num2);
			pictureBox.Size = new Size(340, 2);
			pictureBox.BackColor = Color.Black;
			base.Controls.Add(pictureBox);
			num2 += 20;
			int num3 = num2;
			label = new Label();
			label.Location = new Point(56, num2);
			label.Size = new Size(340, 1000);
			label.Text = "Mabry Software, Inc.";
			label.AutoSize = true;
			base.Controls.Add(label);
			num2 += preferredHeight;
			label = new Label();
			label.Location = new Point(56, num2);
			label.Size = new Size(340, 1000);
			label.Text = "503 316th Street NW";
			label.AutoSize = true;
			base.Controls.Add(label);
			num2 += preferredHeight;
			label = new Label();
			label.Location = new Point(56, num2);
			label.Size = new Size(340, 1000);
			label.Text = "Stanwood, WA  98292";
			label.AutoSize = true;
			base.Controls.Add(label);
			num2 += 7 * preferredHeight / 4;
			LinkLabel linkLabel = new LinkLabel();
			linkLabel.Location = new Point(56, num2);
			linkLabel.Size = new Size(340, 1000);
			linkLabel.Text = "Internet: mabry@mabry.com";
			linkLabel.Links.Add(10, 15, "mailto:mabry@mabry.com");
			linkLabel.AutoSize = true;
			linkLabel.LinkClicked += this.a;
			base.Controls.Add(linkLabel);
			num2 += preferredHeight;
			linkLabel = new LinkLabel();
			linkLabel.Location = new Point(56, num2);
			linkLabel.Size = new Size(340, 1000);
			linkLabel.Text = "Web: http://www.mabry.com";
			linkLabel.AutoSize = true;
			linkLabel.Links.Add(5, 20, "http://www.mabry.com");
			linkLabel.LinkClicked += this.a;
			base.Controls.Add(linkLabel);
			num2 += preferredHeight;
			int num4 = num2;
			num2 = num3;
			label = new Label();
			label.Text = "Phone: 360-629-9278\r\n";
			label.Location = new Point(396 - label.PreferredWidth, num2);
			label.Size = new Size(label.PreferredWidth, preferredHeight);
			label.TextAlign = ContentAlignment.TopRight;
			base.Controls.Add(label);
			num2 += preferredHeight;
			label = new Label();
			label.Text = "Toll Free: 800-99-MABRY\r\n";
			label.Location = new Point(396 - label.PreferredWidth, num2);
			label.Size = new Size(label.PreferredWidth, preferredHeight);
			label.TextAlign = ContentAlignment.TopRight;
			base.Controls.Add(label);
			num2 += preferredHeight;
			label = new Label();
			label.Text = "Fax: 360-629-9278\r\n";
			label.Location = new Point(396 - label.PreferredWidth, num2);
			label.Size = new Size(label.PreferredWidth, preferredHeight);
			label.TextAlign = ContentAlignment.TopRight;
			label.AutoSize = true;
			base.Controls.Add(label);
			num2 += 7 * preferredHeight / 4;
			num2 = num4 + preferredHeight;
			this.k = num2;
			Button button = new Button();
			button.Location = new Point(296, this.k);
			button.Size = new Size(100, 22);
			button.Text = "Buy Now";
			button.Click += this.b;
			base.Controls.Add(button);
			this.a();
			if (this.j)
			{
				this.m.Enabled = true;
			}
			else
			{
				this.l = new System.Timers.Timer();
				this.l.Elapsed += this.OnTimedEvent;
				this.l.Interval = 5000.0;
				this.l.Enabled = true;
			}
			base.Size = new Size(num + 24 + 56, num2 + 12 + 22 + 30);
		}

		// Token: 0x0600000A RID: 10 RVA: 0x00002DC8 File Offset: 0x00001DC8
		private void a()
		{
			this.m = new Button();
			this.m.Enabled = false;
			this.m.Location = new Point(176, this.k);
			this.m.Size = new Size(100, 22);
			this.m.Text = "OK";
			this.m.Click += this.a;
			base.Controls.Add(this.m);
		}

		// Token: 0x0600000B RID: 11 RVA: 0x00002E54 File Offset: 0x00001E54
		public void OnTimedEvent(object source, ElapsedEventArgs e)
		{
			this.l.Enabled = false;
			this.m.Enabled = true;
		}

		// Token: 0x04000001 RID: 1
		private const int a = 420;

		// Token: 0x04000002 RID: 2
		private const int b = 12;

		// Token: 0x04000003 RID: 3
		private const int c = 32;

		// Token: 0x04000004 RID: 4
		private const int d = 24;

		// Token: 0x04000005 RID: 5
		private const int e = 56;

		// Token: 0x04000006 RID: 6
		private const int f = 340;

		// Token: 0x04000007 RID: 7
		private const int g = 100;

		// Token: 0x04000008 RID: 8
		private const int h = 22;

		// Token: 0x0400000A RID: 10
		private bool j = false;

		// Token: 0x0400000B RID: 11
		private int k;

		// Token: 0x0400000C RID: 12
		private System.Timers.Timer l;

		// Token: 0x0400000D RID: 13
		private Button m;

		// Token: 0x0400000E RID: 14
		public string MabryProductID;

		// Token: 0x0400000F RID: 15
		public string MabryProductSourceID;

		// Token: 0x04000010 RID: 16
		public string MabryProductName;

		// Token: 0x04000011 RID: 17
		public string MabryProductFolder;

		// Token: 0x04000012 RID: 18
		public int MabryCopyrightYear;
	}
}
