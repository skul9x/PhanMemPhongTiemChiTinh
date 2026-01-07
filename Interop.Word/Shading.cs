using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Word
{
	// Token: 0x020000FD RID: 253
	[Guid("0002093A-0000-0000-C000-000000000046")]
	[TypeLibType(4288)]
	[ComImport]
	public interface Shading
	{
		// Token: 0x17000428 RID: 1064
		// (get) Token: 0x060007EE RID: 2030
		[DispId(1000)]
		Application Application { [DispId(1000)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000429 RID: 1065
		// (get) Token: 0x060007EF RID: 2031
		[DispId(1001)]
		int Creator { [DispId(1001)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x1700042A RID: 1066
		// (get) Token: 0x060007F0 RID: 2032
		[DispId(1002)]
		object Parent { [DispId(1002)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x1700042B RID: 1067
		// (get) Token: 0x060007F1 RID: 2033
		// (set) Token: 0x060007F2 RID: 2034
		[DispId(1)]
		WdColorIndex ForegroundPatternColorIndex { [DispId(1)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(1)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700042C RID: 1068
		// (get) Token: 0x060007F3 RID: 2035
		// (set) Token: 0x060007F4 RID: 2036
		[DispId(2)]
		WdColorIndex BackgroundPatternColorIndex { [DispId(2)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(2)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700042D RID: 1069
		// (get) Token: 0x060007F5 RID: 2037
		// (set) Token: 0x060007F6 RID: 2038
		[DispId(3)]
		WdTextureIndex Texture { [DispId(3)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(3)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700042E RID: 1070
		// (get) Token: 0x060007F7 RID: 2039
		// (set) Token: 0x060007F8 RID: 2040
		[DispId(4)]
		WdColor ForegroundPatternColor { [DispId(4)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(4)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700042F RID: 1071
		// (get) Token: 0x060007F9 RID: 2041
		// (set) Token: 0x060007FA RID: 2042
		[DispId(5)]
		WdColor BackgroundPatternColor { [DispId(5)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(5)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }
	}
}
