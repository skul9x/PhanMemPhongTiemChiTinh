using System;
using System.Collections;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Interop.Excel
{
	// Token: 0x02000175 RID: 373
	[Guid("0002442B-0001-0000-C000-000000000046")]
	[TypeLibType(4112)]
	[ComImport]
	public interface IParameters : IEnumerable
	{
		// Token: 0x17000B7E RID: 2942
		// (get) Token: 0x060018F0 RID: 6384
		[DispId(148)]
		Application Application { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000B7F RID: 2943
		// (get) Token: 0x060018F1 RID: 6385
		[DispId(149)]
		XlCreator Creator { [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000B80 RID: 2944
		// (get) Token: 0x060018F2 RID: 6386
		[DispId(150)]
		object Parent { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x060018F3 RID: 6387
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		Parameter Add([MarshalAs(UnmanagedType.BStr)] [In] string Name, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object iDataType);

		// Token: 0x17000B81 RID: 2945
		// (get) Token: 0x060018F4 RID: 6388
		[DispId(118)]
		int Count { [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x060018F5 RID: 6389
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		Parameter Item([MarshalAs(UnmanagedType.Struct)] [In] object Index);

		// Token: 0x17000B82 RID: 2946
		[DispId(0)]
		[IndexerName("_Default")]
		Parameter this[[MarshalAs(UnmanagedType.Struct)] [In] object Index]
		{
			[TypeLibFunc(1024)]
			[MethodImpl(MethodImplOptions.InternalCall)]
			[return: MarshalAs(UnmanagedType.Interface)]
			get;
		}

		// Token: 0x060018F7 RID: 6391
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Delete();

		// Token: 0x060018F8 RID: 6392
		[TypeLibFunc(1024)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.CustomMarshaler, MarshalTypeRef = System.Runtime.InteropServices.CustomMarshalers.EnumeratorToEnumVariantMarshaler)]
		IEnumerator GetEnumerator();
	}
}
