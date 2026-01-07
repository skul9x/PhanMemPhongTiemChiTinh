using System;
using System.Collections;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Word
{
	// Token: 0x020000EC RID: 236
	[Guid("0002094B-0000-0000-C000-000000000046")]
	[DefaultMember("Item")]
	[TypeLibType(4288)]
	[ComImport]
	public interface Columns : IEnumerable
	{
		// Token: 0x060006D2 RID: 1746
		[DispId(-4)]
		[TypeLibFunc(1024)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.CustomMarshaler, MarshalTypeRef = System.Runtime.InteropServices.CustomMarshalers.EnumeratorToEnumVariantMarshaler)]
		IEnumerator GetEnumerator();

		// Token: 0x17000387 RID: 903
		// (get) Token: 0x060006D3 RID: 1747
		[DispId(2)]
		int Count { [DispId(2)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000388 RID: 904
		// (get) Token: 0x060006D4 RID: 1748
		[DispId(1000)]
		Application Application { [DispId(1000)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000389 RID: 905
		// (get) Token: 0x060006D5 RID: 1749
		[DispId(1001)]
		int Creator { [DispId(1001)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x1700038A RID: 906
		// (get) Token: 0x060006D6 RID: 1750
		[DispId(1002)]
		object Parent { [DispId(1002)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x1700038B RID: 907
		// (get) Token: 0x060006D7 RID: 1751
		[DispId(100)]
		Column First { [DispId(100)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x1700038C RID: 908
		// (get) Token: 0x060006D8 RID: 1752
		[DispId(101)]
		Column Last { [DispId(101)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x1700038D RID: 909
		// (get) Token: 0x060006D9 RID: 1753
		// (set) Token: 0x060006DA RID: 1754
		[DispId(3)]
		float Width { [DispId(3)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(3)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700038E RID: 910
		// (get) Token: 0x060006DB RID: 1755
		// (set) Token: 0x060006DC RID: 1756
		[DispId(1100)]
		Borders Borders { [DispId(1100)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; [DispId(1100)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.Interface)] [param: In] set; }

		// Token: 0x1700038F RID: 911
		// (get) Token: 0x060006DD RID: 1757
		[DispId(103)]
		Shading Shading { [DispId(103)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x060006DE RID: 1758
		[DispId(0)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		Column Item([In] int Index);

		// Token: 0x060006DF RID: 1759
		[DispId(5)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		Column Add([MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object BeforeColumn);

		// Token: 0x060006E0 RID: 1760
		[DispId(199)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Select();

		// Token: 0x060006E1 RID: 1761
		[DispId(200)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Delete();

		// Token: 0x060006E2 RID: 1762
		[DispId(201)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void SetWidth([In] float ColumnWidth, [In] WdRulerStyle RulerStyle);

		// Token: 0x060006E3 RID: 1763
		[DispId(202)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void AutoFit();

		// Token: 0x060006E4 RID: 1764
		[DispId(203)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void DistributeWidth();

		// Token: 0x17000390 RID: 912
		// (get) Token: 0x060006E5 RID: 1765
		[DispId(104)]
		int NestingLevel { [DispId(104)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000391 RID: 913
		// (get) Token: 0x060006E6 RID: 1766
		// (set) Token: 0x060006E7 RID: 1767
		[DispId(105)]
		float PreferredWidth { [DispId(105)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(105)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000392 RID: 914
		// (get) Token: 0x060006E8 RID: 1768
		// (set) Token: 0x060006E9 RID: 1769
		[DispId(106)]
		WdPreferredWidthType PreferredWidthType { [DispId(106)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(106)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }
	}
}
