using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Interop.Excel
{
	// Token: 0x020000AD RID: 173
	[TypeIdentifier]
	[Guid("000208D8-0000-0000-C000-000000000046")]
	[CompilerGenerated]
	[ComImport]
	public interface _Worksheet
	{
		// Token: 0x06000734 RID: 1844
		void _VtblGap1_11();

		// Token: 0x170001E6 RID: 486
		// (get) Token: 0x06000735 RID: 1845
		// (set) Token: 0x06000736 RID: 1846
		string Name { [DispId(110)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(110)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x06000737 RID: 1847
		void _VtblGap2_7();

		// Token: 0x170001E7 RID: 487
		// (get) Token: 0x06000738 RID: 1848
		PageSetup PageSetup { [DispId(998)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x06000739 RID: 1849
		void _VtblGap3_24();

		// Token: 0x170001E8 RID: 488
		// (get) Token: 0x0600073A RID: 1850
		Range Cells { [DispId(238)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x0600073B RID: 1851
		void _VtblGap4_47();

		// Token: 0x170001E9 RID: 489
		// (get) Token: 0x0600073C RID: 1852
		Range Range { [DispId(197)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x0600073D RID: 1853
		void _VtblGap5_32();

		// Token: 0x0600073E RID: 1854
		[DispId(1772)]
		[LCIDConversion(8)]
		void PrintOut([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object From, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object To, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Copies, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Preview, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object ActivePrinter, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object PrintToFile, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Collate, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object PrToFileName);
	}
}
