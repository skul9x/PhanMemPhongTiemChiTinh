using System;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Interop.Word
{
	// Token: 0x020000FC RID: 252
	[TypeLibType(4288)]
	[DefaultMember("Visible")]
	[Guid("0002093B-0000-0000-C000-000000000046")]
	[ComImport]
	public interface Border
	{
		// Token: 0x170004F2 RID: 1266
		// (get) Token: 0x0600095C RID: 2396
		[DispId(1000)]
		Application Application { [DispId(1000)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170004F3 RID: 1267
		// (get) Token: 0x0600095D RID: 2397
		[DispId(1001)]
		int Creator { [DispId(1001)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x170004F4 RID: 1268
		// (get) Token: 0x0600095E RID: 2398
		[DispId(1002)]
		object Parent { [DispId(1002)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x170004F5 RID: 1269
		// (get) Token: 0x0600095F RID: 2399
		// (set) Token: 0x06000960 RID: 2400
		[DispId(0)]
		[IndexerName("Visible")]
		bool Visible { [DispId(0)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(0)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170004F6 RID: 1270
		// (get) Token: 0x06000961 RID: 2401
		// (set) Token: 0x06000962 RID: 2402
		[DispId(1)]
		WdColorIndex ColorIndex { [DispId(1)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(1)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170004F7 RID: 1271
		// (get) Token: 0x06000963 RID: 2403
		[DispId(2)]
		bool Inside { [DispId(2)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x170004F8 RID: 1272
		// (get) Token: 0x06000964 RID: 2404
		// (set) Token: 0x06000965 RID: 2405
		[DispId(3)]
		WdLineStyle LineStyle { [DispId(3)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(3)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170004F9 RID: 1273
		// (get) Token: 0x06000966 RID: 2406
		// (set) Token: 0x06000967 RID: 2407
		[DispId(4)]
		WdLineWidth LineWidth { [DispId(4)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(4)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170004FA RID: 1274
		// (get) Token: 0x06000968 RID: 2408
		// (set) Token: 0x06000969 RID: 2409
		[DispId(5)]
		WdPageBorderArt ArtStyle { [DispId(5)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(5)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170004FB RID: 1275
		// (get) Token: 0x0600096A RID: 2410
		// (set) Token: 0x0600096B RID: 2411
		[DispId(6)]
		int ArtWidth { [DispId(6)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(6)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170004FC RID: 1276
		// (get) Token: 0x0600096C RID: 2412
		// (set) Token: 0x0600096D RID: 2413
		[DispId(7)]
		WdColor Color { [DispId(7)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(7)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }
	}
}
