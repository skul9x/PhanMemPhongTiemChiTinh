using System;
using System.Collections;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Interop.Excel
{
	// Token: 0x020000A6 RID: 166
	[InterfaceType(ComInterfaceType.InterfaceIsIDispatch)]
	[TypeIdentifier]
	[Guid("00020846-0000-0000-C000-000000000046")]
	[CompilerGenerated]
	[ComImport]
	public interface Range : IEnumerable
	{
		// Token: 0x060006FE RID: 1790
		void _VtblGap1_15();

		// Token: 0x060006FF RID: 1791
		[DispId(237)]
		[PreserveSig]
		[return: MarshalAs(UnmanagedType.Struct)]
		object AutoFit();

		// Token: 0x06000700 RID: 1792
		void _VtblGap2_3();

		// Token: 0x170001D6 RID: 470
		// (get) Token: 0x06000701 RID: 1793
		Borders Borders { [DispId(435)] [PreserveSig] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x06000702 RID: 1794
		void _VtblGap3_25();

		// Token: 0x170001D7 RID: 471
		[IndexerName("_Default")]
		object this[[MarshalAs(UnmanagedType.Struct)] [In] [Optional] object RowIndex, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object ColumnIndex]
		{
			[DispId(0)]
			[PreserveSig]
			[return: MarshalAs(UnmanagedType.Struct)]
			get;
			[DispId(0)]
			[PreserveSig]
			[param: MarshalAs(UnmanagedType.Struct)]
			[param: In]
			[param: Optional]
			set;
		}

		// Token: 0x06000705 RID: 1797
		void _VtblGap4_7();

		// Token: 0x170001D8 RID: 472
		// (get) Token: 0x06000706 RID: 1798
		Range EntireColumn { [DispId(246)] [PreserveSig] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x06000707 RID: 1799
		void _VtblGap5_8();

		// Token: 0x170001D9 RID: 473
		// (get) Token: 0x06000708 RID: 1800
		Font Font { [DispId(146)] [PreserveSig] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x06000709 RID: 1801
		void _VtblGap6_10();

		// Token: 0x170001DA RID: 474
		// (get) Token: 0x0600070A RID: 1802
		// (set) Token: 0x0600070B RID: 1803
		object FormulaR1C1 { [DispId(264)] [PreserveSig] [return: MarshalAs(UnmanagedType.Struct)] get; [DispId(264)] [PreserveSig] [param: MarshalAs(UnmanagedType.Struct)] [param: In] set; }

		// Token: 0x0600070C RID: 1804
		void _VtblGap7_10();

		// Token: 0x170001DB RID: 475
		// (get) Token: 0x0600070D RID: 1805
		// (set) Token: 0x0600070E RID: 1806
		object HorizontalAlignment { [DispId(136)] [PreserveSig] [return: MarshalAs(UnmanagedType.Struct)] get; [DispId(136)] [PreserveSig] [param: MarshalAs(UnmanagedType.Struct)] [param: In] set; }

		// Token: 0x0600070F RID: 1807
		void _VtblGap8_4();

		// Token: 0x170001DC RID: 476
		// (get) Token: 0x06000710 RID: 1808
		Interior Interior { [DispId(129)] [PreserveSig] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x06000711 RID: 1809
		void _VtblGap9_9();

		// Token: 0x06000712 RID: 1810
		[DispId(564)]
		[PreserveSig]
		void Merge([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Across);

		// Token: 0x06000713 RID: 1811
		void _VtblGap10_15();

		// Token: 0x170001DD RID: 477
		// (get) Token: 0x06000714 RID: 1812
		// (set) Token: 0x06000715 RID: 1813
		object Orientation { [DispId(134)] [PreserveSig] [return: MarshalAs(UnmanagedType.Struct)] get; [DispId(134)] [PreserveSig] [param: MarshalAs(UnmanagedType.Struct)] [param: In] set; }

		// Token: 0x06000716 RID: 1814
		void _VtblGap11_55();

		// Token: 0x170001DE RID: 478
		// (get) Token: 0x06000717 RID: 1815
		// (set) Token: 0x06000718 RID: 1816
		object Value2 { [DispId(1388)] [PreserveSig] [return: MarshalAs(UnmanagedType.Struct)] get; [DispId(1388)] [PreserveSig] [param: MarshalAs(UnmanagedType.Struct)] [param: In] set; }

		// Token: 0x170001DF RID: 479
		// (get) Token: 0x06000719 RID: 1817
		// (set) Token: 0x0600071A RID: 1818
		object VerticalAlignment { [DispId(137)] [PreserveSig] [return: MarshalAs(UnmanagedType.Struct)] get; [DispId(137)] [PreserveSig] [param: MarshalAs(UnmanagedType.Struct)] [param: In] set; }
	}
}
