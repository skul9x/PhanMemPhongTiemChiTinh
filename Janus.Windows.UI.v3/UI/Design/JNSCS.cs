using System;
using System.ComponentModel;
using System.Drawing;
using System.IO;
using System.Windows.Forms;
using Janus.Windows.UI.CommandBars;
using Janus.Windows.UI.Dock;
using Microsoft.Win32;

namespace Janus.Windows.UI.Design
{
	// Token: 0x020000C5 RID: 197
	[ToolboxItem(false)]
	internal partial class JNSCS : Form
	{
		// Token: 0x06001728 RID: 5928 RVA: 0x0009562A File Offset: 0x0009382A
		internal JNSCS()
		{
			this.a();
			base.AutoScaleMode = AutoScaleMode.None;
		}

		// Token: 0x0600172A RID: 5930 RVA: 0x00095660 File Offset: 0x00093860
		private void a()
		{
			this.a = new Container();
			ComponentResourceManager componentResourceManager = new ComponentResourceManager(typeof(JNSCS));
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
			this.a.Controls.Add(this.b);
			this.a.Controls.Add(this.a);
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
			this.b.Click += this.f;
			this.a.Anchor = (AnchorStyles.Bottom | AnchorStyles.Right);
			this.a.DialogResult = DialogResult.OK;
			this.a.Location = new Point(456, 12);
			this.a.Name = global::a.a("ᓋᓝᓗᒸᒴ");
			this.a.Size = new Size(80, 24);
			this.a.TabIndex = 0;
			this.a.Text = global::a.a("ᒸᒴ");
			this.a.Click += this.e;
			this.a.Controls.Add(this.a);
			this.a.Controls.Add(this.b);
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
			this.a.ImageStream = (ImageListStreamer)componentResourceManager.GetObject(global::a.a("ᓒᓌᓘᓗᓜᒗᒲᓖᓊᓐᓎᒼᓝᓛᓎᓊᓖ"));
			this.a.Images.SetKeyName(0, global::a.a(""));
			this.a.Images.SetKeyName(1, global::a.a(""));
			base.CancelButton = this.b;
			base.ClientSize = new Size(648, 398);
			base.Controls.Add(this.a);
			base.Controls.Add(this.a);
			this.Font = new Font(global::a.a("ᒽᓊᓑᓘᓖᓊ"), 8.25f, FontStyle.Regular, GraphicsUnit.Point, 0);
			base.Name = global::a.a("ᒬᓘᓖᓖᓊᓗᓍᒫᓊᓛᓜᒭᓎᓜᓒᓐᓗᓎᓛᒭᓒᓊᓕᓘᓐ");
			base.Padding = new Padding(4);
			base.ShowInTaskbar = false;
			this.a.ResumeLayout(false);
			this.a.ResumeLayout(false);
			base.ResumeLayout(false);
		}

		// Token: 0x0600172B RID: 5931 RVA: 0x00095B48 File Offset: 0x00093D48
		internal DialogResult a(UIPanelManager A_1)
		{
			DialogResult result;
			try
			{
				if (A_1 == null)
				{
					throw new ArgumentNullException();
				}
				this.a = A_1;
				this.Text = global::a.a("ᒹᓊᓗᓎᓕᒶᓊᓗᓊᓐᓎᓛᒉᒭᓎᓜᓒᓐᓗᓎᓛᒉᒖᒉ") + A_1.Site.Name;
				this.a(this.a.SelectedTab);
				this.c();
				DialogResult dialogResult = base.ShowDialog();
				result = dialogResult;
			}
			catch (Exception ex)
			{
				MessageBox.Show(ex.ToString());
				result = DialogResult.None;
			}
			return result;
		}

		// Token: 0x0600172C RID: 5932 RVA: 0x00095BCC File Offset: 0x00093DCC
		internal void a(UICommandManager A_1)
		{
			if (A_1 == null)
			{
				throw new ArgumentNullException();
			}
			this.a = A_1;
			this.Text = global::a.a("ᒬᓘᓖᓖᓊᓗᓍᒶᓊᓗᓊᓐᓎᓛᒉᒭᓎᓜᓒᓐᓗᓎᓛᒉᒖᒉ") + A_1.Site.Name;
			this.a(this.a.SelectedTab);
			this.b();
			base.ShowDialog();
		}

		// Token: 0x0600172D RID: 5933 RVA: 0x00095C28 File Offset: 0x00093E28
		private void b()
		{
			this.a = new MemoryStream();
			this.a.SaveLayoutFile(this.a);
			this.a.Position = 0L;
			this.a(this.a.Layouts, null);
			this.a = false;
		}

		// Token: 0x0600172E RID: 5934 RVA: 0x00095C78 File Offset: 0x00093E78
		private void c()
		{
			this.a = new MemoryStream();
			this.a.SaveLayoutFile(this.a);
			this.a.Position = 0L;
			this.a(this.a.Layouts, null);
			this.a = false;
		}

		// Token: 0x0600172F RID: 5935 RVA: 0x00095CC8 File Offset: 0x00093EC8
		private void a(UIPanelLayoutCollection A_1, int[] A_2)
		{
			for (int i = 0; i < A_1.Count; i++)
			{
				if (A_1[i].ChildLayouts.Count > 0)
				{
					int[] array;
					if (A_2 == null)
					{
						array = new int[]
						{
							i
						};
					}
					else
					{
						array = new int[A_2.Length + 1];
						for (int j = 0; j < A_2.Length; j++)
						{
							array[j] = A_2[j];
						}
						array[array.Length - 1] = i;
					}
					this.a(A_1[i].ChildLayouts, array);
				}
			}
		}

		// Token: 0x06001730 RID: 5936 RVA: 0x00095D48 File Offset: 0x00093F48
		private void a(UICommandBarsLayoutCollection A_1, int[] A_2)
		{
			for (int i = 0; i < A_1.Count; i++)
			{
				if (A_1[i].ChildLayouts.Count > 0)
				{
					int[] array;
					if (A_2 == null)
					{
						array = new int[]
						{
							i
						};
					}
					else
					{
						array = new int[A_2.Length + 1];
						for (int j = 0; j < A_2.Length; j++)
						{
							array[j] = A_2[j];
						}
						array[array.Length - 1] = i;
					}
					this.a(A_1[i].ChildLayouts, array);
				}
			}
		}

		// Token: 0x06001731 RID: 5937 RVA: 0x00095DC8 File Offset: 0x00093FC8
		private void d()
		{
			if (this.a != null)
			{
				this.a.Position = 0L;
				if (this.a != null)
				{
					this.a.LoadLayoutFile(this.a);
					this.a.Close();
					this.a = null;
					this.c();
					return;
				}
				this.a.LoadLayoutFile(this.a);
				this.a.Close();
				this.a = null;
				this.b();
			}
		}

		// Token: 0x06001732 RID: 5938 RVA: 0x00095E45 File Offset: 0x00094045
		private TabPage e()
		{
			return this.c;
		}

		// Token: 0x06001733 RID: 5939 RVA: 0x00095E50 File Offset: 0x00094050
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
						this.a(new JNSR());
						return;
					}
					if (name == global::a.a("ᓝᓊᓋᒰᓎᓗᓎᓛᓊᓕ"))
					{
						this.a(new JNSCG());
						return;
					}
				}
				this.a(null);
			}
		}

		// Token: 0x06001734 RID: 5940 RVA: 0x00095EEB File Offset: 0x000940EB
		private void a(object A_1, EventArgs A_2)
		{
			this.a(this.a.SelectedTab);
		}

		// Token: 0x06001735 RID: 5941 RVA: 0x00095EFE File Offset: 0x000940FE
		private JNSQ f()
		{
			return this.a;
		}

		// Token: 0x06001736 RID: 5942 RVA: 0x00095F08 File Offset: 0x00094108
		private void a(JNSQ A_1)
		{
			if (this.a != A_1)
			{
				if (this.a != null)
				{
					this.a.DisableCancel -= this.c;
					this.a.SelectTab -= this.b;
					this.a.DataChanged -= this.d;
					((Control)this.a).Dispose();
				}
				this.a = A_1;
				if (this.a != null)
				{
					((Control)this.a).Dock = DockStyle.Fill;
					if (this.a != null)
					{
						this.a.PanelManager = this.a;
					}
					else
					{
						this.a.CommandManager = this.a;
					}
					this.a.DisableCancel += this.c;
					this.a.SelectTab += this.b;
					this.a.DataChanged += this.d;
					this.a.SelectedTab.Controls.Add((Control)this.a);
				}
			}
		}

		// Token: 0x06001737 RID: 5943 RVA: 0x00096032 File Offset: 0x00094232
		private void b(object A_1, EventArgs A_2)
		{
			this.a.SelectedTab = this.a;
		}

		// Token: 0x06001738 RID: 5944 RVA: 0x00096045 File Offset: 0x00094245
		private void c(object A_1, EventArgs A_2)
		{
			this.b.Enabled = false;
		}

		// Token: 0x06001739 RID: 5945 RVA: 0x00096053 File Offset: 0x00094253
		private void d(object A_1, EventArgs A_2)
		{
			this.a = true;
		}

		// Token: 0x0600173A RID: 5946 RVA: 0x0009605C File Offset: 0x0009425C
		private void e(object A_1, EventArgs A_2)
		{
			try
			{
				this.a = false;
				base.Close();
			}
			catch (Exception ex)
			{
				MessageBox.Show(ex.ToString());
			}
		}

		// Token: 0x0600173B RID: 5947 RVA: 0x00096098 File Offset: 0x00094298
		protected override void OnClosing(CancelEventArgs e)
		{
			base.OnClosing(e);
			if (base.DialogResult != DialogResult.Cancel && this.a != null)
			{
				bool flag = this.a;
				if (!this.a.CommitChanges())
				{
					e.Cancel = true;
				}
				this.a = flag;
			}
			if (this.a && this.b.Enabled)
			{
				DialogResult dialogResult = MessageBox.Show(global::a.a("ᒼᓊᓟᓎᒉᒬᓑᓊᓗᓐᓎᓜᒨ"), global::a.a("ᒬᓘᓖᓖᓊᓗᓍᒫᓊᓛᓜᒉᒭᓎᓜᓒᓐᓗᓎᓛ"), MessageBoxButtons.YesNoCancel, MessageBoxIcon.Question, MessageBoxDefaultButton.Button1);
				if (dialogResult == DialogResult.Cancel)
				{
					e.Cancel = true;
				}
				else if (dialogResult == DialogResult.No)
				{
					this.d();
				}
				else
				{
					base.DialogResult = DialogResult.OK;
				}
			}
			try
			{
				if (this.a != null)
				{
					foreach (object obj in this.a.CommandBars)
					{
						UICommandBar uicommandBar = (UICommandBar)obj;
						uicommandBar.h(null);
						uicommandBar.h(-1);
						uicommandBar.a(null);
					}
				}
				RegistryKey registryKey = Registry.CurrentUser.CreateSubKey(global::a.a("ᒼᓘᓏᓝᓠᓊᓛᓎᓅᒳᓊᓗᓞᓜᒉᒼᓢᓜᓝᓎᓖᓜᓅᒬᓘᓖᓖᓊᓗᓍᒶᓊᓗᓊᓐᓎᓛᒉᒬᓘᓗᓝᓛᓘᓕ"));
				Rectangle empty = Rectangle.Empty;
				if (base.WindowState == FormWindowState.Normal)
				{
					registryKey.SetValue(global::a.a("ᓀᓒᓍᓝᓑ"), base.Width);
					registryKey.SetValue(global::a.a("ᒱᓎᓒᓐᓑᓝ"), base.Height);
					registryKey.SetValue(global::a.a("ᒽᓘᓙ"), base.Top);
					registryKey.SetValue(global::a.a("ᒵᓎᓏᓝ"), base.Left);
				}
				registryKey.SetValue(global::a.a("ᓀᓒᓗᓍᓘᓠᒉᒼᓝᓊᓝᓎ"), base.WindowState);
			}
			catch
			{
			}
		}

		// Token: 0x0600173C RID: 5948 RVA: 0x00096274 File Offset: 0x00094474
		protected override void OnLoad(EventArgs e)
		{
			base.OnLoad(e);
			try
			{
				RegistryKey registryKey = Registry.CurrentUser.CreateSubKey(global::a.a("ᒼᓘᓏᓝᓠᓊᓛᓎᓅᒳᓊᓗᓞᓜᒉᒼᓢᓜᓝᓎᓖᓜᓅᒬᓘᓖᓖᓊᓗᓍᒶᓊᓗᓊᓐᓎᓛᒉᒬᓘᓗᓝᓛᓘᓕ"));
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

		// Token: 0x0600173D RID: 5949 RVA: 0x000964AC File Offset: 0x000946AC
		private void f(object A_1, EventArgs A_2)
		{
			this.d();
			base.Close();
		}

		// Token: 0x04000905 RID: 2309
		private bool a;

		// Token: 0x04000906 RID: 2310
		private MemoryStream a;

		// Token: 0x04000907 RID: 2311
		private Panel a;

		// Token: 0x04000908 RID: 2312
		private TabControl a;

		// Token: 0x04000909 RID: 2313
		private TabPage a;

		// Token: 0x0400090A RID: 2314
		private TabPage b;

		// Token: 0x0400090B RID: 2315
		private Button a;

		// Token: 0x0400090C RID: 2316
		private Button b;

		// Token: 0x0400090D RID: 2317
		private ImageList a;

		// Token: 0x0400090E RID: 2318
		private UICommandManager a;

		// Token: 0x0400090F RID: 2319
		private UIPanelManager a;

		// Token: 0x04000910 RID: 2320
		private TabPage c;

		// Token: 0x04000911 RID: 2321
		private JNSQ a;
	}
}
