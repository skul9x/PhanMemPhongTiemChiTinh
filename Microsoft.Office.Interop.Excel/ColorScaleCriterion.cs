using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Interop.Excel
{
	// Token: 0x02000315 RID: 789
	[Guid("00024495-0000-0000-C000-000000000046")]
	[TypeLibType(4096)]
	[InterfaceType(2)]
	[ComImport]
	public interface ColorScaleCriterion
	{
		// Token: 0x17002087 RID: 8327
		// (get) Token: 0x06003FE4 RID: 16356
		[DispId(486)]
		int Index { [DispId(486)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; }

		// Token: 0x17002088 RID: 8328
		// (get) Token: 0x06003FE5 RID: 16357
		// (set) Token: 0x06003FE6 RID: 16358
		[DispId(108)]
		XlConditionValueTypes Type { [DispId(108)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(108)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17002089 RID: 8329
		// (get) Token: 0x06003FE7 RID: 16359
		// (set) Token: 0x06003FE8 RID: 16360
		[DispId(6)]
		object Value { [DispId(6)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; [DispId(6)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.Struct)] [param: In] set; }

		// Token: 0x1700208A RID: 8330
		// (get) Token: 0x06003FE9 RID: 16361
		[DispId(2717)]
		FormatColor FormatColor { [DispId(2717)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }
	}
}
