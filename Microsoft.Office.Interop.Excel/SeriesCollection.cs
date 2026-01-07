using System;
using System.Collections;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Interop.Excel
{
	// Token: 0x020002A8 RID: 680
	[InterfaceType(2)]
	[TypeLibType(4096)]
	[Guid("0002086C-0000-0000-C000-000000000046")]
	[DefaultMember("_Default")]
	[ComImport]
	public interface SeriesCollection
	{
		// Token: 0x17001C47 RID: 7239
		// (get) Token: 0x06003949 RID: 14665
		[DispId(148)]
		Application Application { [DispId(148)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17001C48 RID: 7240
		// (get) Token: 0x0600394A RID: 14666
		[DispId(149)]
		XlCreator Creator { [DispId(149)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; }

		// Token: 0x17001C49 RID: 7241
		// (get) Token: 0x0600394B RID: 14667
		[DispId(150)]
		object Parent { [DispId(150)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x0600394C RID: 14668
		[DispId(181)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		Series Add([MarshalAs(UnmanagedType.Struct)] [In] object Source, [In] XlRowCol Rowcol = (XlRowCol)(-4105), [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object SeriesLabels, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object CategoryLabels, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Replace);

		// Token: 0x17001C4A RID: 7242
		// (get) Token: 0x0600394D RID: 14669
		[DispId(118)]
		int Count { [DispId(118)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; }

		// Token: 0x0600394E RID: 14670
		[DispId(227)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Struct)]
		object Extend([MarshalAs(UnmanagedType.Struct)] [In] object Source, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Rowcol, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object CategoryLabels);

		// Token: 0x0600394F RID: 14671
		[DispId(170)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		Series Item([MarshalAs(UnmanagedType.Struct)] [In] object Index);

		// Token: 0x06003950 RID: 14672
		[TypeLibFunc(1024)]
		[DispId(-4)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.CustomMarshaler, MarshalTypeRef = System.Runtime.InteropServices.CustomMarshalers.EnumeratorToEnumVariantMarshaler)]
		IEnumerator GetEnumerator();

		// Token: 0x06003951 RID: 14673
		[DispId(211)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Struct)]
		object Paste([In] XlRowCol Rowcol = XlRowCol.xlColumns, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object SeriesLabels, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object CategoryLabels, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Replace, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object NewSeries);

		// Token: 0x06003952 RID: 14674
		[DispId(1117)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		Series NewSeries();

		// Token: 0x06003953 RID: 14675
		[DispId(0)]
		[TypeLibFunc(1024)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		Series _Default([MarshalAs(UnmanagedType.Struct)] [In] object Index);
	}
}
