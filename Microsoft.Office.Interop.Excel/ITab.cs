using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Interop.Excel
{
	// Token: 0x020001D4 RID: 468
	[TypeLibType(4112)]
	[Guid("00024469-0001-0000-C000-000000000046")]
	[ComImport]
	public interface ITab
	{
		// Token: 0x17001008 RID: 4104
		// (get) Token: 0x0600205B RID: 8283
		[DispId(148)]
		Application Application { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17001009 RID: 4105
		// (get) Token: 0x0600205C RID: 8284
		[DispId(149)]
		XlCreator Creator { [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x1700100A RID: 4106
		// (get) Token: 0x0600205D RID: 8285
		[DispId(150)]
		object Parent { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x1700100B RID: 4107
		// (get) Token: 0x0600205E RID: 8286
		// (set) Token: 0x0600205F RID: 8287
		[DispId(99)]
		object Color { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.Struct)] [param: In] set; }

		// Token: 0x1700100C RID: 4108
		// (get) Token: 0x06002060 RID: 8288
		// (set) Token: 0x06002061 RID: 8289
		[DispId(97)]
		XlColorIndex ColorIndex { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700100D RID: 4109
		// (get) Token: 0x06002062 RID: 8290
		// (set) Token: 0x06002063 RID: 8291
		[DispId(2365)]
		XlThemeColor ThemeColor { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700100E RID: 4110
		// (get) Token: 0x06002064 RID: 8292
		// (set) Token: 0x06002065 RID: 8293
		[DispId(2366)]
		object TintAndShade { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.Struct)] [param: In] set; }
	}
}
