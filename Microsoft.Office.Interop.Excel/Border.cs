using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Interop.Excel
{
	// Token: 0x0200029B RID: 667
	[TypeLibType(4096)]
	[InterfaceType(2)]
	[Guid("00020854-0000-0000-C000-000000000046")]
	[ComImport]
	public interface Border
	{
		// Token: 0x17001B4F RID: 6991
		// (get) Token: 0x06003795 RID: 14229
		[DispId(148)]
		Application Application { [DispId(148)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17001B50 RID: 6992
		// (get) Token: 0x06003796 RID: 14230
		[DispId(149)]
		XlCreator Creator { [DispId(149)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; }

		// Token: 0x17001B51 RID: 6993
		// (get) Token: 0x06003797 RID: 14231
		[DispId(150)]
		object Parent { [DispId(150)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x17001B52 RID: 6994
		// (get) Token: 0x06003798 RID: 14232
		// (set) Token: 0x06003799 RID: 14233
		[DispId(99)]
		object Color { [DispId(99)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; [DispId(99)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.Struct)] [param: In] set; }

		// Token: 0x17001B53 RID: 6995
		// (get) Token: 0x0600379A RID: 14234
		// (set) Token: 0x0600379B RID: 14235
		[DispId(97)]
		object ColorIndex { [DispId(97)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; [DispId(97)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.Struct)] [param: In] set; }

		// Token: 0x17001B54 RID: 6996
		// (get) Token: 0x0600379C RID: 14236
		// (set) Token: 0x0600379D RID: 14237
		[DispId(119)]
		object LineStyle { [DispId(119)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; [DispId(119)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.Struct)] [param: In] set; }

		// Token: 0x17001B55 RID: 6997
		// (get) Token: 0x0600379E RID: 14238
		// (set) Token: 0x0600379F RID: 14239
		[DispId(120)]
		object Weight { [DispId(120)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; [DispId(120)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.Struct)] [param: In] set; }

		// Token: 0x17001B56 RID: 6998
		// (get) Token: 0x060037A0 RID: 14240
		// (set) Token: 0x060037A1 RID: 14241
		[DispId(2365)]
		object ThemeColor { [DispId(2365)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; [DispId(2365)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.Struct)] [param: In] set; }

		// Token: 0x17001B57 RID: 6999
		// (get) Token: 0x060037A2 RID: 14242
		// (set) Token: 0x060037A3 RID: 14243
		[DispId(2366)]
		object TintAndShade { [DispId(2366)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; [DispId(2366)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.Struct)] [param: In] set; }
	}
}
