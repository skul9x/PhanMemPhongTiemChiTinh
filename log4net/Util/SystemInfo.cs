using System;
using System.Collections;
using System.Collections.Specialized;
using System.Configuration;
using System.Globalization;
using System.IO;
using System.Net;
using System.Net.Sockets;
using System.Reflection;
using System.Security;

namespace log4net.Util
{
	// Token: 0x020000F3 RID: 243
	public sealed class SystemInfo
	{
		// Token: 0x060006E7 RID: 1767 RVA: 0x00014D68 File Offset: 0x00013D68
		private SystemInfo()
		{
		}

		// Token: 0x060006E8 RID: 1768 RVA: 0x00014D70 File Offset: 0x00013D70
		static SystemInfo()
		{
			string text = "(null)";
			string text2 = "NOT AVAILABLE";
			string appSetting = SystemInfo.GetAppSetting("log4net.NullText");
			if (appSetting != null && appSetting.Length > 0)
			{
				LogLog.Debug("SystemInfo: Initializing NullText value to [" + appSetting + "].");
				text = appSetting;
			}
			string appSetting2 = SystemInfo.GetAppSetting("log4net.NotAvailableText");
			if (appSetting2 != null && appSetting2.Length > 0)
			{
				LogLog.Debug("SystemInfo: Initializing NotAvailableText value to [" + appSetting2 + "].");
				text2 = appSetting2;
			}
			SystemInfo.s_notAvailableText = text2;
			SystemInfo.s_nullText = text;
		}

		// Token: 0x17000179 RID: 377
		// (get) Token: 0x060006E9 RID: 1769 RVA: 0x00014E06 File Offset: 0x00013E06
		public static string NewLine
		{
			get
			{
				return Environment.NewLine;
			}
		}

		// Token: 0x1700017A RID: 378
		// (get) Token: 0x060006EA RID: 1770 RVA: 0x00014E0D File Offset: 0x00013E0D
		public static string ApplicationBaseDirectory
		{
			get
			{
				return AppDomain.CurrentDomain.BaseDirectory;
			}
		}

		// Token: 0x1700017B RID: 379
		// (get) Token: 0x060006EB RID: 1771 RVA: 0x00014E19 File Offset: 0x00013E19
		public static string ConfigurationFileLocation
		{
			get
			{
				return AppDomain.CurrentDomain.SetupInformation.ConfigurationFile;
			}
		}

		// Token: 0x1700017C RID: 380
		// (get) Token: 0x060006EC RID: 1772 RVA: 0x00014E2A File Offset: 0x00013E2A
		public static string EntryAssemblyLocation
		{
			get
			{
				return Assembly.GetEntryAssembly().Location;
			}
		}

		// Token: 0x1700017D RID: 381
		// (get) Token: 0x060006ED RID: 1773 RVA: 0x00014E36 File Offset: 0x00013E36
		public static int CurrentThreadId
		{
			get
			{
				return AppDomain.GetCurrentThreadId();
			}
		}

		// Token: 0x1700017E RID: 382
		// (get) Token: 0x060006EE RID: 1774 RVA: 0x00014E40 File Offset: 0x00013E40
		public static string HostName
		{
			get
			{
				if (SystemInfo.s_hostName == null)
				{
					try
					{
						SystemInfo.s_hostName = Dns.GetHostName();
					}
					catch (SocketException)
					{
					}
					catch (SecurityException)
					{
					}
					if (SystemInfo.s_hostName != null)
					{
						if (SystemInfo.s_hostName.Length != 0)
						{
							goto IL_3E;
						}
					}
					try
					{
						SystemInfo.s_hostName = Environment.MachineName;
					}
					catch (InvalidOperationException)
					{
					}
					catch (SecurityException)
					{
					}
					IL_3E:
					if (SystemInfo.s_hostName == null || SystemInfo.s_hostName.Length == 0)
					{
						SystemInfo.s_hostName = SystemInfo.s_notAvailableText;
					}
				}
				return SystemInfo.s_hostName;
			}
		}

		// Token: 0x1700017F RID: 383
		// (get) Token: 0x060006EF RID: 1775 RVA: 0x00014EE4 File Offset: 0x00013EE4
		public static string ApplicationFriendlyName
		{
			get
			{
				if (SystemInfo.s_appFriendlyName == null)
				{
					try
					{
						SystemInfo.s_appFriendlyName = AppDomain.CurrentDomain.FriendlyName;
					}
					catch (SecurityException)
					{
						LogLog.Debug("SystemInfo: Security exception while trying to get current domain friendly name. Error Ignored.");
					}
					if (SystemInfo.s_appFriendlyName != null)
					{
						if (SystemInfo.s_appFriendlyName.Length != 0)
						{
							goto IL_4E;
						}
					}
					try
					{
						string entryAssemblyLocation = SystemInfo.EntryAssemblyLocation;
						SystemInfo.s_appFriendlyName = Path.GetFileName(entryAssemblyLocation);
					}
					catch (SecurityException)
					{
					}
					IL_4E:
					if (SystemInfo.s_appFriendlyName == null || SystemInfo.s_appFriendlyName.Length == 0)
					{
						SystemInfo.s_appFriendlyName = SystemInfo.s_notAvailableText;
					}
				}
				return SystemInfo.s_appFriendlyName;
			}
		}

		// Token: 0x17000180 RID: 384
		// (get) Token: 0x060006F0 RID: 1776 RVA: 0x00014F80 File Offset: 0x00013F80
		public static DateTime ProcessStartTime
		{
			get
			{
				return SystemInfo.s_processStartTime;
			}
		}

		// Token: 0x17000181 RID: 385
		// (get) Token: 0x060006F1 RID: 1777 RVA: 0x00014F87 File Offset: 0x00013F87
		// (set) Token: 0x060006F2 RID: 1778 RVA: 0x00014F8E File Offset: 0x00013F8E
		public static string NullText
		{
			get
			{
				return SystemInfo.s_nullText;
			}
			set
			{
				SystemInfo.s_nullText = value;
			}
		}

		// Token: 0x17000182 RID: 386
		// (get) Token: 0x060006F3 RID: 1779 RVA: 0x00014F96 File Offset: 0x00013F96
		// (set) Token: 0x060006F4 RID: 1780 RVA: 0x00014F9D File Offset: 0x00013F9D
		public static string NotAvailableText
		{
			get
			{
				return SystemInfo.s_notAvailableText;
			}
			set
			{
				SystemInfo.s_notAvailableText = value;
			}
		}

		// Token: 0x060006F5 RID: 1781 RVA: 0x00014FA8 File Offset: 0x00013FA8
		public static string AssemblyLocationInfo(Assembly myAssembly)
		{
			if (myAssembly.GlobalAssemblyCache)
			{
				return "Global Assembly Cache";
			}
			string result;
			try
			{
				result = myAssembly.Location;
			}
			catch (SecurityException)
			{
				result = "Location Permission Denied";
			}
			return result;
		}

		// Token: 0x060006F6 RID: 1782 RVA: 0x00014FE8 File Offset: 0x00013FE8
		public static string AssemblyQualifiedName(Type type)
		{
			return type.FullName + ", " + type.Assembly.FullName;
		}

		// Token: 0x060006F7 RID: 1783 RVA: 0x00015008 File Offset: 0x00014008
		public static string AssemblyShortName(Assembly myAssembly)
		{
			string text = myAssembly.FullName;
			int num = text.IndexOf(',');
			if (num > 0)
			{
				text = text.Substring(0, num);
			}
			return text.Trim();
		}

		// Token: 0x060006F8 RID: 1784 RVA: 0x00015038 File Offset: 0x00014038
		public static string AssemblyFileName(Assembly myAssembly)
		{
			return Path.GetFileName(myAssembly.Location);
		}

		// Token: 0x060006F9 RID: 1785 RVA: 0x00015045 File Offset: 0x00014045
		public static Type GetTypeFromString(Type relativeType, string typeName, bool throwOnError, bool ignoreCase)
		{
			return SystemInfo.GetTypeFromString(relativeType.Assembly, typeName, throwOnError, ignoreCase);
		}

		// Token: 0x060006FA RID: 1786 RVA: 0x00015055 File Offset: 0x00014055
		public static Type GetTypeFromString(string typeName, bool throwOnError, bool ignoreCase)
		{
			return SystemInfo.GetTypeFromString(Assembly.GetCallingAssembly(), typeName, throwOnError, ignoreCase);
		}

		// Token: 0x060006FB RID: 1787 RVA: 0x00015064 File Offset: 0x00014064
		public static Type GetTypeFromString(Assembly relativeAssembly, string typeName, bool throwOnError, bool ignoreCase)
		{
			if (typeName.IndexOf(',') != -1)
			{
				return Type.GetType(typeName, throwOnError, ignoreCase);
			}
			Type type = relativeAssembly.GetType(typeName, false, ignoreCase);
			if (type != null)
			{
				return type;
			}
			Assembly[] array = null;
			try
			{
				array = AppDomain.CurrentDomain.GetAssemblies();
			}
			catch (SecurityException)
			{
			}
			if (array != null)
			{
				foreach (Assembly assembly in array)
				{
					type = assembly.GetType(typeName, false, ignoreCase);
					if (type != null)
					{
						LogLog.Debug(string.Concat(new string[]
						{
							"SystemInfo: Loaded type [",
							typeName,
							"] from assembly [",
							assembly.FullName,
							"] by searching loaded assemblies."
						}));
						return type;
					}
				}
			}
			if (throwOnError)
			{
				throw new TypeLoadException(string.Concat(new string[]
				{
					"Could not load type [",
					typeName,
					"]. Tried assembly [",
					relativeAssembly.FullName,
					"] and all loaded assemblies"
				}));
			}
			return null;
		}

		// Token: 0x060006FC RID: 1788 RVA: 0x0001516C File Offset: 0x0001416C
		public static Guid NewGuid()
		{
			return Guid.NewGuid();
		}

		// Token: 0x060006FD RID: 1789 RVA: 0x00015173 File Offset: 0x00014173
		public static ArgumentOutOfRangeException CreateArgumentOutOfRangeException(string parameterName, object actualValue, string message)
		{
			return new ArgumentOutOfRangeException(parameterName, actualValue, message);
		}

		// Token: 0x060006FE RID: 1790 RVA: 0x00015180 File Offset: 0x00014180
		public static bool TryParse(string s, out int val)
		{
			val = 0;
			try
			{
				double value;
				if (double.TryParse(s, NumberStyles.Integer, CultureInfo.InvariantCulture, out value))
				{
					val = Convert.ToInt32(value);
					return true;
				}
			}
			catch
			{
			}
			return false;
		}

		// Token: 0x060006FF RID: 1791 RVA: 0x000151C4 File Offset: 0x000141C4
		public static bool TryParse(string s, out long val)
		{
			val = 0L;
			try
			{
				double value;
				if (double.TryParse(s, NumberStyles.Integer, CultureInfo.InvariantCulture, out value))
				{
					val = Convert.ToInt64(value);
					return true;
				}
			}
			catch
			{
			}
			return false;
		}

		// Token: 0x06000700 RID: 1792 RVA: 0x0001520C File Offset: 0x0001420C
		public static string GetAppSetting(string key)
		{
			try
			{
				return ConfigurationSettings.AppSettings[key];
			}
			catch (Exception exception)
			{
				LogLog.Error("DefaultRepositorySelector: Exception while reading ConfigurationSettings. Check your .config file is well formed XML.", exception);
			}
			return null;
		}

		// Token: 0x06000701 RID: 1793 RVA: 0x00015248 File Offset: 0x00014248
		public static string ConvertToFullPath(string path)
		{
			if (path == null)
			{
				throw new ArgumentNullException("path");
			}
			string text = "";
			try
			{
				string applicationBaseDirectory = SystemInfo.ApplicationBaseDirectory;
				if (applicationBaseDirectory != null)
				{
					Uri uri = new Uri(applicationBaseDirectory);
					if (uri.IsFile)
					{
						text = uri.LocalPath;
					}
				}
			}
			catch
			{
			}
			if (text != null && text.Length > 0)
			{
				return Path.GetFullPath(Path.Combine(text, path));
			}
			return Path.GetFullPath(path);
		}

		// Token: 0x06000702 RID: 1794 RVA: 0x000152BC File Offset: 0x000142BC
		public static Hashtable CreateCaseInsensitiveHashtable()
		{
			return CollectionsUtil.CreateCaseInsensitiveHashtable();
		}

		// Token: 0x04000276 RID: 630
		private const string DEFAULT_NULL_TEXT = "(null)";

		// Token: 0x04000277 RID: 631
		private const string DEFAULT_NOT_AVAILABLE_TEXT = "NOT AVAILABLE";

		// Token: 0x04000278 RID: 632
		public static readonly Type[] EmptyTypes = new Type[0];

		// Token: 0x04000279 RID: 633
		private static string s_hostName;

		// Token: 0x0400027A RID: 634
		private static string s_appFriendlyName;

		// Token: 0x0400027B RID: 635
		private static string s_nullText;

		// Token: 0x0400027C RID: 636
		private static string s_notAvailableText;

		// Token: 0x0400027D RID: 637
		private static DateTime s_processStartTime = DateTime.Now;
	}
}
