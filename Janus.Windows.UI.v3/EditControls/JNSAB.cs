using System;
using System.Drawing;

namespace Janus.Windows.EditControls
{
	// Token: 0x020000D4 RID: 212
	internal interface JNSAB
	{
		// Token: 0x1700043F RID: 1087
		// (get) Token: 0x0600189E RID: 6302
		Color FlatBorderColor { get; }

		// Token: 0x0600189F RID: 6303
		void OnControlStyleChanged();
	}
}
