using System;
using System.Configuration;
using Microsoft.Practices.EnterpriseLibrary.Common.Configuration;

namespace Microsoft.Practices.EnterpriseLibrary.Common.Instrumentation.Configuration
{
	// Token: 0x020000B8 RID: 184
	public class InstrumentationConfigurationSection : SerializableConfigurationSection
	{
		// Token: 0x170000F0 RID: 240
		// (get) Token: 0x06000403 RID: 1027 RVA: 0x0000B8C2 File Offset: 0x0000A8C2
		internal bool InstrumentationIsEntirelyDisabled
		{
			get
			{
				return !this.PerformanceCountersEnabled && !this.EventLoggingEnabled && !this.WmiEnabled;
			}
		}

		// Token: 0x06000404 RID: 1028 RVA: 0x0000B8DF File Offset: 0x0000A8DF
		public InstrumentationConfigurationSection(bool performanceCountersEnabled, bool eventLoggingEnabled, bool wmiEnabled) : this(performanceCountersEnabled, eventLoggingEnabled, wmiEnabled, "")
		{
			this.PerformanceCountersEnabled = performanceCountersEnabled;
			this.EventLoggingEnabled = eventLoggingEnabled;
			this.WmiEnabled = wmiEnabled;
		}

		// Token: 0x06000405 RID: 1029 RVA: 0x0000B904 File Offset: 0x0000A904
		public InstrumentationConfigurationSection(bool performanceCountersEnabled, bool eventLoggingEnabled, bool wmiEnabled, string applicationInstanceName)
		{
			this.PerformanceCountersEnabled = performanceCountersEnabled;
			this.EventLoggingEnabled = eventLoggingEnabled;
			this.WmiEnabled = wmiEnabled;
			this.ApplicationInstanceName = applicationInstanceName;
		}

		// Token: 0x06000406 RID: 1030 RVA: 0x0000B929 File Offset: 0x0000A929
		public InstrumentationConfigurationSection()
		{
		}

		// Token: 0x170000F1 RID: 241
		// (get) Token: 0x06000407 RID: 1031 RVA: 0x0000B931 File Offset: 0x0000A931
		// (set) Token: 0x06000408 RID: 1032 RVA: 0x0000B943 File Offset: 0x0000A943
		[ConfigurationProperty("performanceCountersEnabled", IsRequired = false, DefaultValue = false)]
		public bool PerformanceCountersEnabled
		{
			get
			{
				return (bool)base["performanceCountersEnabled"];
			}
			set
			{
				base["performanceCountersEnabled"] = value;
			}
		}

		// Token: 0x170000F2 RID: 242
		// (get) Token: 0x06000409 RID: 1033 RVA: 0x0000B956 File Offset: 0x0000A956
		// (set) Token: 0x0600040A RID: 1034 RVA: 0x0000B968 File Offset: 0x0000A968
		[ConfigurationProperty("eventLoggingEnabled", IsRequired = false, DefaultValue = false)]
		public bool EventLoggingEnabled
		{
			get
			{
				return (bool)base["eventLoggingEnabled"];
			}
			set
			{
				base["eventLoggingEnabled"] = value;
			}
		}

		// Token: 0x170000F3 RID: 243
		// (get) Token: 0x0600040B RID: 1035 RVA: 0x0000B97B File Offset: 0x0000A97B
		// (set) Token: 0x0600040C RID: 1036 RVA: 0x0000B98D File Offset: 0x0000A98D
		[ConfigurationProperty("wmiEnabled", IsRequired = false, DefaultValue = false)]
		public bool WmiEnabled
		{
			get
			{
				return (bool)base["wmiEnabled"];
			}
			set
			{
				base["wmiEnabled"] = value;
			}
		}

		// Token: 0x170000F4 RID: 244
		// (get) Token: 0x0600040D RID: 1037 RVA: 0x0000B9A0 File Offset: 0x0000A9A0
		// (set) Token: 0x0600040E RID: 1038 RVA: 0x0000B9B2 File Offset: 0x0000A9B2
		[ConfigurationProperty("applicationInstanceName", IsRequired = false, DefaultValue = "")]
		public string ApplicationInstanceName
		{
			get
			{
				return (string)base["applicationInstanceName"];
			}
			set
			{
				base["applicationInstanceName"] = value;
			}
		}

		// Token: 0x04000128 RID: 296
		private const string performanceCountersEnabled = "performanceCountersEnabled";

		// Token: 0x04000129 RID: 297
		private const string eventLoggingEnabled = "eventLoggingEnabled";

		// Token: 0x0400012A RID: 298
		private const string wmiEnabled = "wmiEnabled";

		// Token: 0x0400012B RID: 299
		private const string applicationInstanceName = "applicationInstanceName";

		// Token: 0x0400012C RID: 300
		public const string SectionName = "instrumentationConfiguration";
	}
}
