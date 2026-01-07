using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Interop.Excel
{
	// Token: 0x020001D2 RID: 466
	[TypeLibType(4112)]
	[Guid("00024467-0001-0000-C000-000000000046")]
	[ComImport]
	public interface IProtection
	{
		// Token: 0x17000FF7 RID: 4087
		// (get) Token: 0x06002048 RID: 8264
		[DispId(2032)]
		bool AllowFormattingCells { [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000FF8 RID: 4088
		// (get) Token: 0x06002049 RID: 8265
		[DispId(2033)]
		bool AllowFormattingColumns { [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000FF9 RID: 4089
		// (get) Token: 0x0600204A RID: 8266
		[DispId(2034)]
		bool AllowFormattingRows { [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000FFA RID: 4090
		// (get) Token: 0x0600204B RID: 8267
		[DispId(2035)]
		bool AllowInsertingColumns { [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000FFB RID: 4091
		// (get) Token: 0x0600204C RID: 8268
		[DispId(2036)]
		bool AllowInsertingRows { [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000FFC RID: 4092
		// (get) Token: 0x0600204D RID: 8269
		[DispId(2037)]
		bool AllowInsertingHyperlinks { [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000FFD RID: 4093
		// (get) Token: 0x0600204E RID: 8270
		[DispId(2038)]
		bool AllowDeletingColumns { [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000FFE RID: 4094
		// (get) Token: 0x0600204F RID: 8271
		[DispId(2039)]
		bool AllowDeletingRows { [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000FFF RID: 4095
		// (get) Token: 0x06002050 RID: 8272
		[DispId(2040)]
		bool AllowSorting { [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17001000 RID: 4096
		// (get) Token: 0x06002051 RID: 8273
		[DispId(2041)]
		bool AllowFiltering { [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17001001 RID: 4097
		// (get) Token: 0x06002052 RID: 8274
		[DispId(2042)]
		bool AllowUsingPivotTables { [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17001002 RID: 4098
		// (get) Token: 0x06002053 RID: 8275
		[DispId(2236)]
		AllowEditRanges AllowEditRanges { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }
	}
}
