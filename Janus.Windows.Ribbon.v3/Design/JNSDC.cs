using System;
using System.ComponentModel;
using System.Drawing;
using System.IO;
using System.Windows.Forms;
using Microsoft.Win32;

namespace Janus.Windows.Ribbon.Design
{
	// Token: 0x02000037 RID: 55
	[ToolboxItem(false)]
	internal partial class JNSDC : Form
	{
		// Token: 0x0600075E RID: 1886 RVA: 0x00031922 File Offset: 0x0002FB22
		internal JNSDC()
		{
			this.a();
			base.AutoScaleMode = AutoScaleMode.None;
		}

		// Token: 0x06000760 RID: 1888 RVA: 0x00031958 File Offset: 0x0002FB58
		private void a()
		{
			this.a = new Container();
			ComponentResourceManager componentResourceManager = new ComponentResourceManager(typeof(JNSDC));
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
			base.Name = global::a.a("ᒻᓒᓋᓋᓘᓗᒭᓎᓜᓒᓐᓗᓎᓛᒭᓒᓊᓕᓘᓐ");
			base.Padding = new Padding(4);
			base.ShowInTaskbar = false;
			this.a.ResumeLayout(false);
			this.a.ResumeLayout(false);
			base.ResumeLayout(false);
		}

		// Token: 0x06000761 RID: 1889 RVA: 0x00031E40 File Offset: 0x00030040
		internal DialogResult a(RibbonStatusBar A_1)
		{
			DialogResult result;
			try
			{
				this.a = A_1;
				this.Text = global::a.a("ᒼᓝᓊᓝᓞᓜᒫᓊᓛᒉᒭᓎᓜᓒᓐᓗᓎᓛᒉᒖᒉ");
				if (this.a.Site != null)
				{
					this.Text += A_1.Site.Name;
				}
				this.a(this.a.SelectedTab);
				this.a.TabPages.Remove(this.b);
				this.b.Enabled = false;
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

		// Token: 0x06000762 RID: 1890 RVA: 0x00031EF0 File Offset: 0x000300F0
		internal DialogResult a(Ribbon A_1)
		{
			DialogResult result;
			try
			{
				if (A_1 == null)
				{
					throw new ArgumentNullException();
				}
				this.a = A_1;
				if (this.a.Site != null)
				{
					this.Text = global::a.a("ᒻᓒᓋᓋᓘᓗᒉᒭᓎᓜᓒᓐᓗᓎᓛᒉᒖᒉ") + A_1.Site.Name;
				}
				else
				{
					this.Text = global::a.a("ᒻᓒᓋᓋᓘᓗᒉᒭᓎᓜᓒᓐᓗᓎᓛᒉᒖᒉ");
				}
				this.a(this.a.SelectedTab);
				this.b();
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

		// Token: 0x06000763 RID: 1891 RVA: 0x00031F90 File Offset: 0x00030190
		private void b()
		{
			this.a = new MemoryStream();
			this.a.SaveLayoutFile(this.a);
			this.a.Position = 0L;
			this.a(this.a.Layouts, null);
			this.a = false;
		}

		// Token: 0x06000764 RID: 1892 RVA: 0x00031FE0 File Offset: 0x000301E0
		private void a(RibbonLayoutCollection A_1, int[] A_2)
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

		// Token: 0x06000765 RID: 1893 RVA: 0x00032060 File Offset: 0x00030260
		private void c()
		{
			if (this.a != null)
			{
				this.a.Position = 0L;
				if (this.a != null)
				{
					this.a.LoadLayoutFile(this.a);
					this.a.Close();
					this.a = null;
					this.b();
				}
			}
		}

		// Token: 0x06000766 RID: 1894 RVA: 0x000320B3 File Offset: 0x000302B3
		private TabPage d()
		{
			return this.c;
		}

		// Token: 0x06000767 RID: 1895 RVA: 0x000320BC File Offset: 0x000302BC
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
						this.a(new JNSO());
						return;
					}
					if (name == global::a.a("ᓝᓊᓋᒰᓎᓗᓎᓛᓊᓕ"))
					{
						this.a(new JNSAK());
						return;
					}
				}
				this.a(null);
			}
		}

		// Token: 0x06000768 RID: 1896 RVA: 0x00032157 File Offset: 0x00030357
		private void a(object A_1, EventArgs A_2)
		{
			this.a(this.a.SelectedTab);
		}

		// Token: 0x06000769 RID: 1897 RVA: 0x0003216A File Offset: 0x0003036A
		private JNSN e()
		{
			return this.a;
		}

		// Token: 0x0600076A RID: 1898 RVA: 0x00032174 File Offset: 0x00030374
		private void a(JNSN A_1)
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
						this.a.Ribbon = this.a;
					}
					else
					{
						this.a.StatusBar = this.a;
					}
					this.a.DisableCancel += this.c;
					this.a.SelectTab += this.b;
					this.a.DataChanged += this.d;
					this.a.SelectedTab.Controls.Add((Control)this.a);
				}
			}
		}

		// Token: 0x0600076B RID: 1899 RVA: 0x0003229E File Offset: 0x0003049E
		private void b(object A_1, EventArgs A_2)
		{
			this.a.SelectedTab = this.a;
		}

		// Token: 0x0600076C RID: 1900 RVA: 0x000322B1 File Offset: 0x000304B1
		private void c(object A_1, EventArgs A_2)
		{
			this.b.Enabled = false;
		}

		// Token: 0x0600076D RID: 1901 RVA: 0x000322BF File Offset: 0x000304BF
		private void d(object A_1, EventArgs A_2)
		{
			this.a = true;
		}

		// Token: 0x0600076E RID: 1902 RVA: 0x000322C8 File Offset: 0x000304C8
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

		// Token: 0x0600076F RID: 1903 RVA: 0x00032304 File Offset: 0x00030504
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
				DialogResult dialogResult = MessageBox.Show(global::a.a("ᒼᓊᓟᓎᒉᒬᓑᓊᓗᓐᓎᓜᒨ"), global::a.a("ᒻᓒᓋᓋᓘᓗᒉᒭᓎᓜᓒᓐᓗᓎᓛ"), MessageBoxButtons.YesNoCancel, MessageBoxIcon.Question, MessageBoxDefaultButton.Button1);
				if (dialogResult == DialogResult.Cancel)
				{
					e.Cancel = true;
				}
				else if (dialogResult == DialogResult.No)
				{
					this.c();
				}
				else
				{
					base.DialogResult = DialogResult.OK;
				}
			}
			try
			{
				RegistryKey registryKey = Registry.CurrentUser.CreateSubKey(global::a.a("ᒼᓘᓏᓝᓠᓊᓛᓎᓅᒳᓊᓗᓞᓜᒉᒼᓢᓜᓝᓎᓖᓜᓅᒻᓒᓋᓋᓘᓗᒉᒬᓘᓗᓝᓛᓘᓕ"));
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

		// Token: 0x06000770 RID: 1904 RVA: 0x00032460 File Offset: 0x00030660
		protected override void OnLoad(EventArgs e)
		{
			base.OnLoad(e);
			try
			{
				RegistryKey registryKey = Registry.CurrentUser.CreateSubKey(global::a.a("ᒼᓘᓏᓝᓠᓊᓛᓎᓅᒳᓊᓗᓞᓜᒉᒼᓢᓜᓝᓎᓖᓜᓅᒻᓒᓋᓋᓘᓗᒉᒬᓘᓗᓝᓛᓘᓕ"));
				Rectangle empty = Rectangle.Empty;
				string text = (string)registryKey.GetValue(global::a.a("ᓀᓒᓗᓍᓘᓠᒉᒼᓝᓊᓝᓎ"), FormWindowState.Normal);
				if (text == global::a.a("ᒷᓘᓛᓖᓊᓕ"))
				{
					empty.Width = (int)registryKey.GetValue(global::a.a("ᓀᓒᓍᓝᓑ"), base.Width);
					empty.Height = (int)registryKey.GetValue(global::a.a("ᒱᓎᓒᓐᓑᓝ"), base.Height);
					empty.Y = (int)registryKey.GetValue(global::a.a("ᒽᓘᓙ"), base.Top);
					empty.X = (int)registryKey.GetValue(global::a.a("ᒵᓎᓏᓝ"), base.Left);
					Rectangle virtualScreen = SystemInformation.VirtualScreen;
					if (empty.Right > virtualScreen.Right)
					{
						empty.X = empty.Right - empty.Width;
					}
					if (empty.X < virtualScreen.Left)
					{
						empty.X = SystemInformation.VirtualScreen.Left;
					}
					if (empty.Y + empty.Height > virtualScreen.Bottom)
					{
						if (empty.Y > virtualScreen.Bottom - empty.Bottom)
						{
							empty.Y -= empty.Height;
							if (empty.Y < SystemInformation.VirtualScreen.Top)
							{
								empty.Y = SystemInformation.VirtualScreen.Top;
							}
						}
						else
						{
							empty.Height = virtualScreen.Bottom - empty.Bottom;
						}
					}
					base.Bounds = empty;
				}
				else if (text == global::a.a("ᒶᓊᓡᓒᓖᓒᓣᓎᓍ"))
				{
					base.WindowState = FormWindowState.Maximized;
				}
			}
			catch
			{
			}
		}

		// Token: 0x06000771 RID: 1905 RVA: 0x0003267C File Offset: 0x0003087C
		private void f(object A_1, EventArgs A_2)
		{
			this.c();
			base.Close();
		}

		// Token: 0x04000479 RID: 1145
		private bool a;

		// Token: 0x0400047A RID: 1146
		private MemoryStream a;

		// Token: 0x0400047B RID: 1147
		private Panel a;

		// Token: 0x0400047C RID: 1148
		private TabControl a;

		// Token: 0x0400047D RID: 1149
		private TabPage a;

		// Token: 0x0400047E RID: 1150
		private TabPage b;

		// Token: 0x0400047F RID: 1151
		private Button a;

		// Token: 0x04000480 RID: 1152
		private Button b;

		// Token: 0x04000481 RID: 1153
		private ImageList a;

		// Token: 0x04000482 RID: 1154
		private Ribbon a;

		// Token: 0x04000483 RID: 1155
		private RibbonStatusBar a;

		// Token: 0x04000484 RID: 1156
		private TabPage c;

		// Token: 0x04000485 RID: 1157
		private JNSN a;
	}
}
