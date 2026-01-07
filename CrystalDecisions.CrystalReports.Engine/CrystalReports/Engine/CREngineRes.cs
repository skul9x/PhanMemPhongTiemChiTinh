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

namespace CrystalDecisions.CrystalReports.Engine
{
	// Token: 0x0200006E RID: 110
	internal class CREngineRes
	{
		// Token: 0x0600041D RID: 1053 RVA: 0x000127F4 File Offset: 0x000117F4
		static CREngineRes()
		{
			CREngineRes.resourcesTable = new Hashtable();
			FileIOPermission fileIOPermission = new FileIOPermission(PermissionState.Unrestricted);
			fileIOPermission.Assert();
			CREngineRes.RESOURCE_FILE_NAME = typeof(CREngineRes).Assembly.GetName().Name;
			CREngineRes.writerLock = new object();
		}

		// Token: 0x0600041E RID: 1054 RVA: 0x0001285D File Offset: 0x0001185D
		private CREngineRes()
		{
			this.resources = new ResourceManager("CrystalDecisions.CrystalReports.Engine.CREngine", base.GetType().Module.Assembly);
		}

		// Token: 0x0600041F RID: 1055 RVA: 0x00012888 File Offset: 0x00011888
		private static CREngineRes GetLoader()
		{
			if (CREngineRes.loader == null)
			{
				lock (CREngineRes.writerLock)
				{
					if (CREngineRes.loader == null)
					{
						CREngineRes.loader = new CREngineRes();
					}
				}
			}
			return CREngineRes.loader;
		}

		// Token: 0x06000420 RID: 1056 RVA: 0x000128F8 File Offset: 0x000118F8
		[DummyPermission(SecurityAction.Demand)]
		private static ResourceManager getResourceManager(CultureInfo keyInfo)
		{
			ResourceManager resourceManager = null;
			if (CREngineRes.resourcesTable.Contains(keyInfo))
			{
				resourceManager = (ResourceManager)CREngineRes.resourcesTable[keyInfo];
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
				if (CREngineRes.globalResourcePath != null)
				{
					arrayList.Add(Path.Combine(CREngineRes.globalResourcePath, name));
					if (flag)
					{
						arrayList.Add(Path.Combine(CREngineRes.globalResourcePath, name2));
					}
				}
				foreach (object obj in arrayList)
				{
					string path2 = (string)obj;
					resourceManager = CREngineRes.loadResource(CREngineRes.RESOURCE_FILE_NAME, path2);
					if (resourceManager != null)
					{
						break;
					}
				}
			}
			if (resourceManager == null)
			{
				CREngineRes crengineRes = CREngineRes.GetLoader();
				if (crengineRes != null)
				{
					resourceManager = crengineRes.resources;
				}
				lock (CREngineRes.writerLock)
				{
					if (!CREngineRes.resourcesTable.Contains(keyInfo))
					{
						CREngineRes.resourcesTable.Add(keyInfo, resourceManager);
					}
					else
					{
						resourceManager = (ResourceManager)CREngineRes.resourcesTable[keyInfo];
					}
				}
			}
			else if (!CREngineRes.resourcesTable.Contains(keyInfo))
			{
				lock (CREngineRes.writerLock)
				{
					if (!CREngineRes.resourcesTable.Contains(keyInfo))
					{
						CREngineRes.resourcesTable.Add(keyInfo, resourceManager);
					}
					else
					{
						resourceManager = (ResourceManager)CREngineRes.resourcesTable[keyInfo];
					}
				}
			}
			return resourceManager;
		}

		// Token: 0x06000421 RID: 1057 RVA: 0x00012BB0 File Offset: 0x00011BB0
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

		// Token: 0x06000422 RID: 1058 RVA: 0x00012C2C File Offset: 0x00011C2C
		public static string GetString(string name, params object[] args)
		{
			return CREngineRes.GetString(SharedUtils.GetClientCulture(), name, args);
		}

		// Token: 0x06000423 RID: 1059 RVA: 0x00012C4C File Offset: 0x00011C4C
		public static string GetString(CultureInfo culture, string name, params object[] args)
		{
			string text = (string)CREngineRes.getResourceValue(name, culture);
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

		// Token: 0x06000424 RID: 1060 RVA: 0x00012C8C File Offset: 0x00011C8C
		public static string GetString(string name)
		{
			return CREngineRes.GetString(SharedUtils.GetClientCulture(), name);
		}

		// Token: 0x06000425 RID: 1061 RVA: 0x00012CAC File Offset: 0x00011CAC
		public static string GetString(CultureInfo culture, string name)
		{
			string result = "";
			object resourceValue = CREngineRes.getResourceValue(name, culture);
			if (resourceValue is string)
			{
				result = (string)resourceValue;
			}
			return result;
		}

		// Token: 0x06000426 RID: 1062 RVA: 0x00012CE8 File Offset: 0x00011CE8
		public static bool GetBoolean(string name)
		{
			return CREngineRes.GetBoolean(SharedUtils.GetClientCulture(), name);
		}

		// Token: 0x06000427 RID: 1063 RVA: 0x00012D08 File Offset: 0x00011D08
		public static bool GetBoolean(CultureInfo culture, string name)
		{
			bool result = false;
			object resourceValue = CREngineRes.getResourceValue(name, culture);
			if (resourceValue is bool)
			{
				result = (bool)resourceValue;
			}
			return result;
		}

		// Token: 0x06000428 RID: 1064 RVA: 0x00012D40 File Offset: 0x00011D40
		public static char GetChar(string name)
		{
			return CREngineRes.GetChar(SharedUtils.GetClientCulture(), name);
		}

		// Token: 0x06000429 RID: 1065 RVA: 0x00012D60 File Offset: 0x00011D60
		public static char GetChar(CultureInfo culture, string name)
		{
			char result = '\0';
			object resourceValue = CREngineRes.getResourceValue(name, culture);
			if (resourceValue is char)
			{
				result = (char)resourceValue;
			}
			return result;
		}

		// Token: 0x0600042A RID: 1066 RVA: 0x00012D98 File Offset: 0x00011D98
		public static byte GetByte(string name)
		{
			return CREngineRes.GetByte(SharedUtils.GetClientCulture(), name);
		}

		// Token: 0x0600042B RID: 1067 RVA: 0x00012DB8 File Offset: 0x00011DB8
		public static byte GetByte(CultureInfo culture, string name)
		{
			byte result = 0;
			object resourceValue = CREngineRes.getResourceValue(name, culture);
			if (resourceValue is byte)
			{
				result = (byte)resourceValue;
			}
			return result;
		}

		// Token: 0x0600042C RID: 1068 RVA: 0x00012DF0 File Offset: 0x00011DF0
		public static short GetShort(string name)
		{
			return CREngineRes.GetShort(SharedUtils.GetClientCulture(), name);
		}

		// Token: 0x0600042D RID: 1069 RVA: 0x00012E10 File Offset: 0x00011E10
		public static short GetShort(CultureInfo culture, string name)
		{
			short result = 0;
			object resourceValue = CREngineRes.getResourceValue(name, culture);
			if (resourceValue is short)
			{
				result = (short)resourceValue;
			}
			return result;
		}

		// Token: 0x0600042E RID: 1070 RVA: 0x00012E48 File Offset: 0x00011E48
		public static int GetInt(string name)
		{
			return CREngineRes.GetInt(SharedUtils.GetClientCulture(), name);
		}

		// Token: 0x0600042F RID: 1071 RVA: 0x00012E68 File Offset: 0x00011E68
		public static int GetInt(CultureInfo culture, string name)
		{
			int result = 0;
			object resourceValue = CREngineRes.getResourceValue(name, culture);
			if (resourceValue is int)
			{
				result = (int)resourceValue;
			}
			return result;
		}

		// Token: 0x06000430 RID: 1072 RVA: 0x00012EA0 File Offset: 0x00011EA0
		public static long GetLong(string name)
		{
			return CREngineRes.GetLong(SharedUtils.GetClientCulture(), name);
		}

		// Token: 0x06000431 RID: 1073 RVA: 0x00012EC0 File Offset: 0x00011EC0
		public static long GetLong(CultureInfo culture, string name)
		{
			long result = 0L;
			object resourceValue = CREngineRes.getResourceValue(name, culture);
			if (resourceValue is long)
			{
				result = (long)resourceValue;
			}
			return result;
		}

		// Token: 0x06000432 RID: 1074 RVA: 0x00012EF8 File Offset: 0x00011EF8
		public static float GetFloat(string name)
		{
			return CREngineRes.GetFloat(SharedUtils.GetClientCulture(), name);
		}

		// Token: 0x06000433 RID: 1075 RVA: 0x00012F18 File Offset: 0x00011F18
		public static float GetFloat(CultureInfo culture, string name)
		{
			float result = 0f;
			object resourceValue = CREngineRes.getResourceValue(name, culture);
			if (resourceValue is float)
			{
				result = (float)resourceValue;
			}
			return result;
		}

		// Token: 0x06000434 RID: 1076 RVA: 0x00012F54 File Offset: 0x00011F54
		public static double GetDouble(string name)
		{
			return CREngineRes.GetDouble(SharedUtils.GetClientCulture(), name);
		}

		// Token: 0x06000435 RID: 1077 RVA: 0x00012F74 File Offset: 0x00011F74
		public static double GetDouble(CultureInfo culture, string name)
		{
			double result = 0.0;
			object resourceValue = CREngineRes.getResourceValue(name, culture);
			if (resourceValue is double)
			{
				result = (double)resourceValue;
			}
			return result;
		}

		// Token: 0x06000436 RID: 1078 RVA: 0x00012FB4 File Offset: 0x00011FB4
		public static object GetObject(string name)
		{
			return CREngineRes.GetObject(SharedUtils.GetClientCulture(), name);
		}

		// Token: 0x06000437 RID: 1079 RVA: 0x00012FD4 File Offset: 0x00011FD4
		public static object GetObject(CultureInfo culture, string name)
		{
			return CREngineRes.getResourceValue(name, culture);
		}

		// Token: 0x06000438 RID: 1080 RVA: 0x00012FF0 File Offset: 0x00011FF0
		private static object getResourceValue(string name, CultureInfo culture)
		{
			ResourceManager resourceManager = CREngineRes.getResourceManager(culture);
			object @object = resourceManager.GetObject(name, culture);
			if (@object == null)
			{
				CREngineRes crengineRes = CREngineRes.GetLoader();
				if (crengineRes != null)
				{
					ResourceManager resourceManager2 = crengineRes.resources;
					@object = resourceManager2.GetObject(name, culture);
				}
			}
			return @object;
		}

		// Token: 0x04000105 RID: 261
		internal const string IDS_COPYRIGHT = "IDS_COPYRIGHT";

		// Token: 0x04000106 RID: 262
		internal const string GROUP_NAME_FIELD_NAME = "GROUP_NAME_FIELD_NAME";

		// Token: 0x04000107 RID: 263
		internal const string PARAM_PROMPT_ALL = "PARAM_PROMPT_ALL";

		// Token: 0x04000108 RID: 264
		internal const string PARAM_PROMPT_INCLUDE_ONDEMAND_SUBREPORT = "PARAM_PROMPT_INCLUDE_ONDEMAND_SUBREPORT";

		// Token: 0x04000109 RID: 265
		internal const string IDS_ENTRPT_LOGONINFO = "IDS_ENTRPT_LOGONINFO";

		// Token: 0x0400010A RID: 266
		internal const string IDS_ENTRPT_DOCUMENTURI = "IDS_ENTRPT_DOCUMENTURI";

		// Token: 0x0400010B RID: 267
		internal const string IDS_ENTRPT_RPTAPPSERVER = "IDS_ENTRPT_RPTAPPSERVER";

		// Token: 0x0400010C RID: 268
		internal const string IDS_ENTRPT_ENTSESSION = "IDS_ENTRPT_ENTSESSION";

		// Token: 0x0400010D RID: 269
		internal const string IDS_CATEGORY_REPORT = "IDS_CATEGORY_REPORT";

		// Token: 0x0400010E RID: 270
		internal const string IDS_ERROR_INVALIDAREANAME = "IDS_ERROR_INVALIDAREANAME";

		// Token: 0x0400010F RID: 271
		internal const string IDS_ERROR_INVALIDSECTIONNAME = "IDS_ERROR_INVALIDSECTIONNAME";

		// Token: 0x04000110 RID: 272
		internal const string IDS_ERROR_INVALIDOBJECTNAME = "IDS_ERROR_INVALIDOBJECTNAME";

		// Token: 0x04000111 RID: 273
		internal const string IDS_ERROR_INVALIDOBJECTINDEX = "IDS_ERROR_INVALIDOBJECTINDEX";

		// Token: 0x04000112 RID: 274
		internal const string IDS_ERROR_INVALIDPAGE = "IDS_ERROR_INVALIDPAGE";

		// Token: 0x04000113 RID: 275
		internal const string IDS_ERROR_NOTMAINREPORT = "IDS_ERROR_NOTMAINREPORT";

		// Token: 0x04000114 RID: 276
		internal const string IDS_ERROR_INVALIDPARAMETERFIELDTYPE = "IDS_ERROR_INVALIDPARAMETERFIELDTYPE";

		// Token: 0x04000115 RID: 277
		internal const string IDS_ERROR_INVALIDARGUMENT = "IDS_ERROR_INVALIDARGUMENT";

		// Token: 0x04000116 RID: 278
		internal const string IDS_ERROR_INVALIDEXPORTOPTIONS = "IDS_ERROR_INVALIDEXPORTOPTIONS";

		// Token: 0x04000117 RID: 279
		internal const string IDS_ERROR_INVALIDREPORTNAME = "IDS_ERROR_INVALIDREPORTNAME";

		// Token: 0x04000118 RID: 280
		internal const string IDS_ERROR_INVALID_CE_URI = "IDS_ERROR_INVALID_CE_URI";

		// Token: 0x04000119 RID: 281
		internal const string IDS_ERROR_DESERIALIZATIONFAILED = "IDS_ERROR_DESERIALIZATIONFAILED";

		// Token: 0x0400011A RID: 282
		internal const string IDS_ERROR_NOFILEPATH = "IDS_ERROR_NOFILEPATH";

		// Token: 0x0400011B RID: 283
		internal const string IDS_ERROR_LOADCRPEFAIL = "IDS_ERROR_LOADCRPEFAIL";

		// Token: 0x0400011C RID: 284
		internal const string IDS_ERROR_LICENSEOVERLIMIT = "IDS_ERROR_LICENSEOVERLIMIT";

		// Token: 0x0400011D RID: 285
		internal const string IDS_ERROR_CANNOTSAVE = "IDS_ERROR_CANNOTSAVE";

		// Token: 0x0400011E RID: 286
		internal const string IDS_ERROR_STRINGTOOLONG = "IDS_ERROR_STRINGTOOLONG";

		// Token: 0x0400011F RID: 287
		internal const string IDS_ERROR_LOGONFAILED = "IDS_ERROR_LOGONFAILED";

		// Token: 0x04000120 RID: 288
		internal const string IDS_ERROR_INVALIDSORTNUMBER = "IDS_ERROR_INVALIDSORTNUMBER";

		// Token: 0x04000121 RID: 289
		internal const string IDS_ERROR_INVALIDREPORTPARTID = "IDS_ERROR_INVALIDREPORTPARTID";

		// Token: 0x04000122 RID: 290
		internal const string IDS_ERROR_INVALID_REPORT_PART = "IDS_ERROR_INVALID_REPORT_PART";

		// Token: 0x04000123 RID: 291
		internal const string IDS_ERROR_INTERNALERROR = "IDS_ERROR_INTERNALERROR";

		// Token: 0x04000124 RID: 292
		internal const string IDS_ERROR_CANNOTSETTOPBOTTOMN = "IDS_ERROR_CANNOTSETTOPBOTTOMN";

		// Token: 0x04000125 RID: 293
		internal const string IDS_ERROR_INVALIDDECIMAL = "IDS_ERROR_INVALIDDECIMAL";

		// Token: 0x04000126 RID: 294
		internal const string IDS_ERROR_INVALIDFIELDNAME = "IDS_ERROR_INVALIDFIELDNAME";

		// Token: 0x04000127 RID: 295
		internal const string IDS_ERROR_INVALIDTABLENAME = "IDS_ERROR_INVALIDTABLENAME";

		// Token: 0x04000128 RID: 296
		internal const string IDS_ERROR_PARAMETERCURRENTVALUE = "IDS_ERROR_PARAMETERCURRENTVALUE";

		// Token: 0x04000129 RID: 297
		internal const string IDS_ERROR_INVALIDROOTDIR = "IDS_ERROR_INVALIDROOTDIR";

		// Token: 0x0400012A RID: 298
		internal const string IDS_ERROR_INVALIDKEYCODE = "IDS_ERROR_INVALIDKEYCODE";

		// Token: 0x0400012B RID: 299
		internal const string IDS_ERROR_MISSING_KEYCODE_DLL = "IDS_ERROR_MISSING_KEYCODE_DLL";

		// Token: 0x0400012C RID: 300
		internal const string IDS_ERROR_MISSING_KEYCODE_REGISTRY_SETTING = "IDS_ERROR_MISSING_KEYCODE_REGISTRY_SETTING";

		// Token: 0x0400012D RID: 301
		internal const string IDS_ERROR_KEYCODE_DLL_CLSID_NOT_FOUND = "IDS_ERROR_KEYCODE_DLL_CLSID_NOT_FOUND";

		// Token: 0x0400012E RID: 302
		internal const string IDS_ERROR_OBSOLETEWIDTHPROPERTY = "IDS_ERROR_OBSOLETEWIDTHPROPERTY";

		// Token: 0x0400012F RID: 303
		internal const string IDS_ERROR_OBSOLETEHEIGHTPROPERTY = "IDS_ERROR_OBSOLETEHEIGHTPROPERTY";

		// Token: 0x04000130 RID: 304
		internal const string IDS_ERROR_NEED_TO_USE_OLD_COMPLUS_ENGINE = "IDS_ERROR_NEED_TO_USE_OLD_COMPLUS_ENGINE";

		// Token: 0x04000131 RID: 305
		internal const string IDS_ERROR_REPORTNOTINMANIFESTRESOURCES = "IDS_ERROR_REPORTNOTINMANIFESTRESOURCES";

		// Token: 0x04000132 RID: 306
		internal const string IDS_ERROR_NOT_SUPPORTED = "IDS_ERROR_NOT_SUPPORTED";

		// Token: 0x04000133 RID: 307
		internal const string IDS_ERROR_EXPORT_DLL_NOT_FOUND = "IDS_ERROR_EXPORT_DLL_NOT_FOUND";

		// Token: 0x04000134 RID: 308
		internal const string IDS_ERROR_INVALID_EXPORT_FORMAT = "IDS_ERROR_INVALID_EXPORT_FORMAT";

		// Token: 0x04000135 RID: 309
		internal const string IDS_ERROR_NOT_SUPPORTED_BY_SUBREPORT = "IDS_ERROR_NOT_SUPPORTED_BY_SUBREPORT";

		// Token: 0x04000136 RID: 310
		internal const string IDS_ERROR_REPORT_HAS_NO_TABLES = "IDS_ERROR_REPORT_HAS_NO_TABLES";

		// Token: 0x04000137 RID: 311
		internal const string IDS_ERROR_INVALID_DATASOURCE = "IDS_ERROR_INVALID_DATASOURCE";

		// Token: 0x04000138 RID: 312
		internal const string IDS_ERROR_PARAMETER_NOT_IMPLEMENTED = "IDS_ERROR_PARAMETER_NOT_IMPLEMENTED";

		// Token: 0x04000139 RID: 313
		internal const string IDS_ERROR_EXPORT_TO_RESPONSE_IN_HTML_FORMAT_NOT_SUPPORTED = "IDS_ERROR_EXPORT_TO_RESPONSE_IN_HTML_FORMAT_NOT_SUPPORTED";

		// Token: 0x0400013A RID: 314
		internal const string IDS_ERROR_INVALIDGROUP = "IDS_ERROR_INVALIDGROUP";

		// Token: 0x0400013B RID: 315
		internal const string IDS_ERROR_SETDATASOURCE_OLEDBDATAREADER_NOT_SUPPORTED = "IDS_ERROR_SETDATASOURCE_OLEDBDATAREADER_NOT_SUPPORTED";

		// Token: 0x0400013C RID: 316
		internal const string IDS_ERROR_CR_RUNTIME_NOT_INSTALLED = "IDS_ERROR_CR_RUNTIME_NOT_INSTALLED";

		// Token: 0x0400013D RID: 317
		internal const string IDS_MSG_NOPRINTER = "IDS_MSG_NOPRINTER";

		// Token: 0x0400013E RID: 318
		internal const string IDS_MSG_PRINTOPTIONS = "IDS_MSG_PRINTOPTIONS";

		// Token: 0x0400013F RID: 319
		internal const string IDS_MSG_SECOND = "IDS_MSG_SECOND";

		// Token: 0x04000140 RID: 320
		internal const string IDS_MSG_SECONDS = "IDS_MSG_SECONDS";

		// Token: 0x04000141 RID: 321
		internal const string IDS_MSG_LICENCE_EXCEEDED = "IDS_MSG_LICENCE_EXCEEDED";

		// Token: 0x04000142 RID: 322
		internal const string IDS_EVENTLOG_SOURCE = "IDS_EVENTLOG_SOURCE";

		// Token: 0x04000143 RID: 323
		internal const string IDS_EXCEPTION_NO_REPORT_FILENAME = "IDS_EXCEPTION_NO_REPORT_FILENAME";

		// Token: 0x04000144 RID: 324
		internal const string IDS_EXCEPTION_SESSIONNOTINITIALIZED = "IDS_EXCEPTION_SESSIONNOTINITIALIZED";

		// Token: 0x04000145 RID: 325
		internal const string IDS_EXCEPTION_ENTERPRISELOGONFAILED = "IDS_EXCEPTION_ENTERPRISELOGONFAILED";

		// Token: 0x04000146 RID: 326
		internal const string IDS_EXCEPTION_XMLSERIALIZATIONFAILED = "IDS_EXCEPTION_XMLSERIALIZATIONFAILED";

		// Token: 0x04000147 RID: 327
		internal const string IDS_EXCEPTION_BADENTERPRISELOGONINFO = "IDS_EXCEPTION_BADENTERPRISELOGONINFO";

		// Token: 0x04000148 RID: 328
		internal const string IDS_EXCEPTION_CE_NOT_FOUND = "IDS_EXCEPTION_CE_NOT_FOUND";

		// Token: 0x04000149 RID: 329
		internal const string IDS_EXCEPTION_REPORTCLIENTDOCUMENT_ACCESS_VIOLATION = "IDS_EXCEPTION_REPORTCLIENTDOCUMENT_ACCESS_VIOLATION";

		// Token: 0x0400014A RID: 330
		internal const string IDS_DOCURIEDITOR_FILTER = "IDS_DOCURIEDITOR_FILTER";

		// Token: 0x0400014B RID: 331
		internal const string IDS_OPENFILEDIALOG_TITLE = "IDS_OPENFILEDIALOG_TITLE";

		// Token: 0x0400014C RID: 332
		internal const string IDS_ENTRPT_APSSERVER = "IDS_ENTRPT_APSSERVER";

		// Token: 0x0400014D RID: 333
		internal const string IDS_ENTRPT_USERNAME = "IDS_ENTRPT_USERNAME";

		// Token: 0x0400014E RID: 334
		internal const string IDS_ENTRPT_PASSWORD = "IDS_ENTRPT_PASSWORD";

		// Token: 0x0400014F RID: 335
		internal const string IDS_ENTRPT_AUTHTYPE = "IDS_ENTRPT_AUTHTYPE";

		// Token: 0x04000150 RID: 336
		internal const string IDS_REPORTDATAVIEW_GROUPPATH = "IDS_REPORTDATAVIEW_GROUPPATH";

		// Token: 0x04000151 RID: 337
		internal const string IDS_REPORTDATAVIEW_TOSTRINGFORMAT = "IDS_REPORTDATAVIEW_TOSTRINGFORMAT";

		// Token: 0x04000152 RID: 338
		internal const string IDS_REPORTDATAVIEW_COLUMNS = "IDS_REPORTDATAVIEW_COLUMNS";

		// Token: 0x04000153 RID: 339
		internal const string IDS_REPORTDATAVIEW_REPORT = "IDS_REPORTDATAVIEW_REPORT";

		// Token: 0x04000154 RID: 340
		private static CREngineRes loader = null;

		// Token: 0x04000155 RID: 341
		private ResourceManager resources;

		// Token: 0x04000156 RID: 342
		private static Hashtable resourcesTable;

		// Token: 0x04000157 RID: 343
		private static string globalResourcePath = ConfigurationManager.AppSettings["globalResourcePath"];

		// Token: 0x04000158 RID: 344
		private static string RESOURCE_FILE_NAME;

		// Token: 0x04000159 RID: 345
		private static object writerLock;
	}
}
