using System;
using System.IO;
using System.Reflection;
using log4net.Repository;
using log4net.Util;

namespace log4net.Config
{
	// Token: 0x02000048 RID: 72
	[AttributeUsage(AttributeTargets.Assembly)]
	[Serializable]
	public class XmlConfiguratorAttribute : ConfiguratorAttribute
	{
		// Token: 0x060001C3 RID: 451 RVA: 0x0000529B File Offset: 0x0000429B
		public XmlConfiguratorAttribute() : base(0)
		{
		}

		// Token: 0x17000060 RID: 96
		// (get) Token: 0x060001C4 RID: 452 RVA: 0x000052A4 File Offset: 0x000042A4
		// (set) Token: 0x060001C5 RID: 453 RVA: 0x000052AC File Offset: 0x000042AC
		public string ConfigFile
		{
			get
			{
				return this.m_configFile;
			}
			set
			{
				this.m_configFile = value;
			}
		}

		// Token: 0x17000061 RID: 97
		// (get) Token: 0x060001C6 RID: 454 RVA: 0x000052B5 File Offset: 0x000042B5
		// (set) Token: 0x060001C7 RID: 455 RVA: 0x000052BD File Offset: 0x000042BD
		public string ConfigFileExtension
		{
			get
			{
				return this.m_configFileExtension;
			}
			set
			{
				this.m_configFileExtension = value;
			}
		}

		// Token: 0x17000062 RID: 98
		// (get) Token: 0x060001C8 RID: 456 RVA: 0x000052C6 File Offset: 0x000042C6
		// (set) Token: 0x060001C9 RID: 457 RVA: 0x000052CE File Offset: 0x000042CE
		public bool Watch
		{
			get
			{
				return this.m_configureAndWatch;
			}
			set
			{
				this.m_configureAndWatch = value;
			}
		}

		// Token: 0x060001CA RID: 458 RVA: 0x000052D8 File Offset: 0x000042D8
		public override void Configure(Assembly sourceAssembly, ILoggerRepository targetRepository)
		{
			string text = null;
			try
			{
				text = SystemInfo.ApplicationBaseDirectory;
			}
			catch
			{
			}
			if (text == null || new Uri(text).IsFile)
			{
				this.ConfigureFromFile(sourceAssembly, targetRepository);
				return;
			}
			this.ConfigureFromUri(sourceAssembly, targetRepository);
		}

		// Token: 0x060001CB RID: 459 RVA: 0x00005324 File Offset: 0x00004324
		private void ConfigureFromFile(Assembly sourceAssembly, ILoggerRepository targetRepository)
		{
			string text = null;
			if (this.m_configFile == null || this.m_configFile.Length == 0)
			{
				if (this.m_configFileExtension != null)
				{
					if (this.m_configFileExtension.Length != 0)
					{
						goto IL_4B;
					}
				}
				try
				{
					text = SystemInfo.ConfigurationFileLocation;
					goto IL_ED;
				}
				catch (Exception exception)
				{
					LogLog.Error("XmlConfiguratorAttribute: Exception getting ConfigurationFileLocation. Must be able to resolve ConfigurationFileLocation when ConfigFile and ConfigFileExtension properties are not set.", exception);
					goto IL_ED;
				}
				IL_4B:
				if (this.m_configFileExtension[0] != '.')
				{
					this.m_configFileExtension = "." + this.m_configFileExtension;
				}
				string text2 = null;
				try
				{
					text2 = SystemInfo.ApplicationBaseDirectory;
				}
				catch (Exception exception2)
				{
					LogLog.Error("XmlConfiguratorAttribute: Exception getting ApplicationBaseDirectory. Must be able to resolve ApplicationBaseDirectory and AssemblyFileName when ConfigFileExtension property is set.", exception2);
				}
				if (text2 != null)
				{
					text = Path.Combine(text2, SystemInfo.AssemblyFileName(sourceAssembly) + this.m_configFileExtension);
				}
			}
			else
			{
				string text3 = null;
				try
				{
					text3 = SystemInfo.ApplicationBaseDirectory;
				}
				catch (Exception exception3)
				{
					LogLog.Warn("XmlConfiguratorAttribute: Exception getting ApplicationBaseDirectory. ConfigFile property path [" + this.m_configFile + "] will be treated as an absolute path.", exception3);
				}
				if (text3 != null)
				{
					text = Path.Combine(text3, this.m_configFile);
				}
				else
				{
					text = this.m_configFile;
				}
			}
			IL_ED:
			if (text != null)
			{
				this.ConfigureFromFile(targetRepository, new FileInfo(text));
			}
		}

		// Token: 0x060001CC RID: 460 RVA: 0x00005458 File Offset: 0x00004458
		private void ConfigureFromFile(ILoggerRepository targetRepository, FileInfo configFile)
		{
			if (this.m_configureAndWatch)
			{
				XmlConfigurator.ConfigureAndWatch(targetRepository, configFile);
				return;
			}
			XmlConfigurator.Configure(targetRepository, configFile);
		}

		// Token: 0x060001CD RID: 461 RVA: 0x00005474 File Offset: 0x00004474
		private void ConfigureFromUri(Assembly sourceAssembly, ILoggerRepository targetRepository)
		{
			Uri uri = null;
			if (this.m_configFile == null || this.m_configFile.Length == 0)
			{
				if (this.m_configFileExtension == null || this.m_configFileExtension.Length == 0)
				{
					string text = null;
					try
					{
						text = SystemInfo.ConfigurationFileLocation;
					}
					catch (Exception exception)
					{
						LogLog.Error("XmlConfiguratorAttribute: Exception getting ConfigurationFileLocation. Must be able to resolve ConfigurationFileLocation when ConfigFile and ConfigFileExtension properties are not set.", exception);
					}
					if (text != null)
					{
						Uri uri2 = new Uri(text);
						uri = uri2;
					}
				}
				else
				{
					if (this.m_configFileExtension[0] != '.')
					{
						this.m_configFileExtension = "." + this.m_configFileExtension;
					}
					string text2 = null;
					try
					{
						text2 = SystemInfo.ConfigurationFileLocation;
					}
					catch (Exception exception2)
					{
						LogLog.Error("XmlConfiguratorAttribute: Exception getting ConfigurationFileLocation. Must be able to resolve ConfigurationFileLocation when the ConfigFile property are not set.", exception2);
					}
					if (text2 != null)
					{
						UriBuilder uriBuilder = new UriBuilder(new Uri(text2));
						string text3 = uriBuilder.Path;
						int num = text3.LastIndexOf(".");
						if (num >= 0)
						{
							text3 = text3.Substring(0, num);
						}
						text3 += this.m_configFileExtension;
						uriBuilder.Path = text3;
						uri = uriBuilder.Uri;
					}
				}
			}
			else
			{
				string text4 = null;
				try
				{
					text4 = SystemInfo.ApplicationBaseDirectory;
				}
				catch (Exception exception3)
				{
					LogLog.Warn("XmlConfiguratorAttribute: Exception getting ApplicationBaseDirectory. ConfigFile property path [" + this.m_configFile + "] will be treated as an absolute URI.", exception3);
				}
				if (text4 != null)
				{
					uri = new Uri(new Uri(text4), this.m_configFile);
				}
				else
				{
					uri = new Uri(this.m_configFile);
				}
			}
			if (uri != null)
			{
				if (uri.IsFile)
				{
					this.ConfigureFromFile(targetRepository, new FileInfo(uri.LocalPath));
					return;
				}
				if (this.m_configureAndWatch)
				{
					LogLog.Warn("XmlConfiguratorAttribute: Unable to watch config file loaded from a URI");
				}
				XmlConfigurator.Configure(targetRepository, uri);
			}
		}

		// Token: 0x0400007F RID: 127
		private string m_configFile;

		// Token: 0x04000080 RID: 128
		private string m_configFileExtension;

		// Token: 0x04000081 RID: 129
		private bool m_configureAndWatch;
	}
}
