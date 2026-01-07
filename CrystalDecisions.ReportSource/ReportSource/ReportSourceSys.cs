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

namespace CrystalDecisions.ReportSource
{
	// Token: 0x02000010 RID: 16
	internal class ReportSourceSys
	{
		// Token: 0x06000086 RID: 134 RVA: 0x00004A0C File Offset: 0x00003A0C
		static ReportSourceSys()
		{
			ReportSourceSys.resourcesTable = new Hashtable();
			FileIOPermission fileIOPermission = new FileIOPermission(PermissionState.Unrestricted);
			fileIOPermission.Assert();
			ReportSourceSys.RESOURCE_FILE_NAME = typeof(ReportSourceSys).Assembly.GetName().Name;
			ReportSourceSys.writerLock = new object();
		}

		// Token: 0x06000087 RID: 135 RVA: 0x00004A75 File Offset: 0x00003A75
		private ReportSourceSys()
		{
			this.resources = new ResourceManager("CrystalDecisions.ReportSource.ReportSourceSys", base.GetType().Module.Assembly);
		}

		// Token: 0x06000088 RID: 136 RVA: 0x00004AA0 File Offset: 0x00003AA0
		private static ReportSourceSys GetLoader()
		{
			if (ReportSourceSys.loader == null)
			{
				lock (ReportSourceSys.writerLock)
				{
					if (ReportSourceSys.loader == null)
					{
						ReportSourceSys.loader = new ReportSourceSys();
					}
				}
			}
			return ReportSourceSys.loader;
		}

		// Token: 0x06000089 RID: 137 RVA: 0x00004B10 File Offset: 0x00003B10
		[DummyPermission(SecurityAction.Demand)]
		private static ResourceManager getResourceManager(CultureInfo keyInfo)
		{
			ResourceManager resourceManager = null;
			if (ReportSourceSys.resourcesTable.Contains(keyInfo))
			{
				resourceManager = (ResourceManager)ReportSourceSys.resourcesTable[keyInfo];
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
				if (ReportSourceSys.globalResourcePath != null)
				{
					arrayList.Add(Path.Combine(ReportSourceSys.globalResourcePath, name));
					if (flag)
					{
						arrayList.Add(Path.Combine(ReportSourceSys.globalResourcePath, name2));
					}
				}
				foreach (object obj in arrayList)
				{
					string path2 = (string)obj;
					resourceManager = ReportSourceSys.loadResource(ReportSourceSys.RESOURCE_FILE_NAME, path2);
					if (resourceManager != null)
					{
						break;
					}
				}
			}
			if (resourceManager == null)
			{
				ReportSourceSys reportSourceSys = ReportSourceSys.GetLoader();
				if (reportSourceSys != null)
				{
					resourceManager = reportSourceSys.resources;
				}
				lock (ReportSourceSys.writerLock)
				{
					if (!ReportSourceSys.resourcesTable.Contains(keyInfo))
					{
						ReportSourceSys.resourcesTable.Add(keyInfo, resourceManager);
					}
					else
					{
						resourceManager = (ResourceManager)ReportSourceSys.resourcesTable[keyInfo];
					}
				}
			}
			else if (!ReportSourceSys.resourcesTable.Contains(keyInfo))
			{
				lock (ReportSourceSys.writerLock)
				{
					if (!ReportSourceSys.resourcesTable.Contains(keyInfo))
					{
						ReportSourceSys.resourcesTable.Add(keyInfo, resourceManager);
					}
					else
					{
						resourceManager = (ResourceManager)ReportSourceSys.resourcesTable[keyInfo];
					}
				}
			}
			return resourceManager;
		}

		// Token: 0x0600008A RID: 138 RVA: 0x00004DC8 File Offset: 0x00003DC8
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

		// Token: 0x0600008B RID: 139 RVA: 0x00004E44 File Offset: 0x00003E44
		public static string GetString(string name, params object[] args)
		{
			return ReportSourceSys.GetString(SharedUtils.GetClientCulture(), name, args);
		}

		// Token: 0x0600008C RID: 140 RVA: 0x00004E64 File Offset: 0x00003E64
		public static string GetString(CultureInfo culture, string name, params object[] args)
		{
			string text = (string)ReportSourceSys.getResourceValue(name, culture);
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

		// Token: 0x0600008D RID: 141 RVA: 0x00004EA4 File Offset: 0x00003EA4
		public static string GetString(string name)
		{
			return ReportSourceSys.GetString(SharedUtils.GetClientCulture(), name);
		}

		// Token: 0x0600008E RID: 142 RVA: 0x00004EC4 File Offset: 0x00003EC4
		public static string GetString(CultureInfo culture, string name)
		{
			string result = "";
			object resourceValue = ReportSourceSys.getResourceValue(name, culture);
			if (resourceValue is string)
			{
				result = (string)resourceValue;
			}
			return result;
		}

		// Token: 0x0600008F RID: 143 RVA: 0x00004F00 File Offset: 0x00003F00
		public static bool GetBoolean(string name)
		{
			return ReportSourceSys.GetBoolean(SharedUtils.GetClientCulture(), name);
		}

		// Token: 0x06000090 RID: 144 RVA: 0x00004F20 File Offset: 0x00003F20
		public static bool GetBoolean(CultureInfo culture, string name)
		{
			bool result = false;
			object resourceValue = ReportSourceSys.getResourceValue(name, culture);
			if (resourceValue is bool)
			{
				result = (bool)resourceValue;
			}
			return result;
		}

		// Token: 0x06000091 RID: 145 RVA: 0x00004F58 File Offset: 0x00003F58
		public static char GetChar(string name)
		{
			return ReportSourceSys.GetChar(SharedUtils.GetClientCulture(), name);
		}

		// Token: 0x06000092 RID: 146 RVA: 0x00004F78 File Offset: 0x00003F78
		public static char GetChar(CultureInfo culture, string name)
		{
			char result = '\0';
			object resourceValue = ReportSourceSys.getResourceValue(name, culture);
			if (resourceValue is char)
			{
				result = (char)resourceValue;
			}
			return result;
		}

		// Token: 0x06000093 RID: 147 RVA: 0x00004FB0 File Offset: 0x00003FB0
		public static byte GetByte(string name)
		{
			return ReportSourceSys.GetByte(SharedUtils.GetClientCulture(), name);
		}

		// Token: 0x06000094 RID: 148 RVA: 0x00004FD0 File Offset: 0x00003FD0
		public static byte GetByte(CultureInfo culture, string name)
		{
			byte result = 0;
			object resourceValue = ReportSourceSys.getResourceValue(name, culture);
			if (resourceValue is byte)
			{
				result = (byte)resourceValue;
			}
			return result;
		}

		// Token: 0x06000095 RID: 149 RVA: 0x00005008 File Offset: 0x00004008
		public static short GetShort(string name)
		{
			return ReportSourceSys.GetShort(SharedUtils.GetClientCulture(), name);
		}

		// Token: 0x06000096 RID: 150 RVA: 0x00005028 File Offset: 0x00004028
		public static short GetShort(CultureInfo culture, string name)
		{
			short result = 0;
			object resourceValue = ReportSourceSys.getResourceValue(name, culture);
			if (resourceValue is short)
			{
				result = (short)resourceValue;
			}
			return result;
		}

		// Token: 0x06000097 RID: 151 RVA: 0x00005060 File Offset: 0x00004060
		public static int GetInt(string name)
		{
			return ReportSourceSys.GetInt(SharedUtils.GetClientCulture(), name);
		}

		// Token: 0x06000098 RID: 152 RVA: 0x00005080 File Offset: 0x00004080
		public static int GetInt(CultureInfo culture, string name)
		{
			int result = 0;
			object resourceValue = ReportSourceSys.getResourceValue(name, culture);
			if (resourceValue is int)
			{
				result = (int)resourceValue;
			}
			return result;
		}

		// Token: 0x06000099 RID: 153 RVA: 0x000050B8 File Offset: 0x000040B8
		public static long GetLong(string name)
		{
			return ReportSourceSys.GetLong(SharedUtils.GetClientCulture(), name);
		}

		// Token: 0x0600009A RID: 154 RVA: 0x000050D8 File Offset: 0x000040D8
		public static long GetLong(CultureInfo culture, string name)
		{
			long result = 0L;
			object resourceValue = ReportSourceSys.getResourceValue(name, culture);
			if (resourceValue is long)
			{
				result = (long)resourceValue;
			}
			return result;
		}

		// Token: 0x0600009B RID: 155 RVA: 0x00005110 File Offset: 0x00004110
		public static float GetFloat(string name)
		{
			return ReportSourceSys.GetFloat(SharedUtils.GetClientCulture(), name);
		}

		// Token: 0x0600009C RID: 156 RVA: 0x00005130 File Offset: 0x00004130
		public static float GetFloat(CultureInfo culture, string name)
		{
			float result = 0f;
			object resourceValue = ReportSourceSys.getResourceValue(name, culture);
			if (resourceValue is float)
			{
				result = (float)resourceValue;
			}
			return result;
		}

		// Token: 0x0600009D RID: 157 RVA: 0x0000516C File Offset: 0x0000416C
		public static double GetDouble(string name)
		{
			return ReportSourceSys.GetDouble(SharedUtils.GetClientCulture(), name);
		}

		// Token: 0x0600009E RID: 158 RVA: 0x0000518C File Offset: 0x0000418C
		public static double GetDouble(CultureInfo culture, string name)
		{
			double result = 0.0;
			object resourceValue = ReportSourceSys.getResourceValue(name, culture);
			if (resourceValue is double)
			{
				result = (double)resourceValue;
			}
			return result;
		}

		// Token: 0x0600009F RID: 159 RVA: 0x000051CC File Offset: 0x000041CC
		public static object GetObject(string name)
		{
			return ReportSourceSys.GetObject(SharedUtils.GetClientCulture(), name);
		}

		// Token: 0x060000A0 RID: 160 RVA: 0x000051EC File Offset: 0x000041EC
		public static object GetObject(CultureInfo culture, string name)
		{
			return ReportSourceSys.getResourceValue(name, culture);
		}

		// Token: 0x060000A1 RID: 161 RVA: 0x00005208 File Offset: 0x00004208
		private static object getResourceValue(string name, CultureInfo culture)
		{
			ResourceManager resourceManager = ReportSourceSys.getResourceManager(culture);
			object @object = resourceManager.GetObject(name, culture);
			if (@object == null)
			{
				ReportSourceSys reportSourceSys = ReportSourceSys.GetLoader();
				if (reportSourceSys != null)
				{
					ResourceManager resourceManager2 = reportSourceSys.resources;
					@object = resourceManager2.GetObject(name, culture);
				}
			}
			return @object;
		}

		// Token: 0x04000019 RID: 25
		internal const string IDS_ENTRPT_APSSERVER = "IDS_ENTRPT_APSSERVER";

		// Token: 0x0400001A RID: 26
		internal const string IDS_ENTRPT_USERNAME = "IDS_ENTRPT_USERNAME";

		// Token: 0x0400001B RID: 27
		internal const string IDS_ENTRPT_PASSWORD = "IDS_ENTRPT_PASSWORD";

		// Token: 0x0400001C RID: 28
		internal const string IDS_ENTRPT_AUTHTYPE = "IDS_ENTRPT_AUTHTYPE";

		// Token: 0x0400001D RID: 29
		internal const string IDS_ENTRPT_LOGONINFO = "IDS_ENTRPT_LOGONINFO";

		// Token: 0x0400001E RID: 30
		internal const string IDS_ENTRPT_DOCUMENTURI = "IDS_ENTRPT_DOCUMENTURI";

		// Token: 0x0400001F RID: 31
		internal const string IDS_ENTRPT_RPTAPPSERVER = "IDS_ENTRPT_RPTAPPSERVER";

		// Token: 0x04000020 RID: 32
		internal const string IDS_ENTRPT_ENTSESSION = "IDS_ENTRPT_ENTSESSION";

		// Token: 0x04000021 RID: 33
		internal const string IDS_CATEGORY_REPORT = "IDS_CATEGORY_REPORT";

		// Token: 0x04000022 RID: 34
		internal const string ID_NONE = "ID_NONE";

		// Token: 0x04000023 RID: 35
		internal const string ID_BROWSE = "ID_BROWSE";

		// Token: 0x04000024 RID: 36
		internal const string ID_CREATE_NEW_REPORT_INSTANCE = "ID_CREATE_NEW_REPORT_INSTANCE";

		// Token: 0x04000025 RID: 37
		internal const string ID_USE_EXISTING_INSTANCE = "ID_USE_EXISTING_INSTANCE";

		// Token: 0x04000026 RID: 38
		internal const string ID_OPEN_REPORT_DIALOG_TITLE = "ID_OPEN_REPORT_DIALOG_TITLE";

		// Token: 0x04000027 RID: 39
		internal const string ID_OPEN_REPORT_DIALOG_FILTER = "ID_OPEN_REPORT_DIALOG_FILTER";

		// Token: 0x04000028 RID: 40
		internal const string ID_EDIT_REPORT_SOURCE = "ID_EDIT_REPORT_SOURCE";

		// Token: 0x04000029 RID: 41
		internal const string ID_ENTER_REPORT_SOURCE = "ID_ENTER_REPORT_SOURCE";

		// Token: 0x0400002A RID: 42
		internal const string ID_EDIT = "ID_EDIT";

		// Token: 0x0400002B RID: 43
		internal const string ID_CANCEL = "ID_CANCEL";

		// Token: 0x0400002C RID: 44
		internal const string ID_OK = "ID_OK";

		// Token: 0x0400002D RID: 45
		internal const string IDS_EXCEPTION_INVALID_REPORTSOURCE = "IDS_EXCEPTION_INVALID_REPORTSOURCE";

		// Token: 0x0400002E RID: 46
		internal const string IDS_EXCEPTION_INVALID_REPORTFILE = "IDS_EXCEPTION_INVALID_REPORTFILE";

		// Token: 0x0400002F RID: 47
		internal const string IDS_EXCEPTION_CREATEREPORT_RETURNED_NULL = "IDS_EXCEPTION_CREATEREPORT_RETURNED_NULL";

		// Token: 0x04000030 RID: 48
		internal const string IDS_EXCEPTION_NO_REPORT_FILENAME = "IDS_EXCEPTION_NO_REPORT_FILENAME";

		// Token: 0x04000031 RID: 49
		internal const string IDS_EXCEPTION_ENTERPRISELOGONFAILED = "IDS_EXCEPTION_ENTERPRISELOGONFAILED";

		// Token: 0x04000032 RID: 50
		internal const string IDS_EXCEPTION_XMLSERIALIZATIONFAILED = "IDS_EXCEPTION_XMLSERIALIZATIONFAILED";

		// Token: 0x04000033 RID: 51
		internal const string IDS_ERROR_INVALIDREPORTNAME = "IDS_ERROR_INVALIDREPORTNAME";

		// Token: 0x04000034 RID: 52
		internal const string IDS_ERROR_DESERIALIZATIONFAILED = "IDS_ERROR_DESERIALIZATIONFAILED";

		// Token: 0x04000035 RID: 53
		private static ReportSourceSys loader = null;

		// Token: 0x04000036 RID: 54
		private ResourceManager resources;

		// Token: 0x04000037 RID: 55
		private static Hashtable resourcesTable;

		// Token: 0x04000038 RID: 56
		private static string globalResourcePath = ConfigurationManager.AppSettings["globalResourcePath"];

		// Token: 0x04000039 RID: 57
		private static string RESOURCE_FILE_NAME;

		// Token: 0x0400003A RID: 58
		private static object writerLock;
	}
}
