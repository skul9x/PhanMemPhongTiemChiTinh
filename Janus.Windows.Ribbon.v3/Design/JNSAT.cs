using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;

namespace Janus.Windows.Ribbon.Design
{
	// Token: 0x02000067 RID: 103
	[ToolboxItem(false)]
	internal class JNSAT : UserControl
	{
		// Token: 0x06000A53 RID: 2643 RVA: 0x00044568 File Offset: 0x00042768
		internal JNSAT()
		{
			this.b();
		}

		// Token: 0x06000A54 RID: 2644 RVA: 0x00044576 File Offset: 0x00042776
		internal JNSAT(RibbonContextualTab contextualTab, Control rootControl)
		{
			this.b();
			this.a = contextualTab;
			this.a = contextualTab.Ribbon;
			this.a = rootControl;
			if (rootControl == null)
			{
				throw new InvalidOperationException();
			}
			this.a();
		}

		// Token: 0x06000A55 RID: 2645 RVA: 0x000445B0 File Offset: 0x000427B0
		private void a()
		{
			List<Control> list = new List<Control>();
			this.a(list, this.a);
			if (list.Count == 0)
			{
				this.a.Visible = true;
			}
			else
			{
				this.a.Visible = false;
			}
			this.a.Items.Clear();
			foreach (Control control in list)
			{
				this.a.Items.Add(control, this.a.Controls.Contains(control));
			}
		}

		// Token: 0x06000A56 RID: 2646 RVA: 0x00044660 File Offset: 0x00042860
		private void a(List<Control> A_1, Control A_2)
		{
			if (A_2 != this.a && !this.a.Controls.Contains(A_2))
			{
				A_1.Add(A_2);
			}
			foreach (object obj in A_2.Controls)
			{
				Control a_ = (Control)obj;
				this.a(A_1, a_);
			}
		}

		// Token: 0x06000A57 RID: 2647 RVA: 0x000446E0 File Offset: 0x000428E0
		private void a(object A_1, LinkLabelLinkClickedEventArgs A_2)
		{
			for (int i = 0; i < this.a.Items.Count; i++)
			{
				this.a.SetItemChecked(i, true);
			}
		}

		// Token: 0x06000A58 RID: 2648 RVA: 0x00044718 File Offset: 0x00042918
		private void b(object A_1, LinkLabelLinkClickedEventArgs A_2)
		{
			for (int i = 0; i < this.a.Items.Count; i++)
			{
				this.a.SetItemChecked(i, false);
			}
		}

		// Token: 0x06000A59 RID: 2649 RVA: 0x00044750 File Offset: 0x00042950
		private void a(object A_1, ItemCheckEventArgs A_2)
		{
			Control control = this.a.Items[A_2.Index] as Control;
			if (control != null)
			{
				if (A_2.NewValue == CheckState.Checked)
				{
					this.a.Controls.Add(control);
					return;
				}
				this.a.Controls.Remove(control);
			}
		}

		// Token: 0x06000A5A RID: 2650 RVA: 0x000447A8 File Offset: 0x000429A8
		protected override void Dispose(bool disposing)
		{
			if (disposing && this.a != null)
			{
				this.a.Dispose();
			}
			base.Dispose(disposing);
		}

		// Token: 0x06000A5B RID: 2651 RVA: 0x000447C8 File Offset: 0x000429C8
		private void b()
		{
			this.a = new LinkLabel();
			this.b = new LinkLabel();
			this.a = new CheckedListBox();
			this.a = new Label();
			this.b = new Label();
			base.SuspendLayout();
			this.a.Anchor = (AnchorStyles.Top | AnchorStyles.Right);
			this.a.AutoSize = true;
			this.a.Location = new Point(380, 30);
			this.a.Name = global::a.a("ᓕᓒᓗᓔᒵᓊᓋᓎᓕᒚ");
			this.a.Size = new Size(51, 13);
			this.a.TabIndex = 1;
			this.a.TabStop = true;
			this.a.Text = global::a.a("ᒼᓎᓕᓎᓌᓝᒉᒪᓕᓕ");
			this.a.LinkClicked += this.a;
			this.b.Anchor = (AnchorStyles.Top | AnchorStyles.Right);
			this.b.AutoSize = true;
			this.b.Location = new Point(380, 57);
			this.b.Name = global::a.a("ᓕᓒᓗᓔᒵᓊᓋᓎᓕᒛ");
			this.b.Size = new Size(31, 13);
			this.b.TabIndex = 2;
			this.b.TabStop = true;
			this.b.Text = global::a.a("ᒬᓕᓎᓊᓛ");
			this.b.LinkClicked += this.b;
			this.a.Anchor = (AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right);
			this.a.FormattingEnabled = true;
			this.a.Location = new Point(0, 30);
			this.a.Name = global::a.a("ᓌᓑᓎᓌᓔᓎᓍᒵᓒᓜᓝᒫᓘᓡᒚ");
			this.a.Size = new Size(374, 319);
			this.a.TabIndex = 3;
			this.a.ItemCheck += this.a;
			this.a.BackColor = SystemColors.Window;
			this.a.Location = new Point(3, 31);
			this.a.Name = global::a.a("ᓕᓋᓕᒷᓘᒬᓘᓗᓝᓛᓘᓕᓜ");
			this.a.Size = new Size(360, 52);
			this.a.TabIndex = 4;
			this.a.Text = global::a.a("ᒽᓑᓎᓛᓎᒉᓊᓛᓎᒉᓗᓘᒉᓌᓘᓗᓝᓛᓘᓕᓜᒉᓒᓗᒉᓝᓑᓎᒉᓍᓎᓜᓒᓐᓗᓎᓛᒗ");
			this.a.Visible = false;
			this.b.AutoSize = true;
			this.b.Location = new Point(3, 10);
			this.b.Name = global::a.a("ᓕᓊᓋᓎᓕᒚ");
			this.b.Size = new Size(230, 13);
			this.b.TabIndex = 5;
			this.b.Text = global::a.a("ᒼᓎᓕᓎᓌᓝᒉᓝᓑᓎᒉᓌᓘᓗᓝᓛᓘᓕᓜᒉᓋᓘᓞᓗᓍᒉᓝᓘᒉᓝᓑᓎᒉᒬᓘᓗᓝᓎᓡᓝᓞᓊᓕᒽᓊᓋ");
			base.AutoScaleDimensions = new SizeF(6f, 13f);
			base.AutoScaleMode = AutoScaleMode.Font;
			base.Controls.Add(this.b);
			base.Controls.Add(this.a);
			base.Controls.Add(this.a);
			base.Controls.Add(this.b);
			base.Controls.Add(this.a);
			base.Name = global::a.a("ᒬᓘᓗᓝᓛᓘᓕᓜᒶᓊᓗᓊᓐᓎᓍᒮᓍᓒᓝᓘᓛ");
			base.Size = new Size(434, 354);
			base.ResumeLayout(false);
			base.PerformLayout();
		}

		// Token: 0x040005B1 RID: 1457
		private RibbonContextualTab a;

		// Token: 0x040005B2 RID: 1458
		private Ribbon a;

		// Token: 0x040005B3 RID: 1459
		private Control a;

		// Token: 0x040005B4 RID: 1460
		private IContainer a;

		// Token: 0x040005B5 RID: 1461
		private LinkLabel a;

		// Token: 0x040005B6 RID: 1462
		private LinkLabel b;

		// Token: 0x040005B7 RID: 1463
		private CheckedListBox a;

		// Token: 0x040005B8 RID: 1464
		private Label a;

		// Token: 0x040005B9 RID: 1465
		private Label b;
	}
}
