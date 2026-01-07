using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Word
{
	// Token: 0x02000114 RID: 276
	[TypeLibType(4288)]
	[Guid("00020921-0000-0000-C000-000000000046")]
	[ComImport]
	public interface TableOfFigures
	{
		// Token: 0x170004F8 RID: 1272
		// (get) Token: 0x06000954 RID: 2388
		[DispId(1000)]
		Application Application { [DispId(1000)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170004F9 RID: 1273
		// (get) Token: 0x06000955 RID: 2389
		[DispId(1001)]
		int Creator { [DispId(1001)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x170004FA RID: 1274
		// (get) Token: 0x06000956 RID: 2390
		[DispId(1002)]
		object Parent { [DispId(1002)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x170004FB RID: 1275
		// (get) Token: 0x06000957 RID: 2391
		// (set) Token: 0x06000958 RID: 2392
		[DispId(1)]
		string Caption { [DispId(1)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(1)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x170004FC RID: 1276
		// (get) Token: 0x06000959 RID: 2393
		// (set) Token: 0x0600095A RID: 2394
		[DispId(2)]
		bool IncludeLabel { [DispId(2)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(2)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170004FD RID: 1277
		// (get) Token: 0x0600095B RID: 2395
		// (set) Token: 0x0600095C RID: 2396
		[DispId(3)]
		bool RightAlignPageNumbers { [DispId(3)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(3)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170004FE RID: 1278
		// (get) Token: 0x0600095D RID: 2397
		// (set) Token: 0x0600095E RID: 2398
		[DispId(4)]
		bool UseHeadingStyles { [DispId(4)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(4)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170004FF RID: 1279
		// (get) Token: 0x0600095F RID: 2399
		// (set) Token: 0x06000960 RID: 2400
		[DispId(5)]
		int LowerHeadingLevel { [DispId(5)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(5)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000500 RID: 1280
		// (get) Token: 0x06000961 RID: 2401
		// (set) Token: 0x06000962 RID: 2402
		[DispId(6)]
		int UpperHeadingLevel { [DispId(6)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(6)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000501 RID: 1281
		// (get) Token: 0x06000963 RID: 2403
		// (set) Token: 0x06000964 RID: 2404
		[DispId(7)]
		bool IncludePageNumbers { [DispId(7)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(7)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000502 RID: 1282
		// (get) Token: 0x06000965 RID: 2405
		[DispId(8)]
		Range Range { [DispId(8)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000503 RID: 1283
		// (get) Token: 0x06000966 RID: 2406
		// (set) Token: 0x06000967 RID: 2407
		[DispId(9)]
		bool UseFields { [DispId(9)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(9)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000504 RID: 1284
		// (get) Token: 0x06000968 RID: 2408
		// (set) Token: 0x06000969 RID: 2409
		[DispId(10)]
		string TableID { [DispId(10)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(10)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17000505 RID: 1285
		// (get) Token: 0x0600096A RID: 2410
		[DispId(11)]
		HeadingStyles HeadingStyles { [DispId(11)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000506 RID: 1286
		// (get) Token: 0x0600096B RID: 2411
		// (set) Token: 0x0600096C RID: 2412
		[DispId(12)]
		WdTabLeader TabLeader { [DispId(12)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(12)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x0600096D RID: 2413
		[DispId(100)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Delete();

		// Token: 0x0600096E RID: 2414
		[DispId(101)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void UpdatePageNumbers();

		// Token: 0x0600096F RID: 2415
		[DispId(102)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Update();

		// Token: 0x17000507 RID: 1287
		// (get) Token: 0x06000970 RID: 2416
		// (set) Token: 0x06000971 RID: 2417
		[DispId(13)]
		bool UseHyperlinks { [DispId(13)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(13)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000508 RID: 1288
		// (get) Token: 0x06000972 RID: 2418
		// (set) Token: 0x06000973 RID: 2419
		[DispId(14)]
		bool HidePageNumbersInWeb { [DispId(14)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(14)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }
	}
}
