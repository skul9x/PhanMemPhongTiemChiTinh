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

namespace CrystalDecisions.VSDesigner
{
	// Token: 0x02000006 RID: 6
	internal class VSShellSys
	{
		// Token: 0x0600000F RID: 15 RVA: 0x00002590 File Offset: 0x00001590
		static VSShellSys()
		{
			VSShellSys.resourcesTable = new Hashtable();
			FileIOPermission fileIOPermission = new FileIOPermission(PermissionState.Unrestricted);
			fileIOPermission.Assert();
			VSShellSys.RESOURCE_FILE_NAME = typeof(VSShellSys).Assembly.GetName().Name;
			VSShellSys.writerLock = new object();
		}

		// Token: 0x06000010 RID: 16 RVA: 0x000025F9 File Offset: 0x000015F9
		private VSShellSys()
		{
			this.resources = new ResourceManager("CrystalDecisions.VSDesigner.VSShellSys", base.GetType().Module.Assembly);
		}

		// Token: 0x06000011 RID: 17 RVA: 0x00002624 File Offset: 0x00001624
		private static VSShellSys GetLoader()
		{
			if (VSShellSys.loader == null)
			{
				lock (VSShellSys.writerLock)
				{
					if (VSShellSys.loader == null)
					{
						VSShellSys.loader = new VSShellSys();
					}
				}
			}
			return VSShellSys.loader;
		}

		// Token: 0x06000012 RID: 18 RVA: 0x00002694 File Offset: 0x00001694
		[DummyPermission(SecurityAction.Demand)]
		private static ResourceManager getResourceManager(CultureInfo keyInfo)
		{
			ResourceManager resourceManager = null;
			if (VSShellSys.resourcesTable.Contains(keyInfo))
			{
				resourceManager = (ResourceManager)VSShellSys.resourcesTable[keyInfo];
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
				if (VSShellSys.globalResourcePath != null)
				{
					arrayList.Add(Path.Combine(VSShellSys.globalResourcePath, name));
					if (flag)
					{
						arrayList.Add(Path.Combine(VSShellSys.globalResourcePath, name2));
					}
				}
				foreach (object obj in arrayList)
				{
					string path2 = (string)obj;
					resourceManager = VSShellSys.loadResource(VSShellSys.RESOURCE_FILE_NAME, path2);
					if (resourceManager != null)
					{
						break;
					}
				}
			}
			if (resourceManager == null)
			{
				VSShellSys vsshellSys = VSShellSys.GetLoader();
				if (vsshellSys != null)
				{
					resourceManager = vsshellSys.resources;
				}
				lock (VSShellSys.writerLock)
				{
					if (!VSShellSys.resourcesTable.Contains(keyInfo))
					{
						VSShellSys.resourcesTable.Add(keyInfo, resourceManager);
					}
					else
					{
						resourceManager = (ResourceManager)VSShellSys.resourcesTable[keyInfo];
					}
				}
			}
			else if (!VSShellSys.resourcesTable.Contains(keyInfo))
			{
				lock (VSShellSys.writerLock)
				{
					if (!VSShellSys.resourcesTable.Contains(keyInfo))
					{
						VSShellSys.resourcesTable.Add(keyInfo, resourceManager);
					}
					else
					{
						resourceManager = (ResourceManager)VSShellSys.resourcesTable[keyInfo];
					}
				}
			}
			return resourceManager;
		}

		// Token: 0x06000013 RID: 19 RVA: 0x0000294C File Offset: 0x0000194C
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

		// Token: 0x06000014 RID: 20 RVA: 0x000029C8 File Offset: 0x000019C8
		public static string GetString(string name, params object[] args)
		{
			return VSShellSys.GetString(SharedUtils.GetClientCultureForDesign(), name, args);
		}

		// Token: 0x06000015 RID: 21 RVA: 0x000029E8 File Offset: 0x000019E8
		public static string GetString(CultureInfo culture, string name, params object[] args)
		{
			string text = (string)VSShellSys.getResourceValue(name, culture);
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

		// Token: 0x06000016 RID: 22 RVA: 0x00002A28 File Offset: 0x00001A28
		public static string GetString(string name)
		{
			return VSShellSys.GetString(SharedUtils.GetClientCultureForDesign(), name);
		}

		// Token: 0x06000017 RID: 23 RVA: 0x00002A48 File Offset: 0x00001A48
		public static string GetString(CultureInfo culture, string name)
		{
			string result = "";
			object resourceValue = VSShellSys.getResourceValue(name, culture);
			if (resourceValue is string)
			{
				result = (string)resourceValue;
			}
			return result;
		}

		// Token: 0x06000018 RID: 24 RVA: 0x00002A84 File Offset: 0x00001A84
		public static bool GetBoolean(string name)
		{
			return VSShellSys.GetBoolean(SharedUtils.GetClientCultureForDesign(), name);
		}

		// Token: 0x06000019 RID: 25 RVA: 0x00002AA4 File Offset: 0x00001AA4
		public static bool GetBoolean(CultureInfo culture, string name)
		{
			bool result = false;
			object resourceValue = VSShellSys.getResourceValue(name, culture);
			if (resourceValue is bool)
			{
				result = (bool)resourceValue;
			}
			return result;
		}

		// Token: 0x0600001A RID: 26 RVA: 0x00002ADC File Offset: 0x00001ADC
		public static char GetChar(string name)
		{
			return VSShellSys.GetChar(SharedUtils.GetClientCultureForDesign(), name);
		}

		// Token: 0x0600001B RID: 27 RVA: 0x00002AFC File Offset: 0x00001AFC
		public static char GetChar(CultureInfo culture, string name)
		{
			char result = '\0';
			object resourceValue = VSShellSys.getResourceValue(name, culture);
			if (resourceValue is char)
			{
				result = (char)resourceValue;
			}
			return result;
		}

		// Token: 0x0600001C RID: 28 RVA: 0x00002B34 File Offset: 0x00001B34
		public static byte GetByte(string name)
		{
			return VSShellSys.GetByte(SharedUtils.GetClientCultureForDesign(), name);
		}

		// Token: 0x0600001D RID: 29 RVA: 0x00002B54 File Offset: 0x00001B54
		public static byte GetByte(CultureInfo culture, string name)
		{
			byte result = 0;
			object resourceValue = VSShellSys.getResourceValue(name, culture);
			if (resourceValue is byte)
			{
				result = (byte)resourceValue;
			}
			return result;
		}

		// Token: 0x0600001E RID: 30 RVA: 0x00002B8C File Offset: 0x00001B8C
		public static short GetShort(string name)
		{
			return VSShellSys.GetShort(SharedUtils.GetClientCultureForDesign(), name);
		}

		// Token: 0x0600001F RID: 31 RVA: 0x00002BAC File Offset: 0x00001BAC
		public static short GetShort(CultureInfo culture, string name)
		{
			short result = 0;
			object resourceValue = VSShellSys.getResourceValue(name, culture);
			if (resourceValue is short)
			{
				result = (short)resourceValue;
			}
			return result;
		}

		// Token: 0x06000020 RID: 32 RVA: 0x00002BE4 File Offset: 0x00001BE4
		public static int GetInt(string name)
		{
			return VSShellSys.GetInt(SharedUtils.GetClientCultureForDesign(), name);
		}

		// Token: 0x06000021 RID: 33 RVA: 0x00002C04 File Offset: 0x00001C04
		public static int GetInt(CultureInfo culture, string name)
		{
			int result = 0;
			object resourceValue = VSShellSys.getResourceValue(name, culture);
			if (resourceValue is int)
			{
				result = (int)resourceValue;
			}
			return result;
		}

		// Token: 0x06000022 RID: 34 RVA: 0x00002C3C File Offset: 0x00001C3C
		public static long GetLong(string name)
		{
			return VSShellSys.GetLong(SharedUtils.GetClientCultureForDesign(), name);
		}

		// Token: 0x06000023 RID: 35 RVA: 0x00002C5C File Offset: 0x00001C5C
		public static long GetLong(CultureInfo culture, string name)
		{
			long result = 0L;
			object resourceValue = VSShellSys.getResourceValue(name, culture);
			if (resourceValue is long)
			{
				result = (long)resourceValue;
			}
			return result;
		}

		// Token: 0x06000024 RID: 36 RVA: 0x00002C94 File Offset: 0x00001C94
		public static float GetFloat(string name)
		{
			return VSShellSys.GetFloat(SharedUtils.GetClientCultureForDesign(), name);
		}

		// Token: 0x06000025 RID: 37 RVA: 0x00002CB4 File Offset: 0x00001CB4
		public static float GetFloat(CultureInfo culture, string name)
		{
			float result = 0f;
			object resourceValue = VSShellSys.getResourceValue(name, culture);
			if (resourceValue is float)
			{
				result = (float)resourceValue;
			}
			return result;
		}

		// Token: 0x06000026 RID: 38 RVA: 0x00002CF0 File Offset: 0x00001CF0
		public static double GetDouble(string name)
		{
			return VSShellSys.GetDouble(SharedUtils.GetClientCultureForDesign(), name);
		}

		// Token: 0x06000027 RID: 39 RVA: 0x00002D10 File Offset: 0x00001D10
		public static double GetDouble(CultureInfo culture, string name)
		{
			double result = 0.0;
			object resourceValue = VSShellSys.getResourceValue(name, culture);
			if (resourceValue is double)
			{
				result = (double)resourceValue;
			}
			return result;
		}

		// Token: 0x06000028 RID: 40 RVA: 0x00002D50 File Offset: 0x00001D50
		public static object GetObject(string name)
		{
			return VSShellSys.GetObject(SharedUtils.GetClientCultureForDesign(), name);
		}

		// Token: 0x06000029 RID: 41 RVA: 0x00002D70 File Offset: 0x00001D70
		public static object GetObject(CultureInfo culture, string name)
		{
			return VSShellSys.getResourceValue(name, culture);
		}

		// Token: 0x0600002A RID: 42 RVA: 0x00002D8C File Offset: 0x00001D8C
		private static object getResourceValue(string name, CultureInfo culture)
		{
			ResourceManager resourceManager = VSShellSys.getResourceManager(culture);
			object @object = resourceManager.GetObject(name, culture);
			if (@object == null)
			{
				VSShellSys vsshellSys = VSShellSys.GetLoader();
				if (vsshellSys != null)
				{
					ResourceManager resourceManager2 = vsshellSys.resources;
					@object = resourceManager2.GetObject(name, culture);
				}
			}
			return @object;
		}

		// Token: 0x0400000A RID: 10
		internal const string IDS_TOOLBOX_WEBFORMS = "IDS_TOOLBOX_WEBFORMS";

		// Token: 0x0400000B RID: 11
		internal const string IDS_TOOLBOX_MOBILE_WEBFORMS = "IDS_TOOLBOX_MOBILE_WEBFORMS";

		// Token: 0x0400000C RID: 12
		internal const string IDS_TOOLBOX_WINFORMS = "IDS_TOOLBOX_WINFORMS";

		// Token: 0x0400000D RID: 13
		internal const string IDS_TOOLBOX_COMPONENTS = "IDS_TOOLBOX_COMPONENTS";

		// Token: 0x0400000E RID: 14
		internal const string IDS_TOOLBOX_CRYSTALREPORTS = "IDS_TOOLBOX_CRYSTALREPORTS";

		// Token: 0x0400000F RID: 15
		internal const string IDS_SERVEREXPLORER_ROOT = "IDS_SERVEREXPLORER_ROOT";

		// Token: 0x04000010 RID: 16
		internal const string IDS_SERVEREXPLORER_CRYSTALENTERPRISE = "IDS_SERVEREXPLORER_CRYSTALENTERPRISE";

		// Token: 0x04000011 RID: 17
		internal const string IDS_SERVEREXPLORER_CRYSTALENTERPRISE_WEBSERVICE = "IDS_SERVEREXPLORER_CRYSTALENTERPRISE_WEBSERVICE";

		// Token: 0x04000012 RID: 18
		internal const string IDS_SERVEREXPLORER_SERVERFILES = "IDS_SERVEREXPLORER_SERVERFILES";

		// Token: 0x04000013 RID: 19
		internal const string IDS_SERVEREXPLORER_REPORTDATA = "IDS_SERVEREXPLORER_REPORTDATA";

		// Token: 0x04000014 RID: 20
		internal const string IDS_SERVEREXPLORER_ROOT_WHIDBEY = "IDS_SERVEREXPLORER_ROOT_WHIDBEY";

		// Token: 0x04000015 RID: 21
		internal const string IDS_SERVEREXPLORER_SERVERFILES_WHIDBEY = "IDS_SERVEREXPLORER_SERVERFILES_WHIDBEY";

		// Token: 0x04000016 RID: 22
		internal const string IDS_SERVEREXPLORER_RAS_PORTSETTING_MENU = "IDS_SERVEREXPLORER_RAS_PORTSETTING_MENU";

		// Token: 0x04000017 RID: 23
		internal const string IDS_SERVEREXPLORER_RAS_PORTSETTINGDLG_TITLE = "IDS_SERVEREXPLORER_RAS_PORTSETTINGDLG_TITLE";

		// Token: 0x04000018 RID: 24
		internal const string IDS_SERVEREXPLORER_RAS_PORTSETTINGDLG_PORT = "IDS_SERVEREXPLORER_RAS_PORTSETTINGDLG_PORT";

		// Token: 0x04000019 RID: 25
		internal const string IDS_SERVEREXPLORER_RAS_PORTSETTINGDLG_ERROR_TITLE = "IDS_SERVEREXPLORER_RAS_PORTSETTINGDLG_ERROR_TITLE";

		// Token: 0x0400001A RID: 26
		internal const string IDS_SERVEREXPLORER_RAS_PORTSETTINGDLG_ERROR = "IDS_SERVEREXPLORER_RAS_PORTSETTINGDLG_ERROR";

		// Token: 0x0400001B RID: 27
		internal const string IDS_SERVEREXPLORER_CRYSTALENTERPRISE_LOGIN = "IDS_SERVEREXPLORER_CRYSTALENTERPRISE_LOGIN";

		// Token: 0x0400001C RID: 28
		internal const string IDS_SERVEREXPLORER_CRYSTALENTERPRISE_FIRSTBATCH = "IDS_SERVEREXPLORER_CRYSTALENTERPRISE_FIRSTBATCH";

		// Token: 0x0400001D RID: 29
		internal const string IDS_SERVEREXPLORER_CRYSTALENTERPRISE_PREVIOUSBATCH = "IDS_SERVEREXPLORER_CRYSTALENTERPRISE_PREVIOUSBATCH";

		// Token: 0x0400001E RID: 30
		internal const string IDS_SERVEREXPLORER_CRYSTALENTERPRISE_NEXTBATCH = "IDS_SERVEREXPLORER_CRYSTALENTERPRISE_NEXTBATCH";

		// Token: 0x0400001F RID: 31
		internal const string IDS_SERVEREXPLORER_CRYSTALENTERPRISE_LASTBATCH = "IDS_SERVEREXPLORER_CRYSTALENTERPRISE_LASTBATCH";

		// Token: 0x04000020 RID: 32
		internal const string IDS_SERVEREXPLORER_CRYSTALENTERPRISE_FIND = "IDS_SERVEREXPLORER_CRYSTALENTERPRISE_FIND";

		// Token: 0x04000021 RID: 33
		internal const string IDS_SERVEREXPLORER_CRYSTALENTERPRISE_COPYOBJCUID = "IDS_SERVEREXPLORER_CRYSTALENTERPRISE_COPYOBJCUID";

		// Token: 0x04000022 RID: 34
		internal const string IDS_SERVEREXPLORER_FINDDLG_TITLE = "IDS_SERVEREXPLORER_FINDDLG_TITLE";

		// Token: 0x04000023 RID: 35
		internal const string IDS_SERVEREXPLORER_FINDDLG_FINDTEXT_LABEL = "IDS_SERVEREXPLORER_FINDDLG_FINDTEXT_LABEL";

		// Token: 0x04000024 RID: 36
		internal const string IDS_SERVEREXPLORER_CE_LOGINDLG_LOGIN = "IDS_SERVEREXPLORER_CE_LOGINDLG_LOGIN";

		// Token: 0x04000025 RID: 37
		internal const string IDS_SERVEREXPLORER_CE_LOGINDLG_AUTH = "IDS_SERVEREXPLORER_CE_LOGINDLG_AUTH";

		// Token: 0x04000026 RID: 38
		internal const string IDS_SERVEREXPLORER_CE_LOGINDLG_USERNAME = "IDS_SERVEREXPLORER_CE_LOGINDLG_USERNAME";

		// Token: 0x04000027 RID: 39
		internal const string IDS_SERVEREXPLORER_CE_LOGINDLG_PASSWD = "IDS_SERVEREXPLORER_CE_LOGINDLG_PASSWD";

		// Token: 0x04000028 RID: 40
		internal const string IDS_SERVEREXPLORER_CE_LOGINDLG_APS = "IDS_SERVEREXPLORER_CE_LOGINDLG_APS";

		// Token: 0x04000029 RID: 41
		internal const string IDS_SERVEREXPLORER_CE_LOGINDLG_WCS = "IDS_SERVEREXPLORER_CE_LOGINDLG_WCS";

		// Token: 0x0400002A RID: 42
		internal const string IDS_SERVEREXPLORER_CE_LOGINDLG_OK = "IDS_SERVEREXPLORER_CE_LOGINDLG_OK";

		// Token: 0x0400002B RID: 43
		internal const string IDS_SERVEREXPLORER_CE_LOGINDLG_CANCEL = "IDS_SERVEREXPLORER_CE_LOGINDLG_CANCEL";

		// Token: 0x0400002C RID: 44
		internal const string IDS_SERVEREXPLORER_NO_NEXT_BATCH = "IDS_SERVEREXPLORER_NO_NEXT_BATCH";

		// Token: 0x0400002D RID: 45
		internal const string IDS_SERVEREXPLORER_NO_PREVIOUS_BATCH = "IDS_SERVEREXPLORER_NO_PREVIOUS_BATCH";

		// Token: 0x0400002E RID: 46
		internal const string IDS_SERVEREXPLORER_COULD_NOT_FIND_REPORT_MANAGER = "IDS_SERVEREXPLORER_COULD_NOT_FIND_REPORT_MANAGER";

		// Token: 0x0400002F RID: 47
		internal const string IDS_SERVEREXPLORER_CE_LOGON_FAILED = "IDS_SERVEREXPLORER_CE_LOGON_FAILED";

		// Token: 0x04000030 RID: 48
		internal const string IDS_SERVEREXPLORER_NODE_TYPE_FAILED = "IDS_SERVEREXPLORER_NODE_TYPE_FAILED";

		// Token: 0x04000031 RID: 49
		internal const string IDS_SERVEREXPLORER_NODE_CREATION_FAILED = "IDS_SERVEREXPLORER_NODE_CREATION_FAILED";

		// Token: 0x04000032 RID: 50
		internal const string IDS_SERVEREXPLORER_CHECKFORASPNET2 = "IDS_SERVEREXPLORER_CHECKFORASPNET2";

		// Token: 0x04000033 RID: 51
		internal const string IDS_SERVEREXPLORER_INSTANCE_FORMAT = "IDS_SERVEREXPLORER_INSTANCE_FORMAT";

		// Token: 0x04000034 RID: 52
		internal const string IDS_SERVEREXPLORER_FAILED_TO_QUERY_UNPATCHED_CE_FOR_INSTANCES = "IDS_SERVEREXPLORER_FAILED_TO_QUERY_UNPATCHED_CE_FOR_INSTANCES";

		// Token: 0x04000035 RID: 53
		internal const string IDS_INSTANCE_STATUS_ACTIVE = "IDS_INSTANCE_STATUS_ACTIVE";

		// Token: 0x04000036 RID: 54
		internal const string IDS_INSTANCE_STATUS_COMPLETE = "IDS_INSTANCE_STATUS_COMPLETE";

		// Token: 0x04000037 RID: 55
		internal const string IDS_INSTANCE_STATUS_FAILED = "IDS_INSTANCE_STATUS_FAILED";

		// Token: 0x04000038 RID: 56
		internal const string IDS_INSTANCE_STATUS_LOADED = "IDS_INSTANCE_STATUS_LOADED";

		// Token: 0x04000039 RID: 57
		internal const string IDS_INSTANCE_STATUS_LOADING = "IDS_INSTANCE_STATUS_LOADING";

		// Token: 0x0400003A RID: 58
		internal const string IDS_INSTANCE_STATUS_NOTRESPONDING = "IDS_INSTANCE_STATUS_NOTRESPONDING";

		// Token: 0x0400003B RID: 59
		internal const string IDS_INSTANCE_STATUS_ONHOLD = "IDS_INSTANCE_STATUS_ONHOLD";

		// Token: 0x0400003C RID: 60
		internal const string IDS_INSTANCE_STATUS_PAUSED = "IDS_INSTANCE_STATUS_PAUSED";

		// Token: 0x0400003D RID: 61
		internal const string IDS_INSTANCE_STATUS_SCHEDULED = "IDS_INSTANCE_STATUS_SCHEDULED";

		// Token: 0x0400003E RID: 62
		internal const string IDS_INSTANCE_STATUS_ERROR = "IDS_INSTANCE_STATUS_ERROR";

		// Token: 0x0400003F RID: 63
		internal const string IDS_INSTANCE_STATUS_QUEUED = "IDS_INSTANCE_STATUS_QUEUED";

		// Token: 0x04000040 RID: 64
		internal const string IDS_INSTANCE_STATUS_RUNTODAY = "IDS_INSTANCE_STATUS_RUNTODAY";

		// Token: 0x04000041 RID: 65
		internal const string IDS_INSTANCE_STATUS_TERMINATED = "IDS_INSTANCE_STATUS_TERMINATED";

		// Token: 0x04000042 RID: 66
		internal const string IDS_INSTANCE_STATUS_TERMINATING = "IDS_INSTANCE_STATUS_TERMINATING";

		// Token: 0x04000043 RID: 67
		internal const string IDS_TASK_CREATE_REPORTSOURCE_TEXT = "IDS_TASK_CREATE_REPORTSOURCE_TEXT";

		// Token: 0x04000044 RID: 68
		internal const string IDS_TASK_CREATE_REPORTSOURCE_DESCRIPTION = "IDS_TASK_CREATE_REPORTSOURCE_DESCRIPTION";

		// Token: 0x04000045 RID: 69
		internal const string IDS_TASK_BROWSE_REPORTSOURCE_TEXT = "IDS_TASK_BROWSE_REPORTSOURCE_TEXT";

		// Token: 0x04000046 RID: 70
		internal const string IDS_TASK_BROWSE_REPORTSOURCE_DESCRIPTION = "IDS_TASK_BROWSE_REPORTSOURCE_DESCRIPTION";

		// Token: 0x04000047 RID: 71
		internal const string IDS_TASK_CLEAR_REPORTSOURCE_TEXT = "IDS_TASK_CLEAR_REPORTSOURCE_TEXT";

		// Token: 0x04000048 RID: 72
		internal const string IDS_TASK_CLEAR_REPORTSOURCE_DESCRIPTION = "IDS_TASK_CLEAR_REPORTSOURCE_DESCRIPTION";

		// Token: 0x04000049 RID: 73
		internal const string IDS_TASK_CONVERT_TO_REPORT_TEXT = "IDS_TASK_CONVERT_TO_REPORT_TEXT";

		// Token: 0x0400004A RID: 74
		internal const string IDS_TASK_CONVERT_TO_REPORT_DESCRIPTION = "IDS_TASK_CONVERT_TO_REPORT_DESCRIPTION";

		// Token: 0x0400004B RID: 75
		internal const string IDS_TASK_EDIT_REPORTSOURCE_TEXT = "IDS_TASK_EDIT_REPORTSOURCE_TEXT";

		// Token: 0x0400004C RID: 76
		internal const string IDS_TASK_EDIT_REPORTSOURCE_DESCRIPTION = "IDS_TASK_EDIT_REPORTSOURCE_DESCRIPTION";

		// Token: 0x0400004D RID: 77
		internal const string IDS_INVALIDREPORTFILENAME = "IDS_INVALIDREPORTFILENAME";

		// Token: 0x0400004E RID: 78
		internal const string IDS_INVALIDREPORTFILENAME_TITLE = "IDS_INVALIDREPORTFILENAME_TITLE";

		// Token: 0x0400004F RID: 79
		internal const string IDS_CHOOSEREPORT_DIALOG_TITLE = "IDS_CHOOSEREPORT_DIALOG_TITLE";

		// Token: 0x04000050 RID: 80
		internal const string IDS_EDIT_REPORTSOURCE_TITLE = "IDS_EDIT_REPORTSOURCE_TITLE";

		// Token: 0x04000051 RID: 81
		internal const string IDS_CANNOT_EDIT_REPORTSOURCE = "IDS_CANNOT_EDIT_REPORTSOURCE";

		// Token: 0x04000052 RID: 82
		internal const string IDS_CONFIGURE_REPORT_DATA_SOURCE = "IDS_CONFIGURE_REPORT_DATA_SOURCE";

		// Token: 0x04000053 RID: 83
		internal const string IDS_CONNECT_REPORT_DATA_SOURCE = "IDS_CONNECT_REPORT_DATA_SOURCE";

		// Token: 0x04000054 RID: 84
		internal const string IDS_TOGGLE_GROUP_TREE = "IDS_TOGGLE_GROUP_TREE";

		// Token: 0x04000055 RID: 85
		internal const string IDS_TOGGLE_TOOLBAR = "IDS_TOGGLE_TOOLBAR";

		// Token: 0x04000056 RID: 86
		internal const string IDS_TOGGLE_REPORTVIEW = "IDS_TOGGLE_REPORTVIEW";

		// Token: 0x04000057 RID: 87
		internal const string IDS_TOGGLE_SEPARATE_PAGES = "IDS_TOGGLE_SEPARATE_PAGES";

		// Token: 0x04000058 RID: 88
		internal const string IDS_TOGGLE_BEST_FIT_PAGE = "IDS_TOGGLE_BEST_FIT_PAGE";

		// Token: 0x04000059 RID: 89
		internal const string IDS_EDIT_REPORT = "IDS_EDIT_REPORT";

		// Token: 0x0400005A RID: 90
		internal const string IDS_CANNOT_FIND_REPORT = "IDS_CANNOT_FIND_REPORT";

		// Token: 0x0400005B RID: 91
		internal const string IDS_REPORT_SOURCE_NOT_SET = "IDS_REPORT_SOURCE_NOT_SET";

		// Token: 0x0400005C RID: 92
		internal const string IDS_EDITREPORT_ERROR_MSGBOX_TITLE = "IDS_EDITREPORT_ERROR_MSGBOX_TITLE";

		// Token: 0x0400005D RID: 93
		internal const string IDS_REPORTSOURCEPICKER_TITLE = "IDS_REPORTSOURCEPICKER_TITLE";

		// Token: 0x0400005E RID: 94
		internal const string IDS_BROWSE_REPORT = "IDS_BROWSE_REPORT";

		// Token: 0x0400005F RID: 95
		internal const string IDS_NEW_REPORT = "IDS_NEW_REPORT";

		// Token: 0x04000060 RID: 96
		internal const string IDS_NEW_REPORT_DATA_SOURCE = "IDS_NEW_REPORT_DATA_SOURCE";

		// Token: 0x04000061 RID: 97
		internal const string IDS_TITLE_STRING_FORMAT = "IDS_TITLE_STRING_FORMAT";

		// Token: 0x04000062 RID: 98
		internal const string IDS_DUPLICATE_ID = "IDS_DUPLICATE_ID";

		// Token: 0x04000063 RID: 99
		internal const string IDS_OPEN_REPORT_DIALOG_TITLE = "IDS_OPEN_REPORT_DIALOG_TITLE";

		// Token: 0x04000064 RID: 100
		internal const string IDS_OPEN_REPORT_DIALOG_FILTER = "IDS_OPEN_REPORT_DIALOG_FILTER";

		// Token: 0x04000065 RID: 101
		internal const string IDS_CREATE_REPORT_SOURCE_LABEL_DIALOG_DESCRIPTION = "IDS_CREATE_REPORT_SOURCE_LABEL_DIALOG_DESCRIPTION";

		// Token: 0x04000066 RID: 102
		internal const string IDS_CREATE_REPORT_SOURCE_LABEL_HEADER = "IDS_CREATE_REPORT_SOURCE_LABEL_HEADER";

		// Token: 0x04000067 RID: 103
		internal const string IDS_CREATE_REPORT_SOURCE_LABEL_REPORT_DATASOURCENAME = "IDS_CREATE_REPORT_SOURCE_LABEL_REPORT_DATASOURCENAME";

		// Token: 0x04000068 RID: 104
		internal const string IDS_CREATE_REPORT_SOURCE_LABEL_REPORT_FILE_NAME = "IDS_CREATE_REPORT_SOURCE_LABEL_REPORT_FILE_NAME";

		// Token: 0x04000069 RID: 105
		internal const string IDS_NEW_REPORT_NAME_DIALOG_TITLE = "IDS_NEW_REPORT_NAME_DIALOG_TITLE";

		// Token: 0x0400006A RID: 106
		internal const string IDS_NEW_REPORT_NAME_DIALOG_DESCR = "IDS_NEW_REPORT_NAME_DIALOG_DESCR";

		// Token: 0x0400006B RID: 107
		internal const string IDS_NEW_REPORT_NAME_DIALOG_INVALID_REPORTSOURCE_DESCRIPTION = "IDS_NEW_REPORT_NAME_DIALOG_INVALID_REPORTSOURCE_DESCRIPTION";

		// Token: 0x0400006C RID: 108
		internal const string IDS_NEW_REPORT_NAME_DIALOG_INVALID_REPORTSOURCE = "IDS_NEW_REPORT_NAME_DIALOG_INVALID_REPORTSOURCE";

		// Token: 0x0400006D RID: 109
		internal const string IDS_ADD_TO_PROJECT = "IDS_ADD_TO_PROJECT";

		// Token: 0x0400006E RID: 110
		internal const string IDS_USE_REPORTDOCUMENT = "IDS_USE_REPORTDOCUMENT";

		// Token: 0x0400006F RID: 111
		internal const string IDS_SPECIFY_CRYSTAL_REPORT = "IDS_SPECIFY_CRYSTAL_REPORT";

		// Token: 0x04000070 RID: 112
		internal const string IDS_CONFIGURE_REPORTSOURCE_DIALOG_TITLE = "IDS_CONFIGURE_REPORTSOURCE_DIALOG_TITLE";

		// Token: 0x04000071 RID: 113
		internal const string IDS_CONFIGURE_REPORTSOURCE_DESCR = "IDS_CONFIGURE_REPORTSOURCE_DESCR";

		// Token: 0x04000072 RID: 114
		internal const string ID_NEW_REPORTSOURCE = "ID_NEW_REPORTSOURCE";

		// Token: 0x04000073 RID: 115
		internal const string ID_NONE = "ID_NONE";

		// Token: 0x04000074 RID: 116
		internal const string ID_LoadingHtml = "ID_LoadingHtml";

		// Token: 0x04000075 RID: 117
		internal const string ID_NoPreviewLogon = "ID_NoPreviewLogon";

		// Token: 0x04000076 RID: 118
		internal const string ID_NoPreviewParam = "ID_NoPreviewParam";

		// Token: 0x04000077 RID: 119
		internal const string ID_NoPreviewGeneric = "ID_NoPreviewGeneric";

		// Token: 0x04000078 RID: 120
		internal const string ID_NoReportPartsErr = "ID_NoReportPartsErr";

		// Token: 0x04000079 RID: 121
		internal const string IDS_SERVEREXPLORER_CE_LOGINDLG_GUEST = "IDS_SERVEREXPLORER_CE_LOGINDLG_GUEST";

		// Token: 0x0400007A RID: 122
		internal const string IDS_SERVEREXPLORER_CE_WS_NOT_FOUND = "IDS_SERVEREXPLORER_CE_WS_NOT_FOUND";

		// Token: 0x0400007B RID: 123
		internal const string IDS_SERVEREXPLORER_CE10_LOGON_FAILED = "IDS_SERVEREXPLORER_CE10_LOGON_FAILED";

		// Token: 0x0400007C RID: 124
		internal const string IDS_SERVEREXPLORER_NO_CMS = "IDS_SERVEREXPLORER_NO_CMS";

		// Token: 0x0400007D RID: 125
		internal const string IDS_SERVEREXPLORER_CE_ENTERPRISE_URL = "IDS_SERVEREXPLORER_CE_ENTERPRISE_URL";

		// Token: 0x0400007E RID: 126
		internal const string IDS_SERVEREXPLORER_RAS_INTRO_WHIDBEY = "IDS_SERVEREXPLORER_RAS_INTRO_WHIDBEY";

		// Token: 0x0400007F RID: 127
		internal const string IDS_SERVEREXPLORER_RAS_URL_WHIDBEY = "IDS_SERVEREXPLORER_RAS_URL_WHIDBEY";

		// Token: 0x04000080 RID: 128
		internal const string IDS_REPORTTOOLBOX_DIALOG_TITLE = "IDS_REPORTTOOLBOX_DIALOG_TITLE";

		// Token: 0x04000081 RID: 129
		internal const string IDS_REPORTTOOLBOX_MESSAGE = "IDS_REPORTTOOLBOX_MESSAGE";

		// Token: 0x04000082 RID: 130
		internal const string IDS_REPORTTOOLBOX_NAME = "IDS_REPORTTOOLBOX_NAME";

		// Token: 0x04000083 RID: 131
		internal const string IDS_REPORTTOOLBOX_HELP = "IDS_REPORTTOOLBOX_HELP";

		// Token: 0x04000084 RID: 132
		internal const string IDS_REPORTTOOLBOX_USECACHEDREPORT = "IDS_REPORTTOOLBOX_USECACHEDREPORT";

		// Token: 0x04000085 RID: 133
		internal const string IDS_OKAY = "IDS_OKAY";

		// Token: 0x04000086 RID: 134
		internal const string IDS_CANCEL = "IDS_CANCEL";

		// Token: 0x04000087 RID: 135
		internal const string IDS_DEFAULTREPORT = "IDS_DEFAULTREPORT";

		// Token: 0x04000088 RID: 136
		internal const string IDS_CANNOTINITIALIZE = "IDS_CANNOTINITIALIZE";

		// Token: 0x04000089 RID: 137
		internal const string IDS_NOTREPORTTYPE = "IDS_NOTREPORTTYPE";

		// Token: 0x0400008A RID: 138
		internal const string IDS_NOCACHEDTYPEAVAILABLE = "IDS_NOCACHEDTYPEAVAILABLE";

		// Token: 0x0400008B RID: 139
		internal const string IDS_RPTCODEGEN_NOGENERATOR = "IDS_RPTCODEGEN_NOGENERATOR";

		// Token: 0x0400008C RID: 140
		internal const string IDS_RPTCODEGEN_CODEGENFAILED = "IDS_RPTCODEGEN_CODEGENFAILED";

		// Token: 0x0400008D RID: 141
		internal const string CG_AddDLLFailed = "CG_AddDLLFailed";

		// Token: 0x0400008E RID: 142
		internal const string CG_AddDLLFailed_Exception = "CG_AddDLLFailed_Exception";

		// Token: 0x0400008F RID: 143
		internal const string CombineTwoItems = "CombineTwoItems";

		// Token: 0x04000090 RID: 144
		internal const string IDS_DESTINATION_FILE_EXISTS = "IDS_DESTINATION_FILE_EXISTS";

		// Token: 0x04000091 RID: 145
		internal const string IDS_FILE_EXISTS_DIALOG_MESSAGE = "IDS_FILE_EXISTS_DIALOG_MESSAGE";

		// Token: 0x04000092 RID: 146
		internal const string IDS_ERROR_OPENING_REPORT_FILE_CAPTION = "IDS_ERROR_OPENING_REPORT_FILE_CAPTION";

		// Token: 0x04000093 RID: 147
		internal const string IDS_ERROR_OPENING_REPORT_FILE_MESSAGE = "IDS_ERROR_OPENING_REPORT_FILE_MESSAGE";

		// Token: 0x04000094 RID: 148
		internal const string IDS_ERROR_CREATING_NEW_REPORT_CAPTION = "IDS_ERROR_CREATING_NEW_REPORT_CAPTION";

		// Token: 0x04000095 RID: 149
		internal const string IDS_ERROR_CREATING_NEW_REPORT_MESSAGE = "IDS_ERROR_CREATING_NEW_REPORT_MESSAGE";

		// Token: 0x04000096 RID: 150
		internal const string IDS_ERROR_ADDING_REPORT_TO_PROJ_MESSAGE = "IDS_ERROR_ADDING_REPORT_TO_PROJ_MESSAGE";

		// Token: 0x04000097 RID: 151
		internal const string IDS_ERROR_INVALID_REPORT_PATH = "IDS_ERROR_INVALID_REPORT_PATH";

		// Token: 0x04000098 RID: 152
		internal const string IDS_ERROR_INVALID_REPORT = "IDS_ERROR_INVALID_REPORT";

		// Token: 0x04000099 RID: 153
		internal const string ID_CATEGORY_DATA = "ID_CATEGORY_DATA";

		// Token: 0x0400009A RID: 154
		internal const string ID_CATEGORY_APPEARANCE = "ID_CATEGORY_APPEARANCE";

		// Token: 0x0400009B RID: 155
		internal const string ID_CATEGORY_TOOLBAR = "ID_CATEGORY_TOOLBAR";

		// Token: 0x0400009C RID: 156
		internal const string ID_CATEGORY_BEHAVIOR = "ID_CATEGORY_BEHAVIOR";

		// Token: 0x0400009D RID: 157
		internal const string ID_REPORT_SOURCE_ID_DESCR = "ID_REPORT_SOURCE_ID_DESCR";

		// Token: 0x0400009E RID: 158
		internal const string ID_REPORT_SOURCE_ID_DISPLAYNAME = "ID_REPORT_SOURCE_ID_DISPLAYNAME";

		// Token: 0x0400009F RID: 159
		internal const string ID_REPORT_SOURCE_DESCR = "ID_REPORT_SOURCE_DESCR";

		// Token: 0x040000A0 RID: 160
		internal const string ID_REPORT_SOURCE_DISPLAYNAME = "ID_REPORT_SOURCE_DISPLAYNAME";

		// Token: 0x040000A1 RID: 161
		internal const string ID_ENABLE_STATUSBAR_DISPLAYNAME = "ID_ENABLE_STATUSBAR_DISPLAYNAME";

		// Token: 0x040000A2 RID: 162
		internal const string ID_ENABLE_STATUSBAR_DESCR = "ID_ENABLE_STATUSBAR_DESCR";

		// Token: 0x040000A3 RID: 163
		internal const string ID_ENABLE_TOOLBAR_DISPLAYNAME = "ID_ENABLE_TOOLBAR_DISPLAYNAME";

		// Token: 0x040000A4 RID: 164
		internal const string ID_ENABLE_TOOLBAR_DESCR = "ID_ENABLE_TOOLBAR_DESCR";

		// Token: 0x040000A5 RID: 165
		internal const string ID_ENABLE_GROUPTREE_DISPLAYNAME = "ID_ENABLE_GROUPTREE_DISPLAYNAME";

		// Token: 0x040000A6 RID: 166
		internal const string ID_ENABLE_GROUPTREE_DESCR = "ID_ENABLE_GROUPTREE_DESCR";

		// Token: 0x040000A7 RID: 167
		internal const string ID_ENABLE_REPORTVIEW_DISPLAYNAME = "ID_ENABLE_REPORTVIEW_DISPLAYNAME";

		// Token: 0x040000A8 RID: 168
		internal const string ID_ENABLE_REPORTVIEW_DESCR = "ID_ENABLE_REPORTVIEW_DESCR";

		// Token: 0x040000A9 RID: 169
		internal const string ID_ENABLE_LOGON_PROMPT_DISPLAYNAME = "ID_ENABLE_LOGON_PROMPT_DISPLAYNAME";

		// Token: 0x040000AA RID: 170
		internal const string ID_ENABLE_LOGON_PROMPT_DESCR = "ID_ENABLE_LOGON_PROMPT_DESCR";

		// Token: 0x040000AB RID: 171
		internal const string ID_ENABLE_PARAM_PROMPT_DISPLAYNAME = "ID_ENABLE_PARAM_PROMPT_DISPLAYNAME";

		// Token: 0x040000AC RID: 172
		internal const string ID_ENABLE_PARAM_PROMPT_DESCR = "ID_ENABLE_PARAM_PROMPT_DESCR";

		// Token: 0x040000AD RID: 173
		internal const string ID_REUSE_PARAM_VALUE_DISPLAYNAME = "ID_REUSE_PARAM_VALUE_DISPLAYNAME";

		// Token: 0x040000AE RID: 174
		internal const string ID_REUSE_PARAM_VALUE_DESCR = "ID_REUSE_PARAM_VALUE_DESCR";

		// Token: 0x040000AF RID: 175
		internal const string ID_EDIT_REPORT_DESCR = "ID_EDIT_REPORT_DESCR";

		// Token: 0x040000B0 RID: 176
		internal const string ID_EDIT_REPORT_DISPLAYNAME = "ID_EDIT_REPORT_DISPLAYNAME";

		// Token: 0x040000B1 RID: 177
		internal const string ID_DISPLAY_TOOLBAR_DISPLAYNAME = "ID_DISPLAY_TOOLBAR_DISPLAYNAME";

		// Token: 0x040000B2 RID: 178
		internal const string ID_DISPLAY_TOOLBAR_DESCR = "ID_DISPLAY_TOOLBAR_DESCR";

		// Token: 0x040000B3 RID: 179
		internal const string ID_DISPLAY_GROUPTREE_DISPLAYNAME = "ID_DISPLAY_GROUPTREE_DISPLAYNAME";

		// Token: 0x040000B4 RID: 180
		internal const string ID_DISPLAY_GROUPTREE_DESCR = "ID_DISPLAY_GROUPTREE_DESCR";

		// Token: 0x040000B5 RID: 181
		internal const string ID_DISPLAY_STATUSBAR_DISPLAYNAME = "ID_DISPLAY_STATUSBAR_DISPLAYNAME";

		// Token: 0x040000B6 RID: 182
		internal const string ID_DISPLAY_STATUSBAR_DESCR = "ID_DISPLAY_STATUSBAR_DESCR";

		// Token: 0x040000B7 RID: 183
		internal const string ID_CreateReportSourceTransaction = "ID_CreateReportSourceTransaction";

		// Token: 0x040000B8 RID: 184
		internal const string ID_ConnectToReportSourceTransaction = "ID_ConnectToReportSourceTransaction";

		// Token: 0x040000B9 RID: 185
		internal const string ID_TABLE_NAME_COLUMN_NAME = "ID_TABLE_NAME_COLUMN_NAME";

		// Token: 0x040000BA RID: 186
		internal const string ID_SUBREPORT_NAME_COLUMN_NAME = "ID_SUBREPORT_NAME_COLUMN_NAME";

		// Token: 0x040000BB RID: 187
		internal const string ID_DATASOURCEID_COLUMN_NAME = "ID_DATASOURCEID_COLUMN_NAME";

		// Token: 0x040000BC RID: 188
		internal const string ID_REPORTDATASOURCE_LISTVIEW_LABEL = "ID_REPORTDATASOURCE_LISTVIEW_LABEL";

		// Token: 0x040000BD RID: 189
		internal const string ID_REMOVE_DATASOURCE = "ID_REMOVE_DATASOURCE";

		// Token: 0x040000BE RID: 190
		internal const string ID_ADD_DATASOURCE = "ID_ADD_DATASOURCE";

		// Token: 0x040000BF RID: 191
		internal const string ID_CHOOSE_DATA_SOURCE = "ID_CHOOSE_DATA_SOURCE";

		// Token: 0x040000C0 RID: 192
		internal const string ID_BUTTON_CANCEL = "ID_BUTTON_CANCEL";

		// Token: 0x040000C1 RID: 193
		internal const string ID_BUTTON_OK = "ID_BUTTON_OK";

		// Token: 0x040000C2 RID: 194
		internal const string ID_MAIN_REPORT = "ID_MAIN_REPORT";

		// Token: 0x040000C3 RID: 195
		internal const string ID_SUBREPORT = "ID_SUBREPORT";

		// Token: 0x040000C4 RID: 196
		internal const string ID_SPECIFY_TABLENAME = "ID_SPECIFY_TABLENAME";

		// Token: 0x040000C5 RID: 197
		internal const string ID_REPORT_PROPERTY_GROUP_NAME = "ID_REPORT_PROPERTY_GROUP_NAME";

		// Token: 0x040000C6 RID: 198
		internal const string ID_DATASOURCE_COLLECTION_EDITOR_TITLE = "ID_DATASOURCE_COLLECTION_EDITOR_TITLE";

		// Token: 0x040000C7 RID: 199
		internal const string ID_MAIN_REPORT_LISTITEM = "ID_MAIN_REPORT_LISTITEM";

		// Token: 0x040000C8 RID: 200
		internal const string ID_NEWPARAMETER1 = "ID_NEWPARAMETER1";

		// Token: 0x040000C9 RID: 201
		internal const string ID_PARAMETER_NAME_COLUMN_NAME = "ID_PARAMETER_NAME_COLUMN_NAME";

		// Token: 0x040000CA RID: 202
		internal const string ID_VALUE = "ID_VALUE";

		// Token: 0x040000CB RID: 203
		internal const string ID_REPORT_PARAMETERS = "ID_REPORT_PARAMETERS";

		// Token: 0x040000CC RID: 204
		internal const string ID_DEFAULT_VALUE = "ID_DEFAULT_VALUE";

		// Token: 0x040000CD RID: 205
		internal const string ID_SPECIFY_CONTROLID = "ID_SPECIFY_CONTROLID";

		// Token: 0x040000CE RID: 206
		internal const string ID_PARAMETER_NAME = "ID_PARAMETER_NAME";

		// Token: 0x040000CF RID: 207
		internal const string ID_PARAMETER_COLLECTION_EDITOR = "ID_PARAMETER_COLLECTION_EDITOR";

		// Token: 0x040000D0 RID: 208
		internal const string ID_SERVEREXPLORER_CE_NOCONNECTIVITYDIALOG_TITLE = "ID_SERVEREXPLORER_CE_NOCONNECTIVITYDIALOG_TITLE";

		// Token: 0x040000D1 RID: 209
		internal const string ID_SERVEREXPLORER_CE_NOCONNECTIVITYDIALOG_ENTERPRISECONNECTIVITYNOTDETECTED = "ID_SERVEREXPLORER_CE_NOCONNECTIVITYDIALOG_ENTERPRISECONNECTIVITYNOTDETECTED";

		// Token: 0x040000D2 RID: 210
		internal const string ID_SERVEREXPLORER_CE_NOCONNECTIVITYDIALOG_FINDOUTMORE = "ID_SERVEREXPLORER_CE_NOCONNECTIVITYDIALOG_FINDOUTMORE";

		// Token: 0x040000D3 RID: 211
		internal const string ID_SERVEREXPLORER_CE_NOCONNECTIVITYDIALOG_LEARNURL = "ID_SERVEREXPLORER_CE_NOCONNECTIVITYDIALOG_LEARNURL";

		// Token: 0x040000D4 RID: 212
		internal const string ID_CRYSTAL_REPORTS_DIALOG_TITLE = "ID_CRYSTAL_REPORTS_DIALOG_TITLE";

		// Token: 0x040000D5 RID: 213
		private static VSShellSys loader = null;

		// Token: 0x040000D6 RID: 214
		private ResourceManager resources;

		// Token: 0x040000D7 RID: 215
		private static Hashtable resourcesTable;

		// Token: 0x040000D8 RID: 216
		private static string globalResourcePath = ConfigurationManager.AppSettings["globalResourcePath"];

		// Token: 0x040000D9 RID: 217
		private static string RESOURCE_FILE_NAME;

		// Token: 0x040000DA RID: 218
		private static object writerLock;
	}
}
