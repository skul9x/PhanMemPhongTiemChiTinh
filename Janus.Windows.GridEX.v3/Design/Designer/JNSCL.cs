using System;
using System.Collections;
using System.ComponentModel;
using System.Drawing;
using System.IO;
using System.Windows.Forms;
using Microsoft.Win32;

namespace Janus.Windows.GridEX.Design.Designer
{
	// Token: 0x0200018C RID: 396
	[ToolboxItem(false)]
	internal partial class JNSCL : Form
	{
		// Token: 0x06001B5B RID: 7003 RVA: 0x000A26F4 File Offset: 0x000A08F4
		internal JNSCL()
		{
			this.a();
			base.AutoScaleMode = AutoScaleMode.None;
		}

		// Token: 0x06001B5D RID: 7005 RVA: 0x000A2728 File Offset: 0x000A0928
		private void a()
		{
			this.a = new Container();
			ComponentResourceManager componentResourceManager = new ComponentResourceManager(typeof(JNSCL));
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
			this.a.Controls.Add(this.c);
			this.a.Controls.Add(this.b);
			this.a.Controls.Add(this.a);
			this.a.Dock = DockStyle.Bottom;
			this.a.Location = new Point(4, 350);
			this.a.Name = global::a.a("ᓙᓊᓗᓎᓕᒚ");
			this.a.Size = new Size(640, 44);
			this.a.TabIndex = 2;
			this.c.Anchor = (AnchorStyles.Bottom | AnchorStyles.Right);
			this.c.Enabled = false;
			this.c.Font = new Font(global::a.a("ᒽᓊᓑᓘᓖᓊ"), 8.25f, FontStyle.Regular, GraphicsUnit.Point, 0);
			this.c.Location = new Point(560, 12);
			this.c.Name = global::a.a("ᓋᓝᓗᒪᓙᓙᓕᓢ");
			this.c.Size = new Size(80, 24);
			this.c.TabIndex = 2;
			this.c.Text = global::a.a("ᒪᓙᓙᓕᓢ");
			this.c.Click += this.f;
			this.b.Anchor = (AnchorStyles.Bottom | AnchorStyles.Right);
			this.b.DialogResult = DialogResult.Cancel;
			this.b.Location = new Point(476, 12);
			this.b.Name = global::a.a("ᓋᓝᓗᒬᓊᓗᓌᓎᓕ");
			this.b.Size = new Size(80, 24);
			this.b.TabIndex = 1;
			this.b.Text = global::a.a("ᒬᓊᓗᓌᓎᓕ");
			this.b.Click += this.e;
			this.a.Anchor = (AnchorStyles.Bottom | AnchorStyles.Right);
			this.a.DialogResult = DialogResult.OK;
			this.a.Location = new Point(392, 12);
			this.a.Name = global::a.a("ᓋᓝᓗᒸᒴ");
			this.a.Size = new Size(80, 24);
			this.a.TabIndex = 0;
			this.a.Text = global::a.a("ᒸᒴ");
			this.a.Click += this.d;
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
			this.a.TransparentColor = Color.Transparent;
			this.a.Images.SetKeyName(0, global::a.a(""));
			this.a.Images.SetKeyName(1, global::a.a(""));
			base.ClientSize = new Size(648, 398);
			base.Controls.Add(this.a);
			base.Controls.Add(this.a);
			this.Font = new Font(global::a.a("ᒽᓊᓑᓘᓖᓊ"), 8.25f, FontStyle.Regular, GraphicsUnit.Point, 0);
			base.Icon = (Icon)componentResourceManager.GetObject(global::a.a("ᒍᓝᓑᓒᓜᒗᒲᓌᓘᓗ"));
			base.Name = global::a.a("ᒰᓛᓒᓍᒮᓁᒭᓎᓜᓒᓐᓗᓎᓛᒭᓒᓊᓕᓘᓐ");
			base.Padding = new Padding(4);
			this.a.ResumeLayout(false);
			this.a.ResumeLayout(false);
			base.ResumeLayout(false);
		}

		// Token: 0x06001B5E RID: 7006 RVA: 0x000A2CFC File Offset: 0x000A0EFC
		internal void a(GridEX A_1)
		{
			if (A_1 == null)
			{
				throw new ArgumentNullException();
			}
			this.a = A_1;
			this.Text = global::a.a("ᒳᓊᓗᓞᓜᒉᒰᓛᓒᓍᒮᓁᒉᓟᒜᒉᒬᓘᓗᓝᓛᓘᓕᒉᒭᓎᓜᓒᓐᓗᓎᓛᒉᒖᒉ") + A_1.Name;
			this.a(this.a.SelectedTab);
			this.f();
			base.ShowDialog();
		}

		// Token: 0x06001B5F RID: 7007 RVA: 0x000A2D52 File Offset: 0x000A0F52
		private TabPage b()
		{
			return this.c;
		}

		// Token: 0x06001B60 RID: 7008 RVA: 0x000A2D5C File Offset: 0x000A0F5C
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
						this.a(new JNSCX());
						return;
					}
					if (name == global::a.a("ᓝᓊᓋᒰᓎᓗᓎᓛᓊᓕ"))
					{
						this.a(new JNSCM());
						return;
					}
				}
				this.a(null);
			}
		}

		// Token: 0x06001B61 RID: 7009 RVA: 0x000A2DF7 File Offset: 0x000A0FF7
		private void a(object A_1, EventArgs A_2)
		{
			this.a(this.a.SelectedTab);
		}

		// Token: 0x06001B62 RID: 7010 RVA: 0x000A2E0A File Offset: 0x000A100A
		private JNSH c()
		{
			return this.a;
		}

		// Token: 0x06001B63 RID: 7011 RVA: 0x000A2E14 File Offset: 0x000A1014
		private void a(JNSH A_1)
		{
			if (this.a != A_1)
			{
				if (this.a != null)
				{
					this.a.SelectTab -= this.b;
					this.a.DataChanged -= this.c;
					((Control)this.a).Dispose();
				}
				this.a = A_1;
				if (this.a != null)
				{
					((Control)this.a).Dock = DockStyle.Fill;
					this.a.SelectTab += this.b;
					this.a.DataChanged += this.c;
					this.a.SelectedTab.Controls.Add((Control)this.a);
					this.a.GridEX = this.a;
				}
			}
		}

		// Token: 0x06001B64 RID: 7012 RVA: 0x000A2EF2 File Offset: 0x000A10F2
		private void b(object A_1, EventArgs A_2)
		{
			this.a.SelectedTab = this.a;
		}

		// Token: 0x06001B65 RID: 7013 RVA: 0x000A2F05 File Offset: 0x000A1105
		private void c(object A_1, EventArgs A_2)
		{
			this.a = true;
			this.c.Enabled = true;
		}

		// Token: 0x06001B66 RID: 7014 RVA: 0x000A2F1A File Offset: 0x000A111A
		private void d(object A_1, EventArgs A_2)
		{
			this.a = false;
			base.Close();
		}

		// Token: 0x06001B67 RID: 7015 RVA: 0x000A2F2C File Offset: 0x000A112C
		protected override void OnClosing(CancelEventArgs e)
		{
			base.OnClosing(e);
			if (base.DialogResult != DialogResult.Cancel && this.a != null && !this.a.CommitChanges())
			{
				e.Cancel = true;
			}
			if (this.a)
			{
				DialogResult dialogResult = MessageBox.Show(global::a.a("ᒼᓊᓟᓎᒉᒬᓑᓊᓗᓐᓎᓜᒨ"), global::a.a("ᒰᓛᓒᓍᒮᓁᒉᒭᓎᓜᓒᓐᓗᓎᓛ"), MessageBoxButtons.YesNoCancel, MessageBoxIcon.Question, MessageBoxDefaultButton.Button1);
				if (dialogResult == DialogResult.Cancel)
				{
					e.Cancel = true;
				}
				else if (dialogResult == DialogResult.No)
				{
					this.d();
				}
			}
			else if (this.b)
			{
				base.DialogResult = DialogResult.OK;
			}
			if (this.c() != null)
			{
				this.c().Unload();
			}
			try
			{
				RegistryKey registryKey = Registry.CurrentUser.CreateSubKey(global::a.a("ᒼᓘᓏᓝᓠᓊᓛᓎᓅᒳᓊᓗᓞᓜᒉᒼᓢᓜᓝᓎᓖᓜᓅᒰᓛᓒᓍᒮᓁᒉᒬᓘᓗᓝᓛᓘᓕ"));
				Rectangle empty = Rectangle.Empty;
				if (base.WindowState != FormWindowState.Maximized)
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

		// Token: 0x06001B68 RID: 7016 RVA: 0x000A3088 File Offset: 0x000A1288
		protected override void OnLoad(EventArgs e)
		{
			base.OnLoad(e);
			try
			{
				RegistryKey registryKey = Registry.CurrentUser.CreateSubKey(global::a.a("ᒼᓘᓏᓝᓠᓊᓛᓎᓅᒳᓊᓗᓞᓜᒉᒼᓢᓜᓝᓎᓖᓜᓅᒰᓛᓒᓍᒮᓁᒉᒬᓘᓗᓝᓛᓘᓕ"));
				base.WindowState = (FormWindowState)Enum.Parse(typeof(FormWindowState), (string)registryKey.GetValue(global::a.a("ᓀᓒᓗᓍᓘᓠᒉᒼᓝᓊᓝᓎ"), global::a.a("ᒷᓘᓛᓖᓊᓕ")));
				if (base.WindowState == FormWindowState.Minimized)
				{
					base.WindowState = FormWindowState.Normal;
				}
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

		// Token: 0x06001B69 RID: 7017 RVA: 0x000A32E8 File Offset: 0x000A14E8
		private void e(object A_1, EventArgs A_2)
		{
			this.d();
			base.Close();
		}

		// Token: 0x06001B6A RID: 7018 RVA: 0x000A32F6 File Offset: 0x000A14F6
		private void f(object A_1, EventArgs A_2)
		{
			if (this.a != null && !this.a.CommitChanges())
			{
				return;
			}
			this.e();
			this.b = true;
		}

		// Token: 0x06001B6B RID: 7019 RVA: 0x000A331C File Offset: 0x000A151C
		private void d()
		{
			if (this.a != null)
			{
				this.a.LoadLayoutFile(this.a);
				foreach (object obj in this.a)
				{
					JNSCL.a a_ = (JNSCL.a)obj;
					this.a(a_);
				}
				this.e();
			}
		}

		// Token: 0x06001B6C RID: 7020 RVA: 0x000A3394 File Offset: 0x000A1594
		private void a(JNSCL.a A_1)
		{
			GridEXLayoutCollection gridEXLayoutCollection = this.a.Layouts;
			int index = A_1.a[A_1.a.Length - 1];
			for (int i = 1; i < A_1.a.Length; i++)
			{
				gridEXLayoutCollection = gridEXLayoutCollection[A_1.a[i - 1]].ChildLayouts;
			}
			gridEXLayoutCollection[index].c = A_1.a;
			gridEXLayoutCollection[index].b = A_1.a;
			if (this.a.CurrentLayout == gridEXLayoutCollection[index])
			{
				this.a.SetDataBinding(A_1.a, A_1.a);
			}
		}

		// Token: 0x06001B6D RID: 7021 RVA: 0x000A343F File Offset: 0x000A163F
		private void e()
		{
			if (this.a != null)
			{
				this.a.Close();
				this.a = null;
				this.f();
				this.c.Enabled = false;
			}
		}

		// Token: 0x06001B6E RID: 7022 RVA: 0x000A3470 File Offset: 0x000A1670
		private void f()
		{
			this.a = new MemoryStream();
			this.a.SaveLayoutFile(this.a);
			this.a.Position = 0L;
			this.a = new ArrayList();
			this.a(this.a, this.a.Layouts, null);
			this.a = false;
		}

		// Token: 0x06001B6F RID: 7023 RVA: 0x000A34D0 File Offset: 0x000A16D0
		private void a(ArrayList A_1, GridEXLayoutCollection A_2, int[] A_3)
		{
			for (int i = 0; i < A_2.Count; i++)
			{
				A_1.Add(this.a(A_3, i, A_2[i]));
				if (A_2[i].ChildLayouts.Count > 0)
				{
					int[] array;
					if (A_3 == null)
					{
						array = new int[]
						{
							i
						};
					}
					else
					{
						array = new int[A_3.Length + 1];
						for (int j = 0; j < A_3.Length; j++)
						{
							array[j] = A_3[j];
						}
						array[array.Length - 1] = i;
					}
					this.a(A_1, A_2[i].ChildLayouts, array);
				}
			}
		}

		// Token: 0x06001B70 RID: 7024 RVA: 0x000A3570 File Offset: 0x000A1770
		private JNSCL.a a(int[] A_1, int A_2, GridEXLayout A_3)
		{
			JNSCL.a result = default(JNSCL.a);
			if (A_1 == null)
			{
				result.a = new int[]
				{
					A_2
				};
			}
			else
			{
				result.a = new int[A_1.Length + 1];
				for (int i = 0; i < A_1.Length; i++)
				{
					result.a[i] = A_1[i];
				}
				result.a[result.a.Length - 1] = A_2;
			}
			result.a = A_3.DataMember;
			result.a = A_3.b;
			return result;
		}

		// Token: 0x04000B67 RID: 2919
		private MemoryStream a;

		// Token: 0x04000B69 RID: 2921
		private Panel a;

		// Token: 0x04000B6A RID: 2922
		private TabControl a;

		// Token: 0x04000B6B RID: 2923
		private TabPage a;

		// Token: 0x04000B6C RID: 2924
		private TabPage b;

		// Token: 0x04000B6D RID: 2925
		private Button a;

		// Token: 0x04000B6E RID: 2926
		private Button b;

		// Token: 0x04000B6F RID: 2927
		private ImageList a;

		// Token: 0x04000B70 RID: 2928
		private Button c;

		// Token: 0x04000B71 RID: 2929
		private GridEX a;

		// Token: 0x04000B72 RID: 2930
		private TabPage c;

		// Token: 0x04000B73 RID: 2931
		private JNSH a;

		// Token: 0x04000B74 RID: 2932
		private bool a;

		// Token: 0x04000B75 RID: 2933
		private bool b;

		// Token: 0x04000B76 RID: 2934
		private ArrayList a;

		// Token: 0x0200018D RID: 397
		private struct a
		{
			// Token: 0x04000B77 RID: 2935
			internal int[] a;

			// Token: 0x04000B78 RID: 2936
			internal object a;

			// Token: 0x04000B79 RID: 2937
			internal string a;
		}
	}
}
