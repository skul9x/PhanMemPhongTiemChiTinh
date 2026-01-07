using System;
using System.Collections;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Word
{
	// Token: 0x0200016D RID: 365
	[TypeLibType(4288)]
	[DefaultMember("Item")]
	[Guid("000209D1-0000-0000-C000-000000000046")]
	[ComImport]
	public interface HangulAndAlphabetExceptions : IEnumerable
	{
		// Token: 0x170008F2 RID: 2290
		// (get) Token: 0x060010B9 RID: 4281
		[DispId(1000)]
		Application Application { [DispId(1000)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170008F3 RID: 2291
		// (get) Token: 0x060010BA RID: 4282
		[DispId(1001)]
		int Creator { [DispId(1001)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x170008F4 RID: 2292
		// (get) Token: 0x060010BB RID: 4283
		[DispId(1002)]
		object Parent { [DispId(1002)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x060010BC RID: 4284
		[DispId(-4)]
		[TypeLibFunc(1024)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.CustomMarshaler, MarshalTypeRef = System.Runtime.InteropServices.CustomMarshalers.EnumeratorToEnumVariantMarshaler)]
		IEnumerator GetEnumerator();

		// Token: 0x170008F5 RID: 2293
		// (get) Token: 0x060010BD RID: 4285
		[DispId(1)]
		int Count { [DispId(1)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x060010BE RID: 4286
		[DispId(0)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		HangulAndAlphabetException Item([MarshalAs(UnmanagedType.Struct)] [In] ref object Index);

		// Token: 0x060010BF RID: 4287
		[DispId(101)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		HangulAndAlphabetException Add([MarshalAs(UnmanagedType.BStr)] [In] string Name);
	}
}
