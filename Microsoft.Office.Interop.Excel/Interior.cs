using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Interop.Excel
{
	// Token: 0x0200029C RID: 668
	[InterfaceType(2)]
	[TypeLibType(4096)]
	[Guid("00020870-0000-0000-C000-000000000046")]
	[ComImport]
	public interface Interior
	{
		// Token: 0x17001B58 RID: 7000
		// (get) Token: 0x060037A4 RID: 14244
		[DispId(148)]
		Application Application { [DispId(148)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17001B59 RID: 7001
		// (get) Token: 0x060037A5 RID: 14245
		[DispId(149)]
		XlCreator Creator { [DispId(149)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; }

		// Token: 0x17001B5A RID: 7002
		// (get) Token: 0x060037A6 RID: 14246
		[DispId(150)]
		object Parent { [DispId(150)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x17001B5B RID: 7003
		// (get) Token: 0x060037A7 RID: 14247
		// (set) Token: 0x060037A8 RID: 14248
		[DispId(99)]
		object Color { [DispId(99)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; [DispId(99)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.Struct)] [param: In] set; }

		// Token: 0x17001B5C RID: 7004
		// (get) Token: 0x060037A9 RID: 14249
		// (set) Token: 0x060037AA RID: 14250
		[DispId(97)]
		object ColorIndex { [DispId(97)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; [DispId(97)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.Struct)] [param: In] set; }

		// Token: 0x17001B5D RID: 7005
		// (get) Token: 0x060037AB RID: 14251
		// (set) Token: 0x060037AC RID: 14252
		[DispId(132)]
		object InvertIfNegative { [DispId(132)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; [DispId(132)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.Struct)] [param: In] set; }

		// Token: 0x17001B5E RID: 7006
		// (get) Token: 0x060037AD RID: 14253
		// (set) Token: 0x060037AE RID: 14254
		[DispId(95)]
		object Pattern { [DispId(95)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; [DispId(95)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.Struct)] [param: In] set; }

		// Token: 0x17001B5F RID: 7007
		// (get) Token: 0x060037AF RID: 14255
		// (set) Token: 0x060037B0 RID: 14256
		[DispId(100)]
		object PatternColor { [DispId(100)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; [DispId(100)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.Struct)] [param: In] set; }

		// Token: 0x17001B60 RID: 7008
		// (get) Token: 0x060037B1 RID: 14257
		// (set) Token: 0x060037B2 RID: 14258
		[DispId(98)]
		object PatternColorIndex { [DispId(98)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; [DispId(98)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.Struct)] [param: In] set; }

		// Token: 0x17001B61 RID: 7009
		// (get) Token: 0x060037B3 RID: 14259
		// (set) Token: 0x060037B4 RID: 14260
		[DispId(2365)]
		object ThemeColor { [DispId(2365)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; [DispId(2365)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.Struct)] [param: In] set; }

		// Token: 0x17001B62 RID: 7010
		// (get) Token: 0x060037B5 RID: 14261
		// (set) Token: 0x060037B6 RID: 14262
		[DispId(2366)]
		object TintAndShade { [DispId(2366)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; [DispId(2366)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.Struct)] [param: In] set; }

		// Token: 0x17001B63 RID: 7011
		// (get) Token: 0x060037B7 RID: 14263
		// (set) Token: 0x060037B8 RID: 14264
		[DispId(2643)]
		object PatternThemeColor { [DispId(2643)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; [DispId(2643)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.Struct)] [param: In] set; }

		// Token: 0x17001B64 RID: 7012
		// (get) Token: 0x060037B9 RID: 14265
		// (set) Token: 0x060037BA RID: 14266
		[DispId(2644)]
		object PatternTintAndShade { [DispId(2644)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; [DispId(2644)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.Struct)] [param: In] set; }

		// Token: 0x17001B65 RID: 7013
		// (get) Token: 0x060037BB RID: 14267
		[DispId(2645)]
		object Gradient { [DispId(2645)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }
	}
}
