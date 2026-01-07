using System;

namespace Janus.Windows.TimeLine
{
	// Token: 0x0200009E RID: 158
	public interface ITimeLineObject
	{
		// Token: 0x1700022D RID: 557
		// (get) Token: 0x06000B5C RID: 2908
		ItemType ItemType { get; }

		// Token: 0x1700022E RID: 558
		// (get) Token: 0x06000B5D RID: 2909
		TimeLineItem Item { get; }

		// Token: 0x1700022F RID: 559
		// (get) Token: 0x06000B5E RID: 2910
		TimeLineGroupRow GroupRow { get; }

		// Token: 0x17000230 RID: 560
		// (get) Token: 0x06000B5F RID: 2911
		// (set) Token: 0x06000B60 RID: 2912
		bool Selected { get; set; }
	}
}
