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

namespace CrystalDecisions.Shared
{
	// Token: 0x0200017B RID: 379
	internal class SharedSys
	{
		// Token: 0x06000664 RID: 1636 RVA: 0x00018EC0 File Offset: 0x00017EC0
		static SharedSys()
		{
			SharedSys.resourcesTable = new Hashtable();
			FileIOPermission fileIOPermission = new FileIOPermission(PermissionState.Unrestricted);
			fileIOPermission.Assert();
			SharedSys.RESOURCE_FILE_NAME = typeof(SharedSys).Assembly.GetName().Name;
			SharedSys.writerLock = new object();
		}

		// Token: 0x06000665 RID: 1637 RVA: 0x00018F29 File Offset: 0x00017F29
		private SharedSys()
		{
			this.resources = new ResourceManager("CrystalDecisions.Shared.SharedSys", base.GetType().Module.Assembly);
		}

		// Token: 0x06000666 RID: 1638 RVA: 0x00018F54 File Offset: 0x00017F54
		private static SharedSys GetLoader()
		{
			if (SharedSys.loader == null)
			{
				lock (SharedSys.writerLock)
				{
					if (SharedSys.loader == null)
					{
						SharedSys.loader = new SharedSys();
					}
				}
			}
			return SharedSys.loader;
		}

		// Token: 0x06000667 RID: 1639 RVA: 0x00018FC4 File Offset: 0x00017FC4
		[DummyPermission(SecurityAction.Demand)]
		private static ResourceManager getResourceManager(CultureInfo keyInfo)
		{
			ResourceManager resourceManager = null;
			if (SharedSys.resourcesTable.Contains(keyInfo))
			{
				resourceManager = (ResourceManager)SharedSys.resourcesTable[keyInfo];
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
				if (SharedSys.globalResourcePath != null)
				{
					arrayList.Add(Path.Combine(SharedSys.globalResourcePath, name));
					if (flag)
					{
						arrayList.Add(Path.Combine(SharedSys.globalResourcePath, name2));
					}
				}
				foreach (object obj in arrayList)
				{
					string path2 = (string)obj;
					resourceManager = SharedSys.loadResource(SharedSys.RESOURCE_FILE_NAME, path2);
					if (resourceManager != null)
					{
						break;
					}
				}
			}
			if (resourceManager == null)
			{
				SharedSys sharedSys = SharedSys.GetLoader();
				if (sharedSys != null)
				{
					resourceManager = sharedSys.resources;
				}
				lock (SharedSys.writerLock)
				{
					if (!SharedSys.resourcesTable.Contains(keyInfo))
					{
						SharedSys.resourcesTable.Add(keyInfo, resourceManager);
					}
					else
					{
						resourceManager = (ResourceManager)SharedSys.resourcesTable[keyInfo];
					}
				}
			}
			else if (!SharedSys.resourcesTable.Contains(keyInfo))
			{
				lock (SharedSys.writerLock)
				{
					if (!SharedSys.resourcesTable.Contains(keyInfo))
					{
						SharedSys.resourcesTable.Add(keyInfo, resourceManager);
					}
					else
					{
						resourceManager = (ResourceManager)SharedSys.resourcesTable[keyInfo];
					}
				}
			}
			return resourceManager;
		}

		// Token: 0x06000668 RID: 1640 RVA: 0x0001927C File Offset: 0x0001827C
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

		// Token: 0x06000669 RID: 1641 RVA: 0x000192F8 File Offset: 0x000182F8
		public static string GetString(string name, params object[] args)
		{
			return SharedSys.GetString(SharedUtils.GetClientCulture(), name, args);
		}

		// Token: 0x0600066A RID: 1642 RVA: 0x00019318 File Offset: 0x00018318
		public static string GetString(CultureInfo culture, string name, params object[] args)
		{
			string text = (string)SharedSys.getResourceValue(name, culture);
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

		// Token: 0x0600066B RID: 1643 RVA: 0x00019358 File Offset: 0x00018358
		public static string GetString(string name)
		{
			return SharedSys.GetString(SharedUtils.GetClientCulture(), name);
		}

		// Token: 0x0600066C RID: 1644 RVA: 0x00019378 File Offset: 0x00018378
		public static string GetString(CultureInfo culture, string name)
		{
			string result = "";
			object resourceValue = SharedSys.getResourceValue(name, culture);
			if (resourceValue is string)
			{
				result = (string)resourceValue;
			}
			return result;
		}

		// Token: 0x0600066D RID: 1645 RVA: 0x000193B4 File Offset: 0x000183B4
		public static bool GetBoolean(string name)
		{
			return SharedSys.GetBoolean(SharedUtils.GetClientCulture(), name);
		}

		// Token: 0x0600066E RID: 1646 RVA: 0x000193D4 File Offset: 0x000183D4
		public static bool GetBoolean(CultureInfo culture, string name)
		{
			bool result = false;
			object resourceValue = SharedSys.getResourceValue(name, culture);
			if (resourceValue is bool)
			{
				result = (bool)resourceValue;
			}
			return result;
		}

		// Token: 0x0600066F RID: 1647 RVA: 0x0001940C File Offset: 0x0001840C
		public static char GetChar(string name)
		{
			return SharedSys.GetChar(SharedUtils.GetClientCulture(), name);
		}

		// Token: 0x06000670 RID: 1648 RVA: 0x0001942C File Offset: 0x0001842C
		public static char GetChar(CultureInfo culture, string name)
		{
			char result = '\0';
			object resourceValue = SharedSys.getResourceValue(name, culture);
			if (resourceValue is char)
			{
				result = (char)resourceValue;
			}
			return result;
		}

		// Token: 0x06000671 RID: 1649 RVA: 0x00019464 File Offset: 0x00018464
		public static byte GetByte(string name)
		{
			return SharedSys.GetByte(SharedUtils.GetClientCulture(), name);
		}

		// Token: 0x06000672 RID: 1650 RVA: 0x00019484 File Offset: 0x00018484
		public static byte GetByte(CultureInfo culture, string name)
		{
			byte result = 0;
			object resourceValue = SharedSys.getResourceValue(name, culture);
			if (resourceValue is byte)
			{
				result = (byte)resourceValue;
			}
			return result;
		}

		// Token: 0x06000673 RID: 1651 RVA: 0x000194BC File Offset: 0x000184BC
		public static short GetShort(string name)
		{
			return SharedSys.GetShort(SharedUtils.GetClientCulture(), name);
		}

		// Token: 0x06000674 RID: 1652 RVA: 0x000194DC File Offset: 0x000184DC
		public static short GetShort(CultureInfo culture, string name)
		{
			short result = 0;
			object resourceValue = SharedSys.getResourceValue(name, culture);
			if (resourceValue is short)
			{
				result = (short)resourceValue;
			}
			return result;
		}

		// Token: 0x06000675 RID: 1653 RVA: 0x00019514 File Offset: 0x00018514
		public static int GetInt(string name)
		{
			return SharedSys.GetInt(SharedUtils.GetClientCulture(), name);
		}

		// Token: 0x06000676 RID: 1654 RVA: 0x00019534 File Offset: 0x00018534
		public static int GetInt(CultureInfo culture, string name)
		{
			int result = 0;
			object resourceValue = SharedSys.getResourceValue(name, culture);
			if (resourceValue is int)
			{
				result = (int)resourceValue;
			}
			return result;
		}

		// Token: 0x06000677 RID: 1655 RVA: 0x0001956C File Offset: 0x0001856C
		public static long GetLong(string name)
		{
			return SharedSys.GetLong(SharedUtils.GetClientCulture(), name);
		}

		// Token: 0x06000678 RID: 1656 RVA: 0x0001958C File Offset: 0x0001858C
		public static long GetLong(CultureInfo culture, string name)
		{
			long result = 0L;
			object resourceValue = SharedSys.getResourceValue(name, culture);
			if (resourceValue is long)
			{
				result = (long)resourceValue;
			}
			return result;
		}

		// Token: 0x06000679 RID: 1657 RVA: 0x000195C4 File Offset: 0x000185C4
		public static float GetFloat(string name)
		{
			return SharedSys.GetFloat(SharedUtils.GetClientCulture(), name);
		}

		// Token: 0x0600067A RID: 1658 RVA: 0x000195E4 File Offset: 0x000185E4
		public static float GetFloat(CultureInfo culture, string name)
		{
			float result = 0f;
			object resourceValue = SharedSys.getResourceValue(name, culture);
			if (resourceValue is float)
			{
				result = (float)resourceValue;
			}
			return result;
		}

		// Token: 0x0600067B RID: 1659 RVA: 0x00019620 File Offset: 0x00018620
		public static double GetDouble(string name)
		{
			return SharedSys.GetDouble(SharedUtils.GetClientCulture(), name);
		}

		// Token: 0x0600067C RID: 1660 RVA: 0x00019640 File Offset: 0x00018640
		public static double GetDouble(CultureInfo culture, string name)
		{
			double result = 0.0;
			object resourceValue = SharedSys.getResourceValue(name, culture);
			if (resourceValue is double)
			{
				result = (double)resourceValue;
			}
			return result;
		}

		// Token: 0x0600067D RID: 1661 RVA: 0x00019680 File Offset: 0x00018680
		public static object GetObject(string name)
		{
			return SharedSys.GetObject(SharedUtils.GetClientCulture(), name);
		}

		// Token: 0x0600067E RID: 1662 RVA: 0x000196A0 File Offset: 0x000186A0
		public static object GetObject(CultureInfo culture, string name)
		{
			return SharedSys.getResourceValue(name, culture);
		}

		// Token: 0x0600067F RID: 1663 RVA: 0x000196BC File Offset: 0x000186BC
		private static object getResourceValue(string name, CultureInfo culture)
		{
			ResourceManager resourceManager = SharedSys.getResourceManager(culture);
			object @object = resourceManager.GetObject(name, culture);
			if (@object == null)
			{
				SharedSys sharedSys = SharedSys.GetLoader();
				if (sharedSys != null)
				{
					ResourceManager resourceManager2 = sharedSys.resources;
					@object = resourceManager2.GetObject(name, culture);
				}
			}
			return @object;
		}

		// Token: 0x04000F0F RID: 3855
		internal const string IDS_COPYRIGHT = "IDS_COPYRIGHT";

		// Token: 0x04000F10 RID: 3856
		internal const string IDS_INVALID_OBJECT_TYPE = "IDS_INVALID_OBJECT_TYPE";

		// Token: 0x04000F11 RID: 3857
		internal const string IDS_PARAMETER_NOT_IMPLEMENTED = "IDS_PARAMETER_NOT_IMPLEMENTED";

		// Token: 0x04000F12 RID: 3858
		internal const string IDS_TRUE_STRING = "IDS_TRUE_STRING";

		// Token: 0x04000F13 RID: 3859
		internal const string IDS_FALSE_STRING = "IDS_FALSE_STRING";

		// Token: 0x04000F14 RID: 3860
		internal const string IDS_SHOW_LINES = "IDS_SHOW_LINES";

		// Token: 0x04000F15 RID: 3861
		internal const string IDS_NUMBER = "IDS_NUMBER";

		// Token: 0x04000F16 RID: 3862
		internal const string IDS_CURRENCY = "IDS_CURRENCY";

		// Token: 0x04000F17 RID: 3863
		internal const string IDS_DATE = "IDS_DATE";

		// Token: 0x04000F18 RID: 3864
		internal const string IDS_TIME = "IDS_TIME";

		// Token: 0x04000F19 RID: 3865
		internal const string IDS_BOOLEAN = "IDS_BOOLEAN";

		// Token: 0x04000F1A RID: 3866
		internal const string IDS_DATETIME = "IDS_DATETIME";

		// Token: 0x04000F1B RID: 3867
		internal const string IDS_MEMO = "IDS_MEMO";

		// Token: 0x04000F1C RID: 3868
		internal const string IDS_STRING = "IDS_STRING";

		// Token: 0x04000F1D RID: 3869
		internal const string IDS_MAP = "IDS_MAP";

		// Token: 0x04000F1E RID: 3870
		internal const string IDS_TEXTOBJECT = "IDS_TEXTOBJECT";

		// Token: 0x04000F1F RID: 3871
		internal const string IDS_CROSSTAB = "IDS_CROSSTAB";

		// Token: 0x04000F20 RID: 3872
		internal const string IDS_CHART = "IDS_CHART";

		// Token: 0x04000F21 RID: 3873
		internal const string IDS_BLOB = "IDS_BLOB";

		// Token: 0x04000F22 RID: 3874
		internal const string IDS_INPLACE_SUBREPORT = "IDS_INPLACE_SUBREPORT";

		// Token: 0x04000F23 RID: 3875
		internal const string IDS_OLEOBJECT = "IDS_OLEOBJECT";

		// Token: 0x04000F24 RID: 3876
		internal const string IDS_SECTION = "IDS_SECTION";

		// Token: 0x04000F25 RID: 3877
		internal const string IDS_OLAP_GRID = "IDS_OLAP_GRID";

		// Token: 0x04000F26 RID: 3878
		internal const string IDS_GROUP_HEADER = "IDS_GROUP_HEADER";

		// Token: 0x04000F27 RID: 3879
		internal const string IDS_GROUP_FOOTER = "IDS_GROUP_FOOTER";

		// Token: 0x04000F28 RID: 3880
		internal const string IDS_REPORT_HEADER = "IDS_REPORT_HEADER";

		// Token: 0x04000F29 RID: 3881
		internal const string IDS_REPORT_FOOTER = "IDS_REPORT_FOOTER";

		// Token: 0x04000F2A RID: 3882
		internal const string IDS_PAGE_HEADER = "IDS_PAGE_HEADER";

		// Token: 0x04000F2B RID: 3883
		internal const string IDS_PAGE_FOOTER = "IDS_PAGE_FOOTER";

		// Token: 0x04000F2C RID: 3884
		internal const string IDS_DETAIL = "IDS_DETAIL";

		// Token: 0x04000F2D RID: 3885
		internal const string ID_InvalidAdornmentClass = "ID_InvalidAdornmentClass";

		// Token: 0x04000F2E RID: 3886
		internal const string ID_InvalidFontColorClass = "ID_InvalidFontColorClass";

		// Token: 0x04000F2F RID: 3887
		internal const string ID_InvalidReportObject = "ID_InvalidReportObject";

		// Token: 0x04000F30 RID: 3888
		internal const string FileDialogInvalidFileName = "FileDialogInvalidFileName";

		// Token: 0x04000F31 RID: 3889
		internal const string FileDialogSubLassFailure = "FileDialogSubLassFailure";

		// Token: 0x04000F32 RID: 3890
		internal const string FileDialogBufferTooSmall = "FileDialogBufferTooSmall";

		// Token: 0x04000F33 RID: 3891
		internal const string FileDialogInvalidFilter = "FileDialogInvalidFilter";

		// Token: 0x04000F34 RID: 3892
		internal const string FileDialogInvalidFilterIndex = "FileDialogInvalidFilterIndex";

		// Token: 0x04000F35 RID: 3893
		internal const string FileDialogFileNotFound = "FileDialogFileNotFound";

		// Token: 0x04000F36 RID: 3894
		internal const string IDS_RPTCOMP_LOCATION = "IDS_RPTCOMP_LOCATION";

		// Token: 0x04000F37 RID: 3895
		internal const string IDS_RPTCOMP_INVALID_SCHEME = "IDS_RPTCOMP_INVALID_SCHEME";

		// Token: 0x04000F38 RID: 3896
		internal const string IDS_ENTRPT_WEBSERVICEURL = "IDS_ENTRPT_WEBSERVICEURL";

		// Token: 0x04000F39 RID: 3897
		internal const string IDS_ENTRPT_APSSERVER = "IDS_ENTRPT_APSSERVER";

		// Token: 0x04000F3A RID: 3898
		internal const string IDS_ENTRPT_WCSSERVER = "IDS_ENTRPT_WCSSERVER";

		// Token: 0x04000F3B RID: 3899
		internal const string IDS_ENTRPT_USERNAME = "IDS_ENTRPT_USERNAME";

		// Token: 0x04000F3C RID: 3900
		internal const string IDS_ENTRPT_PASSWORD = "IDS_ENTRPT_PASSWORD";

		// Token: 0x04000F3D RID: 3901
		internal const string IDS_ENTRPT_AUTHTYPE = "IDS_ENTRPT_AUTHTYPE";

		// Token: 0x04000F3E RID: 3902
		internal const string IDS_ENTRPT_OBJECTID = "IDS_ENTRPT_OBJECTID";

		// Token: 0x04000F3F RID: 3903
		internal const string IDS_ENTRPT_OBJECTCUID = "IDS_ENTRPT_OBJECTCUID";

		// Token: 0x04000F40 RID: 3904
		internal const string IDS_SERVRPT_WEBSERVICEURL = "IDS_SERVRPT_WEBSERVICEURL";

		// Token: 0x04000F41 RID: 3905
		internal const string IDS_SERVRPT_RPTPATH = "IDS_SERVRPT_RPTPATH";

		// Token: 0x04000F42 RID: 3906
		internal const string IDS_ExpandTreeNode = "IDS_ExpandTreeNode";

		// Token: 0x04000F43 RID: 3907
		internal const string IDS_CollapseTreeNode = "IDS_CollapseTreeNode";

		// Token: 0x04000F44 RID: 3908
		internal const string IDS_MagnifierTip = "IDS_MagnifierTip";

		// Token: 0x04000F45 RID: 3909
		internal const string IDS_ExportSubmit = "IDS_ExportSubmit";

		// Token: 0x04000F46 RID: 3910
		internal const string IDS_PrintSubmit = "IDS_PrintSubmit";

		// Token: 0x04000F47 RID: 3911
		internal const string IDS_ExportPageTitle = "IDS_ExportPageTitle";

		// Token: 0x04000F48 RID: 3912
		internal const string IDS_PrintPageTitle = "IDS_PrintPageTitle";

		// Token: 0x04000F49 RID: 3913
		internal const string IDS_ExportPageRange = "IDS_ExportPageRange";

		// Token: 0x04000F4A RID: 3914
		internal const string IDS_PrintPageRange = "IDS_PrintPageRange";

		// Token: 0x04000F4B RID: 3915
		internal const string IDS_ExportFormat = "IDS_ExportFormat";

		// Token: 0x04000F4C RID: 3916
		internal const string IDS_InvalidRange = "IDS_InvalidRange";

		// Token: 0x04000F4D RID: 3917
		internal const string IDS_PrintInstructions1 = "IDS_PrintInstructions1";

		// Token: 0x04000F4E RID: 3918
		internal const string IDS_PrintInstructions2 = "IDS_PrintInstructions2";

		// Token: 0x04000F4F RID: 3919
		internal const string IDS_PrintInstructions3 = "IDS_PrintInstructions3";

		// Token: 0x04000F50 RID: 3920
		internal const string IDS_Formats = "IDS_Formats";

		// Token: 0x04000F51 RID: 3921
		internal const string IDS_CrystalReportFormat = "IDS_CrystalReportFormat";

		// Token: 0x04000F52 RID: 3922
		internal const string IDS_AcrobatFormat = "IDS_AcrobatFormat";

		// Token: 0x04000F53 RID: 3923
		internal const string IDS_WordFormat = "IDS_WordFormat";

		// Token: 0x04000F54 RID: 3924
		internal const string IDS_ExcelFormat = "IDS_ExcelFormat";

		// Token: 0x04000F55 RID: 3925
		internal const string IDS_ExcelRecordFormat = "IDS_ExcelRecordFormat";

		// Token: 0x04000F56 RID: 3926
		internal const string IDS_RTFFormat = "IDS_RTFFormat";

		// Token: 0x04000F57 RID: 3927
		internal const string IDS_All = "IDS_All";

		// Token: 0x04000F58 RID: 3928
		internal const string IDS_Pages = "IDS_Pages";

		// Token: 0x04000F59 RID: 3929
		internal const string IDS_From = "IDS_From";

		// Token: 0x04000F5A RID: 3930
		internal const string IDS_To = "IDS_To";

		// Token: 0x04000F5B RID: 3931
		internal const string ID_ParameterInSubreport = "ID_ParameterInSubreport";

		// Token: 0x04000F5C RID: 3932
		internal const string ID_OK = "ID_OK";

		// Token: 0x04000F5D RID: 3933
		internal const string ID_SUBMIT = "ID_SUBMIT";

		// Token: 0x04000F5E RID: 3934
		internal const string ID_LOGON = "ID_LOGON";

		// Token: 0x04000F5F RID: 3935
		internal const string ID_True = "ID_True";

		// Token: 0x04000F60 RID: 3936
		internal const string ID_False = "ID_False";

		// Token: 0x04000F61 RID: 3937
		internal const string ID_StringsJSFileName = "ID_StringsJSFileName";

		// Token: 0x04000F62 RID: 3938
		internal const string ID_AND = "ID_AND";

		// Token: 0x04000F63 RID: 3939
		internal const string ID_IncludeThisValue = "ID_IncludeThisValue";

		// Token: 0x04000F64 RID: 3940
		internal const string ID_EditmaskSentence = "ID_EditmaskSentence";

		// Token: 0x04000F65 RID: 3941
		internal const string ID_Parameter = "ID_Parameter";

		// Token: 0x04000F66 RID: 3942
		internal const string ID_Prompt = "ID_Prompt";

		// Token: 0x04000F67 RID: 3943
		internal const string ID_RangeHasNoLowerLimit = "ID_RangeHasNoLowerLimit";

		// Token: 0x04000F68 RID: 3944
		internal const string ID_RangeHasNoUpperLimit = "ID_RangeHasNoUpperLimit";

		// Token: 0x04000F69 RID: 3945
		internal const string ID_RangeSentence = "ID_RangeSentence";

		// Token: 0x04000F6A RID: 3946
		internal const string ID_RangeValuesBetween = "ID_RangeValuesBetween";

		// Token: 0x04000F6B RID: 3947
		internal const string ID_CalendarButtonDescription = "ID_CalendarButtonDescription";

		// Token: 0x04000F6C RID: 3948
		internal const string ID_Remove = "ID_Remove";

		// Token: 0x04000F6D RID: 3949
		internal const string ID_Select = "ID_Select";

		// Token: 0x04000F6E RID: 3950
		internal const string ID_Add = "ID_Add";

		// Token: 0x04000F6F RID: 3951
		internal const string ID_NoValue = "ID_NoValue";

		// Token: 0x04000F70 RID: 3952
		internal const string ID_StrRangeSentence = "ID_StrRangeSentence";

		// Token: 0x04000F71 RID: 3953
		internal const string ID_InvalidReportContent = "ID_InvalidReportContent";

		// Token: 0x04000F72 RID: 3954
		internal const string ID_ServerName = "ID_ServerName";

		// Token: 0x04000F73 RID: 3955
		internal const string ID_DatabaseName = "ID_DatabaseName";

		// Token: 0x04000F74 RID: 3956
		internal const string ID_UseIntegratedSecurity = "ID_UseIntegratedSecurity";

		// Token: 0x04000F75 RID: 3957
		internal const string ID_QE_ServerDescription = "ID_QE_ServerDescription";

		// Token: 0x04000F76 RID: 3958
		internal const string ID_QE_DatabaseType = "ID_QE_DatabaseType";

		// Token: 0x04000F77 RID: 3959
		internal const string ID_UserId = "ID_UserId";

		// Token: 0x04000F78 RID: 3960
		internal const string ID_Password = "ID_Password";

		// Token: 0x04000F79 RID: 3961
		internal const string ID_USE_VALUE = "ID_USE_VALUE";

		// Token: 0x04000F7A RID: 3962
		internal const string ID_RANGE_FROM = "ID_RANGE_FROM";

		// Token: 0x04000F7B RID: 3963
		internal const string ID_RANGE_EXACTLY = "ID_RANGE_EXACTLY";

		// Token: 0x04000F7C RID: 3964
		internal const string ID_RANGE_AFTER = "ID_RANGE_AFTER";

		// Token: 0x04000F7D RID: 3965
		internal const string ID_RANGE_NO_LOWER = "ID_RANGE_NO_LOWER";

		// Token: 0x04000F7E RID: 3966
		internal const string ID_RANGE_TO = "ID_RANGE_TO";

		// Token: 0x04000F7F RID: 3967
		internal const string ID_RANGE_BEFORE = "ID_RANGE_BEFORE";

		// Token: 0x04000F80 RID: 3968
		internal const string ID_RANGE_NO_UPPER = "ID_RANGE_NO_UPPER";

		// Token: 0x04000F81 RID: 3969
		internal const string ID_VALUE = "ID_VALUE";

		// Token: 0x04000F82 RID: 3970
		internal const string ID_PARAMETERS = "ID_PARAMETERS";

		// Token: 0x04000F83 RID: 3971
		internal const string ID_UntitleFilename = "ID_UntitleFilename";

		// Token: 0x04000F84 RID: 3972
		internal const string ID_NextPage = "ID_NextPage";

		// Token: 0x04000F85 RID: 3973
		internal const string ID_PrevPage = "ID_PrevPage";

		// Token: 0x04000F86 RID: 3974
		internal const string IDS_Image = "IDS_Image";

		// Token: 0x04000F87 RID: 3975
		private static SharedSys loader = null;

		// Token: 0x04000F88 RID: 3976
		private ResourceManager resources;

		// Token: 0x04000F89 RID: 3977
		private static Hashtable resourcesTable;

		// Token: 0x04000F8A RID: 3978
		private static string globalResourcePath = ConfigurationManager.AppSettings["globalResourcePath"];

		// Token: 0x04000F8B RID: 3979
		private static string RESOURCE_FILE_NAME;

		// Token: 0x04000F8C RID: 3980
		private static object writerLock;
	}
}
