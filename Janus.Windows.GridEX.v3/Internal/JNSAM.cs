using System;
using System.Drawing;

namespace Janus.Windows.GridEX.Internal
{
	// Token: 0x02000096 RID: 150
	internal class JNSAM : JNSAC
	{
		// Token: 0x0600124F RID: 4687 RVA: 0x00075E40 File Offset: 0x00074040
		internal JNSAM(JNSAB owner, JNSDD drawingStyle) : base(owner, drawingStyle)
		{
		}

		// Token: 0x06001250 RID: 4688 RVA: 0x00075E4A File Offset: 0x0007404A
		internal override void PaintBackground(Graphics g, JNSN item, GridEXFormatStyle style, Rectangle rect, bool selected, bool focused)
		{
		}
	}
}
