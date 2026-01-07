using System;
using System.Collections;
using System.Configuration;
using System.Globalization;
using System.IO;
using System.Reflection;
using System.Resources;
using System.Security;
using System.Security.Permissions;
using System.Web;
using CrystalDecisions.Shared;

namespace CrystalDecisions.Web.Services
{
	// Token: 0x0200004B RID: 75
	internal class WebServicesSys
	{
		// Token: 0x060004E3 RID: 1251 RVA: 0x0001C810 File Offset: 0x0001B810
		static WebServicesSys()
		{
			WebServicesSys.resourcesTable = new Hashtable();
			FileIOPermission fileIOPermission = new FileIOPermission(PermissionState.Unrestricted);
			fileIOPermission.Assert();
			WebServicesSys.RESOURCE_FILE_NAME = typeof(WebServicesSys).Assembly.GetName().Name;
			WebServicesSys.writerLock = new object();
		}

		// Token: 0x060004E4 RID: 1252 RVA: 0x0001C879 File Offset: 0x0001B879
		private WebServicesSys()
		{
			this.resources = new ResourceManager("CrystalDecisions.Web.Services.WebServicesSys", base.GetType().Module.Assembly);
		}

		// Token: 0x060004E5 RID: 1253 RVA: 0x0001C8A4 File Offset: 0x0001B8A4
		private static WebServicesSys GetLoader()
		{
			if (WebServicesSys.loader == null)
			{
				lock (WebServicesSys.writerLock)
				{
					if (WebServicesSys.loader == null)
					{
						WebServicesSys.loader = new WebServicesSys();
					}
				}
			}
			return WebServicesSys.loader;
		}

		// Token: 0x060004E6 RID: 1254 RVA: 0x0001C914 File Offset: 0x0001B914
		[DummyPermission(SecurityAction.Demand)]
		private static ResourceManager getResourceManager(CultureInfo keyInfo)
		{
			ResourceManager resourceManager = null;
			if (WebServicesSys.resourcesTable.Contains(keyInfo))
			{
				resourceManager = (ResourceManager)WebServicesSys.resourcesTable[keyInfo];
			}
			else
			{
				string name = keyInfo.Name;
				string name2 = keyInfo.Parent.Name;
				bool flag = !keyInfo.IsNeutralCulture;
				FileIOPermission fileIOPermission = new FileIOPermission(PermissionState.Unrestricted);
				fileIOPermission.Assert();
				string baseDirectory = AppDomain.CurrentDomain.BaseDirectory;
				CodeAccessPermission.RevertAssert();
				ArrayList arrayList = new ArrayList();
				if (baseDirectory != null)
				{
					if (HttpContext.Current != null)
					{
						string path = Path.Combine(baseDirectory, "bin");
						arrayList.Add(Path.Combine(path, name));
						if (flag)
						{
							arrayList.Add(Path.Combine(path, name2));
						}
					}
					else
					{
						arrayList.Add(Path.Combine(baseDirectory, name));
						if (flag)
						{
							arrayList.Add(Path.Combine(baseDirectory, name2));
						}
					}
				}
				if (WebServicesSys.globalResourcePath != null)
				{
					arrayList.Add(Path.Combine(WebServicesSys.globalResourcePath, name));
					if (flag)
					{
						arrayList.Add(Path.Combine(WebServicesSys.globalResourcePath, name2));
					}
				}
				foreach (object obj in arrayList)
				{
					string path2 = (string)obj;
					resourceManager = WebServicesSys.loadResource(WebServicesSys.RESOURCE_FILE_NAME, path2);
					if (resourceManager != null)
					{
						break;
					}
				}
			}
			if (resourceManager == null)
			{
				WebServicesSys webServicesSys = WebServicesSys.GetLoader();
				if (webServicesSys != null)
				{
					resourceManager = webServicesSys.resources;
				}
				lock (WebServicesSys.writerLock)
				{
					if (!WebServicesSys.resourcesTable.Contains(keyInfo))
					{
						WebServicesSys.resourcesTable.Add(keyInfo, resourceManager);
					}
					else
					{
						resourceManager = (ResourceManager)WebServicesSys.resourcesTable[keyInfo];
					}
				}
			}
			else if (!WebServicesSys.resourcesTable.Contains(keyInfo))
			{
				lock (WebServicesSys.writerLock)
				{
					if (!WebServicesSys.resourcesTable.Contains(keyInfo))
					{
						WebServicesSys.resourcesTable.Add(keyInfo, resourceManager);
					}
					else
					{
						resourceManager = (ResourceManager)WebServicesSys.resourcesTable[keyInfo];
					}
				}
			}
			return resourceManager;
		}

		// Token: 0x060004E7 RID: 1255 RVA: 0x0001CBCC File Offset: 0x0001BBCC
		[DummyPermission(SecurityAction.Demand)]
		private static ResourceManager loadResource(string className, string path)
		{
			ResourceManager result = null;
			try
			{
				string text = Path.Combine(path, className + ".custom_resources.dll");
				FileIOPermission fileIOPermission = new FileIOPermission(FileIOPermissionAccess.Read, text);
				fileIOPermission.Assert();
				if (File.Exists(text))
				{
					Assembly assembly = Assembly.LoadFrom(text);
					result = new ResourceManager(className, assembly);
				}
				CodeAccessPermission.RevertAssert();
			}
			catch
			{
				result = null;
			}
			return result;
		}

		// Token: 0x060004E8 RID: 1256 RVA: 0x0001CC48 File Offset: 0x0001BC48
		public static string GetString(string name, params object[] args)
		{
			return WebServicesSys.GetString(SharedUtils.GetClientCulture(), name, args);
		}

		// Token: 0x060004E9 RID: 1257 RVA: 0x0001CC68 File Offset: 0x0001BC68
		public static string GetString(CultureInfo culture, string name, params object[] args)
		{
			string text = (string)WebServicesSys.getResourceValue(name, culture);
			string result;
			if (args != null && args.Length > 0)
			{
				result = string.Format(text, args);
			}
			else
			{
				result = text;
			}
			return result;
		}

		// Token: 0x060004EA RID: 1258 RVA: 0x0001CCA8 File Offset: 0x0001BCA8
		public static string GetString(string name)
		{
			return WebServicesSys.GetString(SharedUtils.GetClientCulture(), name);
		}

		// Token: 0x060004EB RID: 1259 RVA: 0x0001CCC8 File Offset: 0x0001BCC8
		public static string GetString(CultureInfo culture, string name)
		{
			string result = "";
			object resourceValue = WebServicesSys.getResourceValue(name, culture);
			if (resourceValue is string)
			{
				result = (string)resourceValue;
			}
			return result;
		}

		// Token: 0x060004EC RID: 1260 RVA: 0x0001CD04 File Offset: 0x0001BD04
		public static bool GetBoolean(string name)
		{
			return WebServicesSys.GetBoolean(SharedUtils.GetClientCulture(), name);
		}

		// Token: 0x060004ED RID: 1261 RVA: 0x0001CD24 File Offset: 0x0001BD24
		public static bool GetBoolean(CultureInfo culture, string name)
		{
			bool result = false;
			object resourceValue = WebServicesSys.getResourceValue(name, culture);
			if (resourceValue is bool)
			{
				result = (bool)resourceValue;
			}
			return result;
		}

		// Token: 0x060004EE RID: 1262 RVA: 0x0001CD5C File Offset: 0x0001BD5C
		public static char GetChar(string name)
		{
			return WebServicesSys.GetChar(SharedUtils.GetClientCulture(), name);
		}

		// Token: 0x060004EF RID: 1263 RVA: 0x0001CD7C File Offset: 0x0001BD7C
		public static char GetChar(CultureInfo culture, string name)
		{
			char result = '\0';
			object resourceValue = WebServicesSys.getResourceValue(name, culture);
			if (resourceValue is char)
			{
				result = (char)resourceValue;
			}
			return result;
		}

		// Token: 0x060004F0 RID: 1264 RVA: 0x0001CDB4 File Offset: 0x0001BDB4
		public static byte GetByte(string name)
		{
			return WebServicesSys.GetByte(SharedUtils.GetClientCulture(), name);
		}

		// Token: 0x060004F1 RID: 1265 RVA: 0x0001CDD4 File Offset: 0x0001BDD4
		public static byte GetByte(CultureInfo culture, string name)
		{
			byte result = 0;
			object resourceValue = WebServicesSys.getResourceValue(name, culture);
			if (resourceValue is byte)
			{
				result = (byte)resourceValue;
			}
			return result;
		}

		// Token: 0x060004F2 RID: 1266 RVA: 0x0001CE0C File Offset: 0x0001BE0C
		public static short GetShort(string name)
		{
			return WebServicesSys.GetShort(SharedUtils.GetClientCulture(), name);
		}

		// Token: 0x060004F3 RID: 1267 RVA: 0x0001CE2C File Offset: 0x0001BE2C
		public static short GetShort(CultureInfo culture, string name)
		{
			short result = 0;
			object resourceValue = WebServicesSys.getResourceValue(name, culture);
			if (resourceValue is short)
			{
				result = (short)resourceValue;
			}
			return result;
		}

		// Token: 0x060004F4 RID: 1268 RVA: 0x0001CE64 File Offset: 0x0001BE64
		public static int GetInt(string name)
		{
			return WebServicesSys.GetInt(SharedUtils.GetClientCulture(), name);
		}

		// Token: 0x060004F5 RID: 1269 RVA: 0x0001CE84 File Offset: 0x0001BE84
		public static int GetInt(CultureInfo culture, string name)
		{
			int result = 0;
			object resourceValue = WebServicesSys.getResourceValue(name, culture);
			if (resourceValue is int)
			{
				result = (int)resourceValue;
			}
			return result;
		}

		// Token: 0x060004F6 RID: 1270 RVA: 0x0001CEBC File Offset: 0x0001BEBC
		public static long GetLong(string name)
		{
			return WebServicesSys.GetLong(SharedUtils.GetClientCulture(), name);
		}

		// Token: 0x060004F7 RID: 1271 RVA: 0x0001CEDC File Offset: 0x0001BEDC
		public static long GetLong(CultureInfo culture, string name)
		{
			long result = 0L;
			object resourceValue = WebServicesSys.getResourceValue(name, culture);
			if (resourceValue is long)
			{
				result = (long)resourceValue;
			}
			return result;
		}

		// Token: 0x060004F8 RID: 1272 RVA: 0x0001CF14 File Offset: 0x0001BF14
		public static float GetFloat(string name)
		{
			return WebServicesSys.GetFloat(SharedUtils.GetClientCulture(), name);
		}

		// Token: 0x060004F9 RID: 1273 RVA: 0x0001CF34 File Offset: 0x0001BF34
		public static float GetFloat(CultureInfo culture, string name)
		{
			float result = 0f;
			object resourceValue = WebServicesSys.getResourceValue(name, culture);
			if (resourceValue is float)
			{
				result = (float)resourceValue;
			}
			return result;
		}

		// Token: 0x060004FA RID: 1274 RVA: 0x0001CF70 File Offset: 0x0001BF70
		public static double GetDouble(string name)
		{
			return WebServicesSys.GetDouble(SharedUtils.GetClientCulture(), name);
		}

		// Token: 0x060004FB RID: 1275 RVA: 0x0001CF90 File Offset: 0x0001BF90
		public static double GetDouble(CultureInfo culture, string name)
		{
			double result = 0.0;
			object resourceValue = WebServicesSys.getResourceValue(name, culture);
			if (resourceValue is double)
			{
				result = (double)resourceValue;
			}
			return result;
		}

		// Token: 0x060004FC RID: 1276 RVA: 0x0001CFD0 File Offset: 0x0001BFD0
		public static object GetObject(string name)
		{
			return WebServicesSys.GetObject(SharedUtils.GetClientCulture(), name);
		}

		// Token: 0x060004FD RID: 1277 RVA: 0x0001CFF0 File Offset: 0x0001BFF0
		public static object GetObject(CultureInfo culture, string name)
		{
			return WebServicesSys.getResourceValue(name, culture);
		}

		// Token: 0x060004FE RID: 1278 RVA: 0x0001D00C File Offset: 0x0001C00C
		private static object getResourceValue(string name, CultureInfo culture)
		{
			ResourceManager resourceManager = WebServicesSys.getResourceManager(culture);
			object @object = resourceManager.GetObject(name, culture);
			if (@object == null)
			{
				WebServicesSys webServicesSys = WebServicesSys.GetLoader();
				if (webServicesSys != null)
				{
					ResourceManager resourceManager2 = webServicesSys.resources;
					@object = resourceManager2.GetObject(name, culture);
				}
			}
			return @object;
		}

		// Token: 0x04000299 RID: 665
		internal const string IDS_ERR_CANNOT_CREATE_REPORTSOURCE = "IDS_ERR_CANNOT_CREATE_REPORTSOURCE";

		// Token: 0x0400029A RID: 666
		internal const string IDS_ERR_DIRECTORY_NOT_FOUND = "IDS_ERR_DIRECTORY_NOT_FOUND";

		// Token: 0x0400029B RID: 667
		private static WebServicesSys loader = null;

		// Token: 0x0400029C RID: 668
		private ResourceManager resources;

		// Token: 0x0400029D RID: 669
		private static Hashtable resourcesTable;

		// Token: 0x0400029E RID: 670
		private static string globalResourcePath = ConfigurationManager.AppSettings["globalResourcePath"];

		// Token: 0x0400029F RID: 671
		private static string RESOURCE_FILE_NAME;

		// Token: 0x040002A0 RID: 672
		private static object writerLock;
	}
}
