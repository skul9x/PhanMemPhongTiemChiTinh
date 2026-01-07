using System;
using System.Collections;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Word
{
	// Token: 0x020000EA RID: 234
	[TypeLibType(4288)]
	[Guid("0002094D-0000-0000-C000-000000000046")]
	[DefaultMember("Item")]
	[ComImport]
	public interface Tables : IEnumerable
	{
		// Token: 0x06000691 RID: 1681
		[TypeLibFunc(1024)]
		[DispId(-4)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.CustomMarshaler, MarshalTypeRef = System.Runtime.InteropServices.CustomMarshalers.EnumeratorToEnumVariantMarshaler)]
		IEnumerator GetEnumerator();

		// Token: 0x17000367 RID: 871
		// (get) Token: 0x06000692 RID: 1682
		[DispId(2)]
		int Count { [DispId(2)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000368 RID: 872
		// (get) Token: 0x06000693 RID: 1683
		[DispId(1000)]
		Application Application { [DispId(1000)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000369 RID: 873
		// (get) Token: 0x06000694 RID: 1684
		[DispId(1001)]
		int Creator { [DispId(1001)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x1700036A RID: 874
		// (get) Token: 0x06000695 RID: 1685
		[DispId(1002)]
		object Parent { [DispId(1002)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x06000696 RID: 1686
		[DispId(0)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		Table Item([In] int Index);

		// Token: 0x06000697 RID: 1687
		[TypeLibFunc(64)]
		[DispId(4)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		Table AddOld([MarshalAs(UnmanagedType.Interface)] [In] Range Range, [In] int NumRows, [In] int NumColumns);

		// Token: 0x06000698 RID: 1688
		[DispId(200)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		Table Add([MarshalAs(UnmanagedType.Interface)] [In] Range Range, [In] int NumRows, [In] int NumColumns, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object DefaultTableBehavior, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object AutoFitBehavior);

		// Token: 0x1700036B RID: 875
		// (get) Token: 0x06000699 RID: 1689
		[DispId(100)]
		int NestingLevel { [DispId(100)] [MethodImpl(MethodImplOptions.InternalCall)] get; }
	}
}
