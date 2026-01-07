using System;
using System.Drawing;
using Janus.Windows.GridEX.EditControls;

namespace Janus.Windows.GridEX.Internal
{
	// Token: 0x02000092 RID: 146
	internal class JNSAW : JNSAV
	{
		// Token: 0x06001243 RID: 4675 RVA: 0x0007535E File Offset: 0x0007355E
		internal JNSAW(JNSAB owner, JNSDD drawingStyle, JNSDD checkStyle) : base(owner, drawingStyle)
		{
			this.a = checkStyle;
		}

		// Token: 0x06001244 RID: 4676 RVA: 0x00075370 File Offset: 0x00073570
		internal override void PaintForeground(Graphics g, JNSN item, GridEXFormatStyle style, Rectangle rect, bool selected, bool focused)
		{
			if (base.a(rect))
			{
				return;
			}
			if (!item.a.UseHeaderSelector)
			{
				base.PaintForeground(g, item, style, rect, selected, focused);
				return;
			}
			TriState triState = TriState.False;
			object obj = item.a();
			if (obj is RowCheckState)
			{
				switch ((RowCheckState)obj)
				{
				case RowCheckState.Checked:
					triState = TriState.True;
					break;
				case RowCheckState.Unchecked:
					triState = TriState.False;
					break;
				case RowCheckState.Mixed:
					triState = TriState.Empty;
					break;
				}
			}
			if (this.a.a())
			{
				JNSCW.a(g, rect, null, this.a.a(), triState, true, item.c, item.d, true);
				return;
			}
			if (this.a.b)
			{
				JNSCW.a(g, rect, null, triState, item.c, item.d, true);
				return;
			}
			JNSCW.a(g, rect, null, triState, true, true);
		}

		// Token: 0x0400065A RID: 1626
		private new JNSDD a;
	}
}
