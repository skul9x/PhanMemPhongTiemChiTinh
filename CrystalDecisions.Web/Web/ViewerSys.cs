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

namespace CrystalDecisions.Web
{
	// Token: 0x0200001F RID: 31
	internal class ViewerSys
	{
		// Token: 0x0600024A RID: 586 RVA: 0x0000F6CC File Offset: 0x0000E6CC
		static ViewerSys()
		{
			ViewerSys.resourcesTable = new Hashtable();
			FileIOPermission fileIOPermission = new FileIOPermission(PermissionState.Unrestricted);
			fileIOPermission.Assert();
			ViewerSys.RESOURCE_FILE_NAME = typeof(ViewerSys).Assembly.GetName().Name;
			ViewerSys.writerLock = new object();
		}

		// Token: 0x0600024B RID: 587 RVA: 0x0000F735 File Offset: 0x0000E735
		private ViewerSys()
		{
			this.resources = new ResourceManager("CrystalDecisions.Web.ViewerSys", base.GetType().Module.Assembly);
		}

		// Token: 0x0600024C RID: 588 RVA: 0x0000F760 File Offset: 0x0000E760
		private static ViewerSys GetLoader()
		{
			if (ViewerSys.loader == null)
			{
				lock (ViewerSys.writerLock)
				{
					if (ViewerSys.loader == null)
					{
						ViewerSys.loader = new ViewerSys();
					}
				}
			}
			return ViewerSys.loader;
		}

		// Token: 0x0600024D RID: 589 RVA: 0x0000F7D0 File Offset: 0x0000E7D0
		[DummyPermission(SecurityAction.Demand)]
		private static ResourceManager getResourceManager(CultureInfo keyInfo)
		{
			ResourceManager resourceManager = null;
			if (ViewerSys.resourcesTable.Contains(keyInfo))
			{
				resourceManager = (ResourceManager)ViewerSys.resourcesTable[keyInfo];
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
				if (ViewerSys.globalResourcePath != null)
				{
					arrayList.Add(Path.Combine(ViewerSys.globalResourcePath, name));
					if (flag)
					{
						arrayList.Add(Path.Combine(ViewerSys.globalResourcePath, name2));
					}
				}
				foreach (object obj in arrayList)
				{
					string path2 = (string)obj;
					resourceManager = ViewerSys.loadResource(ViewerSys.RESOURCE_FILE_NAME, path2);
					if (resourceManager != null)
					{
						break;
					}
				}
			}
			if (resourceManager == null)
			{
				ViewerSys viewerSys = ViewerSys.GetLoader();
				if (viewerSys != null)
				{
					resourceManager = viewerSys.resources;
				}
				lock (ViewerSys.writerLock)
				{
					if (!ViewerSys.resourcesTable.Contains(keyInfo))
					{
						ViewerSys.resourcesTable.Add(keyInfo, resourceManager);
					}
					else
					{
						resourceManager = (ResourceManager)ViewerSys.resourcesTable[keyInfo];
					}
				}
			}
			else if (!ViewerSys.resourcesTable.Contains(keyInfo))
			{
				lock (ViewerSys.writerLock)
				{
					if (!ViewerSys.resourcesTable.Contains(keyInfo))
					{
						ViewerSys.resourcesTable.Add(keyInfo, resourceManager);
					}
					else
					{
						resourceManager = (ResourceManager)ViewerSys.resourcesTable[keyInfo];
					}
				}
			}
			return resourceManager;
		}

		// Token: 0x0600024E RID: 590 RVA: 0x0000FA88 File Offset: 0x0000EA88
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

		// Token: 0x0600024F RID: 591 RVA: 0x0000FB04 File Offset: 0x0000EB04
		public static string GetString(string name, params object[] args)
		{
			return ViewerSys.GetString(SharedUtils.GetClientCulture(), name, args);
		}

		// Token: 0x06000250 RID: 592 RVA: 0x0000FB24 File Offset: 0x0000EB24
		public static string GetString(CultureInfo culture, string name, params object[] args)
		{
			string text = (string)ViewerSys.getResourceValue(name, culture);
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

		// Token: 0x06000251 RID: 593 RVA: 0x0000FB64 File Offset: 0x0000EB64
		public static string GetString(string name)
		{
			return ViewerSys.GetString(SharedUtils.GetClientCulture(), name);
		}

		// Token: 0x06000252 RID: 594 RVA: 0x0000FB84 File Offset: 0x0000EB84
		public static string GetString(CultureInfo culture, string name)
		{
			string result = "";
			object resourceValue = ViewerSys.getResourceValue(name, culture);
			if (resourceValue is string)
			{
				result = (string)resourceValue;
			}
			return result;
		}

		// Token: 0x06000253 RID: 595 RVA: 0x0000FBC0 File Offset: 0x0000EBC0
		public static bool GetBoolean(string name)
		{
			return ViewerSys.GetBoolean(SharedUtils.GetClientCulture(), name);
		}

		// Token: 0x06000254 RID: 596 RVA: 0x0000FBE0 File Offset: 0x0000EBE0
		public static bool GetBoolean(CultureInfo culture, string name)
		{
			bool result = false;
			object resourceValue = ViewerSys.getResourceValue(name, culture);
			if (resourceValue is bool)
			{
				result = (bool)resourceValue;
			}
			return result;
		}

		// Token: 0x06000255 RID: 597 RVA: 0x0000FC18 File Offset: 0x0000EC18
		public static char GetChar(string name)
		{
			return ViewerSys.GetChar(SharedUtils.GetClientCulture(), name);
		}

		// Token: 0x06000256 RID: 598 RVA: 0x0000FC38 File Offset: 0x0000EC38
		public static char GetChar(CultureInfo culture, string name)
		{
			char result = '\0';
			object resourceValue = ViewerSys.getResourceValue(name, culture);
			if (resourceValue is char)
			{
				result = (char)resourceValue;
			}
			return result;
		}

		// Token: 0x06000257 RID: 599 RVA: 0x0000FC70 File Offset: 0x0000EC70
		public static byte GetByte(string name)
		{
			return ViewerSys.GetByte(SharedUtils.GetClientCulture(), name);
		}

		// Token: 0x06000258 RID: 600 RVA: 0x0000FC90 File Offset: 0x0000EC90
		public static byte GetByte(CultureInfo culture, string name)
		{
			byte result = 0;
			object resourceValue = ViewerSys.getResourceValue(name, culture);
			if (resourceValue is byte)
			{
				result = (byte)resourceValue;
			}
			return result;
		}

		// Token: 0x06000259 RID: 601 RVA: 0x0000FCC8 File Offset: 0x0000ECC8
		public static short GetShort(string name)
		{
			return ViewerSys.GetShort(SharedUtils.GetClientCulture(), name);
		}

		// Token: 0x0600025A RID: 602 RVA: 0x0000FCE8 File Offset: 0x0000ECE8
		public static short GetShort(CultureInfo culture, string name)
		{
			short result = 0;
			object resourceValue = ViewerSys.getResourceValue(name, culture);
			if (resourceValue is short)
			{
				result = (short)resourceValue;
			}
			return result;
		}

		// Token: 0x0600025B RID: 603 RVA: 0x0000FD20 File Offset: 0x0000ED20
		public static int GetInt(string name)
		{
			return ViewerSys.GetInt(SharedUtils.GetClientCulture(), name);
		}

		// Token: 0x0600025C RID: 604 RVA: 0x0000FD40 File Offset: 0x0000ED40
		public static int GetInt(CultureInfo culture, string name)
		{
			int result = 0;
			object resourceValue = ViewerSys.getResourceValue(name, culture);
			if (resourceValue is int)
			{
				result = (int)resourceValue;
			}
			return result;
		}

		// Token: 0x0600025D RID: 605 RVA: 0x0000FD78 File Offset: 0x0000ED78
		public static long GetLong(string name)
		{
			return ViewerSys.GetLong(SharedUtils.GetClientCulture(), name);
		}

		// Token: 0x0600025E RID: 606 RVA: 0x0000FD98 File Offset: 0x0000ED98
		public static long GetLong(CultureInfo culture, string name)
		{
			long result = 0L;
			object resourceValue = ViewerSys.getResourceValue(name, culture);
			if (resourceValue is long)
			{
				result = (long)resourceValue;
			}
			return result;
		}

		// Token: 0x0600025F RID: 607 RVA: 0x0000FDD0 File Offset: 0x0000EDD0
		public static float GetFloat(string name)
		{
			return ViewerSys.GetFloat(SharedUtils.GetClientCulture(), name);
		}

		// Token: 0x06000260 RID: 608 RVA: 0x0000FDF0 File Offset: 0x0000EDF0
		public static float GetFloat(CultureInfo culture, string name)
		{
			float result = 0f;
			object resourceValue = ViewerSys.getResourceValue(name, culture);
			if (resourceValue is float)
			{
				result = (float)resourceValue;
			}
			return result;
		}

		// Token: 0x06000261 RID: 609 RVA: 0x0000FE2C File Offset: 0x0000EE2C
		public static double GetDouble(string name)
		{
			return ViewerSys.GetDouble(SharedUtils.GetClientCulture(), name);
		}

		// Token: 0x06000262 RID: 610 RVA: 0x0000FE4C File Offset: 0x0000EE4C
		public static double GetDouble(CultureInfo culture, string name)
		{
			double result = 0.0;
			object resourceValue = ViewerSys.getResourceValue(name, culture);
			if (resourceValue is double)
			{
				result = (double)resourceValue;
			}
			return result;
		}

		// Token: 0x06000263 RID: 611 RVA: 0x0000FE8C File Offset: 0x0000EE8C
		public static object GetObject(string name)
		{
			return ViewerSys.GetObject(SharedUtils.GetClientCulture(), name);
		}

		// Token: 0x06000264 RID: 612 RVA: 0x0000FEAC File Offset: 0x0000EEAC
		public static object GetObject(CultureInfo culture, string name)
		{
			return ViewerSys.getResourceValue(name, culture);
		}

		// Token: 0x06000265 RID: 613 RVA: 0x0000FEC8 File Offset: 0x0000EEC8
		private static object getResourceValue(string name, CultureInfo culture)
		{
			ResourceManager resourceManager = ViewerSys.getResourceManager(culture);
			object @object = resourceManager.GetObject(name, culture);
			if (@object == null)
			{
				ViewerSys viewerSys = ViewerSys.GetLoader();
				if (viewerSys != null)
				{
					ResourceManager resourceManager2 = viewerSys.resources;
					@object = resourceManager2.GetObject(name, culture);
				}
			}
			return @object;
		}

		// Token: 0x0400014E RID: 334
		internal const string ID_Search = "ID_Search";

		// Token: 0x0400014F RID: 335
		internal const string ID_FirstPage = "ID_FirstPage";

		// Token: 0x04000150 RID: 336
		internal const string ID_PrevPage = "ID_PrevPage";

		// Token: 0x04000151 RID: 337
		internal const string ID_NextPage = "ID_NextPage";

		// Token: 0x04000152 RID: 338
		internal const string ID_LastPage = "ID_LastPage";

		// Token: 0x04000153 RID: 339
		internal const string ID_GotoPage = "ID_GotoPage";

		// Token: 0x04000154 RID: 340
		internal const string ID_Up = "ID_Up";

		// Token: 0x04000155 RID: 341
		internal const string ID_Refresh = "ID_Refresh";

		// Token: 0x04000156 RID: 342
		internal const string ID_Zoom = "ID_Zoom";

		// Token: 0x04000157 RID: 343
		internal const string ID_PoweredByCrystal = "ID_PoweredByCrystal";

		// Token: 0x04000158 RID: 344
		internal const string ID_ViewList = "ID_ViewList";

		// Token: 0x04000159 RID: 345
		internal const string ID_GoToGroupTree = "ID_GoToGroupTree";

		// Token: 0x0400015A RID: 346
		internal const string ID_GoToPageContent = "ID_GoToPageContent";

		// Token: 0x0400015B RID: 347
		internal const string ID_ReportFileNameEditorTitle = "ID_ReportFileNameEditorTitle";

		// Token: 0x0400015C RID: 348
		internal const string ID_ReportFileNameEditorFilter = "ID_ReportFileNameEditorFilter";

		// Token: 0x0400015D RID: 349
		internal const string ID_CrystalReportViewerName = "ID_CrystalReportViewerName";

		// Token: 0x0400015E RID: 350
		internal const string ID_NoReportSource = "ID_NoReportSource";

		// Token: 0x0400015F RID: 351
		internal const string ID_NoReportSourceID = "ID_NoReportSourceID";

		// Token: 0x04000160 RID: 352
		internal const string ID_NoReportParts = "ID_NoReportParts";

		// Token: 0x04000161 RID: 353
		internal const string ID_NoData = "ID_NoData";

		// Token: 0x04000162 RID: 354
		internal const string ID_InvalidReportParts = "ID_InvalidReportParts";

		// Token: 0x04000163 RID: 355
		internal const string ID_NoParameterFields = "ID_NoParameterFields";

		// Token: 0x04000164 RID: 356
		internal const string ID_NoLogOnInfos = "ID_NoLogOnInfos";

		// Token: 0x04000165 RID: 357
		internal const string ID_SearchEnd = "ID_SearchEnd";

		// Token: 0x04000166 RID: 358
		internal const string ID_Of = "ID_Of";

		// Token: 0x04000167 RID: 359
		internal const string ID_UnknownLastPageNumberSign = "ID_UnknownLastPageNumberSign";

		// Token: 0x04000168 RID: 360
		internal const string ID_Print = "ID_Print";

		// Token: 0x04000169 RID: 361
		internal const string ID_ShowGroupTree = "ID_ShowGroupTree";

		// Token: 0x0400016A RID: 362
		internal const string ID_Export = "ID_Export";

		// Token: 0x0400016B RID: 363
		internal const string ID_Local_File_Ext = "ID_Local_File_Ext";

		// Token: 0x0400016C RID: 364
		internal const string ID_UntitleFilename = "ID_UntitleFilename";

		// Token: 0x0400016D RID: 365
		internal const string ID_Category_Render = "ID_Category_Render";

		// Token: 0x0400016E RID: 366
		internal const string ID_Category_Toolbar = "ID_Category_Toolbar";

		// Token: 0x0400016F RID: 367
		internal const string ID_Category_GroupTree = "ID_Category_GroupTree";

		// Token: 0x04000170 RID: 368
		internal const string ID_MainReport = "ID_MainReport";

		// Token: 0x04000171 RID: 369
		internal const string ID_UnknownView = "ID_UnknownView";

		// Token: 0x04000172 RID: 370
		internal const string ID_ReportSourceClassFactoryNameDescr = "ID_ReportSourceClassFactoryNameDescr";

		// Token: 0x04000173 RID: 371
		internal const string ID_EnterpriseLogonDescr = "ID_EnterpriseLogonDescr";

		// Token: 0x04000174 RID: 372
		internal const string ID_ReportSourceDescr = "ID_ReportSourceDescr";

		// Token: 0x04000175 RID: 373
		internal const string ID_ReportSourceIDDescr = "ID_ReportSourceIDDescr";

		// Token: 0x04000176 RID: 374
		internal const string ID_SeparatePagesDescr = "ID_SeparatePagesDescr";

		// Token: 0x04000177 RID: 375
		internal const string ID_PageToTreeRatioDescr = "ID_PageToTreeRatioDescr";

		// Token: 0x04000178 RID: 376
		internal const string ID_DisplayGroupTreeDescr = "ID_DisplayGroupTreeDescr";

		// Token: 0x04000179 RID: 377
		internal const string ID_DisplayPageDescr = "ID_DisplayPageDescr";

		// Token: 0x0400017A RID: 378
		internal const string ID_DisplayToolbarDescr = "ID_DisplayToolbarDescr";

		// Token: 0x0400017B RID: 379
		internal const string ID_ClientTargetDescr = "ID_ClientTargetDescr";

		// Token: 0x0400017C RID: 380
		internal const string ID_HasPageNavigationButtonsDescr = "ID_HasPageNavigationButtonsDescr";

		// Token: 0x0400017D RID: 381
		internal const string ID_HasGotoPageButtonDescr = "ID_HasGotoPageButtonDescr";

		// Token: 0x0400017E RID: 382
		internal const string ID_HasSearchButtonDescr = "ID_HasSearchButtonDescr";

		// Token: 0x0400017F RID: 383
		internal const string ID_HasLevelUpButtonDescr = "ID_HasLevelUpButtonDescr";

		// Token: 0x04000180 RID: 384
		internal const string ID_HasRefreshButtonDescr = "ID_HasRefreshButtonDescr";

		// Token: 0x04000181 RID: 385
		internal const string ID_HasPrintButtonDescr = "ID_HasPrintButtonDescr";

		// Token: 0x04000182 RID: 386
		internal const string ID_HasExportButtonDescr = "ID_HasExportButtonDescr";

		// Token: 0x04000183 RID: 387
		internal const string ID_HasToggleGroupTreeButtonDescr = "ID_HasToggleGroupTreeButtonDescr";

		// Token: 0x04000184 RID: 388
		internal const string ID_HasCrystalLogoDescr = "ID_HasCrystalLogoDescr";

		// Token: 0x04000185 RID: 389
		internal const string ID_BestFitPageDescr = "ID_BestFitPageDescr";

		// Token: 0x04000186 RID: 390
		internal const string ID_SelectionFormulaDescr = "ID_SelectionFormulaDescr";

		// Token: 0x04000187 RID: 391
		internal const string ID_ViewTimeSelectionFormulaDescr = "ID_ViewTimeSelectionFormulaDescr";

		// Token: 0x04000188 RID: 392
		internal const string ID_ParameterFieldInfoDescr = "ID_ParameterFieldInfoDescr";

		// Token: 0x04000189 RID: 393
		internal const string ID_LogOnInfoDescr = "ID_LogOnInfoDescr";

		// Token: 0x0400018A RID: 394
		internal const string ID_ZoomFactorDescr = "ID_ZoomFactorDescr";

		// Token: 0x0400018B RID: 395
		internal const string ID_HasZoomButtonDescr = "ID_HasZoomButtonDescr";

		// Token: 0x0400018C RID: 396
		internal const string ID_HasViewListDescr = "ID_HasViewListDescr";

		// Token: 0x0400018D RID: 397
		internal const string ID_EnableDrillDownDescr = "ID_EnableDrillDownDescr";

		// Token: 0x0400018E RID: 398
		internal const string ID_HyperlinkTargetDescr = "ID_HyperlinkTargetDescr";

		// Token: 0x0400018F RID: 399
		internal const string ID_DrilldownTargetDescr = "ID_DrilldownTargetDescr";

		// Token: 0x04000190 RID: 400
		internal const string ID_ReportPartsDescr = "ID_ReportPartsDescr";

		// Token: 0x04000191 RID: 401
		internal const string ID_RecordNumberDescr = "ID_RecordNumberDescr";

		// Token: 0x04000192 RID: 402
		internal const string ID_RotateSectionsDescr = "ID_RotateSectionsDescr";

		// Token: 0x04000193 RID: 403
		internal const string ID_HasBorderDescr = "ID_HasBorderDescr";

		// Token: 0x04000194 RID: 404
		internal const string ID_PersistLayoutDescr = "ID_PersistLayoutDescr";

		// Token: 0x04000195 RID: 405
		internal const string ID_ReportTitleDescr = "ID_ReportTitleDescr";

		// Token: 0x04000196 RID: 406
		internal const string ID_IsDisplayTitleDescr = "ID_IsDisplayTitleDescr";

		// Token: 0x04000197 RID: 407
		internal const string ID_IsDisplayHeaderDescr = "ID_IsDisplayHeaderDescr";

		// Token: 0x04000198 RID: 408
		internal const string ID_HasPageNavigationLinksDescr = "ID_HasPageNavigationLinksDescr";

		// Token: 0x04000199 RID: 409
		internal const string ID_ShowAllPageIds = "ID_ShowAllPageIds";

		// Token: 0x0400019A RID: 410
		internal const string ID_GroupTreeFormatDescr = "ID_GroupTreeFormatDescr";

		// Token: 0x0400019B RID: 411
		internal const string ID_ToolbarStyleDescr = "ID_ToolbarStyleDescr";

		// Token: 0x0400019C RID: 412
		internal const string ID_PrintModeDescr = "ID_PrintModeDescr";

		// Token: 0x0400019D RID: 413
		internal const string ID_AutoDataBindDescr = "ID_AutoDataBindDescr";

		// Token: 0x0400019E RID: 414
		internal const string ID_EnableDatabaseLogonPromptDescr = "ID_EnableDatabaseLogonPromptDescr";

		// Token: 0x0400019F RID: 415
		internal const string ID_EnableParameterPromptDescr = "ID_EnableParameterPromptDescr";

		// Token: 0x040001A0 RID: 416
		internal const string ID_ExportFormatTypeDescr = "ID_ExportFormatTypeDescr";

		// Token: 0x040001A1 RID: 417
		internal const string ID_ReuseParameterValuesOnRefreshDescr = "ID_ReuseParameterValuesOnRefreshDescr";

		// Token: 0x040001A2 RID: 418
		internal const string ID_EnableToolTipsDescr = "ID_EnableToolTipsDescr";

		// Token: 0x040001A3 RID: 419
		internal const string ID_CssFilenameDescr = "ID_CssFilenameDescr";

		// Token: 0x040001A4 RID: 420
		internal const string ID_CacheDurationDescr = "ID_CacheDurationDescr";

		// Token: 0x040001A5 RID: 421
		internal const string ID_CacheExpirationPolicyDescr = "ID_CacheExpirationPolicyDescr";

		// Token: 0x040001A6 RID: 422
		internal const string ID_EnableCachingDescr = "ID_EnableCachingDescr";

		// Token: 0x040001A7 RID: 423
		internal const string ID_ReportPropertyDescr = "ID_ReportPropertyDescr";

		// Token: 0x040001A8 RID: 424
		internal const string ID_DataSourcesDescr = "ID_DataSourcesDescr";

		// Token: 0x040001A9 RID: 425
		internal const string ID_ParameterCollectionDescr = "ID_ParameterCollectionDescr";

		// Token: 0x040001AA RID: 426
		internal const string ID_FileNameDescr = "ID_FileNameDescr";

		// Token: 0x040001AB RID: 427
		internal const string ID_TREE_IMAGE_FOLDER_URL = "ID_TREE_IMAGE_FOLDER_URL";

		// Token: 0x040001AC RID: 428
		internal const string ID_TOOLBAR_IMAGE_FOLDER_URL = "ID_TOOLBAR_IMAGE_FOLDER_URL";

		// Token: 0x040001AD RID: 429
		internal const string ID_UseBrowserLocale = "ID_UseBrowserLocale";

		// Token: 0x040001AE RID: 430
		internal const string ID_CrystalReportSourceDescr = "ID_CrystalReportSourceDescr";

		// Token: 0x040001AF RID: 431
		internal const string ID_CrystalReportSourceDisplayName = "ID_CrystalReportSourceDisplayName";

		// Token: 0x040001B0 RID: 432
		internal const string ID_OnNavigateDescr = "ID_OnNavigateDescr";

		// Token: 0x040001B1 RID: 433
		internal const string ID_OnSearchDescr = "ID_OnSearchDescr";

		// Token: 0x040001B2 RID: 434
		internal const string ID_OnSubreportDrillDownDescr = "ID_OnSubreportDrillDownDescr";

		// Token: 0x040001B3 RID: 435
		internal const string ID_OnRefreshDescr = "ID_OnRefreshDescr";

		// Token: 0x040001B4 RID: 436
		internal const string ID_OnZoomDescr = "ID_OnZoomDescr";

		// Token: 0x040001B5 RID: 437
		internal const string ID_OnDrillDescr = "ID_OnDrillDescr";

		// Token: 0x040001B6 RID: 438
		internal const string ID_OnReportPartBookmarkNavigationDescr = "ID_OnReportPartBookmarkNavigationDescr";

		// Token: 0x040001B7 RID: 439
		internal const string ID_OnBeforeRenderDescr = "ID_OnBeforeRenderDescr";

		// Token: 0x040001B8 RID: 440
		internal const string ID_OnAfterRenderDescr = "ID_OnAfterRenderDescr";

		// Token: 0x040001B9 RID: 441
		internal const string ID_OnBeforeRenderObjectDescr = "ID_OnBeforeRenderObjectDescr";

		// Token: 0x040001BA RID: 442
		internal const string ID_OnAfterRenderObjectDescr = "ID_OnAfterRenderObjectDescr";

		// Token: 0x040001BB RID: 443
		internal const string ID_OnBeforeRenderContentDescr = "ID_OnBeforeRenderContentDescr";

		// Token: 0x040001BC RID: 444
		internal const string ID_OnAfterRenderContentDescr = "ID_OnAfterRenderContentDescr";

		// Token: 0x040001BD RID: 445
		internal const string ID_OnRenderScriptDescr = "ID_OnRenderScriptDescr";

		// Token: 0x040001BE RID: 446
		internal const string ID_OnRenderStyleDescr = "ID_OnRenderStyleDescr";

		// Token: 0x040001BF RID: 447
		internal const string ID_OnFieldDrillDescr = "ID_OnFieldDrillDescr";

		// Token: 0x040001C0 RID: 448
		internal const string ID_OnChartDrillDescr = "ID_OnChartDrillDescr";

		// Token: 0x040001C1 RID: 449
		internal const string ID_OnEventErrorDescr = "ID_OnEventErrorDescr";

		// Token: 0x040001C2 RID: 450
		internal const string ID_OnDataSourceChangedDescr = "ID_OnDataSourceChangedDescr";

		// Token: 0x040001C3 RID: 451
		internal const string ID_OnFileNameChangedDescr = "ID_OnFileNameChangedDescr";

		// Token: 0x040001C4 RID: 452
		internal const string ID_OnReportChangedDescr = "ID_OnReportChangedDescr";

		// Token: 0x040001C5 RID: 453
		internal const string ID_InvalidPageToTreeRatioErr = "ID_InvalidPageToTreeRatioErr";

		// Token: 0x040001C6 RID: 454
		internal const string ID_InvalidPageErr = "ID_InvalidPageErr";

		// Token: 0x040001C7 RID: 455
		internal const string ID_InvalidGroupTreeErr = "ID_InvalidGroupTreeErr";

		// Token: 0x040001C8 RID: 456
		internal const string ID_GroupTreeRenderErr = "ID_GroupTreeRenderErr";

		// Token: 0x040001C9 RID: 457
		internal const string ID_PageRenderErr = "ID_PageRenderErr";

		// Token: 0x040001CA RID: 458
		internal const string ID_FailToGetReportSource = "ID_FailToGetReportSource";

		// Token: 0x040001CB RID: 459
		internal const string ID_InvalidPageZoomFactorErr = "ID_InvalidPageZoomFactorErr";

		// Token: 0x040001CC RID: 460
		internal const string ID_GetPageErr = "ID_GetPageErr";

		// Token: 0x040001CD RID: 461
		internal const string ID_GetTotallerErr = "ID_GetTotallerErr";

		// Token: 0x040001CE RID: 462
		internal const string ID_InvalidReportSourceErr = "ID_InvalidReportSourceErr";

		// Token: 0x040001CF RID: 463
		internal const string ID_ReportSourceRestoreErr = "ID_ReportSourceRestoreErr";

		// Token: 0x040001D0 RID: 464
		internal const string ID_NullReportSourceStateErr = "ID_NullReportSourceStateErr";

		// Token: 0x040001D1 RID: 465
		internal const string ID_NullReportSourceStateStringLengthErr = "ID_NullReportSourceStateStringLengthErr";

		// Token: 0x040001D2 RID: 466
		internal const string ID_UnsupportExportFormatErr = "ID_UnsupportExportFormatErr";

		// Token: 0x040001D3 RID: 467
		internal const string ID_ControlMustBeInForm = "ID_ControlMustBeInForm";

		// Token: 0x040001D4 RID: 468
		internal const string ID_InvalidExportOptions = "ID_InvalidExportOptions";

		// Token: 0x040001D5 RID: 469
		internal const string ID_InvalidBatchSize = "ID_InvalidBatchSize";

		// Token: 0x040001D6 RID: 470
		internal const string ID_RepPartNavThroughWebServNotSupported = "ID_RepPartNavThroughWebServNotSupported";

		// Token: 0x040001D7 RID: 471
		internal const string ID_LogonPromptNotSupported = "ID_LogonPromptNotSupported";

		// Token: 0x040001D8 RID: 472
		internal const string ID_ParamPromptNotSupported = "ID_ParamPromptNotSupported";

		// Token: 0x040001D9 RID: 473
		internal const string ID_TableNotFound = "ID_TableNotFound";

		// Token: 0x040001DA RID: 474
		internal const string ID_ControlWithReportSourceIDDoesntExist = "ID_ControlWithReportSourceIDDoesntExist";

		// Token: 0x040001DB RID: 475
		internal const string ID_ControlWithReportSourceIDIsntReportSource = "ID_ControlWithReportSourceIDIsntReportSource";

		// Token: 0x040001DC RID: 476
		internal const string ID_Category_Data = "ID_Category_Data";

		// Token: 0x040001DD RID: 477
		internal const string ID_Category_Misc = "ID_Category_Misc";

		// Token: 0x040001DE RID: 478
		internal const string ID_Category_Cache = "ID_Category_Cache";

		// Token: 0x040001DF RID: 479
		private static ViewerSys loader = null;

		// Token: 0x040001E0 RID: 480
		private ResourceManager resources;

		// Token: 0x040001E1 RID: 481
		private static Hashtable resourcesTable;

		// Token: 0x040001E2 RID: 482
		private static string globalResourcePath = ConfigurationManager.AppSettings["globalResourcePath"];

		// Token: 0x040001E3 RID: 483
		private static string RESOURCE_FILE_NAME;

		// Token: 0x040001E4 RID: 484
		private static object writerLock;
	}
}
