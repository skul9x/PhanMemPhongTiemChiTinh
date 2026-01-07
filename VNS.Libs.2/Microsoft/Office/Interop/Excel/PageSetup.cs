using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Interop.Excel
{
	// Token: 0x020000B2 RID: 178
	[InterfaceType(ComInterfaceType.InterfaceIsIDispatch)]
	[Guid("000208B4-0000-0000-C000-000000000046")]
	[CompilerGenerated]
	[TypeIdentifier]
	[ComImport]
	public interface PageSetup
	{
		// Token: 0x0600074C RID: 1868
		void _VtblGap1_5();

		// Token: 0x170001EF RID: 495
		// (get) Token: 0x0600074D RID: 1869
		// (set) Token: 0x0600074E RID: 1870
		double BottomMargin { [DispId(1002)] [PreserveSig] get; [DispId(1002)] [PreserveSig] [param: In] set; }

		// Token: 0x0600074F RID: 1871
		void _VtblGap2_14();

		// Token: 0x170001F0 RID: 496
		// (get) Token: 0x06000750 RID: 1872
		// (set) Token: 0x06000751 RID: 1873
		object FitToPagesTall { [DispId(1013)] [PreserveSig] [return: MarshalAs(UnmanagedType.Struct)] get; [DispId(1013)] [PreserveSig] [param: MarshalAs(UnmanagedType.Struct)] [param: In] set; }

		// Token: 0x170001F1 RID: 497
		// (get) Token: 0x06000752 RID: 1874
		// (set) Token: 0x06000753 RID: 1875
		object FitToPagesWide { [DispId(1014)] [PreserveSig] [return: MarshalAs(UnmanagedType.Struct)] get; [DispId(1014)] [PreserveSig] [param: MarshalAs(UnmanagedType.Struct)] [param: In] set; }

		// Token: 0x170001F2 RID: 498
		// (get) Token: 0x06000754 RID: 1876
		// (set) Token: 0x06000755 RID: 1877
		double FooterMargin { [DispId(1015)] [PreserveSig] get; [DispId(1015)] [PreserveSig] [param: In] set; }

		// Token: 0x170001F3 RID: 499
		// (get) Token: 0x06000756 RID: 1878
		// (set) Token: 0x06000757 RID: 1879
		double HeaderMargin { [DispId(1016)] [PreserveSig] get; [DispId(1016)] [PreserveSig] [param: In] set; }

		// Token: 0x06000758 RID: 1880
		void _VtblGap3_4();

		// Token: 0x170001F4 RID: 500
		// (get) Token: 0x06000759 RID: 1881
		// (set) Token: 0x0600075A RID: 1882
		double LeftMargin { [DispId(999)] [PreserveSig] get; [DispId(999)] [PreserveSig] [param: In] set; }

		// Token: 0x0600075B RID: 1883
		void _VtblGap4_2();

		// Token: 0x170001F5 RID: 501
		// (get) Token: 0x0600075C RID: 1884
		// (set) Token: 0x0600075D RID: 1885
		XlPageOrientation Orientation { [DispId(134)] [PreserveSig] get; [DispId(134)] [PreserveSig] [param: In] set; }

		// Token: 0x170001F6 RID: 502
		// (get) Token: 0x0600075E RID: 1886
		// (set) Token: 0x0600075F RID: 1887
		XlPaperSize PaperSize { [DispId(1007)] [PreserveSig] get; [DispId(1007)] [PreserveSig] [param: In] set; }

		// Token: 0x06000760 RID: 1888
		void _VtblGap5_18();

		// Token: 0x170001F7 RID: 503
		// (get) Token: 0x06000761 RID: 1889
		// (set) Token: 0x06000762 RID: 1890
		double RightMargin { [DispId(1000)] [PreserveSig] get; [DispId(1000)] [PreserveSig] [param: In] set; }

		// Token: 0x170001F8 RID: 504
		// (get) Token: 0x06000763 RID: 1891
		// (set) Token: 0x06000764 RID: 1892
		double TopMargin { [DispId(1001)] [PreserveSig] get; [DispId(1001)] [PreserveSig] [param: In] set; }
	}
}
