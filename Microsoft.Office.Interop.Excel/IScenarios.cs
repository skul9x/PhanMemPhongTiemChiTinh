using System;
using System.Collections;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Interop.Excel
{
	// Token: 0x02000149 RID: 329
	[Guid("00020896-0001-0000-C000-000000000046")]
	[TypeLibType(4112)]
	[ComImport]
	public interface IScenarios : IEnumerable
	{
		// Token: 0x170007E7 RID: 2023
		// (get) Token: 0x06001121 RID: 4385
		[DispId(148)]
		Application Application { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170007E8 RID: 2024
		// (get) Token: 0x06001122 RID: 4386
		[DispId(149)]
		XlCreator Creator { [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x170007E9 RID: 2025
		// (get) Token: 0x06001123 RID: 4387
		[DispId(150)]
		object Parent { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x06001124 RID: 4388
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		Scenario Add([MarshalAs(UnmanagedType.BStr)] [In] string Name, [MarshalAs(UnmanagedType.Struct)] [In] object ChangingCells, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Values, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Comment, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Locked, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Hidden);

		// Token: 0x170007EA RID: 2026
		// (get) Token: 0x06001125 RID: 4389
		[DispId(118)]
		int Count { [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x06001126 RID: 4390
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Struct)]
		object CreateSummary([In] XlSummaryReportType ReportType = XlSummaryReportType.xlStandardSummary, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object ResultCells);

		// Token: 0x06001127 RID: 4391
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		Scenario Item([MarshalAs(UnmanagedType.Struct)] [In] object Index);

		// Token: 0x06001128 RID: 4392
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Struct)]
		object Merge([MarshalAs(UnmanagedType.Struct)] [In] object Source);

		// Token: 0x06001129 RID: 4393
		[TypeLibFunc(1024)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.CustomMarshaler, MarshalTypeRef = System.Runtime.InteropServices.CustomMarshalers.EnumeratorToEnumVariantMarshaler)]
		IEnumerator GetEnumerator();
	}
}
