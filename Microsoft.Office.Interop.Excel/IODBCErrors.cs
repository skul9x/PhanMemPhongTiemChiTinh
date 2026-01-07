using System;
using System.Collections;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Interop.Excel
{
	// Token: 0x02000177 RID: 375
	[Guid("0002442D-0001-0000-C000-000000000046")]
	[TypeLibType(4112)]
	[ComImport]
	public interface IODBCErrors : IEnumerable
	{
		// Token: 0x17000B88 RID: 2952
		// (get) Token: 0x060018FE RID: 6398
		[DispId(148)]
		Application Application { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000B89 RID: 2953
		// (get) Token: 0x060018FF RID: 6399
		[DispId(149)]
		XlCreator Creator { [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000B8A RID: 2954
		// (get) Token: 0x06001900 RID: 6400
		[DispId(150)]
		object Parent { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x17000B8B RID: 2955
		// (get) Token: 0x06001901 RID: 6401
		[DispId(118)]
		int Count { [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x06001902 RID: 6402
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		ODBCError Item([In] int Index);

		// Token: 0x17000B8C RID: 2956
		[DispId(0)]
		[IndexerName("_Default")]
		ODBCError this[[In] int Index]
		{
			[TypeLibFunc(1024)]
			[MethodImpl(MethodImplOptions.InternalCall)]
			[return: MarshalAs(UnmanagedType.Interface)]
			get;
		}

		// Token: 0x06001904 RID: 6404
		[TypeLibFunc(1024)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.CustomMarshaler, MarshalTypeRef = System.Runtime.InteropServices.CustomMarshalers.EnumeratorToEnumVariantMarshaler)]
		IEnumerator GetEnumerator();
	}
}
