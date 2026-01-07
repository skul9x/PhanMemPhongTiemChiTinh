using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;

namespace Janus.Windows.Ribbon
{
	// Token: 0x020000DF RID: 223
	internal class JNSCF : JNSCE
	{
		// Token: 0x06000F48 RID: 3912 RVA: 0x00067711 File Offset: 0x00065911
		internal JNSCF(Ribbon ribbon, JNSAG owner) : base(null, ribbon, owner)
		{
			this.a = ribbon;
		}

		// Token: 0x06000F49 RID: 3913 RVA: 0x00067723 File Offset: 0x00065923
		public override void CalculateFullItemWidth(Graphics g, JNSF textRenderer, Font font)
		{
			this.a = true;
			this.a = new List<JNSD>();
			this.a = 75;
		}

		// Token: 0x06000F4A RID: 3914 RVA: 0x0006773F File Offset: 0x0006593F
		public override void ComputeLayout(Graphics g, JNSF textRenderer, int left, int top, int width, int itemHeight)
		{
			this.a = new Rectangle(left, top, width, itemHeight);
		}

		// Token: 0x06000F4B RID: 3915 RVA: 0x00067754 File Offset: 0x00065954
		public override void Paint(Graphics g, JNSF textRenderer, JNSDG colorScheme, Font font, Color foreColor, Rectangle clipRect)
		{
			JNSBL.e(g, this.a, colorScheme, false);
			textRenderer.a(true);
			textRenderer.b(StringAlignment.Center);
			textRenderer.a(StringAlignment.Center);
			using (Brush brush = new SolidBrush(foreColor))
			{
				textRenderer.a(g, global::a.a("ᒪᓍᓍᒉᒷᓎᓠᒉᒰᓛᓘᓞᓙ"), this.a, font, brush);
			}
		}

		// Token: 0x06000F4C RID: 3916 RVA: 0x000677C4 File Offset: 0x000659C4
		public override void OnMouseUp(MouseEventArgs e)
		{
			if (this.Pushed)
			{
				this.a.a(this.a.SelectedTab, global::a.a("ᒽᓎᓡᓝ"));
				RibbonGroup ribbonGroup = new RibbonGroup();
				ribbonGroup.Text = global::a.a("ᒰᓛᓘᓞᓙᒉ") + this.a.SelectedTab.Groups.Count;
				this.a.SelectedTab.Groups.Add(ribbonGroup);
			}
		}

		// Token: 0x06000F4D RID: 3917 RVA: 0x00067844 File Offset: 0x00065A44
		public override void OnMouseDown(MouseEventArgs e)
		{
			base.a().MouseDownItem = this;
			if (e.Button == MouseButtons.Left)
			{
				this.Pushed = true;
			}
		}

		// Token: 0x04000818 RID: 2072
		private new Ribbon a;
	}
}
