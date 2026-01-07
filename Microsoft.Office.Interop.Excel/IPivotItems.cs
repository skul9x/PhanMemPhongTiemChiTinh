using System;
using System.Collections;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Interop.Excel
{
	// Token: 0x0200012C RID: 300
	[TypeLibType(4112)]
	[Guid("00020877-0001-0000-C000-000000000046")]
	[ComImport]
	public interface IPivotItems : IEnumerable
	{
		// Token: 0x17000581 RID: 1409
		// (get) Token: 0x06000BF3 RID: 3059
		[DispId(148)]
		Application Application { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000582 RID: 1410
		// (get) Token: 0x06000BF4 RID: 3060
		[DispId(149)]
		XlCreator Creator { [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000583 RID: 1411
		// (get) Token: 0x06000BF5 RID: 3061
		[DispId(150)]
		PivotField Parent { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x06000BF6 RID: 3062
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Add([MarshalAs(UnmanagedType.BStr)] [In] string Name);

		// Token: 0x17000584 RID: 1412
		// (get) Token: 0x06000BF7 RID: 3063
		[DispId(118)]
		int Count { [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x06000BF8 RID: 3064
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.IDispatch)]
		object Item([MarshalAs(UnmanagedType.Struct)] [In] object Index);

		// Token: 0x06000BF9 RID: 3065
		[TypeLibFunc(1024)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.CustomMarshaler, MarshalTypeRef = System.Runtime.InteropServices.CustomMarshalers.EnumeratorToEnumVariantMarshaler)]
		IEnumerator GetEnumerator();
	}
}
