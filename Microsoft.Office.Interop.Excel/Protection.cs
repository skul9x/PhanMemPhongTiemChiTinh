using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Interop.Excel
{
	// Token: 0x020002E8 RID: 744
	[TypeLibType(4096)]
	[InterfaceType(2)]
	[Guid("00024467-0000-0000-C000-000000000046")]
	[ComImport]
	public interface Protection
	{
		// Token: 0x17001F1C RID: 7964
		// (get) Token: 0x06003DD9 RID: 15833
		[DispId(2032)]
		bool AllowFormattingCells { [DispId(2032)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; }

		// Token: 0x17001F1D RID: 7965
		// (get) Token: 0x06003DDA RID: 15834
		[DispId(2033)]
		bool AllowFormattingColumns { [DispId(2033)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; }

		// Token: 0x17001F1E RID: 7966
		// (get) Token: 0x06003DDB RID: 15835
		[DispId(2034)]
		bool AllowFormattingRows { [DispId(2034)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; }

		// Token: 0x17001F1F RID: 7967
		// (get) Token: 0x06003DDC RID: 15836
		[DispId(2035)]
		bool AllowInsertingColumns { [DispId(2035)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; }

		// Token: 0x17001F20 RID: 7968
		// (get) Token: 0x06003DDD RID: 15837
		[DispId(2036)]
		bool AllowInsertingRows { [DispId(2036)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; }

		// Token: 0x17001F21 RID: 7969
		// (get) Token: 0x06003DDE RID: 15838
		[DispId(2037)]
		bool AllowInsertingHyperlinks { [DispId(2037)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; }

		// Token: 0x17001F22 RID: 7970
		// (get) Token: 0x06003DDF RID: 15839
		[DispId(2038)]
		bool AllowDeletingColumns { [DispId(2038)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; }

		// Token: 0x17001F23 RID: 7971
		// (get) Token: 0x06003DE0 RID: 15840
		[DispId(2039)]
		bool AllowDeletingRows { [DispId(2039)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; }

		// Token: 0x17001F24 RID: 7972
		// (get) Token: 0x06003DE1 RID: 15841
		[DispId(2040)]
		bool AllowSorting { [DispId(2040)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; }

		// Token: 0x17001F25 RID: 7973
		// (get) Token: 0x06003DE2 RID: 15842
		[DispId(2041)]
		bool AllowFiltering { [DispId(2041)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; }

		// Token: 0x17001F26 RID: 7974
		// (get) Token: 0x06003DE3 RID: 15843
		[DispId(2042)]
		bool AllowUsingPivotTables { [DispId(2042)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; }

		// Token: 0x17001F27 RID: 7975
		// (get) Token: 0x06003DE4 RID: 15844
		[DispId(2236)]
		AllowEditRanges AllowEditRanges { [DispId(2236)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }
	}
}
