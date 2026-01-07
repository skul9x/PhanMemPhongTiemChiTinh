using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Interop.Excel
{
	// Token: 0x02000014 RID: 20
	[CompilerGenerated]
	[TypeIdentifier]
	[Guid("000208D8-0000-0000-C000-000000000046")]
	[ComImport]
	public interface _Worksheet
	{
		// Token: 0x0600007F RID: 127
		void _VtblGap1_45();

		// Token: 0x1700000B RID: 11
		// (get) Token: 0x06000080 RID: 128
		Range Cells { [DispId(238)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x06000081 RID: 129
		void _VtblGap2_64();

		// Token: 0x1700000C RID: 12
		// (get) Token: 0x06000082 RID: 130
		Range UsedRange { [LCIDConversion(0)] [DispId(412)] [return: MarshalAs(UnmanagedType.Interface)] get; }
	}
}
