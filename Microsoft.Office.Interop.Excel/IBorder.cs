using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Interop.Excel
{
	// Token: 0x0200017F RID: 383
	[Guid("00020854-0001-0000-C000-000000000046")]
	[TypeLibType(4112)]
	[ComImport]
	public interface IBorder
	{
		// Token: 0x17000BD3 RID: 3027
		// (get) Token: 0x06001972 RID: 6514
		[DispId(148)]
		Application Application { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000BD4 RID: 3028
		// (get) Token: 0x06001973 RID: 6515
		[DispId(149)]
		XlCreator Creator { [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000BD5 RID: 3029
		// (get) Token: 0x06001974 RID: 6516
		[DispId(150)]
		object Parent { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x17000BD6 RID: 3030
		// (get) Token: 0x06001975 RID: 6517
		// (set) Token: 0x06001976 RID: 6518
		[DispId(99)]
		object Color { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.Struct)] [param: In] set; }

		// Token: 0x17000BD7 RID: 3031
		// (get) Token: 0x06001977 RID: 6519
		// (set) Token: 0x06001978 RID: 6520
		[DispId(97)]
		object ColorIndex { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.Struct)] [param: In] set; }

		// Token: 0x17000BD8 RID: 3032
		// (get) Token: 0x06001979 RID: 6521
		// (set) Token: 0x0600197A RID: 6522
		[DispId(119)]
		object LineStyle { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.Struct)] [param: In] set; }

		// Token: 0x17000BD9 RID: 3033
		// (get) Token: 0x0600197B RID: 6523
		// (set) Token: 0x0600197C RID: 6524
		[DispId(120)]
		object Weight { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.Struct)] [param: In] set; }

		// Token: 0x17000BDA RID: 3034
		// (get) Token: 0x0600197D RID: 6525
		// (set) Token: 0x0600197E RID: 6526
		[DispId(2365)]
		object ThemeColor { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.Struct)] [param: In] set; }

		// Token: 0x17000BDB RID: 3035
		// (get) Token: 0x0600197F RID: 6527
		// (set) Token: 0x06001980 RID: 6528
		[DispId(2366)]
		object TintAndShade { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.Struct)] [param: In] set; }
	}
}
