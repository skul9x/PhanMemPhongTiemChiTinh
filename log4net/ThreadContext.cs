using System;
using log4net.Util;

namespace log4net
{
	// Token: 0x02000101 RID: 257
	public sealed class ThreadContext
	{
		// Token: 0x06000736 RID: 1846 RVA: 0x00015AD1 File Offset: 0x00014AD1
		private ThreadContext()
		{
		}

		// Token: 0x1700018B RID: 395
		// (get) Token: 0x06000737 RID: 1847 RVA: 0x00015AD9 File Offset: 0x00014AD9
		public static ThreadContextProperties Properties
		{
			get
			{
				return ThreadContext.s_properties;
			}
		}

		// Token: 0x1700018C RID: 396
		// (get) Token: 0x06000738 RID: 1848 RVA: 0x00015AE0 File Offset: 0x00014AE0
		public static ThreadContextStacks Stacks
		{
			get
			{
				return ThreadContext.s_stacks;
			}
		}

		// Token: 0x0400028D RID: 653
		private static readonly ThreadContextProperties s_properties = new ThreadContextProperties();

		// Token: 0x0400028E RID: 654
		private static readonly ThreadContextStacks s_stacks = new ThreadContextStacks(ThreadContext.s_properties);
	}
}
