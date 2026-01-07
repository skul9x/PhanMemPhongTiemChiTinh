using System;
using System.Collections;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Word
{
	// Token: 0x02000164 RID: 356
	[TypeLibType(4288)]
	[Guid("000209AE-0000-0000-C000-000000000046")]
	[DefaultMember("Item")]
	[ComImport]
	public interface ReadabilityStatistics : IEnumerable
	{
		// Token: 0x17000817 RID: 2071
		// (get) Token: 0x06000F16 RID: 3862
		[DispId(1000)]
		Application Application { [DispId(1000)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000818 RID: 2072
		// (get) Token: 0x06000F17 RID: 3863
		[DispId(1001)]
		int Creator { [DispId(1001)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000819 RID: 2073
		// (get) Token: 0x06000F18 RID: 3864
		[DispId(1002)]
		object Parent { [DispId(1002)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x06000F19 RID: 3865
		[TypeLibFunc(1024)]
		[DispId(-4)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.CustomMarshaler, MarshalTypeRef = System.Runtime.InteropServices.CustomMarshalers.EnumeratorToEnumVariantMarshaler)]
		IEnumerator GetEnumerator();

		// Token: 0x1700081A RID: 2074
		// (get) Token: 0x06000F1A RID: 3866
		[DispId(1)]
		int Count { [DispId(1)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x06000F1B RID: 3867
		[DispId(0)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		ReadabilityStatistic Item([MarshalAs(UnmanagedType.Struct)] [In] ref object Index);
	}
}
