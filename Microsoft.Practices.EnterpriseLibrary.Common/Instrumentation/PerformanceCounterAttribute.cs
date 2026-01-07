using System;
using System.Diagnostics;

namespace Microsoft.Practices.EnterpriseLibrary.Common.Instrumentation
{
	// Token: 0x0200000B RID: 11
	[AttributeUsage(AttributeTargets.Field)]
	public sealed class PerformanceCounterAttribute : Attribute
	{
		// Token: 0x0600001B RID: 27 RVA: 0x000023D5 File Offset: 0x000013D5
		public PerformanceCounterAttribute(string counterName, string counterHelp, PerformanceCounterType counterType)
		{
			this.counterName = counterName;
			this.counterHelp = counterHelp;
			this.counterType = counterType;
		}

		// Token: 0x17000006 RID: 6
		// (get) Token: 0x0600001C RID: 28 RVA: 0x000023F2 File Offset: 0x000013F2
		public PerformanceCounterType CounterType
		{
			get
			{
				return this.counterType;
			}
		}

		// Token: 0x17000007 RID: 7
		// (get) Token: 0x0600001D RID: 29 RVA: 0x000023FA File Offset: 0x000013FA
		public string CounterHelp
		{
			get
			{
				return this.counterHelp;
			}
		}

		// Token: 0x17000008 RID: 8
		// (get) Token: 0x0600001E RID: 30 RVA: 0x00002402 File Offset: 0x00001402
		public string CounterName
		{
			get
			{
				return this.counterName;
			}
		}

		// Token: 0x17000009 RID: 9
		// (get) Token: 0x0600001F RID: 31 RVA: 0x0000240A File Offset: 0x0000140A
		// (set) Token: 0x06000020 RID: 32 RVA: 0x00002412 File Offset: 0x00001412
		public PerformanceCounterType BaseCounterType
		{
			get
			{
				return this.baseCounterType;
			}
			set
			{
				this.baseCounterType = value;
			}
		}

		// Token: 0x1700000A RID: 10
		// (get) Token: 0x06000021 RID: 33 RVA: 0x0000241B File Offset: 0x0000141B
		// (set) Token: 0x06000022 RID: 34 RVA: 0x00002423 File Offset: 0x00001423
		public string BaseCounterHelp
		{
			get
			{
				return this.baseCounterHelp;
			}
			set
			{
				this.baseCounterHelp = value;
			}
		}

		// Token: 0x1700000B RID: 11
		// (get) Token: 0x06000023 RID: 35 RVA: 0x0000242C File Offset: 0x0000142C
		// (set) Token: 0x06000024 RID: 36 RVA: 0x00002434 File Offset: 0x00001434
		public string BaseCounterName
		{
			get
			{
				return this.baseCounterName;
			}
			set
			{
				this.baseCounterName = value;
			}
		}

		// Token: 0x06000025 RID: 37 RVA: 0x0000243D File Offset: 0x0000143D
		public bool HasBaseCounter()
		{
			return this.baseCounterName != null;
		}

		// Token: 0x0400000C RID: 12
		private string counterName;

		// Token: 0x0400000D RID: 13
		private string counterHelp;

		// Token: 0x0400000E RID: 14
		private PerformanceCounterType counterType;

		// Token: 0x0400000F RID: 15
		private string baseCounterName;

		// Token: 0x04000010 RID: 16
		private string baseCounterHelp;

		// Token: 0x04000011 RID: 17
		private PerformanceCounterType baseCounterType;
	}
}
