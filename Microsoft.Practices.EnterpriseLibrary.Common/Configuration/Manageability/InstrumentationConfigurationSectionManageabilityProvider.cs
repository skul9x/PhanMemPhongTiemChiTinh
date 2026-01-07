using System;
using System.Collections.Generic;
using Microsoft.Practices.EnterpriseLibrary.Common.Configuration.Manageability.Adm;
using Microsoft.Practices.EnterpriseLibrary.Common.Configuration.Manageability.Properties;
using Microsoft.Practices.EnterpriseLibrary.Common.Instrumentation.Configuration;

namespace Microsoft.Practices.EnterpriseLibrary.Common.Configuration.Manageability
{
	// Token: 0x02000056 RID: 86
	public class InstrumentationConfigurationSectionManageabilityProvider : ConfigurationSectionManageabilityProviderBase<InstrumentationConfigurationSection>
	{
		// Token: 0x0600020A RID: 522 RVA: 0x00006BB0 File Offset: 0x00005BB0
		public InstrumentationConfigurationSectionManageabilityProvider(IDictionary<Type, ConfigurationElementManageabilityProvider> subProviders) : base(subProviders)
		{
			InstrumentationConfigurationSectionWmiMapper.RegisterWmiTypes();
		}

		// Token: 0x17000097 RID: 151
		// (get) Token: 0x0600020B RID: 523 RVA: 0x00006BBE File Offset: 0x00005BBE
		protected override string SectionCategoryName
		{
			get
			{
				return Resources.InstrumentationSectionCategoryName;
			}
		}

		// Token: 0x17000098 RID: 152
		// (get) Token: 0x0600020C RID: 524 RVA: 0x00006BC5 File Offset: 0x00005BC5
		protected override string SectionName
		{
			get
			{
				return "instrumentationConfiguration";
			}
		}

		// Token: 0x0600020D RID: 525 RVA: 0x00006BCC File Offset: 0x00005BCC
		protected override void AddAdministrativeTemplateDirectives(AdmContentBuilder contentBuilder, InstrumentationConfigurationSection configurationSection, IConfigurationSource configurationSource, string sectionKey)
		{
			contentBuilder.StartPolicy(Resources.InstrumentationSectionPolicyName, sectionKey);
			contentBuilder.AddCheckboxPart(Resources.InstrumentationSectionEventLoggingEnabledPartName, "eventLoggingEnabled", configurationSection.EventLoggingEnabled);
			contentBuilder.AddCheckboxPart(Resources.InstrumentationSectionPerformanceCountersEnabledPartName, "performanceCountersEnabled", configurationSection.PerformanceCountersEnabled);
			contentBuilder.AddCheckboxPart(Resources.InstrumentationSectionWmiEnabledPartName, "wmiEnabled", configurationSection.WmiEnabled);
			contentBuilder.EndPolicy();
		}

		// Token: 0x0600020E RID: 526 RVA: 0x00006C2E File Offset: 0x00005C2E
		protected override void GenerateWmiObjectsForConfigurationSection(InstrumentationConfigurationSection configurationSection, ICollection<ConfigurationSetting> wmiSettings)
		{
			InstrumentationConfigurationSectionWmiMapper.GenerateWmiObjects(configurationSection, wmiSettings);
		}

		// Token: 0x0600020F RID: 527 RVA: 0x00006C37 File Offset: 0x00005C37
		protected override void OverrideWithGroupPoliciesAndGenerateWmiObjectsForConfigurationElements(InstrumentationConfigurationSection configurationSection, bool readGroupPolicies, IRegistryKey machineKey, IRegistryKey userKey, bool generateWmiObjects, ICollection<ConfigurationSetting> wmiSettings)
		{
		}

		// Token: 0x06000210 RID: 528 RVA: 0x00006C3C File Offset: 0x00005C3C
		protected override void OverrideWithGroupPoliciesForConfigurationSection(InstrumentationConfigurationSection configurationSection, IRegistryKey policyKey)
		{
			bool? boolValue = policyKey.GetBoolValue("eventLoggingEnabled");
			bool? boolValue2 = policyKey.GetBoolValue("performanceCountersEnabled");
			bool? boolValue3 = policyKey.GetBoolValue("wmiEnabled");
			configurationSection.EventLoggingEnabled = boolValue.Value;
			configurationSection.PerformanceCountersEnabled = boolValue2.Value;
			configurationSection.WmiEnabled = boolValue3.Value;
		}

		// Token: 0x040000A8 RID: 168
		public const string EventLoggingEnabledPropertyName = "eventLoggingEnabled";

		// Token: 0x040000A9 RID: 169
		public const string PerformanceCountersEnabledPropertyName = "performanceCountersEnabled";

		// Token: 0x040000AA RID: 170
		public const string WmiEnabledPropertyName = "wmiEnabled";
	}
}
