using System;

namespace log4net
{
	// Token: 0x02000058 RID: 88
	public sealed class MDC
	{
		// Token: 0x06000230 RID: 560 RVA: 0x00006848 File Offset: 0x00005848
		private MDC()
		{
		}

		// Token: 0x06000231 RID: 561 RVA: 0x00006850 File Offset: 0x00005850
		public static string Get(string key)
		{
			object obj = ThreadContext.Properties[key];
			if (obj == null)
			{
				return null;
			}
			return obj.ToString();
		}

		// Token: 0x06000232 RID: 562 RVA: 0x00006874 File Offset: 0x00005874
		public static void Set(string key, string value)
		{
			ThreadContext.Properties[key] = value;
		}

		// Token: 0x06000233 RID: 563 RVA: 0x00006882 File Offset: 0x00005882
		public static void Remove(string key)
		{
			ThreadContext.Properties.Remove(key);
		}

		// Token: 0x06000234 RID: 564 RVA: 0x0000688F File Offset: 0x0000588F
		public static void Clear()
		{
			ThreadContext.Properties.Clear();
		}
	}
}
