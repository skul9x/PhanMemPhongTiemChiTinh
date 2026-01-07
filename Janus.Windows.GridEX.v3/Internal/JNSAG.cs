using System;
using System.Drawing;
using Janus.Windows.GridEX.EditControls;

namespace Janus.Windows.GridEX.Internal
{
	// Token: 0x02000090 RID: 144
	internal class JNSAG : JNSAC
	{
		// Token: 0x0600123B RID: 4667 RVA: 0x00074F55 File Offset: 0x00073155
		internal JNSAG(JNSAB owner, JNSDD drawingStyle) : base(owner, drawingStyle)
		{
		}

		// Token: 0x0600123C RID: 4668 RVA: 0x00074F5F File Offset: 0x0007315F
		internal override void PaintAddornments(Graphics g, JNSN item, GridEXFormatStyle style, Rectangle rect)
		{
		}

		// Token: 0x0600123D RID: 4669 RVA: 0x00074F61 File Offset: 0x00073161
		internal override void PaintBackground(Graphics g, JNSN item, GridEXFormatStyle style, Rectangle rect, bool selected, bool focused)
		{
		}

		// Token: 0x0600123E RID: 4670 RVA: 0x00074F64 File Offset: 0x00073164
		internal override void PaintForeground(Graphics g, JNSN item, GridEXFormatStyle style, Rectangle rect, bool selected, bool focused)
		{
			if (base.a(rect))
			{
				return;
			}
			if (item.a is JNSM)
			{
				JNSM jnsm = (JNSM)item.a;
				GridEXRow a = jnsm.a;
				if (a != null && a.RowType == RowType.GroupHeader && a.GridEX != null && a.GridEX.GroupRowVisualStyle == GroupRowVisualStyle.Outlook2003)
				{
					int num = (int)((float)(rect.Height - 1) * 0.33f);
					rect.Y += num;
					rect.Height -= num;
				}
			}
			object obj = item.a();
			RowCheckState rowCheckState = RowCheckState.Unchecked;
			if (obj is RowCheckState)
			{
				rowCheckState = (RowCheckState)obj;
			}
			TriState triState = TriState.Empty;
			switch (rowCheckState)
			{
			case RowCheckState.Checked:
				triState = TriState.True;
				break;
			case RowCheckState.Unchecked:
				triState = TriState.False;
				break;
			}
			if (this.a.a())
			{
				JNSCW.a(g, rect, item.a, this.a.a(), triState, true, item.c, item.d, true);
				return;
			}
			if (this.a.b)
			{
				JNSCW.a(g, rect, item.a, triState, item.c, item.d, true);
				return;
			}
			JNSCW.a(g, rect, item.a, triState, true, true);
		}
	}
}
