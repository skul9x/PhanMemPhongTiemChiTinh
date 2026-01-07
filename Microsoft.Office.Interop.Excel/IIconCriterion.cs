using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Interop.Excel
{
	// Token: 0x02000203 RID: 515
	[Guid("00024499-0001-0000-C000-000000000046")]
	[TypeLibType(4112)]
	[ComImport]
	public interface IIconCriterion
	{
		// Token: 0x17001188 RID: 4488
		// (get) Token: 0x06002291 RID: 8849
		[DispId(486)]
		int Index { [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17001189 RID: 4489
		// (get) Token: 0x06002292 RID: 8850
		// (set) Token: 0x06002293 RID: 8851
		[DispId(108)]
		XlConditionValueTypes Type { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700118A RID: 4490
		// (get) Token: 0x06002294 RID: 8852
		// (set) Token: 0x06002295 RID: 8853
		[DispId(6)]
		object Value { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.Struct)] [param: In] set; }

		// Token: 0x1700118B RID: 4491
		// (get) Token: 0x06002296 RID: 8854
		// (set) Token: 0x06002297 RID: 8855
		[DispId(797)]
		int Operator { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }
	}
}
