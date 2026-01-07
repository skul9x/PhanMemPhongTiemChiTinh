using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Interop.Word
{
	// Token: 0x02000103 RID: 259
	[Guid("00020931-0000-0000-C000-000000000046")]
	[TypeLibType(4288)]
	[ComImport]
	public interface LinkFormat
	{
		// Token: 0x17000538 RID: 1336
		// (get) Token: 0x060009C9 RID: 2505
		[DispId(1000)]
		Application Application { [DispId(1000)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000539 RID: 1337
		// (get) Token: 0x060009CA RID: 2506
		[DispId(1001)]
		int Creator { [DispId(1001)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x1700053A RID: 1338
		// (get) Token: 0x060009CB RID: 2507
		[DispId(1002)]
		object Parent { [DispId(1002)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x1700053B RID: 1339
		// (get) Token: 0x060009CC RID: 2508
		// (set) Token: 0x060009CD RID: 2509
		[DispId(1)]
		bool AutoUpdate { [DispId(1)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(1)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700053C RID: 1340
		// (get) Token: 0x060009CE RID: 2510
		[DispId(4)]
		string SourceName { [DispId(4)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x1700053D RID: 1341
		// (get) Token: 0x060009CF RID: 2511
		[DispId(5)]
		string SourcePath { [DispId(5)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x1700053E RID: 1342
		// (get) Token: 0x060009D0 RID: 2512
		// (set) Token: 0x060009D1 RID: 2513
		[DispId(13)]
		bool Locked { [DispId(13)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(13)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700053F RID: 1343
		// (get) Token: 0x060009D2 RID: 2514
		[DispId(16)]
		WdLinkType Type { [DispId(16)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000540 RID: 1344
		// (get) Token: 0x060009D3 RID: 2515
		// (set) Token: 0x060009D4 RID: 2516
		[DispId(21)]
		string SourceFullName { [DispId(21)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(21)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17000541 RID: 1345
		// (get) Token: 0x060009D5 RID: 2517
		// (set) Token: 0x060009D6 RID: 2518
		[DispId(22)]
		bool SavePictureWithDocument { [DispId(22)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(22)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x060009D7 RID: 2519
		[DispId(104)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void BreakLink();

		// Token: 0x060009D8 RID: 2520
		[DispId(105)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Update();
	}
}
