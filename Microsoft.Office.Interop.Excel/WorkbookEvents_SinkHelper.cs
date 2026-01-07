using System;
using System.Runtime.InteropServices;
using Microsoft.Office.Core;

namespace Microsoft.Office.Interop.Excel
{
	// Token: 0x0200039F RID: 927
	[ClassInterface(ClassInterfaceType.None)]
	public sealed class WorkbookEvents_SinkHelper : WorkbookEvents
	{
		// Token: 0x06004809 RID: 18441 RVA: 0x00002050 File Offset: 0x00001050
		public void RowsetComplete(string A_1, string A_2, bool A_3)
		{
			if (this.m_RowsetCompleteDelegate != null)
			{
				this.m_RowsetCompleteDelegate(A_1, A_2, A_3);
				return;
			}
		}

		// Token: 0x0600480A RID: 18442 RVA: 0x00002088 File Offset: 0x00001088
		public void AfterXmlExport(XmlMap A_1, string A_2, XlXmlExportResult A_3)
		{
			if (this.m_AfterXmlExportDelegate != null)
			{
				this.m_AfterXmlExportDelegate(A_1, A_2, A_3);
				return;
			}
		}

		// Token: 0x0600480B RID: 18443 RVA: 0x000020C0 File Offset: 0x000010C0
		public void BeforeXmlExport(XmlMap A_1, string A_2, ref bool A_3)
		{
			if (this.m_BeforeXmlExportDelegate != null)
			{
				this.m_BeforeXmlExportDelegate(A_1, A_2, ref A_3);
				return;
			}
		}

		// Token: 0x0600480C RID: 18444 RVA: 0x000020F8 File Offset: 0x000010F8
		public void AfterXmlImport(XmlMap A_1, bool A_2, XlXmlImportResult A_3)
		{
			if (this.m_AfterXmlImportDelegate != null)
			{
				this.m_AfterXmlImportDelegate(A_1, A_2, A_3);
				return;
			}
		}

		// Token: 0x0600480D RID: 18445 RVA: 0x00002130 File Offset: 0x00001130
		public void BeforeXmlImport(XmlMap A_1, string A_2, bool A_3, ref bool A_4)
		{
			if (this.m_BeforeXmlImportDelegate != null)
			{
				this.m_BeforeXmlImportDelegate(A_1, A_2, A_3, ref A_4);
				return;
			}
		}

		// Token: 0x0600480E RID: 18446 RVA: 0x0000216C File Offset: 0x0000116C
		public void Sync(MsoSyncEventType A_1)
		{
			if (this.m_SyncDelegate != null)
			{
				this.m_SyncDelegate(A_1);
				return;
			}
		}

		// Token: 0x0600480F RID: 18447 RVA: 0x0000219C File Offset: 0x0000119C
		public void PivotTableOpenConnection(PivotTable A_1)
		{
			if (this.m_PivotTableOpenConnectionDelegate != null)
			{
				this.m_PivotTableOpenConnectionDelegate(A_1);
				return;
			}
		}

		// Token: 0x06004810 RID: 18448 RVA: 0x000021CC File Offset: 0x000011CC
		public void PivotTableCloseConnection(PivotTable A_1)
		{
			if (this.m_PivotTableCloseConnectionDelegate != null)
			{
				this.m_PivotTableCloseConnectionDelegate(A_1);
				return;
			}
		}

		// Token: 0x06004811 RID: 18449 RVA: 0x000021FC File Offset: 0x000011FC
		public void SheetPivotTableUpdate(object A_1, PivotTable A_2)
		{
			if (this.m_SheetPivotTableUpdateDelegate != null)
			{
				this.m_SheetPivotTableUpdateDelegate(A_1, A_2);
				return;
			}
		}

		// Token: 0x06004812 RID: 18450 RVA: 0x00002230 File Offset: 0x00001230
		public void SheetFollowHyperlink(object A_1, Hyperlink A_2)
		{
			if (this.m_SheetFollowHyperlinkDelegate != null)
			{
				this.m_SheetFollowHyperlinkDelegate(A_1, A_2);
				return;
			}
		}

		// Token: 0x06004813 RID: 18451 RVA: 0x00002264 File Offset: 0x00001264
		public void SheetChange(object A_1, Range A_2)
		{
			if (this.m_SheetChangeDelegate != null)
			{
				this.m_SheetChangeDelegate(A_1, A_2);
				return;
			}
		}

		// Token: 0x06004814 RID: 18452 RVA: 0x00002298 File Offset: 0x00001298
		public void SheetCalculate(object A_1)
		{
			if (this.m_SheetCalculateDelegate != null)
			{
				this.m_SheetCalculateDelegate(A_1);
				return;
			}
		}

		// Token: 0x06004815 RID: 18453 RVA: 0x000022C8 File Offset: 0x000012C8
		public void SheetDeactivate(object A_1)
		{
			if (this.m_SheetDeactivateDelegate != null)
			{
				this.m_SheetDeactivateDelegate(A_1);
				return;
			}
		}

		// Token: 0x06004816 RID: 18454 RVA: 0x000022F8 File Offset: 0x000012F8
		public void SheetActivate(object A_1)
		{
			if (this.m_SheetActivateDelegate != null)
			{
				this.m_SheetActivateDelegate(A_1);
				return;
			}
		}

		// Token: 0x06004817 RID: 18455 RVA: 0x00002328 File Offset: 0x00001328
		public void SheetBeforeRightClick(object A_1, Range A_2, ref bool A_3)
		{
			if (this.m_SheetBeforeRightClickDelegate != null)
			{
				this.m_SheetBeforeRightClickDelegate(A_1, A_2, ref A_3);
				return;
			}
		}

		// Token: 0x06004818 RID: 18456 RVA: 0x00002360 File Offset: 0x00001360
		public void SheetBeforeDoubleClick(object A_1, Range A_2, ref bool A_3)
		{
			if (this.m_SheetBeforeDoubleClickDelegate != null)
			{
				this.m_SheetBeforeDoubleClickDelegate(A_1, A_2, ref A_3);
				return;
			}
		}

		// Token: 0x06004819 RID: 18457 RVA: 0x00002398 File Offset: 0x00001398
		public void SheetSelectionChange(object A_1, Range A_2)
		{
			if (this.m_SheetSelectionChangeDelegate != null)
			{
				this.m_SheetSelectionChangeDelegate(A_1, A_2);
				return;
			}
		}

		// Token: 0x0600481A RID: 18458 RVA: 0x000023CC File Offset: 0x000013CC
		public void WindowDeactivate(Window A_1)
		{
			if (this.m_WindowDeactivateDelegate != null)
			{
				this.m_WindowDeactivateDelegate(A_1);
				return;
			}
		}

		// Token: 0x0600481B RID: 18459 RVA: 0x000023FC File Offset: 0x000013FC
		public void WindowActivate(Window A_1)
		{
			if (this.m_WindowActivateDelegate != null)
			{
				this.m_WindowActivateDelegate(A_1);
				return;
			}
		}

		// Token: 0x0600481C RID: 18460 RVA: 0x0000242C File Offset: 0x0000142C
		public void WindowResize(Window A_1)
		{
			if (this.m_WindowResizeDelegate != null)
			{
				this.m_WindowResizeDelegate(A_1);
				return;
			}
		}

		// Token: 0x0600481D RID: 18461 RVA: 0x0000245C File Offset: 0x0000145C
		public void AddinUninstall()
		{
			if (this.m_AddinUninstallDelegate != null)
			{
				this.m_AddinUninstallDelegate();
				return;
			}
		}

		// Token: 0x0600481E RID: 18462 RVA: 0x00002488 File Offset: 0x00001488
		public void AddinInstall()
		{
			if (this.m_AddinInstallDelegate != null)
			{
				this.m_AddinInstallDelegate();
				return;
			}
		}

		// Token: 0x0600481F RID: 18463 RVA: 0x000024B4 File Offset: 0x000014B4
		public void NewSheet(object A_1)
		{
			if (this.m_NewSheetDelegate != null)
			{
				this.m_NewSheetDelegate(A_1);
				return;
			}
		}

		// Token: 0x06004820 RID: 18464 RVA: 0x000024E4 File Offset: 0x000014E4
		public void BeforePrint(ref bool A_1)
		{
			if (this.m_BeforePrintDelegate != null)
			{
				this.m_BeforePrintDelegate(ref A_1);
				return;
			}
		}

		// Token: 0x06004821 RID: 18465 RVA: 0x00002514 File Offset: 0x00001514
		public void BeforeSave(bool A_1, ref bool A_2)
		{
			if (this.m_BeforeSaveDelegate != null)
			{
				this.m_BeforeSaveDelegate(A_1, ref A_2);
				return;
			}
		}

		// Token: 0x06004822 RID: 18466 RVA: 0x00002548 File Offset: 0x00001548
		public void BeforeClose(ref bool A_1)
		{
			if (this.m_BeforeCloseDelegate != null)
			{
				this.m_BeforeCloseDelegate(ref A_1);
				return;
			}
		}

		// Token: 0x06004823 RID: 18467 RVA: 0x00002578 File Offset: 0x00001578
		public void Deactivate()
		{
			if (this.m_DeactivateDelegate != null)
			{
				this.m_DeactivateDelegate();
				return;
			}
		}

		// Token: 0x06004824 RID: 18468 RVA: 0x000025A4 File Offset: 0x000015A4
		public void Activate()
		{
			if (this.m_ActivateDelegate != null)
			{
				this.m_ActivateDelegate();
				return;
			}
		}

		// Token: 0x06004825 RID: 18469 RVA: 0x000025D0 File Offset: 0x000015D0
		public void Open()
		{
			if (this.m_OpenDelegate != null)
			{
				this.m_OpenDelegate();
				return;
			}
		}

		// Token: 0x06004826 RID: 18470 RVA: 0x000025FC File Offset: 0x000015FC
		internal WorkbookEvents_SinkHelper()
		{
			this.m_dwCookie = 0;
			this.m_RowsetCompleteDelegate = null;
			this.m_AfterXmlExportDelegate = null;
			this.m_BeforeXmlExportDelegate = null;
			this.m_AfterXmlImportDelegate = null;
			this.m_BeforeXmlImportDelegate = null;
			this.m_SyncDelegate = null;
			this.m_PivotTableOpenConnectionDelegate = null;
			this.m_PivotTableCloseConnectionDelegate = null;
			this.m_SheetPivotTableUpdateDelegate = null;
			this.m_SheetFollowHyperlinkDelegate = null;
			this.m_SheetChangeDelegate = null;
			this.m_SheetCalculateDelegate = null;
			this.m_SheetDeactivateDelegate = null;
			this.m_SheetActivateDelegate = null;
			this.m_SheetBeforeRightClickDelegate = null;
			this.m_SheetBeforeDoubleClickDelegate = null;
			this.m_SheetSelectionChangeDelegate = null;
			this.m_WindowDeactivateDelegate = null;
			this.m_WindowActivateDelegate = null;
			this.m_WindowResizeDelegate = null;
			this.m_AddinUninstallDelegate = null;
			this.m_AddinInstallDelegate = null;
			this.m_NewSheetDelegate = null;
			this.m_BeforePrintDelegate = null;
			this.m_BeforeSaveDelegate = null;
			this.m_BeforeCloseDelegate = null;
			this.m_DeactivateDelegate = null;
			this.m_ActivateDelegate = null;
			this.m_OpenDelegate = null;
		}

		// Token: 0x040008CF RID: 2255
		public WorkbookEvents_RowsetCompleteEventHandler m_RowsetCompleteDelegate;

		// Token: 0x040008D0 RID: 2256
		public WorkbookEvents_AfterXmlExportEventHandler m_AfterXmlExportDelegate;

		// Token: 0x040008D1 RID: 2257
		public WorkbookEvents_BeforeXmlExportEventHandler m_BeforeXmlExportDelegate;

		// Token: 0x040008D2 RID: 2258
		public WorkbookEvents_AfterXmlImportEventHandler m_AfterXmlImportDelegate;

		// Token: 0x040008D3 RID: 2259
		public WorkbookEvents_BeforeXmlImportEventHandler m_BeforeXmlImportDelegate;

		// Token: 0x040008D4 RID: 2260
		public WorkbookEvents_SyncEventHandler m_SyncDelegate;

		// Token: 0x040008D5 RID: 2261
		public WorkbookEvents_PivotTableOpenConnectionEventHandler m_PivotTableOpenConnectionDelegate;

		// Token: 0x040008D6 RID: 2262
		public WorkbookEvents_PivotTableCloseConnectionEventHandler m_PivotTableCloseConnectionDelegate;

		// Token: 0x040008D7 RID: 2263
		public WorkbookEvents_SheetPivotTableUpdateEventHandler m_SheetPivotTableUpdateDelegate;

		// Token: 0x040008D8 RID: 2264
		public WorkbookEvents_SheetFollowHyperlinkEventHandler m_SheetFollowHyperlinkDelegate;

		// Token: 0x040008D9 RID: 2265
		public WorkbookEvents_SheetChangeEventHandler m_SheetChangeDelegate;

		// Token: 0x040008DA RID: 2266
		public WorkbookEvents_SheetCalculateEventHandler m_SheetCalculateDelegate;

		// Token: 0x040008DB RID: 2267
		public WorkbookEvents_SheetDeactivateEventHandler m_SheetDeactivateDelegate;

		// Token: 0x040008DC RID: 2268
		public WorkbookEvents_SheetActivateEventHandler m_SheetActivateDelegate;

		// Token: 0x040008DD RID: 2269
		public WorkbookEvents_SheetBeforeRightClickEventHandler m_SheetBeforeRightClickDelegate;

		// Token: 0x040008DE RID: 2270
		public WorkbookEvents_SheetBeforeDoubleClickEventHandler m_SheetBeforeDoubleClickDelegate;

		// Token: 0x040008DF RID: 2271
		public WorkbookEvents_SheetSelectionChangeEventHandler m_SheetSelectionChangeDelegate;

		// Token: 0x040008E0 RID: 2272
		public WorkbookEvents_WindowDeactivateEventHandler m_WindowDeactivateDelegate;

		// Token: 0x040008E1 RID: 2273
		public WorkbookEvents_WindowActivateEventHandler m_WindowActivateDelegate;

		// Token: 0x040008E2 RID: 2274
		public WorkbookEvents_WindowResizeEventHandler m_WindowResizeDelegate;

		// Token: 0x040008E3 RID: 2275
		public WorkbookEvents_AddinUninstallEventHandler m_AddinUninstallDelegate;

		// Token: 0x040008E4 RID: 2276
		public WorkbookEvents_AddinInstallEventHandler m_AddinInstallDelegate;

		// Token: 0x040008E5 RID: 2277
		public WorkbookEvents_NewSheetEventHandler m_NewSheetDelegate;

		// Token: 0x040008E6 RID: 2278
		public WorkbookEvents_BeforePrintEventHandler m_BeforePrintDelegate;

		// Token: 0x040008E7 RID: 2279
		public WorkbookEvents_BeforeSaveEventHandler m_BeforeSaveDelegate;

		// Token: 0x040008E8 RID: 2280
		public WorkbookEvents_BeforeCloseEventHandler m_BeforeCloseDelegate;

		// Token: 0x040008E9 RID: 2281
		public WorkbookEvents_DeactivateEventHandler m_DeactivateDelegate;

		// Token: 0x040008EA RID: 2282
		public WorkbookEvents_ActivateEventHandler m_ActivateDelegate;

		// Token: 0x040008EB RID: 2283
		public WorkbookEvents_OpenEventHandler m_OpenDelegate;

		// Token: 0x040008EC RID: 2284
		public int m_dwCookie;
	}
}
