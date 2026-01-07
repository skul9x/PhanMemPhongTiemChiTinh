using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Interop.Excel
{
	// Token: 0x020001FB RID: 507
	[TypeLibType(4112)]
	[Guid("00024491-0001-0000-C000-000000000046")]
	[ComImport]
	public interface IFormatColor
	{
		// Token: 0x17001148 RID: 4424
		// (get) Token: 0x0600222C RID: 8748
		[DispId(148)]
		Application Application { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17001149 RID: 4425
		// (get) Token: 0x0600222D RID: 8749
		[DispId(149)]
		XlCreator Creator { [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x1700114A RID: 4426
		// (get) Token: 0x0600222E RID: 8750
		[DispId(150)]
		object Parent { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x1700114B RID: 4427
		// (get) Token: 0x0600222F RID: 8751
		// (set) Token: 0x06002230 RID: 8752
		[DispId(99)]
		object Color { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.Struct)] [param: In] set; }

		// Token: 0x1700114C RID: 4428
		// (get) Token: 0x06002231 RID: 8753
		// (set) Token: 0x06002232 RID: 8754
		[DispId(97)]
		XlColorIndex ColorIndex { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700114D RID: 4429
		// (get) Token: 0x06002233 RID: 8755
		// (set) Token: 0x06002234 RID: 8756
		[DispId(2365)]
		object ThemeColor { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.Struct)] [param: In] set; }

		// Token: 0x1700114E RID: 4430
		// (get) Token: 0x06002235 RID: 8757
		// (set) Token: 0x06002236 RID: 8758
		[DispId(2366)]
		object TintAndShade { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.Struct)] [param: In] set; }
	}
}
