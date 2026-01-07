using System;
using System.Drawing;
using System.Windows.Forms;
using Janus.Windows.GridEX.Internal;

namespace Janus.Windows.GridEX
{
	// Token: 0x02000011 RID: 17
	internal interface JNSB
	{
		// Token: 0x0600070A RID: 1802
		JNSDD GetDrawingStyle(GridStyleArea styleArea);

		// Token: 0x1700013C RID: 316
		// (get) Token: 0x0600070B RID: 1803
		Font ControlStyleFont { get; }

		// Token: 0x1700013D RID: 317
		// (get) Token: 0x0600070C RID: 1804
		bool IsRightToLeft { get; }

		// Token: 0x0600070D RID: 1805
		ImageList GetImageList();

		// Token: 0x0600070E RID: 1806
		void OnControlStyleChanged();
	}
}
