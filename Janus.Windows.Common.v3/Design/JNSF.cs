using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;

namespace Janus.Windows.Common.Design
{
	// Token: 0x02000020 RID: 32
	[ToolboxItem(false)]
	internal class JNSF : UserControl
	{
		// Token: 0x0600021D RID: 541 RVA: 0x000197C8 File Offset: 0x000187C8
		internal JNSF()
		{
			this.f();
		}

		// Token: 0x0600021E RID: 542 RVA: 0x000197D6 File Offset: 0x000187D6
		internal VisualStyleManager a()
		{
			return this.a;
		}

		// Token: 0x0600021F RID: 543 RVA: 0x000197DE File Offset: 0x000187DE
		internal void a(VisualStyleManager A_1)
		{
			this.a = A_1;
			this.b();
		}

		// Token: 0x06000220 RID: 544 RVA: 0x000197ED File Offset: 0x000187ED
		private void b()
		{
			this.c();
		}

		// Token: 0x06000221 RID: 545 RVA: 0x000197F8 File Offset: 0x000187F8
		private void c()
		{
			List<JanusColorScheme> list = new List<JanusColorScheme>();
			if (this.a != null)
			{
				foreach (object obj in this.a.ColorSchemes)
				{
					JanusColorScheme item = (JanusColorScheme)obj;
					list.Add(item);
				}
			}
			this.a.ItemHeight = (int)this.a.Font.GetHeight() + 4;
			this.a.DisplayMember = global::a.a("ᒷᓊᓖᓎ");
			this.a.DataSource = list;
			this.d();
		}

		// Token: 0x06000222 RID: 546 RVA: 0x000198AC File Offset: 0x000188AC
		private void d()
		{
			this.a.Enabled = (this.a != null);
			this.b.Enabled = (this.a.SelectedIndex >= 0);
			this.c.Enabled = (this.a.SelectedIndex >= 0);
			this.d.Enabled = (this.a.SelectedIndex >= 0);
			this.a.SelectedObject = this.a.SelectedItem;
		}

		// Token: 0x06000223 RID: 547 RVA: 0x0001993A File Offset: 0x0001893A
		private void a(object A_1, EventArgs A_2)
		{
			this.d();
		}

		// Token: 0x06000224 RID: 548 RVA: 0x00019944 File Offset: 0x00018944
		private void b(object A_1, EventArgs A_2)
		{
			JanusColorScheme janusColorScheme = this.e();
			if (janusColorScheme != null)
			{
				this.a.ColorSchemes.Add(janusColorScheme);
				this.c();
				this.a.SelectedItem = janusColorScheme;
			}
		}

		// Token: 0x06000225 RID: 549 RVA: 0x00019980 File Offset: 0x00018980
		private JanusColorScheme e()
		{
			JNSC jnsc = new JNSC();
			JanusColorScheme result = jnsc.a(this.a);
			jnsc.Dispose();
			return result;
		}

		// Token: 0x06000226 RID: 550 RVA: 0x000199A8 File Offset: 0x000189A8
		private void c(object A_1, EventArgs A_2)
		{
			JanusColorScheme janusColorScheme = (JanusColorScheme)this.a.SelectedItem;
			if (janusColorScheme != null)
			{
				this.a.ColorSchemes.Remove(janusColorScheme);
				this.c();
			}
		}

		// Token: 0x06000227 RID: 551 RVA: 0x000199E0 File Offset: 0x000189E0
		private void d(object A_1, EventArgs A_2)
		{
			this.a.ColorSchemes.Clear();
			this.c();
		}

		// Token: 0x06000228 RID: 552 RVA: 0x000199F8 File Offset: 0x000189F8
		private void e(object A_1, EventArgs A_2)
		{
			JanusColorScheme janusColorScheme = (JanusColorScheme)this.a.SelectedItem;
			if (janusColorScheme != null)
			{
				this.a.DefaultColorScheme = janusColorScheme.Name;
				this.a.Refresh();
			}
		}

		// Token: 0x06000229 RID: 553 RVA: 0x00019A38 File Offset: 0x00018A38
		private void a(object A_1, DrawItemEventArgs A_2)
		{
			if (A_2.Index == -1)
			{
				return;
			}
			A_2.DrawBackground();
			JanusColorScheme janusColorScheme = this.a.Items[A_2.Index] as JanusColorScheme;
			string text = janusColorScheme.Name;
			Font font = A_2.Font;
			if (janusColorScheme == this.a.ColorSchemes[null])
			{
				text += global::a.a("ᒉᒑᒭᓎᓏᓊᓞᓕᓝᒒ");
				font = new Font(font, FontStyle.Bold);
			}
			TextRenderer.DrawText(A_2.Graphics, text, font, A_2.Bounds, A_2.ForeColor, TextFormatFlags.VerticalCenter);
			if (A_2.Index == this.a.SelectedIndex)
			{
				A_2.DrawFocusRectangle();
			}
			if (font != A_2.Font)
			{
				font.Dispose();
			}
		}

		// Token: 0x0600022A RID: 554 RVA: 0x00019AEE File Offset: 0x00018AEE
		protected override void Dispose(bool disposing)
		{
			if (disposing && this.a != null)
			{
				this.a.Dispose();
			}
			base.Dispose(disposing);
		}

		// Token: 0x0600022B RID: 555 RVA: 0x00019B10 File Offset: 0x00018B10
		private void f()
		{
			ComponentResourceManager componentResourceManager = new ComponentResourceManager(typeof(JNSF));
			this.a = new ToolStrip();
			this.a = new ToolStripButton();
			this.b = new ToolStripButton();
			this.c = new ToolStripButton();
			this.d = new ToolStripButton();
			this.a = new SplitContainer();
			this.a = new ListBox();
			this.a = new PropertyGrid();
			this.a.SuspendLayout();
			this.a.Panel1.SuspendLayout();
			this.a.Panel2.SuspendLayout();
			this.a.SuspendLayout();
			base.SuspendLayout();
			this.a.Items.AddRange(new ToolStripItem[]
			{
				this.a,
				this.b,
				this.c,
				this.d
			});
			this.a.LayoutStyle = ToolStripLayoutStyle.Flow;
			this.a.Location = new Point(0, 0);
			this.a.Name = global::a.a("ᓝᓘᓘᓕᒼᓝᓛᓒᓙᒚ");
			this.a.RenderMode = ToolStripRenderMode.System;
			this.a.Size = new Size(448, 23);
			this.a.TabIndex = 0;
			this.a.Text = global::a.a("ᓝᓘᓘᓕᒼᓝᓛᓒᓙᒚ");
			this.a.Image = (Image)componentResourceManager.GetObject(global::a.a("ᓋᓝᓗᒪᓍᓍᒗᒲᓖᓊᓐᓎ"));
			this.a.ImageTransparentColor = Color.Magenta;
			this.a.Name = global::a.a("ᓋᓝᓗᒪᓍᓍ");
			this.a.Size = new Size(46, 20);
			this.a.Text = global::a.a("ᒪᓍᓍ");
			this.a.Click += this.b;
			this.b.Image = (Image)componentResourceManager.GetObject(global::a.a("ᓋᓝᓗᒻᓎᓖᓘᓟᓎᒗᒲᓖᓊᓐᓎ"));
			this.b.ImageTransparentColor = Color.Magenta;
			this.b.Name = global::a.a("ᓋᓝᓗᒻᓎᓖᓘᓟᓎ");
			this.b.Size = new Size(66, 20);
			this.b.Text = global::a.a("ᒻᓎᓖᓘᓟᓎ");
			this.b.Click += this.c;
			this.c.Image = (Image)componentResourceManager.GetObject(global::a.a("ᓋᓝᓗᒬᓕᓎᓊᓛᒗᒲᓖᓊᓐᓎ"));
			this.c.ImageTransparentColor = Color.Magenta;
			this.c.Name = global::a.a("ᓋᓝᓗᒬᓕᓎᓊᓛ");
			this.c.Size = new Size(52, 20);
			this.c.Text = global::a.a("ᒬᓕᓎᓊᓛ");
			this.c.Click += this.d;
			this.d.Image = (Image)componentResourceManager.GetObject(global::a.a("ᓝᓋᒼᓎᓝᒪᓜᒭᓎᓏᓊᓞᓕᓝᒗᒲᓖᓊᓐᓎ"));
			this.d.ImageTransparentColor = Color.Magenta;
			this.d.Name = global::a.a("ᓝᓋᒼᓎᓝᒪᓜᒭᓎᓏᓊᓞᓕᓝ");
			this.d.Size = new Size(96, 20);
			this.d.Text = global::a.a("ᒼᓎᓝᒉᒪᓜᒉᒭᓎᓏᓊᓞᓕᓝ");
			this.d.Click += this.e;
			this.a.Dock = DockStyle.Fill;
			this.a.Location = new Point(0, 23);
			this.a.Name = global::a.a("ᓜᓙᓕᓒᓝᒬᓘᓗᓝᓊᓒᓗᓎᓛᒚ");
			this.a.Panel1.Controls.Add(this.a);
			this.a.Panel2.Controls.Add(this.a);
			this.a.Size = new Size(448, 350);
			this.a.SplitterDistance = 149;
			this.a.TabIndex = 1;
			this.a.Dock = DockStyle.Fill;
			this.a.DrawMode = DrawMode.OwnerDrawFixed;
			this.a.FormattingEnabled = true;
			this.a.IntegralHeight = false;
			this.a.Location = new Point(0, 0);
			this.a.Name = global::a.a("ᓕᓋᒲᓝᓎᓖᓜ");
			this.a.Size = new Size(149, 350);
			this.a.TabIndex = 0;
			this.a.DrawItem += this.a;
			this.a.SelectedIndexChanged += this.a;
			this.a.CommandsVisibleIfAvailable = false;
			this.a.Dock = DockStyle.Fill;
			this.a.HelpVisible = false;
			this.a.Location = new Point(0, 0);
			this.a.Name = global::a.a("ᓙᓐᒲᓝᓎᓖᓜ");
			this.a.PropertySort = PropertySort.Alphabetical;
			this.a.Size = new Size(295, 350);
			this.a.TabIndex = 0;
			this.a.ToolbarVisible = false;
			base.AutoScaleDimensions = new SizeF(6f, 13f);
			base.AutoScaleMode = AutoScaleMode.Font;
			base.Controls.Add(this.a);
			base.Controls.Add(this.a);
			base.Name = global::a.a("ᒬᓘᓕᓘᓛᒼᓌᓑᓎᓖᓎᓜᒬᓘᓕᓕᓎᓌᓝᓒᓘᓗᒮᓍᓒᓝᓘᓛ");
			base.Size = new Size(448, 373);
			this.a.ResumeLayout(false);
			this.a.PerformLayout();
			this.a.Panel1.ResumeLayout(false);
			this.a.Panel2.ResumeLayout(false);
			this.a.ResumeLayout(false);
			base.ResumeLayout(false);
			base.PerformLayout();
		}

		// Token: 0x04000229 RID: 553
		private VisualStyleManager a;

		// Token: 0x0400022A RID: 554
		private IContainer a;

		// Token: 0x0400022B RID: 555
		private ToolStrip a;

		// Token: 0x0400022C RID: 556
		private ToolStripButton a;

		// Token: 0x0400022D RID: 557
		private ToolStripButton b;

		// Token: 0x0400022E RID: 558
		private ToolStripButton c;

		// Token: 0x0400022F RID: 559
		private SplitContainer a;

		// Token: 0x04000230 RID: 560
		private ListBox a;

		// Token: 0x04000231 RID: 561
		private PropertyGrid a;

		// Token: 0x04000232 RID: 562
		private ToolStripButton d;
	}
}
