using System;
using System.Collections;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;
using Janus.Windows.GridEX.EditControls;
using Microsoft.Win32;

namespace Janus.Windows.GridEX.Design.Designer
{
	// Token: 0x020000C1 RID: 193
	internal partial class JNSCA : Form
	{
		// Token: 0x060014EE RID: 5358 RVA: 0x00081B74 File Offset: 0x0007FD74
		internal JNSCA()
		{
			this.b();
		}

		// Token: 0x060014F0 RID: 5360 RVA: 0x00081BA1 File Offset: 0x0007FDA1
		internal void a(MultiColumnCombo A_1)
		{
			if (A_1 == null)
			{
				throw new ArgumentNullException();
			}
			this.b = A_1;
			this.Text = global::a.a("ᒭᓛᓘᓙᒭᓘᓠᓗᒉᒬᓘᓗᓝᓛᓘᓕᒉᒭᓎᓜᓒᓐᓗᓎᓛᒉᒖᒉ") + A_1.Name;
			this.a();
			base.ShowDialog();
		}

		// Token: 0x060014F1 RID: 5361 RVA: 0x00081BDB File Offset: 0x0007FDDB
		internal void a(CheckedComboBox A_1)
		{
			if (A_1 == null)
			{
				throw new ArgumentNullException();
			}
			this.a = A_1;
			this.Text = global::a.a("ᒭᓛᓘᓙᒭᓘᓠᓗᒉᒬᓘᓗᓝᓛᓘᓕᒉᒭᓎᓜᓒᓐᓗᓎᓛᒉᒖᒉ") + this.a.Name;
			this.a();
			base.ShowDialog();
		}

		// Token: 0x060014F2 RID: 5362 RVA: 0x00081C1C File Offset: 0x0007FE1C
		private void a()
		{
			this.a = new JNSCM();
			this.a.Dock = DockStyle.Fill;
			if (this.b != null)
			{
				((JNSH)this.a).GridEX = this.b.DropDownList;
			}
			else if (this.a != null)
			{
				((JNSH)this.a).GridEX = this.a.DropDownList;
			}
			this.a.Controls.Add(this.a);
		}

		// Token: 0x060014F3 RID: 5363 RVA: 0x00081C94 File Offset: 0x0007FE94
		private void b()
		{
			GridEXLayout gridEXLayout = new GridEXLayout();
			this.a = new Panel();
			this.a = new Button();
			this.b = new Button();
			this.c = new Button();
			this.a = new MultiColumnCombo();
			base.SuspendLayout();
			this.a.Anchor = (AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right);
			this.a.Location = new Point(4, 4);
			this.a.Name = global::a.a("ᓙᓊᓗᓎᓕᒚ");
			this.a.Size = new Size(620, 343);
			this.a.TabIndex = 0;
			this.a.Anchor = (AnchorStyles.Bottom | AnchorStyles.Right);
			this.a.DialogResult = DialogResult.OK;
			this.a.Location = new Point(460, 355);
			this.a.Name = global::a.a("ᓋᓝᓗᒸᒴ");
			this.a.Size = new Size(80, 28);
			this.a.TabIndex = 2;
			this.a.Text = global::a.a("ᒸᒴ");
			this.a.Click += this.a;
			this.b.Anchor = (AnchorStyles.Bottom | AnchorStyles.Right);
			this.b.DialogResult = DialogResult.Cancel;
			this.b.Location = new Point(544, 355);
			this.b.Name = global::a.a("ᓋᓝᓗᒬᓊᓗᓌᓎᓕ");
			this.b.Size = new Size(80, 28);
			this.b.TabIndex = 3;
			this.b.Text = global::a.a("ᒬᓊᓗᓌᓎᓕ");
			this.b.Click += this.b;
			this.c.Anchor = (AnchorStyles.Bottom | AnchorStyles.Right);
			this.c.Location = new Point(376, 355);
			this.c.Name = global::a.a("ᓋᓝᓗᒹᓛᓎᓟᓒᓎᓠ");
			this.c.Size = new Size(80, 28);
			this.c.TabIndex = 4;
			this.c.Text = global::a.a("ᒹᓛᓎᓟᓒᓎᓠᒗᒗᒗ");
			this.c.Click += this.c;
			this.c.MouseDown += this.a;
			this.a.Anchor = (AnchorStyles.Bottom | AnchorStyles.Right);
			this.a.BackColor = SystemColors.Window;
			this.a.ControlStyle.ButtonAppearance = ButtonAppearance.Regular;
			gridEXLayout.LayoutString = global::a.a("ᒥᒰᓛᓒᓍᒮᓁᒵᓊᓢᓘᓞᓝᒭᓊᓝᓊᒧᒥᒻᓘᓘᓝᒽᓊᓋᓕᓎᒧᒥᒰᓛᓘᓞᓙᒬᓘᓗᓍᓒᓝᓒᓘᓗᒉᒲᒭᒦᒋᒋᒉᒘᒧᒥᒘᒻᓘᓘᓝᒽᓊᓋᓕᓎᒧᒥᓀᓊᓝᓎᓛᓖᓊᓛᓔᒲᓖᓊᓐᓎᒉᒘᒧᒥᒫᓊᓌᓔᒬᓘᓕᓘᓛᒧᒬᓘᓗᓝᓛᓘᓕᒵᓒᓐᓑᓝᒥᒘᒫᓊᓌᓔᒬᓘᓕᓘᓛᒧᒥᒪᓕᓕᓘᓠᒮᓍᓒᓝᒧᒯᓊᓕᓜᓎᒥᒘᒪᓕᓕᓘᓠᒮᓍᓒᓝᒧᒥᒮᓡᓙᓊᓗᓍᓊᓋᓕᓎᒰᓛᓘᓞᓙᓜᒧᒯᓊᓕᓜᓎᒥᒘᒮᓡᓙᓊᓗᓍᓊᓋᓕᓎᒰᓛᓘᓞᓙᓜᒧᒥᒰᓛᓘᓞᓙᒫᓢᒫᓘᓡᒿᓒᓜᓒᓋᓕᓎᒧᒯᓊᓕᓜᓎᒥᒘᒰᓛᓘᓞᓙᒫᓢᒫᓘᓡᒿᓒᓜᓒᓋᓕᓎᒧᒥᒱᓒᓍᓎᒼᓎᓕᓎᓌᓝᓒᓘᓗᒧᒱᓒᓐᓑᓕᓒᓐᓑᓝᒥᒘᒱᓒᓍᓎᒼᓎᓕᓎᓌᓝᓒᓘᓗᒧᒥᒘᒰᓛᓒᓍᒮᓁᒵᓊᓢᓘᓞᓝᒭᓊᓝᓊᒧ");
			this.a.DesignTimeLayout = gridEXLayout;
			this.a.DisplayMember = global::a.a("");
			this.a.ForeColor = SystemColors.WindowText;
			this.a.ImageVerticalAlignment = ImageVerticalAlignment.Center;
			this.a.Location = new Point(376, 360);
			this.a.Name = global::a.a("ᓖᓞᓕᓝᓒᒬᓘᓕᓞᓖᓗᒬᓘᓖᓋᓘᒚ");
			this.a.Size = new Size(72, 20);
			this.a.TabIndex = 5;
			this.a.ValueMember = global::a.a("");
			this.a.Enter += this.d;
			this.a.CloseUp += this.e;
			base.AcceptButton = this.a;
			base.CancelButton = this.b;
			base.ClientSize = new Size(628, 389);
			base.Controls.AddRange(new Control[]
			{
				this.b,
				this.a,
				this.a,
				this.c,
				this.a
			});
			base.Name = global::a.a("ᒭᓛᓘᓙᒭᓘᓠᓗᒭᓎᓜᓒᓐᓗᓎᓛᒭᓒᓊᓕᓘᓐ");
			this.Text = global::a.a("ᒭᓛᓘᓙᒉᒭᓘᓠᓗᒉᒭᓎᓜᓒᓐᓗᓎᓛ");
			base.ResumeLayout(false);
		}

		// Token: 0x060014F4 RID: 5364 RVA: 0x000820A6 File Offset: 0x000802A6
		private void a(object A_1, EventArgs A_2)
		{
			((JNSH)this.a).CommitChanges();
			base.Close();
		}

		// Token: 0x060014F5 RID: 5365 RVA: 0x000820BA File Offset: 0x000802BA
		private void b(object A_1, EventArgs A_2)
		{
			base.Close();
		}

		// Token: 0x060014F6 RID: 5366 RVA: 0x000820C4 File Offset: 0x000802C4
		private void c(object A_1, EventArgs A_2)
		{
			((JNSH)this.a).CommitChanges();
			if (this.b != null)
			{
				this.a.DesignTimeLayout = this.b.DesignTimeLayout;
			}
			else if (this.a.DesignTimeLayout != null)
			{
				this.a.DesignTimeLayout = this.a.DesignTimeLayout;
			}
			ArrayList arrayList = new ArrayList();
			arrayList.Add(new object());
			this.a.DataSource = arrayList;
			this.a.DroppedDown = !this.a.DroppedDown;
			if (this.a.DroppedDown)
			{
				this.a.DropDownList.Capture = true;
			}
		}

		// Token: 0x060014F7 RID: 5367 RVA: 0x00082178 File Offset: 0x00080378
		protected override void OnClosing(CancelEventArgs e)
		{
			base.OnClosing(e);
			try
			{
				RegistryKey registryKey = Registry.CurrentUser.CreateSubKey(global::a.a("ᒼᓘᓏᓝᓠᓊᓛᓎᓅᒳᓊᓗᓞᓜᒉᒼᓢᓜᓝᓎᓖᓜᓅᒶᓞᓕᓝᓒᒬᓘᓕᓞᓖᓗᒬᓘᓖᓋᓘᒉᒬᓘᓗᓝᓛᓘᓕ"));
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

		// Token: 0x060014F8 RID: 5368 RVA: 0x00082244 File Offset: 0x00080444
		protected override void OnLoad(EventArgs e)
		{
			base.OnLoad(e);
			try
			{
				RegistryKey registryKey = Registry.CurrentUser.CreateSubKey(global::a.a("ᒼᓘᓏᓝᓠᓊᓛᓎᓅᒳᓊᓗᓞᓜᒉᒼᓢᓜᓝᓎᓖᓜᓅᒶᓞᓕᓝᓒᒬᓘᓕᓞᓖᓗᒬᓘᓖᓋᓘᒉᒬᓘᓗᓝᓛᓘᓕ"));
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

		// Token: 0x060014F9 RID: 5369 RVA: 0x000824A4 File Offset: 0x000806A4
		private void a(object A_1, MouseEventArgs A_2)
		{
		}

		// Token: 0x060014FA RID: 5370 RVA: 0x000824A6 File Offset: 0x000806A6
		private void d(object A_1, EventArgs A_2)
		{
		}

		// Token: 0x060014FB RID: 5371 RVA: 0x000824A8 File Offset: 0x000806A8
		private void e(object A_1, EventArgs A_2)
		{
			this.c.Focus();
		}

		// Token: 0x0400077C RID: 1916
		private Panel a;

		// Token: 0x0400077D RID: 1917
		private Button a;

		// Token: 0x0400077E RID: 1918
		private Button b;

		// Token: 0x0400077F RID: 1919
		private Button c;

		// Token: 0x04000780 RID: 1920
		private MultiColumnCombo a;

		// Token: 0x04000781 RID: 1921
		private MultiColumnCombo b;

		// Token: 0x04000782 RID: 1922
		private CheckedComboBox a;

		// Token: 0x04000783 RID: 1923
		private JNSCM a;
	}
}
