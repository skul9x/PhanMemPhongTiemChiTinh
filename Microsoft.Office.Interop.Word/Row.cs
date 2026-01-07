using System;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Interop.Word
{
	// Token: 0x020000E7 RID: 231
	[DefaultMember("Range")]
	[Guid("00020950-0000-0000-C000-000000000046")]
	[TypeLibType(4288)]
	[ComImport]
	public interface Row
	{
		// Token: 0x170003EE RID: 1006
		// (get) Token: 0x0600079C RID: 1948
		[DispId(0)]
		[IndexerName("Range")]
		Range Range { [DispId(0)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170003EF RID: 1007
		// (get) Token: 0x0600079D RID: 1949
		[DispId(1000)]
		Application Application { [DispId(1000)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170003F0 RID: 1008
		// (get) Token: 0x0600079E RID: 1950
		[DispId(1001)]
		int Creator { [DispId(1001)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x170003F1 RID: 1009
		// (get) Token: 0x0600079F RID: 1951
		[DispId(1002)]
		object Parent { [DispId(1002)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x170003F2 RID: 1010
		// (get) Token: 0x060007A0 RID: 1952
		// (set) Token: 0x060007A1 RID: 1953
		[DispId(3)]
		int AllowBreakAcrossPages { [DispId(3)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(3)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170003F3 RID: 1011
		// (get) Token: 0x060007A2 RID: 1954
		// (set) Token: 0x060007A3 RID: 1955
		[DispId(4)]
		WdRowAlignment Alignment { [DispId(4)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(4)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170003F4 RID: 1012
		// (get) Token: 0x060007A4 RID: 1956
		// (set) Token: 0x060007A5 RID: 1957
		[DispId(5)]
		int HeadingFormat { [DispId(5)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(5)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170003F5 RID: 1013
		// (get) Token: 0x060007A6 RID: 1958
		// (set) Token: 0x060007A7 RID: 1959
		[DispId(6)]
		float SpaceBetweenColumns { [DispId(6)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(6)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170003F6 RID: 1014
		// (get) Token: 0x060007A8 RID: 1960
		// (set) Token: 0x060007A9 RID: 1961
		[DispId(7)]
		float Height { [DispId(7)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(7)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170003F7 RID: 1015
		// (get) Token: 0x060007AA RID: 1962
		// (set) Token: 0x060007AB RID: 1963
		[DispId(8)]
		WdRowHeightRule HeightRule { [DispId(8)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(8)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170003F8 RID: 1016
		// (get) Token: 0x060007AC RID: 1964
		// (set) Token: 0x060007AD RID: 1965
		[DispId(9)]
		float LeftIndent { [DispId(9)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(9)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170003F9 RID: 1017
		// (get) Token: 0x060007AE RID: 1966
		[DispId(10)]
		bool IsLast { [DispId(10)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x170003FA RID: 1018
		// (get) Token: 0x060007AF RID: 1967
		[DispId(11)]
		bool IsFirst { [DispId(11)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x170003FB RID: 1019
		// (get) Token: 0x060007B0 RID: 1968
		[DispId(12)]
		int Index { [DispId(12)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x170003FC RID: 1020
		// (get) Token: 0x060007B1 RID: 1969
		[DispId(100)]
		Cells Cells { [DispId(100)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170003FD RID: 1021
		// (get) Token: 0x060007B2 RID: 1970
		// (set) Token: 0x060007B3 RID: 1971
		[DispId(1100)]
		Borders Borders { [DispId(1100)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; [DispId(1100)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.Interface)] [param: In] set; }

		// Token: 0x170003FE RID: 1022
		// (get) Token: 0x060007B4 RID: 1972
		[DispId(103)]
		Shading Shading { [DispId(103)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170003FF RID: 1023
		// (get) Token: 0x060007B5 RID: 1973
		[DispId(104)]
		Row Next { [DispId(104)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000400 RID: 1024
		// (get) Token: 0x060007B6 RID: 1974
		[DispId(105)]
		Row Previous { [DispId(105)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x060007B7 RID: 1975
		[DispId(65535)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Select();

		// Token: 0x060007B8 RID: 1976
		[DispId(200)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Delete();

		// Token: 0x060007B9 RID: 1977
		[DispId(202)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void SetLeftIndent([In] float LeftIndent, [In] WdRulerStyle RulerStyle);

		// Token: 0x060007BA RID: 1978
		[DispId(203)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void SetHeight([In] float RowHeight, [In] WdRowHeightRule HeightRule);

		// Token: 0x060007BB RID: 1979
		[DispId(16)]
		[TypeLibFunc(64)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		Range ConvertToTextOld([MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Separator);

		// Token: 0x060007BC RID: 1980
		[DispId(18)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		Range ConvertToText([MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Separator, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object NestedTables);

		// Token: 0x17000401 RID: 1025
		// (get) Token: 0x060007BD RID: 1981
		[DispId(106)]
		int NestingLevel { [DispId(106)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000402 RID: 1026
		// (get) Token: 0x060007BE RID: 1982
		// (set) Token: 0x060007BF RID: 1983
		[DispId(107)]
		string ID { [DispId(107)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(107)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }
	}
}
