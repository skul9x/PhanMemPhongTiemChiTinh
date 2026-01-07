using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Interop.Excel
{
	// Token: 0x020001FF RID: 511
	[Guid("00024495-0001-0000-C000-000000000046")]
	[TypeLibType(4112)]
	[ComImport]
	public interface IColorScaleCriterion
	{
		// Token: 0x17001162 RID: 4450
		// (get) Token: 0x06002253 RID: 8787
		[DispId(486)]
		int Index { [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17001163 RID: 4451
		// (get) Token: 0x06002254 RID: 8788
		// (set) Token: 0x06002255 RID: 8789
		[DispId(108)]
		XlConditionValueTypes Type { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17001164 RID: 4452
		// (get) Token: 0x06002256 RID: 8790
		// (set) Token: 0x06002257 RID: 8791
		[DispId(6)]
		object Value { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.Struct)] [param: In] set; }

		// Token: 0x17001165 RID: 4453
		// (get) Token: 0x06002258 RID: 8792
		[DispId(2717)]
		FormatColor FormatColor { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }
	}
}
