using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Microsoft.Office.Core;

namespace Microsoft.Office.Interop.Excel
{
	// Token: 0x02000235 RID: 565
	[InterfaceType(2)]
	[Guid("00024412-0000-0000-C000-000000000046")]
	[TypeLibType(4112)]
	[ComImport]
	public interface WorkbookEvents
	{
		// Token: 0x06002756 RID: 10070
		[DispId(1923)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		void Open();

		// Token: 0x06002757 RID: 10071
		[DispId(304)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		void Activate();

		// Token: 0x06002758 RID: 10072
		[DispId(1530)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		void Deactivate();

		// Token: 0x06002759 RID: 10073
		[DispId(1546)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		void BeforeClose([In] [Out] ref bool Cancel);

		// Token: 0x0600275A RID: 10074
		[DispId(1547)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		void BeforeSave([In] bool SaveAsUI, [In] [Out] ref bool Cancel);

		// Token: 0x0600275B RID: 10075
		[DispId(1549)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		void BeforePrint([In] [Out] ref bool Cancel);

		// Token: 0x0600275C RID: 10076
		[DispId(1550)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		void NewSheet([MarshalAs(UnmanagedType.IDispatch)] [In] object Sh);

		// Token: 0x0600275D RID: 10077
		[DispId(1552)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		void AddinInstall();

		// Token: 0x0600275E RID: 10078
		[DispId(1553)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		void AddinUninstall();

		// Token: 0x0600275F RID: 10079
		[DispId(1554)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		void WindowResize([MarshalAs(UnmanagedType.Interface)] [In] Window Wn);

		// Token: 0x06002760 RID: 10080
		[DispId(1556)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		void WindowActivate([MarshalAs(UnmanagedType.Interface)] [In] Window Wn);

		// Token: 0x06002761 RID: 10081
		[DispId(1557)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		void WindowDeactivate([MarshalAs(UnmanagedType.Interface)] [In] Window Wn);

		// Token: 0x06002762 RID: 10082
		[DispId(1558)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		void SheetSelectionChange([MarshalAs(UnmanagedType.IDispatch)] [In] object Sh, [MarshalAs(UnmanagedType.Interface)] [In] Range Target);

		// Token: 0x06002763 RID: 10083
		[DispId(1559)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		void SheetBeforeDoubleClick([MarshalAs(UnmanagedType.IDispatch)] [In] object Sh, [MarshalAs(UnmanagedType.Interface)] [In] Range Target, [In] [Out] ref bool Cancel);

		// Token: 0x06002764 RID: 10084
		[DispId(1560)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		void SheetBeforeRightClick([MarshalAs(UnmanagedType.IDispatch)] [In] object Sh, [MarshalAs(UnmanagedType.Interface)] [In] Range Target, [In] [Out] ref bool Cancel);

		// Token: 0x06002765 RID: 10085
		[DispId(1561)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		void SheetActivate([MarshalAs(UnmanagedType.IDispatch)] [In] object Sh);

		// Token: 0x06002766 RID: 10086
		[DispId(1562)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		void SheetDeactivate([MarshalAs(UnmanagedType.IDispatch)] [In] object Sh);

		// Token: 0x06002767 RID: 10087
		[DispId(1563)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		void SheetCalculate([MarshalAs(UnmanagedType.IDispatch)] [In] object Sh);

		// Token: 0x06002768 RID: 10088
		[DispId(1564)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		void SheetChange([MarshalAs(UnmanagedType.IDispatch)] [In] object Sh, [MarshalAs(UnmanagedType.Interface)] [In] Range Target);

		// Token: 0x06002769 RID: 10089
		[DispId(1854)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		void SheetFollowHyperlink([MarshalAs(UnmanagedType.IDispatch)] [In] object Sh, [MarshalAs(UnmanagedType.Interface)] [In] Hyperlink Target);

		// Token: 0x0600276A RID: 10090
		[DispId(2157)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		void SheetPivotTableUpdate([MarshalAs(UnmanagedType.IDispatch)] [In] object Sh, [MarshalAs(UnmanagedType.Interface)] [In] PivotTable Target);

		// Token: 0x0600276B RID: 10091
		[DispId(2158)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		void PivotTableCloseConnection([MarshalAs(UnmanagedType.Interface)] [In] PivotTable Target);

		// Token: 0x0600276C RID: 10092
		[DispId(2159)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		void PivotTableOpenConnection([MarshalAs(UnmanagedType.Interface)] [In] PivotTable Target);

		// Token: 0x0600276D RID: 10093
		[DispId(2266)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		void Sync([In] MsoSyncEventType SyncEventType);

		// Token: 0x0600276E RID: 10094
		[DispId(2283)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		void BeforeXmlImport([MarshalAs(UnmanagedType.Interface)] [In] XmlMap Map, [MarshalAs(UnmanagedType.BStr)] [In] string Url, [In] bool IsRefresh, [In] [Out] ref bool Cancel);

		// Token: 0x0600276F RID: 10095
		[DispId(2285)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		void AfterXmlImport([MarshalAs(UnmanagedType.Interface)] [In] XmlMap Map, [In] bool IsRefresh, [In] XlXmlImportResult Result);

		// Token: 0x06002770 RID: 10096
		[DispId(2287)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		void BeforeXmlExport([MarshalAs(UnmanagedType.Interface)] [In] XmlMap Map, [MarshalAs(UnmanagedType.BStr)] [In] string Url, [In] [Out] ref bool Cancel);

		// Token: 0x06002771 RID: 10097
		[DispId(2288)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		void AfterXmlExport([MarshalAs(UnmanagedType.Interface)] [In] XmlMap Map, [MarshalAs(UnmanagedType.BStr)] [In] string Url, [In] XlXmlExportResult Result);

		// Token: 0x06002772 RID: 10098
		[DispId(2610)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		void RowsetComplete([MarshalAs(UnmanagedType.BStr)] [In] string Description, [MarshalAs(UnmanagedType.BStr)] [In] string Sheet, [In] bool Success);
	}
}
