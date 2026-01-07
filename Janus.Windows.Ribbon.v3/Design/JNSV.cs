using System;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;

namespace Janus.Windows.Ribbon.Design
{
	// Token: 0x02000065 RID: 101
	internal partial class JNSV : Form
	{
		// Token: 0x060009F1 RID: 2545 RVA: 0x000432FC File Offset: 0x000414FC
		private void a()
		{
			this.a = new Panel();
			this.a = new Button();
			base.SuspendLayout();
			this.a.Anchor = (AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right);
			this.a.Location = new Point(0, 0);
			this.a.Name = global::a.a("ᓙᓊᓗᓎᓕᒚ");
			this.a.Size = new Size(484, 396);
			this.a.TabIndex = 0;
			this.a.Anchor = (AnchorStyles.Bottom | AnchorStyles.Right);
			this.a.DialogResult = DialogResult.OK;
			this.a.Location = new Point(397, 402);
			this.a.Name = global::a.a("ᓋᓝᓗᒸᒴ");
			this.a.Size = new Size(75, 23);
			this.a.TabIndex = 1;
			this.a.Text = global::a.a("ᒸᒴ");
			this.a.UseVisualStyleBackColor = true;
			base.AcceptButton = this.a;
			base.AutoScaleDimensions = new SizeF(6f, 13f);
			base.AutoScaleMode = AutoScaleMode.Font;
			base.ClientSize = new Size(484, 437);
			base.Controls.Add(this.a);
			base.Controls.Add(this.a);
			base.Name = global::a.a("ᒬᓘᓗᓝᓛᓘᓕᓜᒭᓎᓜᓒᓐᓗᓎᓛᒭᓒᓊᓕᓘᓐ");
			this.Text = global::a.a("ᒬᓘᓗᓝᓛᓘᓕᓜᒉᒭᓎᓜᓒᓐᓗᓎᓛ");
			base.Load += this.a;
			base.ResumeLayout(false);
		}

		// Token: 0x060009F2 RID: 2546 RVA: 0x000434A0 File Offset: 0x000416A0
		public JNSV(RibbonContextualTab contextualTab)
		{
			this.a();
			Control control = contextualTab.Ribbon.m();
			if (control == null)
			{
				control = contextualTab.Ribbon.Parent;
			}
			JNSAT jnsat = new JNSAT(contextualTab, control);
			jnsat.Dock = DockStyle.Fill;
			this.a.Controls.Add(jnsat);
		}

		// Token: 0x060009F3 RID: 2547 RVA: 0x000434F4 File Offset: 0x000416F4
		private void a(object A_1, EventArgs A_2)
		{
		}

		// Token: 0x04000595 RID: 1429
		private Panel a;

		// Token: 0x04000596 RID: 1430
		private Button a;
	}
}
