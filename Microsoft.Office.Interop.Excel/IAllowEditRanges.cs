using System;
using System.Collections;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Interop.Excel
{
	// Token: 0x020001D5 RID: 469
	[TypeLibType(4112)]
	[Guid("0002446A-0001-0000-C000-000000000046")]
	[ComImport]
	public interface IAllowEditRanges : IEnumerable
	{
		// Token: 0x1700100F RID: 4111
		// (get) Token: 0x06002066 RID: 8294
		[DispId(118)]
		int Count { [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17001010 RID: 4112
		// (get) Token: 0x06002067 RID: 8295
		[DispId(170)]
		AllowEditRange Item { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x06002068 RID: 8296
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		AllowEditRange Add([MarshalAs(UnmanagedType.BStr)] [In] string Title, [MarshalAs(UnmanagedType.Interface)] [In] Range Range, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Password);

		// Token: 0x17001011 RID: 4113
		[DispId(0)]
		[IndexerName("_Default")]
		AllowEditRange this[[MarshalAs(UnmanagedType.Struct)] [In] object Index]
		{
			[TypeLibFunc(1024)]
			[MethodImpl(MethodImplOptions.InternalCall)]
			[return: MarshalAs(UnmanagedType.Interface)]
			get;
		}

		// Token: 0x0600206A RID: 8298
		[TypeLibFunc(1024)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.CustomMarshaler, MarshalTypeRef = System.Runtime.InteropServices.CustomMarshalers.EnumeratorToEnumVariantMarshaler)]
		IEnumerator GetEnumerator();
	}
}
