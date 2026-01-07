using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Interop.Excel
{
	// Token: 0x02000319 RID: 793
	[InterfaceType(2)]
	[TypeLibType(4096)]
	[Guid("00024499-0000-0000-C000-000000000046")]
	[ComImport]
	public interface IconCriterion
	{
		// Token: 0x170020AD RID: 8365
		// (get) Token: 0x06004022 RID: 16418
		[DispId(486)]
		int Index { [DispId(486)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; }

		// Token: 0x170020AE RID: 8366
		// (get) Token: 0x06004023 RID: 16419
		// (set) Token: 0x06004024 RID: 16420
		[DispId(108)]
		XlConditionValueTypes Type { [DispId(108)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(108)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170020AF RID: 8367
		// (get) Token: 0x06004025 RID: 16421
		// (set) Token: 0x06004026 RID: 16422
		[DispId(6)]
		object Value { [DispId(6)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; [DispId(6)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.Struct)] [param: In] set; }

		// Token: 0x170020B0 RID: 8368
		// (get) Token: 0x06004027 RID: 16423
		// (set) Token: 0x06004028 RID: 16424
		[DispId(797)]
		int Operator { [DispId(797)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(797)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }
	}
}
