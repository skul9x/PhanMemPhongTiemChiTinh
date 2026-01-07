using System;
using System.Collections;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Interop.Excel
{
	// Token: 0x0200011A RID: 282
	[TypeLibType(4112)]
	[Guid("00020863-0001-0000-C000-000000000046")]
	[ComImport]
	public interface IMenuBars : IEnumerable
	{
		// Token: 0x17000415 RID: 1045
		// (get) Token: 0x06000950 RID: 2384
		[DispId(148)]
		Application Application { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000416 RID: 1046
		// (get) Token: 0x06000951 RID: 2385
		[DispId(149)]
		XlCreator Creator { [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000417 RID: 1047
		// (get) Token: 0x06000952 RID: 2386
		[DispId(150)]
		object Parent { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x06000953 RID: 2387
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		MenuBar Add([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Name);

		// Token: 0x17000418 RID: 1048
		// (get) Token: 0x06000954 RID: 2388
		[DispId(118)]
		int Count { [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000419 RID: 1049
		[DispId(0)]
		[IndexerName("_Default")]
		MenuBar this[[MarshalAs(UnmanagedType.Struct)] [In] object Index]
		{
			[TypeLibFunc(1024)]
			[MethodImpl(MethodImplOptions.InternalCall)]
			[return: MarshalAs(UnmanagedType.Interface)]
			get;
		}

		// Token: 0x1700041A RID: 1050
		// (get) Token: 0x06000956 RID: 2390
		[DispId(170)]
		MenuBar Item { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x06000957 RID: 2391
		[TypeLibFunc(1024)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.CustomMarshaler, MarshalTypeRef = System.Runtime.InteropServices.CustomMarshalers.EnumeratorToEnumVariantMarshaler)]
		IEnumerator GetEnumerator();
	}
}
