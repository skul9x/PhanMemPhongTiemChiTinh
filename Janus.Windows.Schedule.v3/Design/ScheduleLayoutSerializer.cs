using System;
using Janus.Windows.Common.Design;

namespace Janus.Windows.Schedule.Design
{
	// Token: 0x02000088 RID: 136
	public class ScheduleLayoutSerializer : JanusLayoutSerializer
	{
		// Token: 0x1700024E RID: 590
		// (get) Token: 0x06000C75 RID: 3189 RVA: 0x0005E399 File Offset: 0x0005C599
		protected override Type LayoutType
		{
			get
			{
				return typeof(ScheduleLayout);
			}
		}
	}
}
