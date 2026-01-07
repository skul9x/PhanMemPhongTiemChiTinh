using System;
using System.Collections;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Word
{
	// Token: 0x02000136 RID: 310
	[Guid("00020980-0000-0000-C000-000000000046")]
	[DefaultMember("Item")]
	[TypeLibType(4288)]
	[ComImport]
	public interface Revisions : IEnumerable
	{
		// Token: 0x17000656 RID: 1622
		// (get) Token: 0x06000C0C RID: 3084
		[DispId(1000)]
		Application Application { [DispId(1000)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000657 RID: 1623
		// (get) Token: 0x06000C0D RID: 3085
		[DispId(1001)]
		int Creator { [DispId(1001)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000658 RID: 1624
		// (get) Token: 0x06000C0E RID: 3086
		[DispId(1002)]
		object Parent { [DispId(1002)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x06000C0F RID: 3087
		[TypeLibFunc(1024)]
		[DispId(-4)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.CustomMarshaler, MarshalTypeRef = System.Runtime.InteropServices.CustomMarshalers.EnumeratorToEnumVariantMarshaler)]
		IEnumerator GetEnumerator();

		// Token: 0x17000659 RID: 1625
		// (get) Token: 0x06000C10 RID: 3088
		[DispId(5)]
		int Count { [DispId(5)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x06000C11 RID: 3089
		[DispId(0)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		Revision Item([In] int Index);

		// Token: 0x06000C12 RID: 3090
		[DispId(101)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void AcceptAll();

		// Token: 0x06000C13 RID: 3091
		[DispId(102)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void RejectAll();
	}
}
