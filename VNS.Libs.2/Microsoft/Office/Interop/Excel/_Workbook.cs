using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Interop.Excel
{
	// Token: 0x020000AC RID: 172
	[CompilerGenerated]
	[TypeIdentifier]
	[Guid("000208DA-0000-0000-C000-000000000046")]
	[ComImport]
	public interface _Workbook
	{
		// Token: 0x0600072C RID: 1836
		void _VtblGap1_7();

		// Token: 0x170001E4 RID: 484
		// (get) Token: 0x0600072D RID: 1837
		object ActiveSheet { [DispId(307)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x0600072E RID: 1838
		void _VtblGap2_12();

		// Token: 0x0600072F RID: 1839
		[DispId(277)]
		[LCIDConversion(3)]
		void Close([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object SaveChanges, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Filename, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object RouteWorkbook);

		// Token: 0x06000730 RID: 1840
		void _VtblGap3_103();

		// Token: 0x170001E5 RID: 485
		// (get) Token: 0x06000731 RID: 1841
		Sheets Worksheets { [DispId(494)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x06000732 RID: 1842
		void _VtblGap4_40();

		// Token: 0x06000733 RID: 1843
		[LCIDConversion(12)]
		[DispId(1925)]
		void SaveAs([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Filename, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object FileFormat, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Password, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object WriteResPassword, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object ReadOnlyRecommended, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object CreateBackup, [In] XlSaveAsAccessMode AccessMode = XlSaveAsAccessMode.xlNoChange, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object ConflictResolution, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object AddToMru, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object TextCodepage, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object TextVisualLayout, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Local);
	}
}
