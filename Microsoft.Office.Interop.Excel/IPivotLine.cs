using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Interop.Excel
{
	// Token: 0x020001EB RID: 491
	[Guid("00024480-0001-0000-C000-000000000046")]
	[TypeLibType(4112)]
	[ComImport]
	public interface IPivotLine
	{
		// Token: 0x170010B8 RID: 4280
		// (get) Token: 0x06002159 RID: 8537
		[DispId(148)]
		Application Application { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170010B9 RID: 4281
		// (get) Token: 0x0600215A RID: 8538
		[DispId(149)]
		XlCreator Creator { [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x170010BA RID: 4282
		// (get) Token: 0x0600215B RID: 8539
		[DispId(150)]
		object Parent { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x170010BB RID: 4283
		// (get) Token: 0x0600215C RID: 8540
		[DispId(2683)]
		XlPivotLineType LineType { [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x170010BC RID: 4284
		// (get) Token: 0x0600215D RID: 8541
		[DispId(133)]
		int Position { [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x170010BD RID: 4285
		// (get) Token: 0x0600215E RID: 8542
		[DispId(2684)]
		PivotLineCells PivotLineCells { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }
	}
}
