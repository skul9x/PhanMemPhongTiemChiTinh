using System;
using System.Collections;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Interop.Word
{
	// Token: 0x02000136 RID: 310
	[Guid("00020980-0000-0000-C000-000000000046")]
	[TypeLibType(4288)]
	[ComImport]
	public interface Revisions : IEnumerable
	{
		// Token: 0x17000771 RID: 1905
		// (get) Token: 0x06000E00 RID: 3584
		[DispId(1000)]
		Application Application { [DispId(1000)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000772 RID: 1906
		// (get) Token: 0x06000E01 RID: 3585
		[DispId(1001)]
		int Creator { [DispId(1001)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000773 RID: 1907
		// (get) Token: 0x06000E02 RID: 3586
		[DispId(1002)]
		object Parent { [DispId(1002)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x06000E03 RID: 3587
		[TypeLibFunc(1024)]
		[DispId(-4)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.CustomMarshaler, MarshalTypeRef = System.Runtime.InteropServices.CustomMarshalers.EnumeratorToEnumVariantMarshaler)]
		IEnumerator GetEnumerator();

		// Token: 0x17000774 RID: 1908
		// (get) Token: 0x06000E04 RID: 3588
		[DispId(5)]
		int Count { [DispId(5)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000775 RID: 1909
		[DispId(0)]
		Revision this[[In] int Index]
		{
			[DispId(0)]
			[MethodImpl(MethodImplOptions.InternalCall)]
			[return: MarshalAs(UnmanagedType.Interface)]
			get;
		}

		// Token: 0x06000E06 RID: 3590
		[DispId(101)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void AcceptAll();

		// Token: 0x06000E07 RID: 3591
		[DispId(102)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void RejectAll();
	}
}
