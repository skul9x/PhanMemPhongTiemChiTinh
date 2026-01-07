using System;
using System.Collections;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Word
{
	// Token: 0x020001DD RID: 477
	[DefaultMember("Item")]
	[Guid("000209DF-0000-0000-C000-000000000046")]
	[TypeLibType(4288)]
	[ComImport]
	public interface OtherCorrectionsExceptions : IEnumerable
	{
		// Token: 0x17000B57 RID: 2903
		// (get) Token: 0x060015BB RID: 5563
		[DispId(1000)]
		Application Application { [DispId(1000)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000B58 RID: 2904
		// (get) Token: 0x060015BC RID: 5564
		[DispId(1001)]
		int Creator { [DispId(1001)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000B59 RID: 2905
		// (get) Token: 0x060015BD RID: 5565
		[DispId(1002)]
		object Parent { [DispId(1002)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x060015BE RID: 5566
		[DispId(-4)]
		[TypeLibFunc(1024)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.CustomMarshaler, MarshalTypeRef = System.Runtime.InteropServices.CustomMarshalers.EnumeratorToEnumVariantMarshaler)]
		IEnumerator GetEnumerator();

		// Token: 0x17000B5A RID: 2906
		// (get) Token: 0x060015BF RID: 5567
		[DispId(1)]
		int Count { [DispId(1)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x060015C0 RID: 5568
		[DispId(0)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		OtherCorrectionsException Item([MarshalAs(UnmanagedType.Struct)] [In] ref object Index);

		// Token: 0x060015C1 RID: 5569
		[DispId(101)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		OtherCorrectionsException Add([MarshalAs(UnmanagedType.BStr)] [In] string Name);
	}
}
