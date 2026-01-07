using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Interop.Word
{
	// Token: 0x020000FD RID: 253
	[TypeLibType(4288)]
	[Guid("0002093A-0000-0000-C000-000000000046")]
	[ComImport]
	public interface Shading
	{
		// Token: 0x170004FD RID: 1277
		// (get) Token: 0x0600096E RID: 2414
		[DispId(1000)]
		Application Application { [DispId(1000)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170004FE RID: 1278
		// (get) Token: 0x0600096F RID: 2415
		[DispId(1001)]
		int Creator { [DispId(1001)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x170004FF RID: 1279
		// (get) Token: 0x06000970 RID: 2416
		[DispId(1002)]
		object Parent { [DispId(1002)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x17000500 RID: 1280
		// (get) Token: 0x06000971 RID: 2417
		// (set) Token: 0x06000972 RID: 2418
		[DispId(1)]
		WdColorIndex ForegroundPatternColorIndex { [DispId(1)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(1)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000501 RID: 1281
		// (get) Token: 0x06000973 RID: 2419
		// (set) Token: 0x06000974 RID: 2420
		[DispId(2)]
		WdColorIndex BackgroundPatternColorIndex { [DispId(2)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(2)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000502 RID: 1282
		// (get) Token: 0x06000975 RID: 2421
		// (set) Token: 0x06000976 RID: 2422
		[DispId(3)]
		WdTextureIndex Texture { [DispId(3)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(3)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000503 RID: 1283
		// (get) Token: 0x06000977 RID: 2423
		// (set) Token: 0x06000978 RID: 2424
		[DispId(4)]
		WdColor ForegroundPatternColor { [DispId(4)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(4)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000504 RID: 1284
		// (get) Token: 0x06000979 RID: 2425
		// (set) Token: 0x0600097A RID: 2426
		[DispId(5)]
		WdColor BackgroundPatternColor { [DispId(5)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(5)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }
	}
}
