using System;
using System.Collections.Generic;
using System.Configuration;
using Microsoft.Practices.EnterpriseLibrary.Common.Configuration.Manageability.Properties;

namespace Microsoft.Practices.EnterpriseLibrary.Common.Configuration.Manageability.Configuration
{
	// Token: 0x0200004A RID: 74
	public class ManageableConfigurationSourceElement : ConfigurationSourceElement
	{
		// Token: 0x060001D3 RID: 467 RVA: 0x00006454 File Offset: 0x00005454
		public ManageableConfigurationSourceElement() : base(Resources.ManageableConfigurationSourceName, typeof(ManageableConfigurationSource))
		{
		}

		// Token: 0x060001D4 RID: 468 RVA: 0x0000646B File Offset: 0x0000546B
		public ManageableConfigurationSourceElement(string name, string filePath, string applicationName) : this(name, filePath, applicationName, true, true)
		{
		}

		// Token: 0x060001D5 RID: 469 RVA: 0x00006478 File Offset: 0x00005478
		public ManageableConfigurationSourceElement(string name, string filePath, string applicationName, bool enableGroupPolicies, bool enableWmi) : base(name, typeof(ManageableConfigurationSource))
		{
			this.FilePath = filePath;
			this.ApplicationName = applicationName;
			this.EnableGroupPolicies = enableGroupPolicies;
			this.EnableWmi = enableWmi;
		}

		// Token: 0x1700008F RID: 143
		// (get) Token: 0x060001D6 RID: 470 RVA: 0x000064A9 File Offset: 0x000054A9
		// (set) Token: 0x060001D7 RID: 471 RVA: 0x000064BB File Offset: 0x000054BB
		[ConfigurationProperty("filePath", IsRequired = true)]
		public string FilePath
		{
			get
			{
				return (string)base["filePath"];
			}
			set
			{
				base["filePath"] = value;
			}
		}

		// Token: 0x17000090 RID: 144
		// (get) Token: 0x060001D8 RID: 472 RVA: 0x000064C9 File Offset: 0x000054C9
		// (set) Token: 0x060001D9 RID: 473 RVA: 0x000064DB File Offset: 0x000054DB
		[ConfigurationProperty("applicationName", IsRequired = true, DefaultValue = "Application")]
		[StringValidator(MinLength = 1, MaxLength = 255)]
		public string ApplicationName
		{
			get
			{
				return (string)base["applicationName"];
			}
			set
			{
				base["applicationName"] = value;
			}
		}

		// Token: 0x17000091 RID: 145
		// (get) Token: 0x060001DA RID: 474 RVA: 0x000064E9 File Offset: 0x000054E9
		// (set) Token: 0x060001DB RID: 475 RVA: 0x000064FB File Offset: 0x000054FB
		[ConfigurationProperty("enableWmi", DefaultValue = true)]
		public bool EnableWmi
		{
			get
			{
				return (bool)base["enableWmi"];
			}
			set
			{
				base["enableWmi"] = value;
			}
		}

		// Token: 0x17000092 RID: 146
		// (get) Token: 0x060001DC RID: 476 RVA: 0x0000650E File Offset: 0x0000550E
		// (set) Token: 0x060001DD RID: 477 RVA: 0x00006520 File Offset: 0x00005520
		[ConfigurationProperty("enableGroupPolicies", DefaultValue = true)]
		public bool EnableGroupPolicies
		{
			get
			{
				return (bool)base["enableGroupPolicies"];
			}
			set
			{
				base["enableGroupPolicies"] = value;
			}
		}

		// Token: 0x17000093 RID: 147
		// (get) Token: 0x060001DE RID: 478 RVA: 0x00006533 File Offset: 0x00005533
		[ConfigurationProperty("manageabilityProviders")]
		public NamedElementCollection<ConfigurationSectionManageabilityProviderData> ConfigurationManageabilityProviders
		{
			get
			{
				return (NamedElementCollection<ConfigurationSectionManageabilityProviderData>)base["manageabilityProviders"];
			}
		}

		// Token: 0x060001DF RID: 479 RVA: 0x00006548 File Offset: 0x00005548
		public override IConfigurationSource CreateSource()
		{
			IDictionary<string, ConfigurationSectionManageabilityProvider> dictionary = new Dictionary<string, ConfigurationSectionManageabilityProvider>(this.ConfigurationManageabilityProviders.Count);
			ManageabilityProviderBuilder manageabilityProviderBuilder = new ManageabilityProviderBuilder();
			foreach (ConfigurationSectionManageabilityProviderData configurationSectionManageabilityProviderData in this.ConfigurationManageabilityProviders)
			{
				ConfigurationSectionManageabilityProvider value = manageabilityProviderBuilder.CreateConfigurationSectionManageabilityProvider(configurationSectionManageabilityProviderData);
				dictionary.Add(configurationSectionManageabilityProviderData.Name, value);
			}
			return new ManageableConfigurationSource(this.FilePath, dictionary, this.EnableGroupPolicies, this.EnableWmi, this.ApplicationName);
		}

		// Token: 0x04000094 RID: 148
		private const string filePathPropertyName = "filePath";

		// Token: 0x04000095 RID: 149
		private const string applicationNamePropertyName = "applicationName";

		// Token: 0x04000096 RID: 150
		private const string enableWmiPropertyName = "enableWmi";

		// Token: 0x04000097 RID: 151
		private const string enableGroupPoliciesPropertyName = "enableGroupPolicies";

		// Token: 0x04000098 RID: 152
		private const string manageabilityProvidersCollectionPropertyName = "manageabilityProviders";

		// Token: 0x04000099 RID: 153
		public const int MinimumApplicationNameLength = 1;

		// Token: 0x0400009A RID: 154
		public const int MaximumApplicationNameLength = 255;
	}
}
