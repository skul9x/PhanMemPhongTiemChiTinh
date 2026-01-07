using System;
using System.Collections;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Interop.Excel
{
	// Token: 0x02000113 RID: 275
	[TypeLibType(4112)]
	[Guid("0002085D-0001-0000-C000-000000000046")]
	[ComImport]
	public interface IToolbars : IEnumerable
	{
		// Token: 0x17000373 RID: 883
		// (get) Token: 0x060007F4 RID: 2036
		[DispId(148)]
		Application Application { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000374 RID: 884
		// (get) Token: 0x060007F5 RID: 2037
		[DispId(149)]
		XlCreator Creator { [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000375 RID: 885
		// (get) Token: 0x060007F6 RID: 2038
		[DispId(150)]
		object Parent { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x060007F7 RID: 2039
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		Toolbar Add([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Name);

		// Token: 0x17000376 RID: 886
		// (get) Token: 0x060007F8 RID: 2040
		[DispId(118)]
		int Count { [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000377 RID: 887
		[DispId(0)]
		[IndexerName("_Default")]
		Toolbar this[[MarshalAs(UnmanagedType.Struct)] [In] object Index]
		{
			[TypeLibFunc(1024)]
			[MethodImpl(MethodImplOptions.InternalCall)]
			[return: MarshalAs(UnmanagedType.Interface)]
			get;
		}

		// Token: 0x17000378 RID: 888
		// (get) Token: 0x060007FA RID: 2042
		[DispId(170)]
		Toolbar Item { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x060007FB RID: 2043
		[TypeLibFunc(1024)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.CustomMarshaler, MarshalTypeRef = System.Runtime.InteropServices.CustomMarshalers.EnumeratorToEnumVariantMarshaler)]
		IEnumerator GetEnumerator();
	}
}
