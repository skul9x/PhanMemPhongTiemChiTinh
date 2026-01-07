using System;
using System.ComponentModel;
using System.Drawing;
using System.Resources;
using System.Windows.Forms;
using Microsoft.Win32;

namespace Janus.Windows.TimeLine.Design.Designer
{
	// Token: 0x0200008A RID: 138
	[ToolboxItem(false)]
	public partial class TimeLineDesignerDialog : Form
	{
		// Token: 0x06000A51 RID: 2641 RVA: 0x0003E868 File Offset: 0x0003CA68
		internal TimeLineDesignerDialog()
		{
			this.a();
		}

		// Token: 0x06000A53 RID: 2643 RVA: 0x0003E898 File Offset: 0x0003CA98
		private void a()
		{
			this.a = new Container();
			ResourceManager resourceManager = new ResourceManager(typeof(TimeLineDesignerDialog));
			this.a = new Panel();
			this.c = new Button();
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
				this.c,
				this.b,
				this.a
			});
			this.a.Dock = DockStyle.Bottom;
			this.a.Location = new Point(4, 350);
			this.a.Name = global::a.a("ᓙᓊᓗᓎᓕᒚ");
			this.a.Size = new Size(640, 44);
			this.a.TabIndex = 2;
			this.c.Anchor = (AnchorStyles.Bottom | AnchorStyles.Right);
			this.c.Enabled = false;
			this.c.Location = new Point(560, 12);
			this.c.Name = global::a.a("ᓋᓝᓗᒱᓎᓕᓙ");
			this.c.Size = new Size(80, 24);
			this.c.TabIndex = 2;
			this.c.Text = global::a.a("ᒱᓎᓕᓙᒗᒗᒗ");
			this.b.Anchor = (AnchorStyles.Bottom | AnchorStyles.Right);
			this.b.DialogResult = DialogResult.Cancel;
			this.b.Location = new Point(476, 12);
			this.b.Name = global::a.a("ᓋᓝᓗᒬᓊᓗᓌᓎᓕ");
			this.b.Size = new Size(80, 24);
			this.b.TabIndex = 1;
			this.b.Text = global::a.a("ᒬᓊᓗᓌᓎᓕ");
			this.b.Click += this.d;
			this.a.Anchor = (AnchorStyles.Bottom | AnchorStyles.Right);
			this.a.DialogResult = DialogResult.OK;
			this.a.Location = new Point(392, 12);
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
			base.Name = global::a.a("ᒽᓒᓖᓎᒵᓒᓗᓎᒭᓎᓜᓒᓐᓗᓎᓛᒭᓒᓊᓕᓘᓐ");
			this.a.ResumeLayout(false);
			this.a.ResumeLayout(false);
			base.ResumeLayout(false);
		}

		// Token: 0x06000A54 RID: 2644 RVA: 0x0003EE00 File Offset: 0x0003D000
		internal void a(TimeLine A_1)
		{
			if (A_1 == null)
			{
				throw new ArgumentNullException();
			}
			this.a = A_1;
			this.Text = global::a.a("ᒽᓒᓖᓎᒵᓒᓗᓎᒉᒬᓘᓗᓝᓛᓘᓕᒉᒭᓎᓜᓒᓐᓗᓎᓛᒉᒖᒉ") + this.a.Name;
			this.a(this.a.SelectedTab);
			base.ShowDialog();
		}

		// Token: 0x06000A55 RID: 2645 RVA: 0x0003EE55 File Offset: 0x0003D055
		private TabPage b()
		{
			return this.c;
		}

		// Token: 0x06000A56 RID: 2646 RVA: 0x0003EE60 File Offset: 0x0003D060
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
						this.a(new JNSAL());
						return;
					}
					if (name == global::a.a("ᓝᓊᓋᒰᓎᓗᓎᓛᓊᓕ"))
					{
						this.a(new GeneralPage());
						return;
					}
				}
				this.a(null);
			}
		}

		// Token: 0x06000A57 RID: 2647 RVA: 0x0003EEFB File Offset: 0x0003D0FB
		private void a(object A_1, EventArgs A_2)
		{
			this.a(this.a.SelectedTab);
		}

		// Token: 0x06000A58 RID: 2648 RVA: 0x0003EF0E File Offset: 0x0003D10E
		private JNSS c()
		{
			return this.a;
		}

		// Token: 0x06000A59 RID: 2649 RVA: 0x0003EF18 File Offset: 0x0003D118
		private void a(JNSS A_1)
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
					this.a.TimeLine = this.a;
					this.a.SelectTab += this.b;
					this.a.SelectedTab.Controls.Add((Control)this.a);
				}
			}
		}

		// Token: 0x06000A5A RID: 2650 RVA: 0x0003EFC8 File Offset: 0x0003D1C8
		private void b(object A_1, EventArgs A_2)
		{
			this.a.SelectedTab = this.a;
		}

		// Token: 0x06000A5B RID: 2651 RVA: 0x0003EFDB File Offset: 0x0003D1DB
		private void c(object A_1, EventArgs A_2)
		{
			base.Close();
		}

		// Token: 0x06000A5C RID: 2652 RVA: 0x0003EFE4 File Offset: 0x0003D1E4
		protected override void OnClosing(CancelEventArgs e)
		{
			base.OnClosing(e);
			if (base.DialogResult != DialogResult.Cancel && this.a != null && !this.a.CommitChanges())
			{
				e.Cancel = true;
			}
			try
			{
				RegistryKey registryKey = Registry.CurrentUser.CreateSubKey(global::a.a("ᒼᓘᓏᓝᓠᓊᓛᓎᓅᒳᓊᓗᓞᓜᒉᒼᓢᓜᓝᓎᓖᓜᓅᒽᓒᓖᓎᒵᓒᓗᓎᒉᒬᓘᓗᓝᓛᓘᓕ"));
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

		// Token: 0x06000A5D RID: 2653 RVA: 0x0003F0D4 File Offset: 0x0003D2D4
		protected override void OnLoad(EventArgs e)
		{
			base.OnLoad(e);
			try
			{
				RegistryKey registryKey = Registry.CurrentUser.CreateSubKey(global::a.a("ᒼᓘᓏᓝᓠᓊᓛᓎᓅᒳᓊᓗᓞᓜᒉᒼᓢᓜᓝᓎᓖᓜᓅᒽᓒᓖᓎᒵᓒᓗᓎᒉᒬᓘᓗᓝᓛᓘᓕ"));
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

		// Token: 0x06000A5E RID: 2654 RVA: 0x0003F30C File Offset: 0x0003D50C
		private void d(object A_1, EventArgs A_2)
		{
			base.Close();
		}

		// Token: 0x040004BF RID: 1215
		private Panel a;

		// Token: 0x040004C0 RID: 1216
		private TabControl a;

		// Token: 0x040004C1 RID: 1217
		private TabPage a;

		// Token: 0x040004C2 RID: 1218
		private TabPage b;

		// Token: 0x040004C3 RID: 1219
		private Button a;

		// Token: 0x040004C4 RID: 1220
		private Button b;

		// Token: 0x040004C5 RID: 1221
		private Button c;

		// Token: 0x040004C6 RID: 1222
		private ImageList a;

		// Token: 0x040004C7 RID: 1223
		private TimeLine a;

		// Token: 0x040004C8 RID: 1224
		private TabPage c;

		// Token: 0x040004C9 RID: 1225
		private JNSS a;
	}
}
