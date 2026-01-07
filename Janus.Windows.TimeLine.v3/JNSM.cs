using System;
using System.Drawing;

namespace Janus.Windows.TimeLine
{
	// Token: 0x02000068 RID: 104
	internal interface JNSM
	{
		// Token: 0x170001DE RID: 478
		// (get) Token: 0x0600091E RID: 2334
		Pen FlatBorderPen { get; }

		// Token: 0x0600091F RID: 2335
		void OnControlStyleChanged();
	}
}
