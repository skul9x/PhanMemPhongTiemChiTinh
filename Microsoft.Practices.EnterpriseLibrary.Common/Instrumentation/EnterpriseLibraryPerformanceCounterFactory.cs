using System;
using System.Collections.Generic;
using System.Diagnostics;

namespace Microsoft.Practices.EnterpriseLibrary.Common.Instrumentation
{
	// Token: 0x020000BA RID: 186
	public class EnterpriseLibraryPerformanceCounterFactory
	{
		// Token: 0x06000413 RID: 1043 RVA: 0x0000BA14 File Offset: 0x0000AA14
		public EnterpriseLibraryPerformanceCounter CreateCounter(string categoryName, string counterName, string[] instanceNames)
		{
			string str = categoryName.ToLowerInvariant() + counterName.ToLowerInvariant();
			PerformanceCounter[] array = new PerformanceCounter[instanceNames.Length];
			for (int i = 0; i < instanceNames.Length; i++)
			{
				string key = str + instanceNames[i].ToLowerInvariant();
				lock (this.lockObject)
				{
					if (!this.counterCache.ContainsKey(key))
					{
						PerformanceCounter value = new PerformanceCounter(categoryName, counterName, instanceNames[i], false);
						this.counterCache.Add(key, value);
					}
					array[i] = this.counterCache[key];
				}
			}
			return new EnterpriseLibraryPerformanceCounter(array);
		}

		// Token: 0x06000414 RID: 1044 RVA: 0x0000BAC0 File Offset: 0x0000AAC0
		public void ClearCachedCounters()
		{
			this.counterCache.Clear();
		}

		// Token: 0x0400012D RID: 301
		private Dictionary<string, PerformanceCounter> counterCache = new Dictionary<string, PerformanceCounter>();

		// Token: 0x0400012E RID: 302
		private object lockObject = new object();
	}
}
