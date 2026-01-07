using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Microsoft.Office.Core;

namespace Microsoft.Office.Interop.Excel
{
	// Token: 0x02000117 RID: 279
	[TypeLibType(4112)]
	[Guid("00024412-0001-0000-C000-000000000046")]
	[ComImport]
	public interface IWorkbookEvents
	{
		// Token: 0x0600082A RID: 2090
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Open();

		// Token: 0x0600082B RID: 2091
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Activate();

		// Token: 0x0600082C RID: 2092
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Deactivate();

		// Token: 0x0600082D RID: 2093
		[MethodImpl(MethodImplOptions.InternalCall)]
		void BeforeClose([In] [Out] ref bool Cancel);

		// Token: 0x0600082E RID: 2094
		[MethodImpl(MethodImplOptions.InternalCall)]
		void BeforeSave([In] bool SaveAsUI, [In] [Out] ref bool Cancel);

		// Token: 0x0600082F RID: 2095
		[MethodImpl(MethodImplOptions.InternalCall)]
		void BeforePrint([In] [Out] ref bool Cancel);

		// Token: 0x06000830 RID: 2096
		[MethodImpl(MethodImplOptions.InternalCall)]
		void NewSheet([MarshalAs(UnmanagedType.IDispatch)] [In] object Sh);

		// Token: 0x06000831 RID: 2097
		[MethodImpl(MethodImplOptions.InternalCall)]
		void AddinInstall();

		// Token: 0x06000832 RID: 2098
		[MethodImpl(MethodImplOptions.InternalCall)]
		void AddinUninstall();

		// Token: 0x06000833 RID: 2099
		[MethodImpl(MethodImplOptions.InternalCall)]
		void WindowResize([MarshalAs(UnmanagedType.Interface)] [In] Window Wn);

		// Token: 0x06000834 RID: 2100
		[MethodImpl(MethodImplOptions.InternalCall)]
		void WindowActivate([MarshalAs(UnmanagedType.Interface)] [In] Window Wn);

		// Token: 0x06000835 RID: 2101
		[MethodImpl(MethodImplOptions.InternalCall)]
		void WindowDeactivate([MarshalAs(UnmanagedType.Interface)] [In] Window Wn);

		// Token: 0x06000836 RID: 2102
		[MethodImpl(MethodImplOptions.InternalCall)]
		void SheetSelectionChange([MarshalAs(UnmanagedType.IDispatch)] [In] object Sh, [MarshalAs(UnmanagedType.Interface)] [In] Range Target);

		// Token: 0x06000837 RID: 2103
		[MethodImpl(MethodImplOptions.InternalCall)]
		void SheetBeforeDoubleClick([MarshalAs(UnmanagedType.IDispatch)] [In] object Sh, [MarshalAs(UnmanagedType.Interface)] [In] Range Target, [In] [Out] ref bool Cancel);

		// Token: 0x06000838 RID: 2104
		[MethodImpl(MethodImplOptions.InternalCall)]
		void SheetBeforeRightClick([MarshalAs(UnmanagedType.IDispatch)] [In] object Sh, [MarshalAs(UnmanagedType.Interface)] [In] Range Target, [In] [Out] ref bool Cancel);

		// Token: 0x06000839 RID: 2105
		[MethodImpl(MethodImplOptions.InternalCall)]
		void SheetActivate([MarshalAs(UnmanagedType.IDispatch)] [In] object Sh);

		// Token: 0x0600083A RID: 2106
		[MethodImpl(MethodImplOptions.InternalCall)]
		void SheetDeactivate([MarshalAs(UnmanagedType.IDispatch)] [In] object Sh);

		// Token: 0x0600083B RID: 2107
		[MethodImpl(MethodImplOptions.InternalCall)]
		void SheetCalculate([MarshalAs(UnmanagedType.IDispatch)] [In] object Sh);

		// Token: 0x0600083C RID: 2108
		[MethodImpl(MethodImplOptions.InternalCall)]
		void SheetChange([MarshalAs(UnmanagedType.IDispatch)] [In] object Sh, [MarshalAs(UnmanagedType.Interface)] [In] Range Target);

		// Token: 0x0600083D RID: 2109
		[MethodImpl(MethodImplOptions.InternalCall)]
		void SheetFollowHyperlink([MarshalAs(UnmanagedType.IDispatch)] [In] object Sh, [MarshalAs(UnmanagedType.Interface)] [In] Hyperlink Target);

		// Token: 0x0600083E RID: 2110
		[MethodImpl(MethodImplOptions.InternalCall)]
		void SheetPivotTableUpdate([MarshalAs(UnmanagedType.IDispatch)] [In] object Sh, [MarshalAs(UnmanagedType.Interface)] [In] PivotTable Target);

		// Token: 0x0600083F RID: 2111
		[MethodImpl(MethodImplOptions.InternalCall)]
		void PivotTableCloseConnection([MarshalAs(UnmanagedType.Interface)] [In] PivotTable Target);

		// Token: 0x06000840 RID: 2112
		[MethodImpl(MethodImplOptions.InternalCall)]
		void PivotTableOpenConnection([MarshalAs(UnmanagedType.Interface)] [In] PivotTable Target);

		// Token: 0x06000841 RID: 2113
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Sync([In] MsoSyncEventType SyncEventType);

		// Token: 0x06000842 RID: 2114
		[MethodImpl(MethodImplOptions.InternalCall)]
		void BeforeXmlImport([MarshalAs(UnmanagedType.Interface)] [In] XmlMap Map, [MarshalAs(UnmanagedType.BStr)] [In] string Url, [In] bool IsRefresh, [In] [Out] ref bool Cancel);

		// Token: 0x06000843 RID: 2115
		[MethodImpl(MethodImplOptions.InternalCall)]
		void AfterXmlImport([MarshalAs(UnmanagedType.Interface)] [In] XmlMap Map, [In] bool IsRefresh, [In] XlXmlImportResult Result);

		// Token: 0x06000844 RID: 2116
		[MethodImpl(MethodImplOptions.InternalCall)]
		void BeforeXmlExport([MarshalAs(UnmanagedType.Interface)] [In] XmlMap Map, [MarshalAs(UnmanagedType.BStr)] [In] string Url, [In] [Out] ref bool Cancel);

		// Token: 0x06000845 RID: 2117
		[MethodImpl(MethodImplOptions.InternalCall)]
		void AfterXmlExport([MarshalAs(UnmanagedType.Interface)] [In] XmlMap Map, [MarshalAs(UnmanagedType.BStr)] [In] string Url, [In] XlXmlExportResult Result);

		// Token: 0x06000846 RID: 2118
		[MethodImpl(MethodImplOptions.InternalCall)]
		void RowsetComplete([MarshalAs(UnmanagedType.BStr)] [In] string Description, [MarshalAs(UnmanagedType.BStr)] [In] string Sheet, [In] bool Success);
	}
}
