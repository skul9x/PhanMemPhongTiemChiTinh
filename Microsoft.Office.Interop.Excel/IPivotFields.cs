using System;
using System.Collections;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Interop.Excel
{
	// Token: 0x02000129 RID: 297
	[Guid("00020875-0001-0000-C000-000000000046")]
	[TypeLibType(4112)]
	[ComImport]
	public interface IPivotFields : IEnumerable
	{
		// Token: 0x17000562 RID: 1378
		// (get) Token: 0x06000BC2 RID: 3010
		[DispId(148)]
		Application Application { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000563 RID: 1379
		// (get) Token: 0x06000BC3 RID: 3011
		[DispId(149)]
		XlCreator Creator { [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000564 RID: 1380
		// (get) Token: 0x06000BC4 RID: 3012
		[DispId(150)]
		PivotTable Parent { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000565 RID: 1381
		// (get) Token: 0x06000BC5 RID: 3013
		[DispId(118)]
		int Count { [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x06000BC6 RID: 3014
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.IDispatch)]
		object Item([MarshalAs(UnmanagedType.Struct)] [In] object Index);

		// Token: 0x06000BC7 RID: 3015
		[TypeLibFunc(1024)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.CustomMarshaler, MarshalTypeRef = System.Runtime.InteropServices.CustomMarshalers.EnumeratorToEnumVariantMarshaler)]
		IEnumerator GetEnumerator();
	}
}
