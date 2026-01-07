using System;
using System.Diagnostics;

namespace Microsoft.Practices.EnterpriseLibrary.Common.Instrumentation
{
	// Token: 0x02000004 RID: 4
	public class EnterpriseLibraryPerformanceCounter
	{
		// Token: 0x17000001 RID: 1
		// (get) Token: 0x06000005 RID: 5 RVA: 0x0000213D File Offset: 0x0000113D
		public PerformanceCounter[] Counters
		{
			get
			{
				return this.counters;
			}
		}

		// Token: 0x06000006 RID: 6 RVA: 0x00002148 File Offset: 0x00001148
		public EnterpriseLibraryPerformanceCounter(string counterCategoryName, string counterName) : this(counterCategoryName, counterName, new string[]
		{
			"Total"
		})
		{
		}

		// Token: 0x06000007 RID: 7 RVA: 0x00002170 File Offset: 0x00001170
		public EnterpriseLibraryPerformanceCounter(string counterCategoryName, string counterName, params string[] instanceNames)
		{
			this.instanceNames = instanceNames;
			this.counterName = counterName;
			this.counterCategoryName = counterCategoryName;
			this.counters = new PerformanceCounter[instanceNames.Length];
			for (int i = 0; i < this.counters.Length; i++)
			{
				this.counters[i] = this.InstantiateCounter(instanceNames[i]);
			}
		}

		// Token: 0x06000008 RID: 8 RVA: 0x000021CA File Offset: 0x000011CA
		public EnterpriseLibraryPerformanceCounter(params PerformanceCounter[] counters)
		{
			this.counters = counters;
		}

		// Token: 0x06000009 RID: 9 RVA: 0x000021DC File Offset: 0x000011DC
		public void Clear()
		{
			foreach (PerformanceCounter performanceCounter in this.counters)
			{
				performanceCounter.RawValue = 0L;
			}
		}

		// Token: 0x17000002 RID: 2
		// (get) Token: 0x0600000A RID: 10 RVA: 0x0000220A File Offset: 0x0000120A
		public long Value
		{
			get
			{
				return this.counters[0].RawValue;
			}
		}

		// Token: 0x0600000B RID: 11 RVA: 0x0000221C File Offset: 0x0000121C
		public void Increment()
		{
			foreach (PerformanceCounter performanceCounter in this.counters)
			{
				performanceCounter.Increment();
			}
		}

		// Token: 0x0600000C RID: 12 RVA: 0x0000224C File Offset: 0x0000124C
		public void IncrementBy(long value)
		{
			foreach (PerformanceCounter performanceCounter in this.counters)
			{
				performanceCounter.IncrementBy(value);
			}
		}

		// Token: 0x0600000D RID: 13 RVA: 0x0000227C File Offset: 0x0000127C
		public long GetValueFor(string instanceName)
		{
			foreach (PerformanceCounter performanceCounter in this.counters)
			{
				if (performanceCounter.InstanceName.Equals(instanceName))
				{
					return performanceCounter.RawValue;
				}
			}
			return -1L;
		}

		// Token: 0x0600000E RID: 14 RVA: 0x000022C0 File Offset: 0x000012C0
		public void SetValueFor(string instanceName, long value)
		{
			foreach (PerformanceCounter performanceCounter in this.counters)
			{
				if (performanceCounter.InstanceName.Equals(instanceName))
				{
					performanceCounter.RawValue = value;
					return;
				}
			}
		}

		// Token: 0x0600000F RID: 15 RVA: 0x000022FC File Offset: 0x000012FC
		protected PerformanceCounter InstantiateCounter(string instanceName)
		{
			return new PerformanceCounter(this.counterCategoryName, this.counterName, instanceName, false);
		}

		// Token: 0x04000003 RID: 3
		private PerformanceCounter[] counters;

		// Token: 0x04000004 RID: 4
		private string[] instanceNames;

		// Token: 0x04000005 RID: 5
		private string counterName;

		// Token: 0x04000006 RID: 6
		private string counterCategoryName;
	}
}
