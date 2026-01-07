using System;
using System.Collections.Generic;
using System.Configuration;
using System.Management.Instrumentation;

namespace Microsoft.Practices.EnterpriseLibrary.Common.Configuration.Manageability
{
	// Token: 0x02000070 RID: 112
	[ManagementEntity]
	public class InstrumentationSetting : ConfigurationSectionSetting
	{
		// Token: 0x060002DD RID: 733 RVA: 0x0000868B File Offset: 0x0000768B
		public InstrumentationSetting(ConfigurationElement sourceElement, bool eventLoggingEnabled, bool performanceCountersEnabled, bool wmiEnabled) : base(sourceElement)
		{
			this.eventLoggingEnabled = eventLoggingEnabled;
			this.performanceCountersEnabled = performanceCountersEnabled;
			this.wmiEnabled = wmiEnabled;
		}

		// Token: 0x170000D9 RID: 217
		// (get) Token: 0x060002DE RID: 734 RVA: 0x000086AA File Offset: 0x000076AA
		// (set) Token: 0x060002DF RID: 735 RVA: 0x000086B2 File Offset: 0x000076B2
		[ManagementConfiguration]
		public bool EventLoggingEnabled
		{
			get
			{
				return this.eventLoggingEnabled;
			}
			set
			{
				this.eventLoggingEnabled = value;
			}
		}

		// Token: 0x170000DA RID: 218
		// (get) Token: 0x060002E0 RID: 736 RVA: 0x000086BB File Offset: 0x000076BB
		// (set) Token: 0x060002E1 RID: 737 RVA: 0x000086C3 File Offset: 0x000076C3
		[ManagementConfiguration]
		public bool PerformanceCountersEnabled
		{
			get
			{
				return this.performanceCountersEnabled;
			}
			set
			{
				this.performanceCountersEnabled = value;
			}
		}

		// Token: 0x170000DB RID: 219
		// (get) Token: 0x060002E2 RID: 738 RVA: 0x000086CC File Offset: 0x000076CC
		// (set) Token: 0x060002E3 RID: 739 RVA: 0x000086D4 File Offset: 0x000076D4
		[ManagementConfiguration]
		public bool WmiEnabled
		{
			get
			{
				return this.wmiEnabled;
			}
			set
			{
				this.wmiEnabled = value;
			}
		}

		// Token: 0x060002E4 RID: 740 RVA: 0x000086DD File Offset: 0x000076DD
		[ManagementBind]
		public static InstrumentationSetting BindInstance(string ApplicationName, string SectionName)
		{
			return ConfigurationSectionSetting.BindInstance<InstrumentationSetting>(ApplicationName, SectionName);
		}

		// Token: 0x060002E5 RID: 741 RVA: 0x000086E6 File Offset: 0x000076E6
		[ManagementEnumerator]
		public static IEnumerable<InstrumentationSetting> GetInstances()
		{
			return ConfigurationSectionSetting.GetInstances<InstrumentationSetting>();
		}

		// Token: 0x060002E6 RID: 742 RVA: 0x000086ED File Offset: 0x000076ED
		protected override bool SaveChanges(ConfigurationElement sourceElement)
		{
			return InstrumentationConfigurationSectionWmiMapper.SaveChanges(this, sourceElement);
		}

		// Token: 0x040000CF RID: 207
		private bool eventLoggingEnabled;

		// Token: 0x040000D0 RID: 208
		private bool performanceCountersEnabled;

		// Token: 0x040000D1 RID: 209
		private bool wmiEnabled;
	}
}
