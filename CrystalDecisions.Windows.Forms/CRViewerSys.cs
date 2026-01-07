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

namespace CrystalDecisions.Windows.Forms
{
	// Token: 0x02000031 RID: 49
	internal class CRViewerSys
	{
		// Token: 0x060002BC RID: 700 RVA: 0x00011304 File Offset: 0x00010304
		static CRViewerSys()
		{
			CRViewerSys.resourcesTable = new Hashtable();
			FileIOPermission fileIOPermission = new FileIOPermission(PermissionState.Unrestricted);
			fileIOPermission.Assert();
			CRViewerSys.RESOURCE_FILE_NAME = typeof(CRViewerSys).Assembly.GetName().Name;
			CRViewerSys.writerLock = new object();
		}

		// Token: 0x060002BD RID: 701 RVA: 0x0001136D File Offset: 0x0001036D
		private CRViewerSys()
		{
			this.resources = new ResourceManager("CrystalDecisions.Windows.Forms.CRViewerSys", base.GetType().Module.Assembly);
		}

		// Token: 0x060002BE RID: 702 RVA: 0x00011398 File Offset: 0x00010398
		private static CRViewerSys GetLoader()
		{
			if (CRViewerSys.loader == null)
			{
				lock (CRViewerSys.writerLock)
				{
					if (CRViewerSys.loader == null)
					{
						CRViewerSys.loader = new CRViewerSys();
					}
				}
			}
			return CRViewerSys.loader;
		}

		// Token: 0x060002BF RID: 703 RVA: 0x00011408 File Offset: 0x00010408
		[DummyPermission(SecurityAction.Demand)]
		private static ResourceManager getResourceManager(CultureInfo keyInfo)
		{
			ResourceManager resourceManager = null;
			if (CRViewerSys.resourcesTable.Contains(keyInfo))
			{
				resourceManager = (ResourceManager)CRViewerSys.resourcesTable[keyInfo];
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
				if (CRViewerSys.globalResourcePath != null)
				{
					arrayList.Add(Path.Combine(CRViewerSys.globalResourcePath, name));
					if (flag)
					{
						arrayList.Add(Path.Combine(CRViewerSys.globalResourcePath, name2));
					}
				}
				foreach (object obj in arrayList)
				{
					string path2 = (string)obj;
					resourceManager = CRViewerSys.loadResource(CRViewerSys.RESOURCE_FILE_NAME, path2);
					if (resourceManager != null)
					{
						break;
					}
				}
			}
			if (resourceManager == null)
			{
				CRViewerSys crviewerSys = CRViewerSys.GetLoader();
				if (crviewerSys != null)
				{
					resourceManager = crviewerSys.resources;
				}
				lock (CRViewerSys.writerLock)
				{
					if (!CRViewerSys.resourcesTable.Contains(keyInfo))
					{
						CRViewerSys.resourcesTable.Add(keyInfo, resourceManager);
					}
					else
					{
						resourceManager = (ResourceManager)CRViewerSys.resourcesTable[keyInfo];
					}
				}
			}
			else if (!CRViewerSys.resourcesTable.Contains(keyInfo))
			{
				lock (CRViewerSys.writerLock)
				{
					if (!CRViewerSys.resourcesTable.Contains(keyInfo))
					{
						CRViewerSys.resourcesTable.Add(keyInfo, resourceManager);
					}
					else
					{
						resourceManager = (ResourceManager)CRViewerSys.resourcesTable[keyInfo];
					}
				}
			}
			return resourceManager;
		}

		// Token: 0x060002C0 RID: 704 RVA: 0x000116C0 File Offset: 0x000106C0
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

		// Token: 0x060002C1 RID: 705 RVA: 0x0001173C File Offset: 0x0001073C
		public static string GetString(string name, params object[] args)
		{
			return CRViewerSys.GetString(SharedUtils.GetClientCulture(), name, args);
		}

		// Token: 0x060002C2 RID: 706 RVA: 0x0001175C File Offset: 0x0001075C
		public static string GetString(CultureInfo culture, string name, params object[] args)
		{
			string text = (string)CRViewerSys.getResourceValue(name, culture);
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

		// Token: 0x060002C3 RID: 707 RVA: 0x0001179C File Offset: 0x0001079C
		public static string GetString(string name)
		{
			return CRViewerSys.GetString(SharedUtils.GetClientCulture(), name);
		}

		// Token: 0x060002C4 RID: 708 RVA: 0x000117BC File Offset: 0x000107BC
		public static string GetString(CultureInfo culture, string name)
		{
			string result = "";
			object resourceValue = CRViewerSys.getResourceValue(name, culture);
			if (resourceValue is string)
			{
				result = (string)resourceValue;
			}
			return result;
		}

		// Token: 0x060002C5 RID: 709 RVA: 0x000117F8 File Offset: 0x000107F8
		public static bool GetBoolean(string name)
		{
			return CRViewerSys.GetBoolean(SharedUtils.GetClientCulture(), name);
		}

		// Token: 0x060002C6 RID: 710 RVA: 0x00011818 File Offset: 0x00010818
		public static bool GetBoolean(CultureInfo culture, string name)
		{
			bool result = false;
			object resourceValue = CRViewerSys.getResourceValue(name, culture);
			if (resourceValue is bool)
			{
				result = (bool)resourceValue;
			}
			return result;
		}

		// Token: 0x060002C7 RID: 711 RVA: 0x00011850 File Offset: 0x00010850
		public static char GetChar(string name)
		{
			return CRViewerSys.GetChar(SharedUtils.GetClientCulture(), name);
		}

		// Token: 0x060002C8 RID: 712 RVA: 0x00011870 File Offset: 0x00010870
		public static char GetChar(CultureInfo culture, string name)
		{
			char result = '\0';
			object resourceValue = CRViewerSys.getResourceValue(name, culture);
			if (resourceValue is char)
			{
				result = (char)resourceValue;
			}
			return result;
		}

		// Token: 0x060002C9 RID: 713 RVA: 0x000118A8 File Offset: 0x000108A8
		public static byte GetByte(string name)
		{
			return CRViewerSys.GetByte(SharedUtils.GetClientCulture(), name);
		}

		// Token: 0x060002CA RID: 714 RVA: 0x000118C8 File Offset: 0x000108C8
		public static byte GetByte(CultureInfo culture, string name)
		{
			byte result = 0;
			object resourceValue = CRViewerSys.getResourceValue(name, culture);
			if (resourceValue is byte)
			{
				result = (byte)resourceValue;
			}
			return result;
		}

		// Token: 0x060002CB RID: 715 RVA: 0x00011900 File Offset: 0x00010900
		public static short GetShort(string name)
		{
			return CRViewerSys.GetShort(SharedUtils.GetClientCulture(), name);
		}

		// Token: 0x060002CC RID: 716 RVA: 0x00011920 File Offset: 0x00010920
		public static short GetShort(CultureInfo culture, string name)
		{
			short result = 0;
			object resourceValue = CRViewerSys.getResourceValue(name, culture);
			if (resourceValue is short)
			{
				result = (short)resourceValue;
			}
			return result;
		}

		// Token: 0x060002CD RID: 717 RVA: 0x00011958 File Offset: 0x00010958
		public static int GetInt(string name)
		{
			return CRViewerSys.GetInt(SharedUtils.GetClientCulture(), name);
		}

		// Token: 0x060002CE RID: 718 RVA: 0x00011978 File Offset: 0x00010978
		public static int GetInt(CultureInfo culture, string name)
		{
			int result = 0;
			object resourceValue = CRViewerSys.getResourceValue(name, culture);
			if (resourceValue is int)
			{
				result = (int)resourceValue;
			}
			return result;
		}

		// Token: 0x060002CF RID: 719 RVA: 0x000119B0 File Offset: 0x000109B0
		public static long GetLong(string name)
		{
			return CRViewerSys.GetLong(SharedUtils.GetClientCulture(), name);
		}

		// Token: 0x060002D0 RID: 720 RVA: 0x000119D0 File Offset: 0x000109D0
		public static long GetLong(CultureInfo culture, string name)
		{
			long result = 0L;
			object resourceValue = CRViewerSys.getResourceValue(name, culture);
			if (resourceValue is long)
			{
				result = (long)resourceValue;
			}
			return result;
		}

		// Token: 0x060002D1 RID: 721 RVA: 0x00011A08 File Offset: 0x00010A08
		public static float GetFloat(string name)
		{
			return CRViewerSys.GetFloat(SharedUtils.GetClientCulture(), name);
		}

		// Token: 0x060002D2 RID: 722 RVA: 0x00011A28 File Offset: 0x00010A28
		public static float GetFloat(CultureInfo culture, string name)
		{
			float result = 0f;
			object resourceValue = CRViewerSys.getResourceValue(name, culture);
			if (resourceValue is float)
			{
				result = (float)resourceValue;
			}
			return result;
		}

		// Token: 0x060002D3 RID: 723 RVA: 0x00011A64 File Offset: 0x00010A64
		public static double GetDouble(string name)
		{
			return CRViewerSys.GetDouble(SharedUtils.GetClientCulture(), name);
		}

		// Token: 0x060002D4 RID: 724 RVA: 0x00011A84 File Offset: 0x00010A84
		public static double GetDouble(CultureInfo culture, string name)
		{
			double result = 0.0;
			object resourceValue = CRViewerSys.getResourceValue(name, culture);
			if (resourceValue is double)
			{
				result = (double)resourceValue;
			}
			return result;
		}

		// Token: 0x060002D5 RID: 725 RVA: 0x00011AC4 File Offset: 0x00010AC4
		public static object GetObject(string name)
		{
			return CRViewerSys.GetObject(SharedUtils.GetClientCulture(), name);
		}

		// Token: 0x060002D6 RID: 726 RVA: 0x00011AE4 File Offset: 0x00010AE4
		public static object GetObject(CultureInfo culture, string name)
		{
			return CRViewerSys.getResourceValue(name, culture);
		}

		// Token: 0x060002D7 RID: 727 RVA: 0x00011B00 File Offset: 0x00010B00
		private static object getResourceValue(string name, CultureInfo culture)
		{
			ResourceManager resourceManager = CRViewerSys.getResourceManager(culture);
			object @object = resourceManager.GetObject(name, culture);
			if (@object == null)
			{
				CRViewerSys crviewerSys = CRViewerSys.GetLoader();
				if (crviewerSys != null)
				{
					ResourceManager resourceManager2 = crviewerSys.resources;
					@object = resourceManager2.GetObject(name, culture);
				}
			}
			return @object;
		}

		// Token: 0x040000E8 RID: 232
		internal const string ID_HELP_ABOUT = "ID_HELP_ABOUT";

		// Token: 0x040000E9 RID: 233
		internal const string ID_VIEW_GROUPTREE = "ID_VIEW_GROUPTREE";

		// Token: 0x040000EA RID: 234
		internal const string ID_SEARCH = "ID_SEARCH";

		// Token: 0x040000EB RID: 235
		internal const string ID_GOTOPAGE = "ID_GOTOPAGE";

		// Token: 0x040000EC RID: 236
		internal const string ID_FIRSTPAGE = "ID_FIRSTPAGE";

		// Token: 0x040000ED RID: 237
		internal const string ID_PREVPAGE = "ID_PREVPAGE";

		// Token: 0x040000EE RID: 238
		internal const string ID_NEXTPAGE = "ID_NEXTPAGE";

		// Token: 0x040000EF RID: 239
		internal const string ID_LASTPAGE = "ID_LASTPAGE";

		// Token: 0x040000F0 RID: 240
		internal const string ID_PAGENUMBER = "ID_PAGENUMBER";

		// Token: 0x040000F1 RID: 241
		internal const string ID_VIEW_TOOLBAR = "ID_VIEW_TOOLBAR";

		// Token: 0x040000F2 RID: 242
		internal const string ID_PRINT = "ID_PRINT";

		// Token: 0x040000F3 RID: 243
		internal const string ID_SELECTEXPERT = "ID_SELECTEXPERT";

		// Token: 0x040000F4 RID: 244
		internal const string ID_CLOSE = "ID_CLOSE";

		// Token: 0x040000F5 RID: 245
		internal const string ID_STOP = "ID_STOP";

		// Token: 0x040000F6 RID: 246
		internal const string ID_REFRESH = "ID_REFRESH";

		// Token: 0x040000F7 RID: 247
		internal const string ID_EXPORT = "ID_EXPORT";

		// Token: 0x040000F8 RID: 248
		internal const string ID_SEARCH_EXPERT = "ID_SEARCH_EXPERT";

		// Token: 0x040000F9 RID: 249
		internal const string ID_ZOOM = "ID_ZOOM";

		// Token: 0x040000FA RID: 250
		internal const string ID_ZOOMING = "ID_ZOOMING";

		// Token: 0x040000FB RID: 251
		internal const string ID_SELECTION_COPY = "ID_SELECTION_COPY";

		// Token: 0x040000FC RID: 252
		internal const string ID_OF = "ID_OF";

		// Token: 0x040000FD RID: 253
		internal const string ID_EDIT_REPORT_SOURCE = "ID_EDIT_REPORT_SOURCE";

		// Token: 0x040000FE RID: 254
		internal const string ID_ENTER_REPORT_SOURCE = "ID_ENTER_REPORT_SOURCE";

		// Token: 0x040000FF RID: 255
		internal const string ID_EDIT = "ID_EDIT";

		// Token: 0x04000100 RID: 256
		internal const string ID_NONE = "ID_NONE";

		// Token: 0x04000101 RID: 257
		internal const string ID_BROWSE = "ID_BROWSE";

		// Token: 0x04000102 RID: 258
		internal const string ID_OPEN_REPORT_DIALOG_TITLE = "ID_OPEN_REPORT_DIALOG_TITLE";

		// Token: 0x04000103 RID: 259
		internal const string ID_OPEN_REPORT_DIALOG_FILTER = "ID_OPEN_REPORT_DIALOG_FILTER";

		// Token: 0x04000104 RID: 260
		internal const string IDC_ZOOMCOMBO = "IDC_ZOOMCOMBO";

		// Token: 0x04000105 RID: 261
		internal const string IDC_SEARCHCOMBO = "IDC_SEARCHCOMBO";

		// Token: 0x04000106 RID: 262
		internal const string IDC_PROGRESSBAR = "IDC_PROGRESSBAR";

		// Token: 0x04000107 RID: 263
		internal const string IDC_PAGENUMBER = "IDC_PAGENUMBER";

		// Token: 0x04000108 RID: 264
		internal const string IDC_GROUPTREE = "IDC_GROUPTREE";

		// Token: 0x04000109 RID: 265
		internal const string IDC_VALUE_OR_BOOLEAN_LABEL = "IDC_VALUE_OR_BOOLEAN_LABEL";

		// Token: 0x0400010A RID: 266
		internal const string IDC_PARAMETERFIELDS_LABEL = "IDC_PARAMETERFIELDS_LABEL";

		// Token: 0x0400010B RID: 267
		internal const string IDC_END_OF_RANGE_LABEL = "IDC_END_OF_RANGE_LABEL";

		// Token: 0x0400010C RID: 268
		internal const string IDC_START_OF_RANGE_LABEL = "IDC_START_OF_RANGE_LABEL";

		// Token: 0x0400010D RID: 269
		internal const string IDC_END_LABEL = "IDC_END_LABEL";

		// Token: 0x0400010E RID: 270
		internal const string IDC_START_LABEL = "IDC_START_LABEL";

		// Token: 0x0400010F RID: 271
		internal const string IDC_VALUE_START_LABEL = "IDC_VALUE_START_LABEL";

		// Token: 0x04000110 RID: 272
		internal const string IDC_CHECK_NULLVALUE = "IDC_CHECK_NULLVALUE";

		// Token: 0x04000111 RID: 273
		internal const string IDC_DELETE_VALUE = "IDC_DELETE_VALUE";

		// Token: 0x04000112 RID: 274
		internal const string IDCANCEL = "IDCANCEL";

		// Token: 0x04000113 RID: 275
		internal const string IDOK = "IDOK";

		// Token: 0x04000114 RID: 276
		internal const string IDC_ADD_VALUE_OR_BOOLEAN = "IDC_ADD_VALUE_OR_BOOLEAN";

		// Token: 0x04000115 RID: 277
		internal const string IDC_ADD_RANGE_VALUES = "IDC_ADD_RANGE_VALUES";

		// Token: 0x04000116 RID: 278
		internal const string IDC_NO_UPPER_BOUND = "IDC_NO_UPPER_BOUND";

		// Token: 0x04000117 RID: 279
		internal const string IDC_NO_LOWER_BOUND = "IDC_NO_LOWER_BOUND";

		// Token: 0x04000118 RID: 280
		internal const string IDC_PICKDEFAULTS = "IDC_PICKDEFAULTS";

		// Token: 0x04000119 RID: 281
		internal const string IDC_FINDWHAT_LABEL = "IDC_FINDWHAT_LABEL";

		// Token: 0x0400011A RID: 282
		internal const string IDC_FINDNEXT = "IDC_FINDNEXT";

		// Token: 0x0400011B RID: 283
		internal const string IDC_PAGENUMBER_LABEL = "IDC_PAGENUMBER_LABEL";

		// Token: 0x0400011C RID: 284
		internal const string IDC_ZOOMING_LABEL = "IDC_ZOOMING_LABEL";

		// Token: 0x0400011D RID: 285
		internal const string IDS_CRYSTALREPORT = "IDS_CRYSTALREPORT";

		// Token: 0x0400011E RID: 286
		internal const string IDS_MSG_TITLE = "IDS_MSG_TITLE";

		// Token: 0x0400011F RID: 287
		internal const string IDS_PREVIEW = "IDS_PREVIEW";

		// Token: 0x04000120 RID: 288
		internal const string IDS_LOADING = "IDS_LOADING";

		// Token: 0x04000121 RID: 289
		internal const string IDS_PAGE_WIDTH = "IDS_PAGE_WIDTH";

		// Token: 0x04000122 RID: 290
		internal const string IDS_WHOLE_PAGE = "IDS_WHOLE_PAGE";

		// Token: 0x04000123 RID: 291
		internal const string IDS_CUSTOMIZE = "IDS_CUSTOMIZE";

		// Token: 0x04000124 RID: 292
		internal const string IDS_DRILLDOWN = "IDS_DRILLDOWN";

		// Token: 0x04000125 RID: 293
		internal const string IDS_TEXT = "IDS_TEXT";

		// Token: 0x04000126 RID: 294
		internal const string IDS_FIELD = "IDS_FIELD";

		// Token: 0x04000127 RID: 295
		internal const string IDS_MSG_STRINGNOTFOUND = "IDS_MSG_STRINGNOTFOUND";

		// Token: 0x04000128 RID: 296
		internal const string IDS_MSG_COULDNOTSTARTPRINTJOB = "IDS_MSG_COULDNOTSTARTPRINTJOB";

		// Token: 0x04000129 RID: 297
		internal const string IDS_ERR_BUSY = "IDS_ERR_BUSY";

		// Token: 0x0400012A RID: 298
		internal const string IDS_ERR_INDEX_RANGE = "IDS_ERR_INDEX_RANGE";

		// Token: 0x0400012B RID: 299
		internal const string IDS_ERR_GROUP_INFO = "IDS_ERR_GROUP_INFO";

		// Token: 0x0400012C RID: 300
		internal const string IDS_NEXT = "IDS_NEXT";

		// Token: 0x0400012D RID: 301
		internal const string IDS_FINISH = "IDS_FINISH";

		// Token: 0x0400012E RID: 302
		internal const string IDS_MSG_NO_RPT_NAME = "IDS_MSG_NO_RPT_NAME";

		// Token: 0x0400012F RID: 303
		internal const string IDS_PAGEN_SYMBOL = "IDS_PAGEN_SYMBOL";

		// Token: 0x04000130 RID: 304
		internal const string IDS_ERR_LOAD_EXPORT = "IDS_ERR_LOAD_EXPORT";

		// Token: 0x04000131 RID: 305
		internal const string IDS_ERR_EXPORT_FAILED = "IDS_ERR_EXPORT_FAILED";

		// Token: 0x04000132 RID: 306
		internal const string IDS_EXPORT_COMPLETED = "IDS_EXPORT_COMPLETED";

		// Token: 0x04000133 RID: 307
		internal const string IDS_CONTENTS = "IDS_CONTENTS";

		// Token: 0x04000134 RID: 308
		internal const string IDS_ORIENTATION_MSG = "IDS_ORIENTATION_MSG";

		// Token: 0x04000135 RID: 309
		internal const string IDS_USER_ID_PROMPT = "IDS_USER_ID_PROMPT";

		// Token: 0x04000136 RID: 310
		internal const string IDS_PROMPT_TEXT = "IDS_PROMPT_TEXT";

		// Token: 0x04000137 RID: 311
		internal const string IDS_DB_LOGON_PROMPT = "IDS_DB_LOGON_PROMPT";

		// Token: 0x04000138 RID: 312
		internal const string IDS_CANCEL_PROMPT_MSG = "IDS_CANCEL_PROMPT_MSG";

		// Token: 0x04000139 RID: 313
		internal const string IDS_DB_LOGON_FOR_SUB = "IDS_DB_LOGON_FOR_SUB";

		// Token: 0x0400013A RID: 314
		internal const string IDS_PROMPT_MSG = "IDS_PROMPT_MSG";

		// Token: 0x0400013B RID: 315
		internal const string IDS_DEL_DRILL = "IDS_DEL_DRILL";

		// Token: 0x0400013C RID: 316
		internal const string IDS_NUMBER = "IDS_NUMBER";

		// Token: 0x0400013D RID: 317
		internal const string IDS_CURRENCY = "IDS_CURRENCY";

		// Token: 0x0400013E RID: 318
		internal const string IDS_DATE = "IDS_DATE";

		// Token: 0x0400013F RID: 319
		internal const string IDS_TIME = "IDS_TIME";

		// Token: 0x04000140 RID: 320
		internal const string IDS_BOOLEAN = "IDS_BOOLEAN";

		// Token: 0x04000141 RID: 321
		internal const string IDS_DATETIME = "IDS_DATETIME";

		// Token: 0x04000142 RID: 322
		internal const string IDS_MEMO = "IDS_MEMO";

		// Token: 0x04000143 RID: 323
		internal const string IDS_STRING = "IDS_STRING";

		// Token: 0x04000144 RID: 324
		internal const string IDS_MAP = "IDS_MAP";

		// Token: 0x04000145 RID: 325
		internal const string IDS_TEXTOBJECT = "IDS_TEXTOBJECT";

		// Token: 0x04000146 RID: 326
		internal const string IDS_CROSSTAB = "IDS_CROSSTAB";

		// Token: 0x04000147 RID: 327
		internal const string IDS_CHART = "IDS_CHART";

		// Token: 0x04000148 RID: 328
		internal const string IDS_BLOB = "IDS_BLOB";

		// Token: 0x04000149 RID: 329
		internal const string IDS_INPLACE_SUBREPORT = "IDS_INPLACE_SUBREPORT";

		// Token: 0x0400014A RID: 330
		internal const string IDS_OLEOBJECT = "IDS_OLEOBJECT";

		// Token: 0x0400014B RID: 331
		internal const string IDS_SECTION = "IDS_SECTION";

		// Token: 0x0400014C RID: 332
		internal const string IDS_OLAP_GRID = "IDS_OLAP_GRID";

		// Token: 0x0400014D RID: 333
		internal const string IDS_GROUP_HEADER = "IDS_GROUP_HEADER";

		// Token: 0x0400014E RID: 334
		internal const string IDS_GROUP_FOOTER = "IDS_GROUP_FOOTER";

		// Token: 0x0400014F RID: 335
		internal const string IDS_REPORT_HEADER = "IDS_REPORT_HEADER";

		// Token: 0x04000150 RID: 336
		internal const string IDS_REPORT_FOOTER = "IDS_REPORT_FOOTER";

		// Token: 0x04000151 RID: 337
		internal const string IDS_PAGE_HEADER = "IDS_PAGE_HEADER";

		// Token: 0x04000152 RID: 338
		internal const string IDS_PAGE_FOOTER = "IDS_PAGE_FOOTER";

		// Token: 0x04000153 RID: 339
		internal const string IDS_DETAIL = "IDS_DETAIL";

		// Token: 0x04000154 RID: 340
		internal const string IDS_FREEZE_PANE = "IDS_FREEZE_PANE";

		// Token: 0x04000155 RID: 341
		internal const string IDS_UNFREEZE_PANE = "IDS_UNFREEZE_PANE";

		// Token: 0x04000156 RID: 342
		internal const string IDS_PROMPTPARAM_DLGTITLE = "IDS_PROMPTPARAM_DLGTITLE";

		// Token: 0x04000157 RID: 343
		internal const string IDS_ENTERSEARCHSTRING = "IDS_ENTERSEARCHSTRING";

		// Token: 0x04000158 RID: 344
		internal const string IDS_FINISH_SEARCHING = "IDS_FINISH_SEARCHING";

		// Token: 0x04000159 RID: 345
		internal const string IDS_ENTERPAGENUMBER = "IDS_ENTERPAGENUMBER";

		// Token: 0x0400015A RID: 346
		internal const string IDS_ENTERZOOMFACTOR = "IDS_ENTERZOOMFACTOR";

		// Token: 0x0400015B RID: 347
		internal const string IDS_MAIN_REPORT = "IDS_MAIN_REPORT";

		// Token: 0x0400015C RID: 348
		internal const string IDS_FILEFILTER_RPT = "IDS_FILEFILTER_RPT";

		// Token: 0x0400015D RID: 349
		internal const string IDS_FILEFILTER_DOC = "IDS_FILEFILTER_DOC";

		// Token: 0x0400015E RID: 350
		internal const string IDS_FILEFILTER_XLS = "IDS_FILEFILTER_XLS";

		// Token: 0x0400015F RID: 351
		internal const string IDS_FILEFILTER_RECORD_XLS = "IDS_FILEFILTER_RECORD_XLS";

		// Token: 0x04000160 RID: 352
		internal const string IDS_FILEFILTER_RTF = "IDS_FILEFILTER_RTF";

		// Token: 0x04000161 RID: 353
		internal const string IDS_FILEFILTER_PDF = "IDS_FILEFILTER_PDF";

		// Token: 0x04000162 RID: 354
		internal const string IDS_FILEFILTER_HTML32 = "IDS_FILEFILTER_HTML32";

		// Token: 0x04000163 RID: 355
		internal const string IDS_FILEFILTER_HTML40 = "IDS_FILEFILTER_HTML40";

		// Token: 0x04000164 RID: 356
		internal const string IDS_DRILL_DOWN = "IDS_DRILL_DOWN";

		// Token: 0x04000165 RID: 357
		internal const string IDS_REPORTOBJECT = "IDS_REPORTOBJECT";

		// Token: 0x04000166 RID: 358
		internal const string IDS_TRY_AGAIN = "IDS_TRY_AGAIN";

		// Token: 0x04000167 RID: 359
		internal const string IDS_LOGON_FAILED = "IDS_LOGON_FAILED";

		// Token: 0x04000168 RID: 360
		internal const string IDS_MISSING_PARAMETERFIELD_CURRENTVALUE = "IDS_MISSING_PARAMETERFIELD_CURRENTVALUE";

		// Token: 0x04000169 RID: 361
		internal const string IDS_CURRENT_PAGENUMBER = "IDS_CURRENT_PAGENUMBER";

		// Token: 0x0400016A RID: 362
		internal const string IDS_TOTAL_PAGENUMBER = "IDS_TOTAL_PAGENUMBER";

		// Token: 0x0400016B RID: 363
		internal const string IDS_ZOOM_FACTOR = "IDS_ZOOM_FACTOR";

		// Token: 0x0400016C RID: 364
		internal const string IDS_ZOOM_FACTOR_DEFAULT = "IDS_ZOOM_FACTOR_DEFAULT";

		// Token: 0x0400016D RID: 365
		internal const string IDS_EXCEPTION_DOCUMENTMANAGER_INITDOCUMENTMANAGER = "IDS_EXCEPTION_DOCUMENTMANAGER_INITDOCUMENTMANAGER";

		// Token: 0x0400016E RID: 366
		internal const string IDS_EXCEPTION_DOCUMENTMANAGER_ADDREPORT = "IDS_EXCEPTION_DOCUMENTMANAGER_ADDREPORT";

		// Token: 0x0400016F RID: 367
		internal const string IDS_EXCEPTION_MAINREPORTDOCUMENT_GETPAGE = "IDS_EXCEPTION_MAINREPORTDOCUMENT_GETPAGE";

		// Token: 0x04000170 RID: 368
		internal const string IDS_EXCEPTION_MAINREPORTDOCUMENT_GETGROUPTREEFROMENGINE = "IDS_EXCEPTION_MAINREPORTDOCUMENT_GETGROUPTREEFROMENGINE";

		// Token: 0x04000171 RID: 369
		internal const string IDS_EXCEPTION_MAINREPORTDOCUMENT_GETLASTPAGENUMBERFROMENGINE = "IDS_EXCEPTION_MAINREPORTDOCUMENT_GETLASTPAGENUMBERFROMENGINE";

		// Token: 0x04000172 RID: 370
		internal const string IDS_EXCEPTION_MAINREPORTDOCUMENT_REFRESH = "IDS_EXCEPTION_MAINREPORTDOCUMENT_REFRESH";

		// Token: 0x04000173 RID: 371
		internal const string IDS_EXCEPTION_MAINREPORTDOCUMENT_GETGROUPINFOFORDRILLONGRAPH = "IDS_EXCEPTION_MAINREPORTDOCUMENT_GETGROUPINFOFORDRILLONGRAPH";

		// Token: 0x04000174 RID: 372
		internal const string IDS_EXCEPTION_REPORTDOCUMENT_GETDRILLDOWNDOCUMENT = "IDS_EXCEPTION_REPORTDOCUMENT_GETDRILLDOWNDOCUMENT";

		// Token: 0x04000175 RID: 373
		internal const string IDS_EXCEPTION_REPORTDOCUMENTBASE_GETLASTPAGENUMBER = "IDS_EXCEPTION_REPORTDOCUMENTBASE_GETLASTPAGENUMBER";

		// Token: 0x04000176 RID: 374
		internal const string IDS_EXCEPTION_REPORTDOCUMENTBASE_GETPAGE = "IDS_EXCEPTION_REPORTDOCUMENTBASE_GETPAGE";

		// Token: 0x04000177 RID: 375
		internal const string IDS_EXCEPTION_REPORTDOCUMENTBASE_DRILLDOWNGRAPH = "IDS_EXCEPTION_REPORTDOCUMENTBASE_DRILLDOWNGRAPH";

		// Token: 0x04000178 RID: 376
		internal const string IDS_EXCEPTION_REPORTDOCUMENTBASE_GETGROUPTREE = "IDS_EXCEPTION_REPORTDOCUMENTBASE_GETGROUPTREE";

		// Token: 0x04000179 RID: 377
		internal const string IDS_EXCEPTION_REPORTDOCUMENTBASE_FINDGROUP = "IDS_EXCEPTION_REPORTDOCUMENTBASE_FINDGROUP";

		// Token: 0x0400017A RID: 378
		internal const string IDS_EXCEPTION_REPORTDOCUMENTBASE_FINDTEXT = "IDS_EXCEPTION_REPORTDOCUMENTBASE_FINDTEXT";

		// Token: 0x0400017B RID: 379
		internal const string IDS_EXCEPTION_REPORTDOCUMENTBASE_EXPORT = "IDS_EXCEPTION_REPORTDOCUMENTBASE_EXPORT";

		// Token: 0x0400017C RID: 380
		internal const string IDS_EXCEPTION_REPORTGROUPTREE_INITREPORTGROUPTREE = "IDS_EXCEPTION_REPORTGROUPTREE_INITREPORTGROUPTREE";

		// Token: 0x0400017D RID: 381
		internal const string IDS_EXCEPTION_TOOLTIPCAPTIONDUPLICATE = "IDS_EXCEPTION_TOOLTIPCAPTIONDUPLICATE";

		// Token: 0x0400017E RID: 382
		internal const string IDS_EXCEPTION_TOOLBARBASE_INDEXOUTOFRANGE = "IDS_EXCEPTION_TOOLBARBASE_INDEXOUTOFRANGE";

		// Token: 0x0400017F RID: 383
		internal const string IDS_EXCEPTION_TOOLBARBASE_INVALIDTOOLTIP = "IDS_EXCEPTION_TOOLBARBASE_INVALIDTOOLTIP";

		// Token: 0x04000180 RID: 384
		internal const string IDS_EXCEPTION_NULL_HOST = "IDS_EXCEPTION_NULL_HOST";

		// Token: 0x04000181 RID: 385
		internal const string IDS_EXCEPTION_NULL_EXTENSIBILITYSERVICE = "IDS_EXCEPTION_NULL_EXTENSIBILITYSERVICE";

		// Token: 0x04000182 RID: 386
		internal const string IDS_EXCEPTION_NULL_PROJECT = "IDS_EXCEPTION_NULL_PROJECT";

		// Token: 0x04000183 RID: 387
		internal const string IDS_DISPLAY_GROUPTREE_DESCRIPTION = "IDS_DISPLAY_GROUPTREE_DESCRIPTION";

		// Token: 0x04000184 RID: 388
		internal const string IDS_DISPLAY_TOOLBAR_DESCRIPTION = "IDS_DISPLAY_TOOLBAR_DESCRIPTION";

		// Token: 0x04000185 RID: 389
		internal const string IDS_ENBALE_STATUSBAR_DESCRIPTION = "IDS_ENBALE_STATUSBAR_DESCRIPTION";

		// Token: 0x04000186 RID: 390
		internal const string IDS_REPORT_NAME_DESCRIPTION = "IDS_REPORT_NAME_DESCRIPTION";

		// Token: 0x04000187 RID: 391
		internal const string IDS_REPORT_SOURCE_DESCRIPTION = "IDS_REPORT_SOURCE_DESCRIPTION";

		// Token: 0x04000188 RID: 392
		internal const string IDS_DISPLAY_BACKGROUNDEDGE_DESCRIPTION = "IDS_DISPLAY_BACKGROUNDEDGE_DESCRIPTION";

		// Token: 0x04000189 RID: 393
		internal const string IDS_SELECTION_FORMULA_DESCRIPTION = "IDS_SELECTION_FORMULA_DESCRIPTION";

		// Token: 0x0400018A RID: 394
		internal const string IDS_VIEWTIME_SELECTION_FORMULA_DESCRIPTION = "IDS_VIEWTIME_SELECTION_FORMULA_DESCRIPTION";

		// Token: 0x0400018B RID: 395
		internal const string IDS_SHOW_PAGENAVIGATEBUTTONS_DESCRIPTION = "IDS_SHOW_PAGENAVIGATEBUTTONS_DESCRIPTION";

		// Token: 0x0400018C RID: 396
		internal const string IDS_SHOW_GOTOPAGEBUTTON_DESCRIPTION = "IDS_SHOW_GOTOPAGEBUTTON_DESCRIPTION";

		// Token: 0x0400018D RID: 397
		internal const string IDS_SHOW_CLOSEBUTTON_DESCRIPTION = "IDS_SHOW_CLOSEBUTTON_DESCRIPTION";

		// Token: 0x0400018E RID: 398
		internal const string IDS_SHOW_PRINTBUTTON_DESCRIPTION = "IDS_SHOW_PRINTBUTTON_DESCRIPTION";

		// Token: 0x0400018F RID: 399
		internal const string IDS_SHOW_REFRESHBUTTON_DESCRIPTION = "IDS_SHOW_REFRESHBUTTON_DESCRIPTION";

		// Token: 0x04000190 RID: 400
		internal const string IDS_SHOW_EXPORTBUTTON_DESCRIPTION = "IDS_SHOW_EXPORTBUTTON_DESCRIPTION";

		// Token: 0x04000191 RID: 401
		internal const string IDS_SHOW_GROUPTREEBUTTON_DESCRIPTION = "IDS_SHOW_GROUPTREEBUTTON_DESCRIPTION";

		// Token: 0x04000192 RID: 402
		internal const string IDS_SHOW_ZOOMBUTTON_DESCRIPTION = "IDS_SHOW_ZOOMBUTTON_DESCRIPTION";

		// Token: 0x04000193 RID: 403
		internal const string IDS_SHOW_TEXTSEARCHBUTTON_DESCRIPTION = "IDS_SHOW_TEXTSEARCHBUTTON_DESCRIPTION";

		// Token: 0x04000194 RID: 404
		internal const string IDS_ENABLE_DRILLDOWN_DESCRIPTION = "IDS_ENABLE_DRILLDOWN_DESCRIPTION";

		// Token: 0x04000195 RID: 405
		internal const string IDS_ENABLE_TOOLTIP_DESCRIPTION = "IDS_ENABLE_TOOLTIP_DESCRIPTION";

		// Token: 0x04000196 RID: 406
		internal const string ID_OnPageNavigateDescr = "ID_OnPageNavigateDescr";

		// Token: 0x04000197 RID: 407
		internal const string ID_OnSearchDescr = "ID_OnSearchDescr";

		// Token: 0x04000198 RID: 408
		internal const string ID_OnSubreportDrillDownDescr = "ID_OnSubreportDrillDownDescr";

		// Token: 0x04000199 RID: 409
		internal const string ID_OnRefreshDescr = "ID_OnRefreshDescr";

		// Token: 0x0400019A RID: 410
		internal const string ID_OnZoomDescr = "ID_OnZoomDescr";

		// Token: 0x0400019B RID: 411
		internal const string ID_OnDrillDescr = "ID_OnDrillDescr";

		// Token: 0x0400019C RID: 412
		internal const string ID_OnHandleExceptionDescr = "ID_OnHandleExceptionDescr";

		// Token: 0x0400019D RID: 413
		internal const string IDS_LOGINDLG_TITLE = "IDS_LOGINDLG_TITLE";

		// Token: 0x0400019E RID: 414
		internal const string IDS_HELP = "IDS_HELP";

		// Token: 0x0400019F RID: 415
		internal const string IDS_BACK = "IDS_BACK";

		// Token: 0x040001A0 RID: 416
		internal const string IDS_CANCEL = "IDS_CANCEL";

		// Token: 0x040001A1 RID: 417
		internal const string IDS_USEINTEGRATEDSECURITYCHECKBOX = "IDS_USEINTEGRATEDSECURITYCHECKBOX";

		// Token: 0x040001A2 RID: 418
		internal const string IDS_REPORTNAMELABEL = "IDS_REPORTNAMELABEL";

		// Token: 0x040001A3 RID: 419
		internal const string IDS_MAINREPORTLABEL = "IDS_MAINREPORTLABEL";

		// Token: 0x040001A4 RID: 420
		internal const string IDS_TABLENAMELABEL = "IDS_TABLENAMELABEL";

		// Token: 0x040001A5 RID: 421
		internal const string IDS_SERVERNAME = "IDS_SERVERNAME";

		// Token: 0x040001A6 RID: 422
		internal const string IDS_DATABASENAME = "IDS_DATABASENAME";

		// Token: 0x040001A7 RID: 423
		internal const string IDS_LOGINID = "IDS_LOGINID";

		// Token: 0x040001A8 RID: 424
		internal const string IDS_PWD = "IDS_PWD";

		// Token: 0x040001A9 RID: 425
		internal const string IDS_PASSWORDCHAR = "IDS_PASSWORDCHAR";

		// Token: 0x040001AA RID: 426
		internal const string IDS_PROMPTPARAM_DLGTITLE2 = "IDS_PROMPTPARAM_DLGTITLE2";

		// Token: 0x040001AB RID: 427
		internal const string IDS_SINGLE_DISCRETE_EDIT = "IDS_SINGLE_DISCRETE_EDIT";

		// Token: 0x040001AC RID: 428
		internal const string IDS_SINGLE_DISCRETE_PICK = "IDS_SINGLE_DISCRETE_PICK";

		// Token: 0x040001AD RID: 429
		internal const string IDS_SINGLE_DISCRETE_EDIT_AND_PICK = "IDS_SINGLE_DISCRETE_EDIT_AND_PICK";

		// Token: 0x040001AE RID: 430
		internal const string IDS_SINGLE_RANGE_EDIT = "IDS_SINGLE_RANGE_EDIT";

		// Token: 0x040001AF RID: 431
		internal const string IDS_SINGLE_RANGE_PICK = "IDS_SINGLE_RANGE_PICK";

		// Token: 0x040001B0 RID: 432
		internal const string IDS_SINGLE_RANGE_EDIT_AND_PICK = "IDS_SINGLE_RANGE_EDIT_AND_PICK";

		// Token: 0x040001B1 RID: 433
		internal const string IDS_MULTIPLE_DISCRETE_EDIT = "IDS_MULTIPLE_DISCRETE_EDIT";

		// Token: 0x040001B2 RID: 434
		internal const string IDS_MULTIPLE_DISCRETE_PICK = "IDS_MULTIPLE_DISCRETE_PICK";

		// Token: 0x040001B3 RID: 435
		internal const string IDS_MULTIPLE_DISCRETE_EDIT_AND_PICK = "IDS_MULTIPLE_DISCRETE_EDIT_AND_PICK";

		// Token: 0x040001B4 RID: 436
		internal const string IDS_MULTIPLE_RANGE_EDIT = "IDS_MULTIPLE_RANGE_EDIT";

		// Token: 0x040001B5 RID: 437
		internal const string IDS_MULTIPLE_RANGE_PICK = "IDS_MULTIPLE_RANGE_PICK";

		// Token: 0x040001B6 RID: 438
		internal const string IDS_MULTIPLE_RANGE_EDIT_AND_PICK = "IDS_MULTIPLE_RANGE_EDIT_AND_PICK";

		// Token: 0x040001B7 RID: 439
		internal const string IDS_MULTIPLE_BOTH_EDIT = "IDS_MULTIPLE_BOTH_EDIT";

		// Token: 0x040001B8 RID: 440
		internal const string IDS_MULTIPLE_BOTH_PICK = "IDS_MULTIPLE_BOTH_PICK";

		// Token: 0x040001B9 RID: 441
		internal const string IDS_MULTIPLE_BOTH_EDIT_AND_PICK = "IDS_MULTIPLE_BOTH_EDIT_AND_PICK";

		// Token: 0x040001BA RID: 442
		internal const string IDS_PROMPT_RANGE = "IDS_PROMPT_RANGE";

		// Token: 0x040001BB RID: 443
		internal const string IDS_PROMPT_RANGE_STRING = "IDS_PROMPT_RANGE_STRING";

		// Token: 0x040001BC RID: 444
		internal const string IDS_PROMPT_RANGE2 = "IDS_PROMPT_RANGE2";

		// Token: 0x040001BD RID: 445
		internal const string IDS_PROMPT_RANGE_STRING2 = "IDS_PROMPT_RANGE_STRING2";

		// Token: 0x040001BE RID: 446
		internal const string IDS_OK = "IDS_OK";

		// Token: 0x040001BF RID: 447
		internal const string IDC_INCLUDE_LOWER_BOUND = "IDC_INCLUDE_LOWER_BOUND";

		// Token: 0x040001C0 RID: 448
		internal const string IDC_INCLUDE_UPPER_BOUND = "IDC_INCLUDE_UPPER_BOUND";

		// Token: 0x040001C1 RID: 449
		internal const string IDC_RANGE_LABEL = "IDC_RANGE_LABEL";

		// Token: 0x040001C2 RID: 450
		internal const string IDS_AND_LABEL = "IDS_AND_LABEL";

		// Token: 0x040001C3 RID: 451
		internal const string IDC_LABEL_VALUES = "IDC_LABEL_VALUES";

		// Token: 0x040001C4 RID: 452
		internal const string IDS_PT_NUMBER = "IDS_PT_NUMBER";

		// Token: 0x040001C5 RID: 453
		internal const string IDS_PT_CURRENCY = "IDS_PT_CURRENCY";

		// Token: 0x040001C6 RID: 454
		internal const string IDS_PT_BOOLEAN = "IDS_PT_BOOLEAN";

		// Token: 0x040001C7 RID: 455
		internal const string IDS_PT_DATE = "IDS_PT_DATE";

		// Token: 0x040001C8 RID: 456
		internal const string IDS_PT_STRING = "IDS_PT_STRING";

		// Token: 0x040001C9 RID: 457
		internal const string IDS_PT_DATETIME = "IDS_PT_DATETIME";

		// Token: 0x040001CA RID: 458
		internal const string IDS_PT_TIME = "IDS_PT_TIME";

		// Token: 0x040001CB RID: 459
		internal const string IDS_ERROR_PARAMETER_TYPE = "IDS_ERROR_PARAMETER_TYPE";

		// Token: 0x040001CC RID: 460
		internal const string IDS_ERROR_PARAMETER_RANGE = "IDS_ERROR_PARAMETER_RANGE";

		// Token: 0x040001CD RID: 461
		internal const string IDS_ERROR_EMPTY_REPORT_NAME = "IDS_ERROR_EMPTY_REPORT_NAME";

		// Token: 0x040001CE RID: 462
		internal const string IDS_ERROR_PARAMETER_GREATER_THAN_MAX = "IDS_ERROR_PARAMETER_GREATER_THAN_MAX";

		// Token: 0x040001CF RID: 463
		internal const string IDS_ERROR_PARAMETER_LESS_THAN_MIN = "IDS_ERROR_PARAMETER_LESS_THAN_MIN";

		// Token: 0x040001D0 RID: 464
		internal const string IDS_ERROR_INVALID_DATA_SOURCE = "IDS_ERROR_INVALID_DATA_SOURCE";

		// Token: 0x040001D1 RID: 465
		private static CRViewerSys loader = null;

		// Token: 0x040001D2 RID: 466
		private ResourceManager resources;

		// Token: 0x040001D3 RID: 467
		private static Hashtable resourcesTable;

		// Token: 0x040001D4 RID: 468
		private static string globalResourcePath = ConfigurationManager.AppSettings["globalResourcePath"];

		// Token: 0x040001D5 RID: 469
		private static string RESOURCE_FILE_NAME;

		// Token: 0x040001D6 RID: 470
		private static object writerLock;
	}
}
