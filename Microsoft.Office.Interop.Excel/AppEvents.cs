using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Microsoft.Office.Core;

namespace Microsoft.Office.Interop.Excel
{
	// Token: 0x02000220 RID: 544
	[InterfaceType(2)]
	[Guid("00024413-0000-0000-C000-000000000046")]
	[TypeLibType(4112)]
	[ComImport]
	public interface AppEvents
	{
		// Token: 0x06002444 RID: 9284
		[DispId(1565)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		void NewWorkbook([MarshalAs(UnmanagedType.Interface)] [In] Workbook Wb);

		// Token: 0x06002445 RID: 9285
		[DispId(1558)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		void SheetSelectionChange([MarshalAs(UnmanagedType.IDispatch)] [In] object Sh, [MarshalAs(UnmanagedType.Interface)] [In] Range Target);

		// Token: 0x06002446 RID: 9286
		[DispId(1559)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		void SheetBeforeDoubleClick([MarshalAs(UnmanagedType.IDispatch)] [In] object Sh, [MarshalAs(UnmanagedType.Interface)] [In] Range Target, [In] [Out] ref bool Cancel);

		// Token: 0x06002447 RID: 9287
		[DispId(1560)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		void SheetBeforeRightClick([MarshalAs(UnmanagedType.IDispatch)] [In] object Sh, [MarshalAs(UnmanagedType.Interface)] [In] Range Target, [In] [Out] ref bool Cancel);

		// Token: 0x06002448 RID: 9288
		[DispId(1561)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		void SheetActivate([MarshalAs(UnmanagedType.IDispatch)] [In] object Sh);

		// Token: 0x06002449 RID: 9289
		[DispId(1562)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		void SheetDeactivate([MarshalAs(UnmanagedType.IDispatch)] [In] object Sh);

		// Token: 0x0600244A RID: 9290
		[DispId(1563)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		void SheetCalculate([MarshalAs(UnmanagedType.IDispatch)] [In] object Sh);

		// Token: 0x0600244B RID: 9291
		[DispId(1564)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		void SheetChange([MarshalAs(UnmanagedType.IDispatch)] [In] object Sh, [MarshalAs(UnmanagedType.Interface)] [In] Range Target);

		// Token: 0x0600244C RID: 9292
		[DispId(1567)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		void WorkbookOpen([MarshalAs(UnmanagedType.Interface)] [In] Workbook Wb);

		// Token: 0x0600244D RID: 9293
		[DispId(1568)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		void WorkbookActivate([MarshalAs(UnmanagedType.Interface)] [In] Workbook Wb);

		// Token: 0x0600244E RID: 9294
		[DispId(1569)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		void WorkbookDeactivate([MarshalAs(UnmanagedType.Interface)] [In] Workbook Wb);

		// Token: 0x0600244F RID: 9295
		[DispId(1570)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		void WorkbookBeforeClose([MarshalAs(UnmanagedType.Interface)] [In] Workbook Wb, [In] [Out] ref bool Cancel);

		// Token: 0x06002450 RID: 9296
		[DispId(1571)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		void WorkbookBeforeSave([MarshalAs(UnmanagedType.Interface)] [In] Workbook Wb, [In] bool SaveAsUI, [In] [Out] ref bool Cancel);

		// Token: 0x06002451 RID: 9297
		[DispId(1572)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		void WorkbookBeforePrint([MarshalAs(UnmanagedType.Interface)] [In] Workbook Wb, [In] [Out] ref bool Cancel);

		// Token: 0x06002452 RID: 9298
		[DispId(1573)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		void WorkbookNewSheet([MarshalAs(UnmanagedType.Interface)] [In] Workbook Wb, [MarshalAs(UnmanagedType.IDispatch)] [In] object Sh);

		// Token: 0x06002453 RID: 9299
		[DispId(1574)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		void WorkbookAddinInstall([MarshalAs(UnmanagedType.Interface)] [In] Workbook Wb);

		// Token: 0x06002454 RID: 9300
		[DispId(1575)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		void WorkbookAddinUninstall([MarshalAs(UnmanagedType.Interface)] [In] Workbook Wb);

		// Token: 0x06002455 RID: 9301
		[DispId(1554)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		void WindowResize([MarshalAs(UnmanagedType.Interface)] [In] Workbook Wb, [MarshalAs(UnmanagedType.Interface)] [In] Window Wn);

		// Token: 0x06002456 RID: 9302
		[DispId(1556)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		void WindowActivate([MarshalAs(UnmanagedType.Interface)] [In] Workbook Wb, [MarshalAs(UnmanagedType.Interface)] [In] Window Wn);

		// Token: 0x06002457 RID: 9303
		[DispId(1557)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		void WindowDeactivate([MarshalAs(UnmanagedType.Interface)] [In] Workbook Wb, [MarshalAs(UnmanagedType.Interface)] [In] Window Wn);

		// Token: 0x06002458 RID: 9304
		[DispId(1854)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		void SheetFollowHyperlink([MarshalAs(UnmanagedType.IDispatch)] [In] object Sh, [MarshalAs(UnmanagedType.Interface)] [In] Hyperlink Target);

		// Token: 0x06002459 RID: 9305
		[DispId(2157)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		void SheetPivotTableUpdate([MarshalAs(UnmanagedType.IDispatch)] [In] object Sh, [MarshalAs(UnmanagedType.Interface)] [In] PivotTable Target);

		// Token: 0x0600245A RID: 9306
		[DispId(2160)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		void WorkbookPivotTableCloseConnection([MarshalAs(UnmanagedType.Interface)] [In] Workbook Wb, [MarshalAs(UnmanagedType.Interface)] [In] PivotTable Target);

		// Token: 0x0600245B RID: 9307
		[DispId(2161)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		void WorkbookPivotTableOpenConnection([MarshalAs(UnmanagedType.Interface)] [In] Workbook Wb, [MarshalAs(UnmanagedType.Interface)] [In] PivotTable Target);

		// Token: 0x0600245C RID: 9308
		[DispId(2289)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		void WorkbookSync([MarshalAs(UnmanagedType.Interface)] [In] Workbook Wb, [In] MsoSyncEventType SyncEventType);

		// Token: 0x0600245D RID: 9309
		[DispId(2290)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		void WorkbookBeforeXmlImport([MarshalAs(UnmanagedType.Interface)] [In] Workbook Wb, [MarshalAs(UnmanagedType.Interface)] [In] XmlMap Map, [MarshalAs(UnmanagedType.BStr)] [In] string Url, [In] bool IsRefresh, [In] [Out] ref bool Cancel);

		// Token: 0x0600245E RID: 9310
		[DispId(2291)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		void WorkbookAfterXmlImport([MarshalAs(UnmanagedType.Interface)] [In] Workbook Wb, [MarshalAs(UnmanagedType.Interface)] [In] XmlMap Map, [In] bool IsRefresh, [In] XlXmlImportResult Result);

		// Token: 0x0600245F RID: 9311
		[DispId(2292)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		void WorkbookBeforeXmlExport([MarshalAs(UnmanagedType.Interface)] [In] Workbook Wb, [MarshalAs(UnmanagedType.Interface)] [In] XmlMap Map, [MarshalAs(UnmanagedType.BStr)] [In] string Url, [In] [Out] ref bool Cancel);

		// Token: 0x06002460 RID: 9312
		[DispId(2293)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		void WorkbookAfterXmlExport([MarshalAs(UnmanagedType.Interface)] [In] Workbook Wb, [MarshalAs(UnmanagedType.Interface)] [In] XmlMap Map, [MarshalAs(UnmanagedType.BStr)] [In] string Url, [In] XlXmlExportResult Result);

		// Token: 0x06002461 RID: 9313
		[DispId(2611)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		void WorkbookRowsetComplete([MarshalAs(UnmanagedType.Interface)] [In] Workbook Wb, [MarshalAs(UnmanagedType.BStr)] [In] string Description, [MarshalAs(UnmanagedType.BStr)] [In] string Sheet, [In] bool Success);

		// Token: 0x06002462 RID: 9314
		[DispId(2612)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		void AfterCalculate();
	}
}
