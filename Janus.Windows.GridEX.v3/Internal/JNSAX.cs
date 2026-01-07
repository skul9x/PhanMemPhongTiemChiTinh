using System;
using System.Drawing;

namespace Janus.Windows.GridEX.Internal
{
	// Token: 0x0200008C RID: 140
	internal class JNSAX : JNSAV
	{
		// Token: 0x0600122B RID: 4651 RVA: 0x00074359 File Offset: 0x00072559
		internal JNSAX(JNSAB owner, JNSDD drawingStyle) : base(owner, drawingStyle)
		{
		}

		// Token: 0x0600122C RID: 4652 RVA: 0x00074364 File Offset: 0x00072564
		internal override void PaintAddornments(Graphics g, JNSN item, GridEXFormatStyle style, Rectangle rect)
		{
			base.PaintAddornments(g, item, style, rect);
			if (this.a.a() == VisualStyle.Office2007 && !item.c && !item.d)
			{
				Pen pen = new Pen(this.a.a().a(GridColors.HeaderBorder));
				JNSDI.a(g, pen, rect);
				pen.Dispose();
			}
		}
	}
}
