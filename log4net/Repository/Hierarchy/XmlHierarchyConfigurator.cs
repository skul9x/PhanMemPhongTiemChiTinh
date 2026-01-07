using System;
using System.Collections;
using System.Globalization;
using System.Reflection;
using System.Security;
using System.Xml;
using log4net.Appender;
using log4net.Core;
using log4net.ObjectRenderer;
using log4net.Util;

namespace log4net.Repository.Hierarchy
{
	// Token: 0x02000073 RID: 115
	public class XmlHierarchyConfigurator
	{
		// Token: 0x06000319 RID: 793 RVA: 0x000091EB File Offset: 0x000081EB
		public XmlHierarchyConfigurator(Hierarchy hierarchy)
		{
			this.m_hierarchy = hierarchy;
			this.m_appenderBag = new Hashtable();
		}

		// Token: 0x0600031A RID: 794 RVA: 0x00009208 File Offset: 0x00008208
		public void Configure(XmlElement element)
		{
			if (element == null || this.m_hierarchy == null)
			{
				return;
			}
			string localName = element.LocalName;
			if (localName != "log4net")
			{
				LogLog.Error("XmlHierarchyConfigurator: Xml element is - not a <log4net> element.");
				return;
			}
			if (!LogLog.InternalDebugging)
			{
				string attribute = element.GetAttribute("debug");
				LogLog.Debug("XmlHierarchyConfigurator: debug attribute [" + attribute + "].");
				if (attribute.Length > 0 && attribute != "null")
				{
					LogLog.InternalDebugging = OptionConverter.ToBoolean(attribute, true);
				}
				else
				{
					LogLog.Debug("XmlHierarchyConfigurator: Ignoring debug attribute.");
				}
				string attribute2 = element.GetAttribute("configDebug");
				if (attribute2.Length > 0 && attribute2 != "null")
				{
					LogLog.Warn("XmlHierarchyConfigurator: The \"configDebug\" attribute is deprecated.");
					LogLog.Warn("XmlHierarchyConfigurator: Use the \"debug\" attribute instead.");
					LogLog.InternalDebugging = OptionConverter.ToBoolean(attribute2, true);
				}
			}
			XmlHierarchyConfigurator.ConfigUpdateMode configUpdateMode = XmlHierarchyConfigurator.ConfigUpdateMode.Merge;
			string attribute3 = element.GetAttribute("update");
			if (attribute3 != null && attribute3.Length > 0)
			{
				try
				{
					configUpdateMode = (XmlHierarchyConfigurator.ConfigUpdateMode)OptionConverter.ConvertStringTo(typeof(XmlHierarchyConfigurator.ConfigUpdateMode), attribute3);
				}
				catch
				{
					LogLog.Error("XmlHierarchyConfigurator: Invalid update attribute value [" + attribute3 + "]");
				}
			}
			LogLog.Debug("XmlHierarchyConfigurator: Configuration update mode [" + configUpdateMode.ToString() + "].");
			if (configUpdateMode == XmlHierarchyConfigurator.ConfigUpdateMode.Overwrite)
			{
				this.m_hierarchy.ResetConfiguration();
				LogLog.Debug("XmlHierarchyConfigurator: Configuration reset before reading config.");
			}
			foreach (object obj in element.ChildNodes)
			{
				XmlNode xmlNode = (XmlNode)obj;
				if (xmlNode.NodeType == XmlNodeType.Element)
				{
					XmlElement xmlElement = (XmlElement)xmlNode;
					if (xmlElement.LocalName == "logger")
					{
						this.ParseLogger(xmlElement);
					}
					else if (xmlElement.LocalName == "category")
					{
						this.ParseLogger(xmlElement);
					}
					else if (xmlElement.LocalName == "root")
					{
						this.ParseRoot(xmlElement);
					}
					else if (xmlElement.LocalName == "renderer")
					{
						this.ParseRenderer(xmlElement);
					}
					else if (!(xmlElement.LocalName == "appender"))
					{
						this.SetParameter(xmlElement, this.m_hierarchy);
					}
				}
			}
			string attribute4 = element.GetAttribute("threshold");
			LogLog.Debug("XmlHierarchyConfigurator: Hierarchy Threshold [" + attribute4 + "]");
			if (attribute4.Length > 0 && attribute4 != "null")
			{
				Level level = (Level)this.ConvertStringTo(typeof(Level), attribute4);
				if (level != null)
				{
					this.m_hierarchy.Threshold = level;
					return;
				}
				LogLog.Warn("XmlHierarchyConfigurator: Unable to set hierarchy threshold using value [" + attribute4 + "] (with acceptable conversion types)");
			}
		}

		// Token: 0x0600031B RID: 795 RVA: 0x000094F0 File Offset: 0x000084F0
		protected IAppender FindAppenderByReference(XmlElement appenderRef)
		{
			string attribute = appenderRef.GetAttribute("ref");
			IAppender appender = (IAppender)this.m_appenderBag[attribute];
			if (appender != null)
			{
				return appender;
			}
			XmlElement xmlElement = null;
			if (attribute != null && attribute.Length > 0)
			{
				foreach (object obj in appenderRef.OwnerDocument.GetElementsByTagName("appender"))
				{
					XmlElement xmlElement2 = (XmlElement)obj;
					if (xmlElement2.GetAttribute("name") == attribute)
					{
						xmlElement = xmlElement2;
						break;
					}
				}
			}
			if (xmlElement == null)
			{
				LogLog.Error("XmlHierarchyConfigurator: No appender named [" + attribute + "] could be found.");
				return null;
			}
			appender = this.ParseAppender(xmlElement);
			if (appender != null)
			{
				this.m_appenderBag[attribute] = appender;
			}
			return appender;
		}

		// Token: 0x0600031C RID: 796 RVA: 0x000095D0 File Offset: 0x000085D0
		protected IAppender ParseAppender(XmlElement appenderElement)
		{
			string attribute = appenderElement.GetAttribute("name");
			string attribute2 = appenderElement.GetAttribute("type");
			LogLog.Debug(string.Concat(new string[]
			{
				"XmlHierarchyConfigurator: Loading Appender [",
				attribute,
				"] type: [",
				attribute2,
				"]"
			}));
			IAppender result;
			try
			{
				IAppender appender = (IAppender)Activator.CreateInstance(SystemInfo.GetTypeFromString(attribute2, true, true));
				appender.Name = attribute;
				foreach (object obj in appenderElement.ChildNodes)
				{
					XmlNode xmlNode = (XmlNode)obj;
					if (xmlNode.NodeType == XmlNodeType.Element)
					{
						XmlElement xmlElement = (XmlElement)xmlNode;
						if (xmlElement.LocalName == "appender-ref")
						{
							string attribute3 = xmlElement.GetAttribute("ref");
							IAppenderAttachable appenderAttachable = appender as IAppenderAttachable;
							if (appenderAttachable != null)
							{
								LogLog.Debug(string.Concat(new string[]
								{
									"XmlHierarchyConfigurator: Attaching appender named [",
									attribute3,
									"] to appender named [",
									appender.Name,
									"]."
								}));
								IAppender appender2 = this.FindAppenderByReference(xmlElement);
								if (appender2 != null)
								{
									appenderAttachable.AddAppender(appender2);
								}
							}
							else
							{
								LogLog.Error(string.Concat(new string[]
								{
									"XmlHierarchyConfigurator: Requesting attachment of appender named [",
									attribute3,
									"] to appender named [",
									appender.Name,
									"] which does not implement log4net.Core.IAppenderAttachable."
								}));
							}
						}
						else
						{
							this.SetParameter(xmlElement, appender);
						}
					}
				}
				IOptionHandler optionHandler = appender as IOptionHandler;
				if (optionHandler != null)
				{
					optionHandler.ActivateOptions();
				}
				LogLog.Debug("XmlHierarchyConfigurator: Created Appender [" + attribute + "]");
				result = appender;
			}
			catch (Exception exception)
			{
				LogLog.Error(string.Concat(new string[]
				{
					"XmlHierarchyConfigurator: Could not create Appender [",
					attribute,
					"] of type [",
					attribute2,
					"]. Reported error follows."
				}), exception);
				result = null;
			}
			return result;
		}

		// Token: 0x0600031D RID: 797 RVA: 0x00009818 File Offset: 0x00008818
		protected void ParseLogger(XmlElement loggerElement)
		{
			string attribute = loggerElement.GetAttribute("name");
			LogLog.Debug("XmlHierarchyConfigurator: Retrieving an instance of log4net.Repository.Logger for logger [" + attribute + "].");
			Logger logger = this.m_hierarchy.GetLogger(attribute) as Logger;
			lock (logger)
			{
				bool flag = OptionConverter.ToBoolean(loggerElement.GetAttribute("additivity"), true);
				LogLog.Debug(string.Concat(new object[]
				{
					"XmlHierarchyConfigurator: Setting [",
					logger.Name,
					"] additivity to [",
					flag,
					"]."
				}));
				logger.Additivity = flag;
				this.ParseChildrenOfLoggerElement(loggerElement, logger, false);
			}
		}

		// Token: 0x0600031E RID: 798 RVA: 0x000098E0 File Offset: 0x000088E0
		protected void ParseRoot(XmlElement rootElement)
		{
			Logger root = this.m_hierarchy.Root;
			lock (root)
			{
				this.ParseChildrenOfLoggerElement(rootElement, root, true);
			}
		}

		// Token: 0x0600031F RID: 799 RVA: 0x00009924 File Offset: 0x00008924
		protected void ParseChildrenOfLoggerElement(XmlElement catElement, Logger log, bool isRoot)
		{
			log.RemoveAllAppenders();
			foreach (object obj in catElement.ChildNodes)
			{
				XmlNode xmlNode = (XmlNode)obj;
				if (xmlNode.NodeType == XmlNodeType.Element)
				{
					XmlElement xmlElement = (XmlElement)xmlNode;
					if (xmlElement.LocalName == "appender-ref")
					{
						IAppender appender = this.FindAppenderByReference(xmlElement);
						string attribute = xmlElement.GetAttribute("ref");
						if (appender != null)
						{
							LogLog.Debug(string.Concat(new string[]
							{
								"XmlHierarchyConfigurator: Adding appender named [",
								attribute,
								"] to logger [",
								log.Name,
								"]."
							}));
							log.AddAppender(appender);
						}
						else
						{
							LogLog.Error("XmlHierarchyConfigurator: Appender named [" + attribute + "] not found.");
						}
					}
					else if (xmlElement.LocalName == "level" || xmlElement.LocalName == "priority")
					{
						this.ParseLevel(xmlElement, log, isRoot);
					}
					else
					{
						this.SetParameter(xmlElement, log);
					}
				}
			}
			IOptionHandler optionHandler = log as IOptionHandler;
			if (optionHandler != null)
			{
				optionHandler.ActivateOptions();
			}
		}

		// Token: 0x06000320 RID: 800 RVA: 0x00009A70 File Offset: 0x00008A70
		protected void ParseRenderer(XmlElement element)
		{
			string attribute = element.GetAttribute("renderingClass");
			string attribute2 = element.GetAttribute("renderedClass");
			LogLog.Debug(string.Concat(new string[]
			{
				"XmlHierarchyConfigurator: Rendering class [",
				attribute,
				"], Rendered class [",
				attribute2,
				"]."
			}));
			IObjectRenderer objectRenderer = (IObjectRenderer)OptionConverter.InstantiateByClassName(attribute, typeof(IObjectRenderer), null);
			if (objectRenderer == null)
			{
				LogLog.Error("XmlHierarchyConfigurator: Could not instantiate renderer [" + attribute + "].");
				return;
			}
			try
			{
				this.m_hierarchy.RendererMap.Put(SystemInfo.GetTypeFromString(attribute2, true, true), objectRenderer);
			}
			catch (Exception exception)
			{
				LogLog.Error("XmlHierarchyConfigurator: Could not find class [" + attribute2 + "].", exception);
			}
		}

		// Token: 0x06000321 RID: 801 RVA: 0x00009B44 File Offset: 0x00008B44
		protected void ParseLevel(XmlElement element, Logger log, bool isRoot)
		{
			string text = log.Name;
			if (isRoot)
			{
				text = "root";
			}
			string attribute = element.GetAttribute("value");
			LogLog.Debug(string.Concat(new string[]
			{
				"XmlHierarchyConfigurator: Logger [",
				text,
				"] Level string is [",
				attribute,
				"]."
			}));
			if ("inherited" == attribute)
			{
				if (isRoot)
				{
					LogLog.Error("XmlHierarchyConfigurator: Root level cannot be inherited. Ignoring directive.");
					return;
				}
				LogLog.Debug("XmlHierarchyConfigurator: Logger [" + text + "] level set to inherit from parent.");
				log.Level = null;
				return;
			}
			else
			{
				log.Level = log.Hierarchy.LevelMap[attribute];
				if (log.Level == null)
				{
					LogLog.Error(string.Concat(new string[]
					{
						"XmlHierarchyConfigurator: Undefined level [",
						attribute,
						"] on Logger [",
						text,
						"]."
					}));
					return;
				}
				LogLog.Debug(string.Concat(new object[]
				{
					"XmlHierarchyConfigurator: Logger [",
					text,
					"] level set to [name=\"",
					log.Level.Name,
					"\",value=",
					log.Level.Value,
					"]."
				}));
				return;
			}
		}

		// Token: 0x06000322 RID: 802 RVA: 0x00009C90 File Offset: 0x00008C90
		protected void SetParameter(XmlElement element, object target)
		{
			string text = element.GetAttribute("name");
			if (element.LocalName != "param" || text == null || text.Length == 0)
			{
				text = element.LocalName;
			}
			Type type = target.GetType();
			Type type2 = null;
			PropertyInfo propertyInfo = null;
			MethodInfo methodInfo = null;
			propertyInfo = type.GetProperty(text, BindingFlags.IgnoreCase | BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);
			if (propertyInfo != null && propertyInfo.CanWrite)
			{
				type2 = propertyInfo.PropertyType;
			}
			else
			{
				propertyInfo = null;
				methodInfo = this.FindMethodInfo(type, text);
				if (methodInfo != null)
				{
					type2 = methodInfo.GetParameters()[0].ParameterType;
				}
			}
			if (type2 == null)
			{
				LogLog.Error(string.Concat(new string[]
				{
					"XmlHierarchyConfigurator: Cannot find Property [",
					text,
					"] to set object on [",
					target.ToString(),
					"]"
				}));
				return;
			}
			string text2 = null;
			if (element.GetAttributeNode("value") != null)
			{
				text2 = element.GetAttribute("value");
			}
			else if (element.HasChildNodes)
			{
				foreach (object obj in element.ChildNodes)
				{
					XmlNode xmlNode = (XmlNode)obj;
					if (xmlNode.NodeType == XmlNodeType.CDATA || xmlNode.NodeType == XmlNodeType.Text)
					{
						if (text2 == null)
						{
							text2 = xmlNode.InnerText;
						}
						else
						{
							text2 += xmlNode.InnerText;
						}
					}
				}
			}
			if (text2 != null)
			{
				try
				{
					text2 = OptionConverter.SubstituteVariables(text2, Environment.GetEnvironmentVariables());
				}
				catch (SecurityException)
				{
					LogLog.Debug("XmlHierarchyConfigurator: Security exception while trying to expand environment variables. Error Ignored. No Expansion.");
				}
				Type type3 = null;
				string attribute = element.GetAttribute("type");
				if (attribute != null && attribute.Length > 0)
				{
					try
					{
						Type typeFromString = SystemInfo.GetTypeFromString(attribute, true, true);
						LogLog.Debug(string.Concat(new string[]
						{
							"XmlHierarchyConfigurator: Parameter [",
							text,
							"] specified subtype [",
							typeFromString.FullName,
							"]"
						}));
						if (!type2.IsAssignableFrom(typeFromString))
						{
							if (OptionConverter.CanConvertTypeTo(typeFromString, type2))
							{
								type3 = type2;
								type2 = typeFromString;
							}
							else
							{
								LogLog.Error(string.Concat(new string[]
								{
									"XmlHierarchyConfigurator: Subtype [",
									typeFromString.FullName,
									"] set on [",
									text,
									"] is not a subclass of property type [",
									type2.FullName,
									"] and there are no acceptable type conversions."
								}));
							}
						}
						else
						{
							type2 = typeFromString;
						}
					}
					catch (Exception exception)
					{
						LogLog.Error(string.Concat(new string[]
						{
							"XmlHierarchyConfigurator: Failed to find type [",
							attribute,
							"] set on [",
							text,
							"]"
						}), exception);
					}
				}
				object obj2 = this.ConvertStringTo(type2, text2);
				if (obj2 != null && type3 != null)
				{
					LogLog.Debug(string.Concat(new string[]
					{
						"XmlHierarchyConfigurator: Performing additional conversion of value from [",
						obj2.GetType().Name,
						"] to [",
						type3.Name,
						"]"
					}));
					obj2 = OptionConverter.ConvertTypeTo(obj2, type3);
				}
				if (obj2 != null)
				{
					if (propertyInfo != null)
					{
						LogLog.Debug(string.Concat(new string[]
						{
							"XmlHierarchyConfigurator: Setting Property [",
							propertyInfo.Name,
							"] to ",
							obj2.GetType().Name,
							" value [",
							obj2.ToString(),
							"]"
						}));
						try
						{
							propertyInfo.SetValue(target, obj2, BindingFlags.SetProperty, null, null, CultureInfo.InvariantCulture);
							return;
						}
						catch (TargetInvocationException ex)
						{
							LogLog.Error(string.Concat(new object[]
							{
								"XmlHierarchyConfigurator: Failed to set parameter [",
								propertyInfo.Name,
								"] on object [",
								target,
								"] using value [",
								obj2,
								"]"
							}), ex.InnerException);
							return;
						}
					}
					if (methodInfo == null)
					{
						return;
					}
					LogLog.Debug(string.Concat(new string[]
					{
						"XmlHierarchyConfigurator: Setting Collection Property [",
						methodInfo.Name,
						"] to ",
						obj2.GetType().Name,
						" value [",
						obj2.ToString(),
						"]"
					}));
					try
					{
						methodInfo.Invoke(target, BindingFlags.InvokeMethod, null, new object[]
						{
							obj2
						}, CultureInfo.InvariantCulture);
						return;
					}
					catch (TargetInvocationException ex2)
					{
						LogLog.Error(string.Concat(new object[]
						{
							"XmlHierarchyConfigurator: Failed to set parameter [",
							text,
							"] on object [",
							target,
							"] using value [",
							obj2,
							"]"
						}), ex2.InnerException);
						return;
					}
				}
				LogLog.Warn(string.Concat(new object[]
				{
					"XmlHierarchyConfigurator: Unable to set property [",
					text,
					"] on object [",
					target,
					"] using value [",
					text2,
					"] (with acceptable conversion types)"
				}));
				return;
			}
			object obj3 = null;
			if (type2 == typeof(string) && !this.HasAttributesOrElements(element))
			{
				obj3 = "";
			}
			else
			{
				Type defaultTargetType = null;
				if (XmlHierarchyConfigurator.IsTypeConstructible(type2))
				{
					defaultTargetType = type2;
				}
				obj3 = this.CreateObjectFromXml(element, defaultTargetType, type2);
			}
			if (obj3 == null)
			{
				LogLog.Error("XmlHierarchyConfigurator: Failed to create object to set param: " + text);
				return;
			}
			if (propertyInfo != null)
			{
				LogLog.Debug(string.Concat(new object[]
				{
					"XmlHierarchyConfigurator: Setting Property [",
					propertyInfo.Name,
					"] to object [",
					obj3,
					"]"
				}));
				try
				{
					propertyInfo.SetValue(target, obj3, BindingFlags.SetProperty, null, null, CultureInfo.InvariantCulture);
					return;
				}
				catch (TargetInvocationException ex3)
				{
					LogLog.Error(string.Concat(new object[]
					{
						"XmlHierarchyConfigurator: Failed to set parameter [",
						propertyInfo.Name,
						"] on object [",
						target,
						"] using value [",
						obj3,
						"]"
					}), ex3.InnerException);
					return;
				}
			}
			if (methodInfo != null)
			{
				LogLog.Debug(string.Concat(new object[]
				{
					"XmlHierarchyConfigurator: Setting Collection Property [",
					methodInfo.Name,
					"] to object [",
					obj3,
					"]"
				}));
				try
				{
					methodInfo.Invoke(target, BindingFlags.InvokeMethod, null, new object[]
					{
						obj3
					}, CultureInfo.InvariantCulture);
				}
				catch (TargetInvocationException ex4)
				{
					LogLog.Error(string.Concat(new object[]
					{
						"XmlHierarchyConfigurator: Failed to set parameter [",
						methodInfo.Name,
						"] on object [",
						target,
						"] using value [",
						obj3,
						"]"
					}), ex4.InnerException);
				}
			}
		}

		// Token: 0x06000323 RID: 803 RVA: 0x0000A3D8 File Offset: 0x000093D8
		private bool HasAttributesOrElements(XmlElement element)
		{
			foreach (object obj in element.ChildNodes)
			{
				XmlNode xmlNode = (XmlNode)obj;
				if (xmlNode.NodeType == XmlNodeType.Attribute || xmlNode.NodeType == XmlNodeType.Element)
				{
					return true;
				}
			}
			return false;
		}

		// Token: 0x06000324 RID: 804 RVA: 0x0000A444 File Offset: 0x00009444
		private static bool IsTypeConstructible(Type type)
		{
			if (type.IsClass && !type.IsAbstract)
			{
				ConstructorInfo constructor = type.GetConstructor(new Type[0]);
				if (constructor != null && !constructor.IsAbstract && !constructor.IsPrivate)
				{
					return true;
				}
			}
			return false;
		}

		// Token: 0x06000325 RID: 805 RVA: 0x0000A484 File Offset: 0x00009484
		private MethodInfo FindMethodInfo(Type targetType, string name)
		{
			string strB = "Add" + name;
			MethodInfo[] methods = targetType.GetMethods(BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);
			foreach (MethodInfo methodInfo in methods)
			{
				if (!methodInfo.IsStatic && (string.Compare(methodInfo.Name, name, true, CultureInfo.InvariantCulture) == 0 || string.Compare(methodInfo.Name, strB, true, CultureInfo.InvariantCulture) == 0))
				{
					ParameterInfo[] parameters = methodInfo.GetParameters();
					if (parameters.Length == 1)
					{
						return methodInfo;
					}
				}
			}
			return null;
		}

		// Token: 0x06000326 RID: 806 RVA: 0x0000A50C File Offset: 0x0000950C
		protected object ConvertStringTo(Type type, string value)
		{
			if (typeof(Level) == type)
			{
				Level level = this.m_hierarchy.LevelMap[value];
				if (level == null)
				{
					LogLog.Error("XmlHierarchyConfigurator: Unknown Level Specified [" + value + "]");
				}
				return level;
			}
			return OptionConverter.ConvertStringTo(type, value);
		}

		// Token: 0x06000327 RID: 807 RVA: 0x0000A560 File Offset: 0x00009560
		protected object CreateObjectFromXml(XmlElement element, Type defaultTargetType, Type typeConstraint)
		{
			Type type = null;
			string attribute = element.GetAttribute("type");
			if (attribute == null || attribute.Length == 0)
			{
				if (defaultTargetType == null)
				{
					LogLog.Error("XmlHierarchyConfigurator: Object type not specified. Cannot create object of type [" + typeConstraint.FullName + "]. Missing Value or Type.");
					return null;
				}
				type = defaultTargetType;
			}
			else
			{
				try
				{
					type = SystemInfo.GetTypeFromString(attribute, true, true);
				}
				catch (Exception exception)
				{
					LogLog.Error("XmlHierarchyConfigurator: Failed to find type [" + attribute + "]", exception);
					return null;
				}
			}
			bool flag = false;
			if (typeConstraint != null && !typeConstraint.IsAssignableFrom(type))
			{
				if (!OptionConverter.CanConvertTypeTo(type, typeConstraint))
				{
					LogLog.Error(string.Concat(new string[]
					{
						"XmlHierarchyConfigurator: Object type [",
						type.FullName,
						"] is not assignable to type [",
						typeConstraint.FullName,
						"]. There are no acceptable type conversions."
					}));
					return null;
				}
				flag = true;
			}
			object obj = null;
			try
			{
				obj = Activator.CreateInstance(type);
			}
			catch (Exception ex)
			{
				LogLog.Error("XmlHierarchyConfigurator: Failed to construct object of type [" + type.FullName + "] Exception: " + ex.ToString());
			}
			foreach (object obj2 in element.ChildNodes)
			{
				XmlNode xmlNode = (XmlNode)obj2;
				if (xmlNode.NodeType == XmlNodeType.Element)
				{
					this.SetParameter((XmlElement)xmlNode, obj);
				}
			}
			IOptionHandler optionHandler = obj as IOptionHandler;
			if (optionHandler != null)
			{
				optionHandler.ActivateOptions();
			}
			if (flag)
			{
				return OptionConverter.ConvertTypeTo(obj, typeConstraint);
			}
			return obj;
		}

		// Token: 0x040000F0 RID: 240
		private const string CONFIGURATION_TAG = "log4net";

		// Token: 0x040000F1 RID: 241
		private const string RENDERER_TAG = "renderer";

		// Token: 0x040000F2 RID: 242
		private const string APPENDER_TAG = "appender";

		// Token: 0x040000F3 RID: 243
		private const string APPENDER_REF_TAG = "appender-ref";

		// Token: 0x040000F4 RID: 244
		private const string PARAM_TAG = "param";

		// Token: 0x040000F5 RID: 245
		private const string CATEGORY_TAG = "category";

		// Token: 0x040000F6 RID: 246
		private const string PRIORITY_TAG = "priority";

		// Token: 0x040000F7 RID: 247
		private const string LOGGER_TAG = "logger";

		// Token: 0x040000F8 RID: 248
		private const string NAME_ATTR = "name";

		// Token: 0x040000F9 RID: 249
		private const string TYPE_ATTR = "type";

		// Token: 0x040000FA RID: 250
		private const string VALUE_ATTR = "value";

		// Token: 0x040000FB RID: 251
		private const string ROOT_TAG = "root";

		// Token: 0x040000FC RID: 252
		private const string LEVEL_TAG = "level";

		// Token: 0x040000FD RID: 253
		private const string REF_ATTR = "ref";

		// Token: 0x040000FE RID: 254
		private const string ADDITIVITY_ATTR = "additivity";

		// Token: 0x040000FF RID: 255
		private const string THRESHOLD_ATTR = "threshold";

		// Token: 0x04000100 RID: 256
		private const string CONFIG_DEBUG_ATTR = "configDebug";

		// Token: 0x04000101 RID: 257
		private const string INTERNAL_DEBUG_ATTR = "debug";

		// Token: 0x04000102 RID: 258
		private const string CONFIG_UPDATE_MODE_ATTR = "update";

		// Token: 0x04000103 RID: 259
		private const string RENDERING_TYPE_ATTR = "renderingClass";

		// Token: 0x04000104 RID: 260
		private const string RENDERED_TYPE_ATTR = "renderedClass";

		// Token: 0x04000105 RID: 261
		private const string INHERITED = "inherited";

		// Token: 0x04000106 RID: 262
		private Hashtable m_appenderBag;

		// Token: 0x04000107 RID: 263
		private readonly Hierarchy m_hierarchy;

		// Token: 0x02000074 RID: 116
		private enum ConfigUpdateMode
		{
			// Token: 0x04000109 RID: 265
			Merge,
			// Token: 0x0400010A RID: 266
			Overwrite
		}
	}
}
