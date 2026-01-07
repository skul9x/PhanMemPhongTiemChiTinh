using System;
using System.Collections;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Interop.Excel
{
	// Token: 0x0200012F RID: 303
	[TypeLibType(4112)]
	[Guid("00020879-0001-0000-C000-000000000046")]
	[ComImport]
	public interface IDialogs : IEnumerable
	{
		// Token: 0x17000592 RID: 1426
		// (get) Token: 0x06000C10 RID: 3088
		[DispId(148)]
		Application Application { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000593 RID: 1427
		// (get) Token: 0x06000C11 RID: 3089
		[DispId(149)]
		XlCreator Creator { [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000594 RID: 1428
		// (get) Token: 0x06000C12 RID: 3090
		[DispId(150)]
		object Parent { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x17000595 RID: 1429
		// (get) Token: 0x06000C13 RID: 3091
		[DispId(118)]
		int Count { [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000596 RID: 1430
		// (get) Token: 0x06000C14 RID: 3092
		[DispId(170)]
		Dialog Item { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000597 RID: 1431
		[DispId(0)]
		[IndexerName("_Default")]
		Dialog this[[In] XlBuiltInDialog Index]
		{
			[TypeLibFunc(1024)]
			[MethodImpl(MethodImplOptions.InternalCall)]
			[return: MarshalAs(UnmanagedType.Interface)]
			get;
		}

		// Token: 0x06000C16 RID: 3094
		[TypeLibFunc(1024)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.CustomMarshaler, MarshalTypeRef = System.Runtime.InteropServices.CustomMarshalers.EnumeratorToEnumVariantMarshaler)]
		IEnumerator GetEnumerator();
	}
}
