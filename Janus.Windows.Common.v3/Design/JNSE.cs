using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.Design;
using System.Drawing;
using System.Windows.Forms;

namespace Janus.Windows.Common.Design
{
	// Token: 0x02000021 RID: 33
	[ToolboxItem(false)]
	internal class JNSE : UserControl
	{
		// Token: 0x0600022C RID: 556 RVA: 0x0001A111 File Offset: 0x00019111
		protected override void Dispose(bool disposing)
		{
			if (disposing && this.a != null)
			{
				this.a.Dispose();
			}
			base.Dispose(disposing);
		}

		// Token: 0x0600022D RID: 557 RVA: 0x0001A130 File Offset: 0x00019130
		private void a()
		{
			this.a = new LinkLabel();
			this.b = new LinkLabel();
			this.a = new CheckedListBox();
			this.a = new Label();
			base.SuspendLayout();
			this.a.Anchor = (AnchorStyles.Top | AnchorStyles.Right);
			this.a.AutoSize = true;
			this.a.Location = new Point(380, 9);
			this.a.Name = global::a.a("ᓕᓒᓗᓔᒵᓊᓋᓎᓕᒚ");
			this.a.Size = new Size(51, 13);
			this.a.TabIndex = 1;
			this.a.TabStop = true;
			this.a.Text = global::a.a("ᒼᓎᓕᓎᓌᓝᒉᒪᓕᓕ");
			this.a.LinkClicked += this.a;
			this.b.Anchor = (AnchorStyles.Top | AnchorStyles.Right);
			this.b.AutoSize = true;
			this.b.Location = new Point(380, 36);
			this.b.Name = global::a.a("ᓕᓒᓗᓔᒵᓊᓋᓎᓕᒛ");
			this.b.Size = new Size(31, 13);
			this.b.TabIndex = 2;
			this.b.TabStop = true;
			this.b.Text = global::a.a("ᒬᓕᓎᓊᓛ");
			this.b.LinkClicked += this.b;
			this.a.Anchor = (AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right);
			this.a.FormattingEnabled = true;
			this.a.Location = new Point(0, 0);
			this.a.Name = global::a.a("ᓌᓑᓎᓌᓔᓎᓍᒵᓒᓜᓝᒫᓘᓡᒚ");
			this.a.Size = new Size(374, 349);
			this.a.TabIndex = 3;
			this.a.ItemCheck += this.a;
			this.a.BackColor = SystemColors.Window;
			this.a.Location = new Point(3, 9);
			this.a.Name = global::a.a("ᓕᓋᓕᒷᓘᒬᓘᓗᓝᓛᓘᓕᓜ");
			this.a.Size = new Size(371, 74);
			this.a.TabIndex = 4;
			this.a.Text = global::a.a("ᒽᓑᓎᓛᓎᒉᓊᓛᓎᒉᓗᓘᒉᓌᓘᓗᓝᓛᓘᓕᓜᒉᓝᓑᓊᓝᒉᓜᓞᓙᓙᓘᓛᓝᒉᒿᓒᓜᓞᓊᓕᒼᓝᓢᓕᓎᒶᓊᓗᓊᓐᓎᓛᒉᓒᓗᒉᓝᓑᓎᒉᓍᓎᓜᓒᓐᓗᓎᓛᒗ");
			this.a.Visible = false;
			base.AutoScaleDimensions = new SizeF(6f, 13f);
			base.AutoScaleMode = AutoScaleMode.Font;
			base.Controls.Add(this.a);
			base.Controls.Add(this.a);
			base.Controls.Add(this.b);
			base.Controls.Add(this.a);
			base.Name = global::a.a("ᒬᓘᓗᓝᓛᓘᓕᓜᒶᓊᓗᓊᓐᓎᓍᒮᓍᓒᓝᓘᓛ");
			base.Size = new Size(434, 354);
			base.ResumeLayout(false);
			base.PerformLayout();
		}

		// Token: 0x0600022E RID: 558 RVA: 0x0001A434 File Offset: 0x00019434
		internal JNSE(VisualStyleManager manager, IDesignerHost designerHost)
		{
			this.a();
			this.a = manager;
			this.a = designerHost;
			if (designerHost == null || !(designerHost.RootComponent is Control))
			{
				throw new InvalidOperationException();
			}
			this.b();
		}

		// Token: 0x0600022F RID: 559 RVA: 0x0001A46C File Offset: 0x0001946C
		private void b()
		{
			Control a_ = (Control)this.a.RootComponent;
			List<Control> list = new List<Control>();
			this.a(list, a_);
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
				if (!string.IsNullOrEmpty(control.Name))
				{
					this.a.Items.Add(control, ((ISupportVisualStyles)control).VisualStyleManager == this.a);
				}
			}
		}

		// Token: 0x06000230 RID: 560 RVA: 0x0001A538 File Offset: 0x00019538
		private void a(List<Control> A_1, Control A_2)
		{
			if (A_2 is ISupportVisualStyles)
			{
				A_1.Add(A_2);
			}
			foreach (object obj in A_2.Controls)
			{
				Control a_ = (Control)obj;
				this.a(A_1, a_);
			}
		}

		// Token: 0x06000231 RID: 561 RVA: 0x0001A5A4 File Offset: 0x000195A4
		private void a(object A_1, LinkLabelLinkClickedEventArgs A_2)
		{
			for (int i = 0; i < this.a.Items.Count; i++)
			{
				this.a.SetItemChecked(i, true);
			}
		}

		// Token: 0x06000232 RID: 562 RVA: 0x0001A5DC File Offset: 0x000195DC
		private void b(object A_1, LinkLabelLinkClickedEventArgs A_2)
		{
			for (int i = 0; i < this.a.Items.Count; i++)
			{
				this.a.SetItemChecked(i, false);
			}
		}

		// Token: 0x06000233 RID: 563 RVA: 0x0001A614 File Offset: 0x00019614
		private void a(object A_1, ItemCheckEventArgs A_2)
		{
			ISupportVisualStyles supportVisualStyles = this.a.Items[A_2.Index] as ISupportVisualStyles;
			if (supportVisualStyles != null)
			{
				if (A_2.NewValue == CheckState.Checked)
				{
					supportVisualStyles.VisualStyleManager = this.a;
					return;
				}
				supportVisualStyles.VisualStyleManager = null;
			}
		}

		// Token: 0x04000233 RID: 563
		private IContainer a;

		// Token: 0x04000234 RID: 564
		private LinkLabel a;

		// Token: 0x04000235 RID: 565
		private LinkLabel b;

		// Token: 0x04000236 RID: 566
		private CheckedListBox a;

		// Token: 0x04000237 RID: 567
		private Label a;

		// Token: 0x04000238 RID: 568
		private IDesignerHost a;

		// Token: 0x04000239 RID: 569
		private VisualStyleManager a;
	}
}
