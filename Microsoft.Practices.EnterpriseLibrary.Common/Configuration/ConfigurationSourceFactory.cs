using System;
using System.Configuration;
using Microsoft.Practices.EnterpriseLibrary.Common.Properties;

namespace Microsoft.Practices.EnterpriseLibrary.Common.Configuration
{
	// Token: 0x0200001A RID: 26
	public static class ConfigurationSourceFactory
	{
		// Token: 0x060000AE RID: 174 RVA: 0x00003494 File Offset: 0x00002494
		public static IConfigurationSource Create(string name)
		{
			if (string.IsNullOrEmpty(name))
			{
				throw new ArgumentNullException("name");
			}
			ConfigurationSourceSection configurationSourceSection = ConfigurationSourceSection.GetConfigurationSourceSection();
			if (configurationSourceSection == null)
			{
				throw new ConfigurationErrorsException(Resources.ExceptionConfigurationSourceSectionNotFound);
			}
			ConfigurationSourceElement configurationSourceElement = configurationSourceSection.Sources.Get(name);
			if (configurationSourceElement == null)
			{
				throw new ConfigurationErrorsException(string.Format(Resources.Culture, Resources.ExceptionNamedConfigurationNotFound, new object[]
				{
					name,
					"ConfigurationSourceFactory"
				}));
			}
			return configurationSourceElement.CreateSource();
		}

		// Token: 0x060000AF RID: 175 RVA: 0x0000350C File Offset: 0x0000250C
		public static IConfigurationSource Create()
		{
			ConfigurationSourceSection configurationSourceSection = ConfigurationSourceSection.GetConfigurationSourceSection();
			if (configurationSourceSection == null)
			{
				return new SystemConfigurationSource();
			}
			string selectedSource = configurationSourceSection.SelectedSource;
			if (!string.IsNullOrEmpty(selectedSource))
			{
				return ConfigurationSourceFactory.Create(selectedSource);
			}
			throw new ConfigurationErrorsException(Resources.ExceptionSystemSourceNotDefined);
		}
	}
}
