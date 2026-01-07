using System;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Interop.Excel
{
	// Token: 0x0200033B RID: 827
	[TypeLibType(16)]
	[ComVisible(false)]
	[ComEventInterface(typeof(AppEvents\u0000), typeof(AppEvents_EventProvider\u0000))]
	public interface AppEvents_Event
	{
		// Token: 0x14000024 RID: 36
		// (add) Token: 0x060043A7 RID: 17319
		// (remove) Token: 0x060043A8 RID: 17320
		event AppEvents_NewWorkbookEventHandler NewWorkbook;

		// Token: 0x14000025 RID: 37
		// (add) Token: 0x060043A9 RID: 17321
		// (remove) Token: 0x060043AA RID: 17322
		event AppEvents_SheetSelectionChangeEventHandler SheetSelectionChange;

		// Token: 0x14000026 RID: 38
		// (add) Token: 0x060043AB RID: 17323
		// (remove) Token: 0x060043AC RID: 17324
		event AppEvents_SheetBeforeDoubleClickEventHandler SheetBeforeDoubleClick;

		// Token: 0x14000027 RID: 39
		// (add) Token: 0x060043AD RID: 17325
		// (remove) Token: 0x060043AE RID: 17326
		event AppEvents_SheetBeforeRightClickEventHandler SheetBeforeRightClick;

		// Token: 0x14000028 RID: 40
		// (add) Token: 0x060043AF RID: 17327
		// (remove) Token: 0x060043B0 RID: 17328
		event AppEvents_SheetActivateEventHandler SheetActivate;

		// Token: 0x14000029 RID: 41
		// (add) Token: 0x060043B1 RID: 17329
		// (remove) Token: 0x060043B2 RID: 17330
		event AppEvents_SheetDeactivateEventHandler SheetDeactivate;

		// Token: 0x1400002A RID: 42
		// (add) Token: 0x060043B3 RID: 17331
		// (remove) Token: 0x060043B4 RID: 17332
		event AppEvents_SheetCalculateEventHandler SheetCalculate;

		// Token: 0x1400002B RID: 43
		// (add) Token: 0x060043B5 RID: 17333
		// (remove) Token: 0x060043B6 RID: 17334
		event AppEvents_SheetChangeEventHandler SheetChange;

		// Token: 0x1400002C RID: 44
		// (add) Token: 0x060043B7 RID: 17335
		// (remove) Token: 0x060043B8 RID: 17336
		event AppEvents_WorkbookOpenEventHandler WorkbookOpen;

		// Token: 0x1400002D RID: 45
		// (add) Token: 0x060043B9 RID: 17337
		// (remove) Token: 0x060043BA RID: 17338
		event AppEvents_WorkbookActivateEventHandler WorkbookActivate;

		// Token: 0x1400002E RID: 46
		// (add) Token: 0x060043BB RID: 17339
		// (remove) Token: 0x060043BC RID: 17340
		event AppEvents_WorkbookDeactivateEventHandler WorkbookDeactivate;

		// Token: 0x1400002F RID: 47
		// (add) Token: 0x060043BD RID: 17341
		// (remove) Token: 0x060043BE RID: 17342
		event AppEvents_WorkbookBeforeCloseEventHandler WorkbookBeforeClose;

		// Token: 0x14000030 RID: 48
		// (add) Token: 0x060043BF RID: 17343
		// (remove) Token: 0x060043C0 RID: 17344
		event AppEvents_WorkbookBeforeSaveEventHandler WorkbookBeforeSave;

		// Token: 0x14000031 RID: 49
		// (add) Token: 0x060043C1 RID: 17345
		// (remove) Token: 0x060043C2 RID: 17346
		event AppEvents_WorkbookBeforePrintEventHandler WorkbookBeforePrint;

		// Token: 0x14000032 RID: 50
		// (add) Token: 0x060043C3 RID: 17347
		// (remove) Token: 0x060043C4 RID: 17348
		event AppEvents_WorkbookNewSheetEventHandler WorkbookNewSheet;

		// Token: 0x14000033 RID: 51
		// (add) Token: 0x060043C5 RID: 17349
		// (remove) Token: 0x060043C6 RID: 17350
		event AppEvents_WorkbookAddinInstallEventHandler WorkbookAddinInstall;

		// Token: 0x14000034 RID: 52
		// (add) Token: 0x060043C7 RID: 17351
		// (remove) Token: 0x060043C8 RID: 17352
		event AppEvents_WorkbookAddinUninstallEventHandler WorkbookAddinUninstall;

		// Token: 0x14000035 RID: 53
		// (add) Token: 0x060043C9 RID: 17353
		// (remove) Token: 0x060043CA RID: 17354
		event AppEvents_WindowResizeEventHandler WindowResize;

		// Token: 0x14000036 RID: 54
		// (add) Token: 0x060043CB RID: 17355
		// (remove) Token: 0x060043CC RID: 17356
		event AppEvents_WindowActivateEventHandler WindowActivate;

		// Token: 0x14000037 RID: 55
		// (add) Token: 0x060043CD RID: 17357
		// (remove) Token: 0x060043CE RID: 17358
		event AppEvents_WindowDeactivateEventHandler WindowDeactivate;

		// Token: 0x14000038 RID: 56
		// (add) Token: 0x060043CF RID: 17359
		// (remove) Token: 0x060043D0 RID: 17360
		event AppEvents_SheetFollowHyperlinkEventHandler SheetFollowHyperlink;

		// Token: 0x14000039 RID: 57
		// (add) Token: 0x060043D1 RID: 17361
		// (remove) Token: 0x060043D2 RID: 17362
		event AppEvents_SheetPivotTableUpdateEventHandler SheetPivotTableUpdate;

		// Token: 0x1400003A RID: 58
		// (add) Token: 0x060043D3 RID: 17363
		// (remove) Token: 0x060043D4 RID: 17364
		event AppEvents_WorkbookPivotTableCloseConnectionEventHandler WorkbookPivotTableCloseConnection;

		// Token: 0x1400003B RID: 59
		// (add) Token: 0x060043D5 RID: 17365
		// (remove) Token: 0x060043D6 RID: 17366
		event AppEvents_WorkbookPivotTableOpenConnectionEventHandler WorkbookPivotTableOpenConnection;

		// Token: 0x1400003C RID: 60
		// (add) Token: 0x060043D7 RID: 17367
		// (remove) Token: 0x060043D8 RID: 17368
		event AppEvents_WorkbookSyncEventHandler WorkbookSync;

		// Token: 0x1400003D RID: 61
		// (add) Token: 0x060043D9 RID: 17369
		// (remove) Token: 0x060043DA RID: 17370
		event AppEvents_WorkbookBeforeXmlImportEventHandler WorkbookBeforeXmlImport;

		// Token: 0x1400003E RID: 62
		// (add) Token: 0x060043DB RID: 17371
		// (remove) Token: 0x060043DC RID: 17372
		event AppEvents_WorkbookAfterXmlImportEventHandler WorkbookAfterXmlImport;

		// Token: 0x1400003F RID: 63
		// (add) Token: 0x060043DD RID: 17373
		// (remove) Token: 0x060043DE RID: 17374
		event AppEvents_WorkbookBeforeXmlExportEventHandler WorkbookBeforeXmlExport;

		// Token: 0x14000040 RID: 64
		// (add) Token: 0x060043DF RID: 17375
		// (remove) Token: 0x060043E0 RID: 17376
		event AppEvents_WorkbookAfterXmlExportEventHandler WorkbookAfterXmlExport;

		// Token: 0x14000041 RID: 65
		// (add) Token: 0x060043E1 RID: 17377
		// (remove) Token: 0x060043E2 RID: 17378
		event AppEvents_WorkbookRowsetCompleteEventHandler WorkbookRowsetComplete;

		// Token: 0x14000042 RID: 66
		// (add) Token: 0x060043E3 RID: 17379
		// (remove) Token: 0x060043E4 RID: 17380
		event AppEvents_AfterCalculateEventHandler AfterCalculate;
	}
}
