using System;
using System.Drawing;

namespace Janus.Windows.CalendarCombo
{
	// Token: 0x02000027 RID: 39
	internal interface JNSI
	{
		// Token: 0x1700008D RID: 141
		// (get) Token: 0x06000354 RID: 852
		Pen FlatBorderPen { get; }

		// Token: 0x1700008E RID: 142
		// (get) Token: 0x06000355 RID: 853
		CalendarCombo CalendarCombo { get; }

		// Token: 0x06000356 RID: 854
		void OnControlStyleChanged();
	}
}
