using System;
using System.Collections;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Interop.Excel
{
	// Token: 0x0200016B RID: 363
	[TypeLibType(4112)]
	[Guid("00024422-0001-0000-C000-000000000046")]
	[ComImport]
	public interface ICustomViews : IEnumerable
	{
		// Token: 0x17000B00 RID: 2816
		// (get) Token: 0x0600180C RID: 6156
		[DispId(148)]
		Application Application { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000B01 RID: 2817
		// (get) Token: 0x0600180D RID: 6157
		[DispId(149)]
		XlCreator Creator { [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000B02 RID: 2818
		// (get) Token: 0x0600180E RID: 6158
		[DispId(150)]
		object Parent { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x17000B03 RID: 2819
		// (get) Token: 0x0600180F RID: 6159
		[DispId(118)]
		int Count { [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x06001810 RID: 6160
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		CustomView Item([MarshalAs(UnmanagedType.Struct)] [In] object ViewName);

		// Token: 0x06001811 RID: 6161
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		CustomView Add([MarshalAs(UnmanagedType.BStr)] [In] string ViewName, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object PrintSettings, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object RowColSettings);

		// Token: 0x17000B04 RID: 2820
		[DispId(0)]
		[IndexerName("_Default")]
		CustomView this[[MarshalAs(UnmanagedType.Struct)] [In] object ViewName]
		{
			[TypeLibFunc(1024)]
			[MethodImpl(MethodImplOptions.InternalCall)]
			[return: MarshalAs(UnmanagedType.Interface)]
			get;
		}

		// Token: 0x06001813 RID: 6163
		[TypeLibFunc(1024)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.CustomMarshaler, MarshalTypeRef = System.Runtime.InteropServices.CustomMarshalers.EnumeratorToEnumVariantMarshaler)]
		IEnumerator GetEnumerator();
	}
}
