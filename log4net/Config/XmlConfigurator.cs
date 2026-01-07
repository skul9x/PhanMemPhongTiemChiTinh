using System;
using System.Configuration;
using System.IO;
using System.Net;
using System.Reflection;
using System.Threading;
using System.Xml;
using log4net.Repository;
using log4net.Util;

namespace log4net.Config
{
	// Token: 0x0200005E RID: 94
	public sealed class XmlConfigurator
	{
		// Token: 0x06000245 RID: 581 RVA: 0x00006970 File Offset: 0x00005970
		private XmlConfigurator()
		{
		}

		// Token: 0x06000246 RID: 582 RVA: 0x00006978 File Offset: 0x00005978
		public static void Configure()
		{
			XmlConfigurator.Configure(LogManager.GetRepository(Assembly.GetCallingAssembly()));
		}

		// Token: 0x06000247 RID: 583 RVA: 0x0000698C File Offset: 0x0000598C
		public static void Configure(ILoggerRepository repository)
		{
			LogLog.Debug("XmlConfigurator: configuring repository [" + repository.Name + "] using .config file section");
			try
			{
				LogLog.Debug("XmlConfigurator: Application config file is [" + SystemInfo.ConfigurationFileLocation + "]");
			}
			catch
			{
				LogLog.Debug("XmlConfigurator: Application config file location unknown");
			}
			try
			{
				XmlElement xmlElement = ConfigurationSettings.GetConfig("log4net") as XmlElement;
				if (xmlElement == null)
				{
					LogLog.Error("XmlConfigurator: Failed to find configuration section 'log4net' in the application's .config file. Check your .config file for the <log4net> and <configSections> elements. The configuration section should look like: <section name=\"log4net\" type=\"log4net.Config.Log4NetConfigurationSectionHandler,log4net\" />");
				}
				else
				{
					XmlConfigurator.ConfigureFromXml(repository, xmlElement);
				}
			}
			catch (ConfigurationException ex)
			{
				if (ex.BareMessage.IndexOf("Unrecognized element") >= 0)
				{
					LogLog.Error("XmlConfigurator: Failed to parse config file. Check your .config file is well formed XML.", ex);
				}
				else
				{
					string str = "<section name=\"log4net\" type=\"log4net.Config.Log4NetConfigurationSectionHandler," + Assembly.GetExecutingAssembly().FullName + "\" />";
					LogLog.Error("XmlConfigurator: Failed to parse config file. Is the <configSections> specified as: " + str, ex);
				}
			}
		}

		// Token: 0x06000248 RID: 584 RVA: 0x00006A70 File Offset: 0x00005A70
		public static void Configure(XmlElement element)
		{
			XmlConfigurator.ConfigureFromXml(LogManager.GetRepository(Assembly.GetCallingAssembly()), element);
		}

		// Token: 0x06000249 RID: 585 RVA: 0x00006A82 File Offset: 0x00005A82
		public static void Configure(ILoggerRepository repository, XmlElement element)
		{
			LogLog.Debug("XmlConfigurator: configuring repository [" + repository.Name + "] using XML element");
			XmlConfigurator.ConfigureFromXml(repository, element);
		}

		// Token: 0x0600024A RID: 586 RVA: 0x00006AA5 File Offset: 0x00005AA5
		public static void Configure(FileInfo configFile)
		{
			XmlConfigurator.Configure(LogManager.GetRepository(Assembly.GetCallingAssembly()), configFile);
		}

		// Token: 0x0600024B RID: 587 RVA: 0x00006AB7 File Offset: 0x00005AB7
		public static void Configure(Uri configUri)
		{
			XmlConfigurator.Configure(LogManager.GetRepository(Assembly.GetCallingAssembly()), configUri);
		}

		// Token: 0x0600024C RID: 588 RVA: 0x00006AC9 File Offset: 0x00005AC9
		public static void Configure(Stream configStream)
		{
			XmlConfigurator.Configure(LogManager.GetRepository(Assembly.GetCallingAssembly()), configStream);
		}

		// Token: 0x0600024D RID: 589 RVA: 0x00006ADC File Offset: 0x00005ADC
		public static void Configure(ILoggerRepository repository, FileInfo configFile)
		{
			LogLog.Debug(string.Concat(new object[]
			{
				"XmlConfigurator: configuring repository [",
				repository.Name,
				"] using file [",
				configFile,
				"]"
			}));
			if (configFile == null)
			{
				LogLog.Error("XmlConfigurator: Configure called with null 'configFile' parameter");
				return;
			}
			if (File.Exists(configFile.FullName))
			{
				FileStream fileStream = null;
				int num = 5;
				while (--num >= 0)
				{
					try
					{
						fileStream = configFile.Open(FileMode.Open, FileAccess.Read, FileShare.Read);
						break;
					}
					catch (IOException exception)
					{
						if (num == 0)
						{
							LogLog.Error("XmlConfigurator: Failed to open XML config file [" + configFile.Name + "]", exception);
							fileStream = null;
						}
						Thread.Sleep(250);
					}
				}
				if (fileStream == null)
				{
					return;
				}
				try
				{
					XmlConfigurator.Configure(repository, fileStream);
					return;
				}
				finally
				{
					fileStream.Close();
				}
			}
			LogLog.Debug("XmlConfigurator: config file [" + configFile.FullName + "] not found. Configuration unchanged.");
		}

		// Token: 0x0600024E RID: 590 RVA: 0x00006BCC File Offset: 0x00005BCC
		public static void Configure(ILoggerRepository repository, Uri configUri)
		{
			LogLog.Debug(string.Concat(new object[]
			{
				"XmlConfigurator: configuring repository [",
				repository.Name,
				"] using URI [",
				configUri,
				"]"
			}));
			if (configUri == null)
			{
				LogLog.Error("XmlConfigurator: Configure called with null 'configUri' parameter");
				return;
			}
			if (configUri.IsFile)
			{
				XmlConfigurator.Configure(repository, new FileInfo(configUri.LocalPath));
				return;
			}
			WebRequest webRequest = null;
			try
			{
				webRequest = WebRequest.Create(configUri);
			}
			catch (Exception exception)
			{
				LogLog.Error("XmlConfigurator: Failed to create WebRequest for URI [" + configUri + "]", exception);
			}
			if (webRequest != null)
			{
				try
				{
					webRequest.Credentials = CredentialCache.DefaultCredentials;
				}
				catch
				{
				}
				try
				{
					WebResponse response = webRequest.GetResponse();
					if (response != null)
					{
						try
						{
							using (Stream responseStream = response.GetResponseStream())
							{
								XmlConfigurator.Configure(repository, responseStream);
							}
						}
						finally
						{
							response.Close();
						}
					}
				}
				catch (Exception exception2)
				{
					LogLog.Error("XmlConfigurator: Failed to request config from URI [" + configUri + "]", exception2);
				}
			}
		}

		// Token: 0x0600024F RID: 591 RVA: 0x00006D08 File Offset: 0x00005D08
		public static void Configure(ILoggerRepository repository, Stream configStream)
		{
			LogLog.Debug("XmlConfigurator: configuring repository [" + repository.Name + "] using stream");
			if (configStream == null)
			{
				LogLog.Error("XmlConfigurator: Configure called with null 'configStream' parameter");
				return;
			}
			XmlDocument xmlDocument = new XmlDocument();
			try
			{
				xmlDocument.Load(new XmlValidatingReader(new XmlTextReader(configStream))
				{
					ValidationType = ValidationType.None,
					EntityHandling = EntityHandling.ExpandEntities
				});
			}
			catch (Exception exception)
			{
				LogLog.Error("XmlConfigurator: Error while loading XML configuration", exception);
				xmlDocument = null;
			}
			if (xmlDocument != null)
			{
				LogLog.Debug("XmlConfigurator: loading XML configuration");
				XmlNodeList elementsByTagName = xmlDocument.GetElementsByTagName("log4net");
				if (elementsByTagName.Count == 0)
				{
					LogLog.Debug("XmlConfigurator: XML configuration does not contain a <log4net> element. Configuration Aborted.");
					return;
				}
				if (elementsByTagName.Count > 1)
				{
					LogLog.Error("XmlConfigurator: XML configuration contains [" + elementsByTagName.Count + "] <log4net> elements. Only one is allowed. Configuration Aborted.");
					return;
				}
				XmlConfigurator.ConfigureFromXml(repository, elementsByTagName[0] as XmlElement);
			}
		}

		// Token: 0x06000250 RID: 592 RVA: 0x00006DF0 File Offset: 0x00005DF0
		public static void ConfigureAndWatch(FileInfo configFile)
		{
			XmlConfigurator.ConfigureAndWatch(LogManager.GetRepository(Assembly.GetCallingAssembly()), configFile);
		}

		// Token: 0x06000251 RID: 593 RVA: 0x00006E04 File Offset: 0x00005E04
		public static void ConfigureAndWatch(ILoggerRepository repository, FileInfo configFile)
		{
			LogLog.Debug(string.Concat(new object[]
			{
				"XmlConfigurator: configuring repository [",
				repository.Name,
				"] using file [",
				configFile,
				"] watching for file updates"
			}));
			if (configFile == null)
			{
				LogLog.Error("XmlConfigurator: ConfigureAndWatch called with null 'configFile' parameter");
				return;
			}
			XmlConfigurator.Configure(repository, configFile);
			try
			{
				XmlConfigurator.ConfigureAndWatchHandler.StartWatching(repository, configFile);
			}
			catch (Exception exception)
			{
				LogLog.Error("XmlConfigurator: Failed to initialize configuration file watcher for file [" + configFile.FullName + "]", exception);
			}
		}

		// Token: 0x06000252 RID: 594 RVA: 0x00006E94 File Offset: 0x00005E94
		private static void ConfigureFromXml(ILoggerRepository repository, XmlElement element)
		{
			if (element == null)
			{
				LogLog.Error("XmlConfigurator: ConfigureFromXml called with null 'element' parameter");
				return;
			}
			if (repository == null)
			{
				LogLog.Error("XmlConfigurator: ConfigureFromXml called with null 'repository' parameter");
				return;
			}
			LogLog.Debug("XmlConfigurator: Configuring Repository [" + repository.Name + "]");
			IXmlRepositoryConfigurator xmlRepositoryConfigurator = repository as IXmlRepositoryConfigurator;
			if (xmlRepositoryConfigurator == null)
			{
				LogLog.Warn("XmlConfigurator: Repository [" + repository + "] does not support the XmlConfigurator");
				return;
			}
			XmlDocument xmlDocument = new XmlDocument();
			XmlElement element2 = (XmlElement)xmlDocument.AppendChild(xmlDocument.ImportNode(element, true));
			xmlRepositoryConfigurator.Configure(element2);
		}

		// Token: 0x0200005F RID: 95
		private sealed class ConfigureAndWatchHandler
		{
			// Token: 0x06000253 RID: 595 RVA: 0x00006F18 File Offset: 0x00005F18
			internal static void StartWatching(ILoggerRepository repository, FileInfo configFile)
			{
				new XmlConfigurator.ConfigureAndWatchHandler(repository, configFile);
			}

			// Token: 0x06000254 RID: 596 RVA: 0x00006F24 File Offset: 0x00005F24
			private ConfigureAndWatchHandler(ILoggerRepository repository, FileInfo configFile)
			{
				this.m_repository = repository;
				this.m_configFile = configFile;
				FileSystemWatcher fileSystemWatcher = new FileSystemWatcher();
				fileSystemWatcher.Path = this.m_configFile.DirectoryName;
				fileSystemWatcher.Filter = this.m_configFile.Name;
				fileSystemWatcher.NotifyFilter = (NotifyFilters.FileName | NotifyFilters.LastWrite | NotifyFilters.CreationTime);
				fileSystemWatcher.Changed += this.ConfigureAndWatchHandler_OnChanged;
				fileSystemWatcher.Created += this.ConfigureAndWatchHandler_OnChanged;
				fileSystemWatcher.Deleted += this.ConfigureAndWatchHandler_OnChanged;
				fileSystemWatcher.Renamed += this.ConfigureAndWatchHandler_OnRenamed;
				fileSystemWatcher.EnableRaisingEvents = true;
				this.m_timer = new Timer(new TimerCallback(this.OnWatchedFileChange), null, -1, -1);
			}

			// Token: 0x06000255 RID: 597 RVA: 0x00006FE0 File Offset: 0x00005FE0
			private void ConfigureAndWatchHandler_OnChanged(object source, FileSystemEventArgs e)
			{
				LogLog.Debug(string.Concat(new object[]
				{
					"ConfigureAndWatchHandler: ",
					e.ChangeType,
					" [",
					this.m_configFile.FullName,
					"]"
				}));
				this.m_timer.Change(500, -1);
			}

			// Token: 0x06000256 RID: 598 RVA: 0x00007048 File Offset: 0x00006048
			private void ConfigureAndWatchHandler_OnRenamed(object source, RenamedEventArgs e)
			{
				LogLog.Debug(string.Concat(new object[]
				{
					"ConfigureAndWatchHandler: ",
					e.ChangeType,
					" [",
					this.m_configFile.FullName,
					"]"
				}));
				this.m_timer.Change(500, -1);
			}

			// Token: 0x06000257 RID: 599 RVA: 0x000070AD File Offset: 0x000060AD
			private void OnWatchedFileChange(object state)
			{
				XmlConfigurator.Configure(this.m_repository, this.m_configFile);
			}

			// Token: 0x0400009D RID: 157
			private const int TimeoutMillis = 500;

			// Token: 0x0400009E RID: 158
			private FileInfo m_configFile;

			// Token: 0x0400009F RID: 159
			private ILoggerRepository m_repository;

			// Token: 0x040000A0 RID: 160
			private Timer m_timer;
		}
	}
}
