using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Interop.Excel
{
	// Token: 0x02000180 RID: 384
	[Guid("00020870-0001-0000-C000-000000000046")]
	[TypeLibType(4112)]
	[ComImport]
	public interface IInterior
	{
		// Token: 0x17000BDC RID: 3036
		// (get) Token: 0x06001981 RID: 6529
		[DispId(148)]
		Application Application { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000BDD RID: 3037
		// (get) Token: 0x06001982 RID: 6530
		[DispId(149)]
		XlCreator Creator { [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000BDE RID: 3038
		// (get) Token: 0x06001983 RID: 6531
		[DispId(150)]
		object Parent { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x17000BDF RID: 3039
		// (get) Token: 0x06001984 RID: 6532
		// (set) Token: 0x06001985 RID: 6533
		[DispId(99)]
		object Color { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.Struct)] [param: In] set; }

		// Token: 0x17000BE0 RID: 3040
		// (get) Token: 0x06001986 RID: 6534
		// (set) Token: 0x06001987 RID: 6535
		[DispId(97)]
		object ColorIndex { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.Struct)] [param: In] set; }

		// Token: 0x17000BE1 RID: 3041
		// (get) Token: 0x06001988 RID: 6536
		// (set) Token: 0x06001989 RID: 6537
		[DispId(132)]
		object InvertIfNegative { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.Struct)] [param: In] set; }

		// Token: 0x17000BE2 RID: 3042
		// (get) Token: 0x0600198A RID: 6538
		// (set) Token: 0x0600198B RID: 6539
		[DispId(95)]
		object Pattern { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.Struct)] [param: In] set; }

		// Token: 0x17000BE3 RID: 3043
		// (get) Token: 0x0600198C RID: 6540
		// (set) Token: 0x0600198D RID: 6541
		[DispId(100)]
		object PatternColor { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.Struct)] [param: In] set; }

		// Token: 0x17000BE4 RID: 3044
		// (get) Token: 0x0600198E RID: 6542
		// (set) Token: 0x0600198F RID: 6543
		[DispId(98)]
		object PatternColorIndex { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.Struct)] [param: In] set; }

		// Token: 0x17000BE5 RID: 3045
		// (get) Token: 0x06001990 RID: 6544
		// (set) Token: 0x06001991 RID: 6545
		[DispId(2365)]
		object ThemeColor { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.Struct)] [param: In] set; }

		// Token: 0x17000BE6 RID: 3046
		// (get) Token: 0x06001992 RID: 6546
		// (set) Token: 0x06001993 RID: 6547
		[DispId(2366)]
		object TintAndShade { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.Struct)] [param: In] set; }

		// Token: 0x17000BE7 RID: 3047
		// (get) Token: 0x06001994 RID: 6548
		// (set) Token: 0x06001995 RID: 6549
		[DispId(2643)]
		object PatternThemeColor { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.Struct)] [param: In] set; }

		// Token: 0x17000BE8 RID: 3048
		// (get) Token: 0x06001996 RID: 6550
		// (set) Token: 0x06001997 RID: 6551
		[DispId(2644)]
		object PatternTintAndShade { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.Struct)] [param: In] set; }

		// Token: 0x17000BE9 RID: 3049
		// (get) Token: 0x06001998 RID: 6552
		[DispId(2645)]
		object Gradient { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }
	}
}
