using System;
using System.Runtime.InteropServices;
using Microsoft.Office.Core;

namespace Microsoft.Office.Interop.Excel
{
	// Token: 0x020003A3 RID: 931
	[ClassInterface(ClassInterfaceType.None)]
	public sealed class AppEvents_SinkHelper : AppEvents
	{
		// Token: 0x06004870 RID: 18544 RVA: 0x00005C8C File Offset: 0x00004C8C
		public void AfterCalculate()
		{
			if (this.m_AfterCalculateDelegate != null)
			{
				this.m_AfterCalculateDelegate();
				return;
			}
		}

		// Token: 0x06004871 RID: 18545 RVA: 0x00005CB8 File Offset: 0x00004CB8
		public void WorkbookRowsetComplete(Workbook A_1, string A_2, string A_3, bool A_4)
		{
			if (this.m_WorkbookRowsetCompleteDelegate != null)
			{
				this.m_WorkbookRowsetCompleteDelegate(A_1, A_2, A_3, A_4);
				return;
			}
		}

		// Token: 0x06004872 RID: 18546 RVA: 0x00005CF4 File Offset: 0x00004CF4
		public void WorkbookAfterXmlExport(Workbook A_1, XmlMap A_2, string A_3, XlXmlExportResult A_4)
		{
			if (this.m_WorkbookAfterXmlExportDelegate != null)
			{
				this.m_WorkbookAfterXmlExportDelegate(A_1, A_2, A_3, A_4);
				return;
			}
		}

		// Token: 0x06004873 RID: 18547 RVA: 0x00005D30 File Offset: 0x00004D30
		public void WorkbookBeforeXmlExport(Workbook A_1, XmlMap A_2, string A_3, ref bool A_4)
		{
			if (this.m_WorkbookBeforeXmlExportDelegate != null)
			{
				this.m_WorkbookBeforeXmlExportDelegate(A_1, A_2, A_3, ref A_4);
				return;
			}
		}

		// Token: 0x06004874 RID: 18548 RVA: 0x00005D6C File Offset: 0x00004D6C
		public void WorkbookAfterXmlImport(Workbook A_1, XmlMap A_2, bool A_3, XlXmlImportResult A_4)
		{
			if (this.m_WorkbookAfterXmlImportDelegate != null)
			{
				this.m_WorkbookAfterXmlImportDelegate(A_1, A_2, A_3, A_4);
				return;
			}
		}

		// Token: 0x06004875 RID: 18549 RVA: 0x00005DA8 File Offset: 0x00004DA8
		public void WorkbookBeforeXmlImport(Workbook A_1, XmlMap A_2, string A_3, bool A_4, ref bool A_5)
		{
			if (this.m_WorkbookBeforeXmlImportDelegate != null)
			{
				this.m_WorkbookBeforeXmlImportDelegate(A_1, A_2, A_3, A_4, ref A_5);
				return;
			}
		}

		// Token: 0x06004876 RID: 18550 RVA: 0x00005DE8 File Offset: 0x00004DE8
		public void WorkbookSync(Workbook A_1, MsoSyncEventType A_2)
		{
			if (this.m_WorkbookSyncDelegate != null)
			{
				this.m_WorkbookSyncDelegate(A_1, A_2);
				return;
			}
		}

		// Token: 0x06004877 RID: 18551 RVA: 0x00005E1C File Offset: 0x00004E1C
		public void WorkbookPivotTableOpenConnection(Workbook A_1, PivotTable A_2)
		{
			if (this.m_WorkbookPivotTableOpenConnectionDelegate != null)
			{
				this.m_WorkbookPivotTableOpenConnectionDelegate(A_1, A_2);
				return;
			}
		}

		// Token: 0x06004878 RID: 18552 RVA: 0x00005E50 File Offset: 0x00004E50
		public void WorkbookPivotTableCloseConnection(Workbook A_1, PivotTable A_2)
		{
			if (this.m_WorkbookPivotTableCloseConnectionDelegate != null)
			{
				this.m_WorkbookPivotTableCloseConnectionDelegate(A_1, A_2);
				return;
			}
		}

		// Token: 0x06004879 RID: 18553 RVA: 0x00005E84 File Offset: 0x00004E84
		public void SheetPivotTableUpdate(object A_1, PivotTable A_2)
		{
			if (this.m_SheetPivotTableUpdateDelegate != null)
			{
				this.m_SheetPivotTableUpdateDelegate(A_1, A_2);
				return;
			}
		}

		// Token: 0x0600487A RID: 18554 RVA: 0x00005EB8 File Offset: 0x00004EB8
		public void SheetFollowHyperlink(object A_1, Hyperlink A_2)
		{
			if (this.m_SheetFollowHyperlinkDelegate != null)
			{
				this.m_SheetFollowHyperlinkDelegate(A_1, A_2);
				return;
			}
		}

		// Token: 0x0600487B RID: 18555 RVA: 0x00005EEC File Offset: 0x00004EEC
		public void WindowDeactivate(Workbook A_1, Window A_2)
		{
			if (this.m_WindowDeactivateDelegate != null)
			{
				this.m_WindowDeactivateDelegate(A_1, A_2);
				return;
			}
		}

		// Token: 0x0600487C RID: 18556 RVA: 0x00005F20 File Offset: 0x00004F20
		public void WindowActivate(Workbook A_1, Window A_2)
		{
			if (this.m_WindowActivateDelegate != null)
			{
				this.m_WindowActivateDelegate(A_1, A_2);
				return;
			}
		}

		// Token: 0x0600487D RID: 18557 RVA: 0x00005F54 File Offset: 0x00004F54
		public void WindowResize(Workbook A_1, Window A_2)
		{
			if (this.m_WindowResizeDelegate != null)
			{
				this.m_WindowResizeDelegate(A_1, A_2);
				return;
			}
		}

		// Token: 0x0600487E RID: 18558 RVA: 0x00005F88 File Offset: 0x00004F88
		public void WorkbookAddinUninstall(Workbook A_1)
		{
			if (this.m_WorkbookAddinUninstallDelegate != null)
			{
				this.m_WorkbookAddinUninstallDelegate(A_1);
				return;
			}
		}

		// Token: 0x0600487F RID: 18559 RVA: 0x00005FB8 File Offset: 0x00004FB8
		public void WorkbookAddinInstall(Workbook A_1)
		{
			if (this.m_WorkbookAddinInstallDelegate != null)
			{
				this.m_WorkbookAddinInstallDelegate(A_1);
				return;
			}
		}

		// Token: 0x06004880 RID: 18560 RVA: 0x00005FE8 File Offset: 0x00004FE8
		public void WorkbookNewSheet(Workbook A_1, object A_2)
		{
			if (this.m_WorkbookNewSheetDelegate != null)
			{
				this.m_WorkbookNewSheetDelegate(A_1, A_2);
				return;
			}
		}

		// Token: 0x06004881 RID: 18561 RVA: 0x0000601C File Offset: 0x0000501C
		public void WorkbookBeforePrint(Workbook A_1, ref bool A_2)
		{
			if (this.m_WorkbookBeforePrintDelegate != null)
			{
				this.m_WorkbookBeforePrintDelegate(A_1, ref A_2);
				return;
			}
		}

		// Token: 0x06004882 RID: 18562 RVA: 0x00006050 File Offset: 0x00005050
		public void WorkbookBeforeSave(Workbook A_1, bool A_2, ref bool A_3)
		{
			if (this.m_WorkbookBeforeSaveDelegate != null)
			{
				this.m_WorkbookBeforeSaveDelegate(A_1, A_2, ref A_3);
				return;
			}
		}

		// Token: 0x06004883 RID: 18563 RVA: 0x00006088 File Offset: 0x00005088
		public void WorkbookBeforeClose(Workbook A_1, ref bool A_2)
		{
			if (this.m_WorkbookBeforeCloseDelegate != null)
			{
				this.m_WorkbookBeforeCloseDelegate(A_1, ref A_2);
				return;
			}
		}

		// Token: 0x06004884 RID: 18564 RVA: 0x000060BC File Offset: 0x000050BC
		public void WorkbookDeactivate(Workbook A_1)
		{
			if (this.m_WorkbookDeactivateDelegate != null)
			{
				this.m_WorkbookDeactivateDelegate(A_1);
				return;
			}
		}

		// Token: 0x06004885 RID: 18565 RVA: 0x000060EC File Offset: 0x000050EC
		public void WorkbookActivate(Workbook A_1)
		{
			if (this.m_WorkbookActivateDelegate != null)
			{
				this.m_WorkbookActivateDelegate(A_1);
				return;
			}
		}

		// Token: 0x06004886 RID: 18566 RVA: 0x0000611C File Offset: 0x0000511C
		public void WorkbookOpen(Workbook A_1)
		{
			if (this.m_WorkbookOpenDelegate != null)
			{
				this.m_WorkbookOpenDelegate(A_1);
				return;
			}
		}

		// Token: 0x06004887 RID: 18567 RVA: 0x0000614C File Offset: 0x0000514C
		public void SheetChange(object A_1, Range A_2)
		{
			if (this.m_SheetChangeDelegate != null)
			{
				this.m_SheetChangeDelegate(A_1, A_2);
				return;
			}
		}

		// Token: 0x06004888 RID: 18568 RVA: 0x00006180 File Offset: 0x00005180
		public void SheetCalculate(object A_1)
		{
			if (this.m_SheetCalculateDelegate != null)
			{
				this.m_SheetCalculateDelegate(A_1);
				return;
			}
		}

		// Token: 0x06004889 RID: 18569 RVA: 0x000061B0 File Offset: 0x000051B0
		public void SheetDeactivate(object A_1)
		{
			if (this.m_SheetDeactivateDelegate != null)
			{
				this.m_SheetDeactivateDelegate(A_1);
				return;
			}
		}

		// Token: 0x0600488A RID: 18570 RVA: 0x000061E0 File Offset: 0x000051E0
		public void SheetActivate(object A_1)
		{
			if (this.m_SheetActivateDelegate != null)
			{
				this.m_SheetActivateDelegate(A_1);
				return;
			}
		}

		// Token: 0x0600488B RID: 18571 RVA: 0x00006210 File Offset: 0x00005210
		public void SheetBeforeRightClick(object A_1, Range A_2, ref bool A_3)
		{
			if (this.m_SheetBeforeRightClickDelegate != null)
			{
				this.m_SheetBeforeRightClickDelegate(A_1, A_2, ref A_3);
				return;
			}
		}

		// Token: 0x0600488C RID: 18572 RVA: 0x00006248 File Offset: 0x00005248
		public void SheetBeforeDoubleClick(object A_1, Range A_2, ref bool A_3)
		{
			if (this.m_SheetBeforeDoubleClickDelegate != null)
			{
				this.m_SheetBeforeDoubleClickDelegate(A_1, A_2, ref A_3);
				return;
			}
		}

		// Token: 0x0600488D RID: 18573 RVA: 0x00006280 File Offset: 0x00005280
		public void SheetSelectionChange(object A_1, Range A_2)
		{
			if (this.m_SheetSelectionChangeDelegate != null)
			{
				this.m_SheetSelectionChangeDelegate(A_1, A_2);
				return;
			}
		}

		// Token: 0x0600488E RID: 18574 RVA: 0x000062B4 File Offset: 0x000052B4
		public void NewWorkbook(Workbook A_1)
		{
			if (this.m_NewWorkbookDelegate != null)
			{
				this.m_NewWorkbookDelegate(A_1);
				return;
			}
		}

		// Token: 0x0600488F RID: 18575 RVA: 0x000062E4 File Offset: 0x000052E4
		internal AppEvents_SinkHelper()
		{
			this.m_dwCookie = 0;
			this.m_AfterCalculateDelegate = null;
			this.m_WorkbookRowsetCompleteDelegate = null;
			this.m_WorkbookAfterXmlExportDelegate = null;
			this.m_WorkbookBeforeXmlExportDelegate = null;
			this.m_WorkbookAfterXmlImportDelegate = null;
			this.m_WorkbookBeforeXmlImportDelegate = null;
			this.m_WorkbookSyncDelegate = null;
			this.m_WorkbookPivotTableOpenConnectionDelegate = null;
			this.m_WorkbookPivotTableCloseConnectionDelegate = null;
			this.m_SheetPivotTableUpdateDelegate = null;
			this.m_SheetFollowHyperlinkDelegate = null;
			this.m_WindowDeactivateDelegate = null;
			this.m_WindowActivateDelegate = null;
			this.m_WindowResizeDelegate = null;
			this.m_WorkbookAddinUninstallDelegate = null;
			this.m_WorkbookAddinInstallDelegate = null;
			this.m_WorkbookNewSheetDelegate = null;
			this.m_WorkbookBeforePrintDelegate = null;
			this.m_WorkbookBeforeSaveDelegate = null;
			this.m_WorkbookBeforeCloseDelegate = null;
			this.m_WorkbookDeactivateDelegate = null;
			this.m_WorkbookActivateDelegate = null;
			this.m_WorkbookOpenDelegate = null;
			this.m_SheetChangeDelegate = null;
			this.m_SheetCalculateDelegate = null;
			this.m_SheetDeactivateDelegate = null;
			this.m_SheetActivateDelegate = null;
			this.m_SheetBeforeRightClickDelegate = null;
			this.m_SheetBeforeDoubleClickDelegate = null;
			this.m_SheetSelectionChangeDelegate = null;
			this.m_NewWorkbookDelegate = null;
		}

		// Token: 0x040008F6 RID: 2294
		public AppEvents_AfterCalculateEventHandler m_AfterCalculateDelegate;

		// Token: 0x040008F7 RID: 2295
		public AppEvents_WorkbookRowsetCompleteEventHandler m_WorkbookRowsetCompleteDelegate;

		// Token: 0x040008F8 RID: 2296
		public AppEvents_WorkbookAfterXmlExportEventHandler m_WorkbookAfterXmlExportDelegate;

		// Token: 0x040008F9 RID: 2297
		public AppEvents_WorkbookBeforeXmlExportEventHandler m_WorkbookBeforeXmlExportDelegate;

		// Token: 0x040008FA RID: 2298
		public AppEvents_WorkbookAfterXmlImportEventHandler m_WorkbookAfterXmlImportDelegate;

		// Token: 0x040008FB RID: 2299
		public AppEvents_WorkbookBeforeXmlImportEventHandler m_WorkbookBeforeXmlImportDelegate;

		// Token: 0x040008FC RID: 2300
		public AppEvents_WorkbookSyncEventHandler m_WorkbookSyncDelegate;

		// Token: 0x040008FD RID: 2301
		public AppEvents_WorkbookPivotTableOpenConnectionEventHandler m_WorkbookPivotTableOpenConnectionDelegate;

		// Token: 0x040008FE RID: 2302
		public AppEvents_WorkbookPivotTableCloseConnectionEventHandler m_WorkbookPivotTableCloseConnectionDelegate;

		// Token: 0x040008FF RID: 2303
		public AppEvents_SheetPivotTableUpdateEventHandler m_SheetPivotTableUpdateDelegate;

		// Token: 0x04000900 RID: 2304
		public AppEvents_SheetFollowHyperlinkEventHandler m_SheetFollowHyperlinkDelegate;

		// Token: 0x04000901 RID: 2305
		public AppEvents_WindowDeactivateEventHandler m_WindowDeactivateDelegate;

		// Token: 0x04000902 RID: 2306
		public AppEvents_WindowActivateEventHandler m_WindowActivateDelegate;

		// Token: 0x04000903 RID: 2307
		public AppEvents_WindowResizeEventHandler m_WindowResizeDelegate;

		// Token: 0x04000904 RID: 2308
		public AppEvents_WorkbookAddinUninstallEventHandler m_WorkbookAddinUninstallDelegate;

		// Token: 0x04000905 RID: 2309
		public AppEvents_WorkbookAddinInstallEventHandler m_WorkbookAddinInstallDelegate;

		// Token: 0x04000906 RID: 2310
		public AppEvents_WorkbookNewSheetEventHandler m_WorkbookNewSheetDelegate;

		// Token: 0x04000907 RID: 2311
		public AppEvents_WorkbookBeforePrintEventHandler m_WorkbookBeforePrintDelegate;

		// Token: 0x04000908 RID: 2312
		public AppEvents_WorkbookBeforeSaveEventHandler m_WorkbookBeforeSaveDelegate;

		// Token: 0x04000909 RID: 2313
		public AppEvents_WorkbookBeforeCloseEventHandler m_WorkbookBeforeCloseDelegate;

		// Token: 0x0400090A RID: 2314
		public AppEvents_WorkbookDeactivateEventHandler m_WorkbookDeactivateDelegate;

		// Token: 0x0400090B RID: 2315
		public AppEvents_WorkbookActivateEventHandler m_WorkbookActivateDelegate;

		// Token: 0x0400090C RID: 2316
		public AppEvents_WorkbookOpenEventHandler m_WorkbookOpenDelegate;

		// Token: 0x0400090D RID: 2317
		public AppEvents_SheetChangeEventHandler m_SheetChangeDelegate;

		// Token: 0x0400090E RID: 2318
		public AppEvents_SheetCalculateEventHandler m_SheetCalculateDelegate;

		// Token: 0x0400090F RID: 2319
		public AppEvents_SheetDeactivateEventHandler m_SheetDeactivateDelegate;

		// Token: 0x04000910 RID: 2320
		public AppEvents_SheetActivateEventHandler m_SheetActivateDelegate;

		// Token: 0x04000911 RID: 2321
		public AppEvents_SheetBeforeRightClickEventHandler m_SheetBeforeRightClickDelegate;

		// Token: 0x04000912 RID: 2322
		public AppEvents_SheetBeforeDoubleClickEventHandler m_SheetBeforeDoubleClickDelegate;

		// Token: 0x04000913 RID: 2323
		public AppEvents_SheetSelectionChangeEventHandler m_SheetSelectionChangeDelegate;

		// Token: 0x04000914 RID: 2324
		public AppEvents_NewWorkbookEventHandler m_NewWorkbookDelegate;

		// Token: 0x04000915 RID: 2325
		public int m_dwCookie;
	}
}
