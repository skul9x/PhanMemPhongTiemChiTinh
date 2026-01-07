using System;
using Janus.Windows.Common.Design;

namespace Janus.Windows.TimeLine.Design
{
	// Token: 0x0200007E RID: 126
	public class TimeLineLayoutSerializer : JanusLayoutSerializer
	{
		// Token: 0x17000203 RID: 515
		// (get) Token: 0x060009A4 RID: 2468 RVA: 0x00037430 File Offset: 0x00035630
		protected override Type LayoutType
		{
			get
			{
				return typeof(TimeLineLayout);
			}
		}
	}
}
