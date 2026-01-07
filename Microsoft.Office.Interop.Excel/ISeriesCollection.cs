using System;
using System.Collections;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Interop.Excel
{
	// Token: 0x0200018C RID: 396
	[TypeLibType(4112)]
	[Guid("0002086C-0001-0000-C000-000000000046")]
	[DefaultMember("_Default")]
	[ComImport]
	public interface ISeriesCollection : IEnumerable
	{
		// Token: 0x17000CCB RID: 3275
		// (get) Token: 0x06001B26 RID: 6950
		[DispId(148)]
		Application Application { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000CCC RID: 3276
		// (get) Token: 0x06001B27 RID: 6951
		[DispId(149)]
		XlCreator Creator { [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000CCD RID: 3277
		// (get) Token: 0x06001B28 RID: 6952
		[DispId(150)]
		object Parent { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x06001B29 RID: 6953
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		Series Add([MarshalAs(UnmanagedType.Struct)] [In] object Source, [In] XlRowCol Rowcol = (XlRowCol)(-4105), [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object SeriesLabels, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object CategoryLabels, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Replace);

		// Token: 0x17000CCE RID: 3278
		// (get) Token: 0x06001B2A RID: 6954
		[DispId(118)]
		int Count { [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x06001B2B RID: 6955
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Struct)]
		object Extend([MarshalAs(UnmanagedType.Struct)] [In] object Source, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Rowcol, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object CategoryLabels);

		// Token: 0x06001B2C RID: 6956
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		Series Item([MarshalAs(UnmanagedType.Struct)] [In] object Index);

		// Token: 0x06001B2D RID: 6957
		[TypeLibFunc(1024)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.CustomMarshaler, MarshalTypeRef = System.Runtime.InteropServices.CustomMarshalers.EnumeratorToEnumVariantMarshaler)]
		IEnumerator GetEnumerator();

		// Token: 0x06001B2E RID: 6958
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Struct)]
		object Paste([In] XlRowCol Rowcol = XlRowCol.xlColumns, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object SeriesLabels, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object CategoryLabels, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Replace, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object NewSeries);

		// Token: 0x06001B2F RID: 6959
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		Series NewSeries();

		// Token: 0x06001B30 RID: 6960
		[TypeLibFunc(1024)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		Series _Default([MarshalAs(UnmanagedType.Struct)] [In] object Index);
	}
}
