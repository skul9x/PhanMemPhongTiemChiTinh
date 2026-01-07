using System;
using System.Windows.Forms;

namespace Janus.Windows.GridEX.Internal
{
	// Token: 0x0200009A RID: 154
	internal class JNSAF : JNSAC
	{
		// Token: 0x0600125C RID: 4700 RVA: 0x000766E2 File Offset: 0x000748E2
		internal JNSAF(JNSAB owner, JNSDD drawingStyle) : base(owner, drawingStyle)
		{
			this.b = false;
		}

		// Token: 0x0600125D RID: 4701 RVA: 0x000766F4 File Offset: 0x000748F4
		internal override JNSCC GetTextRenderer(JNSN item, GridEXFormatStyle style)
		{
			JNSCC jnscc = item.a(style, this.a.b());
			jnscc.b(true);
			if (this.a.RightToLeft)
			{
				jnscc.a(RightToLeft.Yes);
			}
			return jnscc;
		}
	}
}
