using System;
using System.Collections;
using System.Collections.Generic;
using System.Configuration;
using System.Globalization;
using System.IO;
using System.Reflection;
using System.Xml;
using NLog.Common;
using NLog.Filters;
using NLog.Internal;
using NLog.Layouts;
using NLog.Targets;
using NLog.Targets.Wrappers;

namespace NLog.Config
{
	/// <summary>
	/// A class for configuring NLog through an XML configuration file 
	/// (App.config style or App.nlog style).
	/// </summary>
	// Token: 0x0200003C RID: 60
	public class XmlLoggingConfiguration : LoggingConfiguration
	{
		/// <summary>
		/// Initializes a new instance of the <see cref="T:NLog.Config.XmlLoggingConfiguration" /> class.
		/// </summary>
		/// <param name="fileName">Configuration file to be read.</param>
		// Token: 0x0600018F RID: 399 RVA: 0x00006064 File Offset: 0x00004264
		public XmlLoggingConfiguration(string fileName)
		{
			using (XmlReader xmlReader = XmlReader.Create(fileName))
			{
				this.Initialize(xmlReader, fileName, false);
			}
		}

		/// <summary>
		/// Initializes a new instance of the <see cref="T:NLog.Config.XmlLoggingConfiguration" /> class.
		/// </summary>
		/// <param name="fileName">Configuration file to be read.</param>
		/// <param name="ignoreErrors">Ignore any errors during configuration.</param>
		// Token: 0x06000190 RID: 400 RVA: 0x000060D0 File Offset: 0x000042D0
		public XmlLoggingConfiguration(string fileName, bool ignoreErrors)
		{
			using (XmlReader xmlReader = XmlReader.Create(fileName))
			{
				this.Initialize(xmlReader, fileName, ignoreErrors);
			}
		}

		/// <summary>
		/// Initializes a new instance of the <see cref="T:NLog.Config.XmlLoggingConfiguration" /> class.
		/// </summary>
		/// <param name="reader"><see cref="T:System.Xml.XmlReader" /> containing the configuration section.</param>
		/// <param name="fileName">Name of the file that contains the element (to be used as a base for including other files).</param>
		// Token: 0x06000191 RID: 401 RVA: 0x0000613C File Offset: 0x0000433C
		public XmlLoggingConfiguration(XmlReader reader, string fileName)
		{
			this.Initialize(reader, fileName, false);
		}

		/// <summary>
		/// Initializes a new instance of the <see cref="T:NLog.Config.XmlLoggingConfiguration" /> class.
		/// </summary>
		/// <param name="reader"><see cref="T:System.Xml.XmlReader" /> containing the configuration section.</param>
		/// <param name="fileName">Name of the file that contains the element (to be used as a base for including other files).</param>
		/// <param name="ignoreErrors">Ignore any errors during configuration.</param>
		// Token: 0x06000192 RID: 402 RVA: 0x00006178 File Offset: 0x00004378
		public XmlLoggingConfiguration(XmlReader reader, string fileName, bool ignoreErrors)
		{
			this.Initialize(reader, fileName, ignoreErrors);
		}

		/// <summary>
		/// Initializes a new instance of the <see cref="T:NLog.Config.XmlLoggingConfiguration" /> class.
		/// </summary>
		/// <param name="element">The XML element.</param>
		/// <param name="fileName">Name of the XML file.</param>
		// Token: 0x06000193 RID: 403 RVA: 0x000061B4 File Offset: 0x000043B4
		internal XmlLoggingConfiguration(XmlElement element, string fileName)
		{
			using (StringReader stringReader = new StringReader(element.OuterXml))
			{
				XmlReader reader = XmlReader.Create(stringReader);
				this.Initialize(reader, fileName, false);
			}
		}

		/// <summary>
		/// Initializes a new instance of the <see cref="T:NLog.Config.XmlLoggingConfiguration" /> class.
		/// </summary>
		/// <param name="element">The XML element.</param>
		/// <param name="fileName">Name of the XML file.</param>
		/// <param name="ignoreErrors">If set to <c>true</c> errors will be ignored during file processing.</param>
		// Token: 0x06000194 RID: 404 RVA: 0x0000622C File Offset: 0x0000442C
		internal XmlLoggingConfiguration(XmlElement element, string fileName, bool ignoreErrors)
		{
			using (StringReader stringReader = new StringReader(element.OuterXml))
			{
				XmlReader reader = XmlReader.Create(stringReader);
				this.Initialize(reader, fileName, ignoreErrors);
			}
		}

		/// <summary>
		/// Gets the default <see cref="T:NLog.Config.LoggingConfiguration" /> object by parsing 
		/// the application configuration file (<c>app.exe.config</c>).
		/// </summary>
		// Token: 0x17000056 RID: 86
		// (get) Token: 0x06000195 RID: 405 RVA: 0x000062A4 File Offset: 0x000044A4
		public static LoggingConfiguration AppConfig
		{
			get
			{
				object section = ConfigurationManager.GetSection("nlog");
				return section as LoggingConfiguration;
			}
		}

		/// <summary>
		/// Gets or sets a value indicating whether the configuration files
		/// should be watched for changes and reloaded automatically when changed.
		/// </summary>
		// Token: 0x17000057 RID: 87
		// (get) Token: 0x06000196 RID: 406 RVA: 0x000062C2 File Offset: 0x000044C2
		// (set) Token: 0x06000197 RID: 407 RVA: 0x000062CA File Offset: 0x000044CA
		public bool AutoReload { get; set; }

		/// <summary>
		/// Gets the collection of file names which should be watched for changes by NLog.
		/// This is the list of configuration files processed.
		/// If the <c>autoReload</c> attribute is not set it returns empty collection.
		/// </summary>
		// Token: 0x17000058 RID: 88
		// (get) Token: 0x06000198 RID: 408 RVA: 0x000062D3 File Offset: 0x000044D3
		public override IEnumerable<string> FileNamesToWatch
		{
			get
			{
				if (this.AutoReload)
				{
					return this.visitedFile.Keys;
				}
				return new string[0];
			}
		}

		/// <summary>
		/// Re-reads the original configuration file and returns the new <see cref="T:NLog.Config.LoggingConfiguration" /> object.
		/// </summary>
		/// <returns>The new <see cref="T:NLog.Config.XmlLoggingConfiguration" /> object.</returns>
		// Token: 0x06000199 RID: 409 RVA: 0x000062EF File Offset: 0x000044EF
		public override LoggingConfiguration Reload()
		{
			return new XmlLoggingConfiguration(this.originalFileName);
		}

		// Token: 0x0600019A RID: 410 RVA: 0x000062FC File Offset: 0x000044FC
		private static bool IsTargetElement(string name)
		{
			return name.Equals("target", StringComparison.OrdinalIgnoreCase) || name.Equals("wrapper", StringComparison.OrdinalIgnoreCase) || name.Equals("wrapper-target", StringComparison.OrdinalIgnoreCase) || name.Equals("compound-target", StringComparison.OrdinalIgnoreCase);
		}

		// Token: 0x0600019B RID: 411 RVA: 0x00006336 File Offset: 0x00004536
		private static bool IsTargetRefElement(string name)
		{
			return name.Equals("target-ref", StringComparison.OrdinalIgnoreCase) || name.Equals("wrapper-target-ref", StringComparison.OrdinalIgnoreCase) || name.Equals("compound-target-ref", StringComparison.OrdinalIgnoreCase);
		}

		// Token: 0x0600019C RID: 412 RVA: 0x00006362 File Offset: 0x00004562
		private static string CleanWhitespace(string s)
		{
			s = s.Replace(" ", string.Empty);
			return s;
		}

		// Token: 0x0600019D RID: 413 RVA: 0x00006378 File Offset: 0x00004578
		private static Target WrapWithAsyncTargetWrapper(Target target)
		{
			AsyncTargetWrapper asyncTargetWrapper = new AsyncTargetWrapper();
			asyncTargetWrapper.WrappedTarget = target;
			asyncTargetWrapper.Name = target.Name;
			target.Name += "_wrapped";
			InternalLogger.Debug("Wrapping target '{0}' with AsyncTargetWrapper and renaming to '{1}", new object[]
			{
				asyncTargetWrapper.Name,
				target.Name
			});
			target = asyncTargetWrapper;
			return target;
		}

		/// <summary>
		/// Initializes the configuration.
		/// </summary>
		/// <param name="reader"><see cref="T:System.Xml.XmlReader" /> containing the configuration section.</param>
		/// <param name="fileName">Name of the file that contains the element (to be used as a base for including other files).</param>
		/// <param name="ignoreErrors">Ignore any errors during configuration.</param>
		// Token: 0x0600019E RID: 414 RVA: 0x000063DC File Offset: 0x000045DC
		private void Initialize(XmlReader reader, string fileName, bool ignoreErrors)
		{
			try
			{
				reader.MoveToContent();
				NLogXmlElement content = new NLogXmlElement(reader);
				if (fileName != null)
				{
					InternalLogger.Info("Configuring from an XML element in {0}...", new object[]
					{
						fileName
					});
					string fullPath = Path.GetFullPath(fileName);
					this.visitedFile[fullPath] = true;
					this.originalFileName = fileName;
					this.ParseTopLevel(content, Path.GetDirectoryName(fileName));
				}
				else
				{
					this.ParseTopLevel(content, null);
				}
			}
			catch (Exception ex)
			{
				if (ex.MustBeRethrown())
				{
					throw;
				}
				InternalLogger.Error("Error {0}...", new object[]
				{
					ex
				});
				if (!ignoreErrors)
				{
					throw new NLogConfigurationException("Exception occurred when loading configuration from " + fileName, ex);
				}
			}
		}

		// Token: 0x0600019F RID: 415 RVA: 0x00006490 File Offset: 0x00004690
		private void ConfigureFromFile(string fileName)
		{
			string fullPath = Path.GetFullPath(fileName);
			if (this.visitedFile.ContainsKey(fullPath))
			{
				return;
			}
			this.visitedFile[fullPath] = true;
			this.ParseTopLevel(new NLogXmlElement(fileName), Path.GetDirectoryName(fileName));
		}

		// Token: 0x060001A0 RID: 416 RVA: 0x000064D4 File Offset: 0x000046D4
		private void ParseTopLevel(NLogXmlElement content, string baseDirectory)
		{
			content.AssertName(new string[]
			{
				"nlog",
				"configuration"
			});
			string a;
			if ((a = content.LocalName.ToUpper(CultureInfo.InvariantCulture)) != null)
			{
				if (a == "CONFIGURATION")
				{
					this.ParseConfigurationElement(content, baseDirectory);
					return;
				}
				if (!(a == "NLOG"))
				{
					return;
				}
				this.ParseNLogElement(content, baseDirectory);
			}
		}

		// Token: 0x060001A1 RID: 417 RVA: 0x00006540 File Offset: 0x00004740
		private void ParseConfigurationElement(NLogXmlElement configurationElement, string baseDirectory)
		{
			InternalLogger.Trace("ParseConfigurationElement");
			configurationElement.AssertName(new string[]
			{
				"configuration"
			});
			foreach (NLogXmlElement nlogElement in configurationElement.Elements("nlog"))
			{
				this.ParseNLogElement(nlogElement, baseDirectory);
			}
		}

		// Token: 0x060001A2 RID: 418 RVA: 0x000065B4 File Offset: 0x000047B4
		private void ParseNLogElement(NLogXmlElement nlogElement, string baseDirectory)
		{
			InternalLogger.Trace("ParseNLogElement");
			nlogElement.AssertName(new string[]
			{
				"nlog"
			});
			this.AutoReload = nlogElement.GetOptionalBooleanAttribute("autoReload", false);
			LogManager.ThrowExceptions = nlogElement.GetOptionalBooleanAttribute("throwExceptions", LogManager.ThrowExceptions);
			InternalLogger.LogToConsole = nlogElement.GetOptionalBooleanAttribute("internalLogToConsole", InternalLogger.LogToConsole);
			InternalLogger.LogToConsoleError = nlogElement.GetOptionalBooleanAttribute("internalLogToConsoleError", InternalLogger.LogToConsoleError);
			InternalLogger.LogFile = nlogElement.GetOptionalAttribute("internalLogFile", InternalLogger.LogFile);
			InternalLogger.LogLevel = LogLevel.FromString(nlogElement.GetOptionalAttribute("internalLogLevel", InternalLogger.LogLevel.Name));
			LogManager.GlobalThreshold = LogLevel.FromString(nlogElement.GetOptionalAttribute("globalThreshold", LogManager.GlobalThreshold.Name));
			foreach (NLogXmlElement nlogXmlElement in nlogElement.Children)
			{
				string key;
				switch (key = nlogXmlElement.LocalName.ToUpper(CultureInfo.InvariantCulture))
				{
				case "EXTENSIONS":
					this.ParseExtensionsElement(nlogXmlElement, baseDirectory);
					continue;
				case "INCLUDE":
					this.ParseIncludeElement(nlogXmlElement, baseDirectory);
					continue;
				case "APPENDERS":
				case "TARGETS":
					this.ParseTargetsElement(nlogXmlElement);
					continue;
				case "VARIABLE":
					this.ParseVariableElement(nlogXmlElement);
					continue;
				case "RULES":
					this.ParseRulesElement(nlogXmlElement, base.LoggingRules);
					continue;
				}
				InternalLogger.Warn("Skipping unknown node: {0}", new object[]
				{
					nlogXmlElement.LocalName
				});
			}
		}

		// Token: 0x060001A3 RID: 419 RVA: 0x000067CC File Offset: 0x000049CC
		private void ParseRulesElement(NLogXmlElement rulesElement, IList<LoggingRule> rulesCollection)
		{
			InternalLogger.Trace("ParseRulesElement");
			rulesElement.AssertName(new string[]
			{
				"rules"
			});
			foreach (NLogXmlElement loggerElement in rulesElement.Elements("logger"))
			{
				this.ParseLoggerElement(loggerElement, rulesCollection);
			}
		}

		// Token: 0x060001A4 RID: 420 RVA: 0x00006840 File Offset: 0x00004A40
		private void ParseLoggerElement(NLogXmlElement loggerElement, IList<LoggingRule> rulesCollection)
		{
			loggerElement.AssertName(new string[]
			{
				"logger"
			});
			LoggingRule loggingRule = new LoggingRule();
			string optionalAttribute = loggerElement.GetOptionalAttribute("name", "*");
			string optionalAttribute2 = loggerElement.GetOptionalAttribute("appendTo", null);
			if (optionalAttribute2 == null)
			{
				optionalAttribute2 = loggerElement.GetOptionalAttribute("writeTo", null);
			}
			loggingRule.LoggerNamePattern = optionalAttribute;
			if (optionalAttribute2 != null)
			{
				foreach (string text in optionalAttribute2.Split(new char[]
				{
					','
				}))
				{
					string text2 = text.Trim();
					Target target = base.FindTargetByName(text2);
					if (target == null)
					{
						throw new NLogConfigurationException("Target " + text2 + " not found.");
					}
					loggingRule.Targets.Add(target);
				}
			}
			loggingRule.Final = loggerElement.GetOptionalBooleanAttribute("final", false);
			string text3;
			if (loggerElement.AttributeValues.TryGetValue("level", out text3))
			{
				LogLevel level = LogLevel.FromString(text3);
				loggingRule.EnableLoggingForLevel(level);
			}
			else if (loggerElement.AttributeValues.TryGetValue("levels", out text3))
			{
				text3 = XmlLoggingConfiguration.CleanWhitespace(text3);
				string[] array2 = text3.Split(new char[]
				{
					','
				});
				foreach (string text4 in array2)
				{
					if (!string.IsNullOrEmpty(text4))
					{
						LogLevel level2 = LogLevel.FromString(text4);
						loggingRule.EnableLoggingForLevel(level2);
					}
				}
			}
			else
			{
				int num = 0;
				int ordinal = LogLevel.MaxLevel.Ordinal;
				string levelName;
				if (loggerElement.AttributeValues.TryGetValue("minLevel", out levelName))
				{
					num = LogLevel.FromString(levelName).Ordinal;
				}
				string levelName2;
				if (loggerElement.AttributeValues.TryGetValue("maxLevel", out levelName2))
				{
					ordinal = LogLevel.FromString(levelName2).Ordinal;
				}
				for (int k = num; k <= ordinal; k++)
				{
					loggingRule.EnableLoggingForLevel(LogLevel.FromOrdinal(k));
				}
			}
			foreach (NLogXmlElement nlogXmlElement in loggerElement.Children)
			{
				string a;
				if ((a = nlogXmlElement.LocalName.ToUpper(CultureInfo.InvariantCulture)) != null)
				{
					if (!(a == "FILTERS"))
					{
						if (a == "LOGGER")
						{
							this.ParseLoggerElement(nlogXmlElement, loggingRule.ChildRules);
						}
					}
					else
					{
						this.ParseFilters(loggingRule, nlogXmlElement);
					}
				}
			}
			rulesCollection.Add(loggingRule);
		}

		// Token: 0x060001A5 RID: 421 RVA: 0x00006AC4 File Offset: 0x00004CC4
		private void ParseFilters(LoggingRule rule, NLogXmlElement filtersElement)
		{
			filtersElement.AssertName(new string[]
			{
				"filters"
			});
			foreach (NLogXmlElement nlogXmlElement in filtersElement.Children)
			{
				string localName = nlogXmlElement.LocalName;
				Filter filter = this.configurationItemFactory.Filters.CreateInstance(localName);
				this.ConfigureObjectFromAttributes(filter, nlogXmlElement, false);
				rule.Filters.Add(filter);
			}
		}

		// Token: 0x060001A6 RID: 422 RVA: 0x00006B54 File Offset: 0x00004D54
		private void ParseVariableElement(NLogXmlElement variableElement)
		{
			variableElement.AssertName(new string[]
			{
				"variable"
			});
			string requiredAttribute = variableElement.GetRequiredAttribute("name");
			string value = this.ExpandVariables(variableElement.GetRequiredAttribute("value"));
			this.variables[requiredAttribute] = value;
		}

		// Token: 0x060001A7 RID: 423 RVA: 0x00006BA4 File Offset: 0x00004DA4
		private void ParseTargetsElement(NLogXmlElement targetsElement)
		{
			targetsElement.AssertName(new string[]
			{
				"targets",
				"appenders"
			});
			bool optionalBooleanAttribute = targetsElement.GetOptionalBooleanAttribute("async", false);
			NLogXmlElement nlogXmlElement = null;
			Dictionary<string, NLogXmlElement> dictionary = new Dictionary<string, NLogXmlElement>();
			foreach (NLogXmlElement nlogXmlElement2 in targetsElement.Children)
			{
				string localName = nlogXmlElement2.LocalName;
				string optionalAttribute = nlogXmlElement2.GetOptionalAttribute("type", null);
				string key;
				switch (key = localName.ToUpper(CultureInfo.InvariantCulture))
				{
				case "DEFAULT-WRAPPER":
					nlogXmlElement = nlogXmlElement2;
					break;
				case "DEFAULT-TARGET-PARAMETERS":
					if (optionalAttribute == null)
					{
						throw new NLogConfigurationException("Missing 'type' attribute on <" + localName + "/>.");
					}
					dictionary[optionalAttribute] = nlogXmlElement2;
					break;
				case "TARGET":
				case "APPENDER":
				case "WRAPPER":
				case "WRAPPER-TARGET":
				case "COMPOUND-TARGET":
				{
					if (optionalAttribute == null)
					{
						throw new NLogConfigurationException("Missing 'type' attribute on <" + localName + "/>.");
					}
					Target target = this.configurationItemFactory.Targets.CreateInstance(optionalAttribute);
					NLogXmlElement targetElement;
					if (dictionary.TryGetValue(optionalAttribute, out targetElement))
					{
						this.ParseTargetElement(target, targetElement);
					}
					this.ParseTargetElement(target, nlogXmlElement2);
					if (optionalBooleanAttribute)
					{
						target = XmlLoggingConfiguration.WrapWithAsyncTargetWrapper(target);
					}
					if (nlogXmlElement != null)
					{
						target = this.WrapWithDefaultWrapper(target, nlogXmlElement);
					}
					InternalLogger.Info("Adding target {0}", new object[]
					{
						target
					});
					base.AddTarget(target.Name, target);
					break;
				}
				}
			}
		}

		// Token: 0x060001A8 RID: 424 RVA: 0x00006DCC File Offset: 0x00004FCC
		private void ParseTargetElement(Target target, NLogXmlElement targetElement)
		{
			CompoundTargetBase compoundTargetBase = target as CompoundTargetBase;
			WrapperTargetBase wrapperTargetBase = target as WrapperTargetBase;
			this.ConfigureObjectFromAttributes(target, targetElement, true);
			foreach (NLogXmlElement nlogXmlElement in targetElement.Children)
			{
				string localName = nlogXmlElement.LocalName;
				if (compoundTargetBase != null)
				{
					if (XmlLoggingConfiguration.IsTargetRefElement(localName))
					{
						string requiredAttribute = nlogXmlElement.GetRequiredAttribute("name");
						Target target2 = base.FindTargetByName(requiredAttribute);
						if (target2 == null)
						{
							throw new NLogConfigurationException("Referenced target '" + requiredAttribute + "' not found.");
						}
						compoundTargetBase.Targets.Add(target2);
						continue;
					}
					else if (XmlLoggingConfiguration.IsTargetElement(localName))
					{
						string requiredAttribute2 = nlogXmlElement.GetRequiredAttribute("type");
						Target target3 = this.configurationItemFactory.Targets.CreateInstance(requiredAttribute2);
						if (target3 != null)
						{
							this.ParseTargetElement(target3, nlogXmlElement);
							if (target3.Name != null)
							{
								base.AddTarget(target3.Name, target3);
							}
							compoundTargetBase.Targets.Add(target3);
							continue;
						}
						continue;
					}
				}
				if (wrapperTargetBase != null)
				{
					if (XmlLoggingConfiguration.IsTargetRefElement(localName))
					{
						string requiredAttribute3 = nlogXmlElement.GetRequiredAttribute("name");
						Target target4 = base.FindTargetByName(requiredAttribute3);
						if (target4 == null)
						{
							throw new NLogConfigurationException("Referenced target '" + requiredAttribute3 + "' not found.");
						}
						wrapperTargetBase.WrappedTarget = target4;
						continue;
					}
					else if (XmlLoggingConfiguration.IsTargetElement(localName))
					{
						string requiredAttribute4 = nlogXmlElement.GetRequiredAttribute("type");
						Target target5 = this.configurationItemFactory.Targets.CreateInstance(requiredAttribute4);
						if (target5 == null)
						{
							continue;
						}
						this.ParseTargetElement(target5, nlogXmlElement);
						if (target5.Name != null)
						{
							base.AddTarget(target5.Name, target5);
						}
						if (wrapperTargetBase.WrappedTarget != null)
						{
							throw new NLogConfigurationException("Wrapped target already defined.");
						}
						wrapperTargetBase.WrappedTarget = target5;
						continue;
					}
				}
				this.SetPropertyFromElement(target, nlogXmlElement);
			}
		}

		// Token: 0x060001A9 RID: 425 RVA: 0x00006FBC File Offset: 0x000051BC
		private void ParseExtensionsElement(NLogXmlElement extensionsElement, string baseDirectory)
		{
			extensionsElement.AssertName(new string[]
			{
				"extensions"
			});
			foreach (NLogXmlElement nlogXmlElement in extensionsElement.Elements("add"))
			{
				string text = nlogXmlElement.GetOptionalAttribute("prefix", null);
				if (text != null)
				{
					text += ".";
				}
				string optionalAttribute = nlogXmlElement.GetOptionalAttribute("type", null);
				if (optionalAttribute != null)
				{
					this.configurationItemFactory.RegisterType(Type.GetType(optionalAttribute, true), text);
				}
				string optionalAttribute2 = nlogXmlElement.GetOptionalAttribute("assemblyFile", null);
				if (optionalAttribute2 != null)
				{
					try
					{
						string text2 = Path.Combine(baseDirectory, optionalAttribute2);
						InternalLogger.Info("Loading assembly file: {0}", new object[]
						{
							text2
						});
						Assembly assembly = Assembly.LoadFrom(text2);
						this.configurationItemFactory.RegisterItemsFromAssembly(assembly, text);
						continue;
					}
					catch (Exception ex)
					{
						if (ex.MustBeRethrown())
						{
							throw;
						}
						InternalLogger.Error("Error loading extensions: {0}", new object[]
						{
							ex
						});
						if (LogManager.ThrowExceptions)
						{
							throw new NLogConfigurationException("Error loading extensions: " + optionalAttribute2, ex);
						}
						continue;
					}
				}
				string optionalAttribute3 = nlogXmlElement.GetOptionalAttribute("assembly", null);
				if (optionalAttribute3 != null)
				{
					try
					{
						InternalLogger.Info("Loading assembly name: {0}", new object[]
						{
							optionalAttribute3
						});
						Assembly assembly2 = Assembly.Load(optionalAttribute3);
						this.configurationItemFactory.RegisterItemsFromAssembly(assembly2, text);
					}
					catch (Exception ex2)
					{
						if (ex2.MustBeRethrown())
						{
							throw;
						}
						InternalLogger.Error("Error loading extensions: {0}", new object[]
						{
							ex2
						});
						if (LogManager.ThrowExceptions)
						{
							throw new NLogConfigurationException("Error loading extensions: " + optionalAttribute3, ex2);
						}
					}
				}
			}
		}

		// Token: 0x060001AA RID: 426 RVA: 0x000071C8 File Offset: 0x000053C8
		private void ParseIncludeElement(NLogXmlElement includeElement, string baseDirectory)
		{
			includeElement.AssertName(new string[]
			{
				"include"
			});
			string text = includeElement.GetRequiredAttribute("file");
			try
			{
				text = this.ExpandVariables(text);
				text = SimpleLayout.Evaluate(text);
				if (baseDirectory != null)
				{
					text = Path.Combine(baseDirectory, text);
				}
				if (!File.Exists(text))
				{
					throw new FileNotFoundException("Included file not found: " + text);
				}
				InternalLogger.Debug("Including file '{0}'", new object[]
				{
					text
				});
				this.ConfigureFromFile(text);
			}
			catch (Exception ex)
			{
				if (ex.MustBeRethrown())
				{
					throw;
				}
				InternalLogger.Error("Error when including '{0}' {1}", new object[]
				{
					text,
					ex
				});
				if (!includeElement.GetOptionalBooleanAttribute("ignoreErrors", false))
				{
					throw new NLogConfigurationException("Error when including: " + text, ex);
				}
			}
		}

		// Token: 0x060001AB RID: 427 RVA: 0x000072A8 File Offset: 0x000054A8
		private void SetPropertyFromElement(object o, NLogXmlElement element)
		{
			if (this.AddArrayItemFromElement(o, element))
			{
				return;
			}
			if (this.SetLayoutFromElement(o, element))
			{
				return;
			}
			PropertyHelper.SetPropertyFromString(o, element.LocalName, this.ExpandVariables(element.Value), this.configurationItemFactory);
		}

		// Token: 0x060001AC RID: 428 RVA: 0x000072E0 File Offset: 0x000054E0
		private bool AddArrayItemFromElement(object o, NLogXmlElement element)
		{
			string localName = element.LocalName;
			PropertyInfo propertyInfo;
			if (!PropertyHelper.TryGetPropertyInfo(o, localName, out propertyInfo))
			{
				return false;
			}
			Type arrayItemType = PropertyHelper.GetArrayItemType(propertyInfo);
			if (arrayItemType != null)
			{
				IList list = (IList)propertyInfo.GetValue(o, null);
				object obj = FactoryHelper.CreateInstance(arrayItemType);
				this.ConfigureObjectFromAttributes(obj, element, true);
				this.ConfigureObjectFromElement(obj, element);
				list.Add(obj);
				return true;
			}
			return false;
		}

		// Token: 0x060001AD RID: 429 RVA: 0x00007340 File Offset: 0x00005540
		private void ConfigureObjectFromAttributes(object targetObject, NLogXmlElement element, bool ignoreType)
		{
			foreach (KeyValuePair<string, string> keyValuePair in element.AttributeValues)
			{
				string key = keyValuePair.Key;
				string value = keyValuePair.Value;
				if (!ignoreType || !key.Equals("type", StringComparison.OrdinalIgnoreCase))
				{
					PropertyHelper.SetPropertyFromString(targetObject, key, this.ExpandVariables(value), this.configurationItemFactory);
				}
			}
		}

		// Token: 0x060001AE RID: 430 RVA: 0x000073C4 File Offset: 0x000055C4
		private bool SetLayoutFromElement(object o, NLogXmlElement layoutElement)
		{
			string localName = layoutElement.LocalName;
			PropertyInfo propertyInfo;
			if (PropertyHelper.TryGetPropertyInfo(o, localName, out propertyInfo) && typeof(Layout).IsAssignableFrom(propertyInfo.PropertyType))
			{
				string optionalAttribute = layoutElement.GetOptionalAttribute("type", null);
				if (optionalAttribute != null)
				{
					Layout layout = this.configurationItemFactory.Layouts.CreateInstance(this.ExpandVariables(optionalAttribute));
					this.ConfigureObjectFromAttributes(layout, layoutElement, true);
					this.ConfigureObjectFromElement(layout, layoutElement);
					propertyInfo.SetValue(o, layout, null);
					return true;
				}
			}
			return false;
		}

		// Token: 0x060001AF RID: 431 RVA: 0x00007440 File Offset: 0x00005640
		private void ConfigureObjectFromElement(object targetObject, NLogXmlElement element)
		{
			foreach (NLogXmlElement element2 in element.Children)
			{
				this.SetPropertyFromElement(targetObject, element2);
			}
		}

		// Token: 0x060001B0 RID: 432 RVA: 0x00007490 File Offset: 0x00005690
		private Target WrapWithDefaultWrapper(Target t, NLogXmlElement defaultParameters)
		{
			string requiredAttribute = defaultParameters.GetRequiredAttribute("type");
			Target target = this.configurationItemFactory.Targets.CreateInstance(requiredAttribute);
			WrapperTargetBase wrapperTargetBase = target as WrapperTargetBase;
			if (wrapperTargetBase == null)
			{
				throw new NLogConfigurationException("Target type specified on <default-wrapper /> is not a wrapper.");
			}
			this.ParseTargetElement(target, defaultParameters);
			while (wrapperTargetBase.WrappedTarget != null)
			{
				wrapperTargetBase = (wrapperTargetBase.WrappedTarget as WrapperTargetBase);
				if (wrapperTargetBase == null)
				{
					throw new NLogConfigurationException("Child target type specified on <default-wrapper /> is not a wrapper.");
				}
			}
			wrapperTargetBase.WrappedTarget = t;
			target.Name = t.Name;
			t.Name += "_wrapped";
			InternalLogger.Debug("Wrapping target '{0}' with '{1}' and renaming to '{2}", new object[]
			{
				target.Name,
				target.GetType().Name,
				t.Name
			});
			return target;
		}

		// Token: 0x060001B1 RID: 433 RVA: 0x00007558 File Offset: 0x00005758
		private string ExpandVariables(string input)
		{
			string text = input;
			foreach (KeyValuePair<string, string> keyValuePair in this.variables)
			{
				text = text.Replace("${" + keyValuePair.Key + "}", keyValuePair.Value);
			}
			return text;
		}

		// Token: 0x04000086 RID: 134
		private readonly ConfigurationItemFactory configurationItemFactory = ConfigurationItemFactory.Default;

		// Token: 0x04000087 RID: 135
		private readonly Dictionary<string, bool> visitedFile = new Dictionary<string, bool>(StringComparer.OrdinalIgnoreCase);

		// Token: 0x04000088 RID: 136
		private readonly Dictionary<string, string> variables = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);

		// Token: 0x04000089 RID: 137
		private string originalFileName;
	}
}
