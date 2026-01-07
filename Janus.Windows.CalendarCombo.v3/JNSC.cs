using System;

namespace Janus.Windows.CalendarCombo
{
	// Token: 0x02000011 RID: 17
	internal interface JNSC
	{
		// Token: 0x17000046 RID: 70
		// (get) Token: 0x06000171 RID: 369
		Calendar Calendar { get; }

		// Token: 0x06000172 RID: 370
		void Invalidate();
	}
}
