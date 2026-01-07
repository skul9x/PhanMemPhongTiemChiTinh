using System;
using System.Collections;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Interop.Excel
{
	// Token: 0x02000265 RID: 613
	[InterfaceType(2)]
	[Guid("00020896-0000-0000-C000-000000000046")]
	[TypeLibType(4096)]
	[ComImport]
	public interface Scenarios
	{
		// Token: 0x17001763 RID: 5987
		// (get) Token: 0x06002F44 RID: 12100
		[DispId(148)]
		Application Application { [DispId(148)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17001764 RID: 5988
		// (get) Token: 0x06002F45 RID: 12101
		[DispId(149)]
		XlCreator Creator { [DispId(149)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; }

		// Token: 0x17001765 RID: 5989
		// (get) Token: 0x06002F46 RID: 12102
		[DispId(150)]
		object Parent { [DispId(150)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x06002F47 RID: 12103
		[DispId(181)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		Scenario Add([MarshalAs(UnmanagedType.BStr)] [In] string Name, [MarshalAs(UnmanagedType.Struct)] [In] object ChangingCells, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Values, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Comment, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Locked, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Hidden);

		// Token: 0x17001766 RID: 5990
		// (get) Token: 0x06002F48 RID: 12104
		[DispId(118)]
		int Count { [DispId(118)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; }

		// Token: 0x06002F49 RID: 12105
		[DispId(913)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Struct)]
		object CreateSummary([In] XlSummaryReportType ReportType = XlSummaryReportType.xlStandardSummary, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object ResultCells);

		// Token: 0x06002F4A RID: 12106
		[DispId(170)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		Scenario Item([MarshalAs(UnmanagedType.Struct)] [In] object Index);

		// Token: 0x06002F4B RID: 12107
		[DispId(564)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Struct)]
		object Merge([MarshalAs(UnmanagedType.Struct)] [In] object Source);

		// Token: 0x06002F4C RID: 12108
		[TypeLibFunc(1024)]
		[DispId(-4)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.CustomMarshaler, MarshalTypeRef = System.Runtime.InteropServices.CustomMarshalers.EnumeratorToEnumVariantMarshaler)]
		IEnumerator GetEnumerator();
	}
}
