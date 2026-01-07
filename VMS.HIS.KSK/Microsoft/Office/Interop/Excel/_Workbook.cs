using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Interop.Excel
{
	// Token: 0x02000013 RID: 19
	[TypeIdentifier]
	[Guid("000208DA-0000-0000-C000-000000000046")]
	[CompilerGenerated]
	[ComImport]
	public interface _Workbook
	{
		// Token: 0x06000079 RID: 121
		void _VtblGap1_20();

		// Token: 0x0600007A RID: 122
		[DispId(277)]
		[LCIDConversion(3)]
		void Close([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object SaveChanges, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Filename, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object RouteWorkbook);

		// Token: 0x0600007B RID: 123
		void _VtblGap2_84();

		// Token: 0x17000009 RID: 9
		// (get) Token: 0x0600007C RID: 124
		Sheets Sheets { [DispId(485)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x0600007D RID: 125
		void _VtblGap3_18();

		// Token: 0x1700000A RID: 10
		// (get) Token: 0x0600007E RID: 126
		Sheets Worksheets { [DispId(494)] [return: MarshalAs(UnmanagedType.Interface)] get; }
	}
}
