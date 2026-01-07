using System;
using System.Collections.Generic;
using System.Configuration;
using System.IO;
using Microsoft.Practices.EnterpriseLibrary.Common.Properties;

namespace Microsoft.Practices.EnterpriseLibrary.Common.Configuration
{
	// Token: 0x0200002A RID: 42
	[ConfigurationElementType(typeof(FileConfigurationSourceElement))]
	public class FileConfigurationSource : IConfigurationSource, IProtectedConfigurationSource
	{
		// Token: 0x060000F3 RID: 243 RVA: 0x00003C04 File Offset: 0x00002C04
		public FileConfigurationSource(string configurationFilepath)
		{
			if (string.IsNullOrEmpty(configurationFilepath))
			{
				throw new ArgumentException(Resources.ExceptionStringNullOrEmpty, "configurationFilepath");
			}
			this.configurationFilepath = FileConfigurationSource.RootConfigurationFilePath(configurationFilepath);
			if (!File.Exists(this.configurationFilepath))
			{
				throw new FileNotFoundException(string.Format(Resources.Culture, Resources.ExceptionConfigurationLoadFileNotFound, new object[]
				{
					this.configurationFilepath
				}));
			}
			FileConfigurationSource.EnsureImplementation(this.configurationFilepath);
		}

		// Token: 0x060000F4 RID: 244 RVA: 0x00003C79 File Offset: 0x00002C79
		public ConfigurationSection GetSection(string sectionName)
		{
			return FileConfigurationSource.implementationByFilepath[this.configurationFilepath].GetSection(sectionName);
		}

		// Token: 0x060000F5 RID: 245 RVA: 0x00003C91 File Offset: 0x00002C91
		public void AddSectionChangeHandler(string sectionName, ConfigurationChangedEventHandler handler)
		{
			FileConfigurationSource.implementationByFilepath[this.configurationFilepath].AddSectionChangeHandler(sectionName, handler);
		}

		// Token: 0x060000F6 RID: 246 RVA: 0x00003CAA File Offset: 0x00002CAA
		public void RemoveSectionChangeHandler(string sectionName, ConfigurationChangedEventHandler handler)
		{
			FileConfigurationSource.implementationByFilepath[this.configurationFilepath].RemoveSectionChangeHandler(sectionName, handler);
		}

		// Token: 0x060000F7 RID: 247 RVA: 0x00003CC3 File Offset: 0x00002CC3
		public void Save(string fileName, string section, ConfigurationSection configurationSection)
		{
			FileConfigurationSource.ValidateArgumentsAndFileExists(fileName, section, configurationSection);
			this.InternalSave(fileName, section, configurationSection, string.Empty);
		}

		// Token: 0x060000F8 RID: 248 RVA: 0x00003CDB File Offset: 0x00002CDB
		public void Save(string fileName, string section, ConfigurationSection configurationSection, string protectionProvider)
		{
			FileConfigurationSource.ValidateArgumentsAndFileExists(fileName, section, configurationSection);
			if (string.IsNullOrEmpty(protectionProvider))
			{
				throw new ArgumentException(Resources.ExceptionStringNullOrEmpty, "protectionProvider");
			}
			this.InternalSave(fileName, section, configurationSection, protectionProvider);
		}

		// Token: 0x060000F9 RID: 249 RVA: 0x00003D0C File Offset: 0x00002D0C
		private void InternalSave(string fileName, string section, ConfigurationSection configurationSection, string protectionProvider)
		{
			Configuration configuration = ConfigurationManager.OpenMappedExeConfiguration(new ExeConfigurationFileMap
			{
				ExeConfigFilename = fileName
			}, ConfigurationUserLevel.None);
			if (typeof(ConnectionStringsSection) == configurationSection.GetType())
			{
				configuration.Sections.Remove(section);
				this.UpdateConnectionStrings(section, configurationSection, configuration, protectionProvider);
			}
			else if (typeof(AppSettingsSection) == configurationSection.GetType())
			{
				this.UpdateApplicationSettings(section, configurationSection, configuration, protectionProvider);
			}
			else
			{
				configuration.Sections.Remove(section);
				configuration.Sections.Add(section, configurationSection);
				FileConfigurationSource.ProtectConfigurationSection(configurationSection, protectionProvider);
			}
			configuration.Save();
			FileConfigurationSource.UpdateImplementation(fileName);
		}

		// Token: 0x060000FA RID: 250 RVA: 0x00003DA8 File Offset: 0x00002DA8
		private static void ProtectConfigurationSection(ConfigurationSection configurationSection, string protectionProvider)
		{
			if (!string.IsNullOrEmpty(protectionProvider))
			{
				if (configurationSection.SectionInformation.ProtectionProvider == null || configurationSection.SectionInformation.ProtectionProvider.Name != protectionProvider)
				{
					configurationSection.SectionInformation.ProtectSection(protectionProvider);
					return;
				}
			}
			else if (configurationSection.SectionInformation.ProtectionProvider != null)
			{
				configurationSection.SectionInformation.UnprotectSection();
			}
		}

		// Token: 0x060000FB RID: 251 RVA: 0x00003E08 File Offset: 0x00002E08
		private void UpdateApplicationSettings(string section, ConfigurationSection configurationSection, Configuration config, string protectionProvider)
		{
			AppSettingsSection appSettings = config.AppSettings;
			if (appSettings == null)
			{
				config.Sections.Add(section, configurationSection);
				FileConfigurationSource.ProtectConfigurationSection(configurationSection, protectionProvider);
				return;
			}
			AppSettingsSection appSettingsSection = configurationSection as AppSettingsSection;
			if (appSettings.File != appSettingsSection.File)
			{
				appSettings.File = appSettingsSection.File;
			}
			List<string> list = new List<string>(appSettingsSection.Settings.AllKeys);
			List<string> list2 = new List<string>(appSettings.Settings.AllKeys);
			foreach (string text in list2)
			{
				if (!list.Contains(text))
				{
					appSettings.Settings.Remove(text);
				}
			}
			foreach (string text2 in list)
			{
				if (!list2.Contains(text2))
				{
					appSettings.Settings.Add(text2, appSettingsSection.Settings[text2].Value);
				}
				else if (appSettings.Settings[text2].Value != appSettingsSection.Settings[text2].Value)
				{
					appSettings.Settings[text2].Value = appSettingsSection.Settings[text2].Value;
				}
			}
			FileConfigurationSource.ProtectConfigurationSection(appSettings, protectionProvider);
		}

		// Token: 0x060000FC RID: 252 RVA: 0x00003F90 File Offset: 0x00002F90
		private void UpdateConnectionStrings(string section, ConfigurationSection configurationSection, Configuration config, string protectionProvider)
		{
			ConnectionStringsSection connectionStrings = config.ConnectionStrings;
			if (connectionStrings == null)
			{
				config.Sections.Add(section, configurationSection);
				FileConfigurationSource.ProtectConfigurationSection(configurationSection, protectionProvider);
				return;
			}
			ConnectionStringsSection connectionStringsSection = (ConnectionStringsSection)configurationSection;
			foreach (object obj in connectionStringsSection.ConnectionStrings)
			{
				ConnectionStringSettings connectionStringSettings = (ConnectionStringSettings)obj;
				if (connectionStrings.ConnectionStrings[connectionStringSettings.Name] == null)
				{
					connectionStrings.ConnectionStrings.Add(connectionStringSettings);
				}
			}
			FileConfigurationSource.ProtectConfigurationSection(connectionStrings, protectionProvider);
		}

		// Token: 0x060000FD RID: 253 RVA: 0x00004034 File Offset: 0x00003034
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
			if (configuration.Sections.Get(section) != null)
			{
				configuration.Sections.Remove(section);
				configuration.Save();
				FileConfigurationSource.UpdateImplementation(fileName);
			}
		}

		// Token: 0x060000FE RID: 254 RVA: 0x000040AC File Offset: 0x000030AC
		public void Add(IConfigurationParameter saveParameter, string sectionName, ConfigurationSection configurationSection)
		{
			FileConfigurationParameter fileConfigurationParameter = saveParameter as FileConfigurationParameter;
			if (fileConfigurationParameter == null)
			{
				throw new ArgumentException(string.Format(Resources.Culture, Resources.ExceptionUnexpectedType, new object[]
				{
					typeof(FileConfigurationParameter).Name
				}), "saveParameter");
			}
			this.Save(fileConfigurationParameter.FileName, sectionName, configurationSection);
		}

		// Token: 0x060000FF RID: 255 RVA: 0x00004108 File Offset: 0x00003108
		public void Add(IConfigurationParameter saveParameter, string sectionName, ConfigurationSection configurationSection, string protectionProviderName)
		{
			FileConfigurationParameter fileConfigurationParameter = saveParameter as FileConfigurationParameter;
			if (fileConfigurationParameter == null)
			{
				throw new ArgumentException(string.Format(Resources.Culture, Resources.ExceptionUnexpectedType, new object[]
				{
					typeof(FileConfigurationParameter).Name
				}), "saveParameter");
			}
			this.Save(fileConfigurationParameter.FileName, sectionName, configurationSection, protectionProviderName);
		}

		// Token: 0x06000100 RID: 256 RVA: 0x00004164 File Offset: 0x00003164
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

		// Token: 0x06000101 RID: 257 RVA: 0x000041BC File Offset: 0x000031BC
		public static void ResetImplementation(string configurationFilepath, bool refreshing)
		{
			string key = FileConfigurationSource.RootConfigurationFilePath(configurationFilepath);
			FileConfigurationSourceImplementation fileConfigurationSourceImplementation = null;
			FileConfigurationSource.implementationByFilepath.TryGetValue(key, out fileConfigurationSourceImplementation);
			FileConfigurationSource.implementationByFilepath[key] = new FileConfigurationSourceImplementation(key, refreshing);
			if (fileConfigurationSourceImplementation != null)
			{
				fileConfigurationSourceImplementation.Dispose();
			}
		}

		// Token: 0x1700005B RID: 91
		// (get) Token: 0x06000102 RID: 258 RVA: 0x000041FB File Offset: 0x000031FB
		public BaseFileConfigurationSourceImplementation Implementation
		{
			get
			{
				return FileConfigurationSource.implementationByFilepath[this.configurationFilepath];
			}
		}

		// Token: 0x06000103 RID: 259 RVA: 0x00004210 File Offset: 0x00003210
		public static BaseFileConfigurationSourceImplementation GetImplementation(string configurationFilepath)
		{
			string text = FileConfigurationSource.RootConfigurationFilePath(configurationFilepath);
			FileConfigurationSource.EnsureImplementation(text);
			return FileConfigurationSource.implementationByFilepath[text];
		}

		// Token: 0x06000104 RID: 260 RVA: 0x00004238 File Offset: 0x00003238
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
				throw new FileNotFoundException(string.Format(Resources.Culture, Resources.ExceptionConfigurationFileNotFound, new object[]
				{
					section
				}), fileName);
			}
		}

		// Token: 0x06000105 RID: 261 RVA: 0x000042B0 File Offset: 0x000032B0
		private static string RootConfigurationFilePath(string configurationFile)
		{
			string text = (string)configurationFile.Clone();
			if (!Path.IsPathRooted(text))
			{
				text = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, text);
			}
			return text;
		}

		// Token: 0x06000106 RID: 262 RVA: 0x000042E4 File Offset: 0x000032E4
		private static void EnsureImplementation(string rootedConfigurationFile)
		{
			if (!FileConfigurationSource.implementationByFilepath.ContainsKey(rootedConfigurationFile))
			{
				lock (FileConfigurationSource.lockObject)
				{
					if (!FileConfigurationSource.implementationByFilepath.ContainsKey(rootedConfigurationFile))
					{
						FileConfigurationSourceImplementation value = new FileConfigurationSourceImplementation(rootedConfigurationFile);
						FileConfigurationSource.implementationByFilepath.Add(rootedConfigurationFile, value);
					}
				}
			}
		}

		// Token: 0x06000107 RID: 263 RVA: 0x00004344 File Offset: 0x00003344
		private static void UpdateImplementation(string fileName)
		{
			FileConfigurationSourceImplementation fileConfigurationSourceImplementation;
			FileConfigurationSource.implementationByFilepath.TryGetValue(fileName, out fileConfigurationSourceImplementation);
			if (fileConfigurationSourceImplementation != null)
			{
				fileConfigurationSourceImplementation.UpdateCache();
			}
		}

		// Token: 0x04000035 RID: 53
		private static Dictionary<string, FileConfigurationSourceImplementation> implementationByFilepath = new Dictionary<string, FileConfigurationSourceImplementation>(StringComparer.OrdinalIgnoreCase);

		// Token: 0x04000036 RID: 54
		private string configurationFilepath;

		// Token: 0x04000037 RID: 55
		private static object lockObject = new object();
	}
}
