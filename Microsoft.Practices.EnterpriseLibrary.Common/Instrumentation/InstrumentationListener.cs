using System;
using System.Management.Instrumentation;

namespace Microsoft.Practices.EnterpriseLibrary.Common.Instrumentation
{
	// Token: 0x020000C1 RID: 193
	public abstract class InstrumentationListener
	{
		// Token: 0x170000FC RID: 252
		// (get) Token: 0x0600042F RID: 1071 RVA: 0x0000BD34 File Offset: 0x0000AD34
		// (set) Token: 0x06000430 RID: 1072 RVA: 0x0000BD3C File Offset: 0x0000AD3C
		public bool EventLoggingEnabled
		{
			get
			{
				return this.eventLoggingEnabled;
			}
			protected set
			{
				this.eventLoggingEnabled = value;
			}
		}

		// Token: 0x170000FD RID: 253
		// (get) Token: 0x06000431 RID: 1073 RVA: 0x0000BD45 File Offset: 0x0000AD45
		// (set) Token: 0x06000432 RID: 1074 RVA: 0x0000BD4D File Offset: 0x0000AD4D
		public bool PerformanceCountersEnabled
		{
			get
			{
				return this.performanceCountersEnabled;
			}
			protected set
			{
				this.performanceCountersEnabled = value;
			}
		}

		// Token: 0x170000FE RID: 254
		// (get) Token: 0x06000433 RID: 1075 RVA: 0x0000BD56 File Offset: 0x0000AD56
		// (set) Token: 0x06000434 RID: 1076 RVA: 0x0000BD5E File Offset: 0x0000AD5E
		public bool WmiEnabled
		{
			get
			{
				return this.wmiEnabled;
			}
			protected set
			{
				this.wmiEnabled = value;
			}
		}

		// Token: 0x06000435 RID: 1077 RVA: 0x0000BD68 File Offset: 0x0000AD68
		protected InstrumentationListener(bool performanceCountersEnabled, bool eventLoggingEnabled, bool wmiEnabled, IPerformanceCounterNameFormatter nameFormatter)
		{
			string[] instanceNames = new string[]
			{
				"Total"
			};
			this.Initialize(performanceCountersEnabled, eventLoggingEnabled, wmiEnabled, nameFormatter, instanceNames);
		}

		// Token: 0x06000436 RID: 1078 RVA: 0x0000BD98 File Offset: 0x0000AD98
		protected InstrumentationListener(string instanceName, bool performanceCountersEnabled, bool eventLoggingEnabled, bool wmiEnabled, IPerformanceCounterNameFormatter nameFormatter) : this(InstrumentationListener.CreateDefaultInstanceNames(instanceName), performanceCountersEnabled, eventLoggingEnabled, wmiEnabled, nameFormatter)
		{
		}

		// Token: 0x06000437 RID: 1079 RVA: 0x0000BDAC File Offset: 0x0000ADAC
		protected InstrumentationListener(string[] instanceNames, bool performanceCountersEnabled, bool eventLoggingEnabled, bool wmiEnabled, IPerformanceCounterNameFormatter nameFormatter)
		{
			this.Initialize(performanceCountersEnabled, eventLoggingEnabled, wmiEnabled, nameFormatter, instanceNames);
		}

		// Token: 0x06000438 RID: 1080 RVA: 0x0000BDC4 File Offset: 0x0000ADC4
		protected string GetEventSourceName()
		{
			Type type = base.GetType();
			object[] customAttributes = type.GetCustomAttributes(typeof(EventLogDefinitionAttribute), false);
			return ((EventLogDefinitionAttribute)customAttributes[0]).SourceName;
		}

		// Token: 0x06000439 RID: 1081 RVA: 0x0000BDF8 File Offset: 0x0000ADF8
		private static string[] CreateDefaultInstanceNames(string instanceName)
		{
			return new string[]
			{
				"Total",
				instanceName
			};
		}

		// Token: 0x0600043A RID: 1082 RVA: 0x0000BE19 File Offset: 0x0000AE19
		private void Initialize(bool performanceCountersEnabled, bool eventLoggingEnabled, bool wmiEnabled, IPerformanceCounterNameFormatter nameFormatter, string[] instanceNames)
		{
			this.performanceCountersEnabled = performanceCountersEnabled;
			this.eventLoggingEnabled = eventLoggingEnabled;
			this.wmiEnabled = wmiEnabled;
			this.nameFormatter = nameFormatter;
			if (performanceCountersEnabled)
			{
				this.FormatCounterInstanceNames(nameFormatter, instanceNames);
				this.CreatePerformanceCounters(instanceNames);
			}
		}

		// Token: 0x0600043B RID: 1083 RVA: 0x0000BE50 File Offset: 0x0000AE50
		private void FormatCounterInstanceNames(IPerformanceCounterNameFormatter nameFormatter, string[] instanceNames)
		{
			for (int i = 0; i < instanceNames.Length; i++)
			{
				instanceNames[i] = nameFormatter.CreateName(instanceNames[i]);
			}
		}

		// Token: 0x0600043C RID: 1084 RVA: 0x0000BE77 File Offset: 0x0000AE77
		protected virtual void CreatePerformanceCounters(string[] instanceNames)
		{
		}

		// Token: 0x0600043D RID: 1085 RVA: 0x0000BE79 File Offset: 0x0000AE79
		protected string CreateInstanceName(string nameSuffix)
		{
			return this.nameFormatter.CreateName(nameSuffix);
		}

		// Token: 0x0600043E RID: 1086 RVA: 0x0000BE87 File Offset: 0x0000AE87
		protected void FireManagementInstrumentation(BaseWmiEvent wmiEvent)
		{
			Instrumentation.Fire(wmiEvent);
		}

		// Token: 0x04000138 RID: 312
		private const string DefaultCounterName = "Total";

		// Token: 0x04000139 RID: 313
		private IPerformanceCounterNameFormatter nameFormatter;

		// Token: 0x0400013A RID: 314
		private bool performanceCountersEnabled;

		// Token: 0x0400013B RID: 315
		private bool eventLoggingEnabled;

		// Token: 0x0400013C RID: 316
		private bool wmiEnabled;
	}
}
