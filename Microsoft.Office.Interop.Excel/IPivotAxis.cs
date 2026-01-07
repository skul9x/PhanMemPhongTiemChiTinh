using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Interop.Excel
{
	// Token: 0x020001ED RID: 493
	[Guid("00024482-0001-0000-C000-000000000046")]
	[TypeLibType(4112)]
	[ComImport]
	public interface IPivotAxis
	{
		// Token: 0x170010C4 RID: 4292
		// (get) Token: 0x06002166 RID: 8550
		[DispId(148)]
		Application Application { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170010C5 RID: 4293
		// (get) Token: 0x06002167 RID: 8551
		[DispId(149)]
		XlCreator Creator { [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x170010C6 RID: 4294
		// (get) Token: 0x06002168 RID: 8552
		[DispId(150)]
		object Parent { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x170010C7 RID: 4295
		// (get) Token: 0x06002169 RID: 8553
		[DispId(2685)]
		PivotLines PivotLines { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }
	}
}
