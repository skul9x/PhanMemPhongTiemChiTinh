using System;
using System.Collections.Generic;
using System.Configuration;
using Microsoft.Practices.EnterpriseLibrary.Common.Configuration.Manageability.Configuration;
using Microsoft.Practices.EnterpriseLibrary.Common.Configuration.Manageability.Properties;

namespace Microsoft.Practices.EnterpriseLibrary.Common.Configuration.Manageability
{
	// Token: 0x02000060 RID: 96
	[ConfigurationElementType(typeof(ManageableConfigurationSourceElement))]
	public class ManageableConfigurationSource : IConfigurationSource
	{
		// Token: 0x0600023C RID: 572 RVA: 0x000072EF File Offset: 0x000062EF
		public ManageableConfigurationSource(string configurationFilePath, IDictionary<string, ConfigurationSectionManageabilityProvider> manageabilityProviders, bool readGroupPolicies, bool generateWmiObjects, string applicationName) : this(ManageableConfigurationSource.GetManageableConfigurationSourceImplementation(configurationFilePath, manageabilityProviders, readGroupPolicies, generateWmiObjects, applicationName))
		{
		}

		// Token: 0x0600023D RID: 573 RVA: 0x00007303 File Offset: 0x00006303
		public ManageableConfigurationSource(ManageableConfigurationSourceImplementation implementation)
		{
			this.implementation = implementation;
		}

		// Token: 0x1700009E RID: 158
		// (get) Token: 0x0600023E RID: 574 RVA: 0x00007312 File Offset: 0x00006312
		public ManageableConfigurationSourceImplementation Implementation
		{
			get
			{
				return this.implementation;
			}
		}

		// Token: 0x0600023F RID: 575 RVA: 0x0000731A File Offset: 0x0000631A
		public void Add(IConfigurationParameter saveParameter, string sectionName, ConfigurationSection configurationSection)
		{
			throw new NotImplementedException(Resources.ManageableConfigurationSourceUpdateNotAvailable);
		}

		// Token: 0x06000240 RID: 576 RVA: 0x00007326 File Offset: 0x00006326
		public void AddSectionChangeHandler(string sectionName, ConfigurationChangedEventHandler handler)
		{
			ManageableConfigurationSource.CheckSectionName(sectionName);
			ManageableConfigurationSource.CheckHandler(handler);
			this.implementation.AddSectionChangeHandler(sectionName, handler);
		}

		// Token: 0x06000241 RID: 577 RVA: 0x00007341 File Offset: 0x00006341
		private static void CheckApplicationName(string applicationName)
		{
			if (string.IsNullOrEmpty(applicationName))
			{
				throw new ArgumentNullException("applicationName");
			}
			if (applicationName.Length > 255)
			{
				throw new ArgumentException(Resources.ExceptionApplicationNameTooLong, "applicationName");
			}
		}

		// Token: 0x06000242 RID: 578 RVA: 0x00007373 File Offset: 0x00006373
		private static void CheckFilePath(string configurationFilePath)
		{
			if (string.IsNullOrEmpty(configurationFilePath))
			{
				throw new ArgumentNullException("configurationFilePath");
			}
		}

		// Token: 0x06000243 RID: 579 RVA: 0x00007388 File Offset: 0x00006388
		private static void CheckHandler(MulticastDelegate handler)
		{
			if (handler == null)
			{
				throw new ArgumentNullException("handler");
			}
		}

		// Token: 0x06000244 RID: 580 RVA: 0x00007398 File Offset: 0x00006398
		private static void CheckProvidersMapping(IDictionary<string, ConfigurationSectionManageabilityProvider> manageabilityProviders)
		{
			if (manageabilityProviders == null)
			{
				throw new ArgumentNullException("manageabilityProviders");
			}
		}

		// Token: 0x06000245 RID: 581 RVA: 0x000073A8 File Offset: 0x000063A8
		private static void CheckSectionName(string sectionName)
		{
			if (string.IsNullOrEmpty(sectionName))
			{
				throw new ArgumentNullException("sectionName");
			}
		}

		// Token: 0x06000246 RID: 582 RVA: 0x000073BD File Offset: 0x000063BD
		private static ManageableConfigurationSourceImplementation GetManageableConfigurationSourceImplementation(string configurationFilePath, IDictionary<string, ConfigurationSectionManageabilityProvider> manageabilityProviders, bool readGroupPolicies, bool generateWmiObjects, string applicationName)
		{
			ManageableConfigurationSource.CheckFilePath(configurationFilePath);
			ManageableConfigurationSource.CheckApplicationName(applicationName);
			ManageableConfigurationSource.CheckProvidersMapping(manageabilityProviders);
			return ManageableConfigurationSource.singletonHelper.GetInstance(configurationFilePath, manageabilityProviders, readGroupPolicies, generateWmiObjects, applicationName);
		}

		// Token: 0x06000247 RID: 583 RVA: 0x000073E2 File Offset: 0x000063E2
		public ConfigurationSection GetSection(string sectionName)
		{
			ManageableConfigurationSource.CheckSectionName(sectionName);
			return this.implementation.GetSection(sectionName);
		}

		// Token: 0x06000248 RID: 584 RVA: 0x000073F6 File Offset: 0x000063F6
		public void Remove(IConfigurationParameter removeParameter, string sectionName)
		{
			throw new NotImplementedException(Resources.ManageableConfigurationSourceUpdateNotAvailable);
		}

		// Token: 0x06000249 RID: 585 RVA: 0x00007402 File Offset: 0x00006402
		public void RemoveSectionChangeHandler(string sectionName, ConfigurationChangedEventHandler handler)
		{
			ManageableConfigurationSource.CheckSectionName(sectionName);
			ManageableConfigurationSource.CheckHandler(handler);
			this.implementation.RemoveSectionChangeHandler(sectionName, handler);
		}

		// Token: 0x0600024A RID: 586 RVA: 0x00007420 File Offset: 0x00006420
		public static void ResetAllImplementations()
		{
			ManageableConfigurationSourceSingletonHelper manageableConfigurationSourceSingletonHelper = ManageableConfigurationSource.singletonHelper;
			ManageableConfigurationSource.singletonHelper = new ManageableConfigurationSourceSingletonHelper();
			manageableConfigurationSourceSingletonHelper.Dispose();
		}

		// Token: 0x040000B8 RID: 184
		private static ManageableConfigurationSourceSingletonHelper singletonHelper = new ManageableConfigurationSourceSingletonHelper();

		// Token: 0x040000B9 RID: 185
		private readonly ManageableConfigurationSourceImplementation implementation;
	}
}
