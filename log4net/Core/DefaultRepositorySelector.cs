using System;
using System.Collections;
using System.Reflection;
using log4net.Config;
using log4net.Plugin;
using log4net.Repository;
using log4net.Util;

namespace log4net.Core
{
	// Token: 0x020000E3 RID: 227
	public class DefaultRepositorySelector : IRepositorySelector
	{
		// Token: 0x1400000F RID: 15
		// (add) Token: 0x0600067E RID: 1662 RVA: 0x00013819 File Offset: 0x00012819
		// (remove) Token: 0x0600067F RID: 1663 RVA: 0x00013832 File Offset: 0x00012832
		public event LoggerRepositoryCreationEventHandler LoggerRepositoryCreatedEvent
		{
			add
			{
				this.m_loggerRepositoryCreatedEvent = (LoggerRepositoryCreationEventHandler)Delegate.Combine(this.m_loggerRepositoryCreatedEvent, value);
			}
			remove
			{
				this.m_loggerRepositoryCreatedEvent = (LoggerRepositoryCreationEventHandler)Delegate.Remove(this.m_loggerRepositoryCreatedEvent, value);
			}
		}

		// Token: 0x06000680 RID: 1664 RVA: 0x0001384C File Offset: 0x0001284C
		public DefaultRepositorySelector(Type defaultRepositoryType)
		{
			if (defaultRepositoryType == null)
			{
				throw new ArgumentNullException("defaultRepositoryType");
			}
			if (!typeof(ILoggerRepository).IsAssignableFrom(defaultRepositoryType))
			{
				throw SystemInfo.CreateArgumentOutOfRangeException("defaultRepositoryType", defaultRepositoryType, "Parameter: defaultRepositoryType, Value: [" + defaultRepositoryType + "] out of range. Argument must implement the ILoggerRepository interface");
			}
			this.m_defaultRepositoryType = defaultRepositoryType;
			LogLog.Debug("DefaultRepositorySelector: defaultRepositoryType [" + this.m_defaultRepositoryType + "]");
		}

		// Token: 0x06000681 RID: 1665 RVA: 0x000138DD File Offset: 0x000128DD
		public ILoggerRepository GetRepository(Assembly repositoryAssembly)
		{
			if (repositoryAssembly == null)
			{
				throw new ArgumentNullException("repositoryAssembly");
			}
			return this.CreateRepository(repositoryAssembly, this.m_defaultRepositoryType);
		}

		// Token: 0x06000682 RID: 1666 RVA: 0x000138FC File Offset: 0x000128FC
		public ILoggerRepository GetRepository(string repositoryName)
		{
			if (repositoryName == null)
			{
				throw new ArgumentNullException("repositoryName");
			}
			ILoggerRepository result;
			lock (this)
			{
				ILoggerRepository loggerRepository = this.m_name2repositoryMap[repositoryName] as ILoggerRepository;
				if (loggerRepository == null)
				{
					throw new LogException("Repository [" + repositoryName + "] is NOT defined.");
				}
				result = loggerRepository;
			}
			return result;
		}

		// Token: 0x06000683 RID: 1667 RVA: 0x00013968 File Offset: 0x00012968
		public ILoggerRepository CreateRepository(Assembly repositoryAssembly, Type repositoryType)
		{
			return this.CreateRepository(repositoryAssembly, repositoryType, "log4net-default-repository", true);
		}

		// Token: 0x06000684 RID: 1668 RVA: 0x00013978 File Offset: 0x00012978
		public ILoggerRepository CreateRepository(Assembly repositoryAssembly, Type repositoryType, string repositoryName, bool readAssemblyAttributes)
		{
			if (repositoryAssembly == null)
			{
				throw new ArgumentNullException("repositoryAssembly");
			}
			if (repositoryType == null)
			{
				repositoryType = this.m_defaultRepositoryType;
			}
			ILoggerRepository result;
			lock (this)
			{
				ILoggerRepository loggerRepository = this.m_assembly2repositoryMap[repositoryAssembly] as ILoggerRepository;
				if (loggerRepository == null)
				{
					LogLog.Debug("DefaultRepositorySelector: Creating repository for assembly [" + repositoryAssembly + "]");
					string text = repositoryName;
					Type type = repositoryType;
					if (readAssemblyAttributes)
					{
						this.GetInfoForAssembly(repositoryAssembly, ref text, ref type);
					}
					LogLog.Debug(string.Concat(new object[]
					{
						"DefaultRepositorySelector: Assembly [",
						repositoryAssembly,
						"] using repository [",
						text,
						"] and repository type [",
						type,
						"]"
					}));
					loggerRepository = (this.m_name2repositoryMap[text] as ILoggerRepository);
					if (loggerRepository == null)
					{
						loggerRepository = this.CreateRepository(text, type);
						if (!readAssemblyAttributes)
						{
							goto IL_170;
						}
						try
						{
							this.LoadAliases(repositoryAssembly, loggerRepository);
							this.LoadPlugins(repositoryAssembly, loggerRepository);
							this.ConfigureRepository(repositoryAssembly, loggerRepository);
							goto IL_170;
						}
						catch (Exception exception)
						{
							LogLog.Error("DefaultRepositorySelector: Failed to configure repository [" + text + "] from assembly attributes.", exception);
							goto IL_170;
						}
					}
					LogLog.Debug(string.Concat(new string[]
					{
						"DefaultRepositorySelector: repository [",
						text,
						"] already exists, using repository type [",
						loggerRepository.GetType().FullName,
						"]"
					}));
					if (readAssemblyAttributes)
					{
						try
						{
							this.LoadPlugins(repositoryAssembly, loggerRepository);
						}
						catch (Exception exception2)
						{
							LogLog.Error("DefaultRepositorySelector: Failed to configure repository [" + text + "] from assembly attributes.", exception2);
						}
					}
					IL_170:
					this.m_assembly2repositoryMap[repositoryAssembly] = loggerRepository;
				}
				result = loggerRepository;
			}
			return result;
		}

		// Token: 0x06000685 RID: 1669 RVA: 0x00013B60 File Offset: 0x00012B60
		public ILoggerRepository CreateRepository(string repositoryName, Type repositoryType)
		{
			if (repositoryName == null)
			{
				throw new ArgumentNullException("repositoryName");
			}
			if (repositoryType == null)
			{
				repositoryType = this.m_defaultRepositoryType;
			}
			ILoggerRepository result;
			lock (this)
			{
				ILoggerRepository loggerRepository = this.m_name2repositoryMap[repositoryName] as ILoggerRepository;
				if (loggerRepository != null)
				{
					throw new LogException("Repository [" + repositoryName + "] is already defined. Repositories cannot be redefined.");
				}
				ILoggerRepository loggerRepository2 = this.m_alias2repositoryMap[repositoryName] as ILoggerRepository;
				if (loggerRepository2 != null)
				{
					if (loggerRepository2.GetType() == repositoryType)
					{
						LogLog.Debug(string.Concat(new string[]
						{
							"DefaultRepositorySelector: Aliasing repository [",
							repositoryName,
							"] to existing repository [",
							loggerRepository2.Name,
							"]"
						}));
						loggerRepository = loggerRepository2;
						this.m_name2repositoryMap[repositoryName] = loggerRepository;
					}
					else
					{
						LogLog.Error(string.Concat(new string[]
						{
							"DefaultRepositorySelector: Failed to alias repository [",
							repositoryName,
							"] to existing repository [",
							loggerRepository2.Name,
							"]. Requested repository type [",
							repositoryType.FullName,
							"] is not compatible with existing type [",
							loggerRepository2.GetType().FullName,
							"]"
						}));
					}
				}
				if (loggerRepository == null)
				{
					LogLog.Debug(string.Concat(new object[]
					{
						"DefaultRepositorySelector: Creating repository [",
						repositoryName,
						"] using type [",
						repositoryType,
						"]"
					}));
					loggerRepository = (ILoggerRepository)Activator.CreateInstance(repositoryType);
					loggerRepository.Name = repositoryName;
					this.m_name2repositoryMap[repositoryName] = loggerRepository;
					this.OnLoggerRepositoryCreatedEvent(loggerRepository);
				}
				result = loggerRepository;
			}
			return result;
		}

		// Token: 0x06000686 RID: 1670 RVA: 0x00013D20 File Offset: 0x00012D20
		public bool ExistsRepository(string repositoryName)
		{
			bool result;
			lock (this)
			{
				result = this.m_name2repositoryMap.ContainsKey(repositoryName);
			}
			return result;
		}

		// Token: 0x06000687 RID: 1671 RVA: 0x00013D5C File Offset: 0x00012D5C
		public ILoggerRepository[] GetAllRepositories()
		{
			ILoggerRepository[] result;
			lock (this)
			{
				ICollection values = this.m_name2repositoryMap.Values;
				ILoggerRepository[] array = new ILoggerRepository[values.Count];
				values.CopyTo(array, 0);
				result = array;
			}
			return result;
		}

		// Token: 0x06000688 RID: 1672 RVA: 0x00013DB0 File Offset: 0x00012DB0
		public void AliasRepository(string repositoryAlias, ILoggerRepository repositoryTarget)
		{
			if (repositoryAlias == null)
			{
				throw new ArgumentNullException("repositoryAlias");
			}
			if (repositoryTarget == null)
			{
				throw new ArgumentNullException("repositoryTarget");
			}
			lock (this)
			{
				if (this.m_alias2repositoryMap.Contains(repositoryAlias))
				{
					if (repositoryTarget != (ILoggerRepository)this.m_alias2repositoryMap[repositoryAlias])
					{
						throw new InvalidOperationException(string.Concat(new string[]
						{
							"Repository [",
							repositoryAlias,
							"] is already aliased to repository [",
							((ILoggerRepository)this.m_alias2repositoryMap[repositoryAlias]).Name,
							"]. Aliases cannot be redefined."
						}));
					}
				}
				else if (this.m_name2repositoryMap.Contains(repositoryAlias))
				{
					if (repositoryTarget != (ILoggerRepository)this.m_name2repositoryMap[repositoryAlias])
					{
						throw new InvalidOperationException(string.Concat(new string[]
						{
							"Repository [",
							repositoryAlias,
							"] already exists and cannot be aliased to repository [",
							repositoryTarget.Name,
							"]."
						}));
					}
				}
				else
				{
					this.m_alias2repositoryMap[repositoryAlias] = repositoryTarget;
				}
			}
		}

		// Token: 0x06000689 RID: 1673 RVA: 0x00013ED0 File Offset: 0x00012ED0
		protected virtual void OnLoggerRepositoryCreatedEvent(ILoggerRepository repository)
		{
			LoggerRepositoryCreationEventHandler loggerRepositoryCreatedEvent = this.m_loggerRepositoryCreatedEvent;
			if (loggerRepositoryCreatedEvent != null)
			{
				loggerRepositoryCreatedEvent(this, new LoggerRepositoryCreationEventArgs(repository));
			}
		}

		// Token: 0x0600068A RID: 1674 RVA: 0x00013EF4 File Offset: 0x00012EF4
		private void GetInfoForAssembly(Assembly assembly, ref string repositoryName, ref Type repositoryType)
		{
			if (assembly == null)
			{
				throw new ArgumentNullException("assembly");
			}
			try
			{
				LogLog.Debug(string.Concat(new string[]
				{
					"DefaultRepositorySelector: Assembly [",
					assembly.FullName,
					"] Loaded From [",
					SystemInfo.AssemblyLocationInfo(assembly),
					"]"
				}));
			}
			catch
			{
			}
			try
			{
				object[] customAttributes = Attribute.GetCustomAttributes(assembly, typeof(RepositoryAttribute), false);
				if (customAttributes == null || customAttributes.Length == 0)
				{
					LogLog.Debug("DefaultRepositorySelector: Assembly [" + assembly + "] does not have a RepositoryAttribute specified.");
				}
				else
				{
					if (customAttributes.Length > 1)
					{
						LogLog.Error("DefaultRepositorySelector: Assembly [" + assembly + "] has multiple log4net.Config.RepositoryAttribute assembly attributes. Only using first occurrence.");
					}
					RepositoryAttribute repositoryAttribute = customAttributes[0] as RepositoryAttribute;
					if (repositoryAttribute == null)
					{
						LogLog.Error("DefaultRepositorySelector: Assembly [" + assembly + "] has a RepositoryAttribute but it does not!.");
					}
					else
					{
						if (repositoryAttribute.Name != null)
						{
							repositoryName = repositoryAttribute.Name;
						}
						if (repositoryAttribute.RepositoryType != null)
						{
							if (typeof(ILoggerRepository).IsAssignableFrom(repositoryAttribute.RepositoryType))
							{
								repositoryType = repositoryAttribute.RepositoryType;
							}
							else
							{
								LogLog.Error("DefaultRepositorySelector: Repository Type [" + repositoryAttribute.RepositoryType + "] must implement the ILoggerRepository interface.");
							}
						}
					}
				}
			}
			catch (Exception exception)
			{
				LogLog.Error("DefaultRepositorySelector: Unhandled exception in GetInfoForAssembly", exception);
			}
		}

		// Token: 0x0600068B RID: 1675 RVA: 0x00014044 File Offset: 0x00013044
		private void ConfigureRepository(Assembly assembly, ILoggerRepository repository)
		{
			if (assembly == null)
			{
				throw new ArgumentNullException("assembly");
			}
			if (repository == null)
			{
				throw new ArgumentNullException("repository");
			}
			object[] customAttributes = Attribute.GetCustomAttributes(assembly, typeof(ConfiguratorAttribute), false);
			if (customAttributes != null && customAttributes.Length > 0)
			{
				Array.Sort<object>(customAttributes);
				foreach (ConfiguratorAttribute configuratorAttribute in customAttributes)
				{
					if (configuratorAttribute != null)
					{
						try
						{
							configuratorAttribute.Configure(assembly, repository);
						}
						catch (Exception exception)
						{
							LogLog.Error("DefaultRepositorySelector: Exception calling [" + configuratorAttribute.GetType().FullName + "] .Configure method.", exception);
						}
					}
				}
			}
			if (repository.Name == "log4net-default-repository")
			{
				string appSetting = SystemInfo.GetAppSetting("log4net.Config");
				if (appSetting != null && appSetting.Length > 0)
				{
					string text = null;
					try
					{
						text = SystemInfo.ApplicationBaseDirectory;
					}
					catch (Exception exception2)
					{
						LogLog.Warn("DefaultRepositorySelector: Exception getting ApplicationBaseDirectory. appSettings log4net.Config path [" + appSetting + "] will be treated as an absolute URI", exception2);
					}
					Uri uri = null;
					try
					{
						if (text != null)
						{
							uri = new Uri(new Uri(text), appSetting);
						}
						else
						{
							uri = new Uri(appSetting);
						}
					}
					catch (Exception exception3)
					{
						LogLog.Error("DefaultRepositorySelector: Exception while parsing log4net.Config file path [" + appSetting + "]", exception3);
					}
					if (uri != null)
					{
						LogLog.Debug("DefaultRepositorySelector: Loading configuration for default repository from AppSettings specified Config URI [" + uri.ToString() + "]");
						try
						{
							XmlConfigurator.Configure(repository, uri);
						}
						catch (Exception exception4)
						{
							LogLog.Error("DefaultRepositorySelector: Exception calling XmlConfigurator.Configure method with ConfigUri [" + uri + "]", exception4);
						}
					}
				}
			}
		}

		// Token: 0x0600068C RID: 1676 RVA: 0x000141F4 File Offset: 0x000131F4
		private void LoadPlugins(Assembly assembly, ILoggerRepository repository)
		{
			if (assembly == null)
			{
				throw new ArgumentNullException("assembly");
			}
			if (repository == null)
			{
				throw new ArgumentNullException("repository");
			}
			object[] customAttributes = Attribute.GetCustomAttributes(assembly, typeof(PluginAttribute), false);
			if (customAttributes != null && customAttributes.Length > 0)
			{
				foreach (IPluginFactory pluginFactory in customAttributes)
				{
					try
					{
						repository.PluginMap.Add(pluginFactory.CreatePlugin());
					}
					catch (Exception exception)
					{
						LogLog.Error("DefaultRepositorySelector: Failed to create plugin. Attribute [" + pluginFactory.ToString() + "]", exception);
					}
				}
			}
		}

		// Token: 0x0600068D RID: 1677 RVA: 0x00014298 File Offset: 0x00013298
		private void LoadAliases(Assembly assembly, ILoggerRepository repository)
		{
			if (assembly == null)
			{
				throw new ArgumentNullException("assembly");
			}
			if (repository == null)
			{
				throw new ArgumentNullException("repository");
			}
			object[] customAttributes = Attribute.GetCustomAttributes(assembly, typeof(AliasRepositoryAttribute), false);
			if (customAttributes != null && customAttributes.Length > 0)
			{
				foreach (AliasRepositoryAttribute aliasRepositoryAttribute in customAttributes)
				{
					try
					{
						this.AliasRepository(aliasRepositoryAttribute.Name, repository);
					}
					catch (Exception exception)
					{
						LogLog.Error("DefaultRepositorySelector: Failed to alias repository [" + aliasRepositoryAttribute.Name + "]", exception);
					}
				}
			}
		}

		// Token: 0x14000010 RID: 16
		// (add) Token: 0x0600068E RID: 1678 RVA: 0x00014338 File Offset: 0x00013338
		// (remove) Token: 0x0600068F RID: 1679 RVA: 0x00014351 File Offset: 0x00013351
		private event LoggerRepositoryCreationEventHandler m_loggerRepositoryCreatedEvent;

		// Token: 0x04000261 RID: 609
		private const string DefaultRepositoryName = "log4net-default-repository";

		// Token: 0x04000262 RID: 610
		private readonly Hashtable m_name2repositoryMap = new Hashtable();

		// Token: 0x04000263 RID: 611
		private readonly Hashtable m_assembly2repositoryMap = new Hashtable();

		// Token: 0x04000264 RID: 612
		private readonly Hashtable m_alias2repositoryMap = new Hashtable();

		// Token: 0x04000265 RID: 613
		private readonly Type m_defaultRepositoryType;
	}
}
