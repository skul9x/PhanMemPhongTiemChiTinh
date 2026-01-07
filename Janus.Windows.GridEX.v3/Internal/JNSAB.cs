using System;
using System.Drawing;
using System.Windows.Forms;

namespace Janus.Windows.GridEX.Internal
{
	// Token: 0x02000085 RID: 133
	internal interface JNSAB
	{
		// Token: 0x170003BC RID: 956
		// (get) Token: 0x0600120E RID: 4622
		Font DefaultFont { get; }

		// Token: 0x170003BD RID: 957
		// (get) Token: 0x0600120F RID: 4623
		bool RightToLeft { get; }

		// Token: 0x06001210 RID: 4624
		ImageList GetImageList();

		// Token: 0x06001211 RID: 4625
		bool IsPrinting();

		// Token: 0x170003BE RID: 958
		// (get) Token: 0x06001212 RID: 4626
		GridEXPrintDocument PrintDocument { get; }
	}
}
