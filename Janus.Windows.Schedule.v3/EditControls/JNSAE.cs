using System;
using System.Drawing;

namespace Janus.Windows.Schedule.EditControls
{
	// Token: 0x020000DE RID: 222
	internal interface JNSAE
	{
		// Token: 0x170002A9 RID: 681
		// (get) Token: 0x06000EDD RID: 3805
		Pen FlatBorderPen { get; }

		// Token: 0x06000EDE RID: 3806
		void OnControlStyleChanged();
	}
}
