using System;
using System.Configuration;
using System.IO;
using Microsoft.Practices.EnterpriseLibrary.Common.Properties;

namespace Microsoft.Practices.EnterpriseLibrary.Common.Configuration
{
	// Token: 0x0200009F RID: 159
	[ConfigurationElementType(typeof(SystemConfigurationSourceElement))]
	public class SystemConfigurationSource : IConfigurationSource
	{
		// Token: 0x060003AA RID: 938 RVA: 0x0000A3F6 File Offset: 0x000093F6
		public ConfigurationSection GetSection(string sectionName)
		{
			return SystemConfigurationSource.implementation.GetSection(sectionName);
		}

		// Token: 0x060003AB RID: 939 RVA: 0x0000A403 File Offset: 0x00009403
		public void AddSectionChangeHandler(string sectionName, ConfigurationChangedEventHandler handler)
		{
			SystemConfigurationSource.implementation.AddSectionChangeHandler(sectionName, handler);
		}

		// Token: 0x060003AC RID: 940 RVA: 0x0000A411 File Offset: 0x00009411
		public void RemoveSectionChangeHandler(string sectionName, ConfigurationChangedEventHandler handler)
		{
			SystemConfigurationSource.implementation.RemoveSectionChangeHandler(sectionName, handler);
		}

		// Token: 0x060003AD RID: 941 RVA: 0x0000A420 File Offset: 0x00009420
		public static void ResetImplementation(bool refreshing)
		{
			SystemConfigurationSourceImplementation systemConfigurationSourceImplementation = SystemConfigurationSource.implementation;
			SystemConfigurationSource.implementation = new SystemConfigurationSourceImplementation(refreshing);
			systemConfigurationSourceImplementation.Dispose();
		}

		// Token: 0x170000EC RID: 236
		// (get) Token: 0x060003AE RID: 942 RVA: 0x0000A444 File Offset: 0x00009444
		public static BaseFileConfigurationSourceImplementation Implementation
		{
			get
			{
				return SystemConfigurationSource.implementation;
			}
		}

		// Token: 0x060003AF RID: 943 RVA: 0x0000A44C File Offset: 0x0000944C
		public void Save(string fileName, string section, ConfigurationSection configurationSection)
		{
			SystemConfigurationSource.ValidateArgumentsAndFileExists(fileName, section, configurationSection);
			Configuration configuration = ConfigurationManager.OpenMappedExeConfiguration(new ExeConfigurationFileMap
			{
				ExeConfigFilename = fileName
			}, ConfigurationUserLevel.None);
			configuration.Sections.Remove(section);
			configuration.Sections.Add(section, configurationSection);
			configuration.Save();
		}

		// Token: 0x060003B0 RID: 944 RVA: 0x0000A498 File Offset: 0x00009498
		public void Remove(string fileName, string section)
		{
			if (string.IsNullOrEmpty(fileName))
			{
				throw new ArgumentException(Resources.ExceptionStringNullOrEmpty, "fileName");
			}
			if (string.IsNullOrEmpty(section))
			{
				throw new ArgumentException(Resources.ExceptionStringNullOrEmpty, "section");
			}
			Configuration configuration = ConfigurationManager.OpenMappedExeConfiguration(new ExeConfigurationFileMap
			{
				ExeConfigFilename = fileName
			}, ConfigurationUserLevel.None);
			configuration.Sections.Remove(section);
			configuration.Save();
		}

		// Token: 0x060003B1 RID: 945 RVA: 0x0000A4FC File Offset: 0x000094FC
		public void Add(IConfigurationParameter addParameter, string sectionName, ConfigurationSection configurationSection)
		{
			FileConfigurationParameter fileConfigurationParameter = addParameter as FileConfigurationParameter;
			if (fileConfigurationParameter == null)
			{
				throw new ArgumentException(string.Format(Resources.Culture, Resources.ExceptionUnexpectedType, new object[]
				{
					typeof(FileConfigurationParameter).Name
				}), "saveParameter");
			}
			this.Save(fileConfigurationParameter.FileName, sectionName, configurationSection);
		}

		// Token: 0x060003B2 RID: 946 RVA: 0x0000A558 File Offset: 0x00009558
		public void Remove(IConfigurationParameter removeParameter, string sectionName)
		{
			FileConfigurationParameter fileConfigurationParameter = removeParameter as FileConfigurationParameter;
			if (fileConfigurationParameter == null)
			{
				throw new ArgumentException(string.Format(Resources.Culture, Resources.ExceptionUnexpectedType, new object[]
				{
					typeof(FileConfigurationParameter).Name
				}), "saveParameter");
			}
			this.Remove(fileConfigurationParameter.FileName, sectionName);
		}

		// Token: 0x060003B3 RID: 947 RVA: 0x0000A5B0 File Offset: 0x000095B0
		private static void ValidateArgumentsAndFileExists(string fileName, string section, ConfigurationSection configurationSection)
		{
			if (string.IsNullOrEmpty(fileName))
			{
				throw new ArgumentException(Resources.ExceptionStringNullOrEmpty, "fileName");
			}
			if (string.IsNullOrEmpty(section))
			{
				throw new ArgumentException(Resources.ExceptionStringNullOrEmpty, "section");
			}
			if (configurationSection == null)
			{
				throw new ArgumentNullException("configurationSection");
			}
			if (!File.Exists(fileName))
			{
				throw new FileNotFoundException(string.Format(Resources.ExceptionConfigurationFileNotFound, section), fileName);
			}
		}

		// Token: 0x0400010F RID: 271
		private static SystemConfigurationSourceImplementation implementation = new SystemConfigurationSourceImplementation(true);
	}
}
