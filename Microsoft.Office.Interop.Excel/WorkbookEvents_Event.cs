using System;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Interop.Excel
{
	// Token: 0x0200037B RID: 891
	[TypeLibType(16)]
	[ComVisible(false)]
	[ComEventInterface(typeof(WorkbookEvents\u0000), typeof(WorkbookEvents_EventProvider\u0000))]
	public interface WorkbookEvents_Event
	{
		// Token: 0x1400008C RID: 140
		// (add) Token: 0x0600474C RID: 18252
		// (remove) Token: 0x0600474D RID: 18253
		event WorkbookEvents_OpenEventHandler Open;

		// Token: 0x1400008D RID: 141
		// (add) Token: 0x0600474E RID: 18254
		// (remove) Token: 0x0600474F RID: 18255
		event WorkbookEvents_ActivateEventHandler Activate;

		// Token: 0x1400008E RID: 142
		// (add) Token: 0x06004750 RID: 18256
		// (remove) Token: 0x06004751 RID: 18257
		event WorkbookEvents_DeactivateEventHandler Deactivate;

		// Token: 0x1400008F RID: 143
		// (add) Token: 0x06004752 RID: 18258
		// (remove) Token: 0x06004753 RID: 18259
		event WorkbookEvents_BeforeCloseEventHandler BeforeClose;

		// Token: 0x14000090 RID: 144
		// (add) Token: 0x06004754 RID: 18260
		// (remove) Token: 0x06004755 RID: 18261
		event WorkbookEvents_BeforeSaveEventHandler BeforeSave;

		// Token: 0x14000091 RID: 145
		// (add) Token: 0x06004756 RID: 18262
		// (remove) Token: 0x06004757 RID: 18263
		event WorkbookEvents_BeforePrintEventHandler BeforePrint;

		// Token: 0x14000092 RID: 146
		// (add) Token: 0x06004758 RID: 18264
		// (remove) Token: 0x06004759 RID: 18265
		event WorkbookEvents_NewSheetEventHandler NewSheet;

		// Token: 0x14000093 RID: 147
		// (add) Token: 0x0600475A RID: 18266
		// (remove) Token: 0x0600475B RID: 18267
		event WorkbookEvents_AddinInstallEventHandler AddinInstall;

		// Token: 0x14000094 RID: 148
		// (add) Token: 0x0600475C RID: 18268
		// (remove) Token: 0x0600475D RID: 18269
		event WorkbookEvents_AddinUninstallEventHandler AddinUninstall;

		// Token: 0x14000095 RID: 149
		// (add) Token: 0x0600475E RID: 18270
		// (remove) Token: 0x0600475F RID: 18271
		event WorkbookEvents_WindowResizeEventHandler WindowResize;

		// Token: 0x14000096 RID: 150
		// (add) Token: 0x06004760 RID: 18272
		// (remove) Token: 0x06004761 RID: 18273
		event WorkbookEvents_WindowActivateEventHandler WindowActivate;

		// Token: 0x14000097 RID: 151
		// (add) Token: 0x06004762 RID: 18274
		// (remove) Token: 0x06004763 RID: 18275
		event WorkbookEvents_WindowDeactivateEventHandler WindowDeactivate;

		// Token: 0x14000098 RID: 152
		// (add) Token: 0x06004764 RID: 18276
		// (remove) Token: 0x06004765 RID: 18277
		event WorkbookEvents_SheetSelectionChangeEventHandler SheetSelectionChange;

		// Token: 0x14000099 RID: 153
		// (add) Token: 0x06004766 RID: 18278
		// (remove) Token: 0x06004767 RID: 18279
		event WorkbookEvents_SheetBeforeDoubleClickEventHandler SheetBeforeDoubleClick;

		// Token: 0x1400009A RID: 154
		// (add) Token: 0x06004768 RID: 18280
		// (remove) Token: 0x06004769 RID: 18281
		event WorkbookEvents_SheetBeforeRightClickEventHandler SheetBeforeRightClick;

		// Token: 0x1400009B RID: 155
		// (add) Token: 0x0600476A RID: 18282
		// (remove) Token: 0x0600476B RID: 18283
		event WorkbookEvents_SheetActivateEventHandler SheetActivate;

		// Token: 0x1400009C RID: 156
		// (add) Token: 0x0600476C RID: 18284
		// (remove) Token: 0x0600476D RID: 18285
		event WorkbookEvents_SheetDeactivateEventHandler SheetDeactivate;

		// Token: 0x1400009D RID: 157
		// (add) Token: 0x0600476E RID: 18286
		// (remove) Token: 0x0600476F RID: 18287
		event WorkbookEvents_SheetCalculateEventHandler SheetCalculate;

		// Token: 0x1400009E RID: 158
		// (add) Token: 0x06004770 RID: 18288
		// (remove) Token: 0x06004771 RID: 18289
		event WorkbookEvents_SheetChangeEventHandler SheetChange;

		// Token: 0x1400009F RID: 159
		// (add) Token: 0x06004772 RID: 18290
		// (remove) Token: 0x06004773 RID: 18291
		event WorkbookEvents_SheetFollowHyperlinkEventHandler SheetFollowHyperlink;

		// Token: 0x140000A0 RID: 160
		// (add) Token: 0x06004774 RID: 18292
		// (remove) Token: 0x06004775 RID: 18293
		event WorkbookEvents_SheetPivotTableUpdateEventHandler SheetPivotTableUpdate;

		// Token: 0x140000A1 RID: 161
		// (add) Token: 0x06004776 RID: 18294
		// (remove) Token: 0x06004777 RID: 18295
		event WorkbookEvents_PivotTableCloseConnectionEventHandler PivotTableCloseConnection;

		// Token: 0x140000A2 RID: 162
		// (add) Token: 0x06004778 RID: 18296
		// (remove) Token: 0x06004779 RID: 18297
		event WorkbookEvents_PivotTableOpenConnectionEventHandler PivotTableOpenConnection;

		// Token: 0x140000A3 RID: 163
		// (add) Token: 0x0600477A RID: 18298
		// (remove) Token: 0x0600477B RID: 18299
		event WorkbookEvents_SyncEventHandler Sync;

		// Token: 0x140000A4 RID: 164
		// (add) Token: 0x0600477C RID: 18300
		// (remove) Token: 0x0600477D RID: 18301
		event WorkbookEvents_BeforeXmlImportEventHandler BeforeXmlImport;

		// Token: 0x140000A5 RID: 165
		// (add) Token: 0x0600477E RID: 18302
		// (remove) Token: 0x0600477F RID: 18303
		event WorkbookEvents_AfterXmlImportEventHandler AfterXmlImport;

		// Token: 0x140000A6 RID: 166
		// (add) Token: 0x06004780 RID: 18304
		// (remove) Token: 0x06004781 RID: 18305
		event WorkbookEvents_BeforeXmlExportEventHandler BeforeXmlExport;

		// Token: 0x140000A7 RID: 167
		// (add) Token: 0x06004782 RID: 18306
		// (remove) Token: 0x06004783 RID: 18307
		event WorkbookEvents_AfterXmlExportEventHandler AfterXmlExport;

		// Token: 0x140000A8 RID: 168
		// (add) Token: 0x06004784 RID: 18308
		// (remove) Token: 0x06004785 RID: 18309
		event WorkbookEvents_RowsetCompleteEventHandler RowsetComplete;
	}
}
