using System;
using System.ComponentModel;
using System.Drawing;
using System.Resources;
using System.Windows.Forms;
using Microsoft.Win32;

namespace Janus.Windows.Schedule.Design
{
	// Token: 0x02000058 RID: 88
	[ToolboxItem(false)]
	internal partial class JNSD : Form
	{
		// Token: 0x06000983 RID: 2435 RVA: 0x00048BC8 File Offset: 0x00046DC8
		internal JNSD()
		{
			this.a();
			base.AutoScaleMode = AutoScaleMode.None;
		}

		// Token: 0x06000985 RID: 2437 RVA: 0x00048BFC File Offset: 0x00046DFC
		private void a()
		{
			this.a = new Container();
			ResourceManager resourceManager = new ResourceManager(typeof(JNSD));
			this.a = new Panel();
			this.b = new Button();
			this.a = new Button();
			this.a = new TabControl();
			this.a = new TabPage();
			this.b = new TabPage();
			this.a = new ImageList(this.a);
			this.a.SuspendLayout();
			this.a.SuspendLayout();
			base.SuspendLayout();
			this.a.Controls.AddRange(new Control[]
			{
				this.b,
				this.a
			});
			this.a.Dock = DockStyle.Bottom;
			this.a.Location = new Point(4, 350);
			this.a.Name = global::a.a("ᓙᓊᓗᓎᓕᒚ");
			this.a.Size = new Size(640, 44);
			this.a.TabIndex = 2;
			this.b.Anchor = (AnchorStyles.Bottom | AnchorStyles.Right);
			this.b.DialogResult = DialogResult.Cancel;
			this.b.Location = new Point(544, 12);
			this.b.Name = global::a.a("ᓋᓝᓗᒬᓊᓗᓌᓎᓕ");
			this.b.Size = new Size(80, 24);
			this.b.TabIndex = 1;
			this.b.Text = global::a.a("ᒬᓊᓗᓌᓎᓕ");
			this.b.Click += this.d;
			this.a.Anchor = (AnchorStyles.Bottom | AnchorStyles.Right);
			this.a.DialogResult = DialogResult.OK;
			this.a.Location = new Point(456, 12);
			this.a.Name = global::a.a("ᓋᓝᓗᒸᒴ");
			this.a.Size = new Size(80, 24);
			this.a.TabIndex = 0;
			this.a.Text = global::a.a("ᒸᒴ");
			this.a.Click += this.c;
			this.a.Controls.AddRange(new Control[]
			{
				this.a,
				this.b
			});
			this.a.Dock = DockStyle.Fill;
			this.a.ImageList = this.a;
			this.a.Location = new Point(4, 4);
			this.a.Multiline = true;
			this.a.Name = global::a.a("ᓝᓊᓋᒬᓘᓗᓝᓛᓘᓕᒚ");
			this.a.SelectedIndex = 0;
			this.a.Size = new Size(640, 346);
			this.a.TabIndex = 3;
			this.a.SelectedIndexChanged += this.a;
			this.a.ImageIndex = 0;
			this.a.Location = new Point(4, 23);
			this.a.Name = global::a.a("ᓝᓊᓋᒰᓎᓗᓎᓛᓊᓕ");
			this.a.Size = new Size(632, 319);
			this.a.TabIndex = 0;
			this.a.Text = global::a.a("ᒰᓎᓗᓎᓛᓊᓕᒉᒹᓛᓘᓙᓎᓛᓝᓒᓎᓜ");
			this.b.ImageIndex = 1;
			this.b.Location = new Point(4, 23);
			this.b.Name = global::a.a("ᓝᓊᓋᒵᓊᓢᓘᓞᓝᓜ");
			this.b.Size = new Size(632, 319);
			this.b.TabIndex = 1;
			this.b.Text = global::a.a("ᒵᓊᓢᓘᓞᓝᒉᒶᓊᓗᓊᓐᓎᓛ");
			this.b.Visible = false;
			this.a.ColorDepth = ColorDepth.Depth8Bit;
			this.a.ImageSize = new Size(16, 16);
			this.a.ImageStream = (ImageListStreamer)resourceManager.GetObject(global::a.a("ᓒᓌᓘᓗᓜᒗᒲᓖᓊᓐᓎᒼᓝᓛᓎᓊᓖ"));
			this.a.TransparentColor = Color.Transparent;
			base.CancelButton = this.b;
			base.ClientSize = new Size(648, 398);
			base.Controls.AddRange(new Control[]
			{
				this.a,
				this.a
			});
			base.DockPadding.All = 4;
			this.Font = new Font(global::a.a("ᒽᓊᓑᓘᓖᓊ"), 8.25f, FontStyle.Regular, GraphicsUnit.Point, 0);
			base.Name = global::a.a("ᒼᓌᓑᓎᓍᓞᓕᓎᒭᓎᓜᓒᓐᓗᓎᓛᒭᓒᓊᓕᓘᓐ");
			this.a.ResumeLayout(false);
			this.a.ResumeLayout(false);
			base.ResumeLayout(false);
		}

		// Token: 0x06000986 RID: 2438 RVA: 0x000490D4 File Offset: 0x000472D4
		internal void a(Schedule A_1)
		{
			if (A_1 == null)
			{
				throw new ArgumentNullException();
			}
			this.a = A_1;
			this.Text = global::a.a("ᒼᓌᓑᓎᓍᓞᓕᓎᒉᒬᓘᓗᓝᓛᓘᓕᒉᒭᓎᓜᓒᓐᓗᓎᓛᒉᒖᒉ") + A_1.Name;
			this.a(this.a.SelectedTab);
			base.ShowDialog();
		}

		// Token: 0x06000987 RID: 2439 RVA: 0x00049124 File Offset: 0x00047324
		private TabPage b()
		{
			return this.c;
		}

		// Token: 0x06000988 RID: 2440 RVA: 0x0004912C File Offset: 0x0004732C
		private void a(TabPage A_1)
		{
			if (this.c != A_1)
			{
				if (this.a != null && !this.a.CommitChanges())
				{
					this.a.SelectedTab = this.c;
					return;
				}
				this.c = A_1;
				string name;
				if ((name = this.c.Name) != null)
				{
					if (name == global::a.a("ᓝᓊᓋᒵᓊᓢᓘᓞᓝᓜ"))
					{
						this.a(new JNSAG());
						return;
					}
					if (name == global::a.a("ᓝᓊᓋᒰᓎᓗᓎᓛᓊᓕ"))
					{
						this.a(new JNSS());
						return;
					}
				}
				this.a(null);
			}
		}

		// Token: 0x06000989 RID: 2441 RVA: 0x000491C7 File Offset: 0x000473C7
		private void a(object A_1, EventArgs A_2)
		{
			this.a(this.a.SelectedTab);
		}

		// Token: 0x0600098A RID: 2442 RVA: 0x000491DA File Offset: 0x000473DA
		private JNSR c()
		{
			return this.a;
		}

		// Token: 0x0600098B RID: 2443 RVA: 0x000491E4 File Offset: 0x000473E4
		private void a(JNSR A_1)
		{
			if (this.a != A_1)
			{
				if (this.a != null)
				{
					this.a.SelectTab -= this.b;
					((Control)this.a).Dispose();
				}
				this.a = A_1;
				if (this.a != null)
				{
					((Control)this.a).Dock = DockStyle.Fill;
					this.a.Schedule = this.a;
					this.a.SelectTab += this.b;
					this.a.SelectedTab.Controls.Add((Control)this.a);
				}
			}
		}

		// Token: 0x0600098C RID: 2444 RVA: 0x00049294 File Offset: 0x00047494
		private void b(object A_1, EventArgs A_2)
		{
			this.a.SelectedTab = this.a;
		}

		// Token: 0x0600098D RID: 2445 RVA: 0x000492A7 File Offset: 0x000474A7
		private void c(object A_1, EventArgs A_2)
		{
			base.Close();
		}

		// Token: 0x0600098E RID: 2446 RVA: 0x000492B0 File Offset: 0x000474B0
		protected override void OnClosing(CancelEventArgs e)
		{
			base.OnClosing(e);
			if (base.DialogResult != DialogResult.Cancel && this.a != null && !this.a.CommitChanges())
			{
				e.Cancel = true;
			}
			try
			{
				RegistryKey registryKey = Registry.CurrentUser.CreateSubKey(global::a.a("ᒼᓘᓏᓝᓠᓊᓛᓎᓅᒳᓊᓗᓞᓜᒉᒼᓢᓜᓝᓎᓖᓜᓅᒼᓌᓑᓎᓍᓞᓕᓎᒉᒬᓘᓗᓝᓛᓘᓕ"));
				Rectangle empty = Rectangle.Empty;
				registryKey.SetValue(global::a.a("ᓀᓒᓍᓝᓑ"), base.Width);
				registryKey.SetValue(global::a.a("ᒱᓎᓒᓐᓑᓝ"), base.Height);
				registryKey.SetValue(global::a.a("ᒽᓘᓙ"), base.Top);
				registryKey.SetValue(global::a.a("ᒵᓎᓏᓝ"), base.Left);
				registryKey.SetValue(global::a.a("ᓀᓒᓗᓍᓘᓠᒉᒼᓝᓊᓝᓎ"), base.WindowState);
			}
			catch
			{
			}
		}

		// Token: 0x0600098F RID: 2447 RVA: 0x000493A0 File Offset: 0x000475A0
		protected override void OnLoad(EventArgs e)
		{
			base.OnLoad(e);
			try
			{
				RegistryKey registryKey = Registry.CurrentUser.CreateSubKey(global::a.a("ᒼᓘᓏᓝᓠᓊᓛᓎᓅᒳᓊᓗᓞᓜᒉᒼᓢᓜᓝᓎᓖᓜᓅᒼᓌᓑᓎᓍᓞᓕᓎᒉᒬᓘᓗᓝᓛᓘᓕ"));
				base.WindowState = (FormWindowState)registryKey.GetValue(global::a.a("ᓀᓒᓗᓍᓘᓠᒉᒼᓝᓊᓝᓎ"), FormWindowState.Normal);
				if (base.WindowState != FormWindowState.Minimized)
				{
					Rectangle empty = Rectangle.Empty;
					empty.Width = (int)registryKey.GetValue(global::a.a("ᓀᓒᓍᓝᓑ"), base.Width);
					empty.Height = (int)registryKey.GetValue(global::a.a("ᒱᓎᓒᓐᓑᓝ"), base.Height);
					empty.Y = (int)registryKey.GetValue(global::a.a("ᒽᓘᓙ"), base.Top);
					empty.X = (int)registryKey.GetValue(global::a.a("ᒵᓎᓏᓝ"), base.Left);
					if (empty.Width > SystemInformation.VirtualScreen.Width)
					{
						empty.Width = SystemInformation.VirtualScreen.Width;
					}
					if (empty.Height > SystemInformation.VirtualScreen.Height)
					{
						empty.Height = SystemInformation.VirtualScreen.Height;
					}
					if (empty.Right > SystemInformation.VirtualScreen.Right)
					{
						empty.X = SystemInformation.VirtualScreen.Right - empty.Width;
					}
					if (empty.X < SystemInformation.VirtualScreen.Left)
					{
						empty.X = SystemInformation.VirtualScreen.Left;
					}
					if (empty.Bottom > SystemInformation.VirtualScreen.Bottom)
					{
						empty.Y = SystemInformation.VirtualScreen.Bottom - empty.Height;
					}
					if (empty.Y < SystemInformation.VirtualScreen.Top)
					{
						empty.Y = SystemInformation.VirtualScreen.Top;
					}
					base.Bounds = empty;
				}
			}
			catch
			{
			}
		}

		// Token: 0x06000990 RID: 2448 RVA: 0x000495D8 File Offset: 0x000477D8
		private void d(object A_1, EventArgs A_2)
		{
			base.Close();
		}

		// Token: 0x04000437 RID: 1079
		private Panel a;

		// Token: 0x04000438 RID: 1080
		private TabControl a;

		// Token: 0x04000439 RID: 1081
		private TabPage a;

		// Token: 0x0400043A RID: 1082
		private TabPage b;

		// Token: 0x0400043B RID: 1083
		private Button a;

		// Token: 0x0400043C RID: 1084
		private Button b;

		// Token: 0x0400043D RID: 1085
		private ImageList a;

		// Token: 0x0400043E RID: 1086
		private Schedule a;

		// Token: 0x0400043F RID: 1087
		private TabPage c;

		// Token: 0x04000440 RID: 1088
		private JNSR a;
	}
}
