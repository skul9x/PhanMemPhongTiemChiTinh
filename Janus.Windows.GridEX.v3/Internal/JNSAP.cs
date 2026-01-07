using System;
using System.Drawing;

namespace Janus.Windows.GridEX.Internal
{
	// Token: 0x02000098 RID: 152
	internal class JNSAP : JNSAO
	{
		// Token: 0x06001255 RID: 4693 RVA: 0x000764FE File Offset: 0x000746FE
		internal JNSAP(JNSAB owner, JNSDD drawingStyle) : base(owner, drawingStyle)
		{
		}

		// Token: 0x06001256 RID: 4694 RVA: 0x00076508 File Offset: 0x00074708
		internal override void PaintBackground(Graphics g, JNSN item, GridEXFormatStyle style, Rectangle rect, bool selected, bool focused)
		{
			if (this.a.a())
			{
				if (item.a != LayoutItemType.CellUpDownBackground && !item.c && !item.d)
				{
					return;
				}
			}
			else if (this.a.b)
			{
				switch (item.a)
				{
				case LayoutItemType.CellUpButton:
					JNSEF.k(g, rect, item.c, item.d, !item.g);
					return;
				case LayoutItemType.CellDownButton:
					JNSEF.l(g, rect, item.c, item.d, !item.g);
					return;
				case LayoutItemType.CellUpDownBackground:
					return;
				}
			}
			base.PaintBackground(g, item, style, rect, selected, focused);
		}
	}
}
