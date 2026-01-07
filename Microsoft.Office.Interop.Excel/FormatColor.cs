using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Interop.Excel
{
	// Token: 0x02000311 RID: 785
	[InterfaceType(2)]
	[TypeLibType(4096)]
	[Guid("00024491-0000-0000-C000-000000000046")]
	[ComImport]
	public interface FormatColor
	{
		// Token: 0x1700206D RID: 8301
		// (get) Token: 0x06003FBD RID: 16317
		[DispId(148)]
		Application Application { [DispId(148)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x1700206E RID: 8302
		// (get) Token: 0x06003FBE RID: 16318
		[DispId(149)]
		XlCreator Creator { [DispId(149)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; }

		// Token: 0x1700206F RID: 8303
		// (get) Token: 0x06003FBF RID: 16319
		[DispId(150)]
		object Parent { [DispId(150)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x17002070 RID: 8304
		// (get) Token: 0x06003FC0 RID: 16320
		// (set) Token: 0x06003FC1 RID: 16321
		[DispId(99)]
		object Color { [DispId(99)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; [DispId(99)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.Struct)] [param: In] set; }

		// Token: 0x17002071 RID: 8305
		// (get) Token: 0x06003FC2 RID: 16322
		// (set) Token: 0x06003FC3 RID: 16323
		[DispId(97)]
		XlColorIndex ColorIndex { [DispId(97)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(97)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17002072 RID: 8306
		// (get) Token: 0x06003FC4 RID: 16324
		// (set) Token: 0x06003FC5 RID: 16325
		[DispId(2365)]
		object ThemeColor { [DispId(2365)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; [DispId(2365)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.Struct)] [param: In] set; }

		// Token: 0x17002073 RID: 8307
		// (get) Token: 0x06003FC6 RID: 16326
		// (set) Token: 0x06003FC7 RID: 16327
		[DispId(2366)]
		object TintAndShade { [DispId(2366)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; [DispId(2366)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.Struct)] [param: In] set; }
	}
}
