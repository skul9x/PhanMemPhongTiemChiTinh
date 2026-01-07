using System;
using System.Drawing;

namespace Janus.Windows.Ribbon
{
	// Token: 0x02000064 RID: 100
	internal class JNSBO : JNSD
	{
		// Token: 0x170001D8 RID: 472
		// (get) Token: 0x060009ED RID: 2541 RVA: 0x00043257 File Offset: 0x00041457
		public override CommandType CommandType
		{
			get
			{
				return CommandType.Separator;
			}
		}

		// Token: 0x060009EE RID: 2542 RVA: 0x0004325B File Offset: 0x0004145B
		public override void ComputeLayout(Graphics g, JNSF textRenderer, int left, int top, int width, int itemHeight)
		{
			this.a = new Rectangle(left, top, width, itemHeight);
		}

		// Token: 0x060009EF RID: 2543 RVA: 0x00043270 File Offset: 0x00041470
		public override void Paint(Graphics g, JNSF textRenderer, JNSDG colorScheme, Font font, Color foreColor, Rectangle clipRect)
		{
			using (Pen pen = new Pen(colorScheme.o))
			{
				g.DrawLine(pen, this.a.X, this.a.Top, this.a.Right - 1, this.a.Top);
			}
		}
	}
}
