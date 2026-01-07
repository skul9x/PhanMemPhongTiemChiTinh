using System;
using log4net.Util;

namespace log4net
{
	// Token: 0x02000105 RID: 261
	public sealed class LogicalThreadContext
	{
		// Token: 0x06000746 RID: 1862 RVA: 0x00015B02 File Offset: 0x00014B02
		private LogicalThreadContext()
		{
		}

		// Token: 0x1700018D RID: 397
		// (get) Token: 0x06000747 RID: 1863 RVA: 0x00015B0A File Offset: 0x00014B0A
		public static LogicalThreadContextProperties Properties
		{
			get
			{
				return LogicalThreadContext.s_properties;
			}
		}

		// Token: 0x1700018E RID: 398
		// (get) Token: 0x06000748 RID: 1864 RVA: 0x00015B11 File Offset: 0x00014B11
		public static ThreadContextStacks Stacks
		{
			get
			{
				return LogicalThreadContext.s_stacks;
			}
		}

		// Token: 0x0400028F RID: 655
		private static readonly LogicalThreadContextProperties s_properties = new LogicalThreadContextProperties();

		// Token: 0x04000290 RID: 656
		private static readonly ThreadContextStacks s_stacks = new ThreadContextStacks(LogicalThreadContext.s_properties);
	}
}
