using System;
using System.Drawing;

namespace Janus.Windows.Schedule
{
	// Token: 0x02000075 RID: 117
	internal interface JNSM
	{
		// Token: 0x170001F9 RID: 505
		// (get) Token: 0x06000B00 RID: 2816
		Schedule Schedule { get; }

		// Token: 0x06000B01 RID: 2817
		void InvalidateFormatStyleLayout();

		// Token: 0x170001FA RID: 506
		// (get) Token: 0x06000B02 RID: 2818
		int DefaultAlpha { get; }

		// Token: 0x170001FB RID: 507
		// (get) Token: 0x06000B03 RID: 2819
		AlphaMode BackColorAlphaMode { get; }

		// Token: 0x170001FC RID: 508
		// (get) Token: 0x06000B04 RID: 2820
		AlphaMode ForeColorAlphaMode { get; }

		// Token: 0x170001FD RID: 509
		// (get) Token: 0x06000B05 RID: 2821
		float DefaultBlend { get; }

		// Token: 0x170001FE RID: 510
		// (get) Token: 0x06000B06 RID: 2822
		Color BlendColor { get; }
	}
}
