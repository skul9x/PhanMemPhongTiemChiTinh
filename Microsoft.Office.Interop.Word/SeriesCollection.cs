using System;
using System.Collections;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Interop.Word
{
	// Token: 0x020002F4 RID: 756
	[Guid("8FEB78F7-35C6-4871-918C-193C3CDD886D")]
	[TypeLibType(4288)]
	[ComImport]
	public interface SeriesCollection : IEnumerable
	{
		// Token: 0x17001206 RID: 4614
		// (get) Token: 0x060022AA RID: 8874
		[DispId(150)]
		object Parent { [DispId(150)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x060022AB RID: 8875
		[DispId(181)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		Series Add([MarshalAs(UnmanagedType.Struct)] [In] object Source, [In] XlRowCol Rowcol = XlRowCol.xlColumns, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object SeriesLabels, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object CategoryLabels, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Replace);

		// Token: 0x17001207 RID: 4615
		// (get) Token: 0x060022AC RID: 8876
		[DispId(118)]
		int Count { [DispId(118)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x060022AD RID: 8877
		[DispId(227)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Struct)]
		object Extend([MarshalAs(UnmanagedType.Struct)] [In] object Source, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Rowcol, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object CategoryLabels);

		// Token: 0x17001208 RID: 4616
		[DispId(0)]
		Series this[[MarshalAs(UnmanagedType.Struct)] [In] object Index]
		{
			[DispId(0)]
			[MethodImpl(MethodImplOptions.InternalCall)]
			[return: MarshalAs(UnmanagedType.Interface)]
			get;
		}

		// Token: 0x060022AF RID: 8879
		[DispId(-4)]
		[TypeLibFunc(1024)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.CustomMarshaler, MarshalTypeRef = System.Runtime.InteropServices.CustomMarshalers.EnumeratorToEnumVariantMarshaler)]
		IEnumerator GetEnumerator();

		// Token: 0x060022B0 RID: 8880
		[DispId(1117)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		Series NewSeries();

		// Token: 0x17001209 RID: 4617
		// (get) Token: 0x060022B1 RID: 8881
		[DispId(148)]
		object Application { [DispId(148)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x1700120A RID: 4618
		// (get) Token: 0x060022B2 RID: 8882
		[DispId(149)]
		int Creator { [DispId(149)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x060022B3 RID: 8883
		[DispId(1610743818)]
		[TypeLibFunc(1024)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		Series _Default([MarshalAs(UnmanagedType.Struct)] [In] object Index);
	}
}
