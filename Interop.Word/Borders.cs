using System;
using System.Collections;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Word
{
	// Token: 0x020000FB RID: 251
	[Guid("0002093C-0000-0000-C000-000000000046")]
	[TypeLibType(4288)]
	[DefaultMember("Item")]
	[ComImport]
	public interface Borders : IEnumerable
	{
		// Token: 0x17000402 RID: 1026
		// (get) Token: 0x060007A9 RID: 1961
		[DispId(1000)]
		Application Application { [DispId(1000)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000403 RID: 1027
		// (get) Token: 0x060007AA RID: 1962
		[DispId(1001)]
		int Creator { [DispId(1001)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000404 RID: 1028
		// (get) Token: 0x060007AB RID: 1963
		[DispId(1002)]
		object Parent { [DispId(1002)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x060007AC RID: 1964
		[TypeLibFunc(1024)]
		[DispId(-4)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.CustomMarshaler, MarshalTypeRef = System.Runtime.InteropServices.CustomMarshalers.EnumeratorToEnumVariantMarshaler)]
		IEnumerator GetEnumerator();

		// Token: 0x17000405 RID: 1029
		// (get) Token: 0x060007AD RID: 1965
		[DispId(1)]
		int Count { [DispId(1)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000406 RID: 1030
		// (get) Token: 0x060007AE RID: 1966
		// (set) Token: 0x060007AF RID: 1967
		[DispId(2)]
		int Enable { [DispId(2)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(2)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000407 RID: 1031
		// (get) Token: 0x060007B0 RID: 1968
		// (set) Token: 0x060007B1 RID: 1969
		[DispId(4)]
		int DistanceFromTop { [DispId(4)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(4)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000408 RID: 1032
		// (get) Token: 0x060007B2 RID: 1970
		// (set) Token: 0x060007B3 RID: 1971
		[DispId(5)]
		bool Shadow { [DispId(5)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(5)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000409 RID: 1033
		// (get) Token: 0x060007B4 RID: 1972
		// (set) Token: 0x060007B5 RID: 1973
		[DispId(6)]
		WdLineStyle InsideLineStyle { [DispId(6)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(6)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700040A RID: 1034
		// (get) Token: 0x060007B6 RID: 1974
		// (set) Token: 0x060007B7 RID: 1975
		[DispId(7)]
		WdLineStyle OutsideLineStyle { [DispId(7)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(7)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700040B RID: 1035
		// (get) Token: 0x060007B8 RID: 1976
		// (set) Token: 0x060007B9 RID: 1977
		[DispId(8)]
		WdLineWidth InsideLineWidth { [DispId(8)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(8)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700040C RID: 1036
		// (get) Token: 0x060007BA RID: 1978
		// (set) Token: 0x060007BB RID: 1979
		[DispId(9)]
		WdLineWidth OutsideLineWidth { [DispId(9)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(9)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700040D RID: 1037
		// (get) Token: 0x060007BC RID: 1980
		// (set) Token: 0x060007BD RID: 1981
		[DispId(10)]
		WdColorIndex InsideColorIndex { [DispId(10)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(10)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700040E RID: 1038
		// (get) Token: 0x060007BE RID: 1982
		// (set) Token: 0x060007BF RID: 1983
		[DispId(11)]
		WdColorIndex OutsideColorIndex { [DispId(11)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(11)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700040F RID: 1039
		// (get) Token: 0x060007C0 RID: 1984
		// (set) Token: 0x060007C1 RID: 1985
		[DispId(20)]
		int DistanceFromLeft { [DispId(20)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(20)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000410 RID: 1040
		// (get) Token: 0x060007C2 RID: 1986
		// (set) Token: 0x060007C3 RID: 1987
		[DispId(21)]
		int DistanceFromBottom { [DispId(21)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(21)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000411 RID: 1041
		// (get) Token: 0x060007C4 RID: 1988
		// (set) Token: 0x060007C5 RID: 1989
		[DispId(22)]
		int DistanceFromRight { [DispId(22)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(22)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000412 RID: 1042
		// (get) Token: 0x060007C6 RID: 1990
		// (set) Token: 0x060007C7 RID: 1991
		[DispId(23)]
		bool AlwaysInFront { [DispId(23)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(23)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000413 RID: 1043
		// (get) Token: 0x060007C8 RID: 1992
		// (set) Token: 0x060007C9 RID: 1993
		[DispId(24)]
		bool SurroundHeader { [DispId(24)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(24)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000414 RID: 1044
		// (get) Token: 0x060007CA RID: 1994
		// (set) Token: 0x060007CB RID: 1995
		[DispId(25)]
		bool SurroundFooter { [DispId(25)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(25)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000415 RID: 1045
		// (get) Token: 0x060007CC RID: 1996
		// (set) Token: 0x060007CD RID: 1997
		[DispId(26)]
		bool JoinBorders { [DispId(26)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(26)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000416 RID: 1046
		// (get) Token: 0x060007CE RID: 1998
		[DispId(27)]
		bool HasHorizontal { [DispId(27)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000417 RID: 1047
		// (get) Token: 0x060007CF RID: 1999
		[DispId(28)]
		bool HasVertical { [DispId(28)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000418 RID: 1048
		// (get) Token: 0x060007D0 RID: 2000
		// (set) Token: 0x060007D1 RID: 2001
		[DispId(29)]
		WdBorderDistanceFrom DistanceFrom { [DispId(29)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(29)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000419 RID: 1049
		// (get) Token: 0x060007D2 RID: 2002
		// (set) Token: 0x060007D3 RID: 2003
		[DispId(30)]
		bool EnableFirstPageInSection { [DispId(30)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(30)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700041A RID: 1050
		// (get) Token: 0x060007D4 RID: 2004
		// (set) Token: 0x060007D5 RID: 2005
		[DispId(31)]
		bool EnableOtherPagesInSection { [DispId(31)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(31)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x060007D6 RID: 2006
		[DispId(0)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		Border Item([In] WdBorderType Index);

		// Token: 0x060007D7 RID: 2007
		[DispId(2000)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void ApplyPageBordersToAllSections();

		// Token: 0x1700041B RID: 1051
		// (get) Token: 0x060007D8 RID: 2008
		// (set) Token: 0x060007D9 RID: 2009
		[DispId(32)]
		WdColor InsideColor { [DispId(32)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(32)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700041C RID: 1052
		// (get) Token: 0x060007DA RID: 2010
		// (set) Token: 0x060007DB RID: 2011
		[DispId(33)]
		WdColor OutsideColor { [DispId(33)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(33)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }
	}
}
