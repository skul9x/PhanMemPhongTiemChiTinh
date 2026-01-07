using System;
using System.Drawing;
using System.Windows.Forms;

namespace Janus.Windows.Ribbon
{
	// Token: 0x02000072 RID: 114
	internal class JNSBI : JNSAY
	{
		// Token: 0x06000ACA RID: 2762 RVA: 0x0004A23A File Offset: 0x0004843A
		internal JNSBI(Ribbon ribbon) : base(null, ribbon)
		{
			this.a = ribbon;
		}

		// Token: 0x06000ACB RID: 2763 RVA: 0x0004A24C File Offset: 0x0004844C
		public override void CalculateFullItemWidth(Graphics g, JNSF textRenderer, Font font)
		{
			this.a = (int)textRenderer.a(g, global::a.a("ᒪᓍᓍᒉᒷᓎᓠᒉᒽᓊᓋ"), font, 0, 0).Width + 4;
			this.b = this.a;
		}

		// Token: 0x06000ACC RID: 2764 RVA: 0x0004A28A File Offset: 0x0004848A
		public override void ComputeLayout(Graphics g, JNSF textRenderer, int left, int top, int width, int itemHeight)
		{
			this.a = new Rectangle(left, top, width, itemHeight);
		}

		// Token: 0x06000ACD RID: 2765 RVA: 0x0004A2A0 File Offset: 0x000484A0
		public override void Paint(Graphics g, JNSF textRenderer, JNSDG colorScheme, Font font, Color foreColor, Rectangle clipRect)
		{
			JNSBL.e(g, this.a, colorScheme, true);
			using (Brush brush = new SolidBrush(foreColor))
			{
				textRenderer.a(g, global::a.a("ᒪᓍᓍᒉᒷᓎᓠᒉᒽᓊᓋ"), this.a, font, brush);
			}
		}

		// Token: 0x06000ACE RID: 2766 RVA: 0x0004A2FC File Offset: 0x000484FC
		public override void OnMouseUp(MouseEventArgs e)
		{
			RibbonTab ribbonTab = new RibbonTab();
			ribbonTab.Text = global::a.a("ᒽᓊᓋᒉ") + (this.a.Tabs.Count + 1);
			this.a.Tabs.Add(ribbonTab);
		}

		// Token: 0x040005F1 RID: 1521
		private new Ribbon a;
	}
}
